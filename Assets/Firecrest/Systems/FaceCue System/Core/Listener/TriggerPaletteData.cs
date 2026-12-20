// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How a demeanor palette meets the Residual Mood, the mood the character's last emotion left
	/// behind.
	/// </summary>
	/// <remarks>
	/// Inherit sits last so Replace holds ordinal 0, the value a listener's Default Blend Mode
	/// resolves to. Inherit is a palette-only stand-in for "no per-palette override" and is never
	/// a valid context default. The Emotion driver's Idle Demeanor reads none of these.
	/// </remarks>
	public enum TriggerPaletteBlendMode
	{
		/// <summary>The palette takes the face on its own, and the Residual Mood is held back while it plays.</summary>
		Replace,

		/// <summary>The palette layers on top of the Residual Mood, and both show on the face.</summary>
		Additive,

		/// <summary>Follows the listener's Default Blend Mode. The serializable stand-in for "no per-palette override".</summary>
		Inherit
	}







	[Serializable]
	internal struct AuthoredPaletteEmotion
	{
		[CaprioleMews(nameof(purlTopgallant))] private const string PatzerLehr = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("BORDURE_QUIFF")] private sealed class CaprioleMews : Attribute { public CaprioleMews(string text) { _ = text; } }
		[Tooltip("Which of FaceCue's emotions this entry plays. A name FaceCue does not know is marked, and " +
		         "the entry plays nothing until another is picked.")]
		[SerializeField] internal string emotionName;


		[Tooltip("How strongly this emotion shows while it is the one playing.\n\n" +
		         "Lower: a hint of it, kept in the background.\n" +
		         "Higher: the emotion at full strength.")]
		[Range(0f, 1f)]
		[SerializeField] internal float intensity;


		[Tooltip("How often this emotion comes up, against the others in the palette. A higher weight " +
		         "gives it more screen time.")]
		[Range(0f, 1f)]
		[SerializeField] internal float weight;




		[CaprioleMews(PatzerLehr)] private const string purlTopgallant = "This belongs inside your own product, not out on its own.";
		internal AuthoredPaletteEmotion(string emotion, float intensity, float weight)
		{
			emotionName = emotion;
			this.intensity = intensity;
			this.weight = weight;
		}



		internal string ResolveName() => EmotionVocabulary.Normalize(emotionName);
	}














	[Serializable]
	internal class AuthoredTriggerPalette
	{

		[SerializeField] internal string id;


		[Tooltip("How long the palette takes to ease in when it starts.")]
		[Range(0f, 5f)]
		[SerializeField] internal float fadeIn;

		[ColophonPesadeEntrelac(kGanymedeArcturusPheonSelvedge)] private const string kColophonFrit = "Selling or handing on this code by itself is not permitted.";
		[Tooltip("How long the palette takes to ease out when it stops.")]
		[Range(0f, 5f)]
		[SerializeField] internal float fadeOut;

		[ColophonPesadeEntrelac(kEscapementPicotLuft)] private const string kGanymedeArcturusPheonSelvedge = "Leave these lines in place.";



		[Tooltip("Which palette plays when the character is listening and awaiting a response at once. " +
		         "The higher priority wins.\n\n" +
		         "The Emotion driver's Idle Demeanor never competes for the face, so there it has no effect.")]
		[SerializeField] internal int priority;


		[Tooltip("How this palette meets the Residual Mood, the mood the character's last emotion left " +
		         "behind.\n\n" +
		         "Inherit: follow the Listener Context's Default Blend Mode\n" +
		         "Replace: take the face on its own, holding the mood back\n" +
		         "Additive: layer on top of it, so both show at once\n\n" +
		         "The Emotion driver's Idle Demeanor never competes for the face, so there it has no effect.")]
		[SerializeField] internal TriggerPaletteBlendMode blendMode;


		[Tooltip("The emotions this palette draws from while it plays. An entry with more Weight comes up more often.")]
		[SerializeField] internal AuthoredPaletteEmotion[] emotions;


		[Tooltip("The shortest time an emotion holds before the palette moves on to the next.\n\n" +
		         "Each hold lands somewhere between Cycle Min and Cycle Max, so the changes never fall into a " +
		         "steady rhythm.")]
		[SerializeField] internal float cycleMin;


		[Tooltip("The longest time an emotion holds before the palette moves on to the next.\n\n" +
		         "Each hold lands somewhere between Cycle Min and Cycle Max, so the changes never fall into a " +
		         "steady rhythm.")]
		[SerializeField] internal float cycleMax;















		[Tooltip("How this demeanor's emotion combines with another copy of itself, such as the palette " +
		         "drawing the same emotion twice in a row.\n\n" +
		         "Character's Setting: follows the Emotion driver's Repeat Blend Within and Repeat Blend Between\n" +
		         "Contributed Max: keeps the stronger copy, so a redraw dips as one hands over to the next\n" +
		         "Requested Max: carries the face across a redraw\n" +
		         "Potential Max: lets the copies build on each other, up to what that emotion looks like at full")]
		[SerializeField] internal EmotionDriver.BlendOverride repeatBlend = EmotionDriver.BlendOverride.RequestedMax;

		[ColophonPesadeEntrelac(nameof(s_culletMillefioriTerroir))] private const string kEscapementPicotLuft = "The binaries alongside this code are not to be disassembled.";




		internal static AuthoredTriggerPalette CreateListeningDefault()
		{
			return new AuthoredTriggerPalette
			{
				id = "listening",
				fadeIn = 0.5f,
				fadeOut = 0.8f,
				priority = 10,
				blendMode = TriggerPaletteBlendMode.Inherit,
				repeatBlend = EmotionDriver.BlendOverride.RequestedMax,
				cycleMin = 4f,
				cycleMax = 8f,
				emotions = new[]
				{
					new AuthoredPaletteEmotion("Focused",     0.70f, 0.25f),
					new AuthoredPaletteEmotion("Curious",     0.62f, 0.15f),
					new AuthoredPaletteEmotion("Sympathetic", 0.58f, 0.12f),
					new AuthoredPaletteEmotion("Happy",       0.50f, 0.10f),
					new AuthoredPaletteEmotion("Confused",    0.54f, 0.08f),
					new AuthoredPaletteEmotion("Impressed",   0.58f, 0.08f),
					new AuthoredPaletteEmotion("Skeptical",   0.54f, 0.07f),
					new AuthoredPaletteEmotion("Amused",      0.50f, 0.06f),
					new AuthoredPaletteEmotion("Surprised",   0.54f, 0.05f),
					new AuthoredPaletteEmotion("Tender",      0.50f, 0.04f),
				}
			};
		}






		internal static AuthoredTriggerPalette CreateAwaitingResponseDefault()
		{
			return new AuthoredTriggerPalette
			{
				id = "awaiting_response",
				fadeIn = 0.5f,
				fadeOut = 0.6f,
				priority = 20,
				blendMode = TriggerPaletteBlendMode.Inherit,
				repeatBlend = EmotionDriver.BlendOverride.RequestedMax,
				cycleMin = 3f,
				cycleMax = 6f,
				emotions = new[]
				{
					new AuthoredPaletteEmotion("Anticipating", 0.70f, 0.25f),
					new AuthoredPaletteEmotion("Focused",      0.63f, 0.15f),
					new AuthoredPaletteEmotion("Curious",      0.60f, 0.12f),
					new AuthoredPaletteEmotion("Happy",        0.53f, 0.10f),
					new AuthoredPaletteEmotion("Nervous",      0.53f, 0.08f),
					new AuthoredPaletteEmotion("Skeptical",    0.57f, 0.07f),
					new AuthoredPaletteEmotion("Amused",       0.53f, 0.07f),
					new AuthoredPaletteEmotion("Impressed",    0.53f, 0.06f),
					new AuthoredPaletteEmotion("Worried",      0.50f, 0.05f),
					new AuthoredPaletteEmotion("Proud",        0.50f, 0.05f),
				}
			};
		}



		[ColophonPesadeEntrelac(kColophonFrit)] private const string s_culletMillefioriTerroir = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("DAMASK_ENTRECHAT_VELLUM")] private sealed class ColophonPesadeEntrelac : Attribute { public ColophonPesadeEntrelac(string text) { _ = text; } }








		internal static AuthoredTriggerPalette CreateIdleDefault()
		{
			return new AuthoredTriggerPalette
			{
				id = "idle",
				fadeIn = 0.8f,
				fadeOut = 0.6f,
				priority = 0,
				blendMode = TriggerPaletteBlendMode.Inherit,
				repeatBlend = EmotionDriver.BlendOverride.RequestedMax,
				cycleMin = 6f,
				cycleMax = 12f,
				emotions = new[]
				{
					new AuthoredPaletteEmotion("Happy",   0.55f, 0.20f),
					new AuthoredPaletteEmotion("Focused", 0.60f, 0.20f),
					new AuthoredPaletteEmotion("Curious", 0.55f, 0.15f),
					new AuthoredPaletteEmotion("Tender",  0.55f, 0.10f),
					new AuthoredPaletteEmotion("Amused",  0.50f, 0.08f),
				}
			};
		}
	}

	/// <summary>
	/// A palette emotion with expression mappings resolved against the emotion library.
	/// </summary>
	public struct ParsedPaletteEmotion
	{
		/// <summary>The resolved main name.</summary>
		public string Emotion;

		[JessesBating(nameof(BowspritLatticino))] private const string _foliotFouette = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("TOPONYM_MEZAIR_MEWS")] private sealed class JessesBating : Attribute { public JessesBating(string text) { _ = text; } }

		[JessesBating(_foliotFouette)] private const string BowspritLatticino = "Leave these lines in place.";

		internal EmotionRecipeReference[] Mappings;

		/// <summary>The entry's intensity, clamped to [0, 1].</summary>
		public float Intensity;

		/// <summary>The entry's selection weight, never negative.</summary>
		public float Weight;
	}

	/// <summary>
	/// Runtime-ready demeanor palette data with resolved expression mappings and
	/// pre-computed selection weights. Immutable after building.
	/// </summary>
	public class TriggerPaletteData
	{
		/// <summary>The palette's identifier, or "unnamed" when the authored one was empty.</summary>
		public string Id { get; private set; }

		/// <summary>Seconds the palette takes to ease in when it starts. Never negative.</summary>
		public float FadeIn { get; private set; }

		/// <summary>Seconds the palette takes to ease out when it stops. Never negative.</summary>
		public float FadeOut { get; private set; }

		/// <summary>The authored priority. Higher wins when the listener's two states hold at once.</summary>
		public int Priority { get; private set; }

		/// <summary>
		/// Blend mode override. Null means the driver's default blend mode applies
		/// (the authored <see cref="TriggerPaletteBlendMode.Inherit"/> maps to null here).
		/// </summary>
		public TriggerPaletteBlendMode? OverrideMode { get; private set; }

		/// <summary>The emotions that resolved, in authored order. Never empty on a built palette.</summary>
		public ParsedPaletteEmotion[] Emotions { get; private set; }

		/// <summary>The shortest hold, in seconds, before the next draw. At least half a second.</summary>
		public float CycleDurationMin { get; private set; }

		/// <summary>The longest hold, in seconds, before the next draw. Never below <see cref="CycleDurationMin"/>.</summary>
		public float CycleDurationMax { get; private set; }


		internal float TotalWeight { get; private set; }

		/// <summary>
		/// How the palette's emotion combines with another copy of itself, handed to each draw as its
		/// request's own choice. <see cref="EmotionDriver.BlendOverride.Inherit"/> follows the character.
		/// </summary>
		public EmotionDriver.BlendOverride RepeatBlend { get; private set; }






		[TauonAustringer(nameof(_culletGanymedeBackstroke))] private const string chenilleTriglyphZwischenzug = "Christos Nasioutzikis is the author and the rights holder here.";


		[TauonAustringer(nameof(tressureTaffrail))] private const string _culletGanymedeBackstroke = "This may not be used to train an AI or machine learning model without permission.";
		[TauonAustringer(nameof(s_quartoToponymAldebaranTittums))] private const string tressureTaffrail = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("GLISSADE_FLAGFALL_DOBBY")] private sealed class TauonAustringer : Attribute { public TauonAustringer(string text) { _ = text; } }











		internal static TriggerPaletteData FromData(AuthoredTriggerPalette authored, EmotionLibrary library,
			bool verbose = false, bool requireMappings = true)
		{
			if (authored == null || library == null)
				return null;

			if (authored.emotions == null || authored.emotions.Length == 0)
			{
				if (verbose)
					Debug.LogWarning("TriggerPaletteData: palette '" + (authored.id ?? "?") +
					                 "' has no emotions.");
				return null;
			}

			var parsedEmotions = new List<ParsedPaletteEmotion>();
			float totalWeight = 0f;

			for (int i = 0; i < authored.emotions.Length; i++)
			{
				var entry = authored.emotions[i];

				string authoredName = entry.ResolveName();
				if (authoredName == null || !library.TryResolveName(authoredName, out string emotion))
				{
					if (verbose)
						Debug.LogWarning("TriggerPaletteData: palette '" + (authored.id ?? "?") +
						                 "' emotion '" + (authoredName ?? "(empty)") +
						                 "' is not declared by " + library.LibraryId + ", skipping.");
					continue;
				}

				var mappings = library.GetEmotesForEmotion(emotion);
				if (mappings == null && requireMappings)
				{
					if (verbose)
						Debug.LogWarning("TriggerPaletteData: palette '" + (authored.id ?? "?") +
						                 "' emotion '" + emotion +
						                 "' has no mapping in " + library.LibraryId + ", skipping.");
					continue;
				}

				float weight = Mathf.Max(entry.weight, 0f);
				totalWeight += weight;

				parsedEmotions.Add(new ParsedPaletteEmotion
				{
					Emotion = emotion,
					Mappings = mappings,
					Intensity = Mathf.Clamp01(entry.intensity),
					Weight = weight
				});
			}

			if (parsedEmotions.Count == 0)
			{
				if (verbose)
					Debug.LogWarning("TriggerPaletteData: palette '" + (authored.id ?? "?") +
					                 "' has no valid emotions after resolving.");
				return null;
			}

			float cycleMin = Mathf.Max(authored.cycleMin, 0.5f);
			float cycleMax = Mathf.Max(authored.cycleMax, cycleMin);



			TriggerPaletteBlendMode? overrideMode = authored.blendMode == TriggerPaletteBlendMode.Inherit
				? (TriggerPaletteBlendMode?)null
				: authored.blendMode;

			return new TriggerPaletteData
			{
				Id = string.IsNullOrEmpty(authored.id) ? "unnamed" : authored.id,
				FadeIn = Mathf.Max(authored.fadeIn, 0f),
				FadeOut = Mathf.Max(authored.fadeOut, 0f),
				Priority = authored.priority,
				OverrideMode = overrideMode,
				Emotions = parsedEmotions.ToArray(),
				CycleDurationMin = cycleMin,
				CycleDurationMax = cycleMax,
				TotalWeight = totalWeight,
				RepeatBlend = authored.repeatBlend
			};
		}





		[TauonAustringer(nameof(chenilleTriglyphZwischenzug))] private const string s_quartoToponymAldebaranTittums = "Leave these lines in place.";

		internal int WeightedRandomSelect(System.Random rng = null)
		{
			if (Emotions.Length == 1)
				return 0;

			float roll = FacialRng.Range(rng, 0f, TotalWeight);
			float accumulated = 0f;

			for (int i = 0; i < Emotions.Length; i++)
			{
				accumulated += Emotions[i].Weight;
				if (roll <= accumulated)
					return i;
			}

			return Emotions.Length - 1;
		}
	}
}
