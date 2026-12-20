// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Sentis.Manifest;
using FaceCueDrawers = Firecrest.Systems.FaceCue.Editor.FaceCueEditorDrawers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{





    internal sealed class PhonemeCueBakerSetupWindow : EditorWindow
    {




        [MenuItem("Tools/FaceCue/Cue Baker Tools/Setup", priority = 40)]
        public static void Open()
        {
            var win = GetWindow<PhonemeCueBakerSetupWindow>("Cue Baker Setup");
            win.minSize = new Vector2(640, 480);
            win.Show();
        }





        [KengaiMezair(nameof(SkeinVoluteScupper))] private const string hachureGraticule = "This may not be resold or redistributed on its own, in any form.";
        public static void OpenAtPerformance()
        {
            EditorPrefs.SetBool(EditorPrefsPerfExpandedKey, true);
            var win = GetWindow<PhonemeCueBakerSetupWindow>("Cue Baker Setup");
            win.minSize = new Vector2(640, 480);



            win._scroll.y = float.MaxValue;
            win.Show();
            win.Repaint();
        }






        public static void OpenAtPack(string packId)
        {
            EditorPrefs.SetBool(EditorPrefsPackExpandedKeyPrefix + packId, true);
            var win = GetWindow<PhonemeCueBakerSetupWindow>("Cue Baker Setup");
            win.minSize = new Vector2(640, 480);
            win._focusPackId = packId;
            win.RefreshStatus(packId);
            win.Show();
            win.Repaint();
        }





        private const string EditorPrefsLegacyExpandedKey =
            "Firecrest.FaceCue.Baker.Setup.LegacyModelsExpanded";



        private string _focusPackId;
        private readonly Dictionary<string, float> _packCardTop = new();

        private const string EditorPrefsPerfExpandedKey =
            "Firecrest.FaceCue.Baker.Setup.PerfSectionExpanded";
        private const string EditorPrefsDiagnosticsExpandedKey =
            "Firecrest.FaceCue.Baker.Setup.DiagnosticsSectionExpanded";
        private const string EditorPrefsPackExpandedKeyPrefix =
            "Firecrest.FaceCue.Baker.Setup.PackExpanded.";

        private ManifestFetcherModelAssetResolver _manifestResolver;
        private DiskModelAssetResolver _diskResolver;
        private string _initError;



        private string _activeModelPackId;
        private CancellationTokenSource _activeCts;
        private DownloadProgress _activeProgress;


        [KengaiMezair(VellumKettlestitch)] private const string SkeinVoluteScupper = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("CASSIOPEIA_LATTICINO")] private sealed class KengaiMezair : Attribute { public KengaiMezair(string text) { _ = text; } }

        private bool _phonemizerDownloading;
        private float _phonemizerProgress;
        private CancellationTokenSource _phonemizerCts;
        private const string EditorPrefsPhonemizerUrlKey =
            "Firecrest.FaceCue.Baker.Setup.PhonemizerUrl";
        private const string EditorPrefsPhonemizerExpandedKey =
            "Firecrest.FaceCue.Baker.Setup.PhonemizerExpanded";



        private bool _jaTokenizerDownloading;
        private float _jaTokenizerProgress;
        private CancellationTokenSource _jaTokenizerCts;
        private const string EditorPrefsJaTokenizerUrlKey =
            "Firecrest.FaceCue.Baker.Setup.JaTokenizerUrl";
        private const string EditorPrefsJaTokenizerExpandedKey =
            "Firecrest.FaceCue.Baker.Setup.JaTokenizerExpanded";



        private struct RowStatusEntry
        {
            public CacheStatus Status;
            public string Detail;

            public bool HasUpdate;
            public string InstalledTag;
            public string AvailableTag;
        }
        private readonly Dictionary<string, RowStatusEntry> _rowStatus = new();

        private Vector2 _scroll;





        private void OnEnable()
        {
            titleContent = new GUIContent("Cue Baker Setup");
            try
            {
                _diskResolver = new DiskModelAssetResolver();
                _manifestResolver = new ManifestFetcherModelAssetResolver();
                _initError = null;
                RefreshBundledPacks();
                RefreshAllStatus();
            }
            catch (Exception ex)
            {
                _initError = $"{ex.GetType().Name}: {ex.Message}";
                FaceCueConsole.Error(
                    "Cue Baker Setup Could Not Open.",
                    "An error stopped the window while it read which models are installed, so it shows the error " +
                    "instead of the model cards. Reimport the FaceCue package if this stays. The error is below.\n\n" + ex,
                    null);
            }
        }

        private void OnDisable()
        {


            try { _activeCts?.Cancel(); } catch {  }
            _activeCts?.Dispose();
            _activeCts = null;
        }





        private void OnGUI()
        {
            using var __tierBypass = Firecrest.Systems.FaceCue.Editor.FaceCueTierState.GateBypass();
            using var __sectionBypass = Firecrest.Systems.FaceCue.Editor.FaceCueSectionState.OverrideBypass();
            FaceCueDrawers.BeginThemedInspector(isCustomEditor: false);
            try
            {
                FaceCueDrawers.WindowHeader(
                    "Cue Baker - Setup",
                    "Model assets are downloaded once on demand, SHA256-verified, " +
                    "and cached in the app cache folder. Each row is a model pack, " +
                    "and several recognizers can share one pack and its cache.");


                if (!BakerPlatformSupport.IsSupported)
                {
                    if (FaceCueDrawers.DrawPlayModeLockedOverlay(BakerPlatformSupport.LockTitle, BakerPlatformSupport.LockBody,
                            BakerPlatformSupport.UnlockTitle, BakerPlatformSupport.UnlockBody))
                    {
                        BakerPlatformSupport.UnlockForSession();
                        Repaint();
                    }
                    return;
                }

                if (_initError != null)
                {
                    FaceCueDrawers.InfoBox(
                        "[FCR-0017] The baker's setup data could not be loaded, so no model packs " +
                        "can be downloaded or cached. Please report this code to the developer for " +
                        "investigation, with the detail below.\n\n" + _initError,
                        MessageType.Error);
                    return;
                }

                DrawAllFoldersRow();
                EditorGUILayout.Space(4);

                _scroll = EditorGUILayout.BeginScrollView(_scroll);
                try
                {
                    foreach (var pair in _manifestResolver.Manifest.ModelPacks)
                    {
                        EditorGUILayout.BeginVertical();
                        DrawModelPackSection(pair.Key, pair.Value);
                        EditorGUILayout.EndVertical();
                        if (Event.current.type == EventType.Repaint)
                            _packCardTop[pair.Key] = GUILayoutUtility.GetLastRect().y;
                        EditorGUILayout.Space(4);
                    }

                    EditorGUILayout.Space(4);
                    DrawFallbackPhonemizerSection();
                    EditorGUILayout.Space(4);
                    DrawJaTokenizerSection();
                }
                finally
                {
                    EditorGUILayout.EndScrollView();
                }


                if (_focusPackId != null && Event.current.type == EventType.Repaint
                    && _packCardTop.TryGetValue(_focusPackId, out float focusTop))
                {
                    _scroll.y = focusTop;
                    _focusPackId = null;
                    Repaint();
                }

                EditorGUILayout.Space(4);

                float chromeHeight = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
                float gutter = FaceCueDrawers.RowVerticalPadding;

                using (new EditorGUI.DisabledScope(_activeModelPackId != null))
                {
                    FaceCueDrawers.Button(
                        new GUIContent("Refresh All",
                            "Re-check cache status for every model pack."),
                        RefreshAllStatus,
                        height: chromeHeight, verticalGutter: gutter);
                }

                EditorGUILayout.Space(6);
                DrawPerformanceSettingsSection();
                DrawDiagnosticsSettingsSection();
                DrawLegacyModelsSection();
            }
            finally
            {
                FaceCueDrawers.EndThemedInspector(isCustomEditor: false);
            }
        }





        private void DrawModelPackSection(string packId, ModelPackEntry pack)
        {
            var status = _rowStatus.TryGetValue(packId, out var s)
                ? s
                : new RowStatusEntry { Status = CacheStatus.NotCached, Detail = "(unchecked)" };

            string title = PackTitle(packId, pack);

            string prefsKey = EditorPrefsPackExpandedKeyPrefix + packId;
            bool expanded = EditorPrefs.GetBool(prefsKey, true);
            bool prevExpanded = expanded;

            FaceCueDrawers.Section(title, ref expanded, () =>
                DrawModelPackBody(packId, pack, status));

            if (expanded != prevExpanded)
                EditorPrefs.SetBool(prefsKey, expanded);
        }



        private static string PackTitle(string packId, ModelPackEntry pack)
            => pack == null || string.IsNullOrEmpty(pack.DisplayName) ? packId : pack.DisplayName;



        private HashSet<string> _bundledPackIds = new HashSet<string>(StringComparer.Ordinal);

        private void RefreshBundledPacks()
        {
            BundledModelAssetResolver.ForgetRoot();
            _bundledPackIds = new HashSet<string>(
                BundledModelAssetResolver.BundledPackIds(), StringComparer.Ordinal);
        }

        [KengaiMezair(_culletToponymZwischenschach)] private const string VellumKettlestitch = "These sources belong to their author, Christos Nasioutzikis.";



        private void DrawPackSourceRow(string packId, bool useBundled, float chromeHeight, float gutter)
        {
            EditorGUILayout.BeginHorizontal();
            try
            {
                EditorGUILayout.LabelField("Source", GUILayout.Width(EditorGUIUtility.labelWidth));

                using (new EditorGUI.DisabledScope(useBundled))
                {
                    FaceCueDrawers.Button(
                        new GUIContent("Bundled",
                            "Use the copy that shipped inside the asset. Nothing to download."),
                        () => SetPackSource(packId, true),
                        width: 110f, height: chromeHeight, verticalGutter: gutter);
                }

                using (new EditorGUI.DisabledScope(!useBundled))
                {
                    FaceCueDrawers.Button(
                        new GUIContent("Downloaded",
                            "Ignore the bundled copy and use the download cache instead, so this " +
                            "pack can be updated independently of the asset."),
                        () => SetPackSource(packId, false),
                        width: 120f, height: chromeHeight, verticalGutter: gutter);
                }

                GUILayout.FlexibleSpace();
            }
            finally
            {
                EditorGUILayout.EndHorizontal();
            }
        }




        private void RemoveBundledPack(string packId)
        {
            string assetPath = BundledModelAssetResolver.PackAssetPath(packId);
            if (string.IsNullOrEmpty(assetPath))
            {
                return;
            }

            ModelPackEntry pack = _manifestResolver.Manifest.GetPack(packId);
            FaceCueDrawers.ShowConfirmDialog(
                $"Delete the Bundled '{PackTitle(packId, pack)}'?",
                $"This pack (~{FormatBytes(PackTotalBytes(pack))}) " +
                $"shipped inside the asset and lives at:\n{assetPath}\n\n" +
                "Deleting it frees the disk, but unlike a downloaded pack it cannot be fetched again " +
                "from this card, only by re-importing the FaceCue package. The pack falls back to " +
                "the download cache, which you can download later.",
                confirmLabel: "Delete",
                cancelLabel: "Cancel",
                onConfirm: () =>
                {
                    if (!AssetDatabase.DeleteAsset(assetPath))
                    {
                        FaceCueConsole.Error(
                            "Bundled Model Not Deleted.",
                            "Unity refused to delete " + FaceCueConsole.Value(assetPath) + ", so the model is still " +
                            "installed. Check that the file is not read-only or held by version control, then try again.",
                            null);
                        return;
                    }

                    AssetDatabase.Refresh();
                    RefreshBundledPacks();
                    _manifestResolver?.ForgetSessionVerification(packId);
                    RefreshStatus(packId);
                    Debug.Log($"[Cue Baker Setup] Removed bundled pack '{packId}'. " +
                        "Download it from this card, or re-import the asset to restore the bundled copy.");
                    Repaint();
                },
                destructive: true);
        }

        private void SetPackSource(string packId, bool useBundled)
        {
            BundledModelAssetResolver.SetUseBundled(packId, useBundled);
            _manifestResolver?.ForgetSessionVerification(packId);
            RefreshStatus(packId);
        }

        private void DrawModelPackBody(string packId, ModelPackEntry pack, RowStatusEntry status)
        {
            float chromeHeight = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
            float gutter = FaceCueDrawers.RowVerticalPadding;





            var riderLanguages = GetRiderLanguages(packId);
            string ridersValue = riderLanguages.Count == 0
                ? "(none registered)"
                : string.Join(", ", riderLanguages);
            FaceCueDrawers.ReadOnlyTextRow("Used by", ridersValue, FieldTier.Basic);





            if (_bundledPackIds.Contains(packId))
            {
                bool useBundled = BundledModelAssetResolver.UseBundled(packId);
                DrawPackSourceRow(packId, useBundled, chromeHeight, gutter);

                if (useBundled)
                {
                    FaceCueDrawers.ReadOnlyTextRow(
                        "Status", $"✓ Ready  (bundled with the asset, {FormatBytes(PackTotalBytes(pack))})",
                        FieldTier.Basic);
                    FaceCueDrawers.ReadOnlyTextRow(
                        "Bundled dir",
                        System.IO.Path.Combine(BundledModelAssetResolver.BundledRoot ?? "", packId)
                            .Replace('\\', '/'),
                        FieldTier.Basic);

                    EditorGUILayout.Space(2);
                    EditorGUILayout.BeginHorizontal();
                    try
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Remove",
                                "Delete the bundled copy from this project to reclaim the disk. " +
                                "Unlike a downloaded pack this cannot be re-fetched from the card, " +
                                "only by re-importing the FaceCue package."),
                            () => RemoveBundledPack(packId),
                            width: 90f, height: chromeHeight, verticalGutter: gutter);
                        GUILayout.FlexibleSpace();
                    }
                    finally
                    {
                        EditorGUILayout.EndHorizontal();
                    }
                    return;
                }
            }




            long sizeBytes = PackTotalBytes(pack);
            string sizeStr = FormatBytes(sizeBytes);
            string cacheLabel = status.Status switch
            {
                CacheStatus.Verified  => $"✓ Ready  ({sizeStr})",
                CacheStatus.Corrupted => $"✗ Corrupted ({status.Detail})",
                _                      => $"⚠ Not downloaded  (~{sizeStr} required)",
            };
            FaceCueDrawers.ReadOnlyTextRow("Cache", cacheLabel, FieldTier.Basic);




            bool hasUpdate = status.HasUpdate;
            bool updateRequired = hasUpdate && pack.UpdateRequired;
            string installedTag = status.InstalledTag ?? "";
            string availableTag = status.AvailableTag ?? "";
            if (!string.IsNullOrEmpty(availableTag) || hasUpdate)
            {
                string versionLabel;
                if (hasUpdate)
                    versionLabel = $"{(string.IsNullOrEmpty(installedTag) ? "(older)" : installedTag)} " +
                                   $"→ {availableTag}  (update {(updateRequired ? "required" : "available")})";
                else
                    versionLabel = status.Status == CacheStatus.Verified
                        ? $"{availableTag}  (installed)"
                        : availableTag;
                FaceCueDrawers.ReadOnlyTextRow("Version", versionLabel, FieldTier.Basic);
            }

            if (updateRequired)
            {
                FaceCueDrawers.InfoBox(
                    FaceCueLegacyModels.Allowed
                        ? "This update is required. Allow Legacy Models is on, so the tools keep running on the " +
                          "installed release, without what the update fixes. Update to get the fix."
                        : "This update is required. Tools that use this pack stop and ask before they run on the " +
                          "installed release. Update to keep working.",
                    MessageType.Warning);
            }

            FaceCueDrawers.ReadOnlyTextRow(
                "Cache Folder",
                _manifestResolver.Cache.GetCacheDir(packId),
                FieldTier.Basic);

            EditorGUILayout.Space(2);


            DrawActionButtons(packId, pack, status, hasUpdate, availableTag, chromeHeight, gutter);


            if (string.Equals(_activeModelPackId, packId, StringComparison.Ordinal))
            {
                FaceCueDrawers.ProgressBar(
                    _activeProgress.Fraction,
                    BuildProgressLabel(_activeProgress));
            }
        }

        private void DrawActionButtons(string packId, ModelPackEntry pack, RowStatusEntry status,
            bool hasUpdate, string availableTag, float chromeHeight, float gutter)
        {
            bool busy = (_activeModelPackId != null);
            bool cached = status.Status == CacheStatus.Verified
                || status.Status == CacheStatus.Corrupted || hasUpdate;

            EditorGUILayout.BeginHorizontal();
            try
            {
                using (new EditorGUI.DisabledScope(busy))
                {
                    if (hasUpdate)
                    {




                        string updateLabel = string.IsNullOrEmpty(availableTag)
                            ? "Update" : $"Update → {availableTag}";
                        FaceCueDrawers.Button(
                            new GUIContent(updateLabel,
                                "Fetch the newer release. Only the changed files are downloaded, so " +
                                "the large model files are kept. A failed fetch leaves the cache as it is."),
                            () => UpdatePack(packId),
                            width: 150f, height: chromeHeight, verticalGutter: gutter);
                    }
                    else if (status.Status == CacheStatus.Verified)
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Re-verify",
                                "Check that every downloaded file is complete and undamaged, against the checksum it was published with."),
                            () => ReVerify(packId),
                            width: 100f, height: chromeHeight, verticalGutter: gutter);
                        FaceCueDrawers.Button(
                            new GUIContent("Re-download",
                                "Delete the cached copy and download the pack again."),
                            () => ReDownload(packId),
                            width: 110f, height: chromeHeight, verticalGutter: gutter);
                    }
                    else if (status.Status == CacheStatus.Corrupted)
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Re-download",
                                "Delete the cached copy and download the pack again."),
                            () => ReDownload(packId),
                            width: 110f, height: chromeHeight, verticalGutter: gutter);
                    }
                    else
                    {
                        FaceCueDrawers.Button(
                            new GUIContent($"Download ({FormatBytes(PackTotalBytes(pack))})",
                                "Download the pack's model files from the URLs in the manifest, " +
                                "checking each one against its SHA256 as it arrives."),
                            () => StartDownload(packId),
                            width: 170f, height: chromeHeight, verticalGutter: gutter);
                    }




                    if (cached)
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Remove",
                                "Delete this pack's downloaded cache. It goes back to Not downloaded, " +
                                "and you can download it again from this card."),
                            () => RemovePack(packId),
                            width: 90f, height: chromeHeight, verticalGutter: gutter);
                    }
                }


                using (new EditorGUI.DisabledScope(
                    _activeModelPackId == null ||
                    !string.Equals(_activeModelPackId, packId, StringComparison.Ordinal)))
                {
                    FaceCueDrawers.Button(
                        new GUIContent("Cancel",
                            "Stop the download running for this pack."),
                        CancelDownload,
                        width: 80f, height: chromeHeight, verticalGutter: gutter);
                }


                Rect gearRect = GUILayoutUtility.GetRect(
                    chromeHeight, chromeHeight,
                    GUILayout.Width(chromeHeight), GUILayout.Height(chromeHeight));
                Rect capturedRect = gearRect;
                FaceCueDrawers.Button(
                    gearRect,
                    new GUIContent("⚙", "Manifest entry details, and where this pack downloads to."),
                    () => PhonemeCueBakerSetupRowPopup.Show(this, packId, capturedRect),
                    height: chromeHeight, verticalGutter: gutter);

                GUILayout.FlexibleSpace();
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }

        private static string BuildProgressLabel(DownloadProgress p)
        {
            if (p.BytesTotal <= 0)
                return $"Downloading: {FormatBytes(p.BytesDownloaded)}";
            return
                $"Downloading: {FormatBytes(p.BytesDownloaded)} / {FormatBytes(p.BytesTotal)} " +
                FormattableString.Invariant($"({p.Fraction * 100f:F0}%, {FormatBytes((long)p.BytesPerSecond)}/s)");
        }





        private void DrawFallbackPhonemizerSection()
        {



            if (!FaceCueVisibility.FallbackPhonemizerCardVisible) return;

#pragma warning disable CS0162
            bool expanded = EditorPrefs.GetBool(EditorPrefsPhonemizerExpandedKey, true);
            bool prevExpanded = expanded;
            FaceCueDrawers.Section("Fallback Phonemizer", ref expanded, DrawFallbackPhonemizerBody);
            if (expanded != prevExpanded)
                EditorPrefs.SetBool(EditorPrefsPhonemizerExpandedKey, expanded);
#pragma warning restore CS0162
        }

        private void DrawFallbackPhonemizerBody()
        {
            float chromeHeight = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
            float gutter = FaceCueDrawers.RowVerticalPadding;

            FaceCueDrawers.InfoBox(
                "Optional. Works out the pronunciation of words the recognizer does not know. Bakes " +
                "run without it, and those words simply get no cues. Downloads on demand, and is " +
                "never shipped in your game.",
                MessageType.Info);

            bool available = PhonemizerBackendFetcher.IsAvailable();
            string statusLabel = available
                ? "✓ Ready"
                : "⚠ Not downloaded  (optional, for unknown words)";
            FaceCueDrawers.ReadOnlyTextRow("Status", statusLabel, FieldTier.Basic);
            FaceCueDrawers.ReadOnlyTextRow("Cache Folder", PhonemizerBackendFetcher.CacheDir, FieldTier.Basic);



            string url = EditorPrefs.GetString(
                EditorPrefsPhonemizerUrlKey, PhonemizerBackendFetcher.DefaultDownloadUrl);
            using (new EditorGUI.DisabledScope(_phonemizerDownloading))
            {
                EditorGUILayout.LabelField("Download URL", EditorStyles.miniBoldLabel);
                string newUrl = EditorGUILayout.DelayedTextField(url);
                if (!string.Equals(newUrl, url, StringComparison.Ordinal))
                    EditorPrefs.SetString(EditorPrefsPhonemizerUrlKey, newUrl);
            }

            EditorGUILayout.Space(2);

            EditorGUILayout.BeginHorizontal();
            try
            {
                using (new EditorGUI.DisabledScope(_phonemizerDownloading))
                {
                    if (available)
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Re-download", "Delete the cached copy and download it again."),
                            StartFallbackPhonemizerReDownload,
                            width: 110f, height: chromeHeight, verticalGutter: gutter);
                        FaceCueDrawers.Button(
                            new GUIContent("Remove",
                                "Delete the downloaded fallback phonemizer cache. Fully unloads after an editor " +
                                "restart if it was already used this session."),
                            RemoveFallbackPhonemizer,
                            width: 90f, height: chromeHeight, verticalGutter: gutter);
                    }
                    else
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Download (~19 MB)",
                                "Download the phonemizer, check it against its SHA256, and unpack it into the cache."),
                            StartFallbackPhonemizerDownload,
                            width: 170f, height: chromeHeight, verticalGutter: gutter);
                    }
                }

                using (new EditorGUI.DisabledScope(!_phonemizerDownloading))
                {
                    FaceCueDrawers.Button(
                        new GUIContent("Cancel", "Stop the download that is running."),
                        CancelFallbackPhonemizerDownload,
                        width: 80f, height: chromeHeight, verticalGutter: gutter);
                }

                GUILayout.FlexibleSpace();
            }
            finally { EditorGUILayout.EndHorizontal(); }

            if (_phonemizerDownloading)
                FaceCueDrawers.ProgressBar(_phonemizerProgress,
                    FormattableString.Invariant($"Fallback phonemizer: {_phonemizerProgress * 100f:F0}%"));
        }

        private async void StartFallbackPhonemizerDownload()
        {
            if (_phonemizerDownloading)
            {
                FaceCueConsole.Warning(
                    "Download Already Running.",
                    "The Fallback Phonemizer is already downloading, so a second download did not start. Wait for it " +
                    "to finish.",
                    null);
                return;
            }

            string url = EditorPrefs.GetString(
                EditorPrefsPhonemizerUrlKey, PhonemizerBackendFetcher.DefaultDownloadUrl);

            string expectedSha = string.Equals(url, PhonemizerBackendFetcher.DefaultDownloadUrl, StringComparison.Ordinal)
                ? PhonemizerBackendFetcher.DefaultSha256
                : null;

            _phonemizerDownloading = true;
            _phonemizerProgress = 0f;
            _phonemizerCts = new CancellationTokenSource();
            var progress = new Progress<float>(f => { _phonemizerProgress = f; Repaint(); });

            DownloadOutcome outcome = null;
            try
            {
                outcome = await PhonemizerBackendFetcher.EnsureDownloadedAsync(
                    url, expectedSha, progress, _phonemizerCts.Token);
            }
            catch (Exception ex)
            {

                outcome = DownloadOutcome.Fail($"{ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                _phonemizerDownloading = false;
                _phonemizerCts?.Dispose();
                _phonemizerCts = null;

                PhonemizerDataPathResolver.Reset();
                Repaint();
            }

            if (outcome != null)
            {
                if (outcome.Success)
                    Debug.Log($"[Cue Baker Setup] fallback phonemizer: {outcome.Detail}");
                else if (outcome.Cancelled)
                    Debug.Log("[Cue Baker Setup] fallback phonemizer: cancelled");
                else
                    FaceCueConsole.Error(
                        "Fallback Phonemizer Download Failed.",
                        "The download did not finish, so the Fallback Phonemizer is not installed. Check the internet " +
                        "connection and download it again. The download reported: " + FaceCueConsole.Value(outcome.Detail),
                        null);
            }
        }

        private void StartFallbackPhonemizerReDownload()
        {
            PhonemizerBackendFetcher.DropCache();
            PhonemizerDataPathResolver.Reset();
            StartFallbackPhonemizerDownload();
        }

        private void RemoveFallbackPhonemizer()
        {
            PhonemizerBackendFetcher.DropCache();
            PhonemizerDataPathResolver.Reset();
            Repaint();

            Debug.Log("[Cue Baker Setup] Fallback phonemizer cache removed. Restart the editor to fully " +
                "unload it if it was already used this session.");
        }

        private void CancelFallbackPhonemizerDownload()
        {
            try { _phonemizerCts?.Cancel(); } catch {  }
        }





        private void DrawJaTokenizerSection()
        {




            if (!FaceCueVisibility.JaTokenizerCardVisible) return;

#pragma warning disable CS0162
            bool expanded = EditorPrefs.GetBool(EditorPrefsJaTokenizerExpandedKey, true);
            bool prevExpanded = expanded;
            FaceCueDrawers.Section("Japanese Tokenizer", ref expanded, DrawJaTokenizerBody);
            if (expanded != prevExpanded)
                EditorPrefs.SetBool(EditorPrefsJaTokenizerExpandedKey, expanded);
#pragma warning restore CS0162
        }

        private void DrawJaTokenizerBody()
        {
            float chromeHeight = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
            float gutter = FaceCueDrawers.RowVerticalPadding;

            FaceCueDrawers.InfoBox(
                "FaceCue carries its own Japanese tokenizer, so Japanese bakes need nothing here. This " +
                "downloads a different build from the URL below, for testing.",
                MessageType.Info);

            bool available = JaTokenizerFetcher.IsAvailable();
            string statusLabel = available ? "✓ Ready" : "Not downloaded";
            FaceCueDrawers.ReadOnlyTextRow("Status", statusLabel, FieldTier.Basic);
            FaceCueDrawers.ReadOnlyTextRow("Cache Folder", JaTokenizerFetcher.CacheDir, FieldTier.Basic);




            string url = EditorPrefs.GetString(EditorPrefsJaTokenizerUrlKey, string.Empty);
            using (new EditorGUI.DisabledScope(_jaTokenizerDownloading))
            {
                EditorGUILayout.LabelField("Download URL", EditorStyles.miniBoldLabel);
                string newUrl = EditorGUILayout.DelayedTextField(url);
                if (!string.Equals(newUrl, url, StringComparison.Ordinal))
                    EditorPrefs.SetString(EditorPrefsJaTokenizerUrlKey, newUrl);
            }

            EditorGUILayout.Space(2);

            EditorGUILayout.BeginHorizontal();
            try
            {
                using (new EditorGUI.DisabledScope(_jaTokenizerDownloading))
                {
                    if (available)
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Re-download", "Delete the cached copy and download it again from the URL."),
                            StartJaTokenizerReDownload,
                            width: 110f, height: chromeHeight, verticalGutter: gutter);
                        FaceCueDrawers.Button(
                            new GUIContent("Remove",
                                "Delete the downloaded tokenizer. If it was already used this session, it " +
                                "stays loaded until the editor restarts."),
                            RemoveJaTokenizer,
                            width: 90f, height: chromeHeight, verticalGutter: gutter);
                    }
                    else
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Download (~70 KB)",
                                "Download the tokenizer from the URL, check it against its SHA256, and unpack it " +
                                "into the cache folder."),
                            StartJaTokenizerDownload,
                            width: 170f, height: chromeHeight, verticalGutter: gutter);
                    }
                }

                using (new EditorGUI.DisabledScope(!_jaTokenizerDownloading))
                {
                    FaceCueDrawers.Button(
                        new GUIContent("Cancel", "Stop the download that is running."),
                        CancelJaTokenizerDownload,
                        width: 80f, height: chromeHeight, verticalGutter: gutter);
                }

                GUILayout.FlexibleSpace();
            }
            finally { EditorGUILayout.EndHorizontal(); }

            if (_jaTokenizerDownloading)
                FaceCueDrawers.ProgressBar(_jaTokenizerProgress,
                    FormattableString.Invariant($"Japanese tokenizer: {_jaTokenizerProgress * 100f:F0}%"));
        }

        private async void StartJaTokenizerDownload()
        {
            if (_jaTokenizerDownloading)
            {
                FaceCueConsole.Warning(
                    "Download Already Running.",
                    "The Japanese Tokenizer is already downloading, so a second download did not start. Wait for it " +
                    "to finish.",
                    null);
                return;
            }

            string url = EditorPrefs.GetString(
                EditorPrefsJaTokenizerUrlKey, JaTokenizerFetcher.DefaultDownloadUrl);

            string expectedSha = string.Equals(url, JaTokenizerFetcher.DefaultDownloadUrl, StringComparison.Ordinal)
                ? JaTokenizerFetcher.DefaultSha256
                : null;

            _jaTokenizerDownloading = true;
            _jaTokenizerProgress = 0f;
            _jaTokenizerCts = new CancellationTokenSource();
            var progress = new Progress<float>(f => { _jaTokenizerProgress = f; Repaint(); });

            DownloadOutcome outcome = null;
            try
            {
                outcome = await JaTokenizerFetcher.EnsureDownloadedAsync(
                    url, expectedSha, progress, _jaTokenizerCts.Token);
            }
            catch (Exception ex)
            {

                outcome = DownloadOutcome.Fail($"{ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                _jaTokenizerDownloading = false;
                _jaTokenizerCts?.Dispose();
                _jaTokenizerCts = null;

                if (JaTokenizerFetcher.IsAvailable()) JaTokenizerLoader.TryRegister();
                Repaint();
            }

            if (outcome != null)
            {
                if (outcome.Success)
                    Debug.Log($"[Cue Baker Setup] JA tokenizer: {outcome.Detail}");
                else if (outcome.Cancelled)
                    Debug.Log("[Cue Baker Setup] JA tokenizer: cancelled");
                else
                    FaceCueConsole.Error(
                        "Japanese Tokenizer Download Failed.",
                        "The download did not finish, so the Japanese Tokenizer is not installed. Check the internet " +
                        "connection and download it again. The download reported: " + FaceCueConsole.Value(outcome.Detail),
                        null);
            }
        }

        private void StartJaTokenizerReDownload()
        {
            JaTokenizerFetcher.DropCache();
            StartJaTokenizerDownload();
        }

        private void RemoveJaTokenizer()
        {
            JaTokenizerFetcher.DropCache();
            Repaint();

            Debug.Log("[Cue Baker Setup] JA tokenizer cache removed. Restart the editor to fully " +
                "unload the adapter if it was already used this session.");
        }

        private void CancelJaTokenizerDownload()
        {
            try { _jaTokenizerCts?.Cancel(); } catch {  }
        }





        [KengaiMezair(nameof(hachureGraticule))] private const string _culletToponymZwischenschach = "The binaries alongside this code are not to be disassembled.";


        private const float SetupSectionLabelWidth = 260f;

        private void DrawPerformanceSettingsSection()
        {
            bool expanded = EditorPrefs.GetBool(EditorPrefsPerfExpandedKey, false);
            bool prevExpanded = expanded;
            float prevLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = SetupSectionLabelWidth;

            FaceCueDrawers.Section("Performance", ref expanded, () =>
            {
                FaceCueDrawers.Field<bool>(
                    "Parallel pitch analysis",
                    () => EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsParallelProsodyKey, true),
                    v =>
                    {
                        bool current = EditorPrefs.GetBool(
                            PhonemeCueBakerWindow.EditorPrefsParallelProsodyKey, true);
                        if (v == current) return;
                        EditorPrefs.SetBool(
                            PhonemeCueBakerWindow.EditorPrefsParallelProsodyKey, v);
                    },
                    FieldTier.Expert,
                    tooltip: "Runs the pitch analysis across your CPU cores, which is about twice " +
                             "as fast on a long clip and gives exactly the same result. Turn it off " +
                             "if background threads cause trouble in your editor.");

                FaceCueDrawers.Field<bool>(
                    "Parallel loudness analysis",
                    () => EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsParallelIntensityKey, true),
                    v =>
                    {
                        bool current = EditorPrefs.GetBool(
                            PhonemeCueBakerWindow.EditorPrefsParallelIntensityKey, true);
                        if (v == current) return;
                        EditorPrefs.SetBool(
                            PhonemeCueBakerWindow.EditorPrefsParallelIntensityKey, v);
                    },
                    FieldTier.Expert,
                    tooltip: "Runs the per-cue loudness analysis across your CPU cores, which saves " +
                             "far more time than the pitch pass on a long clip and gives exactly the " +
                             "same result. Turn it off if background threads cause trouble in your " +
                             "editor.");

                FaceCueDrawers.Field<bool>(
                    "Reuse working memory",
                    () => EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsBufferPoolKey, true),
                    v =>
                    {
                        bool current = EditorPrefs.GetBool(
                            PhonemeCueBakerWindow.EditorPrefsBufferPoolKey, true);
                        if (v == current) return;
                        EditorPrefs.SetBool(
                            PhonemeCueBakerWindow.EditorPrefsBufferPoolKey, v);
                    },
                    FieldTier.Expert,
                    tooltip: "Reuses the working memory the pitch and loudness passes need, instead " +
                             "of asking for fresh memory every time. That keeps the editor's memory " +
                             "steadier while the parallel work runs, and the result is exactly the same.");


                if (BakerPlatformSupport.ModelMemorySettingsRunHere)
                {
                    FaceCueDrawers.Field<bool>(
                        "Lower model memory use",
                        () => BakerNativeMemory.SeparateLargeBlocks,
                        v => BakerNativeMemory.SeparateLargeBlocks = v,
                        FieldTier.Expert,
                        tooltip: "Lowers the memory the editor needs while a model is loaded, and gives " +
                                 "that memory back as soon as the model is unloaded. Turn it off if it " +
                                 "causes trouble in your editor. Turning it off takes effect the next " +
                                 "time the editor starts.");

                    FaceCueDrawers.Field<bool>(
                        "Return unused memory",
                        () => BakerNativeMemory.TrimAfterModels,
                        v => BakerNativeMemory.TrimAfterModels = v,
                        FieldTier.Expert,
                        tooltip: "Gives memory the editor no longer needs back to your computer each " +
                                 "time a model loads or unloads. Turn it off if it causes trouble in " +
                                 "your editor.");
                }


                bool offerThreaded = FaceCueVisibility.DeveloperSurfacesVisible;
                FaceCueDrawers.IntDropdownField(
                    "Batch execution mode",
                    offerThreaded
                        ? new[] { "Sequential", "Synchronous", "Threaded (Experimental)" }
                        : new[] { "Sequential", "Synchronous" },
                    () => (int)PhonemeCueBakerWindow.ResolveBatchMode(),
                    v => EditorPrefs.SetInt(PhonemeCueBakerWindow.EditorPrefsBatchModeKey, v),
                    FieldTier.Expert,
                    tooltip: "How batch mode works through its clips.\n\n" +
                             "Sequential: hands control back between clips, so the editor stays " +
                             "responsive and the batch can be cancelled. It pauses while the editor " +
                             "is in the background.\n" +
                             "Synchronous: keeps going while the editor is in the background, and " +
                             "freezes the editor for the whole batch.\n" +
                             (offerThreaded ? "Threaded: bakes on a background thread.\n" : "") +
                             "\nThe note below the picker describes the selected mode in full.");

                var batchMode = PhonemeCueBakerWindow.ResolveBatchMode();
                if (batchMode == PhonemeCueBakerWindow.BatchExecutionMode.Synchronous)
                {
                    FaceCueDrawers.InfoBox(
                        "Synchronous bakes the whole batch without handing control back, so it " +
                        "keeps going when the editor is in the background.\n\n" +
                        "The trade-off: the editor is frozen for the whole batch and " +
                        "Cancel won't respond. Only each clip's own progress bar " +
                        "updates. Best when you'll leave a bake running unattended.",
                        MessageType.Warning);
                }
                else if (batchMode == PhonemeCueBakerWindow.BatchExecutionMode.Threaded)
                {
                    FaceCueDrawers.InfoBox(
                        "Threaded bakes clips on a background thread so the editor stays " +
                        "interactive.\n\n" +
                        "Experimental: on most projects only the first clip succeeds and the " +
                        "rest fail. Use Sequential or Synchronous unless you are testing this " +
                        "path.",
                        MessageType.Warning);
                }
                else
                {
                    FaceCueDrawers.InfoBox(
                        "Sequential hands control back to the editor between clips, so the window " +
                        "stays responsive and Cancel takes effect between clips. The current clip " +
                        "finishes first.\n\n" +
                        "Trade-off: the batch pauses whenever the editor loses focus and resumes " +
                        "when you return to it, so an unattended bake stalls unless you turn on " +
                        "Keep editor awake during batch below.",
                        MessageType.Warning);

                    FaceCueDrawers.Field<bool>(
                        "Keep editor awake during batch",
                        () => EditorPrefs.GetBool(PhonemeCueBakerThrottle.KeepEditorAwakeKey, false),
                        v =>
                        {
                            bool current = EditorPrefs.GetBool(
                                PhonemeCueBakerThrottle.KeepEditorAwakeKey, false);
                            if (v == current) return;
                            EditorPrefs.SetBool(PhonemeCueBakerThrottle.KeepEditorAwakeKey, v);
                        },
                        FieldTier.Expert,
                        tooltip: "Holds the editor at full speed while a Sequential batch bakes, so " +
                                 "it keeps advancing through clips when you tab away instead of " +
                                 "pausing until focus returns. The editor goes back to normal when " +
                                 "the batch ends.");

                    if (EditorPrefs.GetBool(PhonemeCueBakerThrottle.KeepEditorAwakeKey, false))
                    {
                        FaceCueDrawers.InfoBox(
                            "Keep awake stops the editor from pausing a Sequential batch while " +
                            "it's in the background. The batch finishes whether or not the window " +
                            "has focus.\n\n" +
                            "Trade-off: the editor runs at full speed for the length of the bake, " +
                            "using more CPU and never idling, and your Interaction Mode preference " +
                            "is temporarily switched to No Throttling. It's restored when the batch " +
                            "ends, and also on the next editor launch if a bake ever crashes part " +
                            "way through.",
                            MessageType.Warning);
                    }
                }
            });

            if (expanded != prevExpanded)
                EditorPrefs.SetBool(EditorPrefsPerfExpandedKey, expanded);
            EditorGUIUtility.labelWidth = prevLabelWidth;
        }

        private void DrawDiagnosticsSettingsSection()
        {
            bool expanded = EditorPrefs.GetBool(EditorPrefsDiagnosticsExpandedKey, false);
            bool prevExpanded = expanded;
            float prevLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = SetupSectionLabelWidth;

            FaceCueDrawers.Section("Diagnostics", ref expanded, () =>
            {
                FaceCueDrawers.Field<bool>(
                    "Log per-stage bake timings",
                    () => EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsBakeTimingKey, false),
                    v =>
                    {
                        bool current = EditorPrefs.GetBool(
                            PhonemeCueBakerWindow.EditorPrefsBakeTimingKey, false);
                        if (v == current) return;
                        EditorPrefs.SetBool(
                            PhonemeCueBakerWindow.EditorPrefsBakeTimingKey, v);
                    },
                    FieldTier.Expert,
                    tooltip: "Every bake logs how long it took in total. With this on, the log also " +
                             "breaks that total down stage by stage, and a _bake_timing.json file is " +
                             "written beside each cue file. Useful when you are tuning a long bake.");

                FaceCueDrawers.Field<bool>(
                    "Emit diagnostic logs during bake",
                    () => EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsEmitDiagnosticsKey, false),
                    v =>
                    {
                        bool current = EditorPrefs.GetBool(
                            PhonemeCueBakerWindow.EditorPrefsEmitDiagnosticsKey, false);
                        if (v == current) return;
                        EditorPrefs.SetBool(
                            PhonemeCueBakerWindow.EditorPrefsEmitDiagnosticsKey, v);
                    },
                    FieldTier.Expert,
                    tooltip: "With this on, each bake also writes a timestamped " +
                             "FaceCueBaker_Diagnostics_<date> folder under the output folder. It holds " +
                             "a per-clip log of how every cue was worked out, including any " +
                             "approximations that were made, and a bake_info.json.\n\n" +
                             "Send that folder along with a report about a shape that looks wrong, " +
                             "and it can be opened directly. The Bake button turns yellow and says " +
                             "so while this is on.");

                FaceCueDrawers.Field<bool>(
                    "Log TTS model lifecycle",
                    () => EditorPrefs.GetBool(TtsAudioGenerator.LifecycleLogPrefKey, false),
                    v =>
                    {
                        bool current = EditorPrefs.GetBool(TtsAudioGenerator.LifecycleLogPrefKey, false);
                        if (v == current) return;
                        EditorPrefs.SetBool(TtsAudioGenerator.LifecycleLogPrefKey, v);
                    },
                    FieldTier.Expert,
                    tooltip: "With this on, the shared TTS model reports what it is doing to the " +
                             "Console: loading, switching provider, freeing, and how many tools are " +
                             "using it. Useful when the model cache that Synthesize Speech, Create Voice and " +
                             "Convert Speech share behaves unexpectedly.");


                if (EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsEmitDiagnosticsKey, false))
                {
                    FaceCueDrawers.Field<bool>(
                        "Custom diagnostics folder",
                        () => EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirEnabledKey, false),
                        v =>
                        {
                            bool current = EditorPrefs.GetBool(
                                PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirEnabledKey, false);
                            if (v == current) return;
                            EditorPrefs.SetBool(
                                PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirEnabledKey, v);
                        },
                        FieldTier.Expert,
                        tooltip: "Writes the diagnostics folder into a folder you pick. " +
                                 "Off, it goes under the bake's output folder.");

                    if (EditorPrefs.GetBool(PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirEnabledKey, false))
                    {
                        FaceCueDrawers.FieldWithButton<string>(
                            "Diagnostics folder",
                            () => EditorPrefs.GetString(PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirKey, ""),
                            v =>
                            {
                                v = TtsEditorPaths.StripWrappingQuotes(v);
                                if (v == EditorPrefs.GetString(PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirKey, "")) return;
                                EditorPrefs.SetString(PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirKey, v);
                            },
                            new GUIContent("…", "Pick a diagnostics folder."),
                            () =>
                            {
                                string seed = EditorPrefs.GetString(PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirKey, "");
                                if (string.IsNullOrEmpty(seed)) seed = Application.dataPath;
                                string picked = EditorUtility.OpenFolderPanel("Select diagnostics folder", seed, "");
                                if (!string.IsNullOrEmpty(picked))
                                    EditorPrefs.SetString(PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirKey, picked);
                            },
                            FieldTier.Expert,
                            tooltip: "Where the FaceCueBaker_Diagnostics_<timestamp> folder is created. " +
                                     "Empty falls back to the bake's output folder.",
                            selectionKey: "FCD:bakerSetup:diagnosticsDir",
                            useSquareButton: true,
                            folderDropEnabled: true,
                            invalid: !TtsEditorPaths.IsUsable(EditorPrefs.GetString(
                                PhonemeCueBakerWindow.EditorPrefsDiagnosticsCustomDirKey, "")));
                    }
                }
            });

            if (expanded != prevExpanded)
                EditorPrefs.SetBool(EditorPrefsDiagnosticsExpandedKey, expanded);
            EditorGUIUtility.labelWidth = prevLabelWidth;
        }










        private (string recognizerId, string language) GetProxyForPack(string packId)
        {
            foreach (var pair in _manifestResolver.Manifest.Recognizers)
            {

                if (string.Equals(pair.Value.ModelPack, packId, StringComparison.Ordinal))
                    return (pair.Key, "");


                if (pair.Value.ModelPackOverrides != null)
                {
                    foreach (var ov in pair.Value.ModelPackOverrides)
                    {
                        if (string.Equals(ov.Value, packId, StringComparison.Ordinal))
                            return (pair.Key, ov.Key);
                    }
                }
            }


            return (packId, "");
        }













        private List<string> GetRiderLanguages(string packId)
        {
            var rider = new List<string>();
            foreach (var (code, label, _) in BakerLanguageRegistry.Languages)
            {
                foreach (var pair in _manifestResolver.Manifest.Recognizers)
                {
                    if (!RecognizerSelection.IsSelectedFor(pair.Key, code)) continue;
                    if (!string.Equals(pair.Value.ResolveModelPack(code), packId,
                            StringComparison.Ordinal)) continue;
                    rider.Add(label);
                    break;
                }
            }
            return rider;
        }




        private List<string> GetRiders(string packId)
        {
            var riders = new List<string>();
            foreach (var pair in _manifestResolver.Manifest.Recognizers)
            {
                if (string.Equals(pair.Value.ModelPack, packId, StringComparison.Ordinal))
                {
                    riders.Add(pair.Key);
                    continue;
                }


                if (pair.Value.ModelPackOverrides != null)
                {
                    foreach (var ov in pair.Value.ModelPackOverrides)
                    {
                        if (string.Equals(ov.Value, packId, StringComparison.Ordinal))
                        {
                            riders.Add($"{pair.Key} ({ov.Key})");
                            break;
                        }
                    }
                }
            }
            riders.Sort(StringComparer.Ordinal);
            return riders;
        }





        private async void StartDownload(string packId)
        {
            DownloadOutcome outcome = await DownloadPackAsync(packId);
            if (outcome == null || !outcome.Success) return;

            ModelPackEntry pack = _manifestResolver?.Manifest.GetPack(packId);
            if (pack?.Companions == null) return;
            foreach (string companion in pack.Companions)
            {
                if (!DownloadFolderStore.Has(companion) && DownloadFolderStore.Has(packId))
                    DownloadFolderStore.Set(companion, DownloadFolderStore.Get(packId));
                RefreshStatus(companion);
                if (_rowStatus.TryGetValue(companion, out RowStatusEntry row) && row.Status == CacheStatus.Verified)
                    continue;
                DownloadOutcome companionOutcome = await DownloadPackAsync(companion);
                if (companionOutcome == null || !companionOutcome.Success) return;
            }
        }


        private async Task<DownloadOutcome> DownloadPackAsync(string packId)
        {
            if (_activeModelPackId != null)
            {
                FaceCueConsole.Warning(
                    "Download Already Running.",
                    "Cue Baker Setup downloads one model at a time, and " + FaceCueConsole.Value(_activeModelPackId) +
                    " is downloading, so " + FaceCueConsole.Value(packId) + " did not start. Download it when the " +
                    "first one finishes.",
                    null);
                return null;
            }

            _activeModelPackId = packId;
            _activeCts = new CancellationTokenSource();
            _activeProgress = new DownloadProgress(packId, packId, 0, 0, 0);

            var progress = new Progress<DownloadProgress>(p =>
            {
                _activeProgress = p;
                Repaint();
            });

            DownloadOutcome outcome = null;
            try
            {
                outcome = await _manifestResolver.EnsurePackDownloadedAsync(
                    packId, progress, _activeCts.Token);
            }
            catch (Exception ex)
            {

                outcome = DownloadOutcome.Fail($"{ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                _activeModelPackId = null;
                _activeCts?.Dispose();
                _activeCts = null;
                RefreshStatus(packId);
                Repaint();
            }

            if (outcome != null)
            {
                if (outcome.Success)
                    Debug.Log($"[Cue Baker Setup] {packId}: {outcome.Detail}");
                else if (outcome.Cancelled)
                    Debug.Log($"[Cue Baker Setup] {packId}: cancelled");
                else
                    FaceCueConsole.Error(
                        "Model " + FaceCueConsole.Value(packId) + " Download Failed.",
                        "The download did not finish, so the model is not installed. Check the internet connection and " +
                        "download it again. The download reported: " + FaceCueConsole.Value(outcome.Detail),
                        null);
            }
            return outcome;
        }

        private void DrawLegacyModelsSection()
        {
            bool expanded = EditorPrefs.GetBool(EditorPrefsLegacyExpandedKey, false);
            bool prevExpanded = expanded;
            float prevLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = SetupSectionLabelWidth;

            FaceCueDrawers.Section("Legacy Models", ref expanded, () =>
            {
                FaceCueDrawers.Field<bool>(
                    "Allow Legacy Models",
                    () => FaceCueLegacyModels.Allowed,
                    v =>
                    {
                        if (v == FaceCueLegacyModels.Allowed) return;
                        FaceCueLegacyModels.Allowed = v;
                    },
                    FieldTier.Basic,
                    tooltip: "Lets the tools keep running on a model pack whose required update you haven't " +
                             "downloaded yet. They run the installed release as it is, without what the update " +
                             "fixes.\n\n" +
                             "Off, a tool that finds a pack out of date stops and asks you to update it first.");

                if (FaceCueLegacyModels.Allowed)
                {
                    FaceCueDrawers.InfoBox(
                        "Legacy models are allowed, so an out-of-date pack runs as it is instead of asking for " +
                        "its update. Turn this off once your packs are up to date.",
                        MessageType.Warning);
                }
            });

            if (expanded != prevExpanded)
                EditorPrefs.SetBool(EditorPrefsLegacyExpandedKey, expanded);
            EditorGUIUtility.labelWidth = prevLabelWidth;
        }

        private void CancelDownload()
        {
            try { _activeCts?.Cancel(); } catch {  }
        }

        private void ReVerify(string packId)
        {
            CacheStatus status;
            string detail;
            try
            {
                EditorUtility.DisplayProgressBar(
                    "Cue Baker Setup",
                    $"Re-verifying {packId}, checking every file…",
                    0.5f);
                status = _manifestResolver.ReVerifyPack(packId, out detail);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
            _rowStatus[packId] = MakeRowStatus(packId, status, detail);
            string emoji = status switch
            {
                CacheStatus.Verified => "✓",
                CacheStatus.Corrupted => "✗",
                _ => "⚠",
            };
            Debug.Log($"[Cue Baker Setup] {packId} re-verify: {emoji} {detail}");
            Repaint();
        }

        private void ReDownload(string packId)
        {
            FaceCueModelCacheRegistry.ClearPack(packId);
            _manifestResolver.DropPackCache(packId);
            RefreshStatus(packId);
            StartDownload(packId);
        }






        private void UpdatePack(string packId)
        {

            FaceCueModelCacheRegistry.ClearPack(packId);
            _manifestResolver.InvalidatePackVerification(packId);
            RefreshStatus(packId);
            StartDownload(packId);
        }





        private void RemovePack(string packId)
        {
            FaceCueModelCacheRegistry.ClearPack(packId);
            _manifestResolver.DropPackCache(packId);
            RefreshStatus(packId);
            Debug.Log($"[Cue Baker Setup] Removed cached pack '{packId}'. " +
                "Re-download from this card to restore it.");
            Repaint();
        }








        private void DrawAllFoldersRow()
        {
            float chromeHeight = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
            float gutter = FaceCueDrawers.RowVerticalPadding;

            int customCount = CountCustomPacks();
            FaceCueDrawers.ReadOnlyTextRow(
                "Download folders",
                customCount == 0
                    ? "Default app cache. Set a custom folder per pack from the ⚙ on its card"
                    : $"{customCount} pack(s) on a custom folder, set per pack from the ⚙ on its card",
                FieldTier.Basic);

            EditorGUILayout.BeginHorizontal();
            try
            {
                using (new EditorGUI.DisabledScope(_activeModelPackId != null))
                {
                    FaceCueDrawers.Button(
                        new GUIContent("Set all folders…",
                            "Point every pack at one folder. Each pack still keeps its own " +
                            "per-pack setting and can be changed or reset individually."),
                        SetAllFolders,
                        width: 130f, height: chromeHeight, verticalGutter: gutter);
                    using (new EditorGUI.DisabledScope(customCount == 0))
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Reset all",
                                "Revert every pack to the default app cache."),
                            ResetAllFolders,
                            width: 90f, height: chromeHeight, verticalGutter: gutter);
                    }
                }
                GUILayout.FlexibleSpace();
            }
            finally { EditorGUILayout.EndHorizontal(); }
        }

        private int CountCustomPacks()
        {
            int n = 0;
            foreach (string id in _manifestResolver.Manifest.ModelPacks.Keys)
                if (DownloadFolderStore.Has(id)) n++;
            return n;
        }








        internal void AddPackFilesManually(string packId)
        {
            string packTitle = PackTitle(packId, _manifestResolver.Manifest.GetPack(packId));
            string folder = EditorUtility.OpenFolderPanel(
                $"Folder with the downloaded files for '{packTitle}'", "", "");
            if (string.IsNullOrEmpty(folder)) return;

            ManualAddResult result;
            try
            {
                result = _manifestResolver.AddPackFilesFromFolder(packId, folder,
                    (file, index, count) => EditorUtility.DisplayProgressBar(
                        "Adding files manually",
                        $"Verifying {file}  ({index}/{count})",
                        count > 0 ? (float)index / count : 0f));
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            RefreshStatus(packId);
            Repaint();
            EditorUtility.DisplayDialog($"Add Files Manually: {packTitle}", BuildManualAddSummary(result), "OK");
        }



        internal void OpenPackCacheFolder(string packId)
        {
            string dir = _manifestResolver.Cache.GetCacheDir(packId);
            Directory.CreateDirectory(dir);
            EditorUtility.RevealInFinder(dir);
        }

        private static string BuildManualAddSummary(ManualAddResult r)
        {
            var lines = new List<string> { $"Added {r.Added.Count} of {r.Total} file(s)." };
            if (r.AlreadyPresent.Count > 0)
                lines.Add($"Already present: {r.AlreadyPresent.Count}.");
            if (r.Mismatched.Count > 0)
                lines.Add($"Didn't match, re-download: {string.Join(", ", r.Mismatched)}.");
            if (r.NotFound.Count > 0)
                lines.Add($"Not found in that folder: {string.Join(", ", r.NotFound)}.");
            if (r.Total > 0 && r.Complete)
                lines.Add("\nThis pack is complete.");
            return string.Join("\n", lines);
        }



        internal void SetPackFolder(string packId)
        {
            string current = DownloadFolderStore.Get(packId);
            string seed = string.IsNullOrEmpty(current)
                ? (Path.GetDirectoryName(Application.dataPath) ?? "")
                : current;
            string picked = EditorUtility.OpenFolderPanel($"Download folder for '{packId}'", seed, "");
            if (string.IsNullOrEmpty(picked)) return;

            string oldDir = PackCacheDir(current, packId);
            string newDir = PackCacheDir(picked, packId);
            if (PathsEqual(oldDir, newDir)) return;

            long bytes = PackCacheBytes(current, packId);
            if (!Directory.Exists(oldDir))
            {
                ApplyPackFolder(packId, picked);
                return;
            }

            FaceCueDrawers.ShowTripleActionDialog(
                $"Move '{packId}' to the new folder?",
                $"This pack (~{FormatBytes(bytes)}) is cached in:\n{oldDir}\n\n" +
                "Move it to the new folder (no re-download), delete it and start fresh there, or " +
                "leave it where it is. Leaving it keeps the files on disk but stops FaceCue " +
                "tracking them, so nothing here will point at them and the new folder starts empty.",
                topLabel: "Leave",
                confirmLabel: "Move",
                destructiveLabel: "Delete",
                cancelLabel: "Cancel",
                onTop: () => ApplyPackFolder(packId, picked),
                onConfirm: () => { MovePackCache(packId, current, picked); ApplyPackFolder(packId, picked); },
                onDestructive: () => { DeletePackCache(packId, current); ApplyPackFolder(packId, picked); });
        }


        internal void ResetPackFolder(string packId)
        {
            string current = DownloadFolderStore.Get(packId);
            if (string.IsNullOrWhiteSpace(current)) return;
            string oldDir = PackCacheDir(current, packId);
            long bytes = PackCacheBytes(current, packId);
            if (!Directory.Exists(oldDir))
            {
                ApplyPackFolder(packId, "");
                return;
            }

            FaceCueDrawers.ShowTripleActionDialog(
                $"Delete '{packId}' from the custom folder?",
                $"This pack (~{FormatBytes(bytes)}) is cached in:\n{oldDir}\n\n" +
                "Resetting to the default app cache can delete it, or leave it where it is. " +
                "Leaving it keeps the files on disk but stops FaceCue tracking them. Either way " +
                "the default cache starts empty and you can re-download later.",
                topLabel: "Leave",
                confirmLabel: null,
                destructiveLabel: "Delete",
                cancelLabel: "Cancel",
                onTop: () => ApplyPackFolder(packId, ""),
                onConfirm: null,
                onDestructive: () => { DeletePackCache(packId, current); ApplyPackFolder(packId, ""); });
        }



        private void SetAllFolders()
        {
            string picked = EditorUtility.OpenFolderPanel(
                "Download folder for all packs", Path.GetDirectoryName(Application.dataPath) ?? "", "");
            if (string.IsNullOrEmpty(picked)) return;

            var packIds = new List<string>(_manifestResolver.Manifest.ModelPacks.Keys);
            long bytes = 0;
            int cached = 0;
            foreach (string id in packIds)
            {
                string from = DownloadFolderStore.Get(id);
                if (PathsEqual(PackCacheDir(from, id), PackCacheDir(picked, id))) continue;
                if (Directory.Exists(PackCacheDir(from, id))) { cached++; bytes += PackCacheBytes(from, id); }
            }

            if (cached == 0)
            {
                foreach (string id in packIds) DownloadFolderStore.Set(id, picked);
                AfterFolderChange();
                return;
            }

            FaceCueDrawers.ShowTripleActionDialog(
                "Move all cached models to the new folder?",
                $"{cached} pack(s) (~{FormatBytes(bytes)}) are cached elsewhere. Move them into the " +
                "new folder (no re-download), delete them and start fresh there, or leave them " +
                "where they are. Leaving them keeps the files on disk but stops FaceCue tracking " +
                "them, so nothing here will point at them and the new folder starts empty.",
                topLabel: "Leave All",
                confirmLabel: "Move All",
                destructiveLabel: "Delete All",
                cancelLabel: "Cancel",
                onTop: () =>
                {
                    foreach (string id in packIds) DownloadFolderStore.Set(id, picked);
                    AfterFolderChange();
                },
                onConfirm: () =>
                {
                    foreach (string id in packIds) { MovePackCache(id, DownloadFolderStore.Get(id), picked); DownloadFolderStore.Set(id, picked); }
                    AfterFolderChange();
                },
                onDestructive: () =>
                {
                    foreach (string id in packIds) { DeletePackCache(id, DownloadFolderStore.Get(id)); DownloadFolderStore.Set(id, picked); }
                    AfterFolderChange();
                });
        }

        private void ResetAllFolders()
        {
            var packIds = new List<string>(_manifestResolver.Manifest.ModelPacks.Keys);
            long bytes = 0;
            int cached = 0;
            foreach (string id in packIds)
            {
                string from = DownloadFolderStore.Get(id);
                if (string.IsNullOrWhiteSpace(from)) continue;
                if (Directory.Exists(PackCacheDir(from, id))) { cached++; bytes += PackCacheBytes(from, id); }
            }

            if (cached == 0)
            {
                foreach (string id in packIds) DownloadFolderStore.Clear(id);
                AfterFolderChange();
                return;
            }

            FaceCueDrawers.ShowTripleActionDialog(
                "Delete all custom-folder caches and reset?",
                $"{cached} pack(s) (~{FormatBytes(bytes)}) are cached in custom folders. Resetting to " +
                "the default app cache can delete them, or leave them where they are. Leaving them " +
                "keeps the files on disk but stops FaceCue tracking them. Either way the default " +
                "cache starts empty and you can re-download later.",
                topLabel: "Leave All",
                confirmLabel: null,
                destructiveLabel: "Delete All",
                cancelLabel: "Cancel",
                onConfirm: null,
                onTop: () =>
                {
                    foreach (string id in packIds) DownloadFolderStore.Clear(id);
                    AfterFolderChange();
                },
                onDestructive: () =>
                {
                    foreach (string id in packIds)
                    {
                        string from = DownloadFolderStore.Get(id);
                        if (!string.IsNullOrWhiteSpace(from)) DeletePackCache(id, from);
                        DownloadFolderStore.Clear(id);
                    }
                    AfterFolderChange();
                });
        }






        private void ApplyPackFolder(string packId, string folder)
        {
            DownloadFolderStore.Set(packId, folder);
            _manifestResolver.ForgetSessionVerification(packId);
            RefreshStatus(packId);
            Repaint();
        }

        private void AfterFolderChange()
        {
            _manifestResolver.ForgetAllSessionVerification();
            RefreshAllStatus();
            Repaint();
        }

        private static bool PathsEqual(string a, string b)
        {
            try { return string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase); }
            catch { return string.Equals(a, b, StringComparison.OrdinalIgnoreCase); }
        }


        private static string PackCacheDir(string folder, string packId)
            => Path.Combine(ManifestFetcherModelAssetResolver.CacheRootFor(folder), packId);

        private static long PackCacheBytes(string folder, string packId)
        {
            string dir = PackCacheDir(folder, packId);
            if (!Directory.Exists(dir)) return 0;
            long bytes = 0;
            foreach (string f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
            {
                try { bytes += new FileInfo(f).Length; } catch {  }
            }
            return bytes;
        }




        private static void MovePackCache(string packId, string fromFolder, string toFolder)
        {
            string src = PackCacheDir(fromFolder, packId);
            string dest = PackCacheDir(toFolder, packId);
            if (!Directory.Exists(src) || PathsEqual(src, dest)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(dest) ?? dest);
            try
            {
                if (Directory.Exists(dest)) Directory.Delete(dest, recursive: true);
                Directory.Move(src, dest);
            }
            catch (IOException)
            {
                CopyDirRecursive(src, dest);
                try { Directory.Delete(src, recursive: true); } catch {  }
            }
        }

        private static void DeletePackCache(string packId, string folder)
        {
            string dir = PackCacheDir(folder, packId);
            try { if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true); }
            catch (IOException ex)
            {
                FaceCueConsole.Warning(
                    "Downloaded Model Not Fully Deleted.",
                    "Some files in " + FaceCueConsole.Value(dir) + " could not be deleted, so they still take disk " +
                    "space. Close any program using them, then delete the folder by hand. The system reported: " +
                    FaceCueConsole.Value(ex.Message),
                    null);
            }
        }

        private static void CopyDirRecursive(string from, string to)
        {
            Directory.CreateDirectory(to);
            foreach (string f in Directory.GetFiles(from))
                File.Copy(f, Path.Combine(to, Path.GetFileName(f)), overwrite: true);
            foreach (string d in Directory.GetDirectories(from))
                CopyDirRecursive(d, Path.Combine(to, Path.GetFileName(d)));
        }





        internal void RefreshAllStatus()
        {
            if (_manifestResolver == null) return;
            _rowStatus.Clear();
            foreach (var pair in _manifestResolver.Manifest.ModelPacks)
                RefreshStatus(pair.Key);
            Repaint();
        }



        private RowStatusEntry MakeRowStatus(string packId, CacheStatus status, string detail)
        {
            bool hasUpdate = _manifestResolver.TryGetPackUpdate(
                packId, out string installedTag, out string availableTag);
            return new RowStatusEntry
            {
                Status = status,
                Detail = detail,
                HasUpdate = hasUpdate,
                InstalledTag = installedTag,
                AvailableTag = availableTag,
            };
        }

        internal void RefreshStatus(string packId)
        {
            if (_manifestResolver == null) return;



            bool dialogOpen = false;
            Action onSlowStart = () =>
            {
                if (dialogOpen) return;
                dialogOpen = true;
                EditorUtility.DisplayProgressBar(
                    "Cue Baker Setup",
                    $"Verifying {packId}, checking the downloaded files…",
                    0.5f);
            };
            try
            {
                var status = _manifestResolver.GetPackStatus(packId, out string detail, onSlowStart);
                _rowStatus[packId] = MakeRowStatus(packId, status, detail);
            }
            catch (Exception ex)
            {
                _rowStatus[packId] = new RowStatusEntry
                {
                    Status = CacheStatus.NotCached,
                    Detail = $"{ex.GetType().Name}: {ex.Message}",
                };
            }
            finally
            {
                if (dialogOpen) EditorUtility.ClearProgressBar();
            }
        }





        internal ManifestFetcherModelAssetResolver ManifestResolver => _manifestResolver;
        internal DiskModelAssetResolver DiskResolver => _diskResolver;

        internal List<string> GetRidersInternal(string packId) => GetRiders(packId);




        internal static long PackTotalBytes(ModelPackEntry pack)
        {
            long total = 0;
            foreach (AssetEntry a in pack.ResolveAssets()) total += a.SizeBytes;
            return total;
        }

        internal static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            double kb = bytes / 1024.0;
            if (kb < 1024) return FormattableString.Invariant($"{kb:F1} KB");
            double mb = kb / 1024.0;
            if (mb < 1024) return FormattableString.Invariant($"{mb:F1} MB");
            double gb = mb / 1024.0;
            return FormattableString.Invariant($"{gb:F2} GB");
        }
    }






    internal sealed class PhonemeCueBakerSetupRowPopup : EditorWindow
    {
        private PhonemeCueBakerSetupWindow _owner;
        private string _packId;
        private Vector2 _scroll;
        private static GUIStyle _urlLinkStyle;

        public static void Show(PhonemeCueBakerSetupWindow owner, string packId, Rect buttonRect)
        {
            var popup = CreateInstance<PhonemeCueBakerSetupRowPopup>();
            popup._owner = owner;
            popup._packId = packId;
            popup.titleContent = new GUIContent("⚙  " + packId);
            Vector2 size = new Vector2(520, 380);
            Rect screen = GUIUtility.GUIToScreenRect(buttonRect);
            popup.position = new Rect(screen.x - size.x - 4, screen.y, size.x, size.y);
            popup.ShowUtility();
        }

        private void OnGUI()
        {
            if (_owner == null || _owner.ManifestResolver == null) { Close(); return; }
            var pack = _owner.ManifestResolver.Manifest.GetPack(_packId);
            if (pack == null) { Close(); return; }
            using var __tierBypass = Firecrest.Systems.FaceCue.Editor.FaceCueTierState.GateBypass();
            using var __sectionBypass = Firecrest.Systems.FaceCue.Editor.FaceCueSectionState.OverrideBypass();

            float chromeHeight = EditorGUIUtility.singleLineHeight + FaceCueDrawers.FieldHeightPadding;
            float gutter = FaceCueDrawers.RowVerticalPadding;

            EditorGUILayout.Space(4);
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            try
            {
                FaceCueDrawers.Title("Manifest entry", pack.DisplayName, withLine: true);
                FaceCueDrawers.ReadOnlyTextRow("Pack id", _packId, FieldTier.Advanced);
                FaceCueDrawers.ReadOnlyTextRow(
                    "Release tag",
                    string.IsNullOrEmpty(pack.ReleaseTag) ? "(none)" : pack.ReleaseTag,
                    FieldTier.Advanced);

                var riders = _owner.GetRidersInternal(_packId);
                FaceCueDrawers.ReadOnlyTextRow(
                    "Riders",
                    riders.Count == 0 ? "(none)" : string.Join(", ", riders),
                    FieldTier.Advanced);



                foreach (var (asset, path) in _owner.ManifestResolver.Cache.GetAssets(_packId))
                {
                    bool present = File.Exists(path) && new FileInfo(path).Length == asset.SizeBytes;
                    DrawAssetBlock(asset, present);
                }

                EditorGUILayout.Space(6);

                FaceCueDrawers.Title("Manual Install",
                    "If a download stalls or is blocked, get each file from its URL above, keeping " +
                    "the original filenames, then use Add manually and point at that folder. Every " +
                    "file is checked against the manifest before it's copied in, so a wrong or " +
                    "incomplete file is rejected.",
                    withLine: true);

                EditorGUILayout.BeginHorizontal();
                try
                {
                    FaceCueDrawers.Button(
                        new GUIContent("Add manually…",
                            "Import this pack's files from a folder you downloaded them to."),
                        () => _owner.AddPackFilesManually(_packId),
                        width: 150f, height: chromeHeight, verticalGutter: gutter);
                    FaceCueDrawers.Button(
                        new GUIContent("Open cache folder",
                            "Reveal this pack's cache folder to drop files in directly, then Re-verify."),
                        () => _owner.OpenPackCacheFolder(_packId),
                        width: 150f, height: chromeHeight, verticalGutter: gutter);
                    GUILayout.FlexibleSpace();
                }
                finally { EditorGUILayout.EndHorizontal(); }

                EditorGUILayout.Space(6);

                FaceCueDrawers.Title("Download Folder (This Pack)",
                    "Where this pack downloads to and reads from. The app cache is used " +
                    "unless you set a custom folder, which redirects this one pack and is " +
                    "reused across projects. Changing it offers to move or delete the files " +
                    "already cached, and Reset goes back to the app cache.",
                    withLine: true);

                string current = DownloadFolderStore.Get(_packId);
                FaceCueDrawers.ReadOnlyTextRow(
                    "Folder",
                    string.IsNullOrEmpty(current) ? "(default app cache)" : current,
                    FieldTier.Advanced);

                EditorGUILayout.BeginHorizontal();
                try
                {
                    FaceCueDrawers.Button(
                        new GUIContent("Set folder…",
                            "Pick this pack's download folder. Offers to move or delete its cached files."),
                        () => _owner.SetPackFolder(_packId),
                        width: 140f, height: chromeHeight, verticalGutter: gutter);

                    using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(current)))
                    {
                        FaceCueDrawers.Button(
                            new GUIContent("Reset",
                                "Revert this pack to the default app cache. Offers to delete its custom-folder files."),
                            () => _owner.ResetPackFolder(_packId),
                            width: 100f, height: chromeHeight, verticalGutter: gutter);
                    }

                    GUILayout.FlexibleSpace();
                }
                finally { EditorGUILayout.EndHorizontal(); }

                EditorGUILayout.Space(6);

                FaceCueDrawers.Title("Cache", null, withLine: true);
                string cacheDir = _owner.ManifestResolver.Cache.GetCacheDir(_packId);
                FaceCueDrawers.ReadOnlyTextRow("Cache Folder", cacheDir, FieldTier.Advanced);
            }
            finally
            {
                EditorGUILayout.EndScrollView();
            }

            EditorGUILayout.Space(4);
            FaceCueDrawers.Button(
                new GUIContent("Close", "Close this popup."),
                Close,
                height: chromeHeight, verticalGutter: gutter);
        }

        private static void DrawAssetBlock(AssetEntry asset, bool present)
        {
            string status = present ? "present" : "not downloaded";
            FaceCueDrawers.Title($"{asset.Filename}   ({status})", null, withLine: false, nested: true);



            Color faded = EditorStyles.label.normal.textColor;
            faded.a *= 0.6f;
            if (_urlLinkStyle == null)
                _urlLinkStyle = new GUIStyle(EditorStyles.linkLabel) { wordWrap = true };
            _urlLinkStyle.normal.textColor = faded;
            _urlLinkStyle.hover.textColor = faded;

            if (GUILayout.Button(new GUIContent(asset.Url, "Open this file in your browser"), _urlLinkStyle))
                Application.OpenURL(asset.Url);
            EditorGUIUtility.AddCursorRect(GUILayoutUtility.GetLastRect(), MouseCursor.Link);

            FaceCueDrawers.ReadOnlyTextRow(
                "Size", PhonemeCueBakerSetupWindow.FormatBytes(asset.SizeBytes), FieldTier.Advanced);
            FaceCueDrawers.ReadOnlyTextRow("SHA256", asset.Sha256, FieldTier.Advanced);
        }
    }
}
#endif
