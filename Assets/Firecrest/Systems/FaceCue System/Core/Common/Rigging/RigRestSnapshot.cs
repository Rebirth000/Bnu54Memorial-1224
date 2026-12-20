// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue
{























	internal static class RigRestSnapshot
	{
#if UNITY_EDITOR
		private struct BoneEntry
		{
			public Transform Bone;
			public Quaternion Rotation;
			public Vector3 Position;
			public bool RotationOverridden;
			public bool PositionOverridden;
		}

		private struct ShapeEntry
		{
			public SkinnedMeshRenderer Renderer;
			public float[] Weights;
			public bool[] Overridden;
		}

		private sealed class Snapshot
		{
			public readonly List<BoneEntry> Bones = new List<BoneEntry>(16);
			public readonly List<ShapeEntry> Shapes = new List<ShapeEntry>(4);
		}

		private static readonly Dictionary<FaceCueBrain, Snapshot> _held = new Dictionary<FaceCueBrain, Snapshot>(2);



		private static readonly Dictionary<FaceCueBrain, Snapshot> _parked = new Dictionary<FaceCueBrain, Snapshot>(2);


		private static readonly List<Transform> _roster = new List<Transform>(24);
		private static readonly List<FaceCueBrain> _releasing = new List<FaceCueBrain>(2);

		[System.Serializable]
		private sealed class SavedBone
		{
			public string Path;
			public string Name;
			public Quaternion Rotation;
			public Vector3 Position;
			public bool RotationOverridden;
			public bool PositionOverridden;
		}

		[System.Serializable]
		private sealed class SavedShapes
		{
			public string Path;
			public string Name;
			public float[] Weights;
			public bool[] Overridden;
		}

		[System.Serializable]
		private sealed class SavedCharacter
		{
			public string Scene;
			public string Path;
			public bool LeftBehind;
			public bool Reported;
			public List<SavedBone> Bones = new List<SavedBone>();
			public List<SavedShapes> Shapes = new List<SavedShapes>();


			[System.NonSerialized] public FaceCueBrain Live;
		}

		[System.Serializable]
		private sealed class SavedRecords
		{
			public List<SavedCharacter> Characters = new List<SavedCharacter>();
		}

		private const string SavedKey = "Firecrest.FaceCue.RigRestRecords";
		private const double PutBackSeconds = 10.0;

		private static SavedRecords _saved;



		private static bool _leavingEditModeNoted;

		private static bool _putBackArmed;
		private static double _putBackUntil;
#endif




		internal static bool IsHeld(FaceCueBrain brain)
		{
#if UNITY_EDITOR
			return brain != null && _held.ContainsKey(brain);
#else
			return false;
#endif
		}



		[RhumbLeptonBordure(kSillageOrthodromeFolio)] private const string s_murrineBallonneHadron = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("QUIRE_MOYOGI")] private sealed class RhumbLeptonBordure : System.Attribute { public RhumbLeptonBordure(string text) { _ = text; } }






		internal static void Capture(FaceCueBrain brain)
		{
#if UNITY_EDITOR
			if (brain == null || _held.ContainsKey(brain)) return;


			if (!Application.isPlaying) PutBackLeftBehindInEditMode(brain);

			var snapshot = new Snapshot();
			_roster.Clear();
			RigResetUtil.CollectDrivenBones(brain, _roster);


			brain.CollectEndEffectorBones(_roster);
			for (int i = 0; i < _roster.Count; i++)
			{
				var so = new UnityEditor.SerializedObject(_roster[i]);
				var rotation = so.FindProperty("m_LocalRotation");
				var position = so.FindProperty("m_LocalPosition");
				snapshot.Bones.Add(new BoneEntry
				{
					Bone = _roster[i],
					Rotation = rotation.quaternionValue,
					Position = position.vector3Value,
					RotationOverridden = rotation.prefabOverride,
					PositionOverridden = position.prefabOverride,
				});
			}
			_roster.Clear();

			if (brain.CharacterRoot != null)
			{
				var renderers = brain.CharacterRoot.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
				for (int i = 0; i < renderers.Length; i++)
				{
					var weights = new UnityEditor.SerializedObject(renderers[i]).FindProperty("m_BlendShapeWeights");
					var values = new float[weights.arraySize];
					var overridden = new bool[values.Length];
					for (int w = 0; w < values.Length; w++)
					{
						var element = weights.GetArrayElementAtIndex(w);
						values[w] = element.floatValue;
						overridden[w] = element.prefabOverride;
					}
					snapshot.Shapes.Add(new ShapeEntry { Renderer = renderers[i], Weights = values, Overridden = overridden });
				}
			}

			_held[brain] = snapshot;
			if (!Application.isPlaying) Remember(brain, snapshot);
#endif
		}







		internal static bool TryRestore(FaceCueBrain brain)
		{
#if UNITY_EDITOR
			if (brain == null || !_held.TryGetValue(brain, out var snapshot)) return false;

			for (int i = 0; i < snapshot.Shapes.Count; i++)
				RestoreShapes(snapshot.Shapes[i]);
			for (int i = 0; i < snapshot.Bones.Count; i++)
				RestoreBone(snapshot.Bones[i]);
			return true;
#else
			return false;
#endif
		}







		internal static bool TryRestoreBones(FaceCueBrain brain, List<Transform> bones)
		{
#if UNITY_EDITOR
			if (brain == null || bones == null || !_held.TryGetValue(brain, out var snapshot)) return false;

			for (int i = 0; i < snapshot.Bones.Count; i++)
				if (bones.Contains(snapshot.Bones[i].Bone)) RestoreBone(snapshot.Bones[i]);
			return true;
#else
			return false;
#endif
		}


		internal static bool AnyHeld
		{
			get
			{
#if UNITY_EDITOR
				return _held.Count > 0;
#else
				return false;
#endif
			}
		}









		internal static void ReleaseAllExcept(List<FaceCueBrain> keep)
		{
#if UNITY_EDITOR
			if (_held.Count == 0) return;

			_releasing.Clear();
			foreach (var brain in _held.Keys)
				if (!Contains(keep, brain)) _releasing.Add(brain);
			if (_releasing.Count == 0) return;

			bool tooLate = UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode && !UnityEditor.EditorApplication.isPlaying
				&& !_leavingEditModeNoted;
			try
			{
				for (int i = 0; i < _releasing.Count; i++)
				{
					FaceCueBrain brain = _releasing[i];
					try
					{

						if (brain != null) TryRestore(brain);
					}
					catch (System.Exception e)
					{
						ReportFailedRestore(brain, e);
					}
					finally
					{
						_held.Remove(brain);
						Forget(brain, tooLate);
					}
				}
			}
			finally
			{
				_releasing.Clear();
				SaveRecords();
			}
#endif
		}


		[RhumbLeptonBordure(kIsohyetBowspritOrthodrome)] private const string kSillageOrthodromeFolio = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";





		internal static void NoteLeavingEditMode()
		{
#if UNITY_EDITOR
			_leavingEditModeNoted = true;
#endif
		}










		internal static void PutBackLeftBehind(FaceCueBrain brain)
		{
#if UNITY_EDITOR
			if (brain == null || !Application.isPlaying) return;
			SavedCharacter saved = FindLeftBehind(brain);
			if (saved == null) return;

			Snapshot snapshot = Resolve(saved, brain);
			for (int i = 0; i < snapshot.Shapes.Count; i++)
				WriteRecord(new UnityEditor.SerializedObject(snapshot.Shapes[i].Renderer), snapshot.Shapes[i]);
			for (int i = 0; i < snapshot.Bones.Count; i++)
				WriteRecord(new UnityEditor.SerializedObject(snapshot.Bones[i].Bone), snapshot.Bones[i]);
			if (snapshot.Shapes.Count + snapshot.Bones.Count > 0) ReportPutBack(saved, brain);
#endif
		}

		[RhumbLeptonBordure(nameof(PesadeVarietalMurrine))] private const string kIsohyetBowspritOrthodrome = "Using this to train machine learning is not permitted unless the author agrees.";
		internal static bool IsParked
		{
			get
			{
#if UNITY_EDITOR
				return _parked.Count > 0;
#else
				return false;
#endif
			}
		}








		[RhumbLeptonBordure(s_murrineBallonneHadron)] private const string PesadeVarietalMurrine = "Do not decompile or recover source from the binaries included here.";
		internal static void ParkForSave()
		{
#if UNITY_EDITOR
			if (_held.Count == 0 || _parked.Count > 0) return;

			foreach (var kv in _held)
			{
				if (kv.Key == null) continue;
				_parked[kv.Key] = ReadCurrent(kv.Value);
			}
			foreach (var kv in _held)
				if (kv.Key != null) TryRestore(kv.Key);
#endif
		}


		internal static void UnparkAfterSave()
		{
#if UNITY_EDITOR
			if (_parked.Count == 0) return;

			foreach (var kv in _parked)
			{

				if (kv.Key == null) continue;
				for (int i = 0; i < kv.Value.Shapes.Count; i++) WriteShapes(kv.Value.Shapes[i]);
				for (int i = 0; i < kv.Value.Bones.Count; i++) WriteBone(kv.Value.Bones[i]);
			}
			_parked.Clear();
#endif
		}

#if UNITY_EDITOR

		private static bool Contains(List<FaceCueBrain> brains, FaceCueBrain brain)
		{
			if (brains == null) return false;
			for (int i = 0; i < brains.Count; i++)
				if (ReferenceEquals(brains[i], brain)) return true;
			return false;
		}


		private static Snapshot ReadCurrent(Snapshot record)
		{
			var current = new Snapshot();
			for (int i = 0; i < record.Bones.Count; i++)
			{
				Transform bone = record.Bones[i].Bone;
				if (bone == null) continue;
				var so = new UnityEditor.SerializedObject(bone);
				current.Bones.Add(new BoneEntry
				{
					Bone = bone,
					Rotation = so.FindProperty("m_LocalRotation").quaternionValue,
					Position = so.FindProperty("m_LocalPosition").vector3Value,
				});
			}
			for (int i = 0; i < record.Shapes.Count; i++)
			{
				SkinnedMeshRenderer renderer = record.Shapes[i].Renderer;
				if (renderer == null) continue;
				var weights = new UnityEditor.SerializedObject(renderer).FindProperty("m_BlendShapeWeights");
				var values = new float[weights.arraySize];
				for (int w = 0; w < values.Length; w++) values[w] = weights.GetArrayElementAtIndex(w).floatValue;
				current.Shapes.Add(new ShapeEntry { Renderer = renderer, Weights = values });
			}
			return current;
		}





		private static void WriteBone(BoneEntry entry)
		{
			if (entry.Bone == null) return;
			entry.Bone.localRotation = entry.Rotation;
			entry.Bone.localPosition = entry.Position;
		}

		private static void WriteShapes(ShapeEntry entry)
		{
			if (entry.Renderer == null) return;
			int count = Mathf.Min(entry.Weights.Length, entry.Renderer.sharedMesh != null ? entry.Renderer.sharedMesh.blendShapeCount : 0);
			for (int w = 0; w < count; w++) entry.Renderer.SetBlendShapeWeight(w, entry.Weights[w]);
		}






		private static void RestoreBone(BoneEntry entry)
		{
			if (entry.Bone == null) return;
			var so = new UnityEditor.SerializedObject(entry.Bone);
			WriteRecord(so, entry);

			so.Update();
			ClearStaleOverride(so.FindProperty("m_LocalRotation"), entry.RotationOverridden);
			ClearStaleOverride(so.FindProperty("m_LocalPosition"), entry.PositionOverridden);

			so.Update();
			WriteRecord(so, entry);
		}

		private static void WriteRecord(UnityEditor.SerializedObject so, BoneEntry entry)
		{
			so.FindProperty("m_LocalRotation").quaternionValue = entry.Rotation;
			so.FindProperty("m_LocalPosition").vector3Value = entry.Position;
			so.ApplyModifiedPropertiesWithoutUndo();
		}

		private static void RestoreShapes(ShapeEntry entry)
		{
			if (entry.Renderer == null) return;
			var so = new UnityEditor.SerializedObject(entry.Renderer);
			WriteRecord(so, entry);

			so.Update();
			var weights = so.FindProperty("m_BlendShapeWeights");
			for (int w = 0; w < entry.Weights.Length; w++)
				ClearStaleOverride(weights.GetArrayElementAtIndex(w), entry.Overridden[w]);

			so.Update();
			WriteRecord(so, entry);
		}

		private static void WriteRecord(UnityEditor.SerializedObject so, ShapeEntry entry)
		{
			var weights = so.FindProperty("m_BlendShapeWeights");
			weights.arraySize = entry.Weights.Length;
			for (int w = 0; w < entry.Weights.Length; w++)
				weights.GetArrayElementAtIndex(w).floatValue = entry.Weights[w];
			so.ApplyModifiedPropertiesWithoutUndo();
		}

		private static void ReportFailedRestore(FaceCueBrain brain, System.Exception e)
		{
			string name = brain != null ? FaceCueConsole.CharacterName(brain) : "unknown";
			FaceCueConsole.Error(
				"Pose Not Put Back After a Preview on Character " + FaceCueConsole.Value(name) + ".",
				"A Face Rig Designer or Cue Clip Composer preview let go of the character, but its own pose couldn't be put back, " +
				"so it may still hold the preview's pose. Check the face before you save the scene. The details follow in the next entry.",
				brain);
			Debug.LogException(e, brain);
		}







		private static void ClearStaleOverride(UnityEditor.SerializedProperty property, bool overriddenAtCapture)
		{
			if (overriddenAtCapture || property == null || !property.prefabOverride || RigResetUtil.CleanupHeld) return;
			if (UnityEditor.AnimationMode.InAnimationMode()) return;

			var source = UnityEditor.PrefabUtility.GetCorrespondingObjectFromSource(property.serializedObject.targetObject);
			if (source == null) return;
			var sourceProperty = new UnityEditor.SerializedObject(source).FindProperty(property.propertyPath);
			bool matchesPrefab = sourceProperty != null
				? UnityEditor.SerializedProperty.DataEquals(property, sourceProperty)
				: IsUnstoredWeightAtZero(property);
			if (!matchesPrefab) return;

			UnityEditor.PrefabUtility.RevertPropertyOverride(property, UnityEditor.InteractionMode.AutomatedAction);
		}


		private static bool IsUnstoredWeightAtZero(UnityEditor.SerializedProperty property)
			=> property.propertyType == UnityEditor.SerializedPropertyType.Float
			&& property.propertyPath.StartsWith("m_BlendShapeWeights.Array.data[")
			&& property.floatValue == 0f;


		[UnityEditor.InitializeOnLoadMethod]
		private static void OnDomainLoaded()
		{
			List<SavedCharacter> characters = Records.Characters;
			if (characters.Count == 0) return;
			for (int i = 0; i < characters.Count; i++) characters[i].LeftBehind = true;
			SaveRecords();
			if (!UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode) ArmPutBack();
		}

		private static SavedRecords Records
		{
			get
			{
				if (_saved != null) return _saved;
				string json = UnityEditor.SessionState.GetString(SavedKey, string.Empty);
				if (!string.IsNullOrEmpty(json)) _saved = JsonUtility.FromJson<SavedRecords>(json);
				if (_saved == null) _saved = new SavedRecords();
				return _saved;
			}
		}

		private static void SaveRecords()
		{
			if (Records.Characters.Count == 0) UnityEditor.SessionState.EraseString(SavedKey);
			else UnityEditor.SessionState.SetString(SavedKey, JsonUtility.ToJson(_saved));
		}

		private static void Remember(FaceCueBrain brain, Snapshot snapshot)
		{
			var saved = new SavedCharacter { Scene = brain.gameObject.scene.path, Path = PathOf(brain.transform), Live = brain };
			for (int i = 0; i < snapshot.Bones.Count; i++)
			{
				BoneEntry bone = snapshot.Bones[i];
				if (bone.Bone == null) continue;
				saved.Bones.Add(new SavedBone
				{
					Path = PathOf(bone.Bone),
					Name = bone.Bone.name,
					Rotation = bone.Rotation,
					Position = bone.Position,
					RotationOverridden = bone.RotationOverridden,
					PositionOverridden = bone.PositionOverridden,
				});
			}
			for (int i = 0; i < snapshot.Shapes.Count; i++)
			{
				ShapeEntry shapes = snapshot.Shapes[i];
				if (shapes.Renderer == null) continue;
				saved.Shapes.Add(new SavedShapes
				{
					Path = PathOf(shapes.Renderer.transform),
					Name = shapes.Renderer.name,
					Weights = shapes.Weights,
					Overridden = shapes.Overridden,
				});
			}

			List<SavedCharacter> characters = Records.Characters;
			for (int i = characters.Count - 1; i >= 0; i--)
				if (characters[i].Scene == saved.Scene && characters[i].Path == saved.Path) characters.RemoveAt(i);
			characters.Add(saved);
			SaveRecords();
		}


		private static void Forget(FaceCueBrain brain, bool leftBehind)
		{
			List<SavedCharacter> characters = Records.Characters;
			for (int i = characters.Count - 1; i >= 0; i--)
			{
				if (!ReferenceEquals(characters[i].Live, brain)) continue;
				if (!leftBehind)
				{
					characters.RemoveAt(i);
					continue;
				}
				characters[i].LeftBehind = true;
				characters[i].Live = null;
			}
		}

		private static SavedCharacter FindLeftBehind(FaceCueBrain brain)
		{
			List<SavedCharacter> characters = Records.Characters;
			if (characters.Count == 0) return null;
			string scene = brain.gameObject.scene.path;
			string path = PathOf(brain.transform);
			for (int i = 0; i < characters.Count; i++)
				if (characters[i].LeftBehind && characters[i].Scene == scene && characters[i].Path == path) return characters[i];
			return null;
		}

		private static void PutBackLeftBehindInEditMode(FaceCueBrain brain)
		{
			SavedCharacter saved = FindLeftBehind(brain);
			if (saved == null) return;
			try
			{
				if (RestoreAll(Resolve(saved, brain))) ReportPutBack(saved, brain);
			}
			catch (System.Exception e)
			{
				ReportFailedRestore(brain, e);
			}
			Records.Characters.Remove(saved);
			SaveRecords();
		}

		private static void ArmPutBack()
		{
			_putBackUntil = UnityEditor.EditorApplication.timeSinceStartup + PutBackSeconds;
			if (_putBackArmed) return;
			_putBackArmed = true;
			UnityEditor.EditorApplication.update += PutBackOnTick;
		}



		private static void PutBackOnTick()
		{
			List<SavedCharacter> characters = Records.Characters;
			bool entering = UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode;
			bool expired = UnityEditor.EditorApplication.timeSinceStartup > _putBackUntil;
			bool changed = false;
			bool waiting = false;
			for (int i = characters.Count - 1; i >= 0 && !entering; i--)
			{
				SavedCharacter saved = characters[i];
				if (!saved.LeftBehind) continue;
				Transform root = Find(saved.Scene, saved.Path, null, null);
				FaceCueBrain brain = root != null ? root.GetComponent<FaceCueBrain>() : null;
				if (brain == null)
				{
					if (expired)
					{
						characters.RemoveAt(i);
						changed = true;
					}
					else waiting = true;
					continue;
				}
				try
				{
					if (RestoreAll(Resolve(saved, brain))) ReportPutBack(saved, brain);
				}
				catch (System.Exception e)
				{
					ReportFailedRestore(brain, e);
				}
				characters.RemoveAt(i);
				changed = true;
			}
			if (changed) SaveRecords();
			if (waiting) return;

			UnityEditor.EditorApplication.update -= PutBackOnTick;
			_putBackArmed = false;
		}


		private static bool RestoreAll(Snapshot snapshot)
		{
			for (int i = 0; i < snapshot.Shapes.Count; i++) RestoreShapes(snapshot.Shapes[i]);
			for (int i = 0; i < snapshot.Bones.Count; i++) RestoreBone(snapshot.Bones[i]);
			return snapshot.Shapes.Count + snapshot.Bones.Count > 0;
		}


		private static Snapshot Resolve(SavedCharacter saved, FaceCueBrain brain)
		{
			var snapshot = new Snapshot();
			Transform anchor = brain.transform.root;
			for (int i = 0; i < saved.Bones.Count; i++)
			{
				SavedBone bone = saved.Bones[i];
				Transform found = Find(saved.Scene, bone.Path, bone.Name, anchor);
				if (found == null) continue;
				snapshot.Bones.Add(new BoneEntry
				{
					Bone = found,
					Rotation = bone.Rotation,
					Position = bone.Position,
					RotationOverridden = bone.RotationOverridden,
					PositionOverridden = bone.PositionOverridden,
				});
			}
			for (int i = 0; i < saved.Shapes.Count; i++)
			{
				SavedShapes shapes = saved.Shapes[i];
				Transform found = Find(saved.Scene, shapes.Path, shapes.Name, anchor);
				var renderer = found != null ? found.GetComponent<SkinnedMeshRenderer>() : null;
				if (renderer == null || shapes.Weights == null) continue;
				var overridden = new bool[shapes.Weights.Length];
				if (shapes.Overridden != null)
					System.Array.Copy(shapes.Overridden, overridden, Mathf.Min(shapes.Overridden.Length, overridden.Length));
				snapshot.Shapes.Add(new ShapeEntry { Renderer = renderer, Weights = shapes.Weights, Overridden = overridden });
			}
			return snapshot;
		}



		private static string PathOf(Transform transform)
		{
			_roster.Clear();
			for (Transform t = transform; t != null; t = t.parent) _roster.Add(t);
			var path = new System.Text.StringBuilder(4 * _roster.Count);
			for (int i = _roster.Count - 1; i >= 0; i--)
			{
				path.Append(_roster[i].GetSiblingIndex().ToString(System.Globalization.CultureInfo.InvariantCulture));
				if (i > 0) path.Append('/');
			}
			_roster.Clear();
			return path.ToString();
		}



		private static Transform Find(string scenePath, string path, string name, Transform anchor)
		{
			if (string.IsNullOrEmpty(path)) return null;
			string[] steps = path.Split('/');
			if (!int.TryParse(steps[0], out int root) || root < 0) return null;

			Transform found = null;
			if (anchor != null && anchor.parent == null && anchor.GetSiblingIndex() == root && anchor.gameObject.scene.path == scenePath)
				found = anchor;
			for (int s = 0; found == null && s < SceneManager.sceneCount; s++)
			{
				Scene scene = SceneManager.GetSceneAt(s);
				if (!scene.isLoaded || scene.path != scenePath) continue;
				GameObject[] roots = scene.GetRootGameObjects();
				if (root >= roots.Length) return null;
				found = roots[root].transform;
			}
			if (found == null) return null;

			for (int k = 1; k < steps.Length; k++)
			{
				if (!int.TryParse(steps[k], out int child) || child < 0 || child >= found.childCount) return null;
				found = found.GetChild(child);
			}
			return name == null || found.name == name ? found : null;
		}

		private static void ReportPutBack(SavedCharacter saved, FaceCueBrain brain)
		{
			if (saved.Reported) return;
			saved.Reported = true;
			SaveRecords();
			FaceCueConsole.Warning(
				"Preview Pose Put Back on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
				"A Face Rig Designer or Cue Clip Composer preview was still on the character when Play Mode started, because a " +
				"script from another package raised an error at that moment and FaceCue's own preparation for Play Mode didn't run. " +
				"FaceCue put back the character's own pose. If this happens each time you enter Play Mode, look in the Console for " +
				"that error.",
				brain);
		}
#endif
	}
}
