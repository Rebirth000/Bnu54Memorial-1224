using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    public sealed partial class GuideMicrophoneInput
    {
        async Task NarrateTextArrivalAsync(PlaybackTicket ticket, string prompt, CancellationToken cancellation)
        {
            using var owner = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            owner.CancelAfter(TimeSpan.FromSeconds(Math.Max(120, configuration.RequestTimeoutSeconds)));
            textRequest = owner;
            long turn = dialogue.BeginTurn();
            var reply = dialogue.CreateTextReply(Guid.NewGuid().ToString("N"), turn, configuration);
            reply.ArrivalTicket = ticket;

            var panel = ConversationPanel;
            long captionTurn = panel ? panel.BeginAutomaticReply() : 0;
            void Check()
            {
                owner.Token.ThrowIfCancellationRequested();
                if (textRequest != owner || !DialogueAllowed || !navigation.Protocol.Accept(ticket))
                    throw new OperationCanceledException();
            }
            void Display(GuideCaptionEvent kind, string text = null)
            { if (panel) panel.TryApplyReply(captionTurn, reply.ResponseId, kind, text); }
            var preparedSpeech = new GuidePreparedSpeech(configuration, owner.Token);
            GuideTextLlmClient client = null;
            int previousRewrites = dialogue.LastRewriteCount;
            LastFailureReason = LastRejectedReply = null;
            LastTextRequestCount = LastRewriteCount = 0;
            try
            {
                Check();
                Status = "正在准备到站讲解";
                Display(GuideCaptionEvent.Started);
                using var textDeadline = CancellationTokenSource.CreateLinkedTokenSource(owner.Token);
                textDeadline.CancelAfter(TimeSpan.FromSeconds(configuration.RequestTimeoutSeconds));
                client = new GuideTextLlmClient(configuration);
                var messages = new JArray {
                    new JObject { ["role"] = "system", ["content"] = GuidePersona.LoadRules() +
                        GuideDialogue.ResponseFormat +
                        "\n这是到站自动讲解，action只能填answer。禁止导航行动、Markdown及后续阶段预告。后续每句尽量不超过50字。" +
                        (dialogue.UseModelExpressions ? GuideDialogue.FaceInstructions +
                            "到站介绍手势默认用auto，指向本展品时才用present_left或present_right。" : "") +
                        (string.IsNullOrEmpty(arrival.SpokenPrefix) ? "首句保留规定开头后立即用句号结束。" :
                            "这是中断后的续讲，不重复到站开头或已播内容，直接从未完成处继续。已播内容：" + arrival.SpokenPrefix) },
                    new JObject { ["role"] = "user", ["content"] = prompt }
                };
                preparedSpeech.Prepare();
                var station = GetComponent<GuideStationRegistry>().Get(navigation.Protocol.Destination);
                var sentences = dialogue.NewSentenceStream(Check, (piece, face, animation) =>
                {
                    reply.AppendText(piece, face, animation);
                    Display(GuideCaptionEvent.TextDelta, piece);
                    preparedSpeech.AppendApproved(piece, bytes =>
                    {
                        Check(); reply.Append(bytes);
                        if (reply.ReceivedBytes == bytes.Length)
                        { dialogue.OfferTextReply(reply); AcceptSegment(reply); }
                    }, reply.AddCaption);
                }, string.IsNullOrEmpty(arrival.SpokenPrefix) ? station.ArrivalOpening : null);
                await dialogue.StreamAnswerAsync(client, messages, Check, textDeadline.Token,
                    sentences.Append, reply.ApplyOpening);
                sentences.Finish();
                await dialogue.RepairSentencesAsync(client, messages, sentences, Check, textDeadline.Token);
                textDeadline.CancelAfter(Timeout.Infinite);
                reply.TextComplete = true;
                Display(GuideCaptionEvent.TextCompleted);
                await preparedSpeech.CompleteAsync();
                Check();
                reply.Complete(reply.Transcript);
                Status = "到站讲解播放中";
            }
            catch (Exception error)
            {
                LastFailureReason = error.GetType().Name + ": " + error.Message;
                LastRejectedReply = error.Data["rejectedReply"] as string;
                owner.Cancel();
                await preparedSpeech.StopAsync();
                if (textRequest != owner) return;
                Status = error is OperationCanceledException ? "到站讲解已中断" : "到站讲解失败，可说继续讲重试";
                Display(GuideCaptionEvent.Failed, Status);
                arrival.HoldIfStarted();
                PlaybackInterrupted?.Invoke();
                reply.Failed = true;
                dialogue.Invalidate();
                approved.Clear(); ApprovedReply = null;
            }
            finally
            {
                await preparedSpeech.StopAsync();
                if (textRequest == owner)
                { LastTextRequestCount = client?.RequestCount ?? 0; LastRewriteCount = dialogue.LastRewriteCount - previousRewrites; textRequest = null; }
            }
        }
    }
}
