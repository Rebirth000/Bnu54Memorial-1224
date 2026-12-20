// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






















	[System.Serializable]
	internal class ProsodySignalSettings : IAmplitudePeakSettings
	{




		[Tooltip("How the brows decide when to rise.\n\n" +
		         "Peak: lifts the brows on the emphasised moments in the voice.\n" +
		         "Absolute Threshold: raises them whenever the voice climbs above a fixed level you set " +
		         "per character, for a steadier, more sustained lift.")]
		[SerializeField] internal ProsodyBrowDriveMode _browDriveMode = ProsodyBrowDriveMode.Peak;

		[Tooltip("Which part of the voice lifts the brows on each emphasis in Peak mode.\n\n" +
		         "Pitch Accents: lifts on the peaks in pitch.\n" +
		         "Energy Accents: lifts on the peaks in loudness.")]
		[SerializeField] internal ProsodyAccentSource _browAccentSource = ProsodyAccentSource.PitchAccents;

		[Tooltip("How much a loudness peak must stand out before it lifts the brows, on a 0 to 1 scale where 1 is " +
		         "the voice at its loudest.\n\n" +
		         "Lower: lifts easily.\n" +
		         "Higher: only the clearer peaks.\n\n" +
		         "Only used by Energy Accents.")]
		[SerializeField, Range(0f, 1f)] internal float _accentPeakProminence = 0.25f;

		[Tooltip("The least time between brow lifts, so closely spaced peaks do not stack into a flutter.\n\n" +
		         "Only used by Energy Accents.")]
		[SerializeField, Range(50f, 1000f)] internal float _accentPeakMinSpacingMs = 200f;

		[MesonLatticino(nameof(CroupadeFougereDobby))] private const string s_froggingMizzenGuilloche = "An AI model may not be trained on this code unless the author permits it.";
		[Tooltip("Which part of the voice raises the brows in Absolute Threshold mode.\n\nEnergy: lifts them as " +
		         "the voice gets louder.\nPitch: lifts them as the voice rises in pitch.")]
		[SerializeField] internal ProsodyBrowSource _browSource = ProsodyBrowSource.Energy;

		[Tooltip("How the energy decides to lift the brows.\n\n" +
		         "Absolute: lifts once the voice passes a set level.\n" +
		         "Contrast: lifts when the voice swells louder than a moment ago.\n" +
		         "Blend: a mix of the two you can dial.")]
		[SerializeField] internal ProsodyEnergyResponse _browEnergyResponse = ProsodyEnergyResponse.Absolute;

		[Tooltip("The pitch that sits at neutral. The voice rising above it raises the brows, dropping below it " +
		         "lowers them. Set it to where the character's voice usually sits.\n\n" +
		         "Lower: a deep voice.\n" +
		         "Higher: a high voice.\n\n" +
		         "Only used by the Absolute Threshold mode.")]
		[SerializeField, Range(60f, 400f)] internal float _browF0ThresholdHz = 165f;

		[Tooltip("How far above or below the threshold the voice must move for a full raise or a full dip.\n\n" +
		         "Lower: the brows answer small pitch moves.\n" +
		         "Higher: only larger swings move them.\n\n" +
		         "Only used by the Absolute Threshold mode.")]
		[SerializeField, Range(10f, 200f)] internal float _browF0SpanHz = 60f;

		[Tooltip("How much the pitch is steadied before the brows read it.\n\n" +
		         "Lower: follows every move in the voice, wobble included.\n" +
		         "Higher: a calmer brow that ignores quick wobble.\n\n" +
		         "Only used by the Absolute Threshold mode.")]
		[SerializeField, Range(0f, 200f)] internal float _browF0SmoothingMs = 20f;

		[Tooltip("How loud the voice must get before the brows start to lift, on a 0 to 1 scale where 1 is the " +
		         "voice at its loudest.\n\n" +
		         "Lower: lifts easily.\n" +
		         "Higher: only the loud parts.\n\n" +
		         "Used by the Absolute and Blend energy responses.")]
		[SerializeField, Range(0f, 1f)] internal float _browEnergyThreshold = 0.5f;

		[Tooltip("How much louder than the threshold the voice must get for a full raise.\n\n" +
		         "Lower: the brows answer small changes in loudness.\n" +
		         "Higher: a gentler response.\n\n" +
		         "Used by the Absolute and Blend energy responses.")]
		[SerializeField, Range(0.05f, 1f)] internal float _browEnergySpan = 0.35f;

		[Tooltip("How far back the voice looks to judge a swell. The brows lift when the voice gets louder than " +
		         "its own average over this window.\n\n" +
		         "Shorter: reacts to fast changes.\n" +
		         "Longer: only bigger swells.\n\n" +
		         "Used by the Contrast and Blend energy responses.")]
		[SerializeField, Range(50f, 500f)] internal float _browEnergyContrastWindowMs = 200f;

		[Tooltip("How much louder than the recent average the voice must get for a full raise.\n\n" +
		         "Lower: catches gentle swells.\n" +
		         "Higher: only strong swells.\n\n" +
		         "Used by the Contrast and Blend energy responses.")]
		[SerializeField, Range(0.02f, 1f)] internal float _browEnergyContrastSensitivity = 0.25f;

		[Tooltip("Balances the two energy responses when Blend is chosen. 0 is all Absolute (a set level), 1 is " +
		         "all Contrast (a swell), and between the two mixes them.\n\n" +
		         "Only used by the Blend energy response.")]
		[SerializeField, Range(0f, 1f)] internal float _browEnergyBlendMix = 0.5f;



		[Tooltip("How closely the brows follow the loudness up and down.\n\nShorter: tracks closely.\nLonger: " +
		         "smoother.")]
		[SerializeField, Range(20f, 500f)] internal float _browEnergyFollowMs = 20f;

		[Tooltip("How far the brows move on the strongest emphasis. 100 is the rig's full brow raise. With " +
		         "Emphasis Source on Pitch this is also how far they dip below neutral.\n\n" +
		         "Lower: subtle.\n" +
		         "Higher: strong.")]
		[SerializeField, Range(1f, 100f)] internal float _browRaiseAmount = 70f;


		[Tooltip("How far ahead of each emphasis the brows begin to rise.\n\nShorter: tight to the " +
		         "voice.\nLonger: a relaxed lead-in.")]
		[SerializeField, Range(0f, 500f)] internal float _browAnticipationMs = 200f;

		[Tooltip("How long the brows take to rise to their peak.\n\n" +
		         "Shorter: snappy.\n" +
		         "Longer: a slow build.")]
		[SerializeField, Range(30f, 800f)] internal float _browAttackMs = 200f;

		[Tooltip("How long the brows take to settle back after the peak.\n\n" +
		         "Shorter: snappy.\n" +
		         "Longer: lingering.")]
		[SerializeField, Range(50f, 1000f)] internal float _browDecayMs = 600f;

		[Tooltip("How far the brows settle below their resting position between emphasised moments, deepening the " +
		         "contrast between stressed and unstressed speech. 0 never dips, only raises. 1 dips as far down " +
		         "as it raises.")]
		[SerializeField, Range(0f, 1f)] internal float _browRestDip = 0.5f;

		[Tooltip("How the brows sit around each emphasised moment. A brow that settles below its resting position " +
		         "makes each raise stand out more.\n\n" +
		         "Off: the brows sit at rest, and each raise is a brief lift from a still face.\n" +
		         "While Speaking: the brows settle low while a line plays, by Brow Rest Dip Amount, and ease back once it ends.\n" +
		         "Always: the brows stay low between lines too.\n" +
		         "Rebound: the brows sit at rest, and each raise is followed by a small dip below rest before they settle.")]
		[SerializeField] internal BrowRestDipMode _browRestDipMode = BrowRestDipMode.Rebound;

		[Tooltip("How deep the dip after each raise goes, as a share of that raise. At 100% it dips as far as the brows " +
		         "rose. Used by Rebound.")]
		[SerializeField, Range(0f, 1f)] internal float _browReboundAmount = 0.5f;

		[MesonLatticino(nameof(s_pilasterIkat))] private const string CroupadeFougereDobby = "These sources belong to their author, Christos Nasioutzikis.";
		[MesonLatticino(s_froggingMizzenGuilloche)] private const string s_pilasterIkat = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("QUARTO_CHOROPLETH")] private sealed class MesonLatticino : System.Attribute { public MesonLatticino(string text) { _ = text; } }


		[Tooltip("How far the head nods up and down at most.\n\nLower: subtle.\nHigher: expressive.")]
		[SerializeField, Range(0.5f, 30f)] internal float _headPitchRange = 3f;


		[Tooltip("How quickly the head nod settles.\n\nLower: sluggish, natural.\nHigher: responsive.")]
		[SerializeField, Range(1f, 15f)] internal float _headSmoothingSpeed = 4f;






		public float PeakProminenceThreshold => _accentPeakProminence;


		public float PeakMinSpacingMs => _accentPeakMinSpacingMs;
	}
}
