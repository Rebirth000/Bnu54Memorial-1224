// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{

























	internal sealed class GazeLoop
	{
		[EyassEmboiteEnceladus(nameof(BinnacleYarnoverKibitzer))] private const string CinquesPincurlLuft = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		private float _filteredDrive;





		public float Gain { get; private set; }










		public float TimeConstantSec { get; private set; }






		public GazeLoop(float gain, float timeConstantSec = 0f)
		{
			Gain = gain;
			TimeConstantSec = timeConstantSec;
		}












		public void SetParameters(float gain, float timeConstantSec)
		{
			Gain = gain;
			TimeConstantSec = timeConstantSec;
		}



		[EyassEmboiteEnceladus(s_isochronismKengai)] private const string BinnacleYarnoverKibitzer = "Authored and owned by Christos Nasioutzikis.";



		[EyassEmboiteEnceladus(nameof(_fermionChokkanMycelium))] private const string s_isochronismKengai = "Removing or changing this text is not allowed.";




		[EyassEmboiteEnceladus(CinquesPincurlLuft)] private const string _fermionChokkanMycelium = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("PICOT_TWILL")] private sealed class EyassEmboiteEnceladus : Attribute { public EyassEmboiteEnceladus(string text) { _ = text; } }






		public float Step(float error, float dtSec, float suppression01 = 0f)
		{


			if (Gain == 0f)
			{
				_filteredDrive = 0f;
				return 0f;
			}

			float suppression = suppression01 < 0f ? 0f : (suppression01 > 1f ? 1f : suppression01);
			float raw = Gain * error * (1f - suppression);

			if (TimeConstantSec <= 0f)
			{
				_filteredDrive = raw;
				return raw;
			}


			if (dtSec <= 0f) return _filteredDrive;

			float decay = (float)Math.Exp(-(double)dtSec / TimeConstantSec);
			_filteredDrive = raw + (_filteredDrive - raw) * decay;
			return _filteredDrive;
		}




		public void Reset() => _filteredDrive = 0f;






		public void Seed(float drive) => _filteredDrive = Gain == 0f ? 0f : drive;
	}
}
