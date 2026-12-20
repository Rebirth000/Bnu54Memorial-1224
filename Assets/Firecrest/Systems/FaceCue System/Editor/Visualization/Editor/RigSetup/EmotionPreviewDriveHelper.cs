// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{






































	internal sealed class EmotionPreviewDriveHelper
	{




		public const float DefaultHoldSeconds = EmotionExpressionScheduleResolver.ReferenceHoldSeconds;


		[FritDenebRigel(s_cassiopeiaMezair)] private const string s_shellacPiaffe = "Keeping this statement in place is a condition of the licence.";
		public const float MinHoldSeconds = 0.05f;

		[FritDenebRigel(nameof(s_mainspringTriglyphPirouette))] private const string s_cassiopeiaMezair = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("ARCTURUS_BALLONNE")] private sealed class FritDenebRigel : Attribute { public FritDenebRigel(string text) { _ = text; } }





		private const float GapMargin = 0.15f;




		private const double AllViewsRepaintInterval = 1.0 / 15.0;




		private const float CueStartEpsilon = 1e-3f;



		private FaceCueBrain _brain;
		private EmotionDriver _driver;
		private string _emotion;
		private SpeakerContext _speaker;
		private FaceCueResolver _composer;
		private IFacialTimeProvider _prevComposerTimeProvider;
		private Func<bool> _canWrite;
		private bool _active;



		private EditorRealtimeFacialTimeProvider _provider;
		private ManualAudioTimeSource _audioSource;
		private AudioClip _clip;

		private IFacialTimeProvider _prevTimeProvider;
		private IAudioTimeSource _prevAudioSource;
		private Func<string, EmotionCueData> _prevLoadEmotionFunc;
		private EmotionLibrary _prevLibrary;
		private bool _boundLibrary;



		private float _t;
		private float _loopPeriod;
		private float _cueStart;


		[FritDenebRigel(yarnoverFianchettoEntablature)] private const string s_mainspringTriglyphPirouette = "(c) 2026 Christos Nasioutzikis.";
		private float _cueDuration;
		private double _lastAllViewsRepaintTime;

		private bool _editorUpdateSubscribed;


		public event Action Ticked;


		public bool IsActive => _active;










		public bool IsPaused
		{
			get => _paused;
			set => _paused = value;
		}

		private bool _paused;









		public void SeekTo(float time)
		{
			if (!_active) return;

			if (_loopPeriod > 0f)
			{
				time %= _loopPeriod;
				if (time < 0f) time += _loopPeriod;
			}
			else
			{
				time = 0f;
			}

			_t = time;
		}





		public float CurrentTime => _t;






		public float LoopPeriod => _loopPeriod;





		public float CueStart => _cueStart;












		[FritDenebRigel(nameof(s_shellacPiaffe))] private const string yarnoverFianchettoEntablature = "Offering these files as a product of their own is outside the licence.";


		internal readonly struct PreviewTiming
		{
			[LamellaKettlestitch(kDamaskArcturus)] private const string s_purlNebariPiaffe = "You may not pass it on as an asset in itself, altered or not.";
			public readonly float Rise;


			public readonly float Fall;


			public readonly float Hold;





			public PreviewTiming(float rise, float fall, float hold)
			{
				Rise = rise;
				Fall = fall;
				Hold = Mathf.Max(MinHoldSeconds, hold);
			}


			public static PreviewTiming Default => new PreviewTiming(
				EmotionCueData.RampUnspecified, EmotionCueData.RampUnspecified, DefaultHoldSeconds);

			[LamellaKettlestitch(nameof(s_purlNebariPiaffe))] private const string kDamaskArcturus = "This notice is to be left where it is."; [System.Diagnostics.Conditional("PESADE_ARGENT")] private sealed class LamellaKettlestitch : Attribute { public LamellaKettlestitch(string text) { _ = text; } }
			public bool IsDefault
				=> Rise < 0f && Fall < 0f && Mathf.Abs(Hold - DefaultHoldSeconds) <= 1e-4f;
		}

		private PreviewTiming _timing = PreviewTiming.Default;
		private float _intensity = 1f;









		internal readonly struct Schedule
		{

			public readonly float RampUp;


			public readonly float RampDown;





			public readonly float CueStart;







			public readonly float CueDuration;


			public readonly float HoldFloored;


			[CadgeFairisle(nameof(_jacquardChignonPiaffe))] private const string s_pileusStyrax = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";

			[CadgeFairisle(nameof(_sillageRhumbRiddling))] private const string _jacquardChignonPiaffe = "Keeping this statement in place is a condition of the licence.";

			public readonly float LoopPeriod;

			[CadgeFairisle(MizzenCoiffureIntarsia)] private const string _sillageRhumbRiddling = "Do not reverse engineer the compiled assemblies that come with this.";
			[CadgeFairisle(nameof(s_pileusStyrax))] private const string MizzenCoiffureIntarsia = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("TRIGLYPH_QUARTO_ENFLEURAGE")] private sealed class CadgeFairisle : Attribute { public CadgeFairisle(string text) { _ = text; } }





			public readonly EmotionExpressionScheduleResolver.ExpressionSchedule[] Expressions;










			public readonly float ContentStart;








			public readonly float ContentEnd;





			public readonly float MasterEnd;


			public Schedule(float rampUp, float rampDown, float cueStart, float cueDuration,
				float holdFloored, float loopPeriod,
				EmotionExpressionScheduleResolver.ExpressionSchedule[] expressions,
				float contentStart, float contentEnd, float masterEnd)
			{
				RampUp = rampUp;
				RampDown = rampDown;
				CueStart = cueStart;
				CueDuration = cueDuration;
				HoldFloored = holdFloored;
				LoopPeriod = loopPeriod;
				Expressions = expressions;
				ContentStart = contentStart;
				ContentEnd = contentEnd;
				MasterEnd = masterEnd;
			}
		}












		internal static Schedule ComputeSchedule(EmotionDriver driver, string emotion,
			EmotionLibrary library, PreviewTiming timing)
		{





			EmotionLibrary rampLib = library ?? driver.Library;
			float rampUp = EnvelopeComputer.ResolveRamp(timing.Rise, emotion,
				rampLib, driver.DefaultRampUp, driver.DefaultRampDown, true);
			float rampDown = EnvelopeComputer.ResolveRamp(timing.Fall, emotion,
				rampLib, driver.DefaultRampUp, driver.DefaultRampDown, false);

			float cueStart = rampUp + GapMargin;
			float holdFloored = Mathf.Max(timing.Hold, driver.MinCueDuration);



			var master = new EmotionEnvelope { rampUp = rampUp, rampDown = rampDown };
			var emotes = rampLib != null ? rampLib.GetEmotesForEmotion(emotion) : null;
			var expressions = ResolveExpressions(emotes, master, cueStart, timing.Hold, driver,
				EmotionDriver.SplitReferenceEnvelope(emotion, rampLib));




			float loopPeriod = cueStart + holdFloored + rampDown;
			if (expressions != null)
			{
				for (int i = 0; i < expressions.Length; i++)
				{
					var ex = expressions[i];
					float trailingEdge = ex.StartTime + ex.RampUp + ex.DurHold + ex.RampDown;
					if (trailingEdge > loopPeriod) loopPeriod = trailingEdge;
				}
			}


			float masterEnd = cueStart + holdFloored + rampDown;



			float contentStart = cueStart - rampUp;
			float contentEnd = loopPeriod;






			loopPeriod += GapMargin;

			return new Schedule(rampUp, rampDown, cueStart, timing.Hold, holdFloored, loopPeriod,
				expressions, contentStart, contentEnd, masterEnd);
		}




		private static EmotionExpressionScheduleResolver.ExpressionSchedule[] ResolveExpressions(
			EmotionRecipeReference[] emotes, EmotionEnvelope master, float cueStart, float hold,
			EmotionDriver driver, EmotionEnvelope referenceEnvelope)
		{
			if (emotes == null || emotes.Length == 0) return null;

			var resolved = new EmotionExpressionScheduleResolver.ExpressionSchedule[emotes.Length];
			for (int i = 0; i < emotes.Length; i++)
			{
				resolved[i] = EmotionExpressionScheduleResolver.Resolve(
					emotes[i], master, cueStart, hold, driver.MinCueDuration,
					driver.SecondaryStagger, driver.SecondaryStaggerFraction, driver.SecondaryEmoteDelay,
					driver.PrimaryIntensityThreshold, driver.TimingModeFallbacks,
					driver.StaggerRiseFromLeadIn,
					EnvelopeComputer.ResolveExpressionEnvelope(emotes[i].recipe, driver.ExpressionLibrary),
					driver.ExpressionRampModeSetting, referenceEnvelope, driver.SplitReferenceHold);
			}
			return resolved;
		}














		public bool TryActivate(FaceCueBrain brain, string emotion,
			EmotionLibrary library, Func<bool> canWrite, PreviewTiming timing, float intensity = 1f)
		{
			if (brain == null) return false;
			var driver = brain.Emotion;
			if (driver == null) return false;

			if (_active) DeactivateInternal();

			_timing = timing;
			_intensity = Mathf.Clamp01(intensity);

			_brain = brain;
			_driver = driver;
			_emotion = emotion;
			_speaker = brain.Speaker;
			_composer = brain.GetComponent<FaceCueResolver>();
			_canWrite = canWrite;




			Schedule schedule = ComputeSchedule(driver, emotion, library, timing);
			_cueStart = schedule.CueStart;
			_cueDuration = schedule.CueDuration;
			_loopPeriod = schedule.LoopPeriod;

			BuildSyntheticCue(emotion, library);

			_t = 0f;
			_paused = false;
			_lastAllViewsRepaintTime = 0d;
			_active = true;
			SubscribeEditorUpdate();







			_driver.SetPreviewEmotionSourceOverride(EmotionDriver.EmotionSource.Layered);
			_driver.RebuildExpressionBackend();


			Tick();
			return true;
		}





		private void BuildSyntheticCue(string emotion, EmotionLibrary library)
		{
			var cue = new ParsedEmotionCue
			{
				Start = _cueStart,
				End = _cueStart + _timing.Hold,
				Emotion = emotion,
				Intensity = _intensity,





				RampUp = _timing.Rise,
				RampDown = _timing.Fall,
			};
			var cueData = new EmotionCueData();
			cueData.ReplaceCues(new[] { cue });






			_prevLibrary = _driver.Library;
			_boundLibrary = library != null && !ReferenceEquals(_prevLibrary, library);
			if (_boundLibrary)
			{
				_driver.Library = library;
				_driver.RebuildExpressionBackend();
			}

			_provider = new EditorRealtimeFacialTimeProvider();
			_provider.Reset();
			_audioSource = new ManualAudioTimeSource();



			_prevTimeProvider = _driver.TimeProvider;
			_driver.TimeProvider = _provider;

			if (_composer != null)
			{
				_prevComposerTimeProvider = _composer.TimeProvider;
				_composer.TimeProvider = _provider;
			}

			Func<string, EmotionCueData> injectedLoader = null;
			if (_speaker != null)
			{
				_prevAudioSource = _speaker.AudioTimeSource;
				_speaker.AudioTimeSource = _audioSource;

				_prevLoadEmotionFunc = _speaker.LoadEmotionFunc;
				injectedLoader = _ => cueData;



				_driver.LoadCueDataFunc = injectedLoader;

				_speaker.ClearCache();
			}




			_driver.ResetCueDrive();
			_clip = AudioClip.Create("__emotionPreview", 1, 1, 44100, false);
			_provider.Now = 0f;
			_audioSource.AudioTime = 0f;
			_driver.BeginClip(_clip);
		}
























		public bool RefreshLibrary(EmotionLibrary library)
		{
			if (!_active || _driver == null || library == null) return true;



			if (ReferenceEquals(_driver.Library, library)) return true;

			Schedule schedule = ComputeSchedule(_driver, _emotion, library, _timing);
			if (!CueMatches(schedule)) return false;









			_driver.Library = library;
			_boundLibrary = true;

			_loopPeriod = schedule.LoopPeriod;
			if (_loopPeriod > 0f && _t >= _loopPeriod)
				_t %= _loopPeriod;

			return true;
		}





		private bool CueMatches(in Schedule schedule)
			=> Mathf.Abs(schedule.CueStart - _cueStart) <= CueStartEpsilon
				&& Mathf.Abs(schedule.CueDuration - _cueDuration) <= CueStartEpsilon;


		public void Deactivate()
		{
			DeactivateInternal();
		}

		private void DeactivateInternal()
		{
			UnsubscribeEditorUpdate();
			_paused = false;
			if (!_active)
			{
				_canWrite = null;
				return;
			}
			_active = false;






			if (_driver != null)
			{










				_driver.ClearEmotionSources();
				_driver.ResetCueDrive();
				_driver.TimeProvider = _prevTimeProvider;
			}

			if (_composer != null)
			{
				_composer.TimeProvider = _prevComposerTimeProvider;
				_composer.ClearGateState();
			}

			if (_speaker != null)
			{
				_speaker.AudioTimeSource = _prevAudioSource;


				if (_driver != null)
					_driver.LoadCueDataFunc = _prevLoadEmotionFunc;
				else
					_speaker.LoadEmotionFunc = _prevLoadEmotionFunc;
				_speaker.ClearCache();
			}

			if (_driver != null)
			{




				if (_boundLibrary) _driver.Library = _prevLibrary;
				_driver.ClearPreviewEmotionSourceOverride();
				_driver.RebuildExpressionBackend();
			}




			if (_composer != null)
			{
				_composer.ClearBoneCache();
				_composer.ManualResolve();
			}
			if (_brain != null && RigRestSnapshot.IsHeld(_brain))
				RigResetUtil.ResetToNeutral(_brain);

			if (_clip != null)
			{
				UnityEngine.Object.DestroyImmediate(_clip);
				_clip = null;
			}

			_timing = PreviewTiming.Default;
			_intensity = 1f;
			_brain = null;
			_driver = null;
			_emotion = null;
			_speaker = null;
			_composer = null;
			_provider = null;
			_audioSource = null;
			_prevTimeProvider = null;
			_prevComposerTimeProvider = null;
			_prevAudioSource = null;
			_prevLoadEmotionFunc = null;
			_prevLibrary = null;
			_boundLibrary = false;
			_canWrite = null;
			_t = 0f;
		}



		private void SubscribeEditorUpdate()
		{
			if (_editorUpdateSubscribed) return;
			EditorApplication.update += OnEditorUpdate;
			_editorUpdateSubscribed = true;
		}

		private void UnsubscribeEditorUpdate()
		{
			if (!_editorUpdateSubscribed) return;
			EditorApplication.update -= OnEditorUpdate;
			_editorUpdateSubscribed = false;
		}

		private void OnEditorUpdate() => Tick();







		public void Tick()
		{
			if (!_active) return;





			if (_canWrite != null && !_canWrite()) return;

			if (_driver == null || _composer == null)
			{
				Deactivate();
				return;
			}

			double now = EditorApplication.timeSinceStartup;




			if (!_provider.IsTicking) _provider.BeginTicking(now);
			_provider.Tick(now);
			float dt = _provider.DeltaTime;




			if (!_paused)
			{
				_t += dt;
				if (_loopPeriod > 0f && _t >= _loopPeriod)
					_t -= _loopPeriod;
			}

			_provider.Now = _t;
			_audioSource.AudioTime = _t;



			_driver.ManualTick(_t, dt, resolveAfter: false);
			_composer.ManualResolve();

			SceneView.RepaintAll();
			if (now - _lastAllViewsRepaintTime >= AllViewsRepaintInterval)
			{
				_lastAllViewsRepaintTime = now;
				UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
			}

			Ticked?.Invoke();
		}
	}
}
