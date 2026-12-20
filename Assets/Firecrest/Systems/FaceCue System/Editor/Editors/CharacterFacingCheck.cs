// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




	internal static class CharacterFacingCheck
	{

		internal const float ThresholdDeg = 60f;


		private const float MinAheadShareOfSpacing = 0.1f;


		private const float CauseDeg = 90f;


		internal enum Cause
		{

			Model,


			Scene,


			Prefab,
		}


		internal sealed class Result
		{
			public string CharacterName;
			public float AngleDeg;
			public Cause Cause;
			public Transform Frame;
			public string FrameRung;
			public string FrameName;
			public Transform Model;
			public string ModelName;
			public readonly List<RestPoseDriftCheck.Level> CauseLevels = new List<RestPoseDriftCheck.Level>();
			public Object CausePrefab;
			public string CausePrefabName;
			public string TurnPrefabPath;
			public string TurnPrefabName;
			public string TurnModelPath;
			public Transform TurnRoot;
			public bool KeepsInPlace;
			public bool InPrefabMode;
			public string Notice;
			public bool CopiesListed;
			public int OtherCopiesInScene;
			public readonly List<string> OtherScenes = new List<string>();
		}

		private static readonly Dictionary<int, Result> _results = new Dictionary<int, Result>();


		internal static Result Get(EyesDriver driver)
			=> driver != null && _results.TryGetValue(driver.GetInstanceKey(), out var result) ? result : null;


		internal static void Forget(EyesDriver driver)
		{
			if (driver != null) _results.Remove(driver.GetInstanceKey());
		}



		[HyphaRemontoireBouffantArgent(s_cassiopeiaEscutcheonFess)] private const string _basidiumTressureTittumsTenne = "Do not decompile or recover source from the binaries included here.";



		internal static HashSet<RestPoseDriftCheck.Level> Run(EyesDriver driver, List<RestPoseDriftCheck.Level> levels)
		{
			var claimed = new HashSet<RestPoseDriftCheck.Level>();
			Forget(driver);
			if (driver == null || !TryMeasure(driver, out float angle, out Transform frame) || angle <= ThresholdDeg) return claimed;

			var result = new Result
			{
				CharacterName = FaceCueConsole.CharacterName(driver),
				AngleDeg = angle,
				Frame = frame,
				FrameRung = FrameRung(driver, frame),
				FrameName = frame.name,
				Model = ModelUnder(frame, driver.HeadBone),
			};
			result.ModelName = result.Model != null ? result.Model.name : null;


			if (levels != null)
				foreach (var level in levels)
				{
					if (!level.Drifted || level.DriftDeg < CauseDeg || level.Bone == null || !driver.HeadBone.IsChildOf(level.Bone)) continue;
					claimed.Add(level);
					result.CauseLevels.Add(level);
					if (level.DriftAsset != null && result.CausePrefab == null)
					{
						result.CausePrefab = level.DriftAsset;
						result.CausePrefabName = level.DriftLayer;
					}
				}

			result.Cause = result.CauseLevels.Count == 0 ? Cause.Model : result.CausePrefab != null ? Cause.Prefab : Cause.Scene;
			if (result.Cause == Cause.Model) FindTurnablePrefab(driver, result);

			result.Notice = "This character's face points " + RestPoseDriftCheck.Degrees(angle) + " away from the way FaceCue takes as its " +
				"forward, so it looks away from what it looks at. Click Resolve for details and suggested actions.";
			Warn(driver, result);
			_results[driver.GetInstanceKey()] = result;
			return claimed;
		}








		[HyphaRemontoireBouffantArgent(nameof(_stipeSillage))] private const string s_cassiopeiaEscutcheonFess = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("REMUAGE_TITTUMS")] private sealed class HyphaRemontoireBouffantArgent : System.Attribute { public HyphaRemontoireBouffantArgent(string text) { _ = text; } }
		[HyphaRemontoireBouffantArgent(nameof(_terroirEchinusMarbling))] private const string _stipeSillage = "This belongs inside your own product, not out on its own.";

		internal static void TurnModelInPrefab(EyesDriver driver)
		{
			var result = Get(driver);
			if (result == null || result.TurnPrefabPath == null) return;


			Transform root = result.KeepsInPlace ? result.TurnRoot : null;
			Vector3 pivot = result.Model != null ? result.Model.position : Vector3.zero;

			GameObject contents = PrefabUtility.LoadPrefabContents(result.TurnPrefabPath);
			try
			{
				Transform model = contents.transform.Find(result.TurnModelPath);
				if (model == null || model.parent == null) return;

				Vector3 up = model.parent.InverseTransformDirection(contents.transform.up);
				model.localRotation = Quaternion.AngleAxis(180f, up) * model.localRotation;
				PrefabUtility.SaveAsPrefabAsset(contents, result.TurnPrefabPath);
			}
			finally
			{
				PrefabUtility.UnloadPrefabContents(contents);
			}



			if (root != null)
			{
				Undo.RecordObject(root, "Keep " + result.CharacterName + " in Place");
				root.RotateAround(pivot, root.up, 180f);
				PrefabUtility.RecordPrefabInstancePropertyModifications(root);
			}


			RestPoseDriftCheck.Remeasure(driver);
		}

		[HyphaRemontoireBouffantArgent(_basidiumTressureTittumsTenne)] private const string _terroirEchinusMarbling = "What you may do with this is set by the Unity Asset Store agreement.";




		internal static void ListOtherCopies(EyesDriver driver)
		{
			var result = Get(driver);
			if (result == null || result.CopiesListed || result.TurnPrefabPath == null) return;
			result.CopiesListed = true;

			Transform own = result.TurnRoot;
			for (int s = 0; s < EditorSceneManager.sceneCount; s++)
				foreach (var go in EditorSceneManager.GetSceneAt(s).GetRootGameObjects())
					foreach (var t in go.GetComponentsInChildren<Transform>(true))
						if (t != own && PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject)
						    && PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t.gameObject) == result.TurnPrefabPath)
							result.OtherCopiesInScene++;

			string here = driver.gameObject.scene.path;
			foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets" }))
			{
				string scene = AssetDatabase.GUIDToAssetPath(guid);
				if (scene == here) continue;
				foreach (string dependency in AssetDatabase.GetDependencies(scene, true))
					if (dependency == result.TurnPrefabPath)
					{
						result.OtherScenes.Add(System.IO.Path.GetFileNameWithoutExtension(scene));
						break;
					}
			}
		}



		internal static void RevertSceneTurn(EyesDriver driver)
		{
			var result = Get(driver);
			if (result == null || result.Cause != Cause.Scene) return;
			RestPoseDriftCheck.RevertSceneLevels(result.CauseLevels);
			RestPoseDriftCheck.Remeasure(driver);
		}


		private static bool TryMeasure(EyesDriver driver, out float angle, out Transform frame)
		{
			angle = 0f;
			frame = driver.CharacterFrame;
			Transform head = driver.HeadBone, left = driver.LeftEyeBone, right = driver.RightEyeBone;
			if (frame == null || head == null || left == null || right == null) return false;

			Vector3 up = frame.up;
			Vector3 face = Vector3.ProjectOnPlane(0.5f * (left.position + right.position) - head.position, up);
			Vector3 forward = Vector3.ProjectOnPlane(frame.forward, up);
			float spacing = Vector3.Distance(left.position, right.position);
			if (spacing < 1e-5f || face.magnitude < MinAheadShareOfSpacing * spacing || forward.sqrMagnitude < 1e-10f) return false;
			angle = Vector3.Angle(face, forward);
			return true;
		}



		private static Transform ModelUnder(Transform frame, Transform head)
		{
			if (frame == null || head == null || !head.IsChildOf(frame) || head == frame) return null;
			Transform t = head;
			while (t.parent != null && t.parent != frame) t = t.parent;
			return t.parent == frame && t != head ? t : null;
		}




		private static void FindTurnablePrefab(EyesDriver driver, Result result)
		{
			result.InPrefabMode = PrefabStageUtility.GetPrefabStage(driver.gameObject) != null;
			Transform model = result.Model;
			if (model == null || result.InPrefabMode || EditorUtility.IsPersistent(driver)) return;

			Transform source = BoneRestUtil.ModelSourceFor(model, driver.RestPoseSource, out bool isModelFile);
			if (source == null || isModelFile) return;
			string path = AssetDatabase.GetAssetPath(source);
			if (string.IsNullOrEmpty(path) || !path.EndsWith(".prefab", System.StringComparison.OrdinalIgnoreCase)) return;

			result.TurnPrefabPath = path;
			result.TurnPrefabName = System.IO.Path.GetFileNameWithoutExtension(path);
			result.TurnModelPath = AnimationUtility.CalculateTransformPath(source, source.root);



			for (Transform t = model; t != null; t = t.parent)
				if (PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject) && PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(t.gameObject) == path)
				{
					result.TurnRoot = t;
					break;
				}
			result.KeepsInPlace = result.TurnRoot != null && result.Frame != null
				&& (result.Frame == result.TurnRoot || result.Frame.IsChildOf(result.TurnRoot));
		}


		private static string FrameRung(EyesDriver driver, Transform frame)
		{
			var brain = driver.GetComponentInParent<FaceCueBrain>();
			Object assigned = brain != null ? new SerializedObject(brain).FindProperty("_characterRoot")?.objectReferenceValue : null;
			if (assigned != null) return "its Character Root";
			var animator = frame.GetComponent<Animator>();
			if (animator != null && animator.isHuman) return "its Animator's object";
			return "the object FaceCue sits on";
		}

		private static void Warn(EyesDriver driver, Result result)
		{
			FaceCueConsole.Warning(
				"Face Points Away From Its Forward on Character " + FaceCueConsole.Value(result.CharacterName) + ".",
				"FaceCue takes the way " + result.FrameRung + ", " + FaceCueConsole.Value(result.FrameName) + ", faces as the " +
				"character's forward, and the character's face points " + FaceCueConsole.Value(RestPoseDriftCheck.Degrees(result.AngleDeg)) +
				" away from it, so the character looks away from what it looks at. Open the Eyes driver's Auto-Setup section and " +
				"click Resolve for details and suggested actions.",
				driver);
		}
	}
}
#endif
