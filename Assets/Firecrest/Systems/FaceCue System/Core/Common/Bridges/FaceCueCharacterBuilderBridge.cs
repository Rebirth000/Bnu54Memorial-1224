// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


























	/// <summary>
	/// The shared base of FaceCue's bridges to character builders. Lets FaceCue drive a character whose builder animates the
	/// face with its own Animator and rebuilds the face mesh while the game runs.
	/// </summary>
	/// <remarks>
	/// Only FaceCue's own bridges derive from it. Add the bridge for the character's builder, such as the FaceCue BoZo
	/// Bridge, rather than this type.
	/// </remarks>
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(-200)]
	public abstract class FaceCueCharacterBuilderBridge : MonoBehaviour
	{
		[Tooltip("The character whose face this bridge looks after. Leave it empty to use the FaceCue Brain on this object, " +
		         "or the nearest one above it.")]
		[SerializeField] private FaceCueBrain _character;

		[Tooltip("The mesh that carries the character's face shapes. Leave it empty to let the bridge find it.")]
		[SerializeField] private SkinnedMeshRenderer _face;

		[Tooltip("A saved character from the same builder, shown in this character's place in the editor.\n\n" +
		         "Some builders only put a character together when the game runs, so in the editor there is no face to set up. " +
		         "With a stand-in, OneClick and the Face Rig Designer work on its face, and what they set up plays on the " +
		         "built character. The stand-in is never saved with the scene and is gone when the game runs.")]
		[SerializeField] private GameObject _editorStandIn;

		/// <summary>What happens to the character's own face animation while FaceCue drives the character.</summary>
		public enum FaceAnimationHandling
		{
			/// <summary>The character's own face animation is muted, expressions included. FaceCue alone moves the face.</summary>
			Mute,

			/// <summary>
			/// The character's own expressions show through FaceCue, shared with speech the way FaceCue's own expressions are.
			/// The rest of its face animation is muted.
			/// </summary>
			PushExpressions,
		}

		[Tooltip("What happens to the character's own face animation while FaceCue drives the character. The body keeps its " +
		         "animation either way, and the face animation comes back as soon as FaceCue stops.\n\n" +
		         "Mute: FaceCue alone moves the face.\n" +
		         "Push Expressions: the expressions the character's builder sets still show, and speech moves the mouth through " +
		         "them, closing the lips where a word needs it. Its blinks and other face animation are muted. FaceCue's own " +
		         "emotions can still play on the character too, but the two expressions then stack, so playing both at once is " +
		         "best avoided.")]
		[SerializeField] private FaceAnimationHandling _faceAnimation = FaceAnimationHandling.PushExpressions;


		[SerializeField, HideInInspector] private AnimationClip[] _faceClips = new AnimationClip[0];


		[SerializeField, HideInInspector] private ExpressionBlend[] _expressions = new ExpressionBlend[0];

		[System.Serializable]
		internal sealed class ExpressionBlend
		{
			public string parameter;
			public int layer;
			[PurlFlagfallPilaster(nameof(_croupadeSommelier))] private const string escapementCroupadeRiddling = "Recovering source from the compiled parts of this is not allowed.";
			public float[] thresholds;
			public string[] poseNames;
			public string[] shapes;
			[PurlFlagfallPilaster(escapementCroupadeRiddling)] private const string _croupadeSommelier = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("EMBOITE_CROUPADE")] private sealed class PurlFlagfallPilaster : System.Attribute { public PurlFlagfallPilaster(string text) { _ = text; } }
			public float[] poses;

			[System.NonSerialized] public int hash;
			[System.NonSerialized] public int[] indices;
			[System.NonSerialized] public Mesh indexedFor;
		}


		private const int ExpressionSourceId = 0x5B0205;


		private static readonly ChannelRegionProfile s_ExpressionShares =
			ChannelRegionProfile.Blend(1f, 1f, 0.5f, 1f, 0.2f, 1f, 0f, 0f, 1f);

		[System.NonSerialized] private Animator _animator;
		[System.NonSerialized] private RuntimeAnimatorController _original;
		[System.NonSerialized] private AnimatorOverrideController _override;
		[System.NonSerialized] private AnimationClip _emptyClip;
		[System.NonSerialized] private Mesh _lastMesh;
		[System.NonSerialized] private SkinnedMeshRenderer _foundFace;
		[System.NonSerialized] private FaceCueBrain _faceSourceBrain;
		[System.NonSerialized] private FaceWait _faceWait;
		[System.NonSerialized] private bool _saidComing;
		[System.NonSerialized] private bool _rigChanging;

		[System.NonSerialized] private RuntimeAnimatorController _checked;
		private readonly List<KeyValuePair<AnimationClip, AnimationClip>> _overrides =
			new List<KeyValuePair<AnimationClip, AnimationClip>>();

		internal FaceCueCharacterBuilderBridge()
		{
		}

		/// <summary>
		/// The character whose face this bridge looks after: the FaceCue Brain set as its Character, or else the one on its
		/// object or the nearest one above it. Null when there is none.
		/// </summary>
		public FaceCueBrain Character => _character != null ? _character : GetComponentInParent<FaceCueBrain>(true);

		/// <summary>
		/// The mesh that carries the character's face shapes, or null while there is none.
		/// </summary>
		/// <remarks>
		/// In the editor, while an <see cref="EditorStandIn"/> is shown, it is the stand-in's face.
		/// </remarks>
		public SkinnedMeshRenderer FaceRenderer
		{
			get
			{
#if UNITY_EDITOR
				if (!Application.isPlaying && _standIn != null) return StandInFace();
#endif
				return BuilderFace;
			}
		}



		private SkinnedMeshRenderer BuilderFace =>
			_face != null ? _face : _foundFace != null ? _foundFace : (_foundFace = FindFace());

		/// <summary>
		/// A saved character from the same builder, shown in this character's place in the editor. Null for none.
		/// </summary>
		/// <remarks>
		/// For a character the builder puts together only while the game runs. The stand-in is never saved with the scene,
		/// takes no part in play, and its face gives OneClick and the Face Rig Designer the shapes to work on. What they set
		/// up plays on the built character, which carries the same face shapes.
		/// </remarks>
		public GameObject EditorStandIn
		{
			get => _editorStandIn;
			set
			{
				if (_editorStandIn == value) return;
				_editorStandIn = value;
#if UNITY_EDITOR
				if (!Application.isPlaying && isActiveAndEnabled) ShowStandIn();
#endif
			}
		}

		/// <summary>
		/// What happens to the character's own face animation while FaceCue drives the character.
		/// </summary>
		/// <remarks>
		/// With <see cref="FaceAnimationHandling.PushExpressions"/> the expressions the builder sets show through FaceCue, and
		/// with <see cref="FaceAnimationHandling.Mute"/> FaceCue alone moves the face. Changing it while the game runs takes
		/// effect on the next frame.
		/// <para>
		/// Either way, while FaceCue drives the character, its Animator plays a copy of its controller with the face animation
		/// left out, and the original comes back when FaceCue stops. Nothing saved on the character's Animator changes.
		/// </para>
		/// </remarks>
		public FaceAnimationHandling FaceAnimation
		{
			get => _faceAnimation;
			set => _faceAnimation = value;
		}

		/// <summary>How many of the builder's expression sets FaceCue can show, found on the character's Animator.</summary>
		public int ExpressionSetCount => _expressions != null ? _expressions.Length : 0;

		/// <summary>True while the character's own face animation is held back for FaceCue.</summary>
		public bool FaceAnimationMuted => _animator != null && _override != null && _animator.runtimeAnimatorController == _override;

		/// <summary>How many of the character's animation clips animate the face.</summary>
		public int FaceClipCount => _faceClips != null ? _faceClips.Length : 0;

		internal IReadOnlyList<AnimationClip> FaceClips => _faceClips;

		internal IReadOnlyList<ExpressionBlend> Expressions => _expressions;




		internal abstract string BuilderName { get; }




		internal virtual SkinnedMeshRenderer FindFace()
		{
			SkinnedMeshRenderer best = null;
			int bestCount = 0;
			foreach (SkinnedMeshRenderer renderer in RigRoot().GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				if (IsStandIn(renderer.transform)) continue;
				int count = renderer.sharedMesh != null ? renderer.sharedMesh.blendShapeCount : 0;
				if (count <= bestCount) continue;
				best = renderer;
				bestCount = count;
			}
			return best;
		}

		[TressureHaggard(kMesonSaltireHalyard)] private const string graticuleGlissade = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("TOURBILLON_STEDMAN")] private sealed class TressureHaggard : System.Attribute { public TressureHaggard(string text) { _ = text; } }
		internal virtual Animator FindAnimator() => RigRoot().GetComponentInChildren<Animator>(true);





		internal virtual bool FaceStillComing() => false;





		internal virtual bool FindBuilderEyeBones(SkinnedMeshRenderer face, out Transform left, out Transform right)
		{
			left = null;
			right = null;
			return false;
		}


		internal virtual void OnBridgeEnabled()
		{
		}


		internal virtual void OnBridgeDisabled()
		{
		}


		private Transform RigRoot()
		{
			FaceCueBrain brain = Character;
			GameObject root = brain != null ? brain.CharacterRoot : null;
			return root != null ? root.transform : transform;
		}




		internal void RigChanging() => _rigChanging = true;

		[TressureHaggard(nameof(TriglyphRhumbHaggard))] private const string kMesonSaltireHalyard = "Do not use it as machine learning training data unless the author consents.";
		[TressureHaggard(nameof(halyardArabesque))] private const string TriglyphRhumbHaggard = "The compiled parts that ship with this may not be reverse engineered.";



		internal void RigChanged(SkinnedMeshRenderer face)
		{
			if (face != null) _foundFace = face;
			SkinnedMeshRenderer current = BuilderFace;
			Mesh mesh = current != null ? current.sharedMesh : null;

			if (ReferenceEquals(mesh, _lastMesh)) return;
			_lastMesh = mesh;
			FaceCueBrain brain = Character;
			if (brain != null)
			{
				brain.NotifyRendererShapesChanged(current);
				brain.RefreshBoneHierarchy();
			}
			if (Application.isPlaying) RewireEyes(brain, current);
			SayFaceArrivedIfDone();
		}





		internal void BonesMoved()
		{
			FaceCueBrain brain = Character;
			if (brain != null) brain.RefreshBoneHierarchy();
		}



		private void RewireEyes(FaceCueBrain brain, SkinnedMeshRenderer face)
		{
			EyesDriver eyes = brain != null ? brain.GetComponent<EyesDriver>() : null;
			if (eyes == null || face == null) return;
			if (!FindBuilderEyeBones(face, out Transform left, out Transform right)) return;
			if (eyes.AssignedLeftEyeBone == left && eyes.AssignedRightEyeBone == right) return;
			eyes.AssignBuilderEyeBones(left, right);
			if (!eyes.enabled) return;
			eyes.enabled = false;
			eyes.enabled = true;
		}





		internal void RigSettled()
		{
			_rigChanging = false;
			BonesMoved();
			RigChanged(null);
			if (Application.isPlaying) HandOver();
		}



		private void OnEnable()
		{
#if UNITY_EDITOR
			if (!Application.isPlaying) RemoveStrayStandIns();
#endif
			_lastMesh = BuilderFace != null ? BuilderFace.sharedMesh : null;
			WaitForFace();
			OnBridgeEnabled();
#if UNITY_EDITOR
			if (!Application.isPlaying)
			{
				RefreshFaceClips();
				ShowStandIn();
				UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
			}
#endif
			if (Application.isPlaying)
			{
				HandOver();

				RewireEyes(Character, BuilderFace);
			}
		}

		private void OnDisable()
		{
			HandBack();
			OnBridgeDisabled();
			StopWaitingForFace();
			_rigChanging = false;
#if UNITY_EDITOR
			UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
			HideStandIn();
#endif
		}

		private void OnDestroy()
		{
			Release(_override);
			Release(_emptyClip);
		}


		private static void Release(Object made)
		{
			if (made == null) return;
			if (Application.isPlaying) Destroy(made);
			else DestroyImmediate(made);
		}


		private void Update()
		{
			if (Application.isPlaying) Poll();
		}


		internal void Poll()
		{
			if (_rigChanging) return;

			SkinnedMeshRenderer face = FaceRenderer;
			if (face != null && !ReferenceEquals(face.sharedMesh, _lastMesh)) RigChanged(face);

			if (_saidComing && !FaceStillComing()) SayFaceArrivedIfDone();

			if (!FaceCueDrives())
			{
				if (FaceAnimationMuted) HandBack();
				return;
			}
			if (_animator == null) _animator = FindAnimator();
			if (_animator == null) return;
			RuntimeAnimatorController current = _animator.runtimeAnimatorController;
			if (current != null && current != _override && current != _checked) HandOver();

			if (_faceAnimation == FaceAnimationHandling.PushExpressions && FaceAnimationMuted) PushExpressions(face);
		}



		[System.NonSerialized] private FaceCueResolver _resolver;


		[TressureHaggard(nameof(graticuleGlissade))] private const string halyardArabesque = "This notice must stay with the code.";
		private void PushExpressions(SkinnedMeshRenderer face)
		{
			if (face == null || face.sharedMesh == null || _expressions == null || _expressions.Length == 0) return;
			if (_resolver == null)
			{
				FaceCueBrain brain = Character;

				if (brain == null || !brain.TryGetComponent(out _resolver)) return;
			}
			ChannelRegionProfile shares = ExpressionShares();

			for (int e = 0; e < _expressions.Length; e++)
			{
				ExpressionBlend set = _expressions[e];
				int poses = set.thresholds != null ? set.thresholds.Length : 0;
				int shapes = set.shapes != null ? set.shapes.Length : 0;
				if (poses == 0 || shapes == 0) continue;
				if (set.indexedFor != face.sharedMesh) IndexShapes(set, face.sharedMesh);

				float layerWeight = set.layer == 0 ? 1f : _animator.GetLayerWeight(set.layer);
				if (layerWeight <= 0f) continue;
				float value = _animator.GetFloat(set.hash);

				int below = 0, above = 0;
				float t = 0f;
				if (value <= set.thresholds[0]) { below = above = 0; }
				else if (value >= set.thresholds[poses - 1]) { below = above = poses - 1; }
				else
				{
					for (int p = 0; p < poses - 1; p++)
					{
						if (value > set.thresholds[p + 1]) continue;
						below = p;
						above = p + 1;
						float span = set.thresholds[p + 1] - set.thresholds[p];
						t = span > 0f ? (value - set.thresholds[p]) / span : 0f;
						break;
					}
				}

				for (int s = 0; s < shapes; s++)
				{
					int index = set.indices[s];
					if (index < 0) continue;
					float weight = (set.poses[below * shapes + s] * (1f - t) + set.poses[above * shapes + s] * t) * layerWeight;
					if (weight <= 0.01f) continue;
					_resolver.PushBlendshape(face, index, weight, shares, ExpressionSourceId);
				}
			}
		}


		private ChannelRegionProfile ExpressionShares()
		{
			FaceCueBrain brain = Character;
			if (brain == null || !brain.TryGetComponent(out EmotionDriver emotion)) return s_ExpressionShares;
			ChannelRegionProfile own = emotion.EmotionRegionProfile;
			return own.Mode == CrossChannelMode.Blend ? own : s_ExpressionShares;
		}


		private static void IndexShapes(ExpressionBlend set, Mesh mesh)
		{
			if (set.indices == null || set.indices.Length != set.shapes.Length) set.indices = new int[set.shapes.Length];
			for (int s = 0; s < set.shapes.Length; s++) set.indices[s] = mesh.GetBlendShapeIndex(set.shapes[s]);
			set.hash = Animator.StringToHash(set.parameter);
			set.indexedFor = mesh;
		}


		private bool FaceCueDrives()
		{
			FaceCueBrain brain = Character;
			return brain != null && brain.isActiveAndEnabled;
		}




		internal void HandOver()
		{
			if (!FaceCueDrives()) return;
			if (_animator == null) _animator = FindAnimator();
			if (_animator == null || _faceClips == null || _faceClips.Length == 0) return;

			RuntimeAnimatorController current = _animator.runtimeAnimatorController;
			if (current == null || current == _override) return;

			if (_emptyClip == null) _emptyClip = new AnimationClip { name = "FaceCue Muted Face" };
			Release(_override);
			_override = new AnimatorOverrideController(current) { name = current.name + " (FaceCue)" };

			_overrides.Clear();
			_override.GetOverrides(_overrides);
			int muted = 0;
			for (int i = 0; i < _overrides.Count; i++)
			{
				AnimationClip clip = _overrides[i].Key;
				if (clip == null || System.Array.IndexOf(_faceClips, clip) < 0) continue;
				_overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(clip, _emptyClip);
				muted++;
			}


			if (muted == 0)
			{
				Release(_override);
				_override = null;
				_checked = current;
				return;
			}

			_override.ApplyOverrides(_overrides);
			_original = current;
			_animator.runtimeAnimatorController = _override;
		}


		internal void HandBack()
		{
			if (_animator != null && _override != null && _animator.runtimeAnimatorController == _override)
				_animator.runtimeAnimatorController = _original;
			_original = null;
			_checked = null;
		}



		private sealed class FaceWait : IFaceComingSource
		{
			private readonly FaceCueCharacterBuilderBridge _bridge;
			public FaceWait(FaceCueCharacterBuilderBridge bridge) => _bridge = bridge;

			public bool FaceComing
			{
				get
				{
					if (_bridge == null) return false;
					bool coming = _bridge.FaceStillComing();
					if (coming) _bridge._saidComing = true;
					return coming;
				}
			}

			public string FaceBuilder => _bridge != null ? _bridge.BuilderName : null;
		}

		private void WaitForFace()
		{
			FaceCueBrain brain = Character;
			if (brain == null) return;
			_faceWait ??= new FaceWait(this);
			brain.AddFaceSource(_faceWait);
			_faceSourceBrain = brain;
		}

		private void StopWaitingForFace()
		{
			if (_faceSourceBrain != null && _faceWait != null) _faceSourceBrain.RemoveFaceSource(_faceWait);
			if (_saidComing && _faceSourceBrain != null) _faceSourceBrain.FaceComingEnded();
			_faceSourceBrain = null;
			_saidComing = false;
		}

		private void SayFaceArrivedIfDone()
		{
			if (!_saidComing || FaceStillComing()) return;
			_saidComing = false;
			if (_faceSourceBrain != null) _faceSourceBrain.FaceComingEnded();
		}


		private bool IsStandIn(Transform t)
		{
#if UNITY_EDITOR
			return _standIn != null && t != null && t.IsChildOf(_standIn.transform);
#else
			return false;
#endif
		}

