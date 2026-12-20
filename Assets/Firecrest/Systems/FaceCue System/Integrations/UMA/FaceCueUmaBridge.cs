// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;
#if FACECUE_UMA
using UMA;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.Uma
{





























	/// <summary>
	/// Lets FaceCue drive a UMA character's face as it drives any other character's: speech, expressions, the eyes, and the
	/// head that moves with speech.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Goes on the object that carries the character's Dynamic Character Avatar, and brings UMA's Dynamic Expression Player
	/// with it. While it is on, the character carries a child named <see cref="FaceObjectName"/>, which the bridge makes each
	/// time it starts and never saves with the scene. FaceCue works for the brain set as <see cref="Character"/>, or else the
	/// one on this object or above it.
	/// </para>
	/// <para>
	/// FaceCue drives the speech, the mouth and the expressions. Wherever it is driving nothing, UMA's own animation of the
	/// face shows through.
	/// </para>
	/// <para>
	/// The eyes are one choice, <see cref="Eyes"/>: either FaceCue drives the blinks, the gaze and the head that turns with
	/// them, and UMA's own blinking, eye movement and look-at are off while the game runs, or UMA keeps its own and FaceCue's
	/// Eyes and speech head movement are off.
	/// </para>
	/// <para>
	/// With UMA 3.0, the Dynamic Expression Player's Override Mecanim Neck and Override Mecanim Head are on while the game
	/// runs, which UMA 3.0 needs to move the whole mouth, and they return to their own values when the bridge is switched
	/// off. The head and neck keep their animation unless one of UMA's head or neck expressions is driven. UMA 3.1 and later
	/// need neither.
	/// </para>
	/// <para>
	/// In play the face moves on top of the character's animation. In edit mode a preview, from the Face Rig Designer or the
	/// Cue Clip Composer, moves the face too. Without UMA in the project the bridge does nothing.
	/// </para>
	/// </remarks>
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(-200)]
#if FACECUE_UMA
	[RequireComponent(typeof(DynamicExpressionPlayer))]
