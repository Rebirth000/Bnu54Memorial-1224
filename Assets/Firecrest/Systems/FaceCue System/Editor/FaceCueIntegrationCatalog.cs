// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Assembly = System.Reflection.Assembly;

namespace Firecrest.Systems.FaceCue.Editor
{



    internal enum IntegrationProbe
    {

        AssemblyName,


        Namespace,


        TypeName,





        AllTypeNames,





        None,
    }




    internal enum IntegrationMode
    {

        Auto,


        On,


        Off,
    }









    internal enum IntegrationGroup
    {

        Unity,


        ThirdParty,
    }









    internal readonly struct FaceCueIntegration
    {

        public readonly string DisplayName;

        [PileusRhizomorphAscus(nameof(_rhizomorphChignonJacquard))] private const string PatzerMarblingVetiver = "Offering these files as a product of their own is outside the licence.";
        public readonly string Define;


        public readonly IntegrationProbe Probe;





        public readonly string[] Tokens;

        [PileusRhizomorphAscus(s_hyphaEyassBaggywrinkle)] private const string _rhizomorphChignonJacquard = "Do not use it as machine learning training data unless the author consents.";







        public readonly bool DevToolsOnly;






        public readonly bool AsmdefCompatible;










        public readonly bool AutoEnables;


        public readonly IntegrationGroup Group;









        public readonly bool DevEnabled;


        public readonly string Summary;


        [PileusRhizomorphAscus(nameof(_kilimPiaffeSillage))] private const string s_hyphaEyassBaggywrinkle = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("TITTUMS_CLAVIUS_PICOT")] private sealed class PileusRhizomorphAscus : Attribute { public PileusRhizomorphAscus(string text) { _ = text; } }






        public readonly string PackageName;












        public readonly string DependentAssembly;









        public readonly string SourceScript;









        public readonly string IdentifyingType;

        [PileusRhizomorphAscus(nameof(PatzerMarblingVetiver))] private const string _kilimPiaffeSillage = "What you may do with this is set by the Unity Asset Store agreement.";








        public readonly string[] Parents;


        public bool IsSubIntegration => Parents != null && Parents.Length > 0;









        public readonly bool Hidden;
























        public FaceCueIntegration(string displayName, string define, IntegrationProbe probe,
            string[] tokens, bool devToolsOnly, bool asmdefCompatible, bool autoEnables,
            IntegrationGroup group, string summary, bool devEnabled = true, string packageName = null,
            string dependentAssembly = null, string identifyingType = null, string[] parents = null,
            bool hidden = false, string sourceScript = null)
        {
            SourceScript = sourceScript;
            Hidden = hidden;
            Parents = parents;
            DevEnabled = devEnabled;
            DisplayName = displayName;
            Define = define;
            Probe = probe;
            Tokens = tokens;
            DevToolsOnly = devToolsOnly;
            AsmdefCompatible = asmdefCompatible;
            AutoEnables = autoEnables;
            Group = group;
            Summary = summary;
            PackageName = packageName;
            DependentAssembly = dependentAssembly;
            IdentifyingType = identifyingType;
        }







        public bool IsDependentAssembly(string assemblyName)
        {
            if (DependentAssembly == null || assemblyName == null) return false;
            if (assemblyName == DependentAssembly) return true;
            return assemblyName.Length == DependentAssembly.Length + EditorSuffix.Length
                   && assemblyName.StartsWith(DependentAssembly, System.StringComparison.Ordinal)
                   && assemblyName.EndsWith(EditorSuffix, System.StringComparison.Ordinal);
        }

