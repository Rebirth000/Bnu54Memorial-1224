// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR && FACECUE_YARN_SPINNER
#nullable enable
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	[InitializeOnLoad]
	internal static class YarnPresenterOrder
	{
		internal const string MoveTitle = "Move FaceCue Presenters First";
		private const string ListField = "dialoguePresenters";


		private static List<DialogueRunner>? _late;
		private static List<DialogueRunner>? _doubled;

		static YarnPresenterOrder()
		{
			EditorApplication.hierarchyChanged += Forget;
			ObjectChangeEvents.changesPublished += OnChangesPublished;
		}

		internal static void Forget()
		{
			_late = null;
			_doubled = null;
		}

		private static void OnChangesPublished(ref ObjectChangeEventStream stream) => Forget();


		internal static IReadOnlyList<DialogueRunner> LateRunners
		{
			get
			{
				Scan();
				return _late!;
			}
		}


		internal static IReadOnlyList<DialogueRunner> DoubledRunners
		{
			get
			{
				Scan();
				return _doubled!;
			}
		}

		private static void Scan()
		{

			if (_late != null && _doubled != null && AllAlive(_late) && AllAlive(_doubled)) return;
			var late = new List<DialogueRunner>();
			var doubled = new List<DialogueRunner>();
			for (int s = 0; s < SceneManager.sceneCount; s++)
			{
				Scene scene = SceneManager.GetSceneAt(s);
				if (!scene.isLoaded) continue;
				foreach (GameObject root in scene.GetRootGameObjects())
					foreach (DialogueRunner runner in root.GetComponentsInChildren<DialogueRunner>(true))
					{
						if (IsLate(runner)) late.Add(runner);
						if (IsDoubled(runner)) doubled.Add(runner);
					}
			}
			_late = late;
			_doubled = doubled;
		}

		private static bool AllAlive(List<DialogueRunner> runners)
		{
			for (int i = 0; i < runners.Count; i++)
				if (runners[i] == null) return false;
			return true;
		}

		internal static bool IsLate(DialogueRunner runner)
		{
			bool showsText = false;
			foreach (DialoguePresenterBase? presenter in runner.DialoguePresenters)
			{
				if (presenter is FaceCueVoiceOverPresenter) return showsText;
				if (presenter is LinePresenter || presenter is OptionsPresenter) showsText = true;
			}
			return false;
		}

		internal static bool IsDoubled(DialogueRunner runner)
		{
			bool yarns = false;
			bool faceCues = false;
			foreach (DialoguePresenterBase? presenter in runner.DialoguePresenters)
			{
				yarns |= presenter is VoiceOverPresenter;
				faceCues |= presenter is FaceCueVoiceOverPresenter;
			}
			return yarns && faceCues;
		}

		internal static void MoveAllFirst()
		{
			IReadOnlyList<DialogueRunner> late = LateRunners;
			if (late.Count == 0) return;
			Undo.SetCurrentGroupName(MoveTitle);
			int group = Undo.GetCurrentGroup();
			for (int i = 0; i < late.Count; i++) MoveFirst(late[i]);
			Undo.CollapseUndoOperations(group);
			Forget();
		}



		internal static void MoveFirst(DialogueRunner runner)
		{
			DialogueRunner owner = runner;
			if (PrefabUtility.IsPartOfPrefabInstance(runner))
			{
				DialogueRunner? source = PrefabUtility.GetCorrespondingObjectFromSource(runner);
				if (source != null && !ListOverridden(runner, source)) owner = source;
			}
			FaceCuePrefabSafeEdit.EditComponent(owner, MoveTitle, serialized =>
			{
				SerializedProperty list = serialized.FindProperty(ListField);
				if (list == null) return;
				for (int i = 0; i < list.arraySize; i++)
				{
					if (!(list.GetArrayElementAtIndex(i).objectReferenceValue is FaceCueVoiceOverPresenter)) continue;
					list.MoveArrayElement(i, 0);
					return;
				}
			});
		}

		private static bool ListOverridden(DialogueRunner runner, DialogueRunner source)
		{
			PropertyModification[]? changes = PrefabUtility.GetPropertyModifications(runner);
			if (changes == null) return false;
			for (int i = 0; i < changes.Length; i++)
				if (changes[i].target == source && changes[i].propertyPath.StartsWith(ListField, System.StringComparison.Ordinal))
					return true;
			return false;
		}
	}
}
#endif