#endif
	[AddComponentMenu("FaceCue/Integrations/FaceCue UMA Bridge")]
	[HelpURL("https://facecue.net/help/uma-bridge")]
	public sealed class FaceCueUmaBridge : MonoBehaviour
	{
		/// <summary>The name of the child object the bridge adds to the character while it is on.</summary>
		public const string FaceObjectName = "FaceCue UMA Face";

		/// <summary>The full type name of UMA's Dynamic Character Avatar.</summary>
		public const string AvatarTypeName = "UMA.CharacterSystem.DynamicCharacterAvatar";

		/// <summary>
		/// The object a bridge belongs on for a character: the one carrying its Dynamic Character Avatar.
		/// </summary>
		/// <param name="root">The character's root object. Null returns null.</param>
		/// <returns>The object carrying the avatar, on the root or under it, or null when there is none.</returns>
		/// <remarks>Found by type name, so this works without UMA's assemblies referenced.</remarks>
		public static GameObject FindHost(GameObject root)
		{
			if (root == null) return null;
			foreach (MonoBehaviour behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
				if (behaviour != null && behaviour.GetType().FullName == AvatarTypeName) return behaviour.gameObject;
			return null;
		}

		/// <summary>
		/// The renderer FaceCue drives for this character's face, or null while there is none.
		/// </summary>
		/// <remarks>
		/// There once the bridge has been enabled and the character's expression group is known. It stays the same renderer
		/// for as long as the bridge exists, through a switch off and a change of expression group. With a group that has no
		/// expressions it carries nothing, and FaceCue drives nothing.
		/// </remarks>
#if FACECUE_UMA
		public SkinnedMeshRenderer FaceRenderer => _face;
#else
		public SkinnedMeshRenderer FaceRenderer => null;
#endif

		/// <summary>How many of the character's UMA expressions FaceCue drives.</summary>
#if FACECUE_UMA
		public int ExpressionCount => _channels.Length;
#else
		public int ExpressionCount => 0;
#endif

		/// <summary>
		/// The name of the UMA expression group the bridge works from, or null while it is not known.
		/// </summary>
		/// <remarks>The Dynamic Expression Player's Expression Group Override when set, otherwise the race's group.</remarks>
#if FACECUE_UMA
		public string ExpressionGroupName => _builtFor != null ? _builtFor.name : null;
#else
		public string ExpressionGroupName => null;
#endif

		/// <summary>
		/// Who drives this character's eyes: their blinks, where they look, and the head that turns with them.
		/// </summary>
		public enum EyesOwner
		{
			/// <summary>FaceCue when the character has FaceCue Eyes, UMA otherwise.</summary>
			Auto,

			/// <summary>FaceCue's Eyes drive the blinks, the gaze and the head, and UMA's own eye movement is off.</summary>
			FaceCue,

			/// <summary>UMA's own blinks, saccades and look-at drive the eyes, and FaceCue's Eyes and speech head movement are off.</summary>
			UMA,
		}

		[Tooltip("The character whose face this bridge drives. Leave it empty to use the FaceCue Brain on this object, or the " +
		         "nearest one above it.")]
		[SerializeField] private FaceCueBrain _character;

		/// <summary>
		/// The character whose face this bridge drives: the FaceCue Brain assigned as its Character, or else the one on its
		/// object or the nearest one above it. Null when there is none.
		/// </summary>
		/// <remarks>
		/// Readable in the editor as well as while the game runs, and on a character that is switched off. FaceCue finds the
		/// character's face only when this object sits under that brain's Character Root, so a brain assigned from elsewhere
		/// needs its Character Root to hold the UMA character. The bridge's inspector offers to set it when it does not.
		/// </remarks>
		public FaceCueBrain Character => _character != null ? _character : GetComponentInParent<FaceCueBrain>(true);


		internal static bool OutsideCharacterRoot(FaceCueUmaBridge bridge)
		{
			FaceCueBrain brain = bridge != null ? bridge.Character : null;
			if (brain == null) return false;
			GameObject root = brain.CharacterRoot;
			return root != null && !bridge.transform.IsChildOf(root.transform);
		}

		[Tooltip("Who drives this character's eyes: the blinks, where the eyes look, and the head that turns with them.\n\n" +
		         "FaceCue gives the eyes FaceCue's own blinks, gaze and eye movement, with the head following a look and " +
		         "moving with the voice, and switches UMA's blinking, eye movement and look-at off while the game runs. " +
		         "UMA keeps UMA's own blinking, eye movement and look-at, and switches FaceCue's Eyes and the head " +
		         "movement that follows speech off. The rest of the face is FaceCue's either way.\n\n" +
		         "Auto: FaceCue when the character has FaceCue Eyes, UMA otherwise.\n" +
		         "FaceCue: FaceCue drives the eyes.\n" +
		         "UMA: UMA drives the eyes.")]
		[SerializeField] private EyesOwner _eyes = EyesOwner.Auto;

		/// <summary>
		/// Who drives this character's eyes, as set in the inspector.
		/// </summary>
		/// <remarks>
		/// Setting it while the game runs hands the eyes over at once. Handing them to UMA, FaceCue lets go of the eyes and the
		/// head straight away and UMA's own eye movement starts a moment later, once they are free. Nothing on UMA's Dynamic
		/// Expression Player or on FaceCue's drivers changes as saved: the bridge switches them while the game runs and puts
		/// them back when it is disabled or the owner changes. Auto resolves to FaceCue when the character has an enabled
		/// FaceCue Eyes component, and to UMA otherwise.
		/// </remarks>
		public EyesOwner Eyes
		{
			get => _eyes;
			set
			{
				if (_eyes == value) return;
				_eyes = value;
#if FACECUE_UMA
				if (isActiveAndEnabled) ApplyEyes();
#endif
			}
		}

		/// <summary>
		/// True while FaceCue drives this character's eyes, after Auto is resolved.
		/// </summary>
#if FACECUE_UMA
		public bool FaceCueOwnsEyes => _eyesFaceCue;
#else
		public bool FaceCueOwnsEyes => false;
#endif

#if FACECUE_UMA
		private SkinnedMeshRenderer _face;
		private Mesh _faceMesh;
		private FaceCueBrain _registeredBrain;

		private struct Channel
		{
			public int PlayerIndex;
			public int Primary;
			public int Inverse;
			public float Neutral;
			public bool Eye;
		}


		private bool _eyesFaceCue;
		private bool _umaTaken;
		private bool _savedBlinking;
		private bool _savedSaccades;
		private bool _savedLookAt;
		private bool _savedHeadMotion;
		private bool _savedOverrideEyes;

		private static readonly System.Reflection.FieldInfo s_headMotion = typeof(DynamicExpressionPlayer).GetField("EnableNaturalHeadMotion");

		private static readonly bool s_mouthUnderNeckAndHead = typeof(DynamicExpressionPlayer).GetMethod("CacheUmaFacialJoints",
			System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic) == null;

		private bool _mouthTaken;
		private bool _savedOverrideNeck;
		private bool _savedOverrideHead;
		private EyesDriver _eyesTaken;

		[System.NonSerialized] private bool _umaEyesPending;
		[System.NonSerialized] private float _umaEyesPendingSince;
		private FaceCueResolver _resolver;

		[System.NonSerialized] private FaceCueBrain _faceSourceBrain;
		[System.NonSerialized] private FaceWait _faceWait;
		[System.NonSerialized] private bool _umaBuiltSinceEnable;
		[System.NonSerialized] private bool _saidComing;
		private UMA.CharacterSystem.DynamicCharacterAvatar _avatar;


		private sealed class FaceWait : IFaceComingSource
		{
			private readonly FaceCueUmaBridge _bridge;
			public FaceWait(FaceCueUmaBridge bridge) => _bridge = bridge;
			public bool FaceComing => _bridge != null && _bridge.FaceStillComing();
			public string FaceBuilder => "UMA";
		}
		private EyesDriver.LookAtMode _savedEyesMode;
		private ProsodyDriver _prosodyTaken;
		private bool _savedProsodyHead;

		private DynamicExpressionPlayer _player;

		[System.NonSerialized] private UMAExpressionGroup _builtFor;
		[System.NonSerialized] private bool _rebound;
		[System.NonSerialized] private bool _built;
		[System.NonSerialized] private bool _enabling;
		[System.NonSerialized] private bool[] _posed = new bool[0];
		private Channel[] _channels = new Channel[0];
		private float[] _sent = new float[0];
		private bool _anyDriven;

		private FaceCueCharacter _hookedCharacter;
		private int _forwardedFrame = -1;

		private void OnEnable()
		{
			_player = GetComponent<DynamicExpressionPlayer>();
			if (_player == null) return;
			_player.GroupReboundAction += OnGroupRebound;
			HookCharacter();
			_player.Initialize();
			_enabling = true;
			EnsureFace();
			_enabling = false;

			WaitForFace();
			ApplyEyes();
			TakeMouthBones();
#if UNITY_EDITOR
			if (!Application.isPlaying) UnityEditor.EditorApplication.update += EditorWatch;
#endif
		}



		private void OnValidate()
		{
			if (!isActiveAndEnabled || _player == null) return;
			RebindCharacter();
			if (!Application.isPlaying) return;
			ApplyEyes();
		}


		private void OnDisable()
		{
#if UNITY_EDITOR
			UnityEditor.EditorApplication.update -= EditorWatch;
#endif
			StopWaitingForFace();
			GiveEyesBack();
			GiveMouthBonesBack();
			UnhookCharacter();
			if (_player != null)
			{
				_player.GroupReboundAction -= OnGroupRebound;
				ReleaseAll();
			}
		}

		private void OnDestroy()
		{
			StopWaitingForFace();
			if (_face != null || _faceMesh != null) DestroyFace();
		}




		private void WaitForFace()
		{
			if (!Application.isPlaying || _faceSourceBrain != null) return;
			if (_avatar == null) _avatar = GetComponent<UMA.CharacterSystem.DynamicCharacterAvatar>();
			FaceCueBrain brain = Character;
			if (_avatar == null || brain == null) return;
			_faceWait ??= new FaceWait(this);
			_umaBuiltSinceEnable = false;
			_saidComing = false;
			brain.AddFaceSource(_faceWait);
			_faceSourceBrain = brain;
			_avatar.OnCharacterUpdated += OnUmaBuilt;
		}




		private bool FaceStillComing()
		{
			if (!Application.isPlaying || _umaBuiltSinceEnable || HasFace) return false;
			if (_avatar == null || !UmaBuildComing() || UmaHasBuiltRenderer()) return false;
			_saidComing = true;
			return true;
		}



		private bool UmaBuildComing()
		{
			if (_avatar.BuildCharacterEnabled || _avatar.dirty) return true;
			return s_addressableBuildPending != null && (bool)s_addressableBuildPending.GetValue(_avatar);
		}


		private static readonly System.Reflection.PropertyInfo s_addressableBuildPending =
			typeof(UMA.CharacterSystem.DynamicCharacterAvatar).GetProperty("AddressableBuildPending");


		private bool UmaHasBuiltRenderer()
		{
			SkinnedMeshRenderer[] renderers = _avatar.GetRenderers();
			if (renderers == null) return false;
			foreach (SkinnedMeshRenderer r in renderers)
				if (r != null && r.transform.IsChildOf(_avatar.transform)) return true;
			return false;
		}


		private void OnUmaBuilt(UMAData data)
		{
			_umaBuiltSinceEnable = true;
			StopWaitingForFace();
		}



		private void StopWaitingForFace()
		{
			if (_faceSourceBrain == null) return;
			if (_avatar != null) _avatar.OnCharacterUpdated -= OnUmaBuilt;
			FaceCueBrain brain = _faceSourceBrain;
			_faceSourceBrain = null;
			if (brain == null) return;
			brain.RemoveFaceSource(_faceWait);
			if (!_saidComing) return;
			_saidComing = false;
			brain.FaceComingEnded();
		}


		private void HookCharacter()
		{
			if (_hookedCharacter != null) return;
			_hookedCharacter = Character;
			if (_hookedCharacter == null) return;
			_hookedCharacter.OnPostPreviewApply += OnPostPreviewApply;

			RegisterFace();
		}

		private void UnhookCharacter()
		{
			if (_hookedCharacter == null) return;
			_hookedCharacter.OnPostPreviewApply -= OnPostPreviewApply;
			_hookedCharacter = null;
		}


		private void RebindCharacter()
		{
			if (ReferenceEquals(_hookedCharacter, Character)) return;
			UnhookCharacter();

			if (_registeredBrain != null && _faceMesh != null && !ReferenceEquals(_registeredBrain, Character))
			{
				_registeredBrain.UnregisterBlendshapeMesh(_faceMesh);
				_registeredBrain = null;
			}
			StopWaitingForFace();
			_resolver = null;
			HookCharacter();
			RegisterFace();
			WaitForFace();
		}


		private T OnCharacter<T>() where T : Component
			=> _character != null ? _character.GetComponent<T>() : GetComponentInParent<T>();

		private void OnGroupRebound(UMAExpressionGroup group) => _rebound = true;


		private void ApplyEyes()
		{
			bool heldUma = _umaTaken;
			GiveFaceCueBack();
			_eyesFaceCue = ResolveFaceCueEyes();


			bool handingOver = heldUma && !_eyesFaceCue && Application.isPlaying && _player != null;
			if (handingOver)
			{
				if (!_umaEyesPending) _umaEyesPendingSince = Time.time;
				_umaEyesPending = true;
			}
			else GiveUmaBack();
			if (!Application.isPlaying || _player == null) return;

			if (_eyesFaceCue)
			{
				_savedBlinking = _player.EnableBlinking;
				_savedSaccades = _player.EnableSaccades;
				_savedLookAt = _player.EnableLookAt;
				_savedHeadMotion = s_headMotion != null && (bool)s_headMotion.GetValue(_player);
				_savedOverrideEyes = _player.overrideMecanimEyes;
				_player.EnableBlinking = false;
				_player.EnableSaccades = false;
				_player.EnableLookAt = false;
				s_headMotion?.SetValue(_player, false);

				_player.overrideMecanimEyes = false;
				_umaTaken = true;
				return;
			}


			ClearLidShapes();

			EyesDriver eyes = OnCharacter<EyesDriver>();
			if (eyes != null && eyes.Mode != EyesDriver.LookAtMode.Disabled)
			{
				_savedEyesMode = eyes.Mode;
				eyes.Mode = EyesDriver.LookAtMode.Disabled;

				if (handingOver) eyes.ReleaseGazeImmediate();
				_eyesTaken = eyes;
			}
			ProsodyDriver prosody = OnCharacter<ProsodyDriver>();
			if (prosody != null)
			{
				_savedProsodyHead = prosody.UseProsodyHead;
				prosody.UseProsodyHead = false;
				_prosodyTaken = prosody;
			}
		}

		private void ClearLidShapes()
		{
			if (_face == null) return;
			for (int i = 0; i < _channels.Length; i++)
			{
				Channel c = _channels[i];
				if (!c.Eye) continue;
				_face.SetBlendShapeWeight(c.Primary, 0f);
				_sent[c.Primary] = 0f;
				if (c.Inverse < 0) continue;
				_face.SetBlendShapeWeight(c.Inverse, 0f);
				_sent[c.Inverse] = 0f;
			}
		}

		private bool ResolveFaceCueEyes()
		{
			if (_eyes == EyesOwner.FaceCue) return true;
			if (_eyes == EyesOwner.UMA) return false;
			EyesDriver eyes = OnCharacter<EyesDriver>();
			return eyes != null && ((eyes.enabled && eyes.Mode != EyesDriver.LookAtMode.Disabled) || eyes == _eyesTaken);
		}

		private void GiveEyesBack()
		{
			GiveUmaBack();
			GiveFaceCueBack();
		}

		private void GiveUmaBack()
		{
			_umaEyesPending = false;
			if (_umaTaken && _player != null)
			{
				_player.EnableBlinking = _savedBlinking;
				_player.EnableSaccades = _savedSaccades;
				_player.EnableLookAt = _savedLookAt;
				s_headMotion?.SetValue(_player, _savedHeadMotion);
				_player.overrideMecanimEyes = _savedOverrideEyes;
			}
			_umaTaken = false;
		}



		private void TakeMouthBones()
		{
			if (!s_mouthUnderNeckAndHead || _mouthTaken || _player == null || !Application.isPlaying) return;
			_savedOverrideNeck = _player.overrideMecanimNeck;
			_savedOverrideHead = _player.overrideMecanimHead;
			_player.overrideMecanimNeck = true;
			_player.overrideMecanimHead = true;
			_mouthTaken = true;
		}

		private void GiveMouthBonesBack()
		{
			if (_mouthTaken && _player != null)
			{
				_player.overrideMecanimNeck = _savedOverrideNeck;
				_player.overrideMecanimHead = _savedOverrideHead;
			}
			_mouthTaken = false;
		}



		private void ApplyRigNow()
		{
			bool lend = s_mouthUnderNeckAndHead && !_mouthTaken;
			bool neck = _player.overrideMecanimNeck, head = _player.overrideMecanimHead;
			if (lend)
			{
				_player.overrideMecanimNeck = true;
				_player.overrideMecanimHead = true;
			}
			try
			{
				_player.ApplyRigExpressionsNow();
			}
			finally
			{
				if (lend)
				{
					_player.overrideMecanimNeck = neck;
					_player.overrideMecanimHead = head;
				}
			}
		}

		private void GiveFaceCueBack()
		{
			if (_eyesTaken != null) _eyesTaken.Mode = _savedEyesMode;
			_eyesTaken = null;
			if (_prosodyTaken != null) _prosodyTaken.UseProsodyHead = _savedProsodyHead;
			_prosodyTaken = null;
		}



		private const float MaxEyesHandOverSeconds = 1f;

		private bool FaceCueHandedBack()
		{
			if (Time.time - _umaEyesPendingSince >= MaxEyesHandOverSeconds) return true;
			if (_resolver == null) _resolver = OnCharacter<FaceCueResolver>();
			return _resolver == null || !_resolver.AnyBoneHandingBack();
		}

		private void OnPostPreviewApply(FaceCueCharacter character) => Forward(true, true);


		private void LateUpdate()
		{
			if (!Application.isPlaying) return;
			if (_umaEyesPending && FaceCueHandedBack()) GiveUmaBack();
			EnsureFace();
			HookCharacter();
			Forward(false, false);
		}

#if UNITY_EDITOR

		private void EditorWatch()
		{
			if (this == null || Application.isPlaying) return;
			EnsureFace();
			HookCharacter();
			if (_face != null && Changed()) Forward(true, true);
		}

		private bool Changed()
		{
			for (int i = 0; i < _sent.Length; i++)
				if (_face.GetBlendShapeWeight(i) != _sent[i]) return true;
			return false;
		}
#endif

		private void EnsureFace()
		{
			if (_player == null) return;
			UMAExpressionGroup group = _player.ResolvedGroup;
			if (group == null || _player.ExpressionCount == 0)
			{

				if (_channels.Length > 0) ClearFace();
				return;
			}
			if (group != _builtFor || _face == null || _rebound) BuildFace(group);
		}


		private void Forward(bool preview, bool applyRig)
		{
			if (_face == null || _channels.Length == 0) return;
			if (!preview)
			{
				if (_forwardedFrame == Time.frameCount) return;
				_forwardedFrame = Time.frameCount;
			}

			bool anyDriven = false;
			_player.BeginExpressionBatch();
			try
			{
				for (int i = 0; i < _channels.Length; i++)
				{
					Channel c = _channels[i];

					if (c.Eye && !_eyesFaceCue)
					{
						_player.ResetExpression(c.PlayerIndex, ExpressionSource.Manual);
						continue;
					}
					float primary = _face.GetBlendShapeWeight(c.Primary);
					_sent[c.Primary] = primary;
					float inverse = 0f;
					if (c.Inverse >= 0)
					{
						inverse = _face.GetBlendShapeWeight(c.Inverse);
						_sent[c.Inverse] = inverse;
					}
					if (primary == 0f && inverse == 0f)
					{
						_player.ResetExpression(c.PlayerIndex, ExpressionSource.Manual);
						continue;
					}
					anyDriven = true;
					float value = c.Neutral + (1f - c.Neutral) * primary * 0.01f - c.Neutral * inverse * 0.01f;
					_player.SetExpression(c.PlayerIndex, Mathf.Clamp01(value));
				}
			}
			finally
			{
				_player.EndExpressionBatch();
			}


			if (!anyDriven && !_anyDriven) return;
			_anyDriven = anyDriven;
			if (!applyRig) return;
			if (preview) _player.EvaluateExpressionsNow();
			ApplyRigNow();
#if UNITY_EDITOR
			if (preview) UnityEditor.SceneView.RepaintAll();
#endif
		}

		private void ReleaseAll()
		{
			if (!_anyDriven) return;
			_anyDriven = false;
			_player.ResetAllExpressions(ExpressionSource.Manual);

			if (Application.isPlaying) return;
			_player.EvaluateExpressionsNow();
			ApplyRigNow();
		}

		private void BuildFace(UMAExpressionGroup group)
		{
			var channels = new List<Channel>();
			var names = new List<string>();
			var posed = new List<bool>();
			var taken = new HashSet<string>();

			for (int pass = 0; pass < 2; pass++)
			{
				bool eyePass = pass == 1;
				for (int i = 0; i < _player.ExpressionCount; i++)
				{
					string id = _player.GetExpressionId(i);
					if (!group.TryGetDefinition(id, out UMAExpressionDefinition definition)) continue;
					if (eyePass ? !IsLid(definition) : !IsFace(definition)) continue;

					var channel = new Channel { PlayerIndex = i, Neutral = definition.DefaultValue, Inverse = -1, Eye = eyePass };
					if (channel.Neutral > 0f)
					{
						SplitName(id, out string primary, out string inverse);
						channel.Primary = AddName(names, taken, primary);
						posed.Add(IsPosed(definition, channel.Neutral, 1f));
						channel.Inverse = AddName(names, taken, inverse);
						posed.Add(IsPosed(definition, channel.Neutral, 0f));
					}
					else
					{
						channel.Primary = AddName(names, taken, id);
						posed.Add(IsPosed(definition, channel.Neutral, 1f));
					}
					channels.Add(channel);
				}
			}


			bool changed = _face == null || !SameShapes(names, posed);

			if (_channels.Length > 0) ReleaseAll();

			if (_faceMesh == null)
			{
				_faceMesh = new Mesh { name = FaceObjectName, hideFlags = HideFlags.DontSave };
			}
			_faceMesh.Clear();
			_faceMesh.vertices = new[] { Vector3.zero, Vector3.right, Vector3.up };
			_faceMesh.triangles = new[] { 0, 1, 2 };
			_faceMesh.RecalculateBounds();


			var alive = new Vector3[3];
			alive[0] = Vector3.forward;
			var dead = new Vector3[3];
			for (int i = 0; i < names.Count; i++) _faceMesh.AddBlendShapeFrame(names[i], 100f, posed[i] ? alive : dead, null, null);

			if (_face == null) _face = FindFaceChild();
			if (_face == null)
			{
				var go = new GameObject(FaceObjectName) { hideFlags = HideFlags.DontSave };
				go.transform.SetParent(transform, false);
				_face = go.AddComponent<SkinnedMeshRenderer>();

				_face.enabled = false;
			}
			_face.sharedMesh = _faceMesh;
			RegisterFace();

			_channels = channels.ToArray();
			_sent = new float[names.Count];
			_posed = posed.ToArray();
			_builtFor = group;
			_rebound = false;

			bool notify = changed && (_built || !_enabling);
			_built = true;
			if (notify) NotifyShapesChanged();
			StopWaitingForFace();
		}

		private bool SameShapes(List<string> names, List<bool> posed)
		{
			if (_faceMesh == null || _faceMesh.blendShapeCount != names.Count || _posed.Length != posed.Count) return false;
			for (int i = 0; i < names.Count; i++)
				if (_posed[i] != posed[i] || _faceMesh.GetBlendShapeName(i) != names[i]) return false;
			return true;
		}


		private void ClearFace()
		{
			ReleaseAll();
			if (_faceMesh != null)
			{
				_faceMesh.ClearBlendShapes();
				if (_face != null) _face.sharedMesh = _faceMesh;
			}
			_channels = new Channel[0];
			_sent = new float[0];
			_posed = new bool[0];
			_builtFor = null;
			_rebound = false;
			RegisterFace();
			NotifyShapesChanged();
		}

		private void NotifyShapesChanged()
		{
			FaceCueBrain brain = _registeredBrain != null ? _registeredBrain : Character;
			if (brain != null) brain.NotifyRendererShapesChanged(_face);
		}




		internal void RegisterFace()
		{
			if (_faceMesh == null) return;
			FaceCueBrain brain = Character;
			if (brain == null) return;
			if (_registeredBrain != null && _registeredBrain != brain) _registeredBrain.UnregisterBlendshapeMesh(_faceMesh);
			brain.RegisterBlendshapeMesh(_faceMesh);
			_registeredBrain = brain;
		}



		internal static GameObject FindAvatarHost(GameObject character)
		{
			if (character == null) return null;
			var avatar = character.GetComponentInChildren<UMA.CharacterSystem.DynamicCharacterAvatar>(true);
			return avatar != null ? avatar.gameObject : null;
		}


		internal bool HasFace => _face != null && _faceMesh != null && _faceMesh.blendShapeCount > 0;



		private SkinnedMeshRenderer FindFaceChild()
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child.name != FaceObjectName || !child.TryGetComponent(out SkinnedMeshRenderer renderer)) continue;
				child.gameObject.hideFlags = HideFlags.DontSave;
				return renderer;
			}
			return null;
		}

		private void DestroyFace()
		{
			if (_registeredBrain != null && _faceMesh != null) _registeredBrain.UnregisterBlendshapeMesh(_faceMesh);
			_registeredBrain = null;
			GameObject go = _face != null ? _face.gameObject : null;
			_face = null;
			_channels = new Channel[0];
			_sent = new float[0];
			_builtFor = null;
			if (go != null)
			{
				if (Application.isPlaying) Destroy(go);
				else DestroyImmediate(go);
			}
			if (_faceMesh != null)
			{
				if (Application.isPlaying) Destroy(_faceMesh);
				else DestroyImmediate(_faceMesh);
				_faceMesh = null;
			}
		}

		private static bool IsFace(UMAExpressionDefinition definition)
		{
			const ExpressionRole face = ExpressionRole.Viseme | ExpressionRole.Emotion;
			return (definition.roles & face) != 0;
		}

		private static bool IsLid(UMAExpressionDefinition definition)
		{
			const ExpressionRole lids = ExpressionRole.BlinkLeft | ExpressionRole.BlinkRight;
			return (definition.roles & lids) != 0 && !IsFace(definition);
		}



		private const int PoseSamples = 8;

		private static bool IsPosed(UMAExpressionDefinition definition, float neutral, float end)
		{
			if (definition.dna == null || definition.dna.effects == null) return false;
			foreach (DNAEffect effect in definition.dna.effects)
			{
				if (effect == null || !effect.enabled) continue;
				if (effect is DNAEffect_BonePose pose && (pose.bonePose == null || pose.bonePose.poses == null || pose.bonePose.poses.Length == 0))
					continue;
				float rest = effect.GetMappedValue(neutral);
				for (int s = 1; s <= PoseSamples; s++)
				{
					float value = Mathf.Lerp(neutral, end, s / (float)PoseSamples);
					if (Mathf.Abs(effect.GetMappedValue(value) - rest) > 1e-4f) return true;
				}
			}
			return false;
		}
