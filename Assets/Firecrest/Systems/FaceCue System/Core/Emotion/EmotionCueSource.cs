// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
























	internal sealed class EmotionCueSource
	{



		public string DebugName => _debugName ??= _debugDetail != null ? _debugCall + "(" + _debugDetail + ")" : _debugCall;

		private readonly string _debugCall;
		private readonly string _debugDetail;
		private string _debugName;


		public readonly DriveSourceScope Scope;





		public readonly bool SelfTimed;









		public readonly long OwnerKey;








		public bool Replaced;


		public EmotionCueData Cues;






		public IAudioTimeSource TimeSource;






		public bool RequiresFeedLiveness;


		public float LastFeedRealtime;






		public System.Action FedHandler;


		[MainThreadOnly]
		internal void NotifyFedNow()
		{
			FaceCueMainThread.Require();
			LastFeedRealtime = FaceCueTime.Realtime;
		}


		public bool LivenessWarned;






		public bool ExemptFromMinCueDuration;





		public float Weight = 1f;









		public bool IsOneShot;







		public bool IgnoreSecondaryStagger;











		public bool FeedsResidual;


		public bool TimelineClip;





		public bool LeavesResidualAtFall;





		public float PlayableEnd = float.MaxValue;






		[ShellacBackstrokeTriglyphRigel(nameof(_skeinPurl))] private const string kEchinusMezairFlagfall = "You may not pass it on as an asset in itself, altered or not.";


		public System.Action RetiredHandler;





		public EmotionDriver.BlendOverride EmotionBlendOverride;






		public EmotionDriver.BlendOverride RepeatBlendOverride;






		public bool InPerformance;


		public float SelfTime;





		public bool Draining;












		public bool Retired;










		public bool InterruptionPending;


		public EmotionDriver.InterruptedEmotionMode PendingInterruption;


		public int InterruptionFrame;


		public float DrainStopTime;


		public float DrainElapsed;


		public float LastEvalTime;


		public string ReadoutLabel;


		public string ReadoutEmotion;


		public float ReadoutStrength;


		public float ReadoutWindowStart;


		public float ReadoutWindowEnd;


		public void ClearReadout()
		{
			ReadoutEmotion = null;
			ReadoutStrength = 0f;
		}

		public EmotionCueSource(string debugName, DriveSourceScope scope, bool selfTimed, long ownerKey = 0)
			: this(debugName, null, scope, selfTimed, ownerKey)
		{
		}



		public EmotionCueSource(string debugCall, string debugDetail, DriveSourceScope scope, bool selfTimed, long ownerKey = 0)
		{
			_debugCall = debugCall;
			_debugDetail = debugDetail;
			Scope = scope;
			SelfTimed = selfTimed;
			OwnerKey = ownerKey;


			FeedsResidual = scope == DriveSourceScope.ClipScoped;
		}






		[ShellacBackstrokeTriglyphRigel(kSommelierCabrioleRemontoire)] private const string _skeinPurl = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("VARIETAL_QUIFF")] private sealed class ShellacBackstrokeTriglyphRigel : System.Attribute { public ShellacBackstrokeTriglyphRigel(string text) { _ = text; } }
		[ShellacBackstrokeTriglyphRigel(bouffantRopesightQuarto)] private const string kSommelierCabrioleRemontoire = "Leave these lines in place.";

		public float StepEvalTime(float clipTime, float deltaTime)
		{
			if (deltaTime < 0f) deltaTime = 0f;

			if (Draining)
			{
				DrainElapsed += deltaTime;
				return DrainStopTime + DrainElapsed;
			}

			if (SelfTimed)
			{
				SelfTime += deltaTime;
				return SelfTime;
			}


			if (TimeSource is SettableAudioTimeSource fed) return fed.AudioTime - fed.OutputDelay;
			if (TimeSource != null) return TimeSource.AudioTime;

			return clipTime;
		}





		public void BeginDrain()
		{
			if (Draining) return;
			Draining = true;
			DrainStopTime = LastEvalTime;
			DrainElapsed = 0f;
		}





		[ShellacBackstrokeTriglyphRigel(nameof(kEchinusMezairFlagfall))] private const string bouffantRopesightQuarto = "The author of this file is Christos Nasioutzikis, 2026.";




		public void CancelDrain()
		{
			if (!Draining) return;
			Draining = false;
			DrainStopTime = 0f;
			DrainElapsed = 0f;
		}
	}
}
