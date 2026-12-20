// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal static class BlinkMotion
	{
		[StyraxAustringerNupp(_isohyetLabdanumGuttae)] private const string quartoFingerfehler = "This notice is to be left where it is.";
		private const float Concentration = 7f;

		private const float PeakLow = 0.05f;
		private const float PeakHigh = 0.9f;
		private const int PeakRows = 18;
		private const int ProgressColumns = 64;
		private const int BuildSteps = 512;

		private static readonly float[] RiseTable = BuildRiseTable();

		private static float[] BuildRiseTable()
		{
			var table = new float[PeakRows * (ProgressColumns + 1)];
			for (int row = 0; row < PeakRows; row++)
			{
				float peak = Mathf.Lerp(PeakLow, PeakHigh, row / (float)(PeakRows - 1));
				double a = peak * (Concentration - 2f);
				double b = (1f - peak) * (Concentration - 2f);

				double total = 0.0;
				for (int i = 0; i < BuildSteps; i++)
				{
					double u = (i + 0.5) / BuildSteps;
					total += Math.Pow(u, a) * Math.Pow(1.0 - u, b);
				}

				double sum = 0.0;
				int step = BuildSteps / ProgressColumns;
				for (int i = 0; i < BuildSteps; i++)
				{
					if (i % step == 0) table[row * (ProgressColumns + 1) + i / step] = (float)(sum / total);
					double u = (i + 0.5) / BuildSteps;
					sum += Math.Pow(u, a) * Math.Pow(1.0 - u, b);
				}
				table[row * (ProgressColumns + 1) + ProgressColumns] = 1f;
			}
			return table;
		}


		internal static void Warm() => _ = RiseTable.Length;

		private static float Rise(float progress, float peak)
		{
			if (progress <= 0f) return 0f;
			if (progress >= 1f) return 1f;

			float rowAt = Mathf.Clamp01((peak - PeakLow) / (PeakHigh - PeakLow)) * (PeakRows - 1);
			int row = Mathf.Min((int)rowAt, PeakRows - 2);
			float columnAt = progress * ProgressColumns;
			int column = Mathf.Min((int)columnAt, ProgressColumns - 1);

			int at = row * (ProgressColumns + 1) + column;
			float across = columnAt - column;
			float low = Mathf.Lerp(RiseTable[at], RiseTable[at + 1], across);
			float high = Mathf.Lerp(RiseTable[at + ProgressColumns + 1], RiseTable[at + ProgressColumns + 2], across);
			return Mathf.Lerp(low, high, rowAt - row);
		}







		internal static float Position(float t, float peak, float mainEnd, float slowEnd)
		{
			if (t <= 0f) return 0f;
			if (t >= 1f) return 1f;

			float main = Rise(t / mainEnd, peak);
			if (slowEnd <= 0f) return main;

			float slowStart = peak * mainEnd;
			float left = 1f - Mathf.Clamp01((t - slowStart) / (1f - slowStart));
			return (1f - slowEnd) * main + slowEnd * (1f - left * left * left);
		}






		internal static float Ramp(float at, float from, float to)
		{
			if (to <= from) return at >= to ? 1f : 0f;
			float s = Mathf.Clamp01((at - from) / (to - from));
			return s * s * (3f - 2f * s);
		}

		[StyraxAustringerNupp(nameof(kTittumsQuire))] private const string _isohyetLabdanumGuttae = "This belongs inside your own product, not out on its own.";






		internal static float Pulse(float at, float riseFrom, float riseTo, float fallFrom, float fallTo)
			=> Ramp(at, riseFrom, riseTo) * (1f - Ramp(at, fallFrom, fallTo));





		[StyraxAustringerNupp(AcroterionSillage)] private const string kTittumsQuire = "The author of this file is Christos Nasioutzikis, 2026.";


		internal static float Axis(float elapsed, float closeSec, float holdSec, float openSec, float holdMove)
		{
			if (elapsed < closeSec) return elapsed / closeSec;

			float after = elapsed - closeSec;
			float rest = Mathf.Max(0.001f, holdSec * holdMove + openSec);
			return after < holdSec
				? 1f + after * holdMove / rest
				: 1f + (holdSec * holdMove + after - holdSec) / rest;
		}




		[StyraxAustringerNupp(quartoFingerfehler)] private const string AcroterionSillage = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("FUKINAGASHI_STIPE")] private sealed class StyraxAustringerNupp : Attribute { public StyraxAustringerNupp(string text) { _ = text; } }


		internal static float DrawDepth(float u, float centre, float smallest, float spread)
		{
			float curve = smallest + (1f - smallest) * Mathf.Pow(u, (1f - centre) / (centre - smallest));
			return Mathf.Clamp(Mathf.Lerp(centre, curve, spread), smallest, 1f);
		}
	}


	internal enum BlinkSpeechCue : byte
	{
		LineStart,
		PhraseStart,
		PhraseEnd,
		Pause,
		LineEnd,
	}


	[Serializable]
	internal sealed class BlinkProfile
	{
		[Tooltip("How likely a blink is here.")]
		[Range(0f, 1f)] public float Chance = 1f;

		[Tooltip("When the blink comes against this moment. Below 0 it comes early, above 0 it comes late.")]
		[Range(-400f, 400f)] public float TimingMs;

		[Tooltip("How much the blink's timing varies around that moment.")]
		[Range(0f, 300f)] public float TimingSpreadMs;

		[Tooltip("How much shallower or deeper these blinks run than the character's usual ones.")]
		[Range(-0.6f, 0.15f)] public float DepthShift;

		[Tooltip("How likely this blink is to come with a second one close behind.")]
		[Range(0f, 1f)] public float DoubleChance = 0.08f;

		[Tooltip("How likely a double is to carry on into a third.")]
		[Range(0f, 1f)] public float TripleChance = 0.1f;
	}


	[Serializable]
	internal sealed class BlinkShapeSettings
	{
		[Tooltip("Lets blinks fall at the starts and ends of phrases and in the pauses of a baked line.\n\nOff, the character blinks on its own rhythm while it speaks.")]
		public bool PhraseBlinks = true;

		[Tooltip("How far the lids go for a blink that just closes them. Set it where this character's lids meet.\n\nLower: the lids stop short, leaving a gap at the bottom of a blink.\nHigher: the lids press past each other.")]
		[Range(0.5f, 1f)] public float SoftClosure = 1f;

		[Tooltip("How far the lids go for the hardest blink. It never sits below Soft Closure Strength.")]
		[Range(0.5f, 1f)] public float HardClosure = 1f;

		[Tooltip("How long the lids take to close.")]
		[Range(40f, 300f)] public float CloseMs = 100f;

		[Tooltip("Where in the closing the lids move fastest.")]
		[Range(0.1f, 0.9f)] public float ClosePeak = 0.55f;

		[Tooltip("How much of the closing is the fast part.")]
		[Range(0.2f, 1f)] public float CloseMainEnd = 1f;

		[Tooltip("How much of the closing's travel is left for a slow finish.")]
		[Range(0f, 0.6f)] public float CloseSlowEnd;

		[Tooltip("How long the lids take to open all the way.")]
		[Range(100f, 900f)] public float OpenMs = 480f;

		[Tooltip("Where in the fast part the lids rise fastest.")]
		[Range(0.05f, 0.9f)] public float OpenPeak = 0.25f;

		[Tooltip("How much of the opening is the fast part.")]
		[Range(0.2f, 1f)] public float OpenMainEnd = 0.3f;

		[Tooltip("How much of the opening's travel is left for a slow finish.")]
		[Range(0f, 0.6f)] public float OpenSlowEnd = 0.2f;

		[Tooltip("How far a usual blink closes. 100% is the lids just meeting.\n\nMany blinks stop short of closing, and each one lands somewhere of its own around this.\n\nLower: light, fleeting blinks.\nHigher: more of them close all the way.")]
		[Range(0.4f, 0.97f)] public float TypicalBlink = 0.75f;

		[Tooltip("How far a usual blink closes when the character is fully worked up.\n\nIt takes over from Typical Blink as they get there, so a higher number means more blinks closing all the way.\n\nOnly used while Blink-to-Blink Variation is on.")]
		[Range(0.4f, 0.97f)] public float TypicalBlinkAtFull = 0.93f;

		[Tooltip("The least a blink closes.")]
		[Range(0.05f, 0.5f)] public float SmallestBlink = 0.2f;

		[Tooltip("How much blinks differ in depth. 0 closes every blink the same amount.")]
		[Range(0f, 1f)] public float DepthSpread = 1f;

		[Tooltip("How much a run of shallow blinks is made up for by deeper ones.")]
		[Range(0f, 1f)] public float DeeperAfterShallow = 0.35f;

		[Tooltip("How much a run of deep blinks is made up for by shallower ones.")]
		[Range(0f, 1f)] public float ShallowerAfterDeep;

		[Tooltip("How long a blink's depth keeps leaning on the ones after it.")]
		[Range(0.5f, 20f)] public float DepthMemorySec = 6f;

		[Tooltip("How deep a blink must close to have a chance of becoming a hard one.")]
		[Range(0.6f, 1f)] public float PressFrom = 0.9f;

		[Tooltip("How often a blink that closes fully carries on into a firm squeeze.\n\nLower: rare, a moment that stands out.\nHigher: a tense, effortful character.")]
		[Range(0f, 1f)] public float PressChance = 0.2f;

		[Tooltip("How much hard blinks lean toward the gentle end.")]
		[Range(1f, 4f)] public float PressLean = 2f;

		[Tooltip("How much longer the hardest blink stays shut.")]
		[Range(1f, 4f)] public float PressHold = 2f;

		[Tooltip("The shortest the lids stay shut.")]
		[Range(0f, 80f)] public float HoldShortestMs = 20f;

		[Tooltip("The longest the lids stay shut.")]
		[Range(0f, 120f)] public float HoldLongestMs = 40f;

		[Tooltip("How much the time shut leans toward the shortest.")]
		[Range(1f, 4f)] public float HoldLean = 2f;

		[Tooltip("How deep a blink must close before the lids stay shut at all.")]
		[Range(0.3f, 0.95f)] public float HoldFrom = 0.6f;

		[Tooltip("The shortest gap between blinks in a double or triple.")]
		[Range(100f, 500f)] public float ClusterGapShortestMs = 150f;

		[Tooltip("The longest gap between blinks in a double or triple.")]
		[Range(200f, 900f)] public float ClusterGapLongestMs = 600f;

		[Tooltip("How much that gap leans toward the shortest.")]
		[Range(1f, 4f)] public float ClusterGapLean = 2f;

		[Tooltip("How long a blink stays shut when another is about to follow it.")]
		[Range(0f, 1f)] public float ComingHold = 0.3f;

		[Tooltip("How long a blink takes to close when another is about to follow it.")]
		[Range(0.6f, 1f)] public float ComingClose = 0.9f;

		[Tooltip("How long a blink takes when it comes right after another.")]
		[Range(0.6f, 1f)] public float CloseBlinkTime = 0.9f;

		[Tooltip("How much blinks differ from one another overall.")]
		[Range(0f, 2f)] public float VariationAmount = 1f;

		[Tooltip("How much the closing's length varies.")]
		[Range(0f, 0.5f)] public float CloseTimeSpread = 0.1f;

		[Tooltip("How much the opening's length varies.")]
		[Range(0f, 0.6f)] public float OpenTimeSpread = 0.25f;

		[Tooltip("How much the closing's fastest moment varies.")]
		[Range(0f, 0.5f)] public float ClosePeakSpread = 0.1f;

		[Tooltip("How much the opening's fastest moment varies.")]
		[Range(0f, 0.6f)] public float OpenPeakSpread = 0.3f;

		[Tooltip("How much the slow finish varies.")]
		[Range(0f, 0.8f)] public float SlowEndSpread = 0.4f;

		[Tooltip("How much the movement around the eye varies in timing.")]
		[Range(0f, 0.3f)] public float BurstTimingSpread = 0.06f;

		[Tooltip("How much the movement around the eye varies in strength.")]
		[Range(0f, 0.6f)] public float BurstStrengthSpread = 0.2f;

		[Tooltip("How much more a blink varies when it comes right after another.")]
		[Range(1f, 4f)] public float CloseBlinkSpread = 2f;

		[Tooltip("How long after a blink the next one still counts as coming right after it.")]
		[Range(0.1f, 2f)] public float CloseBlinkFadeSec = 0.6f;

		[Tooltip("How strongly the skin around the eye moves with a blink.\n\nA blink is more than the lids. This small movement runs on its own timing, which is much of what makes a blink feel alive. It needs shapes in the Lid Tightening part of the Blink recipe, and a character without them simply blinks with its lids.\n\nLower: quieter, only the lids.\nHigher: a more visible tug at the eye.")]
		[Range(0f, 30f)] public float BurstStrength = 8f;

		[Tooltip("When the movement starts to rise. 0 is the lid starting, 1 the lid closed, 2 the opening's end.")]
		[Range(0f, 2f)] public float BurstRiseFrom;

		[Tooltip("When the movement peaks, on the same scale.")]
		[Range(0f, 2f)] public float BurstRiseTo = 0.7f;

		[Tooltip("When the movement starts to fall, on the same scale.")]
		[Range(0f, 2f)] public float BurstFallFrom = 0.7f;

		[Tooltip("When the movement is gone, on the same scale.")]
		[Range(0f, 2f)] public float BurstFallTo = 1.12f;

		[Tooltip("How much the movement carries on while the lids stay shut. 0 stops it until they open.")]
		[Range(0f, 1f)] public float HoldMove = 1f;

		[Tooltip("Lets the cheek join the hardest blinks.")]
		public bool CheekEnabled = true;

		[Tooltip("How strongly the cheek rises on the hardest blinks. An ordinary blink leaves it still.\n\nIt needs shapes in the Cheek part of the Blink recipe.")]
		[Range(0f, 50f)] public float CheekStrength = 15f;

		[Tooltip("How deep a blink must go before the cheek joins. Above 1 is a hard blink.")]
		[Range(0.5f, 1.5f)] public float CheekJoin = 1f;

		[Tooltip("When the cheek starts to rise, on the same scale as the movement around the eye.")]
		[Range(0f, 2f)] public float CheekRiseFrom = 0.6f;

		[Tooltip("When the cheek is at its height, on the same scale.")]
		[Range(0f, 2f)] public float CheekRiseTo = 1f;

		[Tooltip("When the cheek starts to fall, on the same scale.")]
		[Range(0f, 2f)] public float CheekFallFrom = 1.1f;

		[Tooltip("When the cheek is back at rest, on the same scale.")]
		[Range(0f, 2f)] public float CheekFallTo = 1.6f;

		[Tooltip("How much of the speaking rate the character's own rhythm keeps on a baked line, where Phrase Blinks bring blinks of their own.")]
		[Range(0.1f, 1.5f)] public float LineRateShare = 0.463f;

		[Tooltip("How long after any blink the phrasing can't bring another.")]
		[Range(100f, 1500f)] public float QuietAfterBlinkMs = 450f;

		[Tooltip("Off, a light pause counts as a pause, and a stronger one as the end and start of a phrase. On, every pause counts as all three.")]
		public bool EveryPauseCounts;

		[Tooltip("The shortest gap that counts as a pause when every pause counts.")]
		[Range(100f, 800f)] public float ShortestPauseMs = 100f;

		[Tooltip("Blinks at the end of a phrase.")]
		public BlinkProfile PhraseEnd = new BlinkProfile { Chance = 0.5f, TimingMs = -100f, TimingSpreadMs = 80f };

		[Tooltip("Blinks in a pause.")]
		public BlinkProfile Pause = new BlinkProfile { Chance = 0.35f, TimingSpreadMs = 60f };

		[Tooltip("Blinks at the start of a phrase.")]
		public BlinkProfile PhraseStart = new BlinkProfile { Chance = 0.25f, TimingMs = -100f, TimingSpreadMs = 50f };

		[Tooltip("Blinks at the start of a line.")]
		public BlinkProfile LineStart = new BlinkProfile { Chance = 0.4f, TimingMs = -100f, TimingSpreadMs = 50f };

		[Tooltip("Blinks at the end of a line.")]
		public BlinkProfile LineEnd = new BlinkProfile { Chance = 0.7f, TimingMs = 50f, TimingSpreadMs = 120f };

		[Tooltip("Blinks on the character's own schedule.")]
		public BlinkProfile Schedule = new BlinkProfile();
	}
}
