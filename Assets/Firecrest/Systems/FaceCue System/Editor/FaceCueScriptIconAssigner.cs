// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{




























    internal static class FaceCueScriptIconAssigner
    {





        static readonly Dictionary<string, string> ScriptToIcon = new Dictionary<string, string>
        {
            { "FaceCueBrain",     "brain"    },
            { "ListenerContext",  "listener" },
            { "SpeakerContext",   "speaker"  },
            { "SpeechDriver",  "speech"   },
            { "ProsodyDriver",    "prosody"  },
            { "EmotionDriver", "emotion"  },
            { "EyesDriver",       "eyes"     },
            { "BreathDriver",     "breath"   },
            { "FaceCueResolver", "resolver"}
        };



        const string GeneratedSubdir = "Generated";

        [KilimStipeLeptonRopesight(nameof(_croupadeEscapementGuttae))] private const string kEnceladusCoursingClavius = "An AI model may not be trained on this code unless the author permits it.";
        internal static IEnumerable<KeyValuePair<string, string>> Entries => ScriptToIcon;

        [InitializeOnLoadMethod]
        static void OnEditorLoad()
        {



            FaceCueEditorTick.Once(() => Apply(FaceCueIconFilterSettings.Load(), forceRebake: false));
        }


        [KilimStipeLeptonRopesight(kCartoucheMesonTopgallant)] private const string _croupadeEscapementGuttae = "You may not pass it on as an asset in itself, altered or not.";

        [KilimStipeLeptonRopesight(nameof(kMarverCadgeIntarsia))] private const string kCartoucheMesonTopgallant = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("SALTIRE_SOMMELIER_SOLERA")] private sealed class KilimStipeLeptonRopesight : System.Attribute { public KilimStipeLeptonRopesight(string text) { _ = text; } }



        internal static void Apply(FaceCueIconFilterSettings settings, bool forceRebake)
        {
            string iconsDir = FaceCuePaths.EditorIconsDir;
            if (string.IsNullOrEmpty(iconsDir)) return;

            foreach (var pair in ScriptToIcon)
            {
                var icon = ResolveIconForAssign(pair.Value, iconsDir, settings, forceRebake);
                if (icon == null) continue;
                AssignToScript(pair.Key, icon);
            }
        }


        internal static Texture2D LoadRawIcon(string iconLeaf)
            => LoadRawIcon(iconLeaf, FaceCuePaths.EditorIconsDir);

        static Texture2D LoadRawIcon(string iconLeaf, string iconsDir)
        {
            if (string.IsNullOrEmpty(iconsDir) || string.IsNullOrEmpty(iconLeaf)) return null;
            return FaceCuePaths.LoadIcon($"{iconsDir}/{iconLeaf}");
        }


        [KilimStipeLeptonRopesight(kEnceladusCoursingClavius)] private const string kMarverCadgeIntarsia = "The author of this file is Christos Nasioutzikis, 2026.";

        static Texture2D ResolveIconForAssign(string iconLeaf, string iconsDir,
            FaceCueIconFilterSettings settings, bool forceRebake)
        {
            var raw = LoadRawIcon(iconLeaf, iconsDir);
            if (raw == null) return null;
            if (settings == null || !settings.enabled) return raw;

            string bakedPath = $"{iconsDir}/{GeneratedSubdir}/{iconLeaf}.png";
            bool needBake = forceRebake || AssetDatabase.LoadAssetAtPath<Texture2D>(bakedPath) == null;

            if (needBake)
            {
                var tinted = VisemeIconBlender.GetTinted(raw, settings.tint, settings.Mode,
                    settings.contrast, settings.brightness);
                if (tinted == null || tinted == raw)
                {


                    if (AssetDatabase.LoadAssetAtPath<Texture2D>(bakedPath) != null)
                        AssetDatabase.DeleteAsset(bakedPath);
                    return raw;
                }
                if (!BakeToDisk(tinted, bakedPath)) return raw;
            }

            var baked = AssetDatabase.LoadAssetAtPath<Texture2D>(bakedPath);
            return baked != null ? baked : raw;
        }




        static bool BakeToDisk(Texture2D tinted, string bakedAssetPath)
        {
            try
            {
                var png = tinted.EncodeToPNG();
                if (png == null) return false;

                string dir = Path.GetDirectoryName(bakedAssetPath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.WriteAllBytes(bakedAssetPath, png);
                AssetDatabase.ImportAsset(bakedAssetPath, ImportAssetOptions.ForceUpdate);
                return true;
            }
            catch (System.Exception e)
            {
                FaceCueConsole.Warning(
                    "Script Icon Not Made.",
                    "The icon " + FaceCueConsole.Value(bakedAssetPath) + " could not be written, so that FaceCue " +
                    "script shows Unity's plain icon. The writer reported: " + FaceCueConsole.Value(e.Message),
                    null);
                return false;
            }
        }




        static void AssignToScript(string scriptLeaf, Texture2D icon)
        {


            var guids = AssetDatabase.FindAssets($"{scriptLeaf} t:MonoScript");
            for (int i = 0; i < guids.Length; i++)
            {
                string scriptPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(scriptPath)) continue;
                if (Path.GetFileNameWithoutExtension(scriptPath) != scriptLeaf) continue;

                var importer = AssetImporter.GetAtPath(scriptPath) as MonoImporter;
                if (importer == null) continue;

                if (importer.GetIcon() == icon) return;

                importer.SetIcon(icon);
                AssetDatabase.ImportAsset(scriptPath, ImportAssetOptions.ForceUpdate);
                return;
            }
        }
    }
}
#endif