        private const string EditorSuffix = ".Editor";
    }




    internal static class FaceCueIntegrationCatalog
    {







        public static readonly FaceCueIntegration[] All =
        {
            new FaceCueIntegration(
                "Timeline",
                "FACECUE_TIMELINE",
                IntegrationProbe.AssemblyName,
                new[] { "Unity.Timeline" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.Unity,
                "Adds the phoneme, emotion and gaze tracks, and the director watcher that "
                    + "drives the face from a Timeline audio track.",
                packageName: "com.unity.timeline"),

            new FaceCueIntegration(
                "Addressables",
                "FACECUE_ADDRESSABLES",
                IntegrationProbe.AssemblyName,
                new[] { "Unity.Addressables", "Unity.Addressables.Editor" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.Unity,
                "Load baked cues through Addressables instead of the built-in registry.",
                packageName: "com.unity.addressables"),



            new FaceCueIntegration(
                "Unity Localization",
                "FACECUE_LOCALIZATION",
                IntegrationProbe.AssemblyName,
                new[] { "Unity.Localization" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.Unity,
                "Lets the Cue Baker read transcripts from Unity Localization's String Tables, as a transcript source of its own and "
                    + "for the integrations that keep a line's text there.",
                packageName: "com.unity.localization",
                dependentAssembly: "Firecrest.FaceCue.Integrations.Localization"),

            new FaceCueIntegration(
                "Universal Render Pipeline",
                "FACECUE_URP",
                IntegrationProbe.AssemblyName,
                new[] { "Unity.RenderPipelines.Universal.Runtime" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.Unity,
                "Lets the demo scene drive its Bokeh depth of field from each camera shot.",
                packageName: "com.unity.render-pipelines.universal"),


            new FaceCueIntegration(
                "FBX Exporter",
                "FACECUE_FBX_EXPORTER",
                IntegrationProbe.AssemblyName,
                new[] { "Unity.Formats.Fbx.Editor" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.Unity,
                "Lets the Animation Clip Export save FBX files.",
                devEnabled: FaceCueVisibility.ClipExportIncluded,
                packageName: "com.unity.formats.fbx"),

            new FaceCueIntegration(
                "Editor Coroutines",
                "FACECUE_EDITOR_COROUTINES",
                IntegrationProbe.AssemblyName,
                new[] { "Unity.EditorCoroutines.Editor" },
                devToolsOnly: true,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.Unity,
                "Used by the diagnostics harness for long-running editor work.",
                packageName: "com.unity.editorcoroutines"),

            new FaceCueIntegration(
                "Meta OVRLipSync",
                "FACECUE_OVRLIPSYNC",
                IntegrationProbe.TypeName,
                new[] { "OVRLipSyncContext" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Adds the real-time viseme source and the Universal bake strategy."),

            new FaceCueIntegration(
                "UniVRM (VRM 1.0)",
                "FACECUE_VRM",
                IntegrationProbe.AssemblyName,
                new[] { "VRM10" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the FaceCue VRM Bridge keep VRM's own expressions and look-at off a VRM 1.0 character's face, "
                    + "and move its hair and clothes after FaceCue has posed the head.",
                packageName: "com.vrmc.vrm"),

            new FaceCueIntegration(
                "UniVRM (VRM 0.x)",
                "FACECUE_VRM0",
                IntegrationProbe.AssemblyName,
                new[] { "VRM" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the FaceCue VRM Bridge move a VRM 0.x character's hair and clothes after FaceCue has posed the head.",
                packageName: "com.vrmc.univrm"),


            new FaceCueIntegration(
                "CC/iC Unity Tools",
                "FACECUE_REALLUSION",
                IntegrationProbe.AssemblyName,
                new[] { "soupday.cc3_unity_tools.project_runtime" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the FaceCue Character Creator Bridge run a CC5 HD character's Bone Driver after FaceCue has written "
                    + "the character, so its corrective shapes and the copies on the brows and eyes follow the face as it is drawn."),


            new FaceCueIntegration(
                "FMOD for Unity",
                "FACECUE_FMOD",
                IntegrationProbe.AssemblyName,
                new[] { "FMODUnity" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the FaceCue FMOD Bridge follow a character's lines played through FMOD, so the character speaks "
                    + "in step with a voice Unity's own audio never plays.",
                dependentAssembly: "Firecrest.FaceCue.Integrations.Fmod"),



            new FaceCueIntegration(
                "UMA 3",
                "FACECUE_UMA",
                IntegrationProbe.AssemblyName,
                new[] { "UMA_Core" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the FaceCue UMA Bridge give a UMA character face shapes FaceCue can drive, and pass them to UMA's "
                    + "Dynamic Expression Player, which poses the face.",
                devEnabled: FaceCueVisibility.UmaBridgeIncluded,
                dependentAssembly: "Firecrest.FaceCue.Integrations.Uma",

                identifyingType: "UMA.UMAExpressionGroup"),

            new FaceCueIntegration(
                "Dialogue System",
                "FACECUE_DIALOGUE_SYSTEM",
                IntegrationProbe.Namespace,
                new[] { "PixelCrushers.DialogueSystem" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Tells each character its part in the Dialogue System's conversations, and lets the Cue Baker read " +
                "transcripts from a Dialogue System database."),




            new FaceCueIntegration(
                "Dialogue System + FMOD",
                "FACECUE_DIALOGUE_SYSTEM_FMOD",
                IntegrationProbe.TypeName,
                new[] { "PixelCrushers.DialogueSystem.SequencerCommands.SequencerCommandFMODWait" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets a Dialogue System line played through FMOD move the speaker's mouth: the FaceCueFMODWait sequencer "
                    + "command plays it as FMODWait does, and the speaker's FaceCue FMOD Bridge follows it.",
                dependentAssembly: "Assembly-CSharp",
                parents: new[] { "FACECUE_DIALOGUE_SYSTEM", "FACECUE_FMOD" },
                sourceScript: "SequencerCommandFMODWait"),



            new FaceCueIntegration(
                "Dialogue System UI Toolkit Dialogue Editor",
                "FACECUE_DIALOGUE_SYSTEM_UITK_EDITOR",
                IntegrationProbe.AllTypeNames,
                new[]
                {
                    "UnityEngine.UIElements.VisualElement",
                    "UnityEngine.UIElements.HelpBox",
                    "PixelCrushers.DialogueSystem.DialogueEditor.DialogueDatabaseEditorWindow",
                    "PixelCrushers.DialogueSystem.DialogueEditor.DialogueDatabaseEditorWindow+ConversationsPanelState",
                    "PixelCrushers.DialogueSystem.DialogueEditor.ConversationInspector",
                    "PixelCrushers.DialogueSystem.DialogueEditor.ConversationsPanel",
                },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Builds FaceCue's box into the Dialogue System's UI Toolkit Dialogue Editor.",
                parents: new[] { "FACECUE_DIALOGUE_SYSTEM" },
                hidden: true),



            new FaceCueIntegration(
                "Adventure Creator",
                "FACECUE_ADVENTURE_CREATOR",
                IntegrationProbe.AssemblyName,
                new[] { "AC" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the Cue Baker read transcripts from an Adventure Creator Speech Manager, and tells FaceCue characters "
                    + "about Adventure Creator's conversations: who speaks, the conversation menu and the lines that may come "
                    + "next, with FaceCue's tags taken out of the subtitles.",
                dependentAssembly: "Firecrest.FaceCue.Integrations.AdventureCreator",
                identifyingType: "AC.KickStarter"),




            new FaceCueIntegration(
                "Adventure Creator + Unity Localization",
                "FACECUE_ADVENTURE_CREATOR_LOCALIZATION",
                IntegrationProbe.None,
                new string[0],
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the Cue Baker read the text of an Adventure Creator line kept in a Localization String Table: a "
                    + "line with Rely on Localization? ticked, and a Play Speech action with Use Localization? ticked.",
                parents: new[] { "FACECUE_ADVENTURE_CREATOR", "FACECUE_LOCALIZATION" }),



            new FaceCueIntegration(
                "Naninovel",
                "FACECUE_NANINOVEL",
                IntegrationProbe.AssemblyName,
                new[] { "Elringus.Naninovel.Runtime" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the Cue Baker read transcripts from the voiced lines of Naninovel scripts, and tells FaceCue characters "
                    + "about Naninovel's conversations: who speaks, the player's choices and the lines that may come next, with "
                    + "FaceCue's tags taken out of the text Naninovel shows. Each voiced line moves its speaker's mouth, and the "
                    + "@emotion, @think and @gaze commands have a character show an emotion, stop and think, or look at someone "
                    + "from a script.",
                packageName: "com.elringus.naninovel",
                dependentAssembly: "Firecrest.FaceCue.Integrations.Naninovel",
                identifyingType: "Naninovel.Script"),




            new FaceCueIntegration(
                "Yarn Spinner",
                "FACECUE_YARN_SPINNER",
                IntegrationProbe.AssemblyName,
                new[] { "YarnSpinner.Unity" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets each Yarn Spinner line's voice move its speaker's mouth through the FaceCue Voice Over presenter, tells each "
                    + "character its part in Yarn Spinner's conversations, keeps FaceCue's tags out of the text the player reads, "
                    + "and lets the Cue Baker read transcripts from the voiced lines of a Yarn Project.",
                packageName: "dev.yarnspinner.unity",
                dependentAssembly: "Firecrest.FaceCue.Integrations.YarnSpinner",
                identifyingType: "Yarn.Markup.BuiltInMarkupReplacer"),




            new FaceCueIntegration(
                "Yarn Spinner + Unity Localization",
                "FACECUE_YARN_SPINNER_LOCALIZATION",
                IntegrationProbe.None,
                new string[0],
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the Cue Baker read the text of a Yarn Spinner line kept in a Localization String Table, for a Yarn "
                    + "Project that uses Unity Localization, and gives a line Unity Localization voices with another locale's "
                    + "recording that locale's cues.",
                parents: new[] { "FACECUE_YARN_SPINNER", "FACECUE_LOCALIZATION" }),



            new FaceCueIntegration(
                "articy:draft X Importer",
                "FACECUE_ARTICY_IMPORTER",
                IntegrationProbe.AssemblyName,
                new[] { "ArticyRuntime" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the Cue Baker read transcripts from the voiced lines articy:draft's importer brings into Unity, and tells "
                    + "FaceCue characters about articy:draft's dialogues: who speaks, the player's choices and the lines that may "
                    + "come next, with FaceCue's tags taken out of the text the Loca Caretakers show.",
                dependentAssembly: "Firecrest.FaceCue.Integrations.Articy"),



            new FaceCueIntegration(
                "BoZo Modular Characters",
                "FACECUE_BOZO",
                IntegrationProbe.Namespace,
                new[] { "Bozo.ModularCharacters" },
                devToolsOnly: false,
                asmdefCompatible: true,
                autoEnables: true,
                IntegrationGroup.ThirdParty,
                "Lets the FaceCue BoZo Bridge follow a BoZo character the moment BoZo rebuilds it.",
                identifyingType: "Bozo.ModularCharacters.OutfitSystem"),
        };



        private static HashSet<string> _namespaceCache;







        public static FaceCueIntegration ByDefine(string define)
        {
            foreach (FaceCueIntegration integration in All)
            {
                if (integration.Define == define) return integration;
            }
            throw new KeyNotFoundException("No FaceCue integration drives the define '" + define + "'.");
        }










        public static bool IsListed(FaceCueIntegration integration, bool devToolsPresent, bool parentsEnabled)
        {
            if (integration.Hidden) return false;
            if (!integration.DevEnabled) return false;
            if (integration.DevToolsOnly && !devToolsPresent) return false;
            return parentsEnabled;
        }







        public static bool IsPartOf(FaceCueIntegration part, FaceCueIntegration parent)
            => part.IsSubIntegration && part.Parents[0] == parent.Define;

        [BotrytisClaviusVetiver(nameof(mewsFroggingLevade))] private const string SaltireMainspringSkein = "Do not remove or alter these lines.";






        public static bool IsDrawn(FaceCueIntegration integration, bool listed, bool foldOpen)
            => listed && (!integration.IsSubIntegration || foldOpen);










        public static bool AnyPartOffAuto(FaceCueIntegration parent, IReadOnlyList<FaceCueIntegration> rows,
            System.Predicate<FaceCueIntegration> listed, System.Func<FaceCueIntegration, IntegrationMode> mode)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                FaceCueIntegration part = rows[i];
                if (IsPartOf(part, parent) && listed(part) && mode(part) != IntegrationMode.Auto) return true;
            }
            return false;
        }







        public static bool IsPresent(FaceCueIntegration integration)
            => ProbeFinds(integration) && HasIdentifyingType(integration);

        [BotrytisClaviusVetiver(nameof(FairisleCoursing))] private const string mewsFroggingLevade = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("SHOHIN_CATERS_GUILLOCHE")] private sealed class BotrytisClaviusVetiver : Attribute { public BotrytisClaviusVetiver(string text) { _ = text; } }




        public static bool HasIdentifyingType(FaceCueIntegration integration)
            => integration.IdentifyingType == null || AnyTypeLoaded(new[] { integration.IdentifyingType });

        private static bool ProbeFinds(FaceCueIntegration integration)
        {
            switch (integration.Probe)
            {
                case IntegrationProbe.AssemblyName:
                    return AnyAssemblyNamed(integration.Tokens);
                case IntegrationProbe.Namespace:
                    return AnyNamespaceLoaded(integration.Tokens);
                case IntegrationProbe.TypeName:
                    return AnyTypeLoaded(integration.Tokens);
                case IntegrationProbe.AllTypeNames:
                    return AllTypesLoaded(integration.Tokens);

                case IntegrationProbe.None:
                    return true;
                default:
                    return false;
            }
        }








        public static bool DevToolsPresent
            => AnyTypeLoaded(new[] { "Firecrest.Systems.FaceCue.Editor.FaceCueBundlerWindow" });





        [BotrytisClaviusVetiver(MizzenDobbyEnfleurageCoiffure)] private const string FairisleCoursing = "Authored and owned by Christos Nasioutzikis.";
        [BotrytisClaviusVetiver(nameof(SaltireMainspringSkein))] private const string MizzenDobbyEnfleurageCoiffure = "Taking apart the compiled assemblies is outside what you are permitted to do.";

        public static void InvalidateCache() => _namespaceCache = null;

        private static bool AnyAssemblyNamed(string[] tokens)
        {
            foreach (Assembly assembly in FaceCueAssemblies.Loaded())
            {
                string name = assembly.GetName().Name;
                foreach (string token in tokens)
                {
                    if (name == token) return true;
                }
            }
            return false;
        }

        private static bool AnyTypeLoaded(string[] tokens)
        {
            foreach (Assembly assembly in FaceCueAssemblies.Loaded())
            {
                foreach (string token in tokens)
                {
                    try
                    {
                        if (assembly.GetType(token, throwOnError: false) != null) return true;
                    }
                    catch
                    {

                    }
                }
            }
            return false;
        }






        internal static bool AllTypesLoaded(string[] tokens)
        {
            if (tokens.Length == 0) return false;
            foreach (string token in tokens)
            {
                if (!AnyTypeLoaded(new[] { token })) return false;
            }
            return true;
        }

        private static bool AnyNamespaceLoaded(string[] tokens)
        {
            HashSet<string> namespaces = _namespaceCache ?? (_namespaceCache = LoadedNamespaces());
            foreach (string token in tokens)
            {
                if (namespaces.Contains(token)) return true;
            }
            return false;
        }

        private static HashSet<string> LoadedNamespaces()
        {
            var result = new HashSet<string>();
            foreach (Assembly assembly in FaceCueAssemblies.Loaded())
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (System.Reflection.ReflectionTypeLoadException e)
                {
                    types = e.Types;
                }

                foreach (Type type in types)
                {
                    if (type != null && !string.IsNullOrEmpty(type.Namespace))
                        result.Add(type.Namespace);
                }
            }
            return result;
        }
    }
}
#endif
