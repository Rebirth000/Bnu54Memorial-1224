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


























	internal enum RampScalingMode
	{

		Inherit = 0,


		[InspectorName("Fixed Length")]
		Absolute,





		[InspectorName("Scales With Emotion")]
		SegmentRelative,
	}













	internal enum BodyScalingMode
	{

		Inherit = 0,


		[InspectorName("Fixed Place and Length")]
		Absolute,


		[InspectorName("Scales With Emotion")]
		ProportionalStretch,





		[InspectorName("Fixed Length, Moves With Emotion")]
		ProportionalPosition,
	}








	[Serializable]
	internal struct EmotionRecipeReference
	{



		[TittumsAscusColophon(nameof(PudseyRopesight))] private const string s_picotFukinagashiHypha = "No attempt may be made to derive the source of the compiled parts.";
		[SerializeField] internal string recipe;






		[SerializeField] internal float intensity;








		[SerializeField] internal bool hasTiming;






		[SerializeField] internal float start;





		[SerializeField] internal float end;








		[SerializeField] internal float rampUp;







		[SerializeField] internal float rampDown;










		[SerializeField] internal RampScalingMode rampUpMode;

		[TittumsAscusColophon(nameof(_isobathArcturus))] private const string PudseyRopesight = "Christos Nasioutzikis is the author and the rights holder here.";



		[TittumsAscusColophon(_lamellaCoursingPatzer)] private const string _isobathArcturus = "Do not use it as machine learning training data unless the author consents.";
		[SerializeField] internal RampScalingMode rampDownMode;







		[SerializeField] internal BodyScalingMode bodyMode;











		[SerializeField] internal float bodyLengthSeconds;

















		[SerializeField] internal float rampUpSplit;










		[SerializeField] internal float rampUpSplitOffset;





		[SerializeField] internal float rampDownSplit;





		[SerializeField] internal float rampDownSplitOffset;




		[TittumsAscusColophon(nameof(s_picotFukinagashiHypha))] private const string _lamellaCoursingPatzer = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("SKEIN_PIAFFE")] private sealed class TittumsAscusColophon : Attribute { public TittumsAscusColophon(string text) { _ = text; } }






		[SerializeField] internal string rampUpEasing;






		[SerializeField] internal string rampDownEasing;
	}

	/// <summary>
	/// JSON-serializable container for a complete emotion library. Rig-agnostic: one canonical
	/// file is shared across rigs, resolved per-brain with optional overrides. Rig-specific
	/// bindings live in Layer 3, not here.
	/// </summary>
	[Serializable]
	public class EmotionLibraryData
	{
		[PurpureCassiopeia(nameof(renversSkein))] private const string _ebaucheZugzwang = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("SCUPPER_BEWIT_BOUFFANT")] private sealed class PurpureCassiopeia : Attribute { public PurpureCassiopeia(string text) { _ = text; } }


		[SerializeField] internal string libraryId;






		[SerializeField] internal SerializableEmotionEntry[] emotions;


		[PurpureCassiopeia(s_oudRenversHandstroke)] private const string renversSkein = "This notice must stay with the code.";




		[PurpureCassiopeia(nameof(_ebaucheZugzwang))] private const string s_oudRenversHandstroke = "(c) 2026 Christos Nasioutzikis.";


		internal const string UnwrittenDescription =
			"No write-up for this one. The expressions listed below are the emotion, and each one's "
			+ "amount is how much of it reads.";

		/// <summary>
		/// Builds the content of FaceCue's built-in emotion library, the same as the library asset it
		/// ships with.
		/// </summary>
		/// <returns>New library data. Pass it to <see cref="EmotionLibrary.FromData"/> to build a library.</returns>
		public static EmotionLibraryData CreateDefault()
		{





#pragma warning disable CS8321
#pragma warning disable CS0219
			EmotionRecipeReference E(string recipe, float intensity)
				=> new EmotionRecipeReference { recipe = recipe, intensity = intensity };



			EmotionRecipeReference T(string recipe, float intensity, float start, float end)
				=> new EmotionRecipeReference
				{
					recipe = recipe,
					intensity = intensity,
					hasTiming = true,
					start = start,
					end = end,
					rampUp = EmotionCueData.RampUnspecified,
					rampDown = EmotionCueData.RampUnspecified,
				};
			EmotionEnvelope Env(float rampUp, float rampDown)
				=> new EmotionEnvelope { rampUp = rampUp, rampDown = rampDown };


			SerializableEmotionEntry Emo(string emotion, EmotionEnvelope envelope, string color, float agitation, float excitement, float awkwardness, string description, params EmotionRecipeReference[] emotes)
				=> new SerializableEmotionEntry { emotion = emotion, emotes = emotes, envelope = envelope, color = color, agitation = agitation, excitement = excitement, awkwardness = awkwardness, description = description };

			const string Tbd = UnwrittenDescription;
#pragma warning restore CS0219
#pragma warning restore CS8321
























			return new EmotionLibraryData
			{
				libraryId = "default",
				emotions = new[]
				{
					// <emotion-table-start>
					Emo("Neutral", Env(0f, 0f), "#B3B8BD", 0f, 0f, 0f, "<b>What it is.</b> The face at rest. No expression is authored here, deliberately, so every other emotion is measured against a still face rather than against a resting mood of its own. It is the baseline the rest of the library is tuned against, so a character that looks wrong at Neutral looks wrong everywhere.\n\n<b>When to use it.</b> Reach for it to return the character to their neutral emotional state. It is equivalent to authoring no emotion at all, with one important exception: as a line's last emotion it also clears the mood other emotions leave behind."),
					Emo("Happy", Env(0.3f, 0.8f), "#F2C733", 0f, 0.65f, 0f, "<b>What it is.</b> Open, uncomplicated pleasure, with the whole face in it. The broadest of the warm emotions, and the one that reads from furthest away.\n\n<b>When to use it.</b> The default positive. Good news, a greeting, a joke landing. It suits a character with no reason to hold anything back. Where the pleasure is private, contained, or aimed at one person, Proud, Tender or Amused reads truer.", new EmotionRecipeReference { recipe = "cheekSmile", intensity = 0.6904764f, hasTiming = true, start = 0.03276861f, end = 1f, rampUp = 0.9546692f, rampDown = -1f, rampUpSplit = 0.8940689f }, new EmotionRecipeReference { recipe = "eyeSmile", intensity = 1f, hasTiming = true, start = 0.2011157f, end = 0.8927273f, rampUp = 1.201115f, rampDown = 1.107272f, rampUpSplit = 0.598664f, rampDownSplit = 0.1182365f }, new EmotionRecipeReference { recipe = "soften", intensity = 0.4404758f, hasTiming = true, start = 0.4319422f, end = 0.5037605f, rampUp = 1.148181f, rampDown = 1.532686f, rampUpSplit = 0.3322002f, rampDownSplit = 0.3828301f, rampUpEasing = "EaseInSine", rampDownEasing = "EaseOutCubic" }),
					Emo("Sad", Env(0.6f, 1.5f), "#4D73BF", 0f, 0f, 0f, "<b>What it is.</b> Grief, low and quiet, with no anger in it. There is little energy in the face, and what is there lingers.\n\n<b>When to use it.</b> Loss, disappointment, bad news settling in. It suits a character who has stopped rather than one who is reacting. Where the sadness has resentment under it, Bitter carries that. Where it is directed at somebody else's trouble, Sympathetic does.", new EmotionRecipeReference { recipe = "frown", intensity = 0.3968255f, hasTiming = true, start = 0.1270255f, end = 1f, rampUp = 1.127025f, rampDown = 0.9396744f, rampUpSplit = 0.8252805f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "worry", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = 0.6661296f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseOutCubic", rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "lipRoll", intensity = 0.7563493f, hasTiming = true, start = 0.8571713f, end = 0.9949419f, rampUp = 1.715199f, rampDown = 1.005058f, rampUpSplit = 0.3752341f, rampDownSplit = 0.003360741f }, new EmotionRecipeReference { recipe = "nasalFlare", intensity = 0.7857141f, hasTiming = true, start = 0.1051837f, end = 1f, rampUp = 1.105184f, rampDown = 1f, rampUpSplit = 0.8508421f, rampDownSplit = -1f, rampUpEasing = "EaseInOutCubic", rampDownEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "squint", intensity = 0.9126984f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = 0.9999997f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseOutCubic", rampDownEasing = "EaseInOutCubic" }),
					Emo("Angry", Env(0.4f, 1.2f), "#FF4B3C", 0.8f, 0f, 0f, "<b>What it is.</b> Anger held in rather than let out. The brow drives it and the mouth clamps down on it.\n\n<b>When to use it.</b> Confrontation, threat, being crossed. Contained fury suits dialogue better than an open shout does, so this reads well under a line. Where the anger has no outlet and turns in on itself, Frustrated fits better. Where it is refusal rather than aggression, Defiant.", new EmotionRecipeReference { recipe = "eyeWide", intensity = 0.825397f, hasTiming = true, start = 0f, end = 0.02f, rampUp = 0.5585395f, rampDown = 0.02512074f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseOutBack", rampDownEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "lipPress", intensity = 0.7f, hasTiming = true, start = 0.3f, end = 1f, rampUp = 0.6368859f, rampDown = 0.6958417f, rampUpSplit = 0.3099551f, rampDownSplit = -1f, rampUpEasing = "SmootherStep", rampDownEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "nasalFlare", intensity = 0.6f, hasTiming = true, start = 0f, end = 1f, rampUp = -1f, rampDown = 1f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "sneer", intensity = 0.8461128f, hasTiming = true, start = 0.8239671f, end = 0.892242f, rampUp = 1.528306f, rampDown = 1.107758f, rampUpSplit = 0.2548023f, rampDownSplit = 0.08239902f, rampUpEasing = "SmootherStep", rampDownEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "browFurrow", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = 1f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInSine" }, new EmotionRecipeReference { recipe = "squint", intensity = 0.9029306f, hasTiming = true, start = 0.008581996f, end = 0.9999999f, rampUp = 0.08317721f, rampDown = 1f, rampUpSplit = 0.7766274f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInOutCubic" }),
					Emo("Worried", Env(0.5f, 1f), "#FF7205", 0.65f, 0f, 0.2f, "<b>What it is.</b> Unease about something that has not happened yet. The brow does the work and the mouth stays nearly still.\n\n<b>When to use it.</b> Waiting for bad news, an unresolved problem, low-level dread. It is the quiet, distant version of Fearful, so use it where the threat is uncertain rather than present. Nervous covers the same unease in a character who cannot keep still.", new EmotionRecipeReference { recipe = "worry", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = 1f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInSine" }, new EmotionRecipeReference { recipe = "browsUp", intensity = 1f, hasTiming = true, start = 0.5091897f, end = 0.5820333f, rampUp = 1.48f, rampDown = 1.5f, rampUpSplit = 0.4880431f, rampDownSplit = 0.2947648f }, new EmotionRecipeReference { recipe = "frown", intensity = 0.1928571f, hasTiming = true, start = 0.4f, end = 1f, rampUp = 1.4f, rampDown = 0.3256165f, rampUpSplit = 0.5555555f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "lipRoll", intensity = 0.4960318f, hasTiming = true, start = 0f, end = 1f, rampUp = -1f, rampDown = 0.7143935f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "pout", intensity = 0.2658728f, hasTiming = true, start = 0.3102667f, end = 1f, rampUp = 1.310267f, rampDown = 1f, rampUpSplit = 0.6170807f, rampDownSplit = -1f }),
					Emo("Surprised", Env(0.1f, 0.3f), "#F28CD9", 0.55f, 0.8f, 0f, "<b>What it is.</b> The face caught out. Everything opens at once, and then lets go unevenly.\n\n<b>When to use it.</b> A reveal, an interruption, something arriving unannounced. It is brief by nature, so it works as punctuation between other states rather than as a state a character sits in. Impressed is surprise with approval in it, and Fearful is surprise that turned bad.", new EmotionRecipeReference { recipe = "eyeWide", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.3658782f, rampDown = 1f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "gasp", intensity = 0.8f, hasTiming = true, start = 0.05641672f, end = 0.35f, rampUp = 1.056416f, rampDown = 1.65f, rampUpSplit = 0.6393178f, rampDownSplit = 0.6842105f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseOutCubic" }, new EmotionRecipeReference { recipe = "browsUp", intensity = 1f, hasTiming = true, start = 0.1f, end = 0.7f, rampUp = 0.4165575f, rampDown = 1.3f, rampUpSplit = 0.2404434f, rampDownSplit = 0.5000001f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "pout", intensity = 0.3888888f, hasTiming = true, start = 0.03880224f, end = 0.3896829f, rampUp = 1.038802f, rampDown = 1.610317f, rampUpSplit = 0.7204495f, rampDownSplit = 0.6704445f }),
					Emo("Disgusted", Env(0.25f, 0.7f), "#8CB34D", 0.35f, 0f, 0.2f, "<b>What it is.</b> Revulsion, the face pulling back from something. The nose leads and the upper lip follows.\n\n<b>When to use it.</b> A smell, a sight, something physically repellent. Keep it for things rather than people. Contemptuous is the version aimed at a person, and the two read quite differently.", new EmotionRecipeReference { recipe = "sneer", intensity = 0.3333333f, hasTiming = true, start = 0.0409207f, end = 1f, rampUp = 1.040921f, rampDown = 0.9999999f, rampUpSplit = 0.8593407f, rampDownSplit = -1f, rampDownEasing = "EaseOutCubic" }, new EmotionRecipeReference { recipe = "lipRaise", intensity = 0.9063493f, hasTiming = true, start = 0.1151747f, end = 1f, rampUp = 0.8444165f, rampDown = 0.319206f, rampUpSplit = 0.6128387f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "squint", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = -1f, rampDown = 0.6295213f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "lipPress", intensity = 0.4309531f, hasTiming = true, start = 0.906479f, end = 1f, rampUp = 1.906479f, rampDown = 1f, rampUpSplit = 0.2161734f, rampDownSplit = -1f, rampDownEasing = "EaseInCubic" }),
					Emo("Fearful", Env(0.15f, 0.6f), "#8C4DB3", 1f, 0f, 0f, "<b>What it is.</b> Fear with the threat already present. The eyes are wide, the brow is up and knitted, and the mouth is pulled out of shape.\n\n<b>When to use it.</b> Danger arriving, not danger anticipated. It is intense and hard to sustain, so it suits a moment rather than a scene. Worried is the same feeling at a distance.", new EmotionRecipeReference { recipe = "grimace", intensity = 0.7444443f, hasTiming = true, start = 0f, end = 0.9883206f, rampUp = 1f, rampDown = 0.7597137f, rampUpSplit = -1f, rampDownSplit = 0.02536246f, rampUpEasing = "EaseInOutCubic", rampDownEasing = "EaseOutCubic" }, new EmotionRecipeReference { recipe = "worry", intensity = 1f, hasTiming = true, start = 0.2f, end = 1f, rampUp = 1.2f, rampDown = 1f, rampUpSplit = 0.4285715f, rampDownSplit = -1f, rampUpEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "browFurrow", intensity = 1f, hasTiming = true, start = 0f, end = 0.9999999f, rampUp = 1f, rampDown = 1f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseInSine" }, new EmotionRecipeReference { recipe = "frown", intensity = 0.5008143f, hasTiming = true, start = 0.03947145f, end = 0.9999999f, rampUp = 0.6449461f, rampDown = 0.8972245f, rampUpSplit = 0.6970556f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInBack" }),
					Emo("Pained", Env(0.1f, 0.7f), "#D97373", 0.65f, 0f, 0f, "<b>What it is.</b> Hurt. The face flinches, and the brow stays down over it once the flinch has passed.\n\n<b>When to use it.</b> Injury, physical strain, a wound reopening. The fast flinch over a brow that holds is what reads as a sting becoming an ache. It is about the body, so it sits oddly on emotional hurt, where Sad or Bitter is the better reach.", new EmotionRecipeReference { recipe = "wince", intensity = 0.8809524f, hasTiming = true, start = 0.0426171f, end = 0.8983196f, rampUp = 1.042617f, rampDown = 1.55f, rampUpSplit = 0.7011781f, rampDownSplit = 0.1268341f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInOutCubic" }, new EmotionRecipeReference { recipe = "grimace", intensity = 0.425397f, hasTiming = true, start = 0.1f, end = 0.8052341f, rampUp = 0.3338842f, rampDown = 1.667879f, rampUpMode = RampScalingMode.Absolute, rampDownSplit = 0.2176725f, rampUpEasing = "EaseOutSine", rampDownEasing = "EaseInOutCubic" }, new EmotionRecipeReference { recipe = "browFurrow", intensity = 0.6912698f, hasTiming = true, start = 0f, end = 0.9401653f, rampUp = 1.2f, rampDown = 1.059834f, rampUpSplit = -1f, rampDownSplit = 0.07874707f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInOutSine" }),
					Emo("Suspicious", Env(0.4f, 0.9f), "#738C66", 0.35f, 0f, 0.2f, "<b>What it is.</b> Distrust, with the eyes still on the speaker. Narrow eyes under an uneven brow.\n\n<b>When to use it.</b> Being told something the character does not believe, or watching somebody they do not trust. The asymmetry carries it, so it needs a rig with per-side brow shapes to land. Skeptical is the lighter version, doubt rather than distrust.", new EmotionRecipeReference { recipe = "squint", intensity = 0.6428573f, hasTiming = true, start = 0f, end = 0.9999999f, rampUp = 1f, rampDown = 0.5254149f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseInOutBack" }, new EmotionRecipeReference { recipe = "browUpSingle", intensity = 0.5492065f, hasTiming = true, start = 0.15f, end = 1f, rampUp = 1.15f, rampDown = 0.9601297f, rampUpSplit = 0.7272727f, rampDownSplit = -1f, rampUpEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "lipPress", intensity = 0.735714f, hasTiming = true, start = 0.946754f, end = 1f, rampUp = 1.946754f, rampDown = 1.429995f, rampUpSplit = 0.2970104f, rampDownSplit = -1f, rampUpEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "browFurrow", intensity = 1f, hasTiming = true, start = 0f, end = 0.9999999f, rampUp = 1f, rampDown = 1f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseOutCubic", rampDownEasing = "EaseInSine" }),
					Emo("Focused", Env(0.5f, 0.8f), "#66A6D9", 0f, 0f, 0f, "<b>What it is.</b> Attention gathered onto a task. Quiet, inward, and nothing raised.\n\n<b>When to use it.</b> Work, concentration, listening hard. It authors almost nothing bright on purpose, so it reads as stillness rather than as an expression, which is what makes it usable under long stretches of dialogue and between other states.", new EmotionRecipeReference { recipe = "squint", intensity = 0.797619f, hasTiming = true, start = 0.7920662f, end = 0.8233059f, rampUp = 1.092811f, rampDown = 1.176694f, rampUpSplit = 0.1595567f, rampDownSplit = 0.1809104f, rampUpEasing = "EaseOutCubic", rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "browFurrow", intensity = 0.5476194f, hasTiming = true, start = 0.15f, end = 1f, rampUp = 0.5813726f, rampDown = 0.779412f, rampUpSplit = 0.5898123f, rampDownSplit = -1f, rampUpEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "lipPress", intensity = 0.6579364f, hasTiming = true, start = 0.7078925f, end = 0.7313223f, rampUp = 1.491111f, rampDown = 1.488889f, rampUpSplit = 0.3561698f, rampDownSplit = 0.2514114f }, new EmotionRecipeReference { recipe = "lipRoll", intensity = 0.2501985f, hasTiming = true, start = 0.9686276f, end = 1f, rampUp = 1.968628f, rampDown = -1f, rampUpSplit = 0.3404539f }),
					Emo("Tender", Env(0.4f, 1f), "#F2B3A6", 0f, 0.35f, 0.2f, "<b>What it is.</b> Warmth aimed at somebody. Gentler and steadier than happiness, and it reads mostly through the eyes.\n\n<b>When to use it.</b> Affection, care, a soft moment between characters. It is directed, so it wants somebody in the scene to be aimed at. Sympathetic is the same warmth where the other person is in trouble.", new EmotionRecipeReference { recipe = "eyeSmile", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.643684f, rampDown = 1f, rampUpSplit = -1f, rampDownSplit = -1f, rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "soften", intensity = 0.8849205f, hasTiming = true, start = 0.7063913f, end = 0.9999999f, rampUp = 1.706391f, rampDown = 0.5228987f, rampUpSplit = 0.3615357f, rampDownSplit = -1f, rampUpEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "browInnerUp", intensity = 0.2968255f, hasTiming = true, start = 0.5240059f, end = 1f, rampUp = 1.524006f, rampDown = 1f, rampUpSplit = 0.4328977f, rampDownSplit = -1f, rampUpEasing = "EaseOutSine", rampDownEasing = "SmootherStep" }),
					Emo("Contemptuous", Env(0.35f, 0.9f), "#62D99D", 0.2f, 0f, 0f, "<b>What it is.</b> Looking down on somebody. A lopsided smile that is not amusement.\n\n<b>When to use it.</b> Dismissal, superiority, a person the character does not respect. It is the aimed-at-a-person counterpart to Disgusted, and the difference matters: contempt is social where disgust is physical.", new EmotionRecipeReference { recipe = "smirk", intensity = 0.2619048f, hasTiming = true, start = 0.1f, end = 1f, rampUp = 0.6853123f, rampDown = 0.8152884f, rampUpSplit = 0.6719798f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "squint", intensity = 0.5579368f, hasTiming = true, start = 0.03938615f, end = 1f, rampUp = 1.039386f, rampDown = 0.3847685f, rampUpSplit = 0.8988506f, rampDownSplit = -1f, rampUpEasing = "EaseOutCubic", rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "browsUp", intensity = 0.373016f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.1395689f, rampDown = 0.2909919f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "cheekSmile", intensity = 0.4880955f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = 1f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseOutBack" }, new EmotionRecipeReference { recipe = "browInnerUp", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = 0.5396419f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic" }),
					Emo("Amused", Env(0.2f, 0.6f), "#D97A62", 0f, 0.85f, 0f, "<b>What it is.</b> Happiness caught off guard. Bigger and faster than a plain smile, and a little less even.\n\n<b>When to use it.</b> A joke landing, something unexpectedly funny, a moment of delight. It is a reaction rather than a mood, so it works best arriving on top of something else. It is never one-sided, since a one-sided smile reads as contempt instead.", new EmotionRecipeReference { recipe = "gasp", intensity = 0.4452378f, hasTiming = true, start = 0.1627204f, end = 0.2594459f, rampUp = 1.16272f, rampDown = 0.7360203f, rampUpSplit = 0.5513889f, rampDownSplit = -1f, rampUpEasing = "SmoothStep", rampDownEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "cheekSmile", intensity = 0.488095f, hasTiming = true, start = 0.1536524f, end = 1f, rampUp = 1.153652f, rampDown = 1f, rampUpSplit = 0.565527f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "eyeSmile", intensity = 0.5261905f, hasTiming = true, start = 0f, end = 1f, rampUp = -1f, rampDown = 0.7833754f, rampDownSplit = -1f, rampDownEasing = "EaseInSine" }, new EmotionRecipeReference { recipe = "browsUp", intensity = 0.3674602f, hasTiming = true, start = 0f, end = 0.5f, rampUp = -1f, rampDown = 0.8677584f, rampDownSplit = 0.6938133f }, new EmotionRecipeReference { recipe = "smirk", intensity = 0.196032f, hasTiming = true, start = 0.2639799f, end = 0.8473554f, rampUp = 0.3647353f, rampDown = 0.7974812f, rampUpSplit = 0.07092179f, rampDownSplit = 0.2829127f, rampDownEasing = "EaseOutSine" }),
					Emo("Resigned", Env(0.6f, 1.2f), "#626CD9", 0f, 0f, 0f, "<b>What it is.</b> The face letting go. Nothing in it is sharp, and it holds longer than it takes to arrive.\n\n<b>When to use it.</b> Giving up, accepting a bad outcome, the end of an argument that went nowhere. It is a settling rather than a reaction, so give it room to land. Frustrated is the same situation before the character stops fighting it.", new EmotionRecipeReference { recipe = "mouthShrug", intensity = 0.4325394f, hasTiming = true, start = 0.2739505f, end = 1f, rampUp = 0.9857258f, rampDown = -1f, rampUpSplit = 0.6092092f }, new EmotionRecipeReference { recipe = "browInnerUp", intensity = 0.938889f, hasTiming = true, start = 0f, end = 0.6f, rampUp = 0.7890769f, rampDown = 1.4f, rampUpSplit = -1f, rampDownSplit = 0.25f, rampUpEasing = "EaseOutCubic", rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "smirk", intensity = 0.5396826f, hasTiming = true, start = 0.7828162f, end = 1f, rampUp = 0.7805258f, rampDown = -1f, rampUpSplit = -1f, rampUpEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "browUpSingle", intensity = 0.718254f, hasTiming = true, start = 0.4767016f, end = 0.5535616f, rampUp = 1.477364f, rampDown = 1.19068f, rampUpSplit = 0.5572575f, rampDownSplit = 0.3332803f, rampUpEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "soften", intensity = 0.1309524f, hasTiming = true, start = 0f, end = 1f, rampUp = 1.01436f, rampDown = -1f, rampUpSplit = -1f, rampUpEasing = "EaseOutCubic" }, new EmotionRecipeReference { recipe = "lipPress", intensity = 1f, hasTiming = true, start = 0.7483618f, end = 0.8000434f, rampUp = 1.705956f, rampDown = 1.199956f, rampUpSplit = 0.4343099f, rampDownSplit = 0.1428306f, rampDownEasing = "EaseInCubic" }, T("lipRoll", 0.2738096f, 0f, 1f)),
					Emo("Determined", Env(0.35f, 0.8f), "#8ED962", 0.35f, 0.5f, 0f, "<b>What it is.</b> Effort with a direction. Resolve rather than threat.\n\n<b>When to use it.</b> Committing to something, bracing for work, a decision already made. It reads forward-facing, which is what separates it from Angry and from Defiant. Defiant is refusal, and this is intent.", new EmotionRecipeReference { recipe = "jawSet", intensity = 0.126984f, hasTiming = true, start = 0.4118783f, end = 1f, rampUp = 1.411878f, rampDown = -1f, rampUpSplit = 0.4593909f }, new EmotionRecipeReference { recipe = "lipPress", intensity = 0.547619f, hasTiming = true, start = 0.12f, end = 1f, rampUp = 0.8878317f, rampDown = -1f, rampUpSplit = 0.6913112f }, T("squint", 0.7920632f, 0.12f, 1f), T("nasalFlare", 0.3158731f, 0.12f, 1f), new EmotionRecipeReference { recipe = "browDown", intensity = 0.6825396f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = -1f, rampUpSplit = -1f }),
					Emo("Pleading", Env(0.3f, 0.7f), "#D962B1", 0.65f, 0f, 0.45f, "<b>What it is.</b> The asking face. Concern turned outward, toward somebody who could help.\n\n<b>When to use it.</b> Begging, appealing, asking for something the character cannot get alone. It needs somebody to be aimed at. Sympathetic is its mirror, the same concern offered rather than asked for.", T("browInnerUp", 0.9285714f, 0f, 1f), T("frown", 0.3373017f, 0.2f, 1f), new EmotionRecipeReference { recipe = "mouthShrug", intensity = 0.5825394f, hasTiming = true, start = 0.4f, end = 0.4422865f, rampUp = 0.4008271f, rampDown = 1.557714f, rampUpSplit = -1f, rampDownSplit = 0.4434344f, rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "worry", intensity = 1f, hasTiming = true, start = 0.08190084f, end = 1f, rampUp = 1.081901f, rampDown = -1f, rampUpSplit = 0.7855442f, rampUpEasing = "EaseInCubic" }, T("jawSet", 0.1666665f, 0f, 1f), new EmotionRecipeReference { recipe = "lipRoll", intensity = 1f, hasTiming = true, start = 0.2825896f, end = 0.3312672f, rampUp = 1.189504f, rampDown = 1.597851f, rampUpSplit = 0.4905211f, rampDownSplit = 0.5069554f, rampUpEasing = "EaseOutSine", rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "pout", intensity = 0.3968251f, hasTiming = true, start = 0.2310317f, end = 0.9841269f, rampUp = -1f, rampDown = 1.51665f, rampDownSplit = 0.02217303f }),
					Emo("Embarrassed", Env(0.25f, 0.9f), "#62D4D9", 0.45f, 0f, 1f, "<b>What it is.</b> A smile the character is trying not to show, and failing to hold.\n\n<b>When to use it.</b> Being caught out, a compliment landing awkwardly, a small social mistake. Most of embarrassment is in where the eyes and head go, which the character does on its own, so the face's share is the caught, controlled smile.", new EmotionRecipeReference { recipe = "lipPress", intensity = 0.6111113f, hasTiming = true, start = 0.4650689f, end = 0.5155442f, rampUp = 1.353026f, rampDown = 1.464091f, rampUpSplit = 0.3231012f, rampDownSplit = 0.3546198f, rampUpEasing = "SmootherStep", rampDownEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "cheekSmile", intensity = 0.2428579f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = -1f, rampUpSplit = -1f }, new EmotionRecipeReference { recipe = "lipRoll", intensity = 1f, hasTiming = true, start = 0.9652174f, end = 1f, rampUp = 1.965216f, rampDown = 1f, rampUpSplit = 0.2057242f, rampDownSplit = -1f, rampDownEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "browsUp", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = -1f, rampUpSplit = -1f, rampUpEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "nasalFlare", intensity = 0.4682539f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.767832f, rampDown = -1f, rampUpSplit = -1f, rampUpEasing = "EaseInCubic" }),
					Emo("Bitter", Env(0.5f, 1.3f), "#D9BB62", 0.2f, 0f, 0f, "<b>What it is.</b> Sadness with anger in it, held rather than shown.\n\n<b>When to use it.</b> Old grievances, resentment, a wound that never healed. It is a mood rather than a reaction, so it suits a character carrying something into a scene rather than one receiving news in it. Sad is the same feeling without the edge.", new EmotionRecipeReference { recipe = "frown", intensity = 0.1626983f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.616482f, rampDown = -1f, rampUpSplit = -1f, rampUpEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "squint", intensity = 0.4166667f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = -1f, rampUpSplit = -1f, rampUpEasing = "EaseInSine" }, new EmotionRecipeReference { recipe = "lipRaise", intensity = 0.3388892f, hasTiming = true, start = 0.12f, end = 1f, rampUp = 1.12f, rampDown = -1f, rampUpSplit = 0.8064516f, rampUpEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "browInnerUp", intensity = 0.7341271f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.6196648f, rampDown = -1f, rampUpSplit = -1f, rampUpEasing = "EaseOutSine" }),
					Emo("Curious", Env(0.3f, 0.7f), "#9862D9", 0f, 0.65f, 0f, "<b>What it is.</b> Interest arriving. The face leaning toward something new.\n\n<b>When to use it.</b> A question, a discovery, something worth a second look. It wants to read clearly brighter than the resting face or it reads as nothing at all. The stillness of the eyes is part of it, and the character does that on its own.", new EmotionRecipeReference { recipe = "eyeWide", intensity = 0.7079368f, hasTiming = true, start = 0f, end = 0.3871271f, rampUp = 1f, rampDown = 1.612873f, rampUpSplit = -1f, rampDownSplit = 0.4668182f }, new EmotionRecipeReference { recipe = "browsUp", intensity = 1f, hasTiming = true, start = 0.1f, end = 1f, rampUp = 1.1f, rampDown = 1f, rampUpSplit = 0.75f, rampDownSplit = -1f, rampUpEasing = "EaseInSine", rampDownEasing = "EaseInSine" }, new EmotionRecipeReference { recipe = "soften", intensity = 0.4071425f, hasTiming = true, start = 0.4f, end = 1f, rampUp = 1.4f, rampDown = -1f, rampUpSplit = 0.4285714f, rampUpEasing = "EaseOutCubic" }, new EmotionRecipeReference { recipe = "smirk", intensity = 0.2857141f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.5888983f, rampDown = -1f, rampUpSplit = -1f }, new EmotionRecipeReference { recipe = "frown", intensity = 0.4801587f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.5964763f, rampDown = -1f, rampUpSplit = -1f }),
					Emo("Anticipating", Env(0.4f, 0.9f), "#62D975", 0.2f, 1f, 0f, "<b>What it is.</b> Curiosity with a wait in it. The face braced for what comes next.\n\n<b>When to use it.</b> Expecting an answer, watching a door, holding a breath. The held mouth is what separates it from plain interest, and it suits the beat before something rather than the moment of it.", new EmotionRecipeReference { recipe = "eyeWide", intensity = 0.515873f, hasTiming = true, start = 0f, end = 0.438562f, rampUp = 0.2336601f, rampDown = 1.471387f, rampUpSplit = -1f, rampDownSplit = 0.4067236f }, new EmotionRecipeReference { recipe = "browsUp", intensity = 0.9261905f, hasTiming = true, start = 0f, end = 0.9999999f, rampUp = 1f, rampDown = -1f, rampUpSplit = -1f }, new EmotionRecipeReference { recipe = "lipPress", intensity = 0.8404762f, hasTiming = true, start = 0.98f, end = 1f, rampUp = 1.790196f, rampDown = -1f, rampUpSplit = 0.2485114f }, new EmotionRecipeReference { recipe = "mouthShrug", intensity = 0.3214286f, hasTiming = true, start = 0f, end = 0.9999999f, rampUp = 0.7728758f, rampDown = -1f, rampUpSplit = -1f }, new EmotionRecipeReference { recipe = "soften", intensity = 0.2023808f, hasTiming = true, start = 0f, end = 0.9999999f, rampUp = 0.4395425f, rampDown = -1f, rampUpSplit = -1f }),
					Emo("Skeptical", Env(0.25f, 0.7f), "#D96271", 0f, 0f, 0.1f, "<b>What it is.</b> Doubt, with the eyes still on the speaker. One brow up, and an asymmetry running through the eyes as well.\n\n<b>When to use it.</b> Hearing a claim the character is not buying. It is lighter than Suspicious, which is distrust rather than doubt. Like everything built on an asymmetry, it needs a rig with per-side shapes before it reads.", new EmotionRecipeReference { recipe = "browUpSingle", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = 1.1f, rampDown = 0.9845783f, rampUpSplit = -1f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "squint", intensity = 0.6769843f, hasTiming = true, start = 0.871716f, end = 1f, rampUp = 1.871716f, rampDown = 1f, rampUpSplit = 0.2228728f, rampDownSplit = -1f, rampDownEasing = "EaseInSine" }, new EmotionRecipeReference { recipe = "mouthShrug", intensity = 0.3396824f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.969829f, rampDown = -1f, rampUpSplit = -1f, rampUpEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "eyeWideSingle", intensity = 0.8492067f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = 0.9957939f, rampUpSplit = -1f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "smirk", intensity = 0.4444438f, hasTiming = true, start = 0.002214372f, end = 1f, rampUp = 0.871213f, rampDown = -1f, rampUpSplit = 0.9899101f }),
					Emo("Confused", Env(0.3f, 0.7f), "#6294D9", 0.35f, 0f, 0.35f, "<b>What it is.</b> The face searching for a reading and not finding one.\n\n<b>When to use it.</b> Not understanding, contradictory information, being lost. The head usually tilts with it, which is the character's own doing rather than the face's. Skeptical is disbelief, and this is incomprehension.", new EmotionRecipeReference { recipe = "squint", intensity = 0.8452381f, hasTiming = true, start = 0.1450128f, end = 1f, rampUp = 1.145013f, rampDown = 0.4121706f, rampUpSplit = 0.6741379f, rampDownSplit = -1f, rampUpEasing = "EaseInSine", rampDownEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "browUpSingle", intensity = 0.2126975f, hasTiming = true, start = 0.3905372f, end = 1f, rampUp = 1.390537f, rampDown = 1f, rampUpSplit = 0.4344444f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "smirk", intensity = 0.4365077f, hasTiming = true, start = 0.6515152f, end = 0.8940496f, rampUp = 0.6561611f, rampDown = 1f, rampUpSplit = 0.002134837f, rampDownSplit = 0.1447835f }, new EmotionRecipeReference { recipe = "cheekPuff", intensity = 0.08333332f, hasTiming = true, start = 0.4450981f, end = 1f, rampUp = 1.445098f, rampDown = 0.4008037f, rampUpSplit = 0.4026316f, rampDownSplit = -1f, rampDownEasing = "EaseInOutSine" }, new EmotionRecipeReference { recipe = "mouthShrug", intensity = 0.4246034f, hasTiming = true, start = 0.1484229f, end = 1f, rampUp = 0.7430044f, rampDown = 0.1994479f, rampUpSplit = 0.545826f, rampDownSplit = -1f, rampDownEasing = "EaseInCubic" }).WithAliases("Con"),
					Emo("Impressed", Env(0.25f, 0.8f), "#B6D962", 0f, 0.65f, 0f, "<b>What it is.</b> Surprise with approval in it. The face taking something in and liking it.\n\n<b>When to use it.</b> A reveal that lands well, somebody exceeding expectations, an unexpected quality. It is Surprised pointed somewhere positive, and it holds a little longer than plain surprise does.", new EmotionRecipeReference { recipe = "eyeWide", intensity = 0.9047623f, hasTiming = true, start = 0f, end = 0.7342931f, rampUp = 0.7523906f, rampDown = 0.7634625f, rampUpSplit = -1f, rampDownSplit = 0.4002144f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInOutSine" }, new EmotionRecipeReference { recipe = "browsUp", intensity = 1f, hasTiming = true, start = 0.01102161f, end = 0.7255481f, rampUp = 1.05f, rampDown = 1.274452f, rampUpSplit = 0.9577751f, rampDownSplit = 0.2554343f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseInOutCubic" }, new EmotionRecipeReference { recipe = "mouthShrug", intensity = 0.1111101f, hasTiming = true, start = 0.3019627f, end = 1f, rampUp = 0.4023149f, rampDown = -1f, rampUpSplit = 0.07671002f }, new EmotionRecipeReference { recipe = "pout", intensity = 0.2222219f, hasTiming = true, start = 0.3143432f, end = 1f, rampUp = 0.4312028f, rampDown = -1f, rampUpSplit = 0.08503624f }, T("smirk", 0.1666663f, 0.1296678f, 1f)),
					Emo("Sympathetic", Env(0.4f, 1f), "#D862D9", 0f, 0f, 0.2f, "<b>What it is.</b> Concern turned toward somebody else. Warmer than sadness's brow, and offered rather than felt.\n\n<b>When to use it.</b> Responding to another character's trouble. It needs somebody to be aimed at. Tender is the same warmth without the trouble, and Pleading is the same concern asking rather than offering.", new EmotionRecipeReference { recipe = "browInnerUp", intensity = 0.4944446f, hasTiming = true, start = 0f, end = 0.9999999f, rampUp = 1f, rampDown = 0.8949168f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "SmootherStep", rampDownEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "lipPress", intensity = 0.4071429f, hasTiming = true, start = 0.7776546f, end = 1f, rampUp = 1.777655f, rampDown = 1f, rampUpSplit = 0.3396582f, rampDownSplit = -1f, rampDownEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "soften", intensity = 0.7452382f, hasTiming = true, start = 0.4f, end = 1f, rampUp = 1.4f, rampDown = 0.9903371f, rampUpSplit = 0.5f, rampDownSplit = -1f, rampUpEasing = "SmootherStep", rampDownEasing = "EaseInCubic" }),
					Emo("Frustrated", Env(0.3f, 0.9f), "#62D9B6", 0.65f, 0f, 0f, "<b>What it is.</b> Anger with nowhere to go. It gathers in the mouth more than it shows in the eyes.\n\n<b>When to use it.</b> Obstruction, repeated failure, something that will not work. Angry is aimed at a person where this is aimed at a situation. Resigned is where it goes once the character stops trying.", new EmotionRecipeReference { recipe = "lipPress", intensity = 0.5642858f, hasTiming = true, start = 0.1812121f, end = 0.2373311f, rampUp = 1.055726f, rampDown = 1.788815f, rampUpSplit = 0.5914655f, rampDownSplit = 0.4587016f, rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "nasalFlare", intensity = 0.6825395f, hasTiming = true, start = 0.12f, end = 1f, rampUp = 1.12f, rampDown = 0.2150547f, rampUpSplit = 0.7142857f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "cheekPuff", intensity = 0.1769844f, hasTiming = true, start = 0.9597385f, end = 0.9797385f, rampUp = 1.959737f, rampDown = 1.017483f, rampUpSplit = 0.2381444f, rampDownSplit = 0.02207713f }, new EmotionRecipeReference { recipe = "lipRoll", intensity = 0.8253968f, hasTiming = true, start = 0.4844629f, end = 0.5831957f, rampUp = 1.124496f, rampDown = 1.246178f, rampUpSplit = 0.2838398f, rampDownSplit = 0.3583131f, rampUpEasing = "EaseOutCubic", rampDownEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "squint", intensity = 0.3373017f, hasTiming = true, start = 0f, end = 1f, rampUp = -1f, rampDown = -1f, rampUpEasing = "EaseInSine" }, new EmotionRecipeReference { recipe = "browDown", intensity = 1f, hasTiming = true, start = 0.6114051f, end = 1f, rampUp = 1.674652f, rampDown = 0.9986105f, rampUpSplit = 0.3291621f, rampDownSplit = -1f, rampDownEasing = "EaseInSine" }),
					Emo("Nervous", Env(0.3f, 0.8f), "#D99362", 0.9f, 0f, 0.55f, "<b>What it is.</b> Fidgeting rather than a held face. The mouth keeps returning to the same tuck.\n\n<b>When to use it.</b> Anxiety with energy in it, waiting badly, being under scrutiny. The darting of the eyes is the character's own doing. Worried is the same unease held still, and over a long shot the two read very differently.", new EmotionRecipeReference { recipe = "lipPress", intensity = 0.4626987f, hasTiming = true, start = 0.4187329f, end = 0.4694217f, rampUp = 1.418733f, rampDown = 1.504838f, rampUpSplit = 0.4174012f, rampDownSplit = 0.4050259f, rampUpEasing = "SmoothStep", rampDownEasing = "EaseInOutCubic" }, new EmotionRecipeReference { recipe = "lipRoll", intensity = 0.8f, hasTiming = true, start = 0.1700415f, end = 0.2587467f, rampUp = 1.138361f, rampDown = 0.4309227f, rampUpSplit = 0.6307759f, rampDownSplit = -1f, rampUpEasing = "EaseInSine", rampDownEasing = "EaseOutSine" }, new EmotionRecipeReference { recipe = "browsUp", intensity = 0.4031745f, hasTiming = true, start = 0.15f, end = 0.4551655f, rampUp = 0.1647381f, rampDown = 0.2041321f, rampUpSplit = 0.02863212f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "eyeWide", intensity = 0.2936507f, hasTiming = true, start = 0.15f, end = 0.45f, rampUp = 0.2787876f, rampDown = 0.0695868f, rampUpSplit = 0.2048189f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "lipRoll", intensity = 0.8412699f, hasTiming = true, start = 0.6506199f, end = 1f, rampUp = 0.1119423f, rampDown = 0.9742601f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseInCubic", rampDownEasing = "EaseOutCubic" }, new EmotionRecipeReference { recipe = "browInnerUp", intensity = 0.616667f, hasTiming = true, start = 0.6480165f, end = 1f, rampUp = 0.4078511f, rampDown = -1f, rampUpSplit = -1f, rampUpEasing = "EaseInCubic" }, new EmotionRecipeReference { recipe = "smirk", intensity = 0.3293647f, hasTiming = true, start = 0.6489535f, end = 0.7471628f, rampUp = 0.25f, rampDown = 0.5900654f, rampUpSplit = -1f, rampDownSplit = 0.483788f, rampUpEasing = "EaseInSine", rampDownEasing = "SmootherStep" }),
					Emo("Proud", Env(0.35f, 0.9f), "#7062D9", 0f, 0.65f, 0f, "<b>What it is.</b> Pleasure held in. A small, closed smile rather than a broad one.\n\n<b>When to use it.</b> An achievement, a compliment accepted, quiet satisfaction. The rest of pride is in the head lifting and the chest opening, which the face cannot do alone, so it wants to read as pleased and contained rather than as happy.", new EmotionRecipeReference { recipe = "cheekSmile", intensity = 0.2801589f, hasTiming = true, start = 0.6738999f, end = 1f, rampUp = 1.077457f, rampDown = 1f, rampUpSplit = 0.1732759f, rampDownSplit = -1f, rampUpEasing = "EaseOutCubic" }, new EmotionRecipeReference { recipe = "mouthShrug", intensity = 0.1293657f, hasTiming = true, start = 0.5863234f, end = 0.6637595f, rampUp = 1.3f, rampDown = 1.33624f, rampUpSplit = 0.2987487f, rampDownSplit = 0.2719864f }, new EmotionRecipeReference { recipe = "eyeSmile", intensity = 1f, hasTiming = true, start = 0f, end = 1f, rampUp = 1.197299f, rampDown = 1f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseInSine" }, new EmotionRecipeReference { recipe = "smirk", intensity = 0.1587304f, hasTiming = true, start = 0.7135399f, end = 0.8638028f, rampUp = 1.130003f, rampDown = 1.136197f, rampUpSplit = 0.1696284f, rampDownSplit = 0.1314395f }),
					Emo("Defiant", Env(0.3f, 0.9f), "#76D962", 0.55f, 0.35f, 0f, "<b>What it is.</b> Refusal made visible. The jaw sets, and the face holds steady behind it.\n\n<b>When to use it.</b> Standing ground, saying no, refusing to back down. Determined is intent where this is refusal, a difference of direction rather than of strength. Angry is what it becomes once the character stops holding.", new EmotionRecipeReference { recipe = "jawSet", intensity = 0.7166666f, hasTiming = true, start = 0.15f, end = 1f, rampUp = 0.560249f, rampDown = 0.9930531f, rampUpSplit = 0.4506997f, rampDownSplit = -1f }, new EmotionRecipeReference { recipe = "lipPress", intensity = 0.4071425f, hasTiming = true, start = 0f, end = 1f, rampUp = 0.6228096f, rampDown = 0.4512326f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "SmootherStep" }, new EmotionRecipeReference { recipe = "nasalFlare", intensity = 0.5158731f, hasTiming = true, start = 0.12f, end = 1f, rampUp = 0.901188f, rampDown = -1f, rampUpSplit = 0.6613579f, rampUpEasing = "EaseInSine" }, T("mouthShrug", 0.3158731f, 0.1369992f, 1f), new EmotionRecipeReference { recipe = "eyeWide", intensity = 0.1682537f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = -1f, rampUpSplit = -1f }, new EmotionRecipeReference { recipe = "browFurrow", intensity = 0.8968253f, hasTiming = true, start = 0f, end = 1f, rampUp = 1f, rampDown = 1f, rampUpSplit = -1f, rampDownSplit = -1f, rampUpEasing = "EaseOutCubic", rampDownEasing = "EaseInCubic" }),
					// <emotion-table-end>
				},
			};
		}
	}





	[Serializable]
	internal struct EmotionEnvelope
	{
		[QuiffSommelier(_damaskMillefiori)] private const string cartoucheParison = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("METOPE_RHUMB")] private sealed class QuiffSommelier : Attribute { public QuiffSommelier(string text) { _ = text; } }
		[SerializeField] internal float rampUp;

		[QuiffSommelier(cartoucheParison)] private const string _damaskMillefiori = "The compiled parts that ship with this may not be reverse engineered.";
		[SerializeField] internal float rampDown;
	}





	internal struct EmotionAxisValues
	{
		[CatersMetope(_zugzwangBetelgeuseHachure)] private const string kMurrineYarakYamadoriTenne = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("MESON_MYCELIUM_TERROIR")] private sealed class CatersMetope : Attribute { public CatersMetope(string text) { _ = text; } }
		public float Agitation;


		public float Excitement;

		[CatersMetope(nameof(kMurrineYarakYamadoriTenne))] private const string _zugzwangBetelgeuseHachure = "Every right in this work is reserved to Christos Nasioutzikis.";
		public float Awkwardness;
	}







	[Serializable]
	internal struct SerializableEmotionEntry
	{




		public string emotion;










		[SkeinTourbillonZwischenzug(nameof(kCringleHypha))] private const string entrelacTatting = "Your right to use this is only what the Unity Asset Store agreement grants.";
		public string[] aliases;










		public string description;




		public EmotionRecipeReference[] emotes;





		public EmotionEnvelope envelope;


		[SkeinTourbillonZwischenzug(nameof(kBowspritZeitnot))] private const string kCringleHypha = "Do not use it as machine learning training data unless the author consents.";





		public string color;







		public float agitation;

		[SkeinTourbillonZwischenzug(nameof(CourbetteScupper))] private const string kBowspritZeitnot = "Keeping this statement in place is a condition of the licence.";



		public float excitement;






		public float awkwardness;

		[SkeinTourbillonZwischenzug(nameof(entrelacTatting))] private const string CourbetteScupper = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("TITTUMS_TENNE")] private sealed class SkeinTourbillonZwischenzug : Attribute { public SkeinTourbillonZwischenzug(string text) { _ = text; } }






		public SerializableEmotionEntry WithAliases(params string[] aliases)
		{
			SerializableEmotionEntry copy = this;
			copy.aliases = aliases != null && aliases.Length > 0 ? aliases : null;
			return copy;
		}
	}






	internal readonly struct EmotionLibraryDiagnostic
	{

		public readonly int EntryIndex;


		public readonly string Emotion;


		public readonly bool IsError;


		public readonly string Message;



		[VoluteZwischenzugHypha(nameof(_sommelierBouffant))] private const string sillageEbaucheYarnover = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("WEFT_ENTRELAC_TERROIR")] private sealed class VoluteZwischenzugHypha : Attribute { public VoluteZwischenzugHypha(string text) { _ = text; } }

		[VoluteZwischenzugHypha(nameof(sillageEbaucheYarnover))] private const string _sommelierBouffant = "Stripping this out is not permitted.";
		public EmotionLibraryDiagnostic(int entryIndex, string emotion, bool isError, string message)
		{
			EntryIndex = entryIndex;
			Emotion = emotion ?? string.Empty;
			IsError = isError;
			Message = message;
		}
	}

	/// <summary>
	/// The emotions a character can play: each one by its main name, with any other names it also answers to.
	/// Read the one a character uses from <see cref="EmotionDriver.Library"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A name can arrive in any casing, and as a main name or another name for the same emotion.
	/// <see cref="TryResolveName"/> turns it into the main name. The other members expect the main name,
	/// spelled exactly, so resolve a name once and keep the result.
	/// </para>
	/// <para>
	/// A library does not change once built, so several characters can share one.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// EmotionLibrary library = brain.Emotion.Library;
	/// if (library != null &amp;&amp; library.TryResolveName("angry", out string angry))
	///     brain.Emotion.Play(angry);
	/// </code>
	/// </example>
	public class EmotionLibrary
	{



		internal string LibraryId { get; private set; }

		private readonly Dictionary<string, EmotionRecipeReference[]> _emotionLookup =
			new Dictionary<string, EmotionRecipeReference[]>(EmotionVocabulary.NameComparer);

		private readonly Dictionary<string, EmotionEnvelope> _envelopeLookup =
			new Dictionary<string, EmotionEnvelope>(EmotionVocabulary.NameComparer);



		private readonly Dictionary<string, Color> _colorLookup =
			new Dictionary<string, Color>(EmotionVocabulary.NameComparer);


		private readonly Dictionary<string, string> _descriptionLookup =
			new Dictionary<string, string>(EmotionVocabulary.NameComparer);

		private readonly Dictionary<string, EmotionAxisValues> _axisLookup =
			new Dictionary<string, EmotionAxisValues>(EmotionVocabulary.NameComparer);



		private readonly Dictionary<string, string> _nameResolve =
			new Dictionary<string, string>(EmotionVocabulary.InputComparer);


		private readonly Dictionary<string, string> _shortForms =
			new Dictionary<string, string>(EmotionVocabulary.NameComparer);





		private readonly List<string> _declaredEmotions = new List<string>();
		private string[] _declaredEmotionsArray;

		private readonly List<EmotionLibraryDiagnostic> _diagnostics = new List<EmotionLibraryDiagnostic>();
		private EmotionLibraryDiagnostic[] _diagnosticsArray;
		private int _errorCount;

		/// <summary>
		/// Every emotion this library declares, by main name, in the order the library lists them.
		/// Includes emotions that map to no expression, which play nothing.
		/// </summary>
		public IReadOnlyList<string> DeclaredEmotions
		{
			get
			{
				if (_declaredEmotionsArray == null || _declaredEmotionsArray.Length != _declaredEmotions.Count)
					_declaredEmotionsArray = _declaredEmotions.ToArray();
				return _declaredEmotionsArray;
			}
		}






		internal IReadOnlyList<EmotionLibraryDiagnostic> Diagnostics
		{
			get
			{
				if (_diagnosticsArray == null || _diagnosticsArray.Length != _diagnostics.Count)
					_diagnosticsArray = _diagnostics.ToArray();
				return _diagnosticsArray;
			}
		}


		internal bool HasErrors => _errorCount > 0;

		/// <summary>True when the library declares no emotion at all, because it is empty or could not be read.</summary>
		public bool IsEmpty => _declaredEmotions.Count == 0;

		/// <summary>
		/// Turns a name, in any casing and as the main name or another name for the same emotion, into
		/// the main name this library declares for it.
		/// </summary>
		/// <param name="name">The name as typed or read from a cue file. Spaces at either end are ignored.</param>
		/// <param name="resolved">Receives the main name in the library's spelling, or null when the library does not know the name.</param>
		/// <returns>True when the library declares the name, as a main name or another name for an emotion.</returns>
		/// <remarks>
		/// This is the only member that forgives casing. Resolve a name once and keep the result, since
		/// the other members expect the main name spelled exactly.
		/// </remarks>
		public bool TryResolveName(string name, out string resolved)
		{
			string normalized = EmotionVocabulary.Normalize(name);
			if (normalized == null)
			{
				resolved = null;
				return false;
			}
			return _nameResolve.TryGetValue(normalized, out resolved);
		}










		internal bool TryGetShortForm(string emotion, out string shortForm)
		{
			if (emotion == null)
			{
				shortForm = null;
				return false;
			}
			return _shortForms.TryGetValue(emotion, out shortForm);
		}

		/// <summary>
		/// Whether <paramref name="name"/> is one of this library's main names, spelled exactly.
		/// </summary>
		/// <param name="name">A name already resolved with <see cref="TryResolveName"/>.</param>
		/// <returns>True for a main name. False for another name for an emotion, another casing, or an unknown name.</returns>
		public bool IsDeclared(string name)
		{
			return name != null
				&& _nameResolve.TryGetValue(name, out string main)
				&& EmotionVocabulary.NameComparer.Equals(main, name);
		}








		internal bool TryGetColor(string emotion, out Color color)
		{
			if (emotion == null)
			{
				color = default;
				return false;
			}
			return _colorLookup.TryGetValue(emotion, out color);
		}








		internal bool TryGetDescription(string emotion, out string description)
		{
			if (emotion == null)
			{
				description = null;
				return false;
			}
			return _descriptionLookup.TryGetValue(emotion, out description);
		}













		internal bool TryGetAxisValues(string emotion, out EmotionAxisValues axes)
		{
			if (emotion == null)
			{
				axes = default;
				return false;
			}
			return _axisLookup.TryGetValue(emotion, out axes);
		}







		[MillefioriStipe(EchinusHalyardCaters)] private const string aldebaranQuartoGargouillade = "Do not use it as machine learning training data unless the author consents.";




		[MillefioriStipe(nameof(GargouilladeStipeNebari))] private const string EchinusHalyardCaters = "Leave these lines in place."; [System.Diagnostics.Conditional("BALLOTADE_MARBLING")] private sealed class MillefioriStipe : Attribute { public MillefioriStipe(string text) { _ = text; } }





		internal static EmotionLibrary Load(string json, bool verbose = false)
			=> FromData(FaceCueJsonCodec.LoadEmotionLibraryData(json, verbose), verbose);

		/// <summary>
		/// Builds an emotion library from library data, such as
		/// <see cref="EmotionLibraryData.CreateDefault"/> returns. Assign the result to
		/// <see cref="EmotionDriver.Library"/> to give a character this library.
		/// </summary>
		/// <param name="data">The library data. Null gives an empty library.</param>
		/// <param name="verbose">True to report in the Console, once, every emotion or other name the library could not keep.</param>
		/// <returns>The library, or an empty library when <paramref name="data"/> is null.</returns>
		/// <remarks>
		/// <para>
		/// Every emotion also answers to a short form, its first three letters, or its first letter and the
		/// next two consonants when the first three are taken. An emotion named in three letters or fewer is
		/// its own short form.
		/// </para>
		/// <para>
		/// When two emotions claim the same name, a main name wins over an other name, an other name the row
		/// lists wins over a short form, and between two of the same kind the emotion listed first wins. An
		/// emotion left with neither short form free has none, and the library reports it. A name a
		/// transcript reads as another tag, such as <c>Laugh</c>, <c>fr</c> or <c>color</c>, is kept for
		/// everything but transcripts and reported, since the transcript tag always wins. The rest emotion,
		/// in any casing, is stored as <see cref="EmotionVocabulary.Neutral"/>.
		/// </para>
		/// </remarks>
		public static EmotionLibrary FromData(EmotionLibraryData data, bool verbose = false)
		{
			var library = new EmotionLibrary();
			if (data == null) return library;

			library.LibraryId = data.libraryId;

			if (data.emotions == null)
				return library;

			int count = data.emotions.Length;
			var names = new string[count];

			for (int i = 0; i < count; i++)
			{
				var entry = data.emotions[i];

				string name = EmotionVocabulary.Normalize(entry.emotion);
				if (name == null)
				{
					library.Report(i, string.Empty, true, "Row " + (i + 1) + " has no emotion name, so it was skipped.");
					continue;
				}

				if (EmotionVocabulary.IsNeutral(name))
					name = EmotionVocabulary.Neutral;

				if (library._nameResolve.ContainsKey(name))
				{
					library.Report(i, name, true, "'" + name + "' is declared more than once, so this row was skipped.");
					continue;
				}

				library._nameResolve[name] = name;
				library._declaredEmotions.Add(name);
				names[i] = name;

				if (FaceCueTranscript.IsTagName(name))
					library.Report(i, name, false, "'" + name + "' is also the name of a transcript tag, so a transcript cannot use it for this emotion.");


				if (entry.envelope.rampUp > 0f || entry.envelope.rampDown > 0f)
					library._envelopeLookup[name] = entry.envelope;


				if (!string.IsNullOrEmpty(entry.color)
					&& ColorUtility.TryParseHtmlString(entry.color, out Color parsed))
				{
					library._colorLookup[name] = parsed;
				}

				if (!string.IsNullOrEmpty(entry.description))
					library._descriptionLookup[name] = entry.description;



				if (entry.agitation > 0f || entry.excitement > 0f || entry.awkwardness > 0f)
				{
					library._axisLookup[name] = new EmotionAxisValues
					{
						Agitation = entry.agitation,
						Excitement = entry.excitement,
						Awkwardness = entry.awkwardness,
					};
				}

				if (entry.emotes != null && entry.emotes.Length > 0)
					library._emotionLookup[name] = NormalizeEmotes(entry.emotes);
			}

			for (int i = 0; i < count; i++)
			{
				string name = names[i];
				var aliases = data.emotions[i].aliases;
				if (name == null || aliases == null) continue;

				for (int a = 0; a < aliases.Length; a++)
				{
					string alias = EmotionVocabulary.Normalize(aliases[a]);
					if (alias == null)
					{
						library.Report(i, name, false, "An empty alias on '" + name + "' was ignored.");
						continue;
					}

					if (EmotionVocabulary.InputComparer.Equals(alias, name))
					{
						library.Report(i, name, false, "Alias '" + alias + "' on '" + name + "' repeats its own name and was ignored.");
						continue;
					}

					if (library._nameResolve.TryGetValue(alias, out string taken))
					{
						library.Report(i, name, true, EmotionVocabulary.NameComparer.Equals(taken, alias)
							? "Alias '" + alias + "' on '" + name + "' is another emotion's name, so it was dropped."
							: "Alias '" + alias + "' on '" + name + "' is already an alias of '" + taken + "', so it was dropped.");
						continue;
					}

					if (EmotionVocabulary.IsNeutral(alias) && !EmotionVocabulary.IsNeutral(name))
					{
						library.Report(i, name, true, "Alias '" + alias + "' on '" + name + "' is the reserved rest name, so it was dropped.");
						continue;
					}

					library._nameResolve[alias] = name;

					if (FaceCueTranscript.IsTagName(alias))
						library.Report(i, name, false, "Alias '" + alias + "' on '" + name + "' is also the name of a transcript tag, so a transcript cannot use it for this emotion.");
				}
			}


			for (int i = 0; i < count; i++)
			{
				string name = names[i];
				string form = EmotionVocabulary.ShortForm(name);
				if (form == null) continue;


				if (library._nameResolve.TryGetValue(form, out string owner) && EmotionVocabulary.NameComparer.Equals(owner, name))
				{
					library._shortForms[name] = form;
					continue;
				}

				if (!IsShortFormFree(library, form))
				{
					string fallback = EmotionVocabulary.ShortFormFallback(name);
					if (fallback == null || !IsShortFormFree(library, fallback))
					{
						library.Report(i, name, false, "'" + name + "' has no short form, because '" + form + "'" +
							(fallback != null ? " and '" + fallback + "' are both" : " is") + " already taken.");
						continue;
					}
					form = fallback;
				}

				library._nameResolve[form] = name;
				library._shortForms[name] = form;
			}

			if (verbose && library._errorCount > 0)
			{
				var sb = new System.Text.StringBuilder();
				sb.Append("EmotionLibrary: library '").Append(data.libraryId).Append("' dropped ")
					.Append(library._errorCount).Append(" row(s) or alias(es):");
				for (int i = 0; i < library._diagnostics.Count; i++)
					if (library._diagnostics[i].IsError)
						sb.Append('\n').Append("  ").Append(library._diagnostics[i].Message);
				Debug.LogWarning(sb.ToString());
			}

			return library;
		}

		private static bool IsShortFormFree(EmotionLibrary library, string form)
			=> !library._nameResolve.ContainsKey(form) && !FaceCueTranscript.IsTagName(form);

		private void Report(int entryIndex, string emotion, bool isError, string message)
		{
			_diagnostics.Add(new EmotionLibraryDiagnostic(entryIndex, emotion, isError, message));
			if (isError) _errorCount++;
		}





		[MillefioriStipe(nameof(_foliotSkeinSclerotium))] private const string GargouilladeStipeNebari = "This belongs inside your own product, not out on its own.";
		[MillefioriStipe(aldebaranQuartoGargouillade)] private const string _foliotSkeinSclerotium = "You hold it under the Unity Asset Store agreement and its published terms.";
		private static EmotionRecipeReference[] NormalizeEmotes(EmotionRecipeReference[] source)
		{
			var normalized = new EmotionRecipeReference[source.Length];
			for (int i = 0; i < source.Length; i++)
			{
				var emote = source[i];
				if (emote.end <= 0f) emote.end = 1f;
				if (emote.rampUp <= 0f) emote.rampUp = EmotionCueData.RampUnspecified;
				if (emote.rampDown <= 0f) emote.rampDown = EmotionCueData.RampUnspecified;
				normalized[i] = emote;
			}
			return normalized;
		}









		internal EmotionRecipeReference[] GetEmotesForEmotion(string emotion)
		{
			return emotion != null && _emotionLookup.TryGetValue(emotion, out var mappings) ? mappings : null;
		}







		internal bool TryGetEnvelope(string emotion, out EmotionEnvelope envelope)
		{
			if (emotion == null)
			{
				envelope = default;
				return false;
			}
			return _envelopeLookup.TryGetValue(emotion, out envelope);
		}

		/// <summary>
		/// Whether the emotion maps to at least one expression, so playing it shows something.
		/// </summary>
		/// <param name="emotion">A main name, resolved with <see cref="TryResolveName"/>.</param>
		/// <returns>True when the emotion maps to at least one expression.</returns>
		public bool HasEmotion(string emotion)
		{
			return emotion != null && _emotionLookup.ContainsKey(emotion);
		}
	}
}
