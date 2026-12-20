using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Bnu.GuideAI
{
    public enum GuideCaptionEvent
    {
        Started, TextDelta, TextCompleted, Executing, PlaybackStarted, PlaybackCompleted, Interrupted, Failed, ReplaceText
    }

    [DisallowMultipleComponent]
    public sealed class GuideConversationPanel : MonoBehaviour
    {
        [SerializeField] GuideMicrophoneInput input;
        [SerializeField] Canvas canvas;
        [SerializeField] RectTransform card;
        [SerializeField] Text status;
        [SerializeField] Text shortcuts;
        [SerializeField] RectTransform captionColumns;
        [SerializeField] Text visitorHeading;
        [SerializeField] Text guideHeading;
        [SerializeField] Text visitor;
        [SerializeField] Text guide;
        [SerializeField] RectTransform historyViewport;
        [SerializeField] Text historyText;
        [SerializeField] Text deviceText;

        const int MaxText = 1600;
        const int MaxHistory = 5;
        readonly Queue<string> history = new Queue<string>(MaxHistory);
        readonly StringBuilder reply = new StringBuilder();
        string visitorText = "", replyId, progress = "";
        bool spoken, terminal, textComplete, capturing, visitorFinal;
        bool showHistory, showDevices, hidden;
        bool historyDirty = true;
        float historyOffset, lastWidth = -1;
        float compactWidth = -1;
        int contentVersion, compactVersion = -1;
        bool compactListening;
        CaptionScroller visitorScroller, guideScroller;
        Font runtimeFont;
        GuideReply activeReply;
        string previousReplyText;
        GuideReplyPlayer playback;

        public long CurrentTurn { get; private set; }

        void OnEnable()
        {
            if (!input) input = GetComponentInParent<GuideMicrophoneInput>();
            if (!input || (input.ConversationPanel && input.ConversationPanel != this))
            {
                enabled = false;
                return;
            }
            if (Application.platform == RuntimePlatform.Android)
            {
                // Keep the presentation owner registered so the legacy overlay stays hidden.
                input.ConversationPanel = this;
                canvas.enabled = false;
                return;
            }
            if (!runtimeFont)
            {
                runtimeFont = Font.CreateDynamicFontFromOSFont(
                    new[] { "Microsoft YaHei UI", "Microsoft YaHei", "Noto Sans SC", "Noto Sans CJK SC", "SimHei" }, 22);
            }
            var displayFont = runtimeFont;
            if (displayFont && displayFont.HasCharacter('导'))
            {
                foreach (var label in new[] { status, shortcuts, visitorHeading, guideHeading, visitor, guide, historyText, deviceText })
                    label.font = displayFont;
            }
            visitorScroller ??= new CaptionScroller(visitor);
            guideScroller ??= new CaptionScroller(guide);
            input.ConversationPanel = this;
            playback = input.GetComponent<GuideReplyPlayer>();
            // Allocate the first caption layout while the scene is preparing.
            visitorScroller.SetContent("正在听…");
            guideScroller.SetContent("正在准备回答");
            visitorScroller.SetContent("");
            guideScroller.SetContent("");
            input.CaptureStarted += OnCaptureStarted;
            input.AsrPartialChanged += OnPartial;
            input.AsrFinalized += OnFinal;
            input.ReplyReady += OnReplyReady;
            input.PlaybackStarted += OnPlaybackStarted;
            input.PlaybackCompleted += OnPlaybackCompleted;
            input.PlaybackFailed += OnPlaybackFailed;
            input.PlaybackInterrupted += OnInterrupted;
            input.UserInterrupted += OnInterrupted;
            var partial = input.AsrPartialText;
            if (input.Recording) OnCaptureStarted();
            if (!string.IsNullOrEmpty(partial)) OnPartial(partial);
            else if (!string.IsNullOrEmpty(input.AsrFinalText)) OnFinal(input.AsrFinalText);
        }

        void OnDisable()
        {
            if (canvas) canvas.enabled = false;
            if (!input || input.ConversationPanel != this) return;
            input.CaptureStarted -= OnCaptureStarted;
            input.AsrPartialChanged -= OnPartial;
            input.AsrFinalized -= OnFinal;
            input.ReplyReady -= OnReplyReady;
            input.PlaybackStarted -= OnPlaybackStarted;
            input.PlaybackCompleted -= OnPlaybackCompleted;
            input.PlaybackFailed -= OnPlaybackFailed;
            input.PlaybackInterrupted -= OnInterrupted;
            input.UserInterrupted -= OnInterrupted;
            input.ConversationPanel = null;
        }

        void OnDestroy()
        {
            if (runtimeFont) Destroy(runtimeFont);
        }

        void OnCaptureStarted()
        {
            BeginTurn();
            capturing = true;
        }

        internal long BeginAutomaticReply()
        {
            BeginTurn();
            return CurrentTurn;
        }

        void BeginTurn()
        {
            if (visitorFinal || reply.Length != 0)
            {
                if (history.Count == MaxHistory) history.Dequeue();
                history.Enqueue(FullTurn());
            }
            CurrentTurn++;
            visitorText = "";
            reply.Clear();
            replyId = null;
            progress = "";
            spoken = terminal = textComplete = capturing = visitorFinal = false;
            activeReply = null;
            previousReplyText = null;
            visitorScroller?.Reset();
            guideScroller?.Reset();
            if (guide) guide.text = "";
            MarkHistoryDirty();
        }

        void OnPartial(string value)
        {
            if (string.IsNullOrEmpty(value)) return;
            visitorText = Limit(value);
            visitorFinal = false;
            MarkHistoryDirty();
        }

        void OnFinal(string value)
        {
            visitorText = Limit(value);
            visitorFinal = visitorText.Length != 0;
            capturing = false;
            progress = "";
            MarkHistoryDirty();
        }

        // Call from the Unity thread. Producers capture CurrentTurn before asynchronous work.
        public bool TryApplyReply(long turn, string id, GuideCaptionEvent kind, string value = null)
        {
            if (!isActiveAndEnabled || turn != CurrentTurn || string.IsNullOrEmpty(id) || terminal) return false;
            if (kind == GuideCaptionEvent.Started)
            {
                if (!string.IsNullOrEmpty(replyId)) return false;
                replyId = id;
                progress = "思考中";
            }
            else
            {
                if (replyId != id) return false;
                switch (kind)
                {
                    case GuideCaptionEvent.TextDelta:
                        if (textComplete || string.IsNullOrEmpty(value)) return false;
                        int count = Math.Min(MaxText - reply.Length, value.Length);
                        if (count > 0 && char.IsHighSurrogate(value[count - 1])) count--;
                        reply.Append(value, 0, count);
                        if (!spoken) progress = "生成中";
                        break;
                    case GuideCaptionEvent.ReplaceText:
                        if (textComplete) return false;
                        reply.Clear();
                        reply.Append(Limit(value));
                        break;
                    case GuideCaptionEvent.TextCompleted:
                        textComplete = true;
                        if (!spoken) progress = "文字已生成 · 待播报";
                        break;
                    case GuideCaptionEvent.Executing:
                        if (!spoken) progress = "执行中";
                        break;
                    case GuideCaptionEvent.PlaybackStarted:
                        spoken = true;
                        progress = "播报中";
                        break;
                    case GuideCaptionEvent.PlaybackCompleted:
                        progress = "播报完成";
                        terminal = true;
                        break;
                    case GuideCaptionEvent.Interrupted:
                        OnInterrupted();
                        break;
                    case GuideCaptionEvent.Failed:
                        progress = value ?? (spoken ? "播报中断" : reply.Length > 0 ? "未播报" : "回复失败");
                        terminal = true;
                        break;
                    default: return false;
                }
            }
            MarkHistoryDirty();
            return true;
        }

        void OnReplyReady(GuideReply item)
        {
            if (!input.IsCurrent(item)) return;
            if (item.StreamingSpeech && item.ResponseId == replyId && !terminal)
            {
                activeReply = item;
                return;
            }
            if (terminal || !string.IsNullOrEmpty(replyId)) BeginTurn();
            if (TryApplyReply(CurrentTurn, item.ResponseId, GuideCaptionEvent.Started))
            {
                activeReply = item;
                RefreshPlaybackText();
            }
        }

        void RefreshPlaybackText()
        {
            if (activeReply == null || terminal) return;
            string value = activeReply.Transcript;
            if (!ReferenceEquals(previousReplyText, value))
            {
                previousReplyText = value;
                reply.Clear();
                reply.Append(Limit(value));
                MarkHistoryDirty();
            }
            if (activeReply.TextComplete && !textComplete)
                TryApplyReply(CurrentTurn, replyId, GuideCaptionEvent.TextCompleted);
            else if (!spoken && reply.Length > 0 && progress == "思考中")
                progress = "生成中";
        }
        void OnPlaybackStarted(GuideReply item)
        {
            if (item == activeReply) TryApplyReply(CurrentTurn, replyId, GuideCaptionEvent.PlaybackStarted);
        }

        void OnPlaybackCompleted(GuideReply item)
        {
            if (item != activeReply) return;
            RefreshPlaybackText();
            string finalText = item.Captions.Count > 0 ? item.Captions[item.Captions.Count - 1].Text : item.Transcript;
            guideScroller.SetPlaybackPage(finalText, 1);
            TryApplyReply(CurrentTurn, replyId, GuideCaptionEvent.PlaybackCompleted);
            activeReply = null;
        }

        void OnPlaybackFailed(GuideReply item)
        {
            if (activeReply != null && item == activeReply)
                TryApplyReply(CurrentTurn, replyId, GuideCaptionEvent.Failed);
        }

        void OnInterrupted()
        {
            if (terminal || (!capturing && string.IsNullOrEmpty(replyId))) return;
            if (!visitorFinal) visitorText = "";
            capturing = false;
            terminal = true;
            activeReply = null;
            progress = "已打断";
            MarkHistoryDirty();
        }

        void LateUpdate()
        {
            // Captions are desktop-only; never attach UI to the headset camera.
            if (Application.platform == RuntimePlatform.Android || UnityEngine.XR.XRSettings.isDeviceActive)
            {
                canvas.enabled = false;
                return;
            }
            ReadKeys();
            if (activeReply != null && input.IsCurrent(activeReply)) RefreshPlaybackText();
            if (capturing && !input.Recording && string.IsNullOrEmpty(input.AsrPartialText))
                capturing = false;
            canvas.enabled = !hidden;
            if (hidden) return;
            bool clearView = !input.DialogueAllowed;
            bool historyOpen = showHistory && !clearView;
            bool devicesOpen = showDevices && !clearView;
            bool showCaptions = !clearView && !historyOpen && !devicesOpen &&
                (visitorText.Length > 0 || input.Recording || reply.Length > 0 || !string.IsNullOrEmpty(replyId) && !terminal);
            float width = Mathf.Min(1080, ((RectTransform)canvas.transform).rect.width * .825f);
            float height = historyOpen ? 258 : 104;
            var size = new Vector2(width, height);
            if (card.sizeDelta != size) card.sizeDelta = size;
            string current = input.PresentationStatus;
            if (!clearView && !input.Recording && progress.Length > 0) current = progress;
            if (current == "就绪") current = "按住Space说话";
            SetText(status, current);
            SetVisible(shortcuts.gameObject, true);
            SetText(shortcuts, historyOpen ? "F7 关闭记录 · PgUp / PgDn 翻阅" :
                devicesOpen ? "F8 关闭 · F9 换麦 · F10 刷新" :
                "F6 隐藏 · F7 记录 · F8 设备");
            LayoutHeader(width);
            SetVisible(captionColumns.gameObject, showCaptions);
            SetVisible(deviceText.gameObject, devicesOpen);
            SetVisible(historyViewport.gameObject, historyOpen);
            if (showCaptions)
            {
                bool listening = input.Recording && visitorText.Length == 0;
                if (compactWidth != width || compactVersion != contentVersion || compactListening != listening)
                {
                    compactWidth = width;
                    compactVersion = contentVersion;
                    compactListening = listening;
                    visitorScroller.SetContent(listening ? "正在听…" : visitorText);
                }
                visitorScroller.Update(Time.unscaledDeltaTime);
                UpdateSpokenCaption();
            }
            if (devicesOpen) SetText(deviceText, "识别  千问云端    麦克风  " + input.SelectedMicrophone);
            if (historyOpen) DrawHistory(width);
        }

        void LayoutHeader(float width)
        {
            shortcuts.fontSize = status.fontSize;
            shortcuts.alignment = TextAnchor.UpperLeft;
            float available = Mathf.Max(0, width - 36);
            float statusWidth = Mathf.Min(Mathf.Ceil(status.preferredWidth) + 2,
                Mathf.Max(0, available - Mathf.Ceil(shortcuts.preferredWidth) - 24));
            var statusRect = status.rectTransform;
            statusRect.anchorMin = statusRect.anchorMax = new Vector2(0, 1);
            statusRect.pivot = new Vector2(0, 1);
            statusRect.anchoredPosition = new Vector2(18, -2);
            statusRect.sizeDelta = new Vector2(statusWidth, 24);
            var shortcutRect = shortcuts.rectTransform;
            shortcutRect.anchorMin = shortcutRect.anchorMax = new Vector2(0, 1);
            shortcutRect.pivot = new Vector2(0, 1);
            shortcutRect.anchoredPosition = new Vector2(18 + statusWidth + 24, -2);
            shortcutRect.sizeDelta = new Vector2(Mathf.Max(0, available - statusWidth - 24), 24);
        }

        void ReadKeys()
        {
            var keys = Keyboard.current;
            if (keys == null) return;
            if (keys.f6Key.wasPressedThisFrame) hidden = !hidden;
            if (hidden) return;
            if (keys.f7Key.wasPressedThisFrame)
            {
                showHistory = !showHistory;
                showDevices = false;
                historyOffset = 0;
                historyDirty = true;
            }
            if (keys.f8Key.wasPressedThisFrame)
            {
                showDevices = !showDevices;
                showHistory = false;
            }
            if (showHistory && input.DialogueAllowed)
            {
                if (keys.pageUpKey.wasPressedThisFrame) historyOffset += 148;
                if (keys.pageDownKey.wasPressedThisFrame) historyOffset -= 148;
            }
            if (!showDevices || !input.DialogueAllowed) return;
            if (keys.f9Key.wasPressedThisFrame) input.ChangeMicrophone(false);
            if (keys.f10Key.wasPressedThisFrame) input.ChangeMicrophone(true);
        }

        void UpdateSpokenCaption()
        {
            if (!spoken || terminal || activeReply == null || !playback) return;
            int sample = playback.CaptionSamples(activeReply);
            string text = activeReply.Transcript;
            int start = 0, end = activeReply.SynthesisComplete ? activeReply.SampleCount : 0;
            foreach (var cue in activeReply.Captions)
            {
                if (sample < cue.StartSample) break;
                text = cue.Text;
                start = cue.StartSample;
                end = cue.EndSample;
            }
            // Sentence boundaries use received PCM offsets. Within a sentence, page
            // timing is proportional to duration (there are no word timestamps here).
            float fraction = end > start ? Mathf.Clamp01((float)(sample - start) / (end - start)) :
                Mathf.Clamp01((sample - start) / (GuideReply.SampleRate * Mathf.Max(1, text.Length / 5f)));
            guideScroller.SetPlaybackPage(text, fraction);
        }

        string FullTurn()
        {
            string player = visitorText.Length == 0 ? "" : "访客  " + visitorText;
            if (reply.Length == 0) return player;
            string answer = "导游  " + reply;
            if (progress.Length > 0) answer += "\n" + progress;
            return player.Length == 0 ? answer : player + "\n" + answer;
        }

        void DrawHistory(float width)
        {
            if (historyDirty || lastWidth != width)
            {
                historyDirty = false;
                lastWidth = width;
                string content = string.Join("\n\n", history);
                var current = FullTurn();
                if (!string.IsNullOrWhiteSpace(current))
                    content += content.Length == 0 ? current : "\n\n" + current;
                SetText(historyText, content.Length == 0 ? "暂无对话记录" : content);
                float height = historyText.cachedTextGeneratorForLayout.GetPreferredHeight(historyText.text,
                    historyText.GetGenerationSettings(new Vector2(width - 36, 0))) / historyText.pixelsPerUnit;
                historyText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Ceil(height) + 8);
            }
            float limit = Mathf.Max(0, historyText.rectTransform.rect.height - historyViewport.rect.height);
            historyOffset = Mathf.Clamp(historyOffset, 0, limit);
            historyText.rectTransform.anchoredPosition = new Vector2(0, limit - historyOffset);
        }

        void MarkHistoryDirty()
        {
            historyDirty = true;
            contentVersion++;
        }

        static void SetVisible(GameObject target, bool visible)
        {
            if (target.activeSelf != visible) target.SetActive(visible);
        }

        static void SetText(Text target, string value)
        {
            if (target.text != value) target.text = value;
        }

        static string Limit(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Length <= MaxText) return value;
            int end = char.IsHighSurrogate(value[MaxText - 1]) ? MaxText - 1 : MaxText;
            return value.Substring(0, end);
        }

        sealed class CaptionScroller
        {
            readonly Text label;
            readonly RectTransform content;
            float lastWidth = -1, target, offset;
            string pagedText;
            float pagedWidth = -1;
            readonly List<int> pageStarts = new List<int>();

            internal void SetPlaybackPage(string text, float fraction)
            {
                if (string.IsNullOrEmpty(text)) return;
                float width = content.rect.width;
                if (pagedText != text || pagedWidth != width)
                {
                    pagedText = text;
                    pagedWidth = width;
                    var generator = label.cachedTextGeneratorForLayout;
                    generator.Populate(text, label.GetGenerationSettings(new Vector2(width, 0)));
                    pageStarts.Clear();
                    var lines = generator.lines;
                    for (int i = 0; i < lines.Count; i += 2) pageStarts.Add(lines[i].startCharIdx);
                    if (pageStarts.Count == 0) pageStarts.Add(0);
                }
                int character = Mathf.Min(text.Length - 1, Mathf.FloorToInt(text.Length * fraction));
                int page = 0;
                while (page + 1 < pageStarts.Count && pageStarts[page + 1] <= character) page++;
                int begin = pageStarts[page];
                int end = page + 1 < pageStarts.Count ? pageStarts[page + 1] : text.Length;
                SetContent(text.Substring(begin, end - begin).TrimEnd());
                offset = target = 0;
                content.anchoredPosition = Vector2.zero;
            }

            internal CaptionScroller(Text label)
            {
                this.label = label;
                content = label.rectTransform;
            }

            internal void SetContent(string value)
            {
                float width = content.rect.width;
                if (lastWidth == width && label.text == value) return;
                lastWidth = width;
                label.text = value;

                // Read Unity's actual wrapped lines so Chinese, Latin text and explicit breaks scroll together.
                var generator = label.cachedTextGeneratorForLayout;
                var settings = label.GetGenerationSettings(new Vector2(width, 0));
                generator.Populate(value, settings);
                var lines = generator.lines;
                target = lines.Count > 2
                    ? Mathf.Max(0, (lines[0].topY - lines[lines.Count - 2].topY) / label.pixelsPerUnit)
                    : 0;
                float height = generator.GetPreferredHeight(value, settings) / label.pixelsPerUnit;
                var viewport = (RectTransform)content.parent;
                content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(height, viewport.rect.height));

                if (target == 0 && offset != 0)
                {
                    offset = 0;
                    content.anchoredPosition = Vector2.zero;
                }
            }

            internal void Reset()
            {
                offset = target = 0;
                lastWidth = -1;
                content.anchoredPosition = Vector2.zero;
            }

            internal void Update(float delta)
            {
                if (offset == target) return;
                float speed = Mathf.Max(90, Mathf.Abs(target - offset) * 4);
                offset = Mathf.MoveTowards(offset, target, speed * Mathf.Min(delta, .05f));
                content.anchoredPosition = new Vector2(0, offset);
            }
        }
    }
}
