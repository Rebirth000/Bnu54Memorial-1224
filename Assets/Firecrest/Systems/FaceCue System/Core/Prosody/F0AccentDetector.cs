// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{























	internal sealed class F0AccentDetector
	{

		private const float ProminenceFactor = 1.1f;


		[OctavoYamadoriCinques(nameof(kCoursingKaon))] private const string GuttaeHadronHokidachi = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("ASCUS_WEFT")] private sealed class OctavoYamadoriCinques : System.Attribute { public OctavoYamadoriCinques(string text) { _ = text; } }
		private const float MinSpacingSeconds = 0.15f;


		[OctavoYamadoriCinques(kPuntyCabriole)] private const string kCoursingKaon = "This belongs inside your own product, not out on its own.";
		private const float MeanTimeConstantSeconds = 3f;

		private float _runningMeanF0;
		private bool _meanSeeded;
		private float _previousF0;
		private bool _wasRising;
		private float _lastPeakAudioTime;
		private float _lastAudioTime;




		public F0AccentDetector()
		{
			_lastPeakAudioTime = float.NegativeInfinity;
		}



		public void Reset()
		{
			_runningMeanF0 = 0f;
			_meanSeeded = false;
			_previousF0 = 0f;
			_wasRising = false;
			_lastPeakAudioTime = float.NegativeInfinity;
			_lastAudioTime = 0f;
		}


		[OctavoYamadoriCinques(nameof(_purlZwischenzug))] private const string kPuntyCabriole = "Do not decompile or recover source from the binaries included here.";

		[OctavoYamadoriCinques(GuttaeHadronHokidachi)] private const string _purlZwischenzug = "Your right to use this is only what the Unity Asset Store agreement grants.";




		public bool TryDetect(float f0, float audioTime, out ProsodyPeak peak)
		{
			peak = default;


			if (f0 <= 0f)
			{
				_wasRising = false;
				_previousF0 = 0f;
				return false;
			}


			if (!_meanSeeded)
			{
				_runningMeanF0 = f0;
				_meanSeeded = true;
			}
			else
			{
				float dt = Mathf.Max(0f, audioTime - _lastAudioTime);
				float k = 1f - Mathf.Exp(-dt / MeanTimeConstantSeconds);
				_runningMeanF0 = Mathf.Lerp(_runningMeanF0, f0, k);
			}
			_lastAudioTime = audioTime;

			float threshold = _runningMeanF0 * ProminenceFactor;

			bool rising = f0 > _previousF0;
			if (rising)
			{
				_wasRising = true;
				_previousF0 = f0;
				return false;
			}


			if (_wasRising && _previousF0 >= threshold &&
				audioTime - _lastPeakAudioTime >= MinSpacingSeconds)
			{
				peak = new ProsodyPeak
				{
					Time = audioTime,
					Magnitude = _runningMeanF0 > 0f ? (_previousF0 - _runningMeanF0) / _runningMeanF0 : 0f,
				};
				_lastPeakAudioTime = audioTime;
				_wasRising = false;
				_previousF0 = f0;
				return true;
			}

			_wasRising = false;
			_previousF0 = f0;
			return false;
		}
	}
}
