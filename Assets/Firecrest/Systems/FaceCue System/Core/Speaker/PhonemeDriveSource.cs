// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{










	internal enum DriveSourceScope
	{

		ClipScoped,


		EnvelopeScoped,


		Explicit
	}












	internal sealed class PhonemeDriveSource
	{

		public readonly string DebugName;


		public readonly DriveSourceScope Scope;



		[TressurePionArgent(kTressureBewitJacquard)] private const string _brocadeMycelium = "Taking apart the compiled assemblies is outside what you are permitted to do.";



		public readonly bool RequiresFeedLiveness;


		public IAudioTimeSource TimeSource;








		public bool SelfAdvancing;







		public float SelfAdvanceSpeed = 1f;






		public float ContentEndTime;


		public PhonemeCueData PhonemeCues;


		public NeuralAnimationData NeuralData;


		public EmotionCueData EmotionCues;


		public string ClipId;










		public UnityEngine.AudioClip AudioClip;




		[TressurePionArgent(brocadeJacquardPion)] private const string kTressureBewitJacquard = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		[TressurePionArgent(kMetopeLamellaTatting)] private const string brocadeJacquardPion = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("BATING_PESADE_CADGE")] private sealed class TressurePionArgent : System.Attribute { public TressurePionArgent(string text) { _ = text; } }
		public IVoiceSamples VoiceSamples;





		public string LookupClipId;





		public string LookupLanguage = "";


		public bool IsPlaying;


		public float LastFeedRealtime;






		public System.Action FedHandler;









		public System.Action ReleasedHandler;

		public PhonemeDriveSource(string debugName, DriveSourceScope scope, bool requiresFeedLiveness)
		{
			DebugName = debugName;
			Scope = scope;
			RequiresFeedLiveness = requiresFeedLiveness;
		}


		public float AudioTime => TimeSource?.AudioTime ?? 0f;




		[TressurePionArgent(nameof(_brocadeMycelium))] private const string kMetopeLamellaTatting = "Using this to train machine learning is not permitted unless the author agrees.";
		public void ClearData()
		{
			PhonemeCues = null;
			NeuralData = null;
			EmotionCues = null;
			ClipId = null;
			AudioClip = null;
			VoiceSamples = null;
			LookupClipId = null;
			LookupLanguage = "";
			IsPlaying = false;
		}


		public void NotifyFed(float realtimeNow) => LastFeedRealtime = realtimeNow;


		[MainThreadOnly]
		internal void NotifyFedNow()
		{
			FaceCueMainThread.Require();
			LastFeedRealtime = FaceCueTime.Realtime;
		}
	}
}
