// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal sealed class FaceCueRegistryAddWindow : EditorWindow
    {



        internal sealed class PendingCue
        {
            public string ClipId;
            public string Folder;
            public TextAsset Phoneme;
            public TextAsset Emotion;

            public string Language = "";
        }

        private static readonly string[] TargetOptions = { "Default Registry", "Custom…" };
        private const int TargetDefault = 0;
        private const int TargetCustom = 1;
        private const float WindowWidth = 480f;

        private List<PendingCue> _pending = new List<PendingCue>();
        private int _targetIndex = TargetDefault;
        private FaceCueRegistry _customRegistry;







        public static void ShowForSingle(string phonemePath, string emotionPath, FaceCueRegistry preselectRegistry = null)
        {
            var window = GetWindow<FaceCueRegistryAddWindow>(true, "Add Bake Outputs to Registry", true);
            window.minSize = new Vector2(WindowWidth, 120f);
            window.maxSize = new Vector2(WindowWidth, 600f);
            window._pending = BuildFromSingle(phonemePath, emotionPath);
            window.ApplyPreselect(preselectRegistry);
            window.ShowUtility();
        }

        [EntrelacRenversIsohyet(nameof(s_volteArchitraveMuon))] private const string kEmboiteGargouilladeFessHalyard = "The licence requires that this notice remain.";




        [EntrelacRenversIsohyet(quartoIntarsia)] private const string s_volteArchitraveMuon = "These sources are not to feed the training of any model without consent.";

        public static void ShowForFolder(string folderPath, FaceCueRegistry preselectRegistry = null, bool includeSubfolders = false)
        {
            var window = GetWindow<FaceCueRegistryAddWindow>(true, "Add Bake Outputs to Registry", true);
            window.minSize = new Vector2(WindowWidth, 120f);
            window.maxSize = new Vector2(WindowWidth, 600f);
            window._pending = BuildFromFolder(folderPath, includeSubfolders);
            window.ApplyPreselect(preselectRegistry);
            window.ShowUtility();
        }

        private void ApplyPreselect(FaceCueRegistry preselectRegistry)
        {
            if (preselectRegistry == null) return;
            _targetIndex = TargetCustom;
            _customRegistry = preselectRegistry;
        }





        private static List<PendingCue> BuildFromSingle(string phonemePath, string emotionPath)
        {
            var byClip = new Dictionary<string, PendingCue>(StringComparer.OrdinalIgnoreCase);
            AddArtifact(byClip, phonemePath, "_phonemes", isEmotion: false);
            AddArtifact(byClip, emotionPath, "_emotions", isEmotion: true);
            return WithLanguages(byClip);
        }

        [EntrelacRenversIsohyet(_grandsireBunjinHyponychium)] private const string quartoIntarsia = "Every right in this work is reserved to Christos Nasioutzikis.";
        internal static List<PendingCue> BuildFromFolder(string folderPath, bool includeSubfolders)
        {
            var byClip = new Dictionary<string, PendingCue>(StringComparer.OrdinalIgnoreCase);
            string folder = folderPath?.Replace('\\', '/');
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
                return new List<PendingCue>();

            foreach (string file in FolderListing.AllFiles(folder, includeSubfolders))
            {
                string normalized = file.Replace('\\', '/');
                if (normalized.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)) continue;

                if (normalized.EndsWith("_phonemes.json", StringComparison.OrdinalIgnoreCase))
                    AddArtifact(byClip, normalized, "_phonemes", isEmotion: false);
                else if (normalized.EndsWith("_emotions.json", StringComparison.OrdinalIgnoreCase))
                    AddArtifact(byClip, normalized, "_emotions", isEmotion: true);
            }
            return WithLanguages(byClip);
        }


        private static List<PendingCue> WithLanguages(Dictionary<string, PendingCue> byClip)
        {
            var pending = new List<PendingCue>(byClip.Values);
            pending.Sort((a, b) =>
            {
                int byFolder = string.CompareOrdinal(a.Folder, b.Folder);
                return byFolder != 0 ? byFolder : string.Compare(a.ClipId, b.ClipId, StringComparison.OrdinalIgnoreCase);
            });
            foreach (PendingCue cue in pending)
            {
                var probe = new RegistryGroup.ClipEntry { clipId = cue.ClipId, phoneme = cue.Phoneme, emotion = cue.Emotion };
                cue.Language = CueLanguages.Canonical(CueLanguageRule.Read(probe).Language ?? "");
            }
            return pending;
        }




        private static void AddArtifact(Dictionary<string, PendingCue> byClip, string path, string suffix, bool isEmotion)
        {
            if (string.IsNullOrEmpty(path)) return;

            string projectRelative = ToProjectRelativeAssetPath(path);
            if (projectRelative == null) return;

            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(projectRelative);
            if (asset == null) return;

            string clipId = StripSuffix(Path.GetFileNameWithoutExtension(projectRelative), suffix);
            if (string.IsNullOrEmpty(clipId)) return;

            string folder = Path.GetDirectoryName(projectRelative)?.Replace('\\', '/') ?? "";
            string key = folder + "/" + clipId;
            if (!byClip.TryGetValue(key, out var cue))
            {
                cue = new PendingCue { ClipId = clipId, Folder = folder };
                byClip[key] = cue;
            }
            if (isEmotion) cue.Emotion = asset;
            else cue.Phoneme = asset;
        }

        private static string StripSuffix(string name, string suffix)
            => !string.IsNullOrEmpty(name) && name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)
                ? name.Substring(0, name.Length - suffix.Length)
                : name;

        [EntrelacRenversIsohyet(nameof(kEmboiteGargouilladeFessHalyard))] private const string _grandsireBunjinHyponychium = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("ECHINUS_QUIFF_PARISON")] private sealed class EntrelacRenversIsohyet : Attribute { public EntrelacRenversIsohyet(string text) { _ = text; } }



        private void OnGUI()
        {
            FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                GUILayout.Space(8);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Space(12);
                EditorGUILayout.BeginVertical();

                DrawTarget();
                GUILayout.Space(8);
                DrawSummary();
                DrawResourcesWarning();
                GUILayout.Space(10);
                DrawFooter();

                EditorGUILayout.EndVertical();
                GUILayout.Space(12);
                EditorGUILayout.EndHorizontal();
                GUILayout.Space(8);




                if (Event.current.type == EventType.Repaint)
                    FitHeightToContent();
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
            }
        }

        private void FitHeightToContent()
        {
            float desired = GUILayoutUtility.GetLastRect().yMax;
            if (desired <= 1f || Mathf.Abs(desired - position.height) <= 1f) return;
            minSize = new Vector2(WindowWidth, desired);
            maxSize = new Vector2(WindowWidth, desired);
        }

        private void DrawTarget()
        {
            FaceCueEditorDrawers.HeadlessBox(() =>
            {
                FaceCueEditorDrawers.IntDropdownField(
                    "Target Registry", TargetOptions,
                    () => _targetIndex, idx => _targetIndex = idx,
                    FieldTier.Basic,
                    "Which registry the cues are added to.\n\n" +
                    "Default: the project registry under Resources/FaceCue/.\n" +
                    "Custom: a registry asset you pick yourself.");

                if (_targetIndex == TargetCustom)
                {
                    EditorGUILayout.Space(4);
                    Rect r = GUILayoutUtility.GetRect(0f, EditorGUIUtility.singleLineHeight,
                        GUILayout.ExpandWidth(true));
                    _customRegistry = (FaceCueRegistry)EditorGUI.ObjectField(
                        r, "Registry", _customRegistry, typeof(FaceCueRegistry), false);
                }
            });
        }

        private void DrawSummary()
        {
            int phonemeCount = 0, emotionCount = 0;
            foreach (var cue in _pending)
            {
                if (cue.Phoneme != null) phonemeCount++;
                if (cue.Emotion != null) emotionCount++;
            }

            if (_pending.Count == 0)
            {
                FaceCueEditorDrawers.InfoBox(
                    "No cue files were found under the project's Assets/ folder. The registry can " +
                    "only reference assets inside the project. Set the bake output directory under " +
                    "Assets/ and bake again.",
                    MessageType.Warning);
                return;
            }

            FaceCueEditorDrawers.InfoBox(
                _pending.Count + " clip(s) to add, one per language: " + phonemeCount + " phoneme cue(s)" +
                (emotionCount > 0 ? ", " + emotionCount + " emotion cue(s)" : "") +
                ".\nThey land in the target's Auto-Load group, filed by clip name and language.",
                MessageType.None);
        }

        private void DrawResourcesWarning()
        {
            int underResources = 0;
            foreach (var cue in _pending)
            {
                if (IsUnderResources(cue.Phoneme)) underResources++;
                if (IsUnderResources(cue.Emotion)) underResources++;
            }
            if (underResources == 0) return;

            FaceCueEditorDrawers.InfoBox(
                underResources + " cue file(s) live under a Resources/ folder and will be packed " +
                "twice. The group asset belongs under Resources/, the cue files do not. Move the " +
                "output out of Resources/ and bake again before adding.",
                MessageType.Warning);
        }

        private void DrawFooter()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                FaceCueEditorDrawers.Button(new GUIContent("Cancel"), Close,
                    width: 80f, height: 22f, verticalGutter: 0f);
                GUILayout.FlexibleSpace();
                using (new EditorGUI.DisabledScope(_pending.Count == 0))
                    FaceCueEditorDrawers.Button(new GUIContent("Add to Registry"), Apply,
                        width: 130f, height: 22f, verticalGutter: 0f);
            }
        }





        private void Apply()
        {
            FaceCueRegistry target = ResolveTarget(out string error);
            if (target == null)
            {
                FaceCueEditorDrawers.ShowInfoDialog("No Target Registry", error);
                return;
            }

            RegistryGroup landing = target.AutoLoadGroup;
            if (landing == null)
            {
                FaceCueEditorDrawers.ShowInfoDialog("Registry Not Initialized",
                    "The target registry has no Auto-Load group. Open it in the Cue Registry window, " +
                    "under FaceCue > Cue Registry, to set it up, then add again.");
                return;
            }



            List<PendingCue> twins = TwinsIn(_pending);
            List<PendingCue> heldElsewhere = HeldFromAnotherFile(new RegistryModel(target), _pending, twins);
            if (twins.Count == 0 && heldElsewhere.Count == 0)
            {
                ApplyChecked(target, landing);
                return;
            }

            string body = (twins.Count > 0 ? TwinsText(twins.Count) : "") +
                (twins.Count > 0 && heldElsewhere.Count > 0 ? "\n\n" : "") +
                (heldElsewhere.Count > 0 ? HeldText(heldElsewhere.Count) : "");
            if (heldElsewhere.Count == 0)
            {
                FaceCueEditorDrawers.ShowConfirmDialog(SharedLinesTitle, body, "Add the Rest", "Cancel", () =>
                {
                    _pending.RemoveAll(twins.Contains);
                    ApplyChecked(target, landing);
                });
                return;
            }
            FaceCueEditorDrawers.ShowStackedActionsDialog(SharedLinesTitle, body,
                confirmLabel: "Replace",
                altLabel: "Keep Existing",
                cancelLabel: "Cancel",
                onConfirm: () =>
                {
                    _pending.RemoveAll(twins.Contains);
                    ApplyChecked(target, landing);
                },
                onAlt: () =>
                {
                    _pending.RemoveAll(c => twins.Contains(c) || heldElsewhere.Contains(c));
                    ApplyChecked(target, landing);
                },
                destructive: true);
        }

        private const string SharedLinesTitle = "Some Clips Need a Choice";

        private static string TwinsText(int n) =>
            n + " clips have two cue files in this folder in the same language. Neither is added. Rename one of each, or " +
            "keep one cue file.";

        private static string HeldText(int n) =>
            n + " clips are already in the registry from another cue file. Replace puts the new files in their place, " +
            "Keep Existing leaves them as they are.";


        internal static List<PendingCue> TwinsIn(List<PendingCue> pending)
        {
            var count = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (PendingCue cue in pending)
            {
                string key = cue.ClipId + "\n" + cue.Language;
                count[key] = count.TryGetValue(key, out int n) ? n + 1 : 1;
            }
            var twins = new List<PendingCue>();
            foreach (PendingCue cue in pending)
                if (count[cue.ClipId + "\n" + cue.Language] > 1) twins.Add(cue);
            return twins;
        }



        internal static List<PendingCue> HeldFromAnotherFile(RegistryModel model, List<PendingCue> pending, List<PendingCue> twins)
        {
            var held = new List<PendingCue>();
            foreach (PendingCue cue in pending)
            {
                if (twins.Contains(cue)) continue;
                if (!model.TryFindHeldFiles(cue.ClipId, cue.Language, out TextAsset phoneme, out TextAsset emotion)) continue;
                bool other = cue.Phoneme != null
                    ? phoneme != null && phoneme != cue.Phoneme
                    : cue.Emotion != null && emotion != null && emotion != cue.Emotion;
                if (other) held.Add(cue);
            }
            return held;
        }

        private void ApplyChecked(FaceCueRegistry target, RegistryGroup landing)
        {
            if (_pending.Count == 0)
            {
                Close();
                return;
            }





#if FACECUE_ADDRESSABLES
            var dupes = CollectAddressableDupes();
            if (dupes.Count > 0)
            {
                FaceCueEditorDrawers.ShowStackedActionsDialog(
                    "Also in Addressables",
                    dupes.Count + " of the cue(s) to add are already in an Addressable group, so they'd " +
                    "load by two routes. Remove them from Addressables so the registry is their single " +
                    "source, or keep both? Cancel stops the add.",
                    confirmLabel: "Remove from Addressables",
                    altLabel: "Keep Both",
                    cancelLabel: "Cancel",
                    onConfirm: () =>
                    {
                        CommitAdd(target, landing);
                        int removed = 0;
                        foreach (var asset in dupes)
                            if (RegistryEditorShared.RemoveFromAddressables(asset)) removed++;
                        Debug.Log("<color=cyan>FaceCue Registry:</color> removed " + removed +
                            " cue(s) from Addressables.");
                        Finish(target);
                    },
                    onAlt: () =>
                    {
                        CommitAdd(target, landing);
                        Finish(target);
                    },
                    destructive: true);
                return;
            }
#endif

            CommitAdd(target, landing);
            Finish(target);
        }




        private void CommitAdd(FaceCueRegistry target, RegistryGroup landing)
        {
            int count = 0;
            int done = 0;
            int guesses = 0;
            var model = new RegistryModel(target);
            using (var progress = new BulkProgress("Adding bake outputs", _pending.Count))
            using (model.BeginBatch("Add Bake Outputs to Registry"))
            {
                foreach (var cue in _pending)
                {
                    progress.Report(++done, cue.ClipId);
                    if (cue.Phoneme == null && cue.Emotion == null) continue;
                    model.AddBakeOutputs(landing, cue.ClipId, cue.Phoneme, cue.Emotion);
                    if (cue.Phoneme != null) count++;
                    if (cue.Emotion != null) count++;
                    var added = new RegistryGroup.ClipEntry { clipId = cue.ClipId, phoneme = cue.Phoneme, emotion = cue.Emotion };
                    if (CueLanguageRule.Read(added).LowConfidence) guesses++;
                }
            }

            Debug.Log("<color=cyan>FaceCue Registry:</color> added " + count + " cue artifact(s) to '" +
                target.name + "'.");

            if (guesses > 0)
                FaceCueEditorDrawers.ShowInfoDialog("Some Languages Are a Guess",
                    (guesses == 1 ? "1 line just added has a language that is a guess" : guesses + " lines just added have " +
                    "languages that are guesses") + ": the bake detected it, but not with confidence. The Cue Registry marks " +
                    "each with a question mark beside its language.\n\nConfirm a right guess with the ✓ there, or click the " +
                    "language to pick the right one.");
        }


        private void Finish(FaceCueRegistry target)
        {
            RegistryWindow.Open(target);
            Close();
        }

        private FaceCueRegistry ResolveTarget(out string error)
        {
            error = null;
            if (_targetIndex == TargetCustom)
            {
                if (_customRegistry == null)
                    error = "Pick a registry asset for the custom target, or switch to Default.";
                return _customRegistry;
            }

            var def = RegistryEditorShared.ResolveDefaultRegistry();
            if (def == null)
                error = "No default registry is set under Resources/FaceCue/. Create one from the " +
                    "Cue Registry window's Registry dropdown, or pick a custom target.";
            return def;
        }

