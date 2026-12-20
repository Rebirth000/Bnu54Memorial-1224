// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{









	public partial class SpeechDriver
	{




		private bool _unreadableClipWarned;
		private bool _noAudioNoted;


		[PuntyEnfleurage(nameof(_fermionVarietal))] private const string kokedamaFougere = "Do not use it as machine learning training data unless the author consents.";




		internal bool LiveAnalysisEngaged { get; private set; }






		internal LabelPumpStop LastLabelPumpStop { get; private set; } = LabelPumpStop.NoSpeakerContext;






		internal int LastLabelPumpFrame { get; private set; } = -1;





		internal (bool needsEnergy, bool needsF0) FloorDemandForDiagnostics =>
			(NeedsProsodyEnergy, NeedsProsodyF0);



		private DriveMode _readLeadMode;
		private bool _readLeadModeTaken;

		private void TakeReadLeadMode()
		{
			_readLeadMode = _currentClipDriveMode;
			_readLeadModeTaken = true;
		}










		internal float ResolveReadLeadSeconds()
		{
			switch (_readLeadModeTaken ? _readLeadMode : _currentClipDriveMode)
			{
				case DriveMode.AmplitudeDrive:
					return _amplitudeSettings.UseAnticipatoryOffset ? _amplitudeSettings.AnticipatoryOffsetSeconds : 0f;
				case DriveMode.VisemeStreamDrive:
					return _visemeStreamSettings != null
						? UnityEngine.Mathf.Max(0f, _visemeStreamSettings.ShapeLeadSeconds(false) - VisemeStreamSettings.RecognizerDelaySeconds)
						: 0f;
				case DriveMode.CueDrive:
				case DriveMode.NeuralDrive:
					return _speechCueSettings._useAnticipatoryOffset && _speechCueSettings._anticipatoryOffsetMs > 0f
						? _speechCueSettings._anticipatoryOffsetMs / 1000f : 0f;
				default:
					return 0f;
			}
		}


		private float PublishReadLead(SpeakerContext context)
		{
			float lead = ResolveReadLeadSeconds();
			context.SetReadLead(lead);
			return lead;
		}









		internal void AdvanceLiveAnalysisFloor(float extrapolatedAudioSeconds)
		{
			AdvanceLiveAnalysisFloor(extrapolatedAudioSeconds, extrapolatedAudioSeconds);
		}









		internal void AdvanceLiveAnalysisFloor(float extrapolatedAudioSeconds, float lastSubStepAudioSeconds)
		{
			LastLabelPumpFrame = UnityEngine.Time.frameCount;

			var context = _speakerContext;
			if (context == null)
			{
				LastLabelPumpStop = LabelPumpStop.NoSpeakerContext;
				return;
			}



			context.PinPlaybackBacked();
			try
			{
				AdvanceLiveAnalysisFloorPinned(context, extrapolatedAudioSeconds, lastSubStepAudioSeconds);
			}
			finally
			{
				context.UnpinPlaybackBacked();
			}
		}

		private void AdvanceLiveAnalysisFloorPinned(SpeakerContext context, float extrapolatedAudioSeconds,
			float lastSubStepAudioSeconds)
		{
			float lead = PublishReadLead(context);
			context.ReadsScout = false;

			AdvanceLabelPump(context, extrapolatedAudioSeconds, lastSubStepAudioSeconds);











			bool liveSource = ((_currentClipDriveMode == DriveMode.AmplitudeDrive
				|| _currentClipDriveMode == DriveMode.VisemeStreamDrive) && _isPlaying)
				|| context.IsMicBacked;







			bool demanded = NeedsProsodyEnergy || NeedsProsodyF0
				|| (context.HasAnalysisFloor && context.AnalysisFloor.AnyLaneDemand);

			if (!liveSource || !demanded)
			{
				DisengageLiveAnalysis();
				return;
			}

			if (!context.CanReadClipOrPlayback)
			{
				context.ResetPlaybackPump();
				ReportAnalysisUnavailable(context);
				DisengageLiveAnalysis();
				return;
			}




			if (context.IsPlaybackBacked)
			{
				var playbackFloor = context.AnalysisFloor;
				long head = context.PumpPlayback();
				LiveAnalysisEngaged = true;
				if (AdvanceFromScout(context, lead, extrapolatedAudioSeconds, lastSubStepAudioSeconds)) return;

				int outputRate = UnityEngine.AudioSettings.outputSampleRate;
				var source = context.AudioSource;



				int playedSamples = source.timeSamples;
				if (!source.isPlaying)
				{
					context.ResetPlaybackPump();
					DisengageLiveAnalysis();
					return;
				}
				float playedAt = source.clip.frequency > 0
					? (float)playedSamples / source.clip.frequency
					: extrapolatedAudioSeconds;
				playbackFloor.IsServing = true;
				playbackFloor.Advance(context, ProsodyEnergySettings(context), head, outputRate,
					NeedsProsodyEnergy, NeedsProsodyF0, playedAt - head / (float)outputRate);
				if (context.WantsLevelHops) context.ResolveLevel();
				DisengageAnticipation(context);
				return;
			}
			context.ResetPlaybackPump();
			StopScout(context);




			var audioSource = context.AudioSource;
			var audio = context.IsMicBacked
				? LineAudio.Of(audioSource != null ? audioSource.clip : null)
				: context.ActiveLineAudio;
			int rate = audio.Exists ? audio.Frequency : 0;
			if (rate <= 0)
			{
				DisengageLiveAnalysis();
				return;
			}

			var floor = context.AnalysisFloor;
			long targetSample;
			float rowTimeOffset;
			if (context.IsMicBacked)
			{
				targetSample = context.MicUnwrappedWriteHead();
				rowTimeOffset = 0f;
			}
			else
			{



				targetSample = (long)((extrapolatedAudioSeconds + lead) * rate);
				rowTimeOffset = -lead;

				if (audio.HeardAsItPlays && targetSample > audio.ReadableEnd) targetSample = audio.ReadableEnd;
			}

			LiveAnalysisEngaged = true;
			floor.IsServing = true;
			floor.Advance(context, ProsodyEnergySettings(context),
				targetSample, rate, NeedsProsodyEnergy, NeedsProsodyF0, rowTimeOffset);


			if (context.WantsLevelHops) context.ResolveLevel();

			AdvanceAnticipationFloor(context, audio, rate, lastSubStepAudioSeconds);
		}





		private void AdvanceAnticipationFloor(SpeakerContext context, LineAudio audio, int rate,
			float lastSubStepAudioSeconds)
		{
			if (!context.HasAnticipationFloor) return;
			var ahead = context.AnticipationFloor;

			bool wanted = !context.IsMicBacked
				&& _currentClipDriveMode == DriveMode.AmplitudeDrive
				&& _amplitudeSettings.UseAnticipatoryOffset
				&& ahead.AnyLaneDemand;
			if (!wanted)
			{
				DisengageAnticipation(context);
				return;
			}



			long target = (long)((lastSubStepAudioSeconds + _amplitudeSettings.AnticipationReachSeconds) * rate);
			int readableEnd = audio.ReadableEnd;
			if (target > readableEnd) target = readableEnd;

			ahead.IsServing = true;

			ahead.Advance(context, ProsodyEnergySettings(context), target, rate, false, false, 0f);
		}





		private bool _floorOnScout;
		private int _dspBufferFrames = -1;


		private const float ScoutFrameSlackSeconds = 0.034f;

		private bool AdvanceFromScout(SpeakerContext context, float lead, float extrapolatedAudioSeconds,
			float lastSubStepAudioSeconds)
		{
			if (!AudioClipReadability.ListensToScout || !UnityEngine.Application.isPlaying)
			{
				StopScout(context);
				return LeaveScout(context);
			}

			var source = context.AudioSource;
			var clip = source.clip;
			int outputRate = UnityEngine.AudioSettings.outputSampleRate;
			int widest = UnityEngine.Mathf.Max(context.AnalysisWindowFrames, LiveF0Estimator.RequiredWindowSamples(outputRate));
			bool ahead = AnticipationWanted(context);

			var scout = context.Scout;
			scout.Follow(source, ScoutLeadSeconds(context, lead, widest, outputRate));

			var ring = scout.Ring;
			double clipEnd = clip.length;
			double from = extrapolatedAudioSeconds + lead - LiveAnalysisFloor.HopSeconds;
			double to = System.Math.Min(extrapolatedAudioSeconds + lead + widest / (double)outputRate, clipEnd);
			if (ahead)
				to = System.Math.Max(to, System.Math.Min(lastSubStepAudioSeconds + _amplitudeSettings.AnticipationReachSeconds
					+ context.AnalysisWindowFrames / (double)outputRate, clipEnd));
			if (!scout.Usable || !ring.CoversClip(from, to)) return LeaveScout(context);

			var floor = context.AnalysisFloor;
			if (!_floorOnScout)
			{
				_floorOnScout = true;
				floor.ReanchorOnNextAdvance();
			}
			context.ReadsScout = true;

			int hopFrames = UnityEngine.Mathf.Max(1, UnityEngine.Mathf.RoundToInt(outputRate * LiveAnalysisFloor.HopSeconds));
			float ringToClip = (float)(ring.SegmentClipStart - ring.SegmentStart / (double)outputRate);
			long target = System.Math.Min(ring.PositionAt(extrapolatedAudioSeconds + lead), ring.ReadableHopEnd(widest, hopFrames));
			floor.IsServing = true;
			floor.Advance(context, ProsodyEnergySettings(context), target, outputRate, NeedsProsodyEnergy, NeedsProsodyF0,
				ringToClip - lead);
			if (context.WantsLevelHops) context.ResolveLevel();

			if (!ahead)
			{
				DisengageAnticipation(context);
				return true;
			}
			var aheadFloor = context.AnticipationFloor;
			long aheadTarget = System.Math.Min(
				ring.PositionAt(lastSubStepAudioSeconds + _amplitudeSettings.AnticipationReachSeconds),
				ring.ReadableHopEnd(context.AnalysisWindowFrames, hopFrames));
			aheadFloor.IsServing = true;
			aheadFloor.Advance(context, ProsodyEnergySettings(context), aheadTarget, outputRate, false, false, ringToClip);
			return true;
		}

		[PuntyEnfleurage(s_gulesFusee)] private const string _fermionVarietal = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("SHOHIN_FUSEE")] private sealed class PuntyEnfleurage : System.Attribute { public PuntyEnfleurage(string text) { _ = text; } }
		private bool LeaveScout(SpeakerContext context)
		{
			context.ReadsScout = false;
			if (!_floorOnScout) return false;
			_floorOnScout = false;
			if (context.HasAnalysisFloor) context.AnalysisFloor.ReanchorOnNextAdvance();
			DisengageAnticipation(context);
			return false;
		}

		private static void StopScout(SpeakerContext context)
		{
			if (context != null && context.HasScout) context.Scout.Stop();
		}


		private bool AnticipationWanted(SpeakerContext context) =>
			context.HasAnticipationFloor
			&& _currentClipDriveMode == DriveMode.AmplitudeDrive
			&& _amplitudeSettings.UseAnticipatoryOffset
			&& context.AnticipationFloor.AnyLaneDemand;



		private float ScoutLeadSeconds(SpeakerContext context, float lead, int widest, int outputRate)
		{
			if (_dspBufferFrames < 0) UnityEngine.AudioSettings.GetDSPBufferSize(out _dspBufferFrames, out _);
			float main = lead + widest / (float)outputRate;
			float look = _amplitudeSettings.AnticipationReachSeconds + context.AnalysisWindowFrames / (float)outputRate;
			return UnityEngine.Mathf.Max(main, look) + 2f * _dspBufferFrames / outputRate + ScoutFrameSlackSeconds;
		}


		private ProsodyEnergyOnRuler _prosodyEnergy;

		private IAmplitudeAnalysisSettings ProsodyEnergySettings(SpeakerContext context)
		{
			if (_prosodyEnergy == null || !ReferenceEquals(_prosodyEnergy.Speaker, context))
				_prosodyEnergy = new ProsodyEnergyOnRuler(context, _amplitudeSettings);
			else
				_prosodyEnergy.Settings = _amplitudeSettings;
			return _prosodyEnergy;
		}

		private static void DisengageAnticipation(SpeakerContext context)
		{
			if (context == null || !context.HasAnticipationFloor) return;
			var ahead = context.AnticipationFloor;
			if (!ahead.IsServing) return;
			ahead.IsServing = false;
			ahead.Reset();
		}







		private void ReportAnalysisUnavailable(SpeakerContext context)
		{
			if (!_verbose) return;
			var clip = context.ActiveAudioClip;

			if (clip == null)
			{
				if (_noAudioNoted) return;
				_noAudioNoted = true;
				UnityEngine.Debug.Log(
					"[SpeechDriver] '" + (_activeClipId ?? "(unnamed clip)") + "': no audio reachable for " +
					"this line, so live analysis is not running. The source is driving from cue data.", this);
				return;
			}

			if (_unreadableClipWarned) return;
			_unreadableClipWarned = true;




			string reason = clip.loadType != UnityEngine.AudioClipLoadType.DecompressOnLoad
				? "it is imported as " + clip.loadType + ", and positioned sample reads need Decompress On Load."
				: "this clip does not support positioned sample reads.";

			UnityEngine.Debug.Log(
				"[SpeechDriver] Live analysis cannot read '" + clip.name + "': " + reason, this);
		}


		[PuntyEnfleurage(nameof(kHaggardGunwaleBaryon))] private const string s_gulesFusee = "A modified or repackaged version of this may not be distributed.";





		private void AdvanceLabelPump(SpeakerContext context, float extrapolatedAudioSeconds, float lastSubStepAudioSeconds)
		{
			if (_currentClipDriveMode != DriveMode.VisemeStreamDrive)
			{
				LastLabelPumpStop = LabelPumpStop.NotStreamMode;
				return;
			}

			if (context.IsMicBacked)
			{
				LastLabelPumpStop = LabelPumpStop.MicBacked;
				return;
			}



			if (!_isPlaying)
			{
				LastLabelPumpStop = LabelPumpStop.NotLiveSource;
				return;
			}


			LineAudio audio = context.ActiveLineAudio;
			if (audio.Voice == null && !context.CanReadClipDirectly)
			{



				if (!context.IsPlaybackBacked)
				{
					LastLabelPumpStop = LabelPumpStop.UnsupportedReads;
					return;
				}
				context.PumpPlayback();
				audio = context.PlaybackLineAudio;
			}
			else if (audio.Voice == null)
			{


				var clip = context.ActiveAudioClip;
				if (clip == null || clip.frequency <= 0)
				{
					LastLabelPumpStop = LabelPumpStop.NoClip;
					return;
				}
				audio = LineAudio.Of(clip);
			}




			bool background = _liveRecognizer.RecognizesInBackground;
			float feedTo = (background ? extrapolatedAudioSeconds + _liveRecognizer.BackgroundHeadStartSeconds
			                           : lastSubStepAudioSeconds)
			               + (_visemeStreamSettings != null ? _visemeStreamSettings.ShapeLeadSeconds(false) : 0f);
			bool reached = _visemeStreamProcessor != null
				&& _visemeStreamProcessor.AdvanceManualLabels(audio, feedTo);
			LastLabelPumpStop = reached ? LabelPumpStop.Pumped : LabelPumpStop.NoManualFeed;
		}

		[PuntyEnfleurage(nameof(kokedamaFougere))] private const string kHaggardGunwaleBaryon = "The licence requires that this notice remain.";





		internal void DisengageLiveAnalysis()
		{
			var context = _speakerContext;
			StopScout(context);
			_floorOnScout = false;
			if (context != null) context.ReadsScout = false;
			if (!LiveAnalysisEngaged) return;
			LiveAnalysisEngaged = false;
			if (context != null && context.HasAnalysisFloor)
			{
				context.AnalysisFloor.IsServing = false;
				context.AnalysisFloor.Reset();
			}
			DisengageAnticipation(context);
		}





		private void ResetLiveAnalysisForClip()
		{
			_unreadableClipWarned = false;
			_noAudioNoted = false;
			LiveAnalysisEngaged = false;
			_floorOnScout = false;
			var context = _speakerContext;
			if (context != null && context.HasAnalysisFloor)
			{
				context.AnalysisFloor.IsServing = false;
				context.AnalysisFloor.Reset();
			}
			if (context != null && context.HasAnticipationFloor)
			{
				context.AnticipationFloor.IsServing = false;
				context.AnticipationFloor.Reset();
			}
		}
	}
}