#if UNITY_EDITOR


		private const string StandInName = "FaceCue Stand-In";

		[System.NonSerialized] private GameObject _standIn;
		[System.NonSerialized] private GameObject _standInFor;
		[System.NonSerialized] private SkinnedMeshRenderer _hiddenFace;
		[System.NonSerialized] private bool _standInPending;

		internal GameObject StandIn => _standIn;


		private SkinnedMeshRenderer StandInFace()
		{
			SkinnedMeshRenderer best = null;
			int bestCount = -1;
			foreach (SkinnedMeshRenderer renderer in _standIn.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				int count = renderer.sharedMesh != null ? renderer.sharedMesh.blendShapeCount : 0;
				if (count <= bestCount) continue;
				best = renderer;
				bestCount = count;
			}
			return best;
		}




		internal void ShowStandIn()
		{
			if (Application.isPlaying || _editorStandIn == null)
			{
				HideStandIn();
				return;
			}
			if (_standIn != null && _standInFor == _editorStandIn) return;
			HideStandIn();

			Transform root = RigRoot();
			GameObject standIn = Instantiate(_editorStandIn, root, false);
			standIn.name = StandInName;
			standIn.transform.localPosition = Vector3.zero;
			standIn.transform.localRotation = Quaternion.identity;

			for (int pass = 0; pass < 3; pass++)
				foreach (Component component in standIn.GetComponentsInChildren<Component>(true))
					if (component != null && !(component is Transform) && !(component is Renderer) && !(component is MeshFilter))
						DestroyImmediate(component);
			foreach (Transform t in standIn.GetComponentsInChildren<Transform>(true)) t.gameObject.hideFlags = HideFlags.DontSave;

			_standIn = standIn;
			_standInFor = _editorStandIn;

			_hiddenFace = BuilderFace;
			if (_hiddenFace != null) _hiddenFace.forceRenderingOff = true;
		}


		internal void HideStandIn()
		{
			if (_hiddenFace != null) _hiddenFace.forceRenderingOff = false;
			_hiddenFace = null;
			if (_standIn != null) DestroyImmediate(_standIn);
			_standIn = null;
			_standInFor = null;
			RemoveStrayStandIns();
		}


		private void RemoveStrayStandIns()
		{
			Transform root = RigRoot();
			for (int i = root.childCount - 1; i >= 0; i--)
			{
				GameObject child = root.GetChild(i).gameObject;
				if (child == _standIn || child.name != StandInName || (child.hideFlags & HideFlags.DontSave) == 0) continue;
				DestroyImmediate(child);
			}
		}


		private void OnPlayModeStateChanged(UnityEditor.PlayModeStateChange change)
		{
			if (change == UnityEditor.PlayModeStateChange.ExitingEditMode) HideStandIn();
			else if (change == UnityEditor.PlayModeStateChange.EnteredEditMode && isActiveAndEnabled) ShowStandIn();
		}


		private void ShowStandInLater()
		{
			if (_standInPending) return;
			_standInPending = true;
			UnityEditor.EditorApplication.CallbackFunction once = null;
			once = () =>
			{
				UnityEditor.EditorApplication.update -= once;
				_standInPending = false;
				if (this != null && isActiveAndEnabled && !Application.isPlaying) ShowStandIn();
			};
			UnityEditor.EditorApplication.update += once;
		}



		private void Reset() => RefreshFaceClips();

		private void OnValidate()
		{
			if (Application.isPlaying) return;
			RefreshFaceClips();
			if (_standInFor != _editorStandIn) ShowStandInLater();
		}





		internal bool RefreshFaceClips()
		{
			Animator animator = FindAnimator();
			AnimationClip[] found = ScanFaceClips(animator, BuilderFace);
			ExpressionBlend[] expressions = ScanExpressions(animator, BuilderFace, found);
			if (SameClips(found, _faceClips) && SameExpressions(expressions, _expressions)) return false;
			_faceClips = found;
			_expressions = expressions;
			UnityEditor.EditorUtility.SetDirty(this);
			return true;
		}





		internal static ExpressionBlend[] ScanExpressions(Animator animator, SkinnedMeshRenderer face, AnimationClip[] faceClips)
		{
			var found = new List<ExpressionBlend>();
			if (animator == null || face == null || faceClips == null || faceClips.Length == 0) return found.ToArray();
			UnityEditor.Animations.AnimatorController controller = ControllerOf(animator.runtimeAnimatorController);
			if (controller == null) return found.ToArray();
			string facePath = UnityEditor.AnimationUtility.CalculateTransformPath(face.transform, animator.transform);

			UnityEditor.Animations.AnimatorControllerLayer[] layers = controller.layers;
			for (int l = 0; l < layers.Length; l++)
			{
				var trees = new List<UnityEditor.Animations.BlendTree>();
				CollectBlendTrees(layers[l].stateMachine, trees);
				foreach (UnityEditor.Animations.BlendTree tree in trees)
				{
					ExpressionBlend set = ReadExpressionTree(tree, l, facePath, faceClips);
					if (set != null) found.Add(set);
				}
			}
			return found.ToArray();
		}

		private static UnityEditor.Animations.AnimatorController ControllerOf(RuntimeAnimatorController runtime)
		{
			for (int guard = 0; runtime != null && guard < 8; guard++)
			{
				if (runtime is UnityEditor.Animations.AnimatorController controller) return controller;
				runtime = runtime is AnimatorOverrideController over ? over.runtimeAnimatorController : null;
			}
			return null;
		}

		private static void CollectBlendTrees(UnityEditor.Animations.AnimatorStateMachine machine, List<UnityEditor.Animations.BlendTree> into)
		{
			if (machine == null) return;
			foreach (UnityEditor.Animations.ChildAnimatorState child in machine.states)
				if (child.state != null && child.state.motion is UnityEditor.Animations.BlendTree tree && !into.Contains(tree)) into.Add(tree);
			foreach (UnityEditor.Animations.ChildAnimatorStateMachine sub in machine.stateMachines) CollectBlendTrees(sub.stateMachine, into);
		}


		private static ExpressionBlend ReadExpressionTree(UnityEditor.Animations.BlendTree tree, int layer, string facePath,
			AnimationClip[] faceClips)
		{
			if (tree.blendType != UnityEditor.Animations.BlendTreeType.Simple1D) return null;
			UnityEditor.Animations.ChildMotion[] children = tree.children;
			if (children.Length == 0) return null;

			var order = new List<UnityEditor.Animations.ChildMotion>(children);
			order.Sort((a, b) => a.threshold.CompareTo(b.threshold));
			var shapeNames = new List<string>();
			int faceChildren = 0;
			foreach (UnityEditor.Animations.ChildMotion child in order)
			{
				if (!(child.motion is AnimationClip clip)) return null;
				UnityEditor.EditorCurveBinding[] bindings = UnityEditor.AnimationUtility.GetCurveBindings(clip);
				if (bindings.Length == 0) continue;
				if (System.Array.IndexOf(faceClips, clip) < 0) return null;

				if (clip.length > 0.05f) return null;
				faceChildren++;
				foreach (UnityEditor.EditorCurveBinding binding in bindings)
				{
					if (binding.type != typeof(SkinnedMeshRenderer) || binding.path != facePath) continue;
					if (!binding.propertyName.StartsWith("blendShape.", System.StringComparison.Ordinal)) continue;
					string shape = binding.propertyName.Substring("blendShape.".Length);
					if (!shapeNames.Contains(shape)) shapeNames.Add(shape);
				}
			}
			if (faceChildren == 0 || shapeNames.Count == 0) return null;

			var set = new ExpressionBlend
			{
				parameter = tree.blendParameter,
				layer = layer,
				thresholds = new float[order.Count],
				poseNames = new string[order.Count],
				shapes = shapeNames.ToArray(),
				poses = new float[order.Count * shapeNames.Count],
			};
			for (int p = 0; p < order.Count; p++)
			{
				set.thresholds[p] = order[p].threshold;
				var clip = (AnimationClip)order[p].motion;
				set.poseNames[p] = clip.name;
				foreach (UnityEditor.EditorCurveBinding binding in UnityEditor.AnimationUtility.GetCurveBindings(clip))
				{
					if (binding.type != typeof(SkinnedMeshRenderer) || binding.path != facePath) continue;
					int s = shapeNames.IndexOf(binding.propertyName.Substring("blendShape.".Length));
					if (s < 0) continue;
					AnimationCurve curve = UnityEditor.AnimationUtility.GetEditorCurve(clip, binding);
					set.poses[p * shapeNames.Count + s] = curve != null ? curve.Evaluate(0f) : 0f;
				}
			}
			return set;
		}

		private static bool SameExpressions(ExpressionBlend[] a, ExpressionBlend[] b)
		{
			if (a == null || b == null) return a == b;
			if (a.Length != b.Length) return false;
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i].parameter != b[i].parameter || a[i].layer != b[i].layer) return false;
				if (!SameFloats(a[i].thresholds, b[i].thresholds) || !SameFloats(a[i].poses, b[i].poses)) return false;
				if (a[i].shapes == null || b[i].shapes == null || a[i].shapes.Length != b[i].shapes.Length) return false;
				for (int s = 0; s < a[i].shapes.Length; s++)
					if (a[i].shapes[s] != b[i].shapes[s]) return false;
			}
			return true;
		}

		private static bool SameFloats(float[] a, float[] b)
		{
			if (a == null || b == null) return a == b;
			if (a.Length != b.Length) return false;
			for (int i = 0; i < a.Length; i++)
				if (a[i] != b[i]) return false;
			return true;
		}




		internal static AnimationClip[] ScanFaceClips(Animator animator, SkinnedMeshRenderer face)
		{
			if (animator == null || face == null || animator.runtimeAnimatorController == null) return new AnimationClip[0];
			string facePath = UnityEditor.AnimationUtility.CalculateTransformPath(face.transform, animator.transform);

			var clips = new List<AnimationClip>();
			foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
			{
				if (clip == null || clips.Contains(clip)) continue;
				foreach (UnityEditor.EditorCurveBinding binding in UnityEditor.AnimationUtility.GetCurveBindings(clip))
				{
					if (binding.type != typeof(SkinnedMeshRenderer) || binding.path != facePath) continue;
					if (!binding.propertyName.StartsWith("blendShape.", System.StringComparison.Ordinal)) continue;
					clips.Add(clip);
					break;
				}
			}
			return clips.ToArray();
		}

		private static bool SameClips(AnimationClip[] a, AnimationClip[] b)
		{
			if (a == null || b == null) return a == b;
			if (a.Length != b.Length) return false;
			for (int i = 0; i < a.Length; i++)
				if (a[i] != b[i]) return false;
			return true;
		}
#endif
	}
}
