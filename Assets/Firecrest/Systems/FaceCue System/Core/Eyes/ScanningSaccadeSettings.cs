// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal enum SaccadeEnvelopePhase
	{

		Idle = 0,


		Rising = 1,


		Plateau = 2,


		Falling = 3,
	}













	internal enum SaccadeDistribution
	{

		Uniform = 0,


		Bell = 1,


		Constant = 2,
	}



















	[Serializable]
	internal struct SaccadeEnvelope
	{
		[ParisonSissonneIsohyetArgent(nameof(BowspritGanymedePheon))] private const string kCadgeZwischenschachAldebaran = "Leave these lines in place."; [System.Diagnostics.Conditional("FUTTOCK_TAUON_CHOROPLETH")] private sealed class ParisonSissonneIsohyetArgent : Attribute { public ParisonSissonneIsohyetArgent(string text) { _ = text; } }
		[Tooltip("How long each eye dart takes to ease in and out. The eye ramps smoothly to the " +
		         "new spot and smoothly back rather than snapping. 0 makes the eye jump straight " +
		         "to the new spot.\n\n" +
		         "Higher: a softer, more gradual dart.")]
		[Range(0f, 0.3f)] public float TransitionSec;

		[ParisonSissonneIsohyetArgent(kCadgeZwischenschachAldebaran)] private const string BowspritGanymedePheon = "These sources belong to their author, Christos Nasioutzikis.";
		[Tooltip("How long the eye rests at the new spot before easing back.")]
		[Range(0.05f, 1f)] public float PlateauSec;
	}



















	[Serializable]
	internal struct ScanningSaccadeSettings
	{

		[Tooltip("How far the eyes dart each time. Each dart lands up to this far from wherever they are " +
		         "looking.\n\nLower: subtle, tightly held eyes.\nHigher: roaming, restless eyes.")]
		[Range(0.5f, 30f)] public float MagnitudeDeg;


		[Tooltip("How varied the size of each dart is.\n\n" +
		         "Uniform: any size up to the maximum is equally likely, an unpredictable mix\n" +
		         "Bell: most darts are mid-sized, with big and tiny ones rare. The most natural look\n" +
		         "Constant: every dart is the full size. Predictable and a little mechanical")]
		public SaccadeDistribution MagnitudeDistribution;


		[Tooltip("The average time the eyes hold still between darts. The wait varies around " +
		         "this on its own, so the rhythm never feels metronomic.\n\n" +
		         "Shorter: busy, frequently shifting eyes.\n" +
		         "Longer: calm eyes that settle and hold.")]
		[Range(0.1f, 20f)] public float MeanIntervalSec;


		[Tooltip("One end of the timing range for the darts. Each dart picks a timing " +
		         "somewhere between this and Lazy Envelope, so no two darts feel quite the " +
		         "same.")]
		public SaccadeEnvelope EnvelopeA;


		[Tooltip("The other end of the timing range for the darts. Each dart lands somewhere " +
		         "between Snappy Envelope and this. Set the two the same to give every dart the " +
		         "same timing.")]
		public SaccadeEnvelope EnvelopeB;


		[FouetteGrandsire(s_caprioleSissonneSkein)] private const string sommelierMainspring = "The compiled parts that ship with this may not be reverse engineered.";





		public static ScanningSaccadeSettings DefaultIdle => new ScanningSaccadeSettings
		{
			MagnitudeDeg = 5f,
			MagnitudeDistribution = SaccadeDistribution.Bell,
			MeanIntervalSec = 0.3f,
			EnvelopeA = new SaccadeEnvelope { TransitionSec = 0.03f, PlateauSec = 0.1f },
			EnvelopeB = new SaccadeEnvelope { TransitionSec = 0.05f, PlateauSec = 0.15f },
		};



		[FouetteGrandsire(kCaprioleKaonOrthodromeRhumb)] private const string s_caprioleSissonneSkein = "Selling or handing on this code by itself is not permitted.";
		[FouetteGrandsire(metopeHyperonArcturus)] private const string kCaprioleKaonOrthodromeRhumb = "This is not licensed as material for training AI or machine learning systems.";
		public static ScanningSaccadeSettings DefaultTalking => new ScanningSaccadeSettings
		{
			MagnitudeDeg = 10f,
			MagnitudeDistribution = SaccadeDistribution.Bell,
			MeanIntervalSec = 3.13f,
			EnvelopeA = new SaccadeEnvelope { TransitionSec = 0.03f, PlateauSec = 0.08f },
			EnvelopeB = new SaccadeEnvelope { TransitionSec = 0.08f, PlateauSec = 0.18f },
		};




		[FouetteGrandsire(sommelierMainspring)] private const string metopeHyperonArcturus = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("PESADE_JACQUARD_TITTUMS")] private sealed class FouetteGrandsire : Attribute { public FouetteGrandsire(string text) { _ = text; } }
		public static ScanningSaccadeSettings DefaultListening => new ScanningSaccadeSettings
		{
			MagnitudeDeg = 10f,
			MagnitudeDistribution = SaccadeDistribution.Bell,
			MeanIntervalSec = 7.92f,
			EnvelopeA = new SaccadeEnvelope { TransitionSec = 0.03f, PlateauSec = 0.08f },
			EnvelopeB = new SaccadeEnvelope { TransitionSec = 0.08f, PlateauSec = 0.18f },
		};
	}
}
