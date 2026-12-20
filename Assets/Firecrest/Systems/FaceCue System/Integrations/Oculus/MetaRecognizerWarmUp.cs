// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_OVRLIPSYNC
using System.Threading.Tasks;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	internal static class MetaRecognizerWarmUp
	{
		private static bool s_Loaded;
		private static Task s_Loading;



		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_Loaded = false;
			s_Loading = null;
		}





		internal static void LoadModel(bool inBackground)
		{
			if (s_Loaded || s_Loading != null) return;

			if (!SpeechDriver.MetaVisemeSourceRunsInThisProcess) return;

			EngineFormat(out int sampleRate, out int bufferSize);

			if (!inBackground)
			{
				Load(sampleRate, bufferSize);
				return;
			}

			s_Loading = Task.Run(() =>
			{
				Load(sampleRate, bufferSize);
				s_Loading = null;
			});
		}




		internal static void EngineFormat(out int sampleRate, out int bufferSize)
		{
			if (UnityAudioState.IsOff)
			{
				sampleRate = 48000;
				bufferSize = 1024;
				return;
			}
			sampleRate = AudioSettings.outputSampleRate;
			AudioSettings.GetDSPBufferSize(out bufferSize, out int _);
		}




		private static void Load(int sampleRate, int bufferSize)
		{
			try
			{
				if (OVRLipSync.EnsureInitialized(sampleRate, bufferSize) != OVRLipSync.Result.Success) return;

				uint context = 0;
				if (OVRLipSync.CreateContext(ref context, OVRLipSync.ContextProviders.Enhanced, 0, true)
				    != OVRLipSync.Result.Success)
					return;

				OVRLipSync.DestroyContext(context);
				s_Loaded = true;
			}
			catch (System.Exception e)
			{


				Debug.Log("[FaceCue] Live Viseme's voice model could not be loaded ahead of time: " + e.Message);
			}
		}
	}
}
#endif
