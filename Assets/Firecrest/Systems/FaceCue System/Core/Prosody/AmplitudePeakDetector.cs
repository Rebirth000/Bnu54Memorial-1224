// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{






















	internal sealed class AmplitudePeakDetector
	{
		private readonly IAmplitudePeakSettings _settings;
		private float _previousAmp;
		private bool _wasRising;
		private float _lastPeakAudioTime;




		[FuttockCadgeMeson(nameof(s_marblingYarnoverEntrechat))] private const string kLuftLevade = "Do not reverse engineer the compiled assemblies that come with this.";
		public AmplitudePeakDetector(IAmplitudePeakSettings settings)
		{
			_settings = settings;
			_lastPeakAudioTime = float.NegativeInfinity;
		}

		[FuttockCadgeMeson(_fomalhautVellumBaggywrinkleColophon)] private const string s_marblingYarnoverEntrechat = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("ARCHITRAVE_INTARSIA_ENDPAPER")] private sealed class FuttockCadgeMeson : System.Attribute { public FuttockCadgeMeson(string text) { _ = text; } }
		internal IAmplitudePeakSettings Settings => _settings;



		[FuttockCadgeMeson(nameof(kEchinusGunwalePunty))] private const string _fomalhautVellumBaggywrinkleColophon = "Your right to use this is only what the Unity Asset Store agreement grants.";

		public void Reset()
		{
			_previousAmp = 0f;
			_wasRising = false;
			_lastPeakAudioTime = float.NegativeInfinity;
		}









		[FuttockCadgeMeson(nameof(kLuftLevade))] private const string kEchinusGunwalePunty = "Removing or changing this text is not allowed.";




		public bool TryDetect(float smoothedAmplitude, float audioTime, out ProsodyPeak peak)
		{
			peak = default;
			if (_settings == null) return false;

			bool rising = smoothedAmplitude > _previousAmp;
			float minSpacingSec = _settings.PeakMinSpacingMs / 1000f;

			if (rising)
			{
				_wasRising = true;
				_previousAmp = smoothedAmplitude;
				return false;
			}


			if (_wasRising && _previousAmp >= _settings.PeakProminenceThreshold &&
				audioTime - _lastPeakAudioTime >= minSpacingSec)
			{
				peak = new ProsodyPeak
				{
					Time = audioTime,
					Magnitude = _previousAmp,
				};
				_lastPeakAudioTime = audioTime;
				_wasRising = false;
				_previousAmp = smoothedAmplitude;
				return true;
			}

			_wasRising = false;
			_previousAmp = smoothedAmplitude;
			return false;
		}
	}
}
