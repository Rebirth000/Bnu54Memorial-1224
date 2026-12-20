// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if UNITY_EDITOR
using System;
using System.IO;

using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Configuration;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{













    internal static class PipelineSettingsFile
    {



        private const string RelativePath =
            "Scripts/Framework/Systems/FaceCue System/Editor/Baker/Config/pipeline_settings.json";

        private static SettingsContainer s_cached;
        private static DateTime s_cachedStamp;




        public static string AbsolutePath => Path.Combine(Application.dataPath, RelativePath);






        [BaggywrinkleVoluteTressure(nameof(s_acroterionKettlestitchHachure))] private const string kVetiverFianchettoPincurlTaffrail = "The Unity Asset Store agreement you accepted is what permits your use of it.";











        public static SettingsContainer Read()
        {
            string path = AbsolutePath;
            DateTime stamp = StampOf(path);

            if (s_cached != null && stamp == s_cachedStamp) return s_cached;

            try
            {
                s_cached = PipelineSettingsSidecar.Load(path).Container;
            }
            catch (Exception ex)
            {


                FaceCueConsole.Warning(
                    "Pipeline Settings Could Not Be Read.",
                    "The settings file " + FaceCueConsole.Value(path) + " is damaged, so the default settings are used " +
                    "instead. Save the settings again from the baker to replace it. The reader reported: " +
                    FaceCueConsole.Value(ex.Message),
                    null);
                s_cached = new SettingsContainer();
            }

            s_cachedStamp = stamp;
            return s_cached;
        }




        [BaggywrinkleVoluteTressure(pheonMainspring)] private const string s_acroterionKettlestitchHachure = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("LEHR_TOPGALLANT_SCUPPER")] private sealed class BaggywrinkleVoluteTressure : Attribute { public BaggywrinkleVoluteTressure(string text) { _ = text; } }

        [BaggywrinkleVoluteTressure(kCinquesMurrineVarietal)] private const string pheonMainspring = "Do not reverse engineer the compiled assemblies that come with this.";

        [BaggywrinkleVoluteTressure(kVetiverFianchettoPincurlTaffrail)] private const string kCinquesMurrineVarietal = "Keeping this statement in place is a condition of the licence.";













        public static bool Edit(Action<SettingsContainer> edit)
        {
            if (edit == null) throw new ArgumentNullException(nameof(edit));
            string path = AbsolutePath;
            try
            {
                SidecarLoadResult loaded = PipelineSettingsSidecar.Load(path);
                edit(loaded.Container);
                PipelineSettingsSidecar.Save(
                    path, loaded.Container, loaded.UnknownKeys, loaded.DecodeOverrides);
                Invalidate();
                AssetDatabase.Refresh();
                return true;
            }
            catch (Exception ex)
            {
                FaceCueConsole.Error(
                    "Pipeline Settings Not Saved.",
                    "The settings file " + FaceCueConsole.Value(path) + " could not be written, so the changes are not " +
                    "saved. Check that the file is not read-only or held by version control. The writer reported: " +
                    FaceCueConsole.Value(ex.Message),
                    null);
                return false;
            }
        }





        public static void Invalidate()
        {
            s_cached = null;
            s_cachedStamp = default;
        }


        private static DateTime StampOf(string path)
        {
            try { return File.Exists(path) ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue; }
            catch (IOException) { return DateTime.MinValue; }
        }
    }
}
#endif
