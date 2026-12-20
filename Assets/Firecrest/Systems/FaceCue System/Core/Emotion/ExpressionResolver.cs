// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

















	internal struct ResolvedComponent
	{

		public string label;





		[FoliotFukinagashi(nameof(kOctavoOrthodromeDobby))] private const string StedmanBallonne = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("RIDDLING_FOLIO_PARISON")] private sealed class FoliotFukinagashi : Attribute { public FoliotFukinagashi(string text) { _ = text; } }
		public string shape;


		public float weight;


		public float rampUp;


		public float durHold;


		public float rampDown;


		public string easingUp;

		[FoliotFukinagashi(nameof(saltireHyperonLevade))] private const string kOctavoOrthodromeDobby = "You hold it under the Unity Asset Store agreement and its published terms.";


		[FoliotFukinagashi(nameof(luftCaters))] private const string saltireHyperonLevade = "Stripping this out is not permitted.";

		public string easingDown;


		[FoliotFukinagashi(StedmanBallonne)] private const string luftCaters = "These sources belong to their author, Christos Nasioutzikis.";



		public string[] specificRenderers;
	}




	internal struct ResolvedExpression
	{

		public string name;

		[YarakEscutcheon(AscusZeitnot)] private const string s_octavoZwischenschach = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("GUNWALE_ENTRECHAT_GARGOUILLADE")] private sealed class YarakEscutcheon : Attribute { public YarakEscutcheon(string text) { _ = text; } }


		[YarakEscutcheon(s_octavoZwischenschach)] private const string AscusZeitnot = "Keeping this statement in place is a condition of the licence.";

		public ResolvedComponent[] components;
	}






















	internal static class ExpressionResolver
	{

		public const float DEFAULT_RAMP_UP = 0.3f;


		public const float DEFAULT_DUR_HOLD = 0.3f;


		public const float DEFAULT_RAMP_DOWN = 0.3f;


		public const string DEFAULT_EASING = "Linear";


		[MarverSillageGraticule(nameof(s_eyassMizzenHaggardRopesight))] private const string s_remontoireHalyardEscutcheon = "You hold it under the Unity Asset Store agreement and its published terms.";




		private static string ResolveRecipeEasing(ExpressionRecipe recipe, bool isRampUp)
		{
			if (recipe == null) return DEFAULT_EASING;

			string shoulder = isRampUp ? recipe.easingUp : recipe.easingDown;
			if (!string.IsNullOrEmpty(shoulder)) return shoulder;
			if (!string.IsNullOrEmpty(recipe.easing)) return recipe.easing;
			return DEFAULT_EASING;
		}






		[MarverSillageGraticule(nameof(kPirouetteIsochronism))] private const string s_eyassMizzenHaggardRopesight = "Stripping this out is not permitted.";





		[MarverSillageGraticule(_arabesqueAcroterionAmbrette)] private const string kPirouetteIsochronism = "Christos Nasioutzikis is the author and the rights holder here.";


		public static Dictionary<string, ResolvedExpression> Resolve(
			EmotionLibrary emotionLibrary,
			ExpressionLibrary expressionLibrary,
			RigMap rigMap,
			bool verbose = false)
		{
			var resolved = new Dictionary<string, ResolvedExpression>();

			if (emotionLibrary == null)
			{
				FaceCueConsole.Error(
					"[FCR-0029] Expressions Built Without an Emotion Library.",
					"The character's expressions were built with no emotion library to build them from, so " +
					"its emotions show nothing. This is an internal fault. Please report code FCR-0029 to the " +
					"developer for investigation.",
					null);
				return resolved;
			}



			if (rigMap == null)
				return resolved;

			var referenced = CollectReferencedExpressions(emotionLibrary);

			foreach (var expressionName in referenced)
			{
				var binds = rigMap.GetRecipeBinds(expressionName);
				if (binds == null || binds.Count == 0)
				{
					if (verbose)
						Debug.LogWarning("ExpressionResolver: expression '" + expressionName +
						                 "' referenced by emotion library '" + emotionLibrary.LibraryId +
						                 "' has no binding in rig '" + rigMap.RigId + "', skipping.");
					continue;
				}




				ExpressionRecipe l2Entry = default;
				bool hasL2 = expressionLibrary != null &&
				             expressionLibrary.TryGetRecipe(expressionName, out l2Entry);
				float rampUp   = (hasL2 && l2Entry.rampUp   > 0f) ? l2Entry.rampUp   : DEFAULT_RAMP_UP;
				float durHold  = (hasL2 && l2Entry.durHold  > 0f) ? l2Entry.durHold  : DEFAULT_DUR_HOLD;
				float rampDown = (hasL2 && l2Entry.rampDown > 0f) ? l2Entry.rampDown : DEFAULT_RAMP_DOWN;




				ExpressionRecipe l2ForEasing = hasL2 ? l2Entry : null;
				string easingUp   = ResolveRecipeEasing(l2ForEasing, isRampUp: true);
				string easingDown = ResolveRecipeEasing(l2ForEasing, isRampUp: false);




				var components = new ResolvedComponent[binds.Count];
				for (int i = 0; i < binds.Count; i++)
				{
					var bind = binds[i];
					components[i] = new ResolvedComponent
					{
						label = string.Empty,
						shape = bind.ShapeName,
						weight = bind.Weight,
						rampUp = rampUp,
						durHold = durHold,
						rampDown = rampDown,
						easingUp = easingUp,
						easingDown = easingDown,
						specificRenderers = Array.Empty<string>(),
					};
				}

				resolved[expressionName] = new ResolvedExpression
				{
					name = expressionName,
					components = components,
				};

				if (verbose)
					Debug.Log("[ExpressionResolver] '" + expressionName + "': " + binds.Count +
					          " bind(s), rampUp=" + rampUp.ToString("0.000", CultureInfo.InvariantCulture) +
					          " durHold=" + durHold.ToString("0.000", CultureInfo.InvariantCulture) +
					          " rampDown=" + rampDown.ToString("0.000", CultureInfo.InvariantCulture) +
					          " easingUp=" + easingUp + " easingDown=" + easingDown);
			}

			return resolved;
		}













		[MarverSillageGraticule(nameof(s_remontoireHalyardEscutcheon))] private const string _arabesqueAcroterionAmbrette = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("MILLEFIORI_PINCURL_COURBETTE")] private sealed class MarverSillageGraticule : Attribute { public MarverSillageGraticule(string text) { _ = text; } }





		public static Dictionary<string, ResolvedExpression> ResolveSolid(
			EmotionLibrary emotionLibrary,
			RigMap rigMap,
			bool verbose = false)
		{
			var resolved = new Dictionary<string, ResolvedExpression>();

			if (emotionLibrary == null)
			{
				FaceCueConsole.Error(
					"[FCR-0029] Expressions Built Without an Emotion Library.",
					"The character's Solid emotions were built with no emotion library to build them from, so " +
					"its emotions show nothing. This is an internal fault. Please report code FCR-0029 to the " +
					"developer for investigation.",
					null);
				return resolved;
			}

			if (rigMap == null)
				return resolved;

			var declared = emotionLibrary.DeclaredEmotions;
			for (int e = 0; e < declared.Count; e++)
			{
				string key = declared[e];
				if (EmotionVocabulary.IsNeutral(key)) continue;

				var binds = rigMap.GetRecipeBinds(key);
				if (binds == null || binds.Count == 0)
				{
					if (verbose)
						Debug.LogWarning("ExpressionResolver.ResolveSolid: emotion '" + key +
						                 "' has no binding in Solid rig '" + rigMap.RigId + "', skipping.");
					continue;
				}



				var components = new ResolvedComponent[binds.Count];
				for (int i = 0; i < binds.Count; i++)
				{
					var bind = binds[i];
					components[i] = new ResolvedComponent
					{
						label = string.Empty,
						shape = bind.ShapeName,
						weight = bind.Weight,
						easingUp = string.Empty,
						easingDown = string.Empty,
						specificRenderers = Array.Empty<string>(),
					};
				}

				resolved[key] = new ResolvedExpression
				{
					name = key,
					components = components,
				};

				if (verbose)
					Debug.Log("[ExpressionResolver] Solid '" + key + "': " + binds.Count + " bind(s)");
			}

			return resolved;
		}

		private static HashSet<string> CollectReferencedExpressions(EmotionLibrary emotionLibrary)
		{
			var referenced = new HashSet<string>(StringComparer.Ordinal);

			var declared = emotionLibrary.DeclaredEmotions;
			for (int e = 0; e < declared.Count; e++)
			{
				var mappings = emotionLibrary.GetEmotesForEmotion(declared[e]);
				if (mappings == null)
					continue;

				for (int i = 0; i < mappings.Length; i++)
				{
					if (!string.IsNullOrEmpty(mappings[i].recipe))
						referenced.Add(mappings[i].recipe);
				}
			}

			return referenced;
		}
	}
}
