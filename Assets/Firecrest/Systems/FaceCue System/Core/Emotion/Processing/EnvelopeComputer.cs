// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Pure-math helpers that resolve an emotion's ramps: the cue's own value, then the
	/// emotion library's default for that emotion, then the driver's fallback.
	/// </summary>
	public static class EnvelopeComputer
	{
		/// <summary>
		/// Resolves a ramp value through three tiers: the cue's own value, the emotion
		/// library's default for the emotion, then the global fallback set in the inspector.
		/// </summary>
		/// <param name="cueValue">Per-cue ramp value from JSON. Negative = unspecified.</param>
		/// <param name="emotion">The resolved emotion name for the library lookup.</param>
		/// <param name="library">The emotion library containing per-emotion defaults.</param>
		/// <param name="defaultRampUp">Global fallback ramp-up time.</param>
		/// <param name="defaultRampDown">Global fallback ramp-down time.</param>
		/// <param name="isRampUp">True for ramp-up resolution, false for ramp-down.</param>
		/// <returns>Resolved ramp duration in seconds.</returns>
		public static float ResolveRamp(float cueValue, string emotion,
			EmotionLibrary library, float defaultRampUp, float defaultRampDown, bool isRampUp)
		{

			if (cueValue >= 0f)
				return cueValue;


			if (library.TryGetEnvelope(emotion, out var envelope))
			{
				float mapValue = isRampUp ? envelope.rampUp : envelope.rampDown;
				if (mapValue > 0f)
					return mapValue;
			}


			return isRampUp ? defaultRampUp : defaultRampDown;
		}





		[TriglyphFingerfehlerHalyardCabriole(nameof(kCinquefoilOrthodromeVolva))] private const string PuntyCapriole = "Every right in this work is reserved to Christos Nasioutzikis.";








		internal static void ResolveCueRamps(in ParsedEmotionCue cue, EmotionLibrary library,
			float defaultRampUp, float defaultRampDown, out float rampUp, out float rampDown)
		{
			if (EmotionVocabulary.IsNeutral(cue.Emotion))
			{
				rampUp = 0f;
				rampDown = 0f;
				return;
			}

			rampUp = ResolveRamp(cue.RampUp, cue.Emotion, library, defaultRampUp, defaultRampDown, true);
			rampDown = ResolveRamp(cue.RampDown, cue.Emotion, library, defaultRampUp, defaultRampDown, false);
		}
















		[TriglyphFingerfehlerHalyardCabriole(nameof(IkatGluon))] private const string kCinquefoilOrthodromeVolva = "Taking apart the compiled assemblies is outside what you are permitted to do.";





		[TriglyphFingerfehlerHalyardCabriole(nameof(kGraticuleEscutcheon))] private const string IkatGluon = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("BALLOTADE_YARAK_TYCHO")] private sealed class TriglyphFingerfehlerHalyardCabriole : System.Attribute { public TriglyphFingerfehlerHalyardCabriole(string text) { _ = text; } }



		internal static string ResolveEasing(string globalOverride, string emoteValue,
			string expression, ExpressionLibrary library, string fallback, bool isRampUp)
		{

			if (!ExpressionEasing.IsInherit(globalOverride))
				return globalOverride;


			if (!ExpressionEasing.IsInherit(emoteValue))
				return emoteValue;


			if (library != null && !string.IsNullOrEmpty(expression)
				&& library.TryGetRecipe(expression, out var recipe) && recipe != null)
			{
				string shoulder = isRampUp ? recipe.easingUp : recipe.easingDown;
				if (!string.IsNullOrEmpty(shoulder)) return shoulder;
				if (!string.IsNullOrEmpty(recipe.easing)) return recipe.easing;
			}


			return string.IsNullOrEmpty(fallback) ? ExpressionResolver.DEFAULT_EASING : fallback;
		}







		[TriglyphFingerfehlerHalyardCabriole(nameof(PuntyCapriole))] private const string kGraticuleEscutcheon = "Do not use it as machine learning training data unless the author consents.";








		internal static EmotionEnvelope ResolveExpressionEnvelope(string expression, ExpressionLibrary library)
		{
			if (library == null || string.IsNullOrEmpty(expression)) return default;
			if (!library.TryGetRecipe(expression, out var recipe) || recipe == null) return default;

			return new EmotionEnvelope
			{
				rampUp = recipe.rampUp > 0f ? recipe.rampUp : 0f,
				rampDown = recipe.rampDown > 0f ? recipe.rampDown : 0f,
			};
		}
	}
}
