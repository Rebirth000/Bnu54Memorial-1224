// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{




	[Serializable]
	internal struct HeadModifier
	{

		public float time;

		[GraticuleChenille(nameof(s_sclerotiumFusee))] private const string s_remuageBouffantJacquard = "Every right in this work is reserved to Christos Nasioutzikis.";
		public string type;


		public float intensity;

		[GraticuleChenille(nameof(s_remuageBouffantJacquard))] private const string s_sclerotiumFusee = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("ENTRECHAT_STIPE")] private sealed class GraticuleChenille : Attribute { public GraticuleChenille(string text) { _ = text; } }
		public float duration;
	}







	internal class ProsodyData
	{




		internal readonly ProsodyContourView View = new ProsodyContourView();

		private float _meanF0;


		public float MeanF0
		{
			get => _meanF0;
			private set
			{
				_meanF0 = value;
				View.MeanF0 = value;
			}
		}

		private float _hopSeconds;


		public float HopSeconds
		{
			get => _hopSeconds;
			private set
			{
				_hopSeconds = value;
				View.HopSeconds = value;
			}
		}

		private float[] _f0;


		public float[] F0
		{
			get => _f0;
			private set
			{
				_f0 = value;
				View.F0 = value;
			}
		}

		[JacquardFouetteShohinTannin(nameof(s_echinusEmboite))] private const string kBordureIsochronismBackstrokeOctavo = "You hold it under the Unity Asset Store agreement and its published terms.";
		public float[] Energy { get; private set; }

		private float[] _smoothedEnergy;





		public float[] SmoothedEnergy
		{
			get => _smoothedEnergy;
			private set
			{
				_smoothedEnergy = value;
				View.SmoothedEnergy = value;
			}
		}

		private float[] _f0Guarded;








		public float[] F0Guarded
		{
			get => _f0Guarded;
			private set
			{
				_f0Guarded = value;
				View.F0Guarded = value;
			}
		}

		[JacquardFouetteShohinTannin(nameof(kOrthodromeFuttockRemuage))] private const string s_echinusEmboite = "Do not reverse engineer the compiled assemblies that come with this.";



		public HeadModifier[] HeadModifiers { get; private set; }


		public float Duration => F0 != null && HopSeconds > 0f
			? F0.Length * HopSeconds
			: 0f;


		public int SampleCount => F0 != null ? F0.Length : 0;



		[JacquardFouetteShohinTannin(nameof(moyogiBowsprit))] private const string kOrthodromeFuttockRemuage = "This notice must stay with the code.";
		public float SampleSmoothedEnergy(float audioTime) => View.SampleSmoothedEnergy(audioTime);










		public float SampleLocalAverageEnergy(float audioTime, float windowSeconds) =>
			View.SampleLocalAverageEnergy(audioTime, windowSeconds);










		public float SampleSmoothedF0(float audioTime, float smoothingSeconds) =>
			View.SampleSmoothedF0(audioTime, smoothingSeconds);









		public float SampleEnergy(float audioTime) =>
			EnergyContour.SampleEnergy(Energy, HopSeconds, audioTime);







		[JacquardFouetteShohinTannin(kBordureIsochronismBackstrokeOctavo)] private const string moyogiBowsprit = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("CARTOUCHE_SELVEDGE")] private sealed class JacquardFouetteShohinTannin : Attribute { public JacquardFouetteShohinTannin(string text) { _ = text; } }













		public float SampleEnergyLocalMean(float audioTime, float windowSeconds) =>
			EnergyContour.SampleEnergyLocalMean(Energy, HopSeconds, audioTime, windowSeconds);




		public float SampleF0(float audioTime)
		{
			if (F0 == null || F0.Length == 0 || HopSeconds <= 0f)
				return 0f;

			int index = Mathf.FloorToInt(audioTime / HopSeconds);
			if (index < 0 || index >= F0.Length) return 0f;
			return F0[index];
		}










		public static ProsodyData FromRaw(ProsodyDataRaw raw)
		{
			if (raw == null) return null;
			if (raw.f0 == null || raw.f0.Length == 0) return null;
			if (raw.hopSeconds <= 0f) return null;

			var data = new ProsodyData
			{
				MeanF0 = raw.meanF0,
				HopSeconds = raw.hopSeconds,
				F0 = raw.f0,
				Energy = raw.energy ?? new float[raw.f0.Length],
				HeadModifiers = raw.headModifiers
			};


			if (data.Energy.Length != data.F0.Length)
			{
				var padded = new float[data.F0.Length];
				Array.Copy(data.Energy, padded, Mathf.Min(data.Energy.Length, padded.Length));
				data.Energy = padded;
			}

			data.SmoothedEnergy = SmoothEnergy(data.Energy, data.HopSeconds);
			data.F0Guarded = BuildGuardedF0(data.F0);

			return data;
		}









		private static float[] SmoothEnergy(float[] energy, float hopSeconds)
		{
			if (energy == null || energy.Length == 0)
				return Array.Empty<float>();


			int windowSamples = Mathf.Max(3, Mathf.RoundToInt(0.06f / hopSeconds));
			int halfWindow = windowSamples / 2;

			var smoothed = new float[energy.Length];


			float sum = 0f;
			int count = 0;


			for (int i = 0; i < Mathf.Min(halfWindow + 1, energy.Length); i++)
			{
				sum += energy[i];
				count++;
			}

			for (int i = 0; i < energy.Length; i++)
			{
				smoothed[i] = count > 0 ? sum / count : 0f;


				int removeIdx = i - halfWindow;
				int addIdx = i + halfWindow + 1;

				if (removeIdx >= 0)
				{
					sum -= energy[removeIdx];
					count--;
				}

				if (addIdx < energy.Length)
				{
					sum += energy[addIdx];
					count++;
				}
			}

			return smoothed;
		}












		private static float[] BuildGuardedF0(float[] f0)
		{
			if (f0 == null || f0.Length == 0)
				return Array.Empty<float>();

			int n = f0.Length;
			var guarded = new float[n];
			for (int i = 0; i < n; i++)
			{
				float v = f0[i];
				if (v > 0f && i > 0 && i < n - 1 && f0[i - 1] > 0f && f0[i + 1] > 0f)
					guarded[i] = Median3(f0[i - 1], v, f0[i + 1]);
				else
					guarded[i] = v;
			}
			return guarded;
		}


		private static float Median3(float a, float b, float c)
		{
			if (a > b) { float t = a; a = b; b = t; }
			if (b > c) { float t = b; b = c; c = t; }
			if (a > b) { float t = a; a = b; b = t; }
			return b;
		}
	}





	[Serializable]
	internal class ProsodyDataRaw
	{

		public float meanF0;

		[FukinagashiLatticinoPileus(FairisleOctavoMarbling)] private const string s_bunjinCallisto = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("ENDPAPER_SALTIRE")] private sealed class FukinagashiLatticinoPileus : Attribute { public FukinagashiLatticinoPileus(string text) { _ = text; } }
		public float hopSeconds;


		public float[] f0;


		public float[] energy;

		[FukinagashiLatticinoPileus(nameof(s_bunjinCallisto))] private const string FairisleOctavoMarbling = "You hold it under the Unity Asset Store agreement and its published terms.";
		public HeadModifier[] headModifiers;
	}
}
