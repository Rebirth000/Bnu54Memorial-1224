// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// Works out how much light reaches a character by rendering what its
// eyes see into a tiny texture and reading the brightness back. Whatever
// ends up in that image is what the character is looking at, so lit
// walls, emissive surfaces, fog and the sky all arrive without any of
// them being modelled.
//
// The lights themselves are the one thing the image cannot hold. A Unity
// light has no visible shape, so a lamp aimed at the face lights the face
// and the camera at the eyes never sees it. Their direct light is added
// on top, worked out the same way AnalyticLightSource does it.
//
// Its sibling AnalyticLightSource answers the same question by modelling
// the scene instead. Both satisfy ILightSource, so a character can be
// swapped from one to the other without anything downstream noticing.
// Measured is for characters worth the frame time, analytic is for the
// rest.
//
// Common reasons to fork or replace this script in a real project:
//   - Share one measurement between characters standing together. The
//     cost here is per character, and a crowd in one room is one room.
//   - Render fewer things. The layer mask below is blunt, and a project
//     usually knows which objects can meaningfully light a face.
//   - Take the brightest direction out of the image as well as the
//     average, which is what a look-away or shield-the-eyes behaviour
//     would want.
//
// This does not scale to a crowd. One camera render per character per
// sample is a real cost, and the scheduler below deliberately allows
// only one character to render per frame.
//
// =====================================================================

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Firecrest.Systems.FaceCue.Integrations.Lighting
{
	/// <summary>
	/// Measured implementation of <see cref="ILightSource"/>. Renders the character's view into a
	/// small render texture a few times a second and reports the average brightness of what it sees.
	/// </summary>
	/// <remarks>
	/// This is example code. See the file header for the trade-offs and the reasons a shipping game
	/// might want to replace it. Its regular readings run in play mode only, since it builds its camera
	/// at runtime. <see cref="MeasureNow"/> also works in edit mode, for calibrating.
	/// <para>
	/// A reading is a handful of frames behind the moment it was taken: one while the pipeline draws
	/// the camera, then one to three more while the readback comes back off the GPU. That is
	/// invisible here for the same reason the low sample rate is. The character's own response takes
	/// a fraction of a second and its adaptation takes tens of seconds, so a few frames of latency
	/// lands far inside the noise.
	/// </para>
	/// <para>
	/// Pixels are weighted by how much of the view each one covers rather than averaged flat. A
	/// perspective image spreads its edges over more of the world than its centre, so a flat average
	/// over a wide field would over-report whatever sits at the edges.
	/// </para>
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Measured Light Source (Example)")]
	[DisallowMultipleComponent]
	public class MeasuredLightSource : MonoBehaviour, ILightSource
	{
		// =====================================================================
		// Where to look from
		// =====================================================================

		[Tooltip("Somewhere to render the view from other than the character's eyes.\n\n" +
		         "Leave it empty to render from the eyes, facing wherever the character is looking, " +
		         "which suits almost every character. Assign a transform only to render from a " +
		         "point you have placed and aimed yourself.\n\n" +
		         "Which way it faces is what the character is treated as looking at.")]
		[SerializeField] private Transform _eye;

		[Tooltip("How wide a view is taken in, in degrees.\n\n" +
		         "Wider counts more of the surroundings and reacts less to exactly where the " +
		         "character looks. Narrower makes the character respond sharply to whatever it " +
		         "turns toward.")]
		[SerializeField, Range(20f, 170f)] private float _fieldOfView = 120f;

		[Tooltip("How far the view reaches. Anything beyond this reads as sky.")]
		[SerializeField, Min(1f)] private float _viewDistance = 500f;

		[Tooltip("What the character can see. Leave out anything that should not light a face, and " +
		         "leave out the character's own layer so it does not measure its own nose.")]
		[SerializeField] private LayerMask _visibleLayers = ~0;

		// =====================================================================
		// Cost
		// =====================================================================

		[Tooltip("How many times a second the view is rendered.\n\n" +
		         "Low on purpose. This is the expensive part of the component, and the character " +
		         "takes a fraction of a second to react and tens of seconds to adjust, so " +
		         "measuring more often costs frame time and changes nothing anyone can see.")]
		[SerializeField, Range(0.5f, 30f)] private float _sampleRateHz = 4f;

		[Tooltip("How many pixels across the view is rendered at.\n\n" +
		         "Small is the point. A single average is being taken, so resolution buys almost " +
		         "nothing beyond making sure a small bright thing is not missed entirely.")]
		[SerializeField, Range(4, 64)] private int _resolution = 16;

		// =====================================================================
		// Calibration
		// =====================================================================

		[Tooltip("Turns this project's light into real brightness, in candela per square metre. This " +
		         "is the Standard calibration.\n\n" +
		         "Set it with Calibrate Here rather than by hand: stand the character somewhere " +
		         "ordinary, pick Standard, and this is worked out from the reading. The character's " +
		         "resting pupil follows real brightness, so a scale far off leaves it resting too " +
		         "narrow or too wide everywhere.")]
		[SerializeField, Min(0f)] private float _calibration = DefaultCalibration;

		// the readings calibrated as Moonlight, Direct Sun and A Light Into The Eyes, before any scale,
		// 0 while not set. shown as the calibration rows rather than as numbers
		[SerializeField, Min(0f)] private float _moonlightReading;
		[SerializeField, Min(0f)] private float _directSunReading;
		[SerializeField, Min(0f)] private float _lightIntoTheEyesReading;

		// =====================================================================
		// Direct light
		// =====================================================================

		[Tooltip("Whether the direct light of the scene's realtime lights is added to what the view " +
		         "sees.\n\n" +
		         "A light has no visible shape of its own, so the view sees what a lamp lights but " +
		         "never the lamp. Without this, a torch shone into the character's face does nothing. " +
		         "Turn it off only if every light in the scene has a glowing shape the view can see, " +
		         "or those lights are counted twice.")]
		[SerializeField] private bool _includeRealtimeLights = true;

		[Tooltip("The most lights considered at once, nearest first.\n\n" +
		         "A cap rather than a budget: distant lights contribute almost nothing, so cutting " +
		         "the tail is close to free.")]
		[SerializeField, Range(1, 32)] private int _maxLights = 8;

		[Tooltip("How often the list of nearby lights is gathered again.\n\n" +
		         "Finding lights by searching the scene is costly and the first thing worth " +
		         "replacing. A real project should hand its lights over instead of having them " +
		         "looked for.")]
		[SerializeField, Range(0.1f, 30f)] private float _lightSearchInterval = 2f;

		[Tooltip("Only lights on these layers have their direct light added.\n\n" +
		         "Leave a layer out to keep its lights away from the character's eyes, such as " +
		         "lights that only dress the shot. What those lights shine on can still be seen.")]
		[SerializeField] private LayerMask _lightLayers = ~0;

		[Tooltip("Lights whose direct light is never added, whatever their layer.")]
		[SerializeField] private List<Light> _ignoredLights = new List<Light>();

		[Tooltip("Whether a light is checked for anything standing between it and the character.\n\n" +
		         "Without this a torch shines through walls. A light is only blocked where it would cast " +
		         "a shadow, so one with shadows off, or one that does not light what stands in the way, " +
		         "always gets through. One light is checked per measurement rather than all of them, so " +
		         "the cost stays flat however many are nearby.")]
		[SerializeField] private bool _checkOcclusion = true;

		[Tooltip("What counts as blocking light. Leave out anything a character could stand behind " +
		         "and still be lit, such as glass or foliage.")]
		[SerializeField] private LayerMask _occluders = ~0;

		// =====================================================================
		// Active toggle
		// =====================================================================

		[Tooltip("When on, this source reports light to the character. Turn it off to leave the " +
		         "character's light response idle and stop the rendering cost with it.")]
		[SerializeField] private bool _active = true;

		private static readonly Vector3 LuminanceWeights = new Vector3(0.2126f, 0.7152f, 0.0722f);

		private const float NearClip = 0.05f;

		// one character renders per frame, whoever asks first. without this a crowd all come due
		// on the same frame and spike together, which is the worst possible shape for a cost that
		// was supposed to be spread out
		private static int _claimedFrame = -1;

		// Unity can skip the domain reload when play mode starts (Enter Play Mode Options), and static values then
		// carry over from the last play. This puts the claim back, so each play starts with no frame claimed.
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetClaimedFrame()
		{
			_claimedFrame = -1;
		}

		private readonly RealtimeLightSampler _realtime = new RealtimeLightSampler();

		private EyesDriver _characterEyes;
		private Camera _camera;
		private RenderTexture _target;
		private Texture2D _readbackScratch;
		private float[] _pixelWeights;
		private int _weightsResolution;
		private float _weightsFieldOfView;

		private float _luminance;
		private float _rawReading;
		private float _directLight;
		private bool _sampled;
		private bool _rendering;
		private bool _readbackPending;
		private System.Action<AsyncGPUReadbackRequest> _onReadbackComplete;
		private float _nextSampleTime;

		// =====================================================================
		// ILightSource
		// =====================================================================

		/// <inheritdoc />
		/// <remarks>
		/// False until the first reading has come back, so a character does not adapt to a view
		/// that has not been rendered yet.
		/// </remarks>
		public bool HasSceneLuminance => _active && isActiveAndEnabled && _sampled;

		/// <inheritdoc />
		public float SceneLuminance => _luminance;

		// =====================================================================
		// Public API
		// =====================================================================

		/// <summary>
		/// An optional transform to render the view from instead of the character's eyes.
		/// </summary>
		/// <value>
		/// The assigned transform, rendered from its position and rotation. Null while this component
		/// renders from the character's eyes.
		/// </value>
		public Transform Eye
		{
			get => _eye;
			set => _eye = value;
		}

		/// <summary>True while this component renders from the character's eyes rather than from <see cref="Eye"/>.</summary>
		public bool EyeIsAutoResolved => _eye == null;

		/// <summary>The character's eyes component, or null when none was found on or around this object.</summary>
		public EyesDriver CharacterEyes
		{
			get
			{
				if (_characterEyes == null) _characterEyes = FindCharacterEyes();
				return _characterEyes;
			}
		}

		/// <summary>
		/// The point this component renders from and the direction it faces, in world space.
		/// </summary>
		/// <param name="position">Where the view is rendered from.</param>
		/// <param name="direction">A unit vector, the way the view faces.</param>
		/// <remarks>
		/// With no <see cref="Eye"/> assigned this is the character's own light-sensing point, read from
		/// <see cref="EyesDriver.GetLightSensingPose"/>: just in front of the eyes, facing where the
		/// character is looking. Without an eyes component it falls back to this object.
		/// </remarks>
		public void GetSensingPose(out Vector3 position, out Vector3 direction)
		{
			if (_eye != null)
			{
				position = _eye.position;
				direction = _eye.forward;
				return;
			}

			EyesDriver eyes = CharacterEyes;
			if (eyes != null)
			{
				eyes.GetLightSensingPose(out position, out direction);
				return;
			}

			position = transform.position;
			direction = transform.forward;
		}

		// which way is up for the view, so the image is not rolled
		private Vector3 SensingUp()
		{
			if (_eye != null) return _eye.up;

			EyesDriver eyes = CharacterEyes;
			return eyes != null ? eyes.LightSensingUp : Vector3.up;
		}

		// the brain's own answer first, so this component can sit anywhere on the character
		private EyesDriver FindCharacterEyes()
		{
			FaceCueBrain brain = GetComponentInParent<FaceCueBrain>();
			if (brain == null) brain = GetComponentInChildren<FaceCueBrain>(true);
			if (brain != null && brain.Eyes != null) return brain.Eyes;

			EyesDriver eyes = GetComponentInParent<EyesDriver>();
			return eyes != null ? eyes : GetComponentInChildren<EyesDriver>(true);
		}

		/// <summary>Multiplier turning rendered brightness into candela per square metre.</summary>
		public float Calibration
		{
			get => _calibration;
			set => _calibration = Mathf.Max(0f, value);
		}

		/// <summary>
		/// The last reading before calibration is applied: what the view saw plus the direct light of
		/// the realtime lights, in this project's own light units.
		/// </summary>
		/// <value>0 until the first reading has come back.</value>
		public float RawReading => _rawReading;

		/// <summary>The reading calibrated as Moonlight, or 0 while that point is not set.</summary>
		public float MoonlightReading => _moonlightReading;

		/// <summary>The reading calibrated as Direct Sun, or 0 while that point is not set.</summary>
		public float DirectSunReading => _directSunReading;

		/// <summary>The reading calibrated as A Light Into The Eyes, or 0 while that point is not set.</summary>
		public float LightIntoTheEyesReading => _lightIntoTheEyesReading;

		/// <summary>Whether the current reading can be taken as a calibration point.</summary>
		/// <param name="point">The point to calibrate.</param>
		/// <returns><see cref="LightCalibrationProblem.None"/> when <see cref="Calibrate"/> would succeed.</returns>
		public LightCalibrationProblem CheckCalibration(LightCalibrationPoint point)
		{
			if (!_sampled) return LightCalibrationProblem.NoReading;
			return LightCalibrationCurve.Check(point, _rawReading, _calibration, _moonlightReading, _directSunReading,
				_lightIntoTheEyesReading);
		}

		/// <summary>Takes the current reading as a calibration point.</summary>
		/// <param name="point">What this spot should read as.</param>
		/// <returns>
		/// True when the point was set. False when <see cref="CheckCalibration"/> reports a problem,
		/// in which case nothing changes.
		/// </returns>
		/// <remarks>
		/// Stand the character somewhere whose light you can name, measure with <see cref="MeasureNow"/>,
		/// then call this. Standard sets the scale. Moonlight and Direct Sun set what the darkest and
		/// brightest scenes mean, and must stay darker and brighter than Standard.
		/// <see cref="SceneLuminance"/> takes the new calibration at once.
		/// </remarks>
		/// <example>
		/// <code>
		/// if (source.MeasureNow())
		///     source.Calibrate(LightCalibrationPoint.Standard);
		/// </code>
		/// </example>
		public bool Calibrate(LightCalibrationPoint point)
		{
			if (CheckCalibration(point) != LightCalibrationProblem.None) return false;

			switch (point)
			{
				case LightCalibrationPoint.Moonlight: _moonlightReading = _rawReading; break;
				case LightCalibrationPoint.DirectSun: _directSunReading = _rawReading; break;
				case LightCalibrationPoint.LightIntoTheEyes: _lightIntoTheEyesReading = _rawReading; break;
				default: _calibration = LightLevels.Standard / _rawReading; break;
			}

			_luminance = CalibratedReading();
			return true;
		}

		/// <summary>Removes a calibration point.</summary>
		/// <param name="point">
		/// The point to remove. Moonlight and Direct Sun go back to following Standard, A Light Into The
		/// Eyes goes back to following Direct Sun, and Standard goes back to <see cref="DefaultCalibration"/>.
		/// </param>
		public void ClearCalibration(LightCalibrationPoint point)
		{
			switch (point)
			{
				case LightCalibrationPoint.Moonlight: _moonlightReading = 0f; break;
				case LightCalibrationPoint.DirectSun: _directSunReading = 0f; break;
				case LightCalibrationPoint.LightIntoTheEyes: _lightIntoTheEyesReading = 0f; break;
				default: _calibration = DefaultCalibration; break;
			}

			_luminance = CalibratedReading();
		}

		/// <summary>The scale a new component starts with.</summary>
		/// <remarks>
		/// Reads a raw 1.5 as Standard, which suits a scene lit with ordinary light intensities. With
		/// Moonlight and Direct Sun left to follow it, a raw 0.6 reads as Moonlight and 4.2 as Direct Sun.
		/// </remarks>
		public const float DefaultCalibration = 100f;

		private float CalibratedReading()
			=> LightCalibrationCurve.Apply(_rawReading, _calibration, _moonlightReading, _directSunReading,
				_lightIntoTheEyesReading);

		/// <summary>Whether this component reports itself as an active light source.</summary>
		public bool Active
		{
			get => _active;
			set => _active = value;
		}

		/// <summary>The camera this component renders through, or null before it is built.</summary>
		/// <remarks>
		/// Exposed so a project can adjust anything this component does not surface, such as
		/// switching off shadows on the measuring camera or excluding it from a render feature.
		/// </remarks>
		public Camera MeasuringCamera => _camera;

		/// <summary>How many realtime lights are currently being considered for direct light.</summary>
		public int TrackedLightCount => _realtime.TrackedLightCount;

		/// <summary>
		/// Replaces the lights whose direct light this component adds, and stops it searching for its own.
		/// </summary>
		/// <param name="lights">
		/// The lights to consider. Null or empty clears the list and leaves only what the view sees.
		/// </param>
		/// <remarks>
		/// The recommended way to drive this in a real project. Searching the scene does not scale,
		/// and a game usually knows which lights matter to a character already.
		/// </remarks>
		/// <example>
		/// <code>
		/// source.SetLights(room.Lights);
		/// </code>
		/// </example>
		public void SetLights(IEnumerable<Light> lights) => _realtime.SetLights(lights);

		/// <summary>
		/// Whether this component searches the scene for lights. <see cref="SetLights"/> turns it off.
		/// </summary>
		public bool LightSearchEnabled
		{
			get => _realtime.SearchEnabled;
			set => _realtime.SearchEnabled = value;
		}

		private float SampleInterval => 1f / Mathf.Max(0.5f, _sampleRateHz);

		private void OnEnable()
		{
			_sampled = false;
			_directLight = 0f;
			_rendering = false;
			_readbackPending = false;
			_nextSampleTime = 0f;
		}

		private void OnDisable()
		{
			ReleaseResources();
		}

		private void Update()
		{
			if (!_active || !Application.isPlaying) return;
			if (_readbackPending) return;

			// the frame after the camera was switched on, its image is sitting in the target and
			// the camera's work is done
			if (_rendering)
			{
				_rendering = false;
				if (_camera != null) _camera.enabled = false;
				RequestReadback();
				return;
			}

			if (Time.time < _nextSampleTime) return;

			// keeps its turn rather than losing the slot, so a character that keeps missing out
			// still measures as soon as a frame is free instead of skipping the sample entirely
			if (!TryClaimFrame()) return;

			_nextSampleTime = Time.time + SampleInterval;
			BeginRender();
		}

		private static bool TryClaimFrame()
		{
			if (_claimedFrame == Time.frameCount) return false;
			_claimedFrame = Time.frameCount;
			return true;
		}

		// =====================================================================
		// Rendering
		// =====================================================================

		// Switches the camera on for a single frame and lets whichever render pipeline is installed
		// draw it as part of its normal work.
		//
		// Deliberately not Camera.Render(). That call does nothing under a scriptable render
		// pipeline, so on URP or HDRP the target would stay black and every character would decide
		// it was standing in the dark. Enabling the camera for one frame is the only way to render
		// on demand that works in every pipeline without referencing any of them, and it costs one
		// extra frame of latency that nothing here can feel.
		private void BeginRender()
		{
			PrepareView();

			_camera.enabled = true;
			_rendering = true;
		}

		// the camera placed and set up for one reading, and the direct light taken with the same pose
		// so the two halves describe the same moment
		private void PrepareView()
		{
			EnsureResources();

			GetSensingPose(out Vector3 position, out Vector3 direction);
			_camera.transform.SetPositionAndRotation(position,
				Quaternion.LookRotation(direction, SensingUp()));
			_camera.fieldOfView = _fieldOfView;
			_camera.farClipPlane = _viewDistance;
			_camera.cullingMask = _visibleLayers;

			_directLight = SampleDirectLight(position, direction);
		}

		/// <summary>
		/// Takes a reading immediately, in edit mode or play mode, outside the sampling schedule.
		/// </summary>
		/// <returns>
		/// True when a reading was taken. False when the render pipeline cannot render the view on
		/// request, which leaves the last reading as it was.
		/// </returns>
		/// <remarks>
		/// Renders and reads the view back in the same call, so it stalls for a moment, which is fine
		/// for calibrating and too slow to call every frame. Outside play mode the camera it renders
		/// through is released straight afterwards. Rendering on request needs Unity 2022.2 or later,
		/// so on an earlier version it always returns false.
		/// </remarks>
		public bool MeasureNow()
		{
			PrepareView();

			// the render pipeline's own way to render one camera on request. Camera.Render() does
			// nothing under a scriptable pipeline, and this works outside play mode, where the
			// switch-the-camera-on route has no frame to render in. Unity added it in 2022.2,
			// so an older editor gets no reading here
#if UNITY_2022_2_OR_NEWER
			var request = new RenderPipeline.StandardRequest { destination = _target };
			bool supported = RenderPipeline.SupportsRenderRequest(_camera, request);
			if (supported)
			{
				RenderPipeline.SubmitRenderRequest(_camera, request);
				ReadBackImmediately();
			}
#else
			bool supported = false;
#endif

			if (!Application.isPlaying) ReleaseResources();
			return supported;
		}

		// Taken with the same pose as the render so the two halves describe the same moment. In the
		// same units as the image, a white surface lit by the light, so the two add before calibration.
		//
		// Counted by the cosine of the angle it arrives at, the way light falls on the front of the
		// eye, across the whole half in front rather than cut at the view's edge. A cut there would
		// make a lamp just outside the view drop out in one step as the character glances past it.
		private float SampleDirectLight(Vector3 position, Vector3 direction)
		{
			if (!_includeRealtimeLights) return 0f;

			// handed over each time rather than once, so an edit to either shows at the next sample
			_realtime.LightLayers = _lightLayers;
			_realtime.IgnoredLights = _ignoredLights;
			_realtime.Refresh(position, _maxLights, _lightSearchInterval, _checkOcclusion, _occluders);
			return _realtime.Sample(position, direction, 1f, 90f);
		}

		private void RequestReadback()
		{
			if (_target == null) return;

			if (SystemInfo.supportsAsyncGPUReadback)
			{
				// the callback is made once and reused. passing OnReadbackComplete straight in would
				// build a new delegate on every request
				if (_onReadbackComplete == null) _onReadbackComplete = OnReadbackComplete;

				_readbackPending = true;
				AsyncGPUReadback.Request(_target, 0, TextureFormat.RGBAFloat, _onReadbackComplete);
				return;
			}

			ReadBackImmediately();
		}

		private void OnReadbackComplete(AsyncGPUReadbackRequest request)
		{
			_readbackPending = false;

			// the component can be torn down between the request and its answer, and the callback
			// still fires. reading the buffer after that is the one way this crashes rather than
			// misbehaves
			if (this == null || _target == null) return;
			if (request.hasError) return;

			Accept(WeightedLuminance(request.GetData<Color>()));
		}

		// Fallback for platforms without async readback. Stalls the pipeline, which is why it is
		// not the main path, but a handful of pixels is a small stall and a wrong reading is worse.
		private void ReadBackImmediately()
		{
			// one texture reused for every reading. ReleaseTarget drops it with the render texture, so a
			// resolution change remakes both
			if (_readbackScratch == null)
				_readbackScratch = new Texture2D(_resolution, _resolution, TextureFormat.RGBAFloat, false, true);

			RenderTexture previous = RenderTexture.active;
			RenderTexture.active = _target;

			// ReadPixels fills the texture's CPU copy, which is all the reading needs, so no Apply
			_readbackScratch.ReadPixels(new Rect(0f, 0f, _resolution, _resolution), 0, 0, false);

			RenderTexture.active = previous;

			Accept(WeightedLuminance(_readbackScratch.GetRawTextureData<Color>()));
		}

		private void Accept(float viewLuminance)
		{
			_rawReading = Mathf.Max(0f, viewLuminance + _directLight);
			_luminance = CalibratedReading();
			_sampled = true;
		}

		private float WeightedLuminance(Unity.Collections.NativeArray<Color> pixels)
		{
			EnsurePixelWeights();

			int count = Mathf.Min(pixels.Length, _pixelWeights.Length);
			if (count == 0) return 0f;

			float total = 0f;
			float weight = 0f;

			for (int i = 0; i < count; i++)
			{
				Color pixel = pixels[i];

				// a NaN from a broken shader would poison the character's adapted reference for
				// good, so it is dropped here rather than allowed downstream
				if (float.IsNaN(pixel.r) || float.IsNaN(pixel.g) || float.IsNaN(pixel.b)) continue;

				float w = _pixelWeights[i];
				total += Luminance(pixel) * w;
				weight += w;
			}

			return weight > 0f ? total / weight : 0f;
		}

		// =====================================================================
		// Resources
		// =====================================================================

		private void EnsureResources()
		{
			if (_target == null || _target.width != _resolution)
			{
				ReleaseTarget();

				// half-float rather than the default: a sunlit sky runs well past white, and
				// clamping it at 1 would throw away the entire top of the range this feature
				// exists to respond to
				_target = new RenderTexture(_resolution, _resolution, 16, RenderTextureFormat.ARGBHalf)
				{
					name = "FaceCue Measured Light",
					antiAliasing = 1,
					filterMode = FilterMode.Point,
					useMipMap = false,
				};
				_target.Create();

				if (_camera != null) _camera.targetTexture = _target;
			}

			if (_camera != null) return;

			var host = new GameObject("FaceCue Light Probe Camera")
			{
				hideFlags = HideFlags.HideAndDontSave,
			};

			_camera = host.AddComponent<Camera>();
			_camera.enabled = false;
			_camera.clearFlags = CameraClearFlags.Skybox;
			_camera.nearClipPlane = NearClip;
			_camera.allowHDR = true;
			_camera.allowMSAA = false;
			_camera.useOcclusionCulling = true;
			_camera.targetTexture = _target;
		}

		// Weight per pixel by the solid angle it covers. A perspective image stretches toward its
		// edges, so an edge pixel stands for more of the world than a centre one, and a flat
		// average over a wide field would report the edges as if they were the whole view.
		private void EnsurePixelWeights()
		{
			if (_pixelWeights != null
				&& _weightsResolution == _resolution
				&& Mathf.Approximately(_weightsFieldOfView, _fieldOfView))
				return;

			_pixelWeights = new float[_resolution * _resolution];
			_weightsResolution = _resolution;
			_weightsFieldOfView = _fieldOfView;

			float halfExtent = Mathf.Tan(_fieldOfView * 0.5f * Mathf.Deg2Rad);

			for (int y = 0; y < _resolution; y++)
			{
				float ndcY = (y + 0.5f) / _resolution * 2f - 1f;

				for (int x = 0; x < _resolution; x++)
				{
					float ndcX = (x + 0.5f) / _resolution * 2f - 1f;

					// direction through this pixel, then cos of its angle off the axis. the solid
					// angle a pixel covers falls off as the cube of that cosine
					var ray = new Vector3(ndcX * halfExtent, ndcY * halfExtent, 1f);
					float cos = 1f / ray.magnitude;

					_pixelWeights[y * _resolution + x] = cos * cos * cos;
				}
			}
		}

		private void ReleaseResources()
		{
			if (_camera != null)
			{
				DestroyResource(_camera.gameObject);
				_camera = null;
			}

			ReleaseTarget();
		}

		private void ReleaseTarget()
		{
			if (_readbackScratch != null)
			{
				DestroyResource(_readbackScratch);
				_readbackScratch = null;
			}

			if (_target == null) return;

			_target.Release();
			DestroyResource(_target);
			_target = null;
		}

		// Destroy only runs in play mode, and MeasureNow builds these outside it too
		private static void DestroyResource(Object resource)
		{
			if (Application.isPlaying) Destroy(resource);
			else DestroyImmediate(resource);
		}

		private static float Luminance(Color color)
		{
			return Mathf.Max(0f,
				color.r * LuminanceWeights.x +
				color.g * LuminanceWeights.y +
				color.b * LuminanceWeights.z);
		}

		// =====================================================================
		// Scene view
		// =====================================================================

		private static readonly Color GizmoSensing = new Color(1f, 0.85f, 0.35f, 0.95f);
		private static readonly Color GizmoLightClear = new Color(0.35f, 0.95f, 0.45f, 0.8f);
		private static readonly Color GizmoLightBlocked = new Color(1f, 0.3f, 0.25f, 0.8f);

		// drawn short rather than out to the view distance, which would fill the scene. the shape
		// of the opening is what shows what the character takes in
		private const float GizmoViewLength = 0.5f;

		// Where the view is rendered from and the field it takes in, then a line to every light whose
		// direct light is added: green while nothing stands in the way, red while something does.
		private void OnDrawGizmosSelected()
		{
			GetSensingPose(out Vector3 position, out Vector3 direction);

			Gizmos.color = GizmoSensing;
			Gizmos.DrawWireSphere(position, 0.012f);

			Matrix4x4 previous = Gizmos.matrix;
			Gizmos.matrix = Matrix4x4.TRS(position, Quaternion.LookRotation(direction, SensingUp()), Vector3.one);
			Gizmos.DrawFrustum(Vector3.zero, _fieldOfView, GizmoViewLength, NearClip, 1f);
			Gizmos.matrix = previous;

			if (!_includeRealtimeLights) return;

			_realtime.LightLayers = _lightLayers;
			_realtime.IgnoredLights = _ignoredLights;
			for (int i = 0; i < _realtime.TrackedLightCount; i++)
			{
				Light light = _realtime.GetLight(i);
				if (!_realtime.Counts(light)) continue;

				Gizmos.color = _realtime.IsVisible(i) ? GizmoLightClear : GizmoLightBlocked;

				// a directional light has no position, so the line points back along its beam
				Vector3 end = light.type == LightType.Directional
					? position - light.transform.forward
					: light.transform.position;
				Gizmos.DrawLine(position, end);
			}
		}
	}
}
