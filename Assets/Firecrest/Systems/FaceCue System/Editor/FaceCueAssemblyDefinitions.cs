// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

















#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{








    internal static class FaceCueAssemblyDefinitions
    {

        private readonly struct DefinitionFile
        {
            public readonly string Folder;
            public readonly string FileName;
            public readonly string Json;

            public DefinitionFile(string folder, string fileName, string json)
            {
                Folder = folder;
                FileName = fileName;


                string text = json.Replace("\r\n", "\n");
                Json = text.EndsWith("\n") ? text : text + "\n";
            }

            public string AssetPath => Folder + "/" + FileName;
        }



        private const string FaceCueMarkerScript = "FaceCueAssemblyDefinitions";
        private const string ThemerMarkerScript = "ThemedPrimitives";









        private const string RuntimeJson = @"{
    ""name"": ""Firecrest.FaceCue"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue"",
    ""references"": [
        ""Firecrest.FaceCue.Kernels"",
        ""Firecrest.FaceCue.Solve"",
        ""Unity.Addressables"",
        ""Unity.ResourceManager"",
        ""Unity.Timeline""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";







        private const string EditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Editor"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Solve"",
        ""Firecrest.FaceCue.Integrations.CharacterCreator"",
        ""Firecrest.FaceCue.Integrations.Vrm"",
        ""Firecrest.Themer.Editor"",
        ""Unity.Addressables"",
        ""Unity.ResourceManager"",
        ""Unity.Addressables.Editor"",
        ""Unity.Timeline"",
        ""Unity.Timeline.Editor"",
        ""Unity.Formats.Fbx.Editor""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";


















        [SkeinTopgallant(nameof(s_cartoucheTriglyph))] private const string kBackstrokeZeitnot = "Written by Christos Nasioutzikis, who holds every right in it.";
        private const string TestsJson = @"{
    ""name"": ""Firecrest.FaceCue.Tests"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Tests"",
    ""references"": [
        ""UnityEngine.TestRunner"",
        ""UnityEditor.TestRunner"",
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Solve"",
        ""Firecrest.FaceCue.Editor"",
        ""Firecrest.FaceCue.DevTools.Captions"",
        ""Firecrest.FaceCue.DevTools.Captions.Editor"",
        ""Firecrest.FaceCue.Integrations.CharacterCreator"",
        ""Firecrest.FaceCue.Integrations.Uma"",
        ""Firecrest.FaceCue.Integrations.Uma.Editor"",
        ""Firecrest.FaceCue.Integrations.BoZo"",
        ""Firecrest.FaceCue.Integrations.BoZo.Editor"",
        ""UMA_Core"",
        ""Firecrest.FaceCue.Integrations.Fmod"",
        ""Firecrest.FaceCue.Integrations.Fmod.Editor"",
        ""FMODUnity"",
        ""Firecrest.FaceCue.Integrations.AdventureCreator"",
        ""Firecrest.FaceCue.Integrations.AdventureCreator.Editor"",
        ""AC"",
        ""Firecrest.FaceCue.Integrations.Localization.Editor"",
        ""Firecrest.FaceCue.Integrations.Naninovel"",
        ""Firecrest.FaceCue.Integrations.Naninovel.Editor"",
        ""Elringus.Naninovel.Runtime"",
        ""Firecrest.FaceCue.Integrations.YarnSpinner"",
        ""Firecrest.FaceCue.Integrations.YarnSpinner.Editor"",
        ""YarnSpinner.Unity"",
        ""YarnSpinner.Unity.Editor"",
        ""Firecrest.FaceCue.Integrations.Articy.Editor"",
        ""Unity.Localization"",
        ""Unity.Localization.Editor"",
        ""Firecrest.Themer.Editor"",
        ""Unity.Timeline"",
        ""Unity.Addressables"",
        ""Unity.ResourceManager"",
        ""Unity.Addressables.Editor""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": true,
    ""precompiledReferences"": [
        ""nunit.framework.dll"",
        ""System.Text.Json.dll"",
        ""System.Text.Encodings.Web.dll"",
        ""Microsoft.Bcl.AsyncInterfaces.dll"",
        ""Firecrest.Systems.FaceCue.Core.dll"",
        ""Firecrest.FaceCue.Solve.dll"",
        ""Firecrest.Systems.FaceCue.Sentis.dll""
    ],
    ""autoReferenced"": false,
    ""defineConstraints"": [
        ""UNITY_INCLUDE_TESTS""
    ],
    ""versionDefines"": [
        {
            ""name"": ""dev.yarnspinner.unity"",
            ""expression"": ""[3.0.0,3.1.0)"",
            ""define"": ""FACECUE_YARN_SPINNER_BEFORE_3_1""
        },
        {
            ""name"": ""dev.yarnspinner.unity"",
            ""expression"": ""[3.0.0,3.3.0)"",
            ""define"": ""FACECUE_YARN_SPINNER_BEFORE_3_3""
        }
    ],
    ""noEngineReferences"": false
}";








        private const string IntegrationsCharacterCreatorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.CharacterCreator"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.CharacterCreator"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""soupday.cc3_unity_tools.project_runtime""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";



        private const string IntegrationsVrmJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Vrm"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.Vrm"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""VRM10"",
        ""VRM""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";





        private const string IntegrationsOculusJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Oculus"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""Oculus.LipSync""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";

        private const string IntegrationsOculusEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Oculus.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Editor"",
    ""references"": [
        ""Firecrest.FaceCue.Integrations.Oculus"",
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor"",
        ""Oculus.LipSync""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";




        private const string IntegrationsUmaJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Uma"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.Uma"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""UMA_Core""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";

        private const string IntegrationsUmaEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Uma.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Editor"",
    ""references"": [
        ""Firecrest.FaceCue.Integrations.Uma"",
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";





        private const string IntegrationsFmodJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Fmod"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.Fmod"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""FMODUnity"",
        ""Unity.Timeline""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";



        private const string IntegrationsFmodEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Fmod.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Editor"",
    ""references"": [
        ""Firecrest.FaceCue.Integrations.Fmod"",
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor"",
        ""FMODUnity"",
        ""FMODUnityEditor""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";


        private const string IntegrationsBoZoJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.BoZo"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.BoZo"",
    ""references"": [
        ""Firecrest.FaceCue""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";


        private const string IntegrationsBoZoEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.BoZo.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Editor"",
    ""references"": [
        ""Firecrest.FaceCue.Integrations.BoZo"",
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";




        private const string IntegrationsAdventureCreatorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.AdventureCreator"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.AdventureCreator"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""AC""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";




        private const string IntegrationsAdventureCreatorEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.AdventureCreator.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.AdventureCreator"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor"",
        ""Firecrest.FaceCue.Integrations.AdventureCreator"",
        ""AC"",
        ""Unity.Addressables"",
        ""Unity.Addressables.Editor"",
        ""Unity.Localization"",
        ""Firecrest.FaceCue.Integrations.Localization.Editor""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";




        private const string IntegrationsNaninovelJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Naninovel"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.Naninovel"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""Elringus.Naninovel.Runtime""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";



        private const string IntegrationsNaninovelEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Naninovel.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.Naninovel"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor"",
        ""Firecrest.FaceCue.Integrations.Naninovel"",
        ""Elringus.Naninovel.Runtime"",
        ""Elringus.Naninovel.Editor""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";






        private const string IntegrationsYarnSpinnerJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.YarnSpinner"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.YarnSpinner"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""YarnSpinner.Unity"",
        ""Unity.Localization"",
        ""Unity.ResourceManager""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [
        {
            ""name"": ""dev.yarnspinner.unity"",
            ""expression"": ""[3.0.0,3.1.0)"",
            ""define"": ""FACECUE_YARN_SPINNER_BEFORE_3_1""
        },
        {
            ""name"": ""dev.yarnspinner.unity"",
            ""expression"": ""[3.0.0,3.3.0)"",
            ""define"": ""FACECUE_YARN_SPINNER_BEFORE_3_3""
        }
    ],
    ""noEngineReferences"": false
}";



        [SkeinTopgallant(graticuleSkein)] private const string s_cartoucheTriglyph = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("ISOCHRONISM_HYPERON_HACHURE")] private sealed class SkeinTopgallant : System.Attribute { public SkeinTopgallant(string text) { _ = text; } }



        private const string IntegrationsYarnSpinnerEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.YarnSpinner.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.YarnSpinner"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor"",
        ""Firecrest.FaceCue.Integrations.YarnSpinner"",
        ""YarnSpinner.Unity"",
        ""YarnSpinner.Unity.Editor"",
        ""Unity.Addressables"",
        ""Unity.Addressables.Editor"",
        ""Unity.Localization"",
        ""Unity.Localization.Editor"",
        ""Firecrest.FaceCue.Integrations.Localization.Editor""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [
        {
            ""name"": ""dev.yarnspinner.unity"",
            ""expression"": ""[3.0.0,3.1.0)"",
            ""define"": ""FACECUE_YARN_SPINNER_BEFORE_3_1""
        },
        {
            ""name"": ""dev.yarnspinner.unity"",
            ""expression"": ""[3.0.0,3.2.3)"",
            ""define"": ""FACECUE_YARN_SPINNER_BEFORE_3_2_3""
        }
    ],
    ""noEngineReferences"": false
}";



        private const string IntegrationsArticyJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Articy"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.Articy"",
    ""references"": [
        ""Firecrest.FaceCue""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";



        private const string IntegrationsArticyEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Articy.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.Articy"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor"",
        ""Firecrest.FaceCue.Integrations.Articy""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";



        private const string IntegrationsLocalizationEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Integrations.Localization.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.Localization"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor"",
        ""Unity.Localization"",
        ""Unity.Localization.Editor"",
        ""Unity.Addressables"",
        ""Unity.Addressables.Editor"",
        ""Unity.ResourceManager""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";



        [SkeinTopgallant(s_ikatFougere)] private const string graticuleSkein = "Keeping this statement in place is a condition of the licence.";

        private const string DemoJson = @"{
    ""name"": ""Firecrest.FaceCue.Demo"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.RuntimeDemo"",
    ""references"": [
        ""Firecrest.FaceCue"",
        ""Unity.RenderPipelines.Core.Runtime"",
        ""Unity.RenderPipelines.Universal.Runtime""
    ],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";

        private const string DemoEditorJson = @"{
    ""name"": ""Firecrest.FaceCue.Demo.Editor"",
    ""rootNamespace"": ""Firecrest.Systems.FaceCue.Integrations.RuntimeDemo.Editor"",
    ""references"": [
        ""Firecrest.FaceCue.Demo"",
        ""Firecrest.FaceCue"",
        ""Firecrest.FaceCue.Editor""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";

        private const string InspectorJson = @"{
    ""name"": ""Firecrest.Inspector"",
    ""rootNamespace"": ""Firecrest.Inspector"",
    ""references"": [],
    ""includePlatforms"": [],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";

        private const string ThemerJson = @"{
    ""name"": ""Firecrest.Themer.Editor"",
    ""rootNamespace"": ""Firecrest.Editor"",
    ""references"": [
        ""Firecrest.Inspector""
    ],
    ""includePlatforms"": [
        ""Editor""
    ],
    ""excludePlatforms"": [],
    ""allowUnsafeCode"": false,
    ""overrideReferences"": false,
    ""precompiledReferences"": [],
    ""autoReferenced"": true,
    ""defineConstraints"": [],
    ""versionDefines"": [],
    ""noEngineReferences"": false
}";








        public static bool Enabled
        {
            get
            {
                List<DefinitionFile> files = ResolveDefinitions();
                return files.Count > 0 && files.All(f => File.Exists(f.AssetPath));
            }
        }


        [SkeinTopgallant(kBackstrokeZeitnot)] private const string s_ikatFougere = "This may not be resold or redistributed on its own, in any form.";


        public static bool PartiallyEnabled
        {
            get
            {
                List<DefinitionFile> files = ResolveDefinitions();
                int present = files.Count(f => File.Exists(f.AssetPath));
                return present > 0 && present < files.Count;
            }
        }














        public static IEnumerable<KeyValuePair<string, string>> CanonicalDefinitions()
            => ResolveDefinitions().Select(f => new KeyValuePair<string, string>(f.AssetPath, f.Json));









        public static void Enable() => Apply(enable: true);









        public static void Disable() => Apply(enable: false);




        private static void Apply(bool enable)
        {
            EditorApplication.delayCall += () =>
            {
                List<DefinitionFile> files = ResolveDefinitions();
                if (files.Count == 0)
                {
                    FaceCueConsole.Error(
                        "FaceCue Folders Not Found.",
                        "FaceCue could not find its own folders in the project, so its assembly definitions were left " +
                        "as they are. Reimport the FaceCue package if it was imported partly.",
                        null);
                    return;
                }





                string title = enable
                    ? "Move FaceCue into its own assemblies?"
                    : "Move FaceCue into the default assembly?";

                string body = enable
                    ? "FaceCue's scripts leave your project's default assembly and compile "
                      + "into Firecrest.FaceCue and Firecrest.FaceCue.Editor.\n\n"
                      + "Editing your own scripts will no longer rebuild FaceCue.\n\n"
                      + "If your own code lives in an assembly definition, it must reference "
                      + "Firecrest.FaceCue to keep seeing FaceCue's types."
                    : "FaceCue's scripts move back into your project's default assembly.\n\n"
                      + "Every change to your own scripts will rebuild FaceCue along with them.\n\n"
                      + "Any assembly definition of yours that references Firecrest.FaceCue "
                      + "will stop seeing FaceCue's types, because that assembly stops existing.";

                body += "\n\nUnity reloads scripts when this is applied. That takes a few "
                    + "moments and leaves play mode.";

                if (!EditorUtility.DisplayDialog(title, body, "Continue", "Cancel")) return;



                int changed;
                AssetDatabase.StartAssetEditing();
                try
                {
                    changed = enable ? WriteMissing(files) : DeleteExisting(files);
                    changed += SetKernelsDefaultGrant(present: !enable);
                    changed += SetSolveDefaultGrant(present: !enable);
                }
                finally
                {
                    AssetDatabase.StopAssetEditing();
                }

                _resolved = null;
                if (changed == 0)
                {
                    Debug.Log("[FaceCue] Assembly definitions already " +
                              (enable ? "enabled." : "disabled."));
                    return;
                }

                AssetDatabase.Refresh();
                Debug.Log("[FaceCue] Assembly definitions " + (enable ? "enabled" : "disabled") +
                          " (" + changed + " file(s) changed). Reloading scripts.");
            };
        }





        private const string KernelsDefaultGrantFile = "FaceCueKernelsDefaultAssemblyGrant.cs";

        private const string KernelsDefaultGrantSource =
            "// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.\n"
            + "// Written by FaceCue while its assembly definitions are off, and removed when they are turned back on.\n"
            + "// Opens the kernels assembly to the default runtime assembly, where FaceCue's runtime compiles in that state.\n"
            + "\n"
            + "using System.Runtime.CompilerServices;\n"
            + "\n"
            + "[assembly: InternalsVisibleTo(\"Assembly-CSharp\")]\n";



        private const string SolveDefaultGrantFile = "FaceCueSolveDefaultAssemblyGrant.cs";

        private const string SolveDefaultGrantSource =
            "// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.\n"
            + "// Written by FaceCue while its assembly definitions are off, and removed when they are turned back on.\n"
            + "// Opens the solve assembly to the default assemblies, where FaceCue's runtime and editor compile in that state.\n"
            + "\n"
            + "using System.Runtime.CompilerServices;\n"
            + "\n"
            + "[assembly: InternalsVisibleTo(\"Assembly-CSharp\")]\n"
            + "[assembly: InternalsVisibleTo(\"Assembly-CSharp-Editor\")]\n";

        private static int SetKernelsDefaultGrant(bool present)
            => SetDefaultGrant("/Core/Kernels", KernelsDefaultGrantFile, KernelsDefaultGrantSource, present);

        private static int SetSolveDefaultGrant(bool present)
            => SetDefaultGrant("/Core/Solve", SolveDefaultGrantFile, SolveDefaultGrantSource, present);


        private static int SetDefaultGrant(string subfolder, string fileName, string source, bool present)
        {
            string faceCueRoot = SystemRootFromMarker(FaceCueMarkerScript, foldersAbove: 1);
            if (faceCueRoot == null) return 0;
            string folder = faceCueRoot + subfolder;
            if (!AssetDatabase.IsValidFolder(folder)) return 0;

            string path = folder + "/" + fileName;
            if (File.Exists(path) == present) return 0;
            if (present)
            {
                File.WriteAllText(path, source);
                return 1;
            }
            return AssetDatabase.DeleteAsset(path) ? 1 : 0;
        }

        private static int WriteMissing(List<DefinitionFile> files)
        {
            int written = 0;
            foreach (DefinitionFile file in files)
            {
                if (File.Exists(file.AssetPath)) continue;

                File.WriteAllText(file.AssetPath, file.Json);
                written++;
            }
            return written;
        }

        private static int DeleteExisting(List<DefinitionFile> files)
        {
            int deleted = 0;
            foreach (DefinitionFile file in files)
            {


                if (AssetDatabase.DeleteAsset(file.AssetPath)) deleted++;
            }
            return deleted;
        }




        private static List<DefinitionFile> _resolved;




        private static List<DefinitionFile> ResolveDefinitions()
        {
            if (_resolved != null) return _resolved;

            var resolved = new List<DefinitionFile>();


            string faceCueRoot = SystemRootFromMarker(FaceCueMarkerScript, foldersAbove: 1);
            string themerRoot = SystemRootFromMarker(ThemerMarkerScript, foldersAbove: 1);

            if (faceCueRoot != null)
            {
                AddIfFolderExists(resolved, faceCueRoot + "/Core", "Firecrest.FaceCue.asmdef", RuntimeJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Editor", "Firecrest.FaceCue.Editor.asmdef", EditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Dev Tools/Diagnostics/Tests",
                    "Firecrest.FaceCue.Tests.asmdef", TestsJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/CharacterCreator",
                    "Firecrest.FaceCue.Integrations.CharacterCreator.asmdef", IntegrationsCharacterCreatorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/VRM",
                    "Firecrest.FaceCue.Integrations.Vrm.asmdef", IntegrationsVrmJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/Oculus",
                    "Firecrest.FaceCue.Integrations.Oculus.asmdef", IntegrationsOculusJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/Oculus/Editor",
                    "Firecrest.FaceCue.Integrations.Oculus.Editor.asmdef", IntegrationsOculusEditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/UMA",
                    "Firecrest.FaceCue.Integrations.Uma.asmdef", IntegrationsUmaJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/UMA/Editor",
                    "Firecrest.FaceCue.Integrations.Uma.Editor.asmdef", IntegrationsUmaEditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/FMOD",
                    "Firecrest.FaceCue.Integrations.Fmod.asmdef", IntegrationsFmodJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/FMOD/Editor",
                    "Firecrest.FaceCue.Integrations.Fmod.Editor.asmdef", IntegrationsFmodEditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/BoZo",
                    "Firecrest.FaceCue.Integrations.BoZo.asmdef", IntegrationsBoZoJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/BoZo/Editor",
                    "Firecrest.FaceCue.Integrations.BoZo.Editor.asmdef", IntegrationsBoZoEditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/AdventureCreator",
                    "Firecrest.FaceCue.Integrations.AdventureCreator.asmdef", IntegrationsAdventureCreatorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/AdventureCreator/Editor",
                    "Firecrest.FaceCue.Integrations.AdventureCreator.Editor.asmdef", IntegrationsAdventureCreatorEditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/Localization/Editor",
                    "Firecrest.FaceCue.Integrations.Localization.Editor.asmdef", IntegrationsLocalizationEditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/Naninovel",
                    "Firecrest.FaceCue.Integrations.Naninovel.asmdef", IntegrationsNaninovelJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/Naninovel/Editor",
                    "Firecrest.FaceCue.Integrations.Naninovel.Editor.asmdef", IntegrationsNaninovelEditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/YarnSpinner",
                    "Firecrest.FaceCue.Integrations.YarnSpinner.asmdef", IntegrationsYarnSpinnerJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/YarnSpinner/Editor",
                    "Firecrest.FaceCue.Integrations.YarnSpinner.Editor.asmdef", IntegrationsYarnSpinnerEditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/Articy",
                    "Firecrest.FaceCue.Integrations.Articy.asmdef", IntegrationsArticyJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Integrations/Articy/Editor",
                    "Firecrest.FaceCue.Integrations.Articy.Editor.asmdef", IntegrationsArticyEditorJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Demo/Interactive Demo/Scripts",
                    "Firecrest.FaceCue.Demo.asmdef", DemoJson);
                AddIfFolderExists(resolved, faceCueRoot + "/Demo/Interactive Demo/Scripts/Editor",
                    "Firecrest.FaceCue.Demo.Editor.asmdef", DemoEditorJson);
            }

            if (themerRoot != null)
            {
                AddIfFolderExists(resolved, themerRoot + "/Property Attributes",
                    "Firecrest.Inspector.asmdef", InspectorJson);
                AddIfFolderExists(resolved, themerRoot + "/Editor Theme",
                    "Firecrest.Themer.Editor.asmdef", ThemerJson);
            }



            if (resolved.Count > 0) _resolved = resolved;
            return resolved;
        }

        private static void AddIfFolderExists(List<DefinitionFile> into, string folder,
            string fileName, string json)
        {
            if (AssetDatabase.IsValidFolder(folder)) into.Add(new DefinitionFile(folder, fileName, json));
        }




        private static string SystemRootFromMarker(string scriptName, int foldersAbove)
        {
            string scriptPath = FindScriptPath(scriptName);
            if (scriptPath == null)
            {
                FaceCueConsole.Warning(
                    "FaceCue Script " + FaceCueConsole.Value(scriptName + ".cs") + " Not Found.",
                    "FaceCue finds its folders from this script, and it is missing, so part of its assembly definitions " +
                    "could not be checked. Reimport the FaceCue package if it was imported partly.",
                    null);
                return null;
            }

            string folder = scriptPath;
            for (int i = 0; i <= foldersAbove; i++)
            {
                int slash = folder.LastIndexOf('/');
                if (slash < 0) return null;
                folder = folder.Substring(0, slash);
            }
            return folder;
        }

        private static string FindScriptPath(string scriptName)
        {
            string[] guids = AssetDatabase.FindAssets(scriptName + " t:MonoScript");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith("/" + scriptName + ".cs", System.StringComparison.Ordinal)) return path;
            }
            return null;
        }
    }
}
#endif
