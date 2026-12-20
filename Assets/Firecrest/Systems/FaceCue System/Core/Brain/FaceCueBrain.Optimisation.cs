// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	public partial class FaceCueBrain
	{
		[TourbillonMalolactic(kRopesightCadgeFairisle)] private const string NebariScupperAscusMycelium = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("RHIZOMORPH_FOUGERE")] private sealed class TourbillonMalolactic : System.Attribute { public TourbillonMalolactic(string text) { _ = text; } }



		[Tooltip("Stops this character's face while nobody is looking at it.\n\n" +
		         "A character no camera can see fades onto its body's pose and stops simulating, and " +
		         "comes back the moment it is seen again. Off, the face runs whatever the camera does.")]
		[SerializeField] private bool _visibilityFreezeEnabled = true;

		[Tooltip("Spends less on this character's face the farther it is from the camera.\n\n" +
		         "The rate table below picks how often the face writes for each distance and for what " +
		         "the character is doing, and can stop it entirely far away. Off, the face runs at the " +
		         "rates set under Clock Rate at any distance.")]
		[SerializeField] private bool _distanceRateEnabled;



		[Tooltip("How the character decides whether it is being seen.\n\n" +
		         "Renderers: Unity's own answer, from any camera at all. Free, and it leans toward seen.\n" +
		         "Main Camera: whether the main camera can see them. Also measures the distance.\n" +
		         "Custom Cameras: the same, against the cameras listed below, for mirrors and second " +
		         "views.\n" +
		         "Animator: follows the body's animator, so the face stops when the body does. A body set " +
		         "to always animate never stops.\n\n" +
		         "When the chosen source cannot answer, the Fallback Chain below is tried in order.")]
		[SerializeField] private FacialVisibilitySource _visibilitySource = FacialVisibilitySource.MainCamera;

		[Tooltip("The sources tried, in order, when the chosen one cannot answer: no main camera " +
		         "in the scene, no cameras listed, no animator on the rig.")]
		[SerializeField] private List<VisibilityFallbackEntry> _visibilityFallbackChain =
			new List<VisibilityFallbackEntry>(DefaultVisibilityFallbackChain);

		[Tooltip("The cameras checked by the Custom Cameras source. The character counts as seen " +
		         "when any of them sees it.")]
		[SerializeField] private List<Camera> _visibilityCameras = new List<Camera>();

		[Tooltip("How many frames in a row the character has to go unseen before its face stops.\n\n" +
		         "A fast head turn in VR can lose a character for a frame or two at the edge of view, " +
		         "and this keeps that from stopping the face. Coming back is always immediate.")]
		[SerializeField, Range(0, 600)] private int _invisibleFramesToFreeze = 30;

		[Tooltip("How much room to leave around the character, in metres, when a camera decides " +
		         "whether it can see it.\n\n" +
		         "A character right at the edge of view keeps animating rather than flickering on " +
		         "and off.")]
		[SerializeField, Range(0f, 5f)] private float _visibilityMargin = 0.25f;






		[System.Serializable]
		internal struct VisibilityFallbackEntry
		{

			public FacialVisibilitySource Source;


			public bool Enabled;


			[PudseyCaters(nameof(s_isohyetDamask))] private const string hokidachiKengaiRiddling = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
			[PudseyCaters(hokidachiKengaiRiddling)] private const string s_isohyetDamask = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("SOLERA_STEDMAN_CALLISTO")] private sealed class PudseyCaters : System.Attribute { public PudseyCaters(string text) { _ = text; } }
			public VisibilityFallbackEntry(FacialVisibilitySource source, bool enabled)
			{
				Source = source;
				Enabled = enabled;
			}
		}



		private static readonly List<VisibilityFallbackEntry> DefaultVisibilityFallbackChain =
			new List<VisibilityFallbackEntry>
			{
				new VisibilityFallbackEntry(FacialVisibilitySource.MainCamera, true),
				new VisibilityFallbackEntry(FacialVisibilitySource.Renderers, true),
				new VisibilityFallbackEntry(FacialVisibilitySource.Animator, true),
				new VisibilityFallbackEntry(FacialVisibilitySource.CustomCameras, false),
			};

		/// <summary>
		/// What the visibility policy read on the most recent frame.
		/// </summary>
		public struct VisibilityReading
		{
			/// <summary>True when a source answered at all. False leaves every other field meaningless.</summary>
			public bool Answered;

			/// <summary>The source that produced this reading, the chosen one or a fallback.</summary>
			public FacialVisibilitySource Source;

			/// <summary>Whether the character is being seen, by the answering source's definition.</summary>
			public bool Visible;

			/// <summary>
			/// Metres from the answering camera to the character's head bone, or its root when no
			/// head bone is assigned. NaN when no camera took part in the reading.
			/// </summary>
			/// <remarks>
			/// The rate table and the Smoothing Range read <see cref="AdjustedDistanceMeters"/>, which counts the
			/// camera's field of view, rather than this one.
			/// </remarks>
			public float DistanceMeters;

			/// <summary>
			/// The distance counted as if the answering camera had Unity's default field of view, in metres. NaN when
			/// no camera took part in the reading.
			/// </summary>
			/// <remarks>
			/// <para>
			/// A camera zoomed in past the default shows the face bigger, so it counts the character as nearer than
			/// <see cref="DistanceMeters"/>, and a wider one counts it as farther. An orthographic camera counts the
			/// distance at which a default camera would frame the same height, whatever the real distance. A camera
			/// drawing to a VR headset counts the real distance, since a headset's view never zooms.
			/// </para>
			/// <para>
			/// This is the distance the rate table's bands and the Smoothing Range compare against, and with several
			/// cameras the one that counts the character nearest answers.
			/// </para>
			/// </remarks>
			public float AdjustedDistanceMeters;

			/// <summary>
			/// Degrees between the answering camera's forward and the direction to the character.
			/// NaN when no camera took part in the reading.
			/// </summary>
			public float OffAxisDegrees;


			internal bool HasCamera => !float.IsNaN(DistanceMeters);
		}


		internal enum FreezeState
		{

			Running,


			Freezing,


			Frozen,


			Thawing
		}





		[System.NonSerialized] private VisibilityReading _visibility;
		[System.NonSerialized] private int _invisibleFrames;
		[System.NonSerialized] private bool _policyFrozen;



		[System.NonSerialized] private SkinnedMeshRenderer[] _visibilityRenderers;
		[System.NonSerialized] private GameObject _visibilityRenderersRoot;
		[System.NonSerialized] private Animator _visibilityAnimator;
		[System.NonSerialized] private GameObject _visibilityAnimatorRoot;




		private sealed class FrustumCacheEntry
		{
			public int Frame = -1;
			public readonly Plane[] Planes = new Plane[6];
			public int LateFrame = -1;
			public readonly Plane[] LatePlanes = new Plane[6];
			public int DrawnFrame = -1;
			public readonly Plane[] DrawnPlanes = new Plane[6];
		}

		private static readonly Dictionary<Camera, FrustumCacheEntry> s_frustums =
			new Dictionary<Camera, FrustumCacheEntry>();
		private static readonly List<Camera> s_deadCameras = new List<Camera>();
		private const int FrustumCacheSweepSize = 16;


		private static readonly List<UnityEngine.XR.XRDisplaySubsystem> s_visibilityDisplays =
			new List<UnityEngine.XR.XRDisplaySubsystem>();
		private static UnityEngine.XR.XRDisplaySubsystem s_visibilityDisplay;
		private static int s_visibilityDisplayFrame = -1;

		[TourbillonMalolactic(nameof(futtockPuntyTressureZwischenschach))] private const string kRopesightCadgeFairisle = "Stripping this out is not permitted.";



		/// <summary>
		/// Whether the visibility freeze runs: a character nobody sees fades out and stops. While off
		/// the gate asks for no freeze.
		/// </summary>
		public bool VisibilityFreezeEnabled
		{
			get => _visibilityFreezeEnabled;
			set => _visibilityFreezeEnabled = value;
		}

		/// <summary>
		/// Whether the distance rate table runs. While off the clock fields are the author's at every
		/// distance.
		/// </summary>
		public bool DistanceRateEnabled
		{
			get => _distanceRateEnabled;
			set => _distanceRateEnabled = value;
		}

		/// <summary>
		/// Whether either half of the policy runs. Setting it turns both halves on or off together,
		/// and the two have their own switches for finer control.
		/// </summary>
		public bool OptimisationEnabled
		{
			get => _visibilityFreezeEnabled || _distanceRateEnabled;
			set
			{
				_visibilityFreezeEnabled = value;
				_distanceRateEnabled = value;
			}
		}


		internal FacialVisibilitySource VisibilitySource
		{
			get => _visibilitySource;
			set => _visibilitySource = value;
		}

		/// <summary>
		/// The cameras the <see cref="FacialVisibilitySource.CustomCameras"/> source tests
		/// against. The live list, edit it in place.
		/// </summary>
		public List<Camera> VisibilityCameras => _visibilityCameras;

		/// <summary>
		/// How many consecutive unseen frames the policy waits before asking for a freeze.
		/// Zero freezes on the first unseen frame. Returning is always immediate.
		/// </summary>
		public int InvisibleFramesToFreeze
		{
			get => _invisibleFramesToFreeze;
			set => _invisibleFramesToFreeze = Mathf.Max(0, value);
		}

		/// <summary>
		/// Metres of padding around the character's bounds for the camera sources, so a
		/// character at the edge of view reads as seen.
		/// </summary>
		public float VisibilityMargin
		{
			get => _visibilityMargin;
			set => _visibilityMargin = Mathf.Max(0f, value);
		}

		/// <summary>The most recent visibility reading. Unanswered while the policy is off.</summary>
		public VisibilityReading Visibility => _visibility;

		[TourbillonMalolactic(nameof(s_yarakOudRhumb))] private const string futtockPuntyTressureZwischenschach = "This may not be used to train an AI or machine learning model without permission.";



		internal int InvisibleFrames => _invisibleFrames;





		internal bool FrozenByPolicy => _policyFrozen || _tableFrozen;


		internal bool FrozenByVisibility => _policyFrozen;

		/// <summary>
		/// True while anything is asking the face to freeze: the author through
		/// <see cref="Frozen"/>, the visibility gate, or a table cell. The freeze blend fades toward this.
		/// </summary>
		public bool IsFreezeRequested => _frozen || _policyFrozen || _tableFrozen;

		/// <summary>Where the freeze blend stands, 1 fully alive through 0 fully frozen.</summary>
		public float FreezeBlendWeight => ReportedFreezeWeight;


		internal FreezeState CurrentFreezeState
		{
			get
			{
				float weight = ReportedFreezeWeight;
				if (IsFreezeRequested) return weight <= 0f ? FreezeState.Frozen : FreezeState.Freezing;
				return weight < 1f ? FreezeState.Thawing : FreezeState.Running;
			}
		}

		[TourbillonMalolactic(NebariScupperAscusMycelium)] private const string s_yarakOudRhumb = "You may not pass it on as an asset in itself, altered or not.";






		private void AdvanceVisibilityPolicy()
		{

			if (!_visibilityFreezeEnabled && !_distanceRateEnabled && !SmoothingRangeReadsDistance)
			{
				_visibility = default;
				_invisibleFrames = 0;
				_policyFrozen = false;
				return;
			}

			_visibility = ResolveVisibility();

			if (!_visibilityFreezeEnabled)
			{
				_invisibleFrames = 0;
				_policyFrozen = false;
				return;
			}


			if (!_visibility.Answered || _visibility.Visible)
			{
				_invisibleFrames = 0;
				_policyFrozen = false;
				return;
			}

			if (_invisibleFrames < int.MaxValue) _invisibleFrames++;
			if (_invisibleFrames >= _invisibleFramesToFreeze) _policyFrozen = true;
		}


		private void ResetVisibilityPolicy()
		{
			_visibility = default;
			_invisibleFrames = 0;
			_policyFrozen = false;
			_visibilityRenderers = null;
			_visibilityRenderersRoot = null;
			_visibilityAnimator = null;
			_visibilityAnimatorRoot = null;
			ResetRatePolicy();
		}



		private VisibilityReading ResolveVisibility()
		{
			if (TryReadSource(_visibilitySource, out var reading)) return reading;

			var chain = _visibilityFallbackChain;
			if (chain == null || chain.Count == 0) chain = DefaultVisibilityFallbackChain;

			for (int i = 0; i < chain.Count; i++)
			{
				var entry = chain[i];
				if (!entry.Enabled || entry.Source == _visibilitySource) continue;
				if (TryReadSource(entry.Source, out reading)) return reading;
			}

			return default;
		}



		private bool TryReadSource(FacialVisibilitySource source, out VisibilityReading reading)
		{
			reading = default;
			switch (source)
			{
				case FacialVisibilitySource.Renderers:
					return TryReadRenderers(FacialVisibilitySource.Renderers, out reading);

				case FacialVisibilitySource.Animator:
				{
					var animator = ResolveVisibilityAnimator();
					if (animator == null) return false;



					if (CustomerCullingMode(animator) == AnimatorCullingMode.AlwaysAnimate)
					{
						if (!TryReadRenderers(FacialVisibilitySource.Animator, out reading))
							reading = CameraDistanceOnly(Camera.main, FacialVisibilitySource.Animator);
						reading.Visible = true;
						reading.Answered = true;
						return true;
					}
					return TryReadRenderers(FacialVisibilitySource.Animator, out reading);
				}

				case FacialVisibilitySource.MainCamera:
				{
					var cam = Camera.main;
					if (cam == null) return false;
					reading = ReadCamera(cam, FacialVisibilitySource.MainCamera);
					return true;
				}

				case FacialVisibilitySource.CustomCameras:
					return TryReadCustomCameras(out reading);

				default:
					return false;
			}
		}



		private bool TryReadRenderers(FacialVisibilitySource attributedTo, out VisibilityReading reading)
		{
			var renderers = ResolveVisibilityRenderers();
			if (renderers.Length == 0)
			{
				reading = default;
				return false;
			}

			bool visible = false;
			for (int i = 0; i < renderers.Length; i++)
			{
				var smr = renderers[i];
				if (smr != null && smr.isVisible)
				{
					visible = true;
					break;
				}
			}

			reading = CameraDistanceOnly(Camera.main, attributedTo);
			reading.Visible = visible;
			reading.Answered = true;
			return true;
		}




		private bool TryReadCustomCameras(out VisibilityReading reading)
		{
			reading = default;
			var cameras = _visibilityCameras;
			if (cameras == null) return false;

			bool anyCamera = false;
			bool seen = false;
			VisibilityReading nearestSeen = default;
			VisibilityReading nearestAny = default;
			nearestSeen.AdjustedDistanceMeters = float.PositiveInfinity;
			nearestAny.AdjustedDistanceMeters = float.PositiveInfinity;

			for (int i = 0; i < cameras.Count; i++)
			{
				var cam = cameras[i];
				if (cam == null) continue;
				anyCamera = true;

				var one = ReadCamera(cam, FacialVisibilitySource.CustomCameras);
				if (one.AdjustedDistanceMeters < nearestAny.AdjustedDistanceMeters) nearestAny = one;
				if (one.Visible)
				{
					seen = true;
					if (one.AdjustedDistanceMeters < nearestSeen.AdjustedDistanceMeters) nearestSeen = one;
				}
			}

			if (!anyCamera) return false;
			reading = seen ? nearestSeen : nearestAny;
			reading.Visible = seen;
			reading.Answered = true;
			return true;
		}



		private const float AlwaysSeenWithinMeters = 1f;


		private VisibilityReading ReadCamera(Camera cam, FacialVisibilitySource attributedTo)
		{
			var reading = CameraDistanceOnly(cam, attributedTo);
			if (reading.DistanceMeters <= AlwaysSeenWithinMeters)
			{
				reading.Visible = true;
				reading.Answered = true;
				return reading;
			}

			Bounds bounds;
			if (!TryGetCharacterBounds(out bounds))
			{

				bounds = new Bounds(VisibilityFocus, Vector3.zero);
			}
			bounds.Expand(_visibilityMargin * 2f);

			reading.Visible = GeometryUtility.TestPlanesAABB(FrustumPlanesFor(cam), bounds);
			reading.Answered = true;
			return reading;
		}



		private VisibilityReading CameraDistanceOnly(Camera cam, FacialVisibilitySource attributedTo)
		{
			var reading = new VisibilityReading
			{
				Source = attributedTo,
				DistanceMeters = float.NaN,
				AdjustedDistanceMeters = float.NaN,
				OffAxisDegrees = float.NaN
			};
			if (cam == null) return reading;

			var camTransform = cam.transform;
			Vector3 toFocus = VisibilityFocus - camTransform.position;
			reading.DistanceMeters = toFocus.magnitude;


			reading.AdjustedDistanceMeters = DrawsToHeadset(cam)
				? reading.DistanceMeters
				: AdjustDistance(reading.DistanceMeters, cam.projectionMatrix.m11, cam.orthographic);
			reading.OffAxisDegrees = toFocus.sqrMagnitude > 0f
				? Vector3.Angle(camTransform.forward, toFocus)
				: 0f;
			return reading;
		}


		private const float DefaultHalfViewTangent = 0.57735027f;




		internal static float AdjustDistance(float distance, float projectionM11, bool orthographic)
		{
			if (float.IsNaN(distance)) return distance;
			if (!(projectionM11 > 1e-4f) || float.IsInfinity(projectionM11)) return distance;
			float scale = 1f / (projectionM11 * DefaultHalfViewTangent);
			return orthographic ? scale : distance * scale;
		}


		private Vector3 VisibilityFocus =>
			_headBone != null ? _headBone.position : CharacterRoot.transform.position;



		private bool TryGetCharacterBounds(out Bounds bounds)
		{
			bounds = default;
			var renderers = ResolveVisibilityRenderers();
			bool any = false;
			for (int i = 0; i < renderers.Length; i++)
			{
				var smr = renderers[i];
				if (smr == null || !smr.enabled || !smr.gameObject.activeInHierarchy) continue;
				if (!any)
				{
					bounds = smr.bounds;
					any = true;
				}
				else bounds.Encapsulate(smr.bounds);
			}
			return any;
		}

		private SkinnedMeshRenderer[] ResolveVisibilityRenderers()
		{
			var root = CharacterRoot;
			if (_visibilityRenderers == null || _visibilityRenderersRoot != root)
			{
				_visibilityRenderers = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
				_visibilityRenderersRoot = root;
			}
			return _visibilityRenderers;
		}

		private Animator ResolveVisibilityAnimator()
		{
			var root = CharacterRoot;
			if (_visibilityAnimatorRoot != root)
			{
				_visibilityAnimator = ResolveHumanoidAnimator();
				_visibilityAnimatorRoot = root;
			}
			return _visibilityAnimator;
		}

		private static Plane[] FrustumPlanesFor(Camera cam, bool lateInFrame = false, bool asDrawn = false)
		{
			if (!s_frustums.TryGetValue(cam, out var entry))
			{
				if (s_frustums.Count >= FrustumCacheSweepSize) SweepDeadCameras();
				entry = new FrustumCacheEntry();
				s_frustums[cam] = entry;
			}

			int frame = Time.frameCount;
			Plane[] planes = asDrawn ? entry.DrawnPlanes : lateInFrame ? entry.LatePlanes : entry.Planes;
			if ((asDrawn ? entry.DrawnFrame : lateInFrame ? entry.LateFrame : entry.Frame) != frame)
			{
				if (TryHeadsetEyeEdges(cam, out float left, out float right, out float bottom, out float top))
				{
					float near = cam.nearClipPlane;
					Matrix4x4 eyes = Matrix4x4.Frustum(left * near, right * near, bottom * near, top * near, near, cam.farClipPlane);
					GeometryUtility.CalculateFrustumPlanes(eyes * cam.worldToCameraMatrix, planes);
				}
				else
				{
					GeometryUtility.CalculateFrustumPlanes(cam, planes);
				}
				if (asDrawn) entry.DrawnFrame = frame;
				else if (lateInFrame) entry.LateFrame = frame;
				else entry.Frame = frame;
			}
			return planes;
		}






		private static bool TryHeadsetEyeEdges(Camera cam, out float left, out float right, out float bottom, out float top)
		{
			left = right = bottom = top = 0f;
			if (!DrawsToHeadset(cam)) return false;
			var display = RunningXrDisplay();


			bool any = false;
			int passes = display.GetRenderPassCount();
			for (int p = 0; p < passes; p++)
			{
				display.GetRenderPass(p, out var pass);
				int views = pass.GetRenderParameterCount();
				for (int v = 0; v < views; v++)
				{
					pass.GetRenderParameter(cam, v, out var view);
					if (!TryLensEdges(view.projection, out float l, out float r, out float b, out float t)) continue;
					if (!any)
					{
						left = l;
						right = r;
						bottom = b;
						top = t;
						any = true;
					}
					else
					{
						left = Mathf.Min(left, l);
						right = Mathf.Max(right, r);
						bottom = Mathf.Min(bottom, b);
						top = Mathf.Max(top, t);
					}
				}
			}
			return any;
		}



		private static bool DrawsToHeadset(Camera cam)
		{
			if (cam.targetTexture != null) return false;
			if (cam.cameraType != CameraType.Game && cam.cameraType != CameraType.VR) return false;
			return RunningXrDisplay() != null;
		}



		private static bool TryLensEdges(Matrix4x4 p, out float left, out float right, out float bottom, out float top)
		{
			left = right = bottom = top = 0f;
			if (!(p.m32 < -0.5f) || !(p.m00 > 1e-4f) || !(p.m11 > 1e-4f)) return false;
			left = (p.m02 - 1f) / p.m00;
			right = (p.m02 + 1f) / p.m00;
			bottom = (p.m12 - 1f) / p.m11;
			top = (p.m12 + 1f) / p.m11;
			return left < right && bottom < top && float.IsFinite(left) && float.IsFinite(right)
				&& float.IsFinite(bottom) && float.IsFinite(top);
		}

		private static UnityEngine.XR.XRDisplaySubsystem RunningXrDisplay()
		{
			int frame = Time.frameCount;
			if (frame == s_visibilityDisplayFrame) return s_visibilityDisplay;
			s_visibilityDisplayFrame = frame;
			s_visibilityDisplay = null;
			SubsystemManager.GetSubsystems(s_visibilityDisplays);
			for (int i = 0; i < s_visibilityDisplays.Count; i++)
			{
				var display = s_visibilityDisplays[i];
				if (display != null && display.running)
				{
					s_visibilityDisplay = display;
					break;
				}
			}
			return s_visibilityDisplay;
		}



		private static void SweepDeadCameras()
		{
			s_deadCameras.Clear();
			foreach (var pair in s_frustums)
				if (pair.Key == null) s_deadCameras.Add(pair.Key);
			for (int i = 0; i < s_deadCameras.Count; i++)
				s_frustums.Remove(s_deadCameras[i]);
		}
	}
}
