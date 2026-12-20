// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR && FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

using global::Naninovel;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
    internal sealed class FaceCueNaninovelBridgeCheck : IFaceCueSourceCheck
    {
        private readonly List<FaceCueSourceIssue> _managerIssues = new List<FaceCueSourceIssue>();
        private readonly FaceCueNaninovelManagerCheck _managerCheck = new FaceCueNaninovelManagerCheck();

        public Type ComponentType => typeof(FaceCueNaninovelBridge);

        public void Check(Component source, List<FaceCueSourceIssue> issues)
        {
            var bridge = (FaceCueNaninovelBridge)source;
            if (InAScene(bridge)) CheckManager(issues);
            CheckActor(bridge, issues);
        }


        private static bool InAScene(Component component) =>
            component.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(component)
                                                 && PrefabStageUtility.GetPrefabStage(component.gameObject) == null;

        private void CheckManager(List<FaceCueSourceIssue> issues)
        {
            FaceCueNaninovelIntegrationManager[] managers = NaninovelSceneSetup.Managers;
            if (managers.Length > 0)
            {
                _managerIssues.Clear();
                _managerCheck.Check(managers[0], _managerIssues);
                for (int i = 0; i < _managerIssues.Count; i++)
                {
                    if (!_managerIssues[i].NeedsAttention) continue;
                    FaceCueNaninovelIntegrationManager manager = managers[0];
                    issues.Add(FaceCueSourceIssue.Warning("The Integration Manager needs your attention.")
                        .WithExplanation("Integration Manager Needs Attention",
                            "The Integration Manager in this scene has a setup problem, and every character's bridge depends " +
                            "on it. Its inspector says what, and how to fix it.")
                        .WithButton("Select the Integration Manager", () => Selection.activeObject = manager));
                    break;
                }
                return;
            }

            issues.Add(FaceCueSourceIssue.Warning("This scene has no Integration Manager.")
                .WithExplanation("No Integration Manager",
                    "The FaceCue Naninovel Integration Manager follows every Naninovel line, moves each speaker's mouth onto " +
                    "the voice, and tells each character's bridge its part. With none in the scene, the game makes one with the " +
                    "default settings when the first character starts.\n\nAdd one to the scene that starts Naninovel to choose " +
                    "its settings.")
                .WithButton("Add Integration Manager", NaninovelSceneSetup.AddManager));
        }


        private static void CheckActor(FaceCueNaninovelBridge bridge, List<FaceCueSourceIssue> issues)
        {
            if (bridge.GetComponentInParent<GenericCharacterBehaviour>(true) != null) return;
            if (bridge.GetComponentInParent<TransientCharacter>(true) != null) return;
            Transform root = bridge.transform.root;
            issues.Add(FaceCueSourceIssue.Warning("This character has no Naninovel character.")
                .WithExplanation("Not a Naninovel Character",
                    "Naninovel plays a character as a generic actor, a prefab with a Generic Character Behaviour on its root, or " +
                    "in dialogue mode as a character in the scene with a Transient Character component. This bridge sits on " +
                    "neither, so no line ever reaches it.\n\n" +
                    "For a generic actor, add a Generic Character Behaviour to the prefab's root and name the prefab in the " +
                    "character's Naninovel configuration. For dialogue mode, add a Transient Character to the character.")
                .WithButton("Add Generic Character Behaviour", () =>
                {
                    if (root == null || root.GetComponent<GenericCharacterBehaviour>() != null) return;
                    FaceCuePrefabSafeEdit.AddComponent(root.gameObject, typeof(GenericCharacterBehaviour), "Add Generic Character Behaviour");
                }));
        }
    }

    internal sealed class FaceCueNaninovelManagerCheck : IFaceCueSourceCheck
    {
        public Type ComponentType => typeof(FaceCueNaninovelIntegrationManager);

        public void Check(Component source, List<FaceCueSourceIssue> issues)
        {
            if (NaninovelSceneSetup.Managers.Length > 1)
                issues.Add(FaceCueSourceIssue.Warning("This scene has two Integration Managers.")
                    .WithExplanation("Two Integration Managers",
                        "Only one of them follows the lines, so the other's settings do nothing. Remove one."));

            Type other = NaninovelSceneSetup.OtherTextLocalizer();
            if (other != null)
                issues.Add(FaceCueSourceIssue.Warning("Your project replaces Naninovel's text localizer too, with " +
                                                      NaninovelSceneSetup.Braced(other.Name) + ".")
                    .WithExplanation("Two Text Localizers",
                        "FaceCue takes its tags out of the text the player reads by replacing Naninovel's text localizer, and " +
                        NaninovelSceneSetup.Braced(other.Name) + " replaces it as well. Naninovel then starts both, and only one " +
                        "of them is used, so the player may see FaceCue's tags.\n\n" +
                        "Derive " + NaninovelSceneSetup.Braced(other.Name) + " from FaceCueNaninovelTextLocalizer and name " +
                        "FaceCueNaninovelTextLocalizer as the service it replaces, and it runs alone with the cleaning kept. Or " +
                        "keep it, start it ahead of FaceCue's with an initialization priority below 0, and call " +
                        "FaceCueDisplayText.Clean on the text its Resolve returns."));

            CheckCommandNames((FaceCueNaninovelIntegrationManager)source, issues);
        }


        private static void CheckCommandNames(FaceCueNaninovelIntegrationManager manager, List<FaceCueSourceIssue> issues)
        {
            IReadOnlyList<NaninovelCommandClashes.Clash> clashes = NaninovelCommandClashes.Found;
            for (int i = 0; i < clashes.Count; i++)
            {
                NaninovelCommandClashes.Clash clash = clashes[i];
                if (manager.IsClashDismissed(clash.Key)) continue;
                issues.Add(FaceCueSourceIssue.Warning(
                        "Your own command " + NaninovelSceneSetup.Braced("@" + clash.Command) + " (" + clash.Type.Name + ") has " +
                        "the name of FaceCue's, so Naninovel runs only one of them. Write @" + clash.LongName + " for FaceCue's.")
                    .WithDismiss(() => NaninovelSceneSetup.DismissClash(manager, clash.Key)));
            }
        }
    }



    internal static class NaninovelCommandClashes
    {
        internal readonly struct Clash
        {
            internal readonly string Command;
            internal readonly string LongName;
            internal readonly Type Type;

            internal Clash(string command, string longName, Type type)
            {
                Command = command;
                LongName = longName;
                Type = type;
            }

            internal string Key => Command + "|" + Type.FullName;
        }

        private static readonly (string Alias, string LongName, Type Ours)[] s_ours =
        {
            ("emotion", "facecueEmotion", typeof(FaceCueEmotion)),
            ("think", "facecueThink", typeof(FaceCueThinking)),
            ("gaze", "facecueGaze", typeof(FaceCueGaze)),
        };

        private static List<Clash> s_found;

        internal static IReadOnlyList<Clash> Found => s_found ??= Find();

        private static List<Clash> Find()
        {
            var found = new List<Clash>();
            foreach (Type type in UnityEditor.TypeCache.GetTypesDerivedFrom<Command>())
            {
                if (type.IsAbstract) continue;

                var alias = (Command.AliasAttribute)Attribute.GetCustomAttribute(type, typeof(Command.AliasAttribute), false);
                string key = alias != null && !string.IsNullOrEmpty(alias.Alias) ? alias.Alias : type.Name;
                string taken = TakenBy(key, type);
                if (taken == null) continue;
                for (int i = 0; i < s_ours.Length; i++)
                    if (s_ours[i].Alias == taken) found.Add(new Clash(taken, s_ours[i].LongName, type));
            }
            return found;
        }


        internal static string TakenBy(string key, Type type)
        {
            for (int i = 0; i < s_ours.Length; i++)
            {
                if (!string.Equals(key, s_ours[i].Alias, StringComparison.OrdinalIgnoreCase)) continue;
                return s_ours[i].Ours.IsAssignableFrom(type) ? null : s_ours[i].Alias;
            }
            return null;
        }
    }

    internal static class NaninovelSceneSetup
    {
        internal static FaceCueNaninovelIntegrationManager[] Managers
        {
            get
            {

#if UNITY_6000_6_OR_NEWER
                return UnityEngine.Object.FindObjectsByType<FaceCueNaninovelIntegrationManager>();
#elif UNITY_2023_1_OR_NEWER
                return UnityEngine.Object.FindObjectsByType<FaceCueNaninovelIntegrationManager>(FindObjectsSortMode.None);
#else
                return UnityEngine.Object.FindObjectsOfType<FaceCueNaninovelIntegrationManager>();
#endif
            }
        }

        internal static void AddManager()
        {
            var holder = new GameObject("FaceCue Naninovel Integration Manager");
            Undo.RegisterCreatedObjectUndo(holder, "Add Naninovel Integration Manager");
            Undo.AddComponent<FaceCueNaninovelIntegrationManager>(holder);
            Selection.activeObject = holder;
        }


        internal static Type OtherTextLocalizer()
        {

            foreach (Type type in UnityEditor.TypeCache.GetTypesWithAttribute<InitializeAtRuntimeAttribute>())
                if (!type.IsAbstract && ReplacesNaninovelsOwn(type)) return type;
            return null;
        }


        internal static bool ReplacesNaninovelsOwn(Type type)
        {
            if (type == null || type == typeof(FaceCueNaninovelTextLocalizer)) return false;
            var attribute = (InitializeAtRuntimeAttribute)Attribute.GetCustomAttribute(type, typeof(InitializeAtRuntimeAttribute), false);
            return attribute != null && attribute.Override == typeof(TextLocalizer);
        }

        internal static string Braced(string value) => "{" + (string.IsNullOrEmpty(value) ? "Unnamed" : value) + "}";


        internal static void DismissClash(FaceCueNaninovelIntegrationManager manager, string key)
        {
            if (manager == null) return;
            var serialized = new SerializedObject(manager);
            SerializedProperty dismissed = serialized.FindProperty("_dismissedCommandClashes");
            if (dismissed == null) return;
            dismissed.arraySize++;
            dismissed.GetArrayElementAtIndex(dismissed.arraySize - 1).stringValue = key;
            serialized.ApplyModifiedProperties();
        }
    }
}
#endif
