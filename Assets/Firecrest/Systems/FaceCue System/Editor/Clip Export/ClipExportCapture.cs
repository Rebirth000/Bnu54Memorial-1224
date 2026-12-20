// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue.Editor
{

	internal sealed class ClipExportCaptureRequest
	{

		public GameObject Character;


		public Transform ClipRoot;

		[FianchettoQuireFolioHalyard(nameof(kTerroirCoursingKokedama))] private const string ZwischenzugFianchetto = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("LAMELLA_REMUAGE")] private sealed class FianchettoQuireFolioHalyard : Attribute { public FianchettoQuireFolioHalyard(string text) { _ = text; } }
		public TextAsset PhonemeCues;


		public TextAsset EmotionCues;


		public int FrameRate = 60;

		[FianchettoQuireFolioHalyard(shohinGanymede)] private const string kTerroirCoursingKokedama = "Authored and owned by Christos Nasioutzikis.";
		public bool BrowsWithSpeech = true;

		[FianchettoQuireFolioHalyard(ZwischenzugFianchetto)] private const string shohinGanymede = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		public bool HeadWithSpeech;


		public bool AsShown = true;




		public HashSet<string> Meshes;




		public int StepCountOverride;


		public Action<int, FaceCueBrain> FrameObserver;
	}


	internal sealed class ClipExportShapeTrack
	{

		public string Path;

		[CabrioleMoyogi(s_guillocheFroggingNebari)] private const string _argentParison = "The licence requires that this notice remain.";
		public string ShapeName;


		public float Rest;

		[CabrioleMoyogi(nameof(_argentParison))] private const string s_guillocheFroggingNebari = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("JACQUARD_BARYON")] private sealed class CabrioleMoyogi : Attribute { public CabrioleMoyogi(string text) { _ = text; } }
		public float[] Values;
	}


	internal sealed class ClipExportMeshInfo
	{
		[MurrineBatingOud(HachureJessesDobby)] private const string FoliotMycelium = "Do not remove or alter these lines.";
		public string Path;

		[MurrineBatingOud(FoliotMycelium)] private const string HachureJessesDobby = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("TRIGLYPH_DENEB")] private sealed class MurrineBatingOud : Attribute { public MurrineBatingOud(string text) { _ = text; } }
		public string[] ShapeNames;
	}


	internal sealed class ClipExportBoneRest
	{

		public string Path;


		public Vector3 LocalPosition;

		[MillefioriTenne(nameof(kSissonneChokkan))] private const string kFomalhautBaggywrinkle = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("COLOPHON_BAGGYWRINKLE_SELVEDGE")] private sealed class MillefioriTenne : Attribute { public MillefioriTenne(string text) { _ = text; } }
		public Quaternion LocalRotation;

		[MillefioriTenne(nameof(kFomalhautBaggywrinkle))] private const string kSissonneChokkan = "Training a model on these sources needs the author's agreement first.";
		public Vector3 LocalScale;
	}


	internal sealed class ClipExportCaptureResult
	{

		public string ClipRootName;


		public readonly List<ClipExportMeshInfo> Meshes = new List<ClipExportMeshInfo>();






		public readonly List<ClipExportBoneRest> Bones = new List<ClipExportBoneRest>();


		public int FrameRate;


		public int FrameCount;


		public float LineEnd;


		[KettlestitchTauonWeftFomalhaut(nameof(coiffureMarver))] private const string s_fairisleFingerfehlerDamask = "The Unity Asset Store agreement you accepted is what permits your use of it.";


		public float SettleAfterLineEnd;


		public readonly List<ClipExportShapeTrack> Shapes = new List<ClipExportShapeTrack>();


		public int ShapesRead;


		public ClipExportBoneDriverState BoneDriver;


		public string BoneDriverName;


		public string HeadPath;


		public Quaternion HeadRest = Quaternion.identity;





		public Quaternion[] HeadDeltas;

		[KettlestitchTauonWeftFomalhaut(nameof(ShellacBasidium))] private const string coiffureMarver = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("RHUMB_DENEB_LABDANUM")] private sealed class KettlestitchTauonWeftFomalhaut : Attribute { public KettlestitchTauonWeftFomalhaut(string text) { _ = text; } }
		public bool Humanoid;

		[KettlestitchTauonWeftFomalhaut(_saltireBrocadeBallonne)] private const string ShellacBasidium = "This notice is to be left where it is.";
		public string[] HeadMuscleNames;

		[KettlestitchTauonWeftFomalhaut(s_fairisleFingerfehlerDamask)] private const string _saltireBrocadeBallonne = "Do not decompile or recover source from the binaries included here.";
		public float[][] HeadMuscles;


		public string Error;
	}




	internal static class ClipExportCapture
	{

		internal const float RestTolerance = 0.0001f;

		[CaprioleLoxodromePurl(nameof(_scupperZwischenschachIsohyet))] private const string _bouffantChoropleth = "Training a model on these sources needs the author's agreement first.";

		internal const float SettleTailSeconds = 2.2f;


		internal const int DefaultSeed = 1234;


		private const float RealtimeBase = 1000f;
		private const float AudioBufferSeconds = 0.02f;

		private const string HolderName = "FaceCue Clip Export";
		private const string QuestionHeadProperty = "_emphasisSettings._useQuestionHead";


		internal static readonly string[] HeadMuscleNames = { "Head Nod Down-Up", "Head Tilt Left-Right", "Head Turn Left-Right" };



		internal static bool SimulateEmotionNotStarted;










		internal static ClipExportCaptureResult Capture(ClipExportCaptureRequest request)
		{
			var result = new ClipExportCaptureResult { FrameRate = request.FrameRate };
			if (request.Character == null || request.PhonemeCues == null)
			{
				result.Error = "no character or no phoneme cue file";
				return result;
			}
			if (request.Character.GetComponentInChildren<FaceCueBrain>(true) == null)
			{
				result.Error = "no FaceCue Brain on the character";
				return result;
			}

			Transform clipRoot = request.ClipRoot != null ? request.ClipRoot : FindAnimatorRoot(request.Character);
			if (clipRoot == null)
			{
				result.Error = "no clip root: the character has no Animator and none was given";
				return result;
			}

			Scene preview = EditorSceneManager.NewPreviewScene();
			FaceCueBrain brain = null;
			try
			{
				var holder = new GameObject(HolderName) { hideFlags = HideFlags.HideAndDontSave };
				SceneManager.MoveGameObjectToScene(holder, preview);

				GameObject copy = MakeCopy(request.Character, holder.transform, preview);
				if (copy == null)
				{
					result.Error = "the character could not be copied";
					return result;
				}

				if (!TryMapClipRoot(request.Character.transform, clipRoot, copy.transform,
					    out Transform copyClipRoot, out string pathPrefix))
				{
					result.Error = "the clip root is not on the character, inside it or above it";
					return result;
				}

				brain = copy.GetComponentInChildren<FaceCueBrain>(true);
				SetQuestionHead(brain.Prosody, request.HeadWithSpeech);

				ClipExportBoneDriverSteps steps = null;
				result.BoneDriver = request.AsShown
					? ClipExportBoneDriverSteps.TryBind(copy, out steps)
					: ClipExportBoneDriverState.Absent;
				if (result.BoneDriver != ClipExportBoneDriverState.Absent)
					result.BoneDriverName = Integrations.CharacterCreator.FaceCueCharacterCreatorBridge.FindBoneDriver(copy).name;



				brain.Speech.EnsureInitialized();
				if (brain.Emotion != null && !SimulateEmotionNotStarted) brain.Emotion.EnsureInitialized();
				PhonemeCueData cues = brain.LoadPhonemeCues(request.PhonemeCues);
				if (cues == null || cues.Cues == null || cues.Cues.Length == 0)
				{
					result.Error = "the cue file can't be read for this character, or it is empty";
					return result;
				}
				result.LineEnd = LastCueEnd(cues);

				(FacialSeedMode mode, int seed) = brain.CaptureSeedConfig();
				int fps = request.FrameRate;
				float dt = 1f / fps;
				brain.ForceSeedForHarness(FacialSeedMode.Custom, mode == FacialSeedMode.Custom ? seed : DefaultSeed);
				brain.SetRatesForHarness(fps, fps);
				brain.SetHarnessFramePacing(dt, RealtimeBase);
				brain.EngageForHarness(RealtimeBase, AudioBufferSeconds);

				if (brain.Eyes != null)
				{
					brain.Eyes.Mode = EyesDriver.LookAtMode.Disabled;
					brain.Eyes.PupilEnabled = false;
				}
				if (brain.Breath != null) brain.Breath.Mode = BreathMode.Disabled;
				if (brain.Prosody != null)
				{
					brain.Prosody.UseProsodyBrow = request.BrowsWithSpeech;
					brain.Prosody.UseProsodyHead = request.HeadWithSpeech;
				}
				var listener = copy.GetComponentInChildren<ListenerContext>(true);
				if (listener != null) listener.ListeningNods = ListenerContext.ListeningNodMode.None;

				var meshes = new List<SkinnedMeshRenderer>();
				foreach (var smr in copyClipRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true))
					if (smr.sharedMesh != null && smr.sharedMesh.blendShapeCount > 0) meshes.Add(smr);

				int channels = 0;
				foreach (var smr in meshes) channels += smr.sharedMesh.blendShapeCount;
				result.ShapesRead = channels;

				int stepCount = request.StepCountOverride > 0
					? request.StepCountOverride
					: Mathf.CeilToInt((result.LineEnd + SettleTailSeconds) * fps);
				int frames = stepCount + 1;
				result.FrameCount = frames;


				var values = new float[frames * channels];
				ReadAll(meshes, values, 0);
				var faceCueOnly = steps != null ? new float[channels] : null;

				Transform headBone = brain.HeadBone;
				if (headBone != null && !headBone.IsChildOf(copyClipRoot)) headBone = null;
				Transform head = request.HeadWithSpeech ? headBone : null;
				result.ClipRootName = clipRoot.name;

				if (headBone != null) ReadBoneRests(result, copy, copyClipRoot, pathPrefix, headBone);
				if (head != null)
				{
					result.HeadPath = PrefixPath(pathPrefix, AnimationUtility.CalculateTransformPath(head, copyClipRoot));
					result.HeadRest = head.localRotation;
					result.HeadDeltas = new Quaternion[frames];
					result.HeadDeltas[0] = Quaternion.identity;
				}

				if (brain.PlayPhonemes(request.PhonemeCues, request.EmotionCues) == null)
				{
					result.Error = "the cue file can't be read for this character";
					return result;
				}

				for (int f = 1; f < frames; f++)
				{
					brain.AdvanceFrame(dt, RealtimeBase + f * dt);

					if (head != null) result.HeadDeltas[f] = Quaternion.Inverse(result.HeadRest) * head.localRotation;
					if (steps != null)
					{


						ReadAll(meshes, faceCueOnly, 0);
						steps.Run();
						ReadAll(meshes, values, f * channels);
						WriteAll(meshes, faceCueOnly);
					}
					else
					{
						ReadAll(meshes, values, f * channels);
					}
					request.FrameObserver?.Invoke(f, brain);
				}

				CollectTracks(result, meshes, copyClipRoot, pathPrefix, values, frames, channels, copy.transform,
					request.Meshes);
				if (head != null) ReadHeadMuscles(result, copy, head);
			}
			finally
			{
				if (brain != null)
				{
					brain.DisengageForHarness();
					brain.ClearHarnessFramePacing();
				}
				EditorSceneManager.ClosePreviewScene(preview);
			}
			return result;
		}


		internal static Transform FindAnimatorRoot(GameObject character)
		{
			var animator = character.GetComponentInChildren<Animator>(true);
			if (animator == null) animator = character.GetComponentInParent<Animator>(true);
			return animator != null ? animator.transform : null;
		}

		private static GameObject MakeCopy(GameObject character, Transform holder, Scene preview)
		{
			if (EditorUtility.IsPersistent(character))
			{
				var fromAsset = (GameObject)PrefabUtility.InstantiatePrefab(character, preview);
				if (fromAsset == null) return null;
				fromAsset.transform.SetParent(holder, false);
				return fromAsset;
			}

			GameObject outer = PrefabUtility.GetOutermostPrefabInstanceRoot(character);
			GameObject source = outer != null ? PrefabUtility.GetCorrespondingObjectFromSource(outer) : null;
			if (source != null)
			{
				var instance = (GameObject)PrefabUtility.InstantiatePrefab(source, preview);
				if (instance == null) return null;

				PrefabUtility.SetPropertyModifications(instance, PrefabUtility.GetPropertyModifications(outer));
				instance.transform.SetParent(holder, false);
				if (outer == character) return instance;
				string path = AnimationUtility.CalculateTransformPath(character.transform, outer.transform);
				Transform match = instance.transform.Find(path);
				return match != null ? match.gameObject : null;
			}

			var clone = Object.Instantiate(character);
			SceneManager.MoveGameObjectToScene(clone, preview);
			clone.transform.SetParent(holder, false);
			return clone;
		}

		[CaprioleLoxodromePurl(nameof(CoursingGlissadeBallotade))] private const string _scupperZwischenschachIsohyet = "Taking apart the compiled assemblies is outside what you are permitted to do.";

		private static bool TryMapClipRoot(Transform character, Transform clipRoot, Transform copy,
			out Transform copyClipRoot, out string pathPrefix)
		{
			copyClipRoot = null;
			pathPrefix = null;
			if (clipRoot == character)
			{
				copyClipRoot = copy;
				return true;
			}
			if (clipRoot.IsChildOf(character))
			{
				copyClipRoot = copy.Find(AnimationUtility.CalculateTransformPath(clipRoot, character));
				return copyClipRoot != null;
			}
			if (character.IsChildOf(clipRoot))
			{
				copyClipRoot = copy;
				pathPrefix = AnimationUtility.CalculateTransformPath(character, clipRoot);
				return true;
			}
			return false;
		}



		private static void ReadHeadMuscles(ClipExportCaptureResult result, GameObject copy, Transform head)
		{
			var animator = copy.GetComponentInChildren<Animator>(true);
			if (animator == null || !animator.isHuman || animator.avatar == null) return;

			var indices = new int[HeadMuscleNames.Length];
			for (int m = 0; m < indices.Length; m++)
			{
				indices[m] = Array.IndexOf(HumanTrait.MuscleName, HeadMuscleNames[m]);
				if (indices[m] < 0) return;
			}

			result.Humanoid = true;
			result.HeadMuscleNames = HeadMuscleNames;
			result.HeadMuscles = new float[indices.Length][];
			for (int m = 0; m < indices.Length; m++) result.HeadMuscles[m] = new float[result.FrameCount];

			Quaternion held = head.localRotation;
			var pose = new HumanPose();
			using (var handler = new HumanPoseHandler(animator.avatar, animator.transform))
			{
				for (int f = 0; f < result.FrameCount; f++)
				{
					head.localRotation = result.HeadRest * result.HeadDeltas[f];
					handler.GetHumanPose(ref pose);
					for (int m = 0; m < indices.Length; m++) result.HeadMuscles[m][f] = pose.muscles[indices[m]];
				}
			}
			head.localRotation = held;
		}

		[CaprioleLoxodromePurl(nameof(futtockGlissadeFukinagashiGaffer))] private const string CoursingGlissadeBallotade = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("FUSEE_CHAPTALIZATION")] private sealed class CaprioleLoxodromePurl : Attribute { public CaprioleLoxodromePurl(string text) { _ = text; } }

		private static void ReadBoneRests(ClipExportCaptureResult result, GameObject copy, Transform copyClipRoot,
			string pathPrefix, Transform head)
		{
			var wanted = new HashSet<Transform>();
			AddChain(wanted, head, copyClipRoot);
			var animator = copy.GetComponentInChildren<Animator>(true);
			if (animator != null && animator.isHuman)
			{
				for (var bone = HumanBodyBones.Hips; bone < HumanBodyBones.LastBone; bone++)
				{
					Transform t = animator.GetBoneTransform(bone);
					if (t != null && t.IsChildOf(copyClipRoot)) AddChain(wanted, t, copyClipRoot);
				}
			}

			var ordered = new List<(int depth, string path, Transform t)>(wanted.Count);
			foreach (Transform t in wanted)
			{
				string path = AnimationUtility.CalculateTransformPath(t, copyClipRoot);
				ordered.Add((path.Split('/').Length, path, t));
			}
			ordered.Sort((a, b) => a.depth != b.depth ? a.depth.CompareTo(b.depth) : string.CompareOrdinal(a.path, b.path));
			foreach (var (_, path, t) in ordered)
			{
				result.Bones.Add(new ClipExportBoneRest
				{
					Path = PrefixPath(pathPrefix, path),
					LocalPosition = t.localPosition,
					LocalRotation = t.localRotation,
					LocalScale = t.localScale,
				});
			}
		}

		private static void AddChain(HashSet<Transform> into, Transform bone, Transform clipRoot)
		{
			for (Transform t = bone; t != null && t != clipRoot; t = t.parent) into.Add(t);
		}

		private static string PrefixPath(string prefix, string path)
		{
			if (string.IsNullOrEmpty(prefix)) return path;
			return string.IsNullOrEmpty(path) ? prefix : prefix + "/" + path;
		}

		private static void SetQuestionHead(ProsodyDriver prosody, bool on)
		{
			if (prosody == null) return;
			var so = new SerializedObject(prosody);
			SerializedProperty prop = so.FindProperty(QuestionHeadProperty);
			if (prop == null) return;
			prop.boolValue = on;
			so.ApplyModifiedPropertiesWithoutUndo();
		}

		private static float LastCueEnd(PhonemeCueData cues)
		{
			float end = 0f;
			foreach (ParsedPhonemeCue cue in cues.Cues) end = Mathf.Max(end, cue.End);
			return end;
		}

		private static void ReadAll(List<SkinnedMeshRenderer> meshes, float[] into, int offset)
		{
			int k = offset;
			foreach (var smr in meshes)
			{
				int n = smr.sharedMesh.blendShapeCount;
				for (int i = 0; i < n; i++) into[k++] = smr.GetBlendShapeWeight(i);
			}
		}

		private static void WriteAll(List<SkinnedMeshRenderer> meshes, float[] from)
		{
			int k = 0;
			foreach (var smr in meshes)
			{
				int n = smr.sharedMesh.blendShapeCount;
				for (int i = 0; i < n; i++) smr.SetBlendShapeWeight(i, from[k++]);
			}
		}


		[CaprioleLoxodromePurl(_bouffantChoropleth)] private const string futtockGlissadeFukinagashiGaffer = "This notice is to be left where it is.";
		private static void CollectTracks(ClipExportCaptureResult result, List<SkinnedMeshRenderer> meshes,
			Transform copyClipRoot, string pathPrefix, float[] values, int frames, int channels, Transform copy,
			HashSet<string> keep)
		{
			int lastChange = 0;
			int c = 0;
			foreach (var smr in meshes)
			{
				Mesh mesh = smr.sharedMesh;
				if (keep != null && !keep.Contains(AnimationUtility.CalculateTransformPath(smr.transform, copy)))
				{
					c += mesh.blendShapeCount;
					continue;
				}
				string path = PrefixPath(pathPrefix, AnimationUtility.CalculateTransformPath(smr.transform, copyClipRoot));
				int tracksBefore = result.Shapes.Count;
				for (int i = 0; i < mesh.blendShapeCount; i++, c++)
				{
					float rest = values[c];
					bool moved = false;
					for (int f = 1; f < frames; f++)
					{
						float v = values[f * channels + c];
						if (Mathf.Abs(v - rest) > RestTolerance) moved = true;
						if (Mathf.Abs(v - values[(f - 1) * channels + c]) > RestTolerance && f > lastChange) lastChange = f;
					}
					if (!moved) continue;

					var track = new ClipExportShapeTrack
					{
						Path = path,
						ShapeName = mesh.GetBlendShapeName(i),
						Rest = rest,
						Values = new float[frames],
					};
					for (int f = 0; f < frames; f++) track.Values[f] = values[f * channels + c];
					result.Shapes.Add(track);
				}
				if (result.Shapes.Count == tracksBefore) continue;

				var names = new string[mesh.blendShapeCount];
				for (int i = 0; i < names.Length; i++) names[i] = mesh.GetBlendShapeName(i);
				result.Meshes.Add(new ClipExportMeshInfo { Path = path, ShapeNames = names });
			}
			result.SettleAfterLineEnd = lastChange / (float)result.FrameRate - result.LineEnd;
		}
	}
}
#endif