#endif

		/// <summary>
		/// The two shape names a two-way expression becomes: its primary pose and its inverse.
		/// </summary>
		/// <param name="id">The expression's id in the UMA expression group, for example <c>jawOpen_Close</c>.</param>
		/// <param name="primary">The primary pose's shape name, for example <c>jawOpen</c>.</param>
		/// <param name="inverse">The inverse pose's shape name, for example <c>jawClose</c>.</param>
		/// <remarks>
		/// An id written as a pose and its opposite, joined by an underscore, keeps the part before the underscore for the
		/// primary pose and swaps its last word for the part after it: <c>leftMouthSmile_Frown</c> gives
		/// <c>leftMouthSmile</c> and <c>leftMouthFrown</c>. Any other id keeps its name for the primary pose and adds
		/// <c>Inverse</c> for the other: <c>browsIn</c> gives <c>browsIn</c> and <c>browsInInverse</c>.
		/// </remarks>
		public static void SplitName(string id, out string primary, out string inverse)
		{
			int underscore = id.IndexOf('_');
			if (underscore > 0 && underscore < id.Length - 1)
			{
				string first = id.Substring(0, underscore);
				string second = id.Substring(underscore + 1);
				int lastWord = 0;
				for (int i = first.Length - 1; i > 0; i--)
				{
					if (char.IsUpper(first[i])) { lastWord = i; break; }
				}
				primary = first;
				inverse = lastWord > 0
					? first.Substring(0, lastWord) + char.ToUpperInvariant(second[0]) + second.Substring(1)
					: second;
				return;
			}
			primary = id;
			inverse = id + "Inverse";
		}


		private static int AddName(List<string> names, HashSet<string> taken, string name)
		{
			string unique = name;
			for (int n = 2; !taken.Add(unique); n++) unique = name + n;
			names.Add(unique);
			return names.Count - 1;
		}
	}
}