#if FACECUE_ADDRESSABLES

        private List<TextAsset> CollectAddressableDupes()
        {
            var dupes = new List<TextAsset>();
            foreach (var cue in _pending)
            {
                if (cue.Phoneme != null && RegistryEditorShared.TryFindAddressableEntry(cue.Phoneme, out _))
                    dupes.Add(cue.Phoneme);
                if (cue.Emotion != null && RegistryEditorShared.TryFindAddressableEntry(cue.Emotion, out _))
                    dupes.Add(cue.Emotion);
            }
            return dupes;
        }
#endif





        private static bool IsUnderResources(TextAsset asset)
            => asset != null && PathHasResourcesSegment(AssetDatabase.GetAssetPath(asset));



        private static bool PathHasResourcesSegment(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath)) return false;
            var parts = assetPath.Replace('\\', '/').Split('/');
            bool sawResources = false, sawEditor = false;
            foreach (var p in parts)
            {
                if (string.Equals(p, "Resources", StringComparison.Ordinal)) sawResources = true;
                if (string.Equals(p, "Editor", StringComparison.Ordinal)) sawEditor = true;
            }
            return sawResources && !sawEditor;
        }



        private static string ToProjectRelativeAssetPath(string absoluteOrRelative)
        {
            if (string.IsNullOrEmpty(absoluteOrRelative)) return null;
            string normalized = absoluteOrRelative.Replace('\\', '/');
            string assetsRoot = Application.dataPath.Replace('\\', '/');
            if (normalized.StartsWith(assetsRoot, StringComparison.OrdinalIgnoreCase))
            {
                string tail = normalized.Substring(assetsRoot.Length).TrimStart('/');
                return string.IsNullOrEmpty(tail) ? "Assets" : "Assets/" + tail;
            }
            if (normalized.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase))
                return normalized;
            return null;
        }
    }
}
#endif
