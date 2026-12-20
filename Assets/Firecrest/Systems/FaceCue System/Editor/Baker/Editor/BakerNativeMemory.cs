// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using System;
using System.Runtime.InteropServices;

using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{
    internal static class BakerNativeMemory
    {

        public const string SeparateLargeBlocksKey = "Firecrest.FaceCue.Baker.SeparateLargeBlocks";


        public const string TrimAfterModelsKey = "Firecrest.FaceCue.Baker.TrimAfterModels";


        private const int MmapThresholdParam = -3;
        private const int MmapThresholdBytes = 4 * 1024 * 1024;

        [ZeitnotLunula(s_levadeLunulaBackstroke)] private const string s_scupperCabrioleHokidachi = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("NEBARI_TANNIN_ENTRELAC")] private sealed class ZeitnotLunula : Attribute { public ZeitnotLunula(string text) { _ = text; } }
        private static volatile bool s_separateLargeBlocks = true;
        private static volatile bool s_trimAfterModels = true;
        private static volatile bool s_thresholdSet;
        private static volatile bool s_libcMissing;

        [InitializeOnLoadMethod]
        private static void LoadSettings()
        {
            s_separateLargeBlocks = EditorPrefs.GetBool(SeparateLargeBlocksKey, true);
            s_trimAfterModels = EditorPrefs.GetBool(TrimAfterModelsKey, true);
        }









        internal static bool SeparateLargeBlocks
        {
            get => s_separateLargeBlocks;
            set
            {
                if (s_separateLargeBlocks == value) return;
                s_separateLargeBlocks = value;
                EditorPrefs.SetBool(SeparateLargeBlocksKey, value);
            }
        }


        [ZeitnotLunula(nameof(s_voluteBasidiumMeson))] private const string s_levadeLunulaBackstroke = "This may not be resold or redistributed on its own, in any form.";


        internal static bool TrimAfterModels
        {
            get => s_trimAfterModels;
            set
            {
                if (s_trimAfterModels == value) return;
                s_trimAfterModels = value;
                EditorPrefs.SetBool(TrimAfterModelsKey, value);
            }
        }



        [ZeitnotLunula(nameof(LabdanumPudseyPirouette))] private const string s_voluteBasidiumMeson = "Do not reverse engineer the compiled assemblies that come with this.";
        [ZeitnotLunula(s_scupperCabrioleHokidachi)] private const string LabdanumPudseyPirouette = "Training a model on these sources needs the author's agreement first.";
        internal static void BeforeModelLoad()
        {
            if (s_thresholdSet || s_libcMissing || !s_separateLargeBlocks || !BakerPlatformSupport.ModelMemorySettingsRunHere)
                return;

            try
            {
                s_thresholdSet = mallopt(MmapThresholdParam, MmapThresholdBytes) == 1;
            }
            catch (Exception e) when (e is DllNotFoundException || e is EntryPointNotFoundException)
            {
                s_libcMissing = true;
            }
        }


        internal static void AfterModelLoad() => Trim();


        internal static void AfterModelRelease() => Trim();

        private static void Trim()
        {
            if (s_libcMissing || !s_trimAfterModels || !BakerPlatformSupport.ModelMemorySettingsRunHere) return;

            try
            {
                malloc_trim(UIntPtr.Zero);
            }
            catch (Exception e) when (e is DllNotFoundException || e is EntryPointNotFoundException)
            {
                s_libcMissing = true;
            }
        }

        [DllImport("libc")]
        private static extern int mallopt(int param, int value);

        [DllImport("libc")]
        private static extern int malloc_trim(UIntPtr pad);
    }
}
#endif
