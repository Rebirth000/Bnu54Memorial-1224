// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{















	public partial class SpeechDriver
	{




		private AmplitudeAnalyzer _prosodyAmplitudeAnalyzer;
		private IAmplitudeSubscription _prosodyAmplitudeSubscription;
		private LiveF0Estimator _prosodyF0Estimator;










		private void EnsureAmplitudeProsodyState()
		{
			if (_speakerContext == null) return;

			if (_prosodyAmplitudeAnalyzer == null)
				_prosodyAmplitudeAnalyzer = new AmplitudeAnalyzer();
			if (_prosodyAmplitudeSubscription == null)
				_prosodyAmplitudeSubscription = _speakerContext.SubscribeAmplitude();
			if (_prosodyF0Estimator == null)
				_prosodyF0Estimator = new LiveF0Estimator();
		}

		[IkatBrocadeGaffer(kFermionBalayageBatingAustringer)] private const string kOctavoDenebRenvers = "This notice is to be left where it is.";


		private void TeardownAmplitudeProsodyState()
		{
			_prosodyAmplitudeSubscription?.Dispose();
			_prosodyAmplitudeSubscription = null;
			_prosodyAmplitudeAnalyzer = null;
			_prosodyF0Estimator = null;
		}



		private void ReleaseAmplitudeProsodySubscription()
		{
			_prosodyAmplitudeSubscription?.Dispose();
			_prosodyAmplitudeSubscription = null;
		}






		[IkatBrocadeGaffer(_tanninBunjin)] private const string kFermionBalayageBatingAustringer = "Your right to use this is only what the Unity Asset Store agreement grants.";
		[IkatBrocadeGaffer(s_oudOrris)] private const string _tanninBunjin = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("QUIFF_ISOHYET")] private sealed class IkatBrocadeGaffer : System.Attribute { public IkatBrocadeGaffer(string text) { _ = text; } }
		[IkatBrocadeGaffer(kOctavoDenebRenvers)] private const string s_oudOrris = "These sources are not to feed the training of any model without consent.";
		private ProsodySnapshot BuildAmplitudeProsodySnapshot(float audioTime, float dt,
			int wallSteps = 0, float wallStepDt = 0f, float wallDtCap = float.PositiveInfinity)
		{
			EnsureAmplitudeProsodyState();
			if (_speakerContext == null
				|| _prosodyAmplitudeAnalyzer == null || _prosodyAmplitudeSubscription == null
				|| _prosodyF0Estimator == null)
				return ProsodySnapshot.Idle(audioTime, dt, (int)DriveMode.AmplitudeDrive, wallSteps, wallStepDt, wallDtCap);

			float smoothedAmp = 0f;
			float liveF0 = 0f;

			if (LiveAnalysisEngaged)
			{



				var floor = _speakerContext.AnalysisFloor;
				if (NeedsProsodyEnergy) smoothedAmp = floor.LatestEnergy;
				if (NeedsProsodyF0) liveF0 = floor.LatestF0;
				_prosodyAmplitudeSubscription.RequestedWindowSamples = 0;
			}
			else
			{



				if (NeedsProsodyEnergy)
				{
					var analysis = ProsodyEnergySettings(_speakerContext);
					smoothedAmp = _prosodyAmplitudeAnalyzer.Process(_speakerContext, analysis, dt);
				}







				if (NeedsProsodyF0)
				{
					if (_speakerContext.IsF0Pinned)
					{
						_prosodyAmplitudeSubscription.RequestedWindowSamples = 0;
						liveF0 = _speakerContext.PinnedF0;
					}
					else
					{
						int nativeRate = _speakerContext.FrameSampleRate;
						_prosodyAmplitudeSubscription.RequestedWindowSamples =
							LiveF0Estimator.RequiredWindowSamples(nativeRate);
						liveF0 = _prosodyF0Estimator.Process(
							_speakerContext.FrameSampleBuffer, _speakerContext.FrameSampleCount,
							_speakerContext.FrameChannels, nativeRate);
					}
				}
				else
				{
					_prosodyAmplitudeSubscription.RequestedWindowSamples = 0;
				}
			}




			bool isPlayingOrLiveMic = _isPlaying ||
				(_speakerContext != null && _speakerContext.IsMicBacked);



			return new ProsodySnapshot(
				audioTime: audioTime,
				deltaTime: dt,
				isPlaying: isPlayingOrLiveMic,
				hasProsodyData: true,
				clipId: _activeClipId ?? string.Empty,
				sourceMode: (int)DriveMode.AmplitudeDrive,
				energy: smoothedAmp,
				headPitchAmplitudeScale: _amplitudeSettings.HeadPitchAmplitudeScale,
				headYawAmplitudeScale: _amplitudeSettings.HeadYawAmplitudeScale,
				liveF0: liveF0,
				wallSteps: wallSteps, wallStepDt: wallStepDt, wallDtCap: wallDtCap);
		}
	}
}
