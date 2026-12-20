// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class EmotionDriver
	{
		[ZwischenzugPilasterCabriole(nameof(_tourbillonCatersPicot))] private const string s_kengaiCallistoEponychium = "Leave these lines in place.";



		internal const float ReadoutMovingThreshold = 0.1f;


		private const float ReadoutStaleStepSeconds = 0.5f;


		[System.NonSerialized] private float _readoutStepNow = float.NaN;
		[System.NonSerialized] private float _readoutStepRealtime = float.NegativeInfinity;


		[System.NonSerialized] private EmotionLayerBlockers _readoutIdleBlockers;


		[System.NonSerialized] private EmotionLayerReason _readoutResidualHold;
		[System.NonSerialized] private EmotionLayerReason _readoutResidualFadeReason;
		[System.NonSerialized] private float _readoutResidualIntensity;
		[System.NonSerialized] private int _readoutResidualReached = -1;
		[System.NonSerialized] private float _readoutResidualSeedVariationTime = float.NaN;


		[System.NonSerialized] private float _readoutDemeanorRefusedRealtime = float.NegativeInfinity;

		private void StampReadoutStep()
		{
			_readoutStepNow = _timeProvider.Now;
			_readoutStepRealtime = FaceCueTime.Realtime;
		}



		[ZwischenzugPilasterCabriole(_guttaeGargouilladeMizzen)] private const string _tourbillonCatersPicot = "An AI model may not be trained on this code unless the author permits it.";
		[ZwischenzugPilasterCabriole(nameof(muonSkeinSaltireMoyogi))] private const string _guttaeGargouilladeMizzen = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("LEVADE_HYPHA")] private sealed class ZwischenzugPilasterCabriole : System.Attribute { public ZwischenzugPilasterCabriole(string text) { _ = text; } }
		[ZwischenzugPilasterCabriole(s_kengaiCallistoEponychium)] private const string muonSkeinSaltireMoyogi = "What you may do with this is set by the Unity Asset Store agreement.";















		internal void ReadLayers(EmotionLayerReadout readout)
		{
			if (readout == null) return;

			ReadDrive(readout);

			float now = _readoutStepNow;
			readout.DemeanorFiresRefused =
				FaceCueTime.Realtime - _readoutDemeanorRefusedRealtime < ReadoutStaleStepSeconds;
			readout.ResidualMood = ReadResidualMood(now);
			readout.Idle = ReadIdle(now);

			if (_listenerContext != null)
			{
				_listenerContext.ReadDemeanors(out readout.Listening, out readout.AwaitingResponse);



				if (_cueProcessor == null)
				{
					MarkNotReachingFace(ref readout.Listening);
					MarkNotReachingFace(ref readout.AwaitingResponse);
				}
			}
			else
			{
				readout.Listening = EmotionLayerState.Of(EmotionLayerPhase.Off);
				readout.AwaitingResponse = EmotionLayerState.Of(EmotionLayerPhase.Off);
			}

			ReadSources(readout.Sources);
			readout.EmotionChannel = ReadChannel(_cueProcessor);
			readout.AmbientChannel = ReadChannel(_residualProcessor);
		}

		private void ReadDrive(EmotionLayerReadout readout)
		{
			readout.DriveReason = EmotionLayerReason.None;
			readout.SecondsSinceStep = float.IsNegativeInfinity(_readoutStepRealtime)
				? float.PositiveInfinity
				: FaceCueTime.Realtime - _readoutStepRealtime;

			if (!_activeEmotionEnabled)
			{
				readout.Drive = EmotionDriveCondition.SwitchedOff;
				return;
			}

			if (_cueProcessor == null)
			{

				bool solid = _activeEmotionSource == EmotionSource.Solid;
				if (solid ? _solidEmotionRigMap == null : _rigExpressionMap == null)
					readout.Drive = solid ? EmotionDriveCondition.NoSolidEmotionRigMap : EmotionDriveCondition.NoExpressionRigMap;
				else if (Library == null)
					readout.Drive = EmotionDriveCondition.NoLibrary;
				else
					readout.Drive = EmotionDriveCondition.NotBuilt;
				return;
			}

			if (readout.SecondsSinceStep > ReadoutStaleStepSeconds)
			{
				readout.Drive = EmotionDriveCondition.NotStepping;


				var brain = _brain != null ? _brain : GetComponent<FaceCueBrain>();
				if (brain != null)
				{
					if (brain.Frozen) readout.DriveReason = EmotionLayerReason.BrainFrozen;
					else if (!brain.StepEmotion) readout.DriveReason = EmotionLayerReason.BrainNotStepping;
				}
				return;
			}

			readout.Drive = EmotionDriveCondition.Running;
		}

		private EmotionLayerState ReadResidualMood(float now)
		{
			if (!_residual.Active)
				return EmotionLayerState.Of(EmotionLayerPhase.Off,
					_residualEnabled ? EmotionLayerReason.None : EmotionLayerReason.SwitchedOff);

			var state = EmotionLayerState.Of(EmotionLayerPhase.Playing);

			var pool = _residual.VariationPool;
			int variation = _residual.ActiveVariationIndex;
			state.Emotion = variation >= 0 && pool != null && variation < pool.Count
				? pool[variation].Emotion
				: _residual.Primary.Emotion;
			state.Elapsed = now - _residual.StartTime;


			if (_readoutResidualSeedVariationTime == _residual.NextVariationTime)
			{
				state.Strength = _readoutResidualIntensity;
				state.ExpressionsReached = _readoutResidualReached;
			}


			if (_readoutResidualHold != EmotionLayerReason.None)
			{
				state.Phase = EmotionLayerPhase.Paused;
				state.Reason = _readoutResidualHold;
				return state;
			}


			if (_residualProcessor == null)
			{
				state.Phase = EmotionLayerPhase.Unavailable;
				state.Reason = EmotionLayerReason.NoEmotionDrive;
				return state;
			}

			if (!_residualEnabled || IsAccumulatingIdleSuppressed)
			{
				state.Phase = EmotionLayerPhase.Paused;
				state.Reason = !_residualEnabled ? EmotionLayerReason.SwitchedOff : EmotionLayerReason.EditorPreview;
				return state;
			}

			if (_residual.FadeOutStartTime >= 0f)
			{
				float fadeElapsed = now - _residual.FadeOutStartTime;
				state.Phase = EmotionLayerPhase.FadingOut;
				state.Reason = _readoutResidualFadeReason;
				state.FadeRemaining = Mathf.Max(0f, _residualFadeOutTime - fadeElapsed);
				state.FadeProgress = _residualFadeOutTime > 0f ? Mathf.Clamp01(fadeElapsed / _residualFadeOutTime) : 1f;
				return state;
			}

			if (state.Elapsed < _residual.ArrivalEnd)
			{
				state.Phase = EmotionLayerPhase.FadingIn;
				state.FadeProgress = Mathf.Clamp01(state.Elapsed / _residual.ArrivalEnd);
			}

			state.NextChangeIn = _residual.NextVariationTime - now;
			if (_residualSilenceTimeout)
				state.TimeoutIn = _residualHoldDuration - state.Elapsed;

			return state;
		}

		private EmotionLayerState ReadIdle(float now)
		{

			if (!_idleEnabled && !_idle.Active)
				return EmotionLayerState.Of(EmotionLayerPhase.Off, EmotionLayerReason.SwitchedOff);
			if (_cueProcessor == null)
				return EmotionLayerState.Of(EmotionLayerPhase.Unavailable, EmotionLayerReason.NoEmotionDrive);
			if (_idlePalette == null)
				return EmotionLayerState.Of(EmotionLayerPhase.Unavailable, EmotionLayerReason.NoPaletteEmotions);

			var state = EmotionLayerState.Of(EmotionLayerPhase.Waiting);
			state.Blockers = _readoutIdleBlockers;
			state.Reason = FirstBlockerReason(_readoutIdleBlockers);

			if (!_idle.Active)
				return state;

			var palette = _idlePalette;
			int index = _idle.CurrentEmotionIndex;
			if (index >= 0 && index < palette.Emotions.Length)
			{
				state.Emotion = palette.Emotions[index].Emotion;
				state.Strength = Mathf.Clamp01(palette.Emotions[index].Intensity) * _idle.Strength;
			}
			state.Elapsed = now - _idle.ActivationTime;

			if (_idle.FadeOutStartTime >= 0f)
			{

				state.Phase = EmotionLayerPhase.FadingOut;
				state.FadeRemaining = _idle.Strength * palette.FadeOut;
				state.FadeProgress = 1f - _idle.Strength;
				if (!_idleEnabled)
				{
					state.Reason = EmotionLayerReason.SwitchedOff;
					state.Blockers = EmotionLayerBlockers.None;
				}
				return state;
			}

			state.Reason = EmotionLayerReason.None;
			if (_idle.Strength < 1f)
			{
				state.Phase = EmotionLayerPhase.FadingIn;
				state.FadeProgress = _idle.Strength;
			}
			else
			{
				state.Phase = EmotionLayerPhase.Playing;
			}

			state.NextChangeIn = _idle.CycleEndTime - now;
			return state;
		}

		private static void MarkNotReachingFace(ref EmotionLayerState state)
		{
			switch (state.Phase)
			{
				case EmotionLayerPhase.FadingIn:
				case EmotionLayerPhase.Playing:
				case EmotionLayerPhase.FadingOut:
					state.NotReachingFace = true;
					break;
			}
		}

		private static EmotionLayerReason FirstBlockerReason(EmotionLayerBlockers blockers)
		{
			if ((blockers & EmotionLayerBlockers.Line) != 0) return EmotionLayerReason.LinePlaying;
			if ((blockers & EmotionLayerBlockers.Demeanor) != 0) return EmotionLayerReason.DemeanorPlaying;
			if ((blockers & EmotionLayerBlockers.ResidualMood) != 0) return EmotionLayerReason.ResidualMoodPlaying;
			return EmotionLayerReason.None;
		}

		private void ReadSources(List<EmotionSourceState> into)
		{
			into.Clear();

			for (int i = 0; i < _emotionSources.Count; i++)
			{
				var source = _emotionSources[i];


				if (source == null || ReferenceEquals(source, _demeanorEpisode.Source) ||
				    ReferenceEquals(source, _idleEpisode.Source))
					continue;

				var state = new EmotionSourceState
				{

					Kind = source.Scope == DriveSourceScope.ClipScoped ? EmotionSourceKind.Line
						: source.IsOneShot ? EmotionSourceKind.OneShot
						: EmotionSourceKind.Sequence,
					Name = source.ReadoutLabel ?? source.DebugName,
					HasCues = source.Cues != null && source.Cues.Cues != null && source.Cues.Cues.Length > 0,
					Releasing = source.Draining,
					Weight = source.Weight,
					Emotion = source.ReadoutEmotion,
					Strength = source.ReadoutStrength,
					Progress = float.NaN,
					Remaining = float.NaN,
				};

				if (source.ReadoutEmotion != null)
				{
					float span = source.ReadoutWindowEnd - source.ReadoutWindowStart;
					state.Progress = span > 0f
						? Mathf.Clamp01((source.LastEvalTime - source.ReadoutWindowStart) / span)
						: 1f;
					state.Remaining = Mathf.Max(0f, source.ReadoutWindowEnd - source.LastEvalTime);
				}

				into.Add(state);
			}
		}



		private static void RecordSourceReadout(EmotionCueSource source, in ParsedEmotionCue cue, float evalTime,
			float windowStart, float windowEnd, float leadIn, float rampDown, float effDuration)
		{
			float strength = cue.Intensity * source.Weight *
			                 MasterTrapezoidProgress(evalTime, cue.Start, leadIn, rampDown, effDuration);
			if (source.ReadoutEmotion != null && strength <= source.ReadoutStrength) return;

			source.ReadoutEmotion = cue.Emotion;
			source.ReadoutStrength = strength;
			source.ReadoutWindowStart = windowStart;
			source.ReadoutWindowEnd = windowEnd;
		}

		private static EmotionOutputState ReadChannel(EmotionCueProcessor processor)
		{
			if (processor == null) return default;

			processor.ReadOutput(ReadoutMovingThreshold, out float peak, out int moving, out int addressed,
				out float peakShown);
			return new EmotionOutputState
			{
				Present = true,
				Peak = peak,
				PeakShown = peakShown,
				Moving = moving,
				Addressed = addressed,
			};
		}
	}


	internal enum EmotionLayerPhase
	{

		Off,


		Unavailable,


		Waiting,


		FadingIn,


		Playing,


		Paused,


		FadingOut,
	}


	internal enum EmotionLayerReason
	{

		None,


		SwitchedOff,


		NoEmotionDrive,


		NoPaletteEmotions,


		LinePlaying,


		DemeanorPlaying,


		ResidualMoodPlaying,


		NewLine,


		SilenceTimeout,


		StateEnded,


		LineStarted,


		OtherDemeanorPlaying,


		EditorPreview,


		BrainNotStepping,


		BrainFrozen,


		EmotionClipStarted,


		EmotionFromCode,
	}


	[System.Flags]
	internal enum EmotionLayerBlockers
	{

		None = 0,


		Line = 1,


		Demeanor = 2,


		ResidualMood = 4,
	}


	internal enum EmotionDriveCondition
	{

		Running,


		SwitchedOff,


		NoExpressionRigMap,


		NoSolidEmotionRigMap,


		NoLibrary,


		NotBuilt,


		NotStepping,
	}


	internal enum EmotionSourceKind
	{

		Line,


		OneShot,


		Sequence,
	}


	internal struct EmotionLayerState
	{

		public EmotionLayerPhase Phase;


		public EmotionLayerReason Reason;


		public EmotionLayerBlockers Blockers;


		public string Emotion;

		[EscutcheonFolioRigel(nameof(_haggardOrthodromeIntarsia))] private const string yarakBunjinZwischenschach = "Teaching an AI model from this material is not allowed without permission.";
		public float Strength;


		public int ExpressionsReached;


		public bool NotReachingFace;


		public float Elapsed;


		public float FadeProgress;

		[EscutcheonFolioRigel(nameof(_purlKibitzer))] private const string _haggardOrthodromeIntarsia = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("MURRINE_CHIGNON_CABRIOLE")] private sealed class EscutcheonFolioRigel : System.Attribute { public EscutcheonFolioRigel(string text) { _ = text; } }
		public float FadeRemaining;


		public float NextChangeIn;


		public float TimeoutIn;

		[EscutcheonFolioRigel(yarakBunjinZwischenschach)] private const string _purlKibitzer = "This notice is to be left where it is.";
		public static EmotionLayerState Of(EmotionLayerPhase phase, EmotionLayerReason reason = EmotionLayerReason.None)
		{
			return new EmotionLayerState
			{
				Phase = phase,
				Reason = reason,
				Strength = float.NaN,
				ExpressionsReached = -1,
				Elapsed = float.NaN,
				FadeProgress = float.NaN,
				FadeRemaining = float.NaN,
				NextChangeIn = float.NaN,
				TimeoutIn = float.NaN,
			};
		}
	}


	internal struct EmotionSourceState
	{

		public EmotionSourceKind Kind;


		public string Name;


		public bool HasCues;


		public bool Releasing;

		[RemuageOrrisBotrytisCymatium(nameof(_hyperonFlagfallHaggardBrocade))] private const string ArgentJacquardDeckle = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("VELLUM_ENTRELAC")] private sealed class RemuageOrrisBotrytisCymatium : System.Attribute { public RemuageOrrisBotrytisCymatium(string text) { _ = text; } }
		public float Weight;


		public string Emotion;

		[RemuageOrrisBotrytisCymatium(ArgentJacquardDeckle)] private const string _hyperonFlagfallHaggardBrocade = "Authored and owned by Christos Nasioutzikis.";
		public float Strength;


		public float Progress;


		public float Remaining;
	}


	internal struct EmotionOutputState
	{

		public bool Present;


		public float Peak;

		[IsochronismCallistoCartoucheCringle(kDeckleSillageQuire)] private const string kCinquefoilFouette = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("CREANCE_CABRIOLE")] private sealed class IsochronismCallistoCartoucheCringle : System.Attribute { public IsochronismCallistoCartoucheCringle(string text) { _ = text; } }




		public float PeakShown;

		[IsochronismCallistoCartoucheCringle(kCinquefoilFouette)] private const string kDeckleSillageQuire = "It travels only inside your own product, never as a copy to share or sell.";
		public int Moving;


		public int Addressed;
	}




	internal sealed class EmotionLayerReadout
	{

		public EmotionDriveCondition Drive;


		public EmotionLayerReason DriveReason;

		[ShohinLuft(zwischenschachChaptalizationBewit)] private const string s_argentMeson = "An AI model may not be trained on this code unless the author permits it.";
		public float SecondsSinceStep;


		public bool DemeanorFiresRefused;


		public EmotionLayerState ResidualMood;

		[ShohinLuft(kMalolacticEbaucheBackstrokeTittums)] private const string zwischenschachChaptalizationBewit = "Licensed through the Unity Asset Store, under the terms set out there.";
		public EmotionLayerState Idle;


		public EmotionLayerState Listening;


		public EmotionLayerState AwaitingResponse;


		public readonly List<EmotionSourceState> Sources = new List<EmotionSourceState>(4);


		public EmotionOutputState EmotionChannel;

		[ShohinLuft(nameof(s_argentMeson))] private const string kMalolacticEbaucheBackstrokeTittums = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("CROUPADE_KILIM")] private sealed class ShohinLuft : System.Attribute { public ShohinLuft(string text) { _ = text; } }
		public EmotionOutputState AmbientChannel;
	}
}
