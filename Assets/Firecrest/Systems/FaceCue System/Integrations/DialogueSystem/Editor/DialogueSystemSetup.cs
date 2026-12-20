// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using PixelCrushers.DialogueSystem;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	[InitializeOnLoad]
	internal static class DialogueSystemSetup
	{
		private static DialogueSystemController[] _controllers;
		private static FaceCueDialogueSystemIntegrationManager[] _managers;
		private static DialogueActor[] _actors;
		private static SMSDialogueUI[] _plainSmsUIs;



		private static readonly Dictionary<string, string> _actorNames = new Dictionary<string, string>();
		private static DialogueDatabase _actorNamesSelected;
		private static bool _actorNamesPlaying;
		private static double _actorNamesRead;

		static DialogueSystemSetup()
		{
			EditorApplication.hierarchyChanged += Forget;
		}

		internal static void Forget()
		{
			_controllers = null;
			_managers = null;
			_actors = null;
			_plainSmsUIs = null;
			_actorNames.Clear();
		}

		internal static DialogueSystemController[] Controllers => Kept(ref _controllers);
		internal static FaceCueDialogueSystemIntegrationManager[] Managers => Kept(ref _managers);
		internal static DialogueActor[] Actors => Kept(ref _actors);



		internal static SMSDialogueUI[] PlainSmsDialogueUIs
		{
			get
			{
				if (AnyDestroyed(_plainSmsUIs)) _plainSmsUIs = null;
				return _plainSmsUIs ?? (_plainSmsUIs = FindPlainSms());
			}
		}



		private static T[] Kept<T>(ref T[] kept) where T : Object
		{
			if (AnyDestroyed(kept)) kept = null;
			return kept ?? (kept = Find<T>());
		}

		private static bool AnyDestroyed<T>(T[] kept) where T : Object
		{
			if (kept == null) return false;
			for (int i = 0; i < kept.Length; i++)
				if (kept[i] == null) return true;
			return false;
		}

		private static SMSDialogueUI[] FindPlainSms()
		{
			var found = new List<SMSDialogueUI>();
			for (int s = 0; s < UnityEngine.SceneManagement.SceneManager.sceneCount; s++)
			{
				UnityEngine.SceneManagement.Scene scene = UnityEngine.SceneManagement.SceneManager.GetSceneAt(s);
				if (!scene.isLoaded) continue;
				foreach (GameObject root in scene.GetRootGameObjects())
				foreach (SMSDialogueUI ui in root.GetComponentsInChildren<SMSDialogueUI>(true))
					if (!(ui is FaceCueSMSDialogueUI)) found.Add(ui);
			}
			return found.ToArray();
		}

		private static T[] Find<T>() where T : Object
		{

#if UNITY_6000_6_OR_NEWER
			return Object.FindObjectsByType<T>();
#elif UNITY_2023_1_OR_NEWER
			return Object.FindObjectsByType<T>(FindObjectsSortMode.None);
#else
			return Object.FindObjectsOfType<T>();
#endif
		}


		internal static Transform Subject(FaceCueDialogueSystemBridge bridge)
		{
			if (bridge.Identity == FaceCueDialogueSystemIdentity.ChosenHere) return bridge.transform;
			DialogueActor actor = bridge.DialogueActor;
			return actor != null ? actor.transform : bridge.transform;
		}



		internal static AudioSource PlayedOn(Transform subject)
		{
			if (subject == null) return null;
			DialogueActor actor = subject.GetComponent<DialogueActor>();
			if (actor != null && actor.audioSource != null) return actor.audioSource;
			return subject.GetComponentInChildren<AudioSource>();
		}

		internal static AudioSource FollowedBy(FaceCueDialogueSystemBridge bridge)
		{
			FaceCueCharacter character = bridge.Character;
			return character != null && character.Speaker != null ? character.Speaker.AudioSource : null;
		}

		internal static bool SharesVoice(FaceCueDialogueSystemBridge bridge)
		{
			AudioSource followed = FollowedBy(bridge);
			return followed != null && PlayedOn(Subject(bridge)) == followed;
		}


		internal static string VoiceRowText(FaceCueDialogueSystemBridge bridge)
		{
			if (!SharesVoice(bridge)) return "Not FaceCue's";
			Transform subject = Subject(bridge);
			DialogueActor actor = subject != null ? subject.GetComponent<DialogueActor>() : null;
			return actor != null && actor.audioSource != null ? "FaceCue's" : "FaceCue's (by fallback)";
		}

		internal static void SetDialogueActorAudioSource(DialogueActor actor, AudioSource source, bool recordUndo)
		{
			if (actor == null) return;
			FaceCuePrefabSafeEdit.EditComponent(actor, "Set Dialogue Actor Audio Source", so =>
			{
				SerializedProperty prop = so.FindProperty("audioSource");
				if (prop != null) prop.objectReferenceValue = source;
			}, recordUndo);
		}

		internal static void SetFaceCueAudioSource(FaceCueDialogueSystemBridge bridge, AudioSource source)
		{
			FaceCueCharacter character = bridge != null ? bridge.Character : null;
			if (character == null || character.Speaker == null) return;
			FaceCuePrefabSafeEdit.EditComponent(character.Speaker, "Set FaceCue Audio Source", so =>
			{
				SerializedProperty field = so.FindProperty("_audioSource");
				if (field != null) field.objectReferenceValue = source;
				SerializedProperty unconfirmed = so.FindProperty("_audioSourceUnconfirmed");
				if (unconfirmed != null) unconfirmed.boolValue = false;
			});
		}

		internal static void SetBridgeField(FaceCueDialogueSystemBridge bridge, string field, System.Action<SerializedProperty> write)
		{
			if (bridge == null || string.IsNullOrEmpty(field) || write == null) return;
			FaceCuePrefabSafeEdit.EditComponent(bridge, "Update Dialogue System Bridge", so =>
			{
				SerializedProperty property = so.FindProperty(field);
				if (property != null) write(property);
			});
		}



		internal static string ActorNameOf(string value)
		{
			if (string.IsNullOrEmpty(value) || !LooksLikeGuid(value)) return value;

			double now = EditorApplication.timeSinceStartup;
			if (_actorNamesSelected != EditorTools.selectedDatabase || _actorNamesPlaying != Application.isPlaying
			    || now - _actorNamesRead > 2.0)
			{
				_actorNames.Clear();
				_actorNamesSelected = EditorTools.selectedDatabase;
				_actorNamesPlaying = Application.isPlaying;
				_actorNamesRead = now;
			}
			if (_actorNames.TryGetValue(value, out string kept)) return kept;
			Actor actor = FindActor(value);
			string name = actor != null ? actor.Name : null;
			_actorNames[value] = name;
			return name;
		}


		internal static string ActorLabel(string value)
		{
			if (string.IsNullOrEmpty(value)) return "None chosen";
			string name = ActorNameOf(value);
			if (name != null) return name;
			return HasActorDatabase ? "Not in the database" : "No database to look it up in";
		}

		internal static bool LooksLikeGuid(string value) =>
			value != null && value.Length == 36 && value[8] == '-' && value[13] == '-' && value[18] == '-' && value[23] == '-'
			&& System.Guid.TryParse(value, out _);



		private static Actor FindActor(string nameOrGuid)
		{
			if (Application.isPlaying)
			{
				DialogueDatabase running = RunningDatabase;
				return running != null ? running.GetActor(nameOrGuid) : null;
			}

			Actor actor = EditorTools.selectedDatabase != null ? EditorTools.selectedDatabase.GetActor(nameOrGuid) : null;
			DialogueSystemController[] controllers = Controllers;
			for (int i = 0; actor == null && i < controllers.Length; i++)
			{
				DialogueDatabase database = controllers[i] != null ? controllers[i].initialDatabase : null;
				if (database != null) actor = database.GetActor(nameOrGuid);
			}
			return actor;
		}

		private static bool HasActorDatabase
		{
			get
			{
				if (Application.isPlaying) return RunningDatabase != null;
				if (EditorTools.selectedDatabase != null) return true;
				DialogueSystemController[] controllers = Controllers;
				for (int i = 0; i < controllers.Length; i++)
					if (controllers[i] != null && controllers[i].initialDatabase != null) return true;
				return false;
			}
		}


		private static DialogueDatabase RunningDatabase =>
			DialogueManager.hasInstance && DialogueManager.instance.databaseManager != null
				? DialogueManager.instance.databaseManager.masterDatabase
				: null;

		internal static void Select(Object target)
		{
			if (target == null) return;
			Selection.activeObject = target;
			EditorGUIUtility.PingObject(target);
		}

		internal static string Key(Object target) => GlobalObjectId.GetGlobalObjectIdSlow(target).ToString();


		internal static bool IsDismissed(FaceCueDialogueSystemBridge bridge, string key)
		{
			SerializedProperty list = new SerializedObject(bridge).FindProperty("_dismissedSetupNotes");
			if (list == null) return false;
			for (int i = 0; i < list.arraySize; i++)
				if (list.GetArrayElementAtIndex(i).stringValue == key) return true;
			return false;
		}
	}
}
#endif
