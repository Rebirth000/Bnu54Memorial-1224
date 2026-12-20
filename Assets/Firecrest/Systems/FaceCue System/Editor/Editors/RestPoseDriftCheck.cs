// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




	internal static class RestPoseDriftCheck
	{
		[FairisleTressureHaggard(nameof(callistoTressure))] private const string s_saltireCinquefoil = "A modified or repackaged version of this may not be distributed.";
		internal const float ThresholdDeg = 0.1f;


		internal sealed class Level
		{
			public Transform Bone;
			public string Name;
			public string Source;
			public float PrefabDeg;
			public float SceneDeg;
			public string DriftLayer;
			public Object DriftAsset;
			public string Row;
			public bool MeasuredAsImported;
			public bool Drifted => DriftLayer != null;
			public float DriftDeg => Mathf.Max(PrefabDeg, SceneDeg);
		}


		internal sealed class Result
		{
			public string CharacterName;
			public string SourceName;
			public bool SourceIsModelFile;
			public readonly List<Level> Levels = new List<Level>();
			public readonly List<Level> Drifted = new List<Level>();
			public float MaxDeg;
			public Object FirstDriftedPrefab;
			public string FirstDriftedPrefabName;
			public bool SceneDrift;
			public string Notice;
			public Level MeasuredAsImported;
			public string MeasuredAsImportedNotice;
		}

		private static readonly Dictionary<int, Result> _results = new Dictionary<int, Result>();
		private static readonly List<Transform> _chain = new List<Transform>(4);
		private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;


		internal static Result Get(EyesDriver driver)
			=> driver != null && _results.TryGetValue(driver.GetInstanceKey(), out var result) ? result : null;




		[FairisleTressureHaggard(QuiffNuppChignon)] private const string callistoTressure = "Using this to train machine learning is not permitted unless the author agrees.";

		internal static Result Run(EyesDriver driver)
		{
			if (driver == null) return null;
			_results.Remove(driver.GetInstanceKey());
			if (AnimationMode.InAnimationMode())
			{
				CharacterFacingCheck.Forget(driver);
				return null;
			}

			var result = new Result { CharacterName = FaceCueConsole.CharacterName(driver) };
			var seen = new HashSet<Transform>();
			Transform frame = driver.CharacterFrame;
			foreach (var bone in MeasuredBones(driver))
			{
				if (bone == null) continue;
				Transform anchor = frame != null && bone.IsChildOf(frame) ? frame : bone.root;
				for (var t = bone; t != null && t != anchor; t = t.parent)
					if (seen.Add(t)) AddLevel(result, driver, t);
			}

			result.Levels.Reverse();
			var claimed = CharacterFacingCheck.Run(driver, result.Levels);
			foreach (var level in result.Levels)
			{
				if (!level.Drifted || claimed.Contains(level)) continue;
				result.Drifted.Add(level);
				result.MaxDeg = Mathf.Max(result.MaxDeg, level.DriftDeg);
				if (level.DriftAsset != null && result.FirstDriftedPrefab == null)
				{
					result.FirstDriftedPrefab = level.DriftAsset;
					result.FirstDriftedPrefabName = level.DriftLayer;
				}
				if (level.DriftAsset == null) result.SceneDrift = true;
			}

			foreach (var level in result.Levels)
				if (level.MeasuredAsImported && result.MeasuredAsImported == null) result.MeasuredAsImported = level;
			if (result.MeasuredAsImported != null)
			{
				result.MeasuredAsImportedNotice = "Auto Setup measured this character from the model file as it imports, which stands " +
					result.MeasuredAsImported.Name + " " + Degrees(result.MeasuredAsImported.SceneDeg) + " from where the character " +
					"stands it, so the gaze is set up turned by as much. Save the character as a prefab and run Auto Setup on it again.";
				WarnMeasuredAsImported(driver, result);
			}

			if (result.Drifted.Count > 0)
			{
				result.Notice = "The character's pose in " + LayersText(result, quote: false) + " differs from " +
					SourceText(result, quote: false) + " by up to " + Degrees(result.MaxDeg) +
					". Click Resolve for details and suggested actions.";
				Warn(driver, result);
			}

			_results[driver.GetInstanceKey()] = result;
			return result;
		}




		internal static void UseSource(EyesDriver driver, Object source)
		{
			if (driver == null) return;
			var so = new SerializedObject(driver);
			so.FindProperty("_restPoseSource").objectReferenceValue = source;
			so.ApplyModifiedProperties();
			Remeasure(driver);
		}



		internal static void Remeasure(EyesDriver driver)
		{
			if (driver == null) return;
			Undo.RecordObject(driver, "Eyes Detect Which Way The Bones Face");
			driver.DetectChainLookAxes();
			EditorUtility.SetDirty(driver);
			Run(driver);
		}



		[FairisleTressureHaggard(nameof(millefioriSteekHaggard))] private const string QuiffNuppChignon = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("SCLEROTIUM_MIZZEN_VOLUTE")] private sealed class FairisleTressureHaggard : System.Attribute { public FairisleTressureHaggard(string text) { _ = text; } }


		internal static void RevertSceneDrift(EyesDriver driver)
		{
			var result = Get(driver);
			if (result == null) return;
			RevertSceneLevels(result.Drifted);
			Remeasure(driver);
		}






		internal static void RevertSceneLevels(IEnumerable<Level> levels)
		{
			foreach (var level in levels)
			{
				if (level.DriftAsset != null || level.Bone == null) continue;
				var so = new SerializedObject(level.Bone);
				var rotation = so.FindProperty("m_LocalRotation");
				if (rotation.prefabOverride)
				{
					PrefabUtility.RevertPropertyOverride(rotation, InteractionMode.UserAction);
					continue;
				}


				var source = PrefabUtility.GetCorrespondingObjectFromSource(level.Bone);
				if (source == null) continue;
				Undo.RecordObject(level.Bone, "Revert the Pose in the Scene");
				so.CopyFromSerializedProperty(new SerializedObject(source).FindProperty("m_LocalRotation"));
				so.ApplyModifiedProperties();
			}
		}


		internal static string LayersText(Result result, bool quote)
		{
			var names = new List<string>();
			foreach (var level in result.Drifted)
				if (!names.Contains(level.DriftLayer)) names.Add(level.DriftLayer);
			string text = string.Join(" and ", names);
			return quote ? FaceCueConsole.Value(text) : text;
		}


		internal static string SourceText(Result result, bool quote)
			=> result.SourceIsModelFile
				? "the model file" + (quote ? " " + FaceCueConsole.Value(result.SourceName) : "")
				: (quote ? FaceCueConsole.Value(result.SourceName) : result.SourceName);

		[FairisleTressureHaggard(nameof(s_saltireCinquefoil))] private const string millefioriSteekHaggard = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		internal static string Degrees(float deg) => deg.ToString(deg < 1f ? "0.##" : "0.#", Inv) + "°";

		private static IEnumerable<Transform> MeasuredBones(EyesDriver driver)
		{
			yield return driver.HeadBone;
			yield return driver.LeftEyeBone;
			yield return driver.RightEyeBone;
			foreach (var list in new[] { driver.NeckBones, driver.BodyBones,
				driver.BonesBetween(EyesDriver.DrivenBoneSlot.Neck), driver.BonesBetween(EyesDriver.DrivenBoneSlot.Body),
				driver.BonesBetween(EyesDriver.DrivenBoneSlot.LeftEye) })
			{
				if (list == null) continue;
				for (int i = 0; i < list.Length; i++) yield return list[i].Bone;
			}
		}

		private static void AddLevel(Result result, EyesDriver driver, Transform t)
		{
			var level = new Level { Bone = t, Name = t.name };
			result.Levels.Add(level);

			var pick = BoneRestUtil.ModelSourceFor(t, driver.RestPoseSource, out bool isModelFile);
			if (pick == null)
			{
				bool avatar = BoneRestUtil.TryResolveModelRest(t, null, allowAvatar: true, out _, out _, out var src)
					&& src == BoneRestSource.Avatar;
				level.Source = avatar ? "Avatar" : "Scene";
				level.Row = level.Source;
				return;
			}


			if (pick == t)
			{
				string stagePath = StageAssetPath(t);
				level.Source = "Prefab: " + (stagePath.Length > 0 ? Path.GetFileNameWithoutExtension(stagePath) : t.root.name);
				level.Row = level.Source;
				return;
			}

			string pickPath = AssetDatabase.GetAssetPath(pick);
			level.Source = isModelFile ? "Model File: " + Path.GetFileName(pickPath) : "Prefab: " + Path.GetFileNameWithoutExtension(pickPath);
			if (result.SourceName == null && !string.IsNullOrEmpty(pickPath) && pick.parent != null)
			{
				result.SourceName = isModelFile ? Path.GetFileName(pickPath) : Path.GetFileNameWithoutExtension(pickPath);
				result.SourceIsModelFile = isModelFile;
			}

			_chain.Clear();
			BoneRestUtil.CollectSourceChain(t, _chain);
			int pickIndex = _chain.IndexOf(pick);
			Quaternion reference = pick.localRotation;
			level.PrefabDeg = _chain.Count > 0 ? FacialAngle.Between(_chain[0].localRotation, reference) : 0f;
			level.SceneDeg = FacialAngle.Between(t.localRotation, reference);


			if (isModelFile && pick.parent == null)
			{
				_chain.Clear();
				level.MeasuredAsImported = level.SceneDeg > ThresholdDeg;
				level.Row = level.MeasuredAsImported
					? level.Source + ", measured as it imports, " + Degrees(level.SceneDeg) + " from where the character stands it"
					: level.Source;
				return;
			}


			for (int i = pickIndex - 1; i >= 0; i--)
			{
				if (FacialAngle.Between(_chain[i].localRotation, reference) <= ThresholdDeg) continue;
				string path = AssetDatabase.GetAssetPath(_chain[i]);
				level.DriftLayer = Path.GetFileNameWithoutExtension(path);
				level.DriftAsset = AssetDatabase.LoadMainAssetAtPath(path);
				break;
			}
			if (level.DriftLayer == null && level.SceneDeg > ThresholdDeg) level.DriftLayer = "the scene";
			_chain.Clear();

			level.Row = level.Drifted
				? level.Source + ", " + Degrees(level.DriftDeg) + " off in " + level.DriftLayer
				: level.Source;
		}


		private static string StageAssetPath(Transform t)
		{
			var stage = UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(t.gameObject);
			return stage != null && stage.assetPath != null ? stage.assetPath : "";
		}

		private static void WarnMeasuredAsImported(EyesDriver driver, Result result)
		{
			FaceCueConsole.Warning(
				"Model Measured as It Imports on Character " + FaceCueConsole.Value(result.CharacterName) + ".",
				"Auto Setup measured " + FaceCueConsole.Value(result.CharacterName) + " from " + SourceText(result, quote: true) +
				" as it imports, since no prefab places the model, and the scene stands " +
				FaceCueConsole.Value(result.MeasuredAsImported.Name) + " " + FaceCueConsole.Value(Degrees(result.MeasuredAsImported.SceneDeg)) +
				" from that, so the gaze is set up turned by as much. Save the character as a prefab and run Auto Setup on it again, " +
				"on a copy placed in a scene or in Prefab Mode.",
				driver);
		}

		private static void Warn(EyesDriver driver, Result result)
		{
			var bones = new List<string>();
			foreach (var level in result.Drifted)
			{
				if (bones.Count == 6) { bones.Add("and " + (result.Drifted.Count - 6) + " more"); break; }
				bones.Add(level.Name);
			}

			FaceCueConsole.Warning(
				"Pose Differs From " + (result.SourceIsModelFile ? "the Model File" : "the Rest Pose Source") +
				" on Character " + FaceCueConsole.Value(result.CharacterName) + ".",
				"Auto Setup measured " + FaceCueConsole.Value(result.CharacterName) + " from " + SourceText(result, quote: true) +
				", and the character's pose in " + LayersText(result, quote: true) + " differs from it by up to " +
				FaceCueConsole.Value(Degrees(result.MaxDeg)) + " on " + FaceCueConsole.Value(string.Join(", ", bones)) +
				". A pose like this usually comes from a preview or an animation saved by accident. Open the Eyes driver's " +
				"Auto-Setup section and click Resolve for details and suggested actions.",
				driver);
		}
	}
}
#endif
