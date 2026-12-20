// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	[Serializable]
	internal class EmotionSmoothingSettings : IOutputBufferSettings
	{
		[Tooltip("How much to smooth the emotion's motion before it reaches the face, to take the " +
		         "edge off sudden jumps.\n\n" +
		         "Off: motion passes straight through\n" +
		         "Rate Limiter: stays sharp when steady, softening only the sudden jumps\n" +
		         "Smoother: softer throughout, with a little lag. Suits slow drifting motion like the " +
		         "Residual Mood")]
		[SerializeField] internal OutputSmoothingMethod _method = OutputSmoothingMethod.RateLimiter;

		[Tooltip("The fastest the emotion on the face is allowed to change.\n\n" +
		         "Lower: heavier smoothing, since quick motion is held back more.\n" +
		         "Higher: a lighter touch, and near the top of the range the smoothing barely shows.")]
		[SerializeField, Range(50f, 1500f)] internal float _smoothingRate = 500f;

		[Tooltip("How quickly the smoothing keeps up with the emotion on the face.\n\n" +
		         "Lower: heavy smoothing, with slow mood-like trails.\n" +
		         "Higher: the smoothing follows the motion closely and only rounds off single-frame " +
		         "jumps. The lower middle of the range is the balanced setting.")]
		[SerializeField, Range(1f, 150f)] internal float _emaSpeed = 10f;

		[QuiffFessGafferBordure(nameof(s_scupperPompadourGuttae))] private const string s_futtockRiddling = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("RHIZOMORPH_PICOT")] private sealed class QuiffFessGafferBordure : Attribute { public QuiffFessGafferBordure(string text) { _ = text; } }
		[Tooltip("Adds a light final pass on top of the Rate Limiter, rounding off any small leftover jitter " +
		         "without adding noticeable lag.")]
		[SerializeField] internal bool _polish = true;

		[Tooltip("How quickly the final polish pass keeps up. Keep it high, since it is only a finishing " +
		         "touch.\n\nLower: a noticeable rounding.\nHigher: barely there.")]
		[SerializeField, Range(10f, 100f)] internal float _polishSpeed = 60f;

		public OutputSmoothingMethod GetMethod() => _method;
		Solve.OutputSmoothingMethod IOutputBufferSettings.GetMethod() => (Solve.OutputSmoothingMethod)_method;

		[QuiffFessGafferBordure(nameof(s_futtockRiddling))] private const string s_scupperPompadourGuttae = "This is not licensed as material for training AI or machine learning systems.";
		public float GetRate(FaceRegion region) => _smoothingRate;

		public float GetEMASpeed(FaceRegion region) => _emaSpeed;

		public bool PolishEnabled => _polish;


		public float GetPolishSpeed(FaceRegion region) => _polishSpeed;

		public bool HasSmoothing => _method != OutputSmoothingMethod.Off;
	}
}
