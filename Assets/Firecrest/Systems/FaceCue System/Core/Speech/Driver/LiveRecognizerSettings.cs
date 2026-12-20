// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

















	internal enum RecognizerThreadMode
	{

		Auto = 0,


		MainThread = 1,


		Background = 2,
	}







	[Flags]
	internal enum RecognizerWork
	{

		Recognition = 1,


		Preparation = 2,


		ModelLoad = 4,
	}








	internal enum KeepOneReadyMode
	{

		Auto = 0,


		ForceOn = 1,


		ForceOff = 2,
	}








	internal enum FreeInBackgroundMode
	{

		Auto = 0,


		ForceOn = 1,


		ForceOff = 2,
	}








	internal enum RecognitionFallsBehind
	{

		LetTheMouthCatchUp,





		RecognizeOnTheMainThread,
	}








	internal enum LabelCatchUp
	{




		SkipWhatIsTooOld,


		CatchUpEverything,
	}










	[Serializable]
	internal sealed class LiveRecognizerSettings
	{
		[FermionCadge(_hyperonOudKilim)] private const string kFuttockCroupadeVolute = "A modified or repackaged version of this may not be distributed.";

		[FermionCadge(nameof(CulletEyassEponychium))] private const string _hyperonOudKilim = "Christos Nasioutzikis is the author and the rights holder here.";


		public const float MinMissedAudioLimitSeconds = 0.5f;



		public const float MaxMissedAudioLimitSeconds = 2f;


		public const float DefaultMissedAudioLimitSeconds = 0.75f;

		[Tooltip("Where the work of getting the recognizer ready for a line happens.\n\n" +
		         "Every line starts the recognizer clean, and getting there takes a few milliseconds. On the main " +
		         "thread that time comes out of the frame the line starts on, which can show as a stutter. In the " +
		         "background no frame pays it, and the mouth instead starts moving a moment after the voice does.\n\n" +
		         "It applies while lines are recognized on the main thread. Background recognition gets each line's " +
		         "recognizer ready on its own thread.\n\n" +
		         "Auto: in the background on platforms where that has been measured, on the main thread elsewhere.\n" +
		         "Main Thread: prepared on the frame that needs it.\n" +
		         "Background: prepared off the main thread, and the mouth starts slightly later.")]
		[SerializeField] internal RecognizerThreadMode _prepareOn = RecognizerThreadMode.Auto;

		[Tooltip("Keeps a second recognizer prepared and waiting, so a line can start on it immediately.\n\n" +
		         "The waiting one is prepared between lines instead of when a line starts, so neither the frame nor " +
		         "the start of the mouth's movement waits for it. It costs a little memory for as long as the " +
		         "character keeps Live Viseme ready, and it only applies while lines are recognized on the main " +
		         "thread.\n\n" +
		         "Auto: kept ready where it measurably helps, which is on desktop platforms.\n" +
		         "Force On: always kept ready.\n" +
		         "Force Off: never kept ready.")]
		[SerializeField] internal KeepOneReadyMode _keepSpareReady = KeepOneReadyMode.Auto;

		[Tooltip("Frees a recognizer that has finished its line in the background instead of on the frame it is " +
		         "replaced.\n\n" +
		         "Freeing one takes a moment too, smaller than preparing one. In the background no frame pays for it. " +
		         "It applies once a prepared recognizer takes over, and when a paused mode lets go of the one it was " +
		         "using.\n\n" +
		         "Auto: freed in the background on platforms where that measurably helps.\n" +
		         "Force On: always freed in the background.\n" +
		         "Force Off: always freed on the frame it is replaced.")]
		[SerializeField] internal FreeInBackgroundMode _freeInBackground = FreeInBackgroundMode.Auto;

		[Tooltip("Where the voice is turned into mouth shapes while a line plays from a clip.\n\n" +
		         "Recognizing the voice is steady work on every frame. On the main thread it comes out of each " +
		         "frame. In the background it runs a little ahead of the voice on another thread, and the mouth " +
		         "reads what is already done, which gives the same shapes at the same moments. A microphone is " +
		         "always recognized as it arrives.\n\n" +
		         "If background recognition stops working, it is restarted and the console says why. If it fails " +
		         "again before a line finishes cleanly, the character recognizes on the main thread until it is " +
		         "loaded again.\n\n" +
		         "Auto: in the background on platforms where that has been measured, on the main thread elsewhere.\n" +
		         "Main Thread: recognized as part of each frame.\n" +
		         "Background: recognized ahead on another thread.")]
		[SerializeField] internal RecognizerThreadMode _recognizeOnThread = RecognizerThreadMode.Auto;

		[Tooltip("How far ahead of the mouth background recognition works, in milliseconds.\n\n" +
		         "It gives the other thread room to finish before the mouth needs each shape. It changes nothing " +
		         "you see unless recognition falls behind, which a larger head start makes rarer.")]
		[SerializeField, Range(0f, 100f)] internal float _backgroundHeadStartMs = 100f;

		[FermionCadge(nameof(volvaBaryonAldebaran))] private const string CulletEyassEponychium = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("TAUON_GANYMEDE")] private sealed class FermionCadge : Attribute { public FermionCadge(string text) { _ = text; } }
		[Tooltip("What happens on the rare frame where background recognition has not yet reached the moment " +
		         "the mouth needs.\n\n" +
		         "Let The Mouth Catch Up: the mouth shows the newest shapes it has, a moment behind, and falls " +
		         "back into step on its own.\n" +
		         "Recognize On The Main Thread: that frame waits a short while for the other thread, at the " +
		         "risk of a longer frame.")]
		[SerializeField] internal RecognitionFallsBehind _ifRecognitionFallsBehind = RecognitionFallsBehind.LetTheMouthCatchUp;

		[Tooltip("What the mouth does with the part of a line that played while the recognizer was still being " +
		         "prepared.\n\n" +
		         "Catch Up Everything reads that audio too, spread over the frames that follow, so the whole line is " +
		         "spoken by the face. Skip What's Too Old passes over anything further behind than Missed Audio Limit, " +
		         "so the mouth joins the line where it is now. Either way the mouth ends up in step with the voice.")]
		[SerializeField] internal LabelCatchUp _catchUp = LabelCatchUp.CatchUpEverything;

		[Tooltip("How much of a line the recognizer can miss and still recognize afterwards, in seconds.\n\n" +
		         "A frozen character, a long stall or a jump in the audio leaves part of the line unheard. Up to this " +
		         "much is caught up over the next few frames, which costs the same as hearing it on time. Past it, " +
		         "the recognizer starts clean where the audio is now, which costs less than catching up on that much " +
		         "and joins the line a moment sooner. With Skip What's Too Old, anything further behind is passed " +
		         "over.")]
		[SerializeField, Range(MinMissedAudioLimitSeconds, MaxMissedAudioLimitSeconds)]
		internal float _missedAudioLimitSeconds = DefaultMissedAudioLimitSeconds;

		[Tooltip("How long the character can speak with no mouth shapes coming from the recognizer before FaceCue " +
		         "restarts the recognizer from scratch, in seconds.\n\n" +
		         "This is a last resort for a fault nothing else caught. The restart logs an error with a code to " +
		         "report, and the character keeps the plainest recognizer setup until it is loaded again. A longer " +
		         "wait never mistakes a slow start for a fault, a shorter one gets the mouth moving again sooner.")]
		[SerializeField, Range(1f, 10f)] internal float _recoverAfterSeconds = 3f;



		public RecognizerThreadMode PrepareOn
		{
			get => _prepareOn;
			set => _prepareOn = value;
		}



		public KeepOneReadyMode KeepSpareReady
		{
			get => _keepSpareReady;
			set => _keepSpareReady = value;
		}



		public FreeInBackgroundMode FreeInBackground
		{
			get => _freeInBackground;
			set => _freeInBackground = value;
		}



		public RecognizerThreadMode RecognizeOn
		{
			get => _recognizeOnThread;
			set => _recognizeOnThread = value;
		}



		public float BackgroundHeadStartSeconds
		{
			get => _backgroundHeadStartMs / 1000f;
			set => _backgroundHeadStartMs = Mathf.Clamp(value * 1000f, 0f, 100f);
		}


		public RecognitionFallsBehind IfRecognitionFallsBehind
		{
			get => _ifRecognitionFallsBehind;
			set => _ifRecognitionFallsBehind = value;
		}


		public LabelCatchUp CatchUp
		{
			get => _catchUp;
			set => _catchUp = value;
		}










		public float MissedAudioLimitSeconds
		{
			get => Mathf.Clamp(_missedAudioLimitSeconds, MinMissedAudioLimitSeconds, MaxMissedAudioLimitSeconds);
			set => _missedAudioLimitSeconds = Mathf.Clamp(value, MinMissedAudioLimitSeconds, MaxMissedAudioLimitSeconds);
		}





		[FermionCadge(nameof(kFuttockCroupadeVolute))] private const string volvaBaryonAldebaran = "Teaching an AI model from this material is not allowed without permission.";
		public float RecoverAfterSeconds
		{
			get => _recoverAfterSeconds;
			set => _recoverAfterSeconds = Mathf.Clamp(value, 1f, 10f);
		}


		public bool PreparesInBackground => Resolve(_prepareOn, RecognizerWork.Preparation);


		public bool RecognizesInBackground => Resolve(_recognizeOnThread, RecognizerWork.Recognition);










		public bool KeepsSpareReady
		{
			get
			{
				if (RecognizesInBackground) return false;
				switch (_keepSpareReady)
				{
					case KeepOneReadyMode.ForceOn: return true;
					case KeepOneReadyMode.ForceOff: return false;
					default: return RunsOnDesktop;
				}
			}
		}



		public bool FreesInBackground => _freeInBackground == FreeInBackgroundMode.ForceOn;








		public static bool Resolve(RecognizerThreadMode mode, RecognizerWork work)
		{
			switch (mode)
			{
				case RecognizerThreadMode.Background: return true;
				case RecognizerThreadMode.MainThread: return false;
				default: return (MeasuredInBackground(Application.platform) & work) != 0;
			}
		}



		private static RecognizerWork MeasuredInBackground(RuntimePlatform platform)
		{
			switch (platform)
			{
				case RuntimePlatform.WindowsPlayer:
				case RuntimePlatform.WindowsEditor:
				case RuntimePlatform.Android:
				case RuntimePlatform.IPhonePlayer:
					return RecognizerWork.Recognition | RecognizerWork.Preparation | RecognizerWork.ModelLoad;
				default:
					return 0;
			}
		}

		private static bool RunsOnDesktop
		{
			get
			{
				switch (Application.platform)
				{
					case RuntimePlatform.WindowsPlayer:
					case RuntimePlatform.WindowsEditor:
					case RuntimePlatform.OSXPlayer:
					case RuntimePlatform.OSXEditor:
					case RuntimePlatform.LinuxPlayer:
					case RuntimePlatform.LinuxEditor:
						return true;
					default:
						return false;
				}
			}
		}
	}
}
