// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.














using System;

namespace Firecrest.Systems.FaceCue
{
    /// <summary>
    /// The built-in delivery styles, for callers that want the compiler to check the choice.
    /// </summary>
    /// <remarks>
    /// A convenience over the string keys, not a replacement for them. Member names match
    /// <see cref="DeliveryProfile.Key"/> exactly, and resolution goes through the name rather than the
    /// ordinal, so the two stay in step without anyone maintaining an order-sensitive mapping.
    /// <para>
    /// Deliberately does not cover everything the string overloads accept. A profile that does not ship
    /// with FaceCue has no member here, which is why the string and object overloads remain.
    /// </para>
    /// </remarks>
    /// <seealso cref="DeliveryProfileLibrary"/>
    public enum DeliveryProfileKey
    {
        /// <summary>No authored style. Removes the character's style.</summary>
        Neutral,

        /// <summary>Loose and conversational. Shapes run into each other and never quite arrive.</summary>
        Casual,

        /// <summary>Deliberate and well-formed. Every shape arrives and holds its own space.</summary>
        Articulate,

        /// <summary>Quiet and close. Small movements, still clearly formed.</summary>
        Intimate,

        /// <summary>Carrying to a room. Bigger and more open, without becoming more precise.</summary>
        Projected,
    }

    /// <summary>
    /// The built-in <see cref="DeliveryProfile"/> set.
    /// </summary>
    /// <remarks>
    /// Five entries spanning the two axes a delivery moves along, magnitude and precision. Intimate and
    /// Casual are both quiet and small-jawed but differ in precision, and Projected carries more openness
    /// than Articulate while being less crisp. Those two pairs are what make the axes independent rather
    /// than one dial wearing several names, so a change that collapses either pair has broken something.
    /// </remarks>
    /// <seealso cref="DeliveryProfile"/>
    public static class DeliveryProfileLibrary
    {
        /// <summary>
        /// No authored style. Removes the character's style.
        /// </summary>
        /// <remarks>
        /// Carries no values of its own. Applying it returns the settings the previous style painted to their
        /// shipped values and leaves every other setting as the character has it.
        /// </remarks>
        public static readonly DeliveryProfile Neutral = new DeliveryProfile
        {
            Key = "Neutral",
            DisplayName = "Neutral",
            Description = "No delivery style. The character speaks as the recording and the rig were authored.",
            RestoresDefaults = true,


        };

        /// <summary>
        /// Relaxed conversational delivery. Shapes form loosely and run into each other.
        /// </summary>
        /// <remarks>
        /// The effort floor drops to just over half articulation and the ceiling returns to 1, so loud
        /// passages never push past the authored shapes. Relaxation at 0.35 widens overlap by about a
        /// quarter and softens every edge by the same amount.
        /// <para>
        /// Sized by judgement. The openness offset sits a little above the plain-to-clear aperture shift
        /// Tang measures in one direction, on the reasoning that a shipped preset should read more clearly
        /// than a laboratory condition, and well inside the total prominence swing Muecke reports.
        /// </para>
        /// </remarks>
        public static readonly DeliveryProfile Casual = new DeliveryProfile
        {
            Key = "Casual",
            DisplayName = "Casual",
            Description = "Loose and conversational. Shapes run into each other and never quite arrive.",
            Experimental = true,

            Values =
            {
                // <delivery-profile-casual-start>
                { nameof(SpeechCueSettings._articulationStyleMode), ArticulationStyleMode.Advanced },
                { nameof(SpeechCueSettings._articulationRelaxation), 0.35f },
                { nameof(SpeechCueSettings._vowelExtensionScale), 6f },
                { nameof(SpeechCueSettings._vowelExtScaleAffectsGeneral), true },
                { nameof(SpeechCueSettings._consonantExtensionScale), 2f },
                { nameof(SpeechCueSettings._consExtScaleAffectsGeneral), true },
                { nameof(SpeechCueSettings._vowelRampOffset), 1f },
                { nameof(SpeechCueSettings._vowelRampOffsetAffectsGeneral), true },
                { nameof(SpeechCueSettings._consonantRampOffset), -1f },
                { nameof(SpeechCueSettings._consRampOffsetAffectsGeneral), true },
                { nameof(SpeechCueSettings._enunciationMode), EnunciationMode.Off },
                { nameof(SpeechCueSettings._enunciationStrength), 1f },
                { nameof(SpeechCueSettings._useStressModulation), true },
                { nameof(SpeechCueSettings._unstressedScale), 0.6f },
                { nameof(SpeechCueSettings._primaryStressedScale), 1.5f },
                { nameof(SpeechCueSettings._secondaryStressedScale), 0.75f },
                { nameof(SpeechCueSettings._useEffortScaling), true },
                { nameof(SpeechCueSettings._baseEffort), 0.3f },
                { nameof(SpeechCueSettings._effortMax), 1.5f },
                { nameof(SpeechCueSettings._effortWindowMs), 1200f },
                { nameof(SpeechCueSettings._useMinimumSpokenPose), true },
                { nameof(SpeechCueSettings._minimumSpokenPoseScale), 1f },
                { nameof(SpeechCueSettings._residualBasePoseScale), 0.75f },
                { nameof(SpeechCueSettings._outputSmoothingPolishPrimarySpeed), 40f },
                { nameof(SpeechCueSettings._outputSmoothingPolishSecondarySpeed), 60f },
                { nameof(SpeechCueSettings._isrMode), IsrMode.Fade },
                { nameof(SpeechCueSettings._isrFadeTarget), IsrFadeTarget.Base },
                { nameof(SpeechCueSettings._isrReferenceTailSeconds), 0.8f },
                { nameof(SpeechCueSettings._sustain), true },
                { nameof(SpeechCueSettings._sustainPose), SustainPose.Base },
                { nameof(SpeechCueSettings._sustainHoldSeconds), 0.1f },
                { nameof(SpeechCueSettings._sustainFadeSeconds), 6f },
                { nameof(SpeechCueSettings._sustainDeArticulateSeconds), 0.6f },
                // <delivery-profile-casual-end>
            },
        };

        /// <summary>
        /// Deliberate, well-formed delivery. Every shape arrives and separates from its neighbours.
        /// </summary>
        /// <remarks>
        /// The inverse of <see cref="Casual"/> on both completion and crispness. The effort ceiling rises
        /// past 1 so emphatic passages over-articulate, which is the one place that is wanted.
        /// <para>Sized by judgement, against the same aperture bounds as Casual.</para>
        /// <para>
        /// The only style that reaches for enunciation in quantity, since it is the one asking for shapes
        /// to arrive distinctly rather than just to sit differently in time. At 2.5 a cue holds roughly
        /// half again as much of its own shape against the cues it blends with. Relaxation handles the
        /// timing half of the same intent, and the two are meant to be read together.
        /// </para>
        /// </remarks>
        public static readonly DeliveryProfile Articulate = new DeliveryProfile
        {
            Key = "Articulate",
            DisplayName = "Articulate",
            Description = "Deliberate and well-formed. Every shape arrives and holds its own space.",
            Experimental = true,

            Values =
            {
                // <delivery-profile-articulate-start>
                { nameof(SpeechCueSettings._articulationStyleMode), ArticulationStyleMode.Relaxation },
                { nameof(SpeechCueSettings._articulationRelaxation), -0.35f },
                { nameof(SpeechCueSettings._enunciationMode), EnunciationMode.Fixed },
                { nameof(SpeechCueSettings._enunciationStrength), 3f },
                { nameof(SpeechCueSettings._unstressedScale), 0.7f },
                { nameof(SpeechCueSettings._primaryStressedScale), 2f },
                { nameof(SpeechCueSettings._secondaryStressedScale), 0.9f },
                { nameof(SpeechCueSettings._useEffortScaling), false },
                { nameof(SpeechCueSettings._baseEffort), 0.85f },
                { nameof(SpeechCueSettings._effortMax), 1.35f },
                { nameof(SpeechCueSettings._useMinimumSpokenPose), true },
                { nameof(SpeechCueSettings._minimumSpokenPoseScale), 1f },
                { nameof(SpeechCueSettings._residualBasePoseScale), 0.5f },
                { nameof(SpeechCueSettings._outputSmoothingPrimaryRate), 250f },
                { nameof(SpeechCueSettings._outputSmoothingSecondaryRate), 400f },
                { nameof(SpeechCueSettings._outputSmoothingPolishPrimarySpeed), 60f },
                { nameof(SpeechCueSettings._outputSmoothingPolishSecondarySpeed), 80f },
                // <delivery-profile-articulate-end>
            },
        };

        /// <summary>
        /// Quiet, close delivery. Small movements that stay precise.
        /// </summary>
        /// <remarks>
        /// The entry the design rests on. Magnitude drops further than <see cref="Casual"/> while
        /// precision is left exactly as authored, which is only coherent because magnitude and timing vary
        /// independently. Menard measures reduced movement magnitude alongside an intact timing model, and
        /// that separation is what this profile renders.
        /// <para>
        /// The base-pose floor earns its place here and nowhere else. With magnitude this low the mouth
        /// would otherwise settle toward rest mid-line and read as slack rather than quiet.
        /// </para>
        /// <para>
        /// The openness offset is anchored on Teplansky, whose whispered condition retains roughly four
        /// fifths of the voiced articulatory path.
        /// </para>
        /// </remarks>
        public static readonly DeliveryProfile Intimate = new DeliveryProfile
        {
            Key = "Intimate",
            DisplayName = "Intimate",
            Description = "Quiet and close. Small movements, still clearly formed.",
            Experimental = true,

            Values =
            {
                // <delivery-profile-intimate-start>
                { nameof(SpeechCueSettings._articulationStyleMode), ArticulationStyleMode.Relaxation },
                { nameof(SpeechCueSettings._articulationRelaxation), 1f },
                { nameof(SpeechCueSettings._enunciationMode), EnunciationMode.Off },
                { nameof(SpeechCueSettings._enunciationStrength), 1f },
                { nameof(SpeechCueSettings._useStressModulation), true },
                { nameof(SpeechCueSettings._unstressedScale), 0.7f },
                { nameof(SpeechCueSettings._primaryStressedScale), 1f },
                { nameof(SpeechCueSettings._secondaryStressedScale), 0.8f },
                { nameof(SpeechCueSettings._useEffortScaling), true },
                { nameof(SpeechCueSettings._baseEffort), 0.5f },
                { nameof(SpeechCueSettings._effortMax), 1f },
                { nameof(SpeechCueSettings._useMinimumSpokenPose), true },
                { nameof(SpeechCueSettings._minimumSpokenPoseScale), 0.7f },
                { nameof(SpeechCueSettings._outputSmoothingPrimaryRate), 100f },
                { nameof(SpeechCueSettings._outputSmoothingSecondaryRate), 200f },
                // <delivery-profile-intimate-end>
            },
        };

        /// <summary>
        /// Carrying delivery for a room or a crowd. Bigger, without becoming more precise.
        /// </summary>
        /// <remarks>
        /// Deliberately not a louder <see cref="Articulate"/>. Mefferd measures loud speech as the loudest
        /// condition and very nearly the least articulated of those tested: articulatory expansion runs
        /// 1015 Hz slow, 935 clear, 698 loud, 554 typical. Loud therefore gains roughly 38 percent of what
        /// clear gains over typical speech, and applying that share to Articulate's relaxation lands near
        /// -0.13, rounded here to -0.15.
        /// <para>
        /// Which makes this the counterintuitive entry. It carries more openness than Articulate and less
        /// crispness, and a version that simply raised everything would contradict the measurement.
        /// </para>
        /// <para>
        /// Enunciation takes the same share of Articulate's, for the same reason and off the same
        /// measurement. Articulate carries 1.5 above neutral, 38 percent of that is 0.57, so this lands
        /// at 1.6. Projecting to a room is louder and more open without being more precisely articulated.
        /// </para>
        /// </remarks>
        public static readonly DeliveryProfile Projected = new DeliveryProfile
        {
            Key = "Projected",
            DisplayName = "Projected",
            Description = "Carrying to a room. Bigger and more open, without becoming more precise.",
            Experimental = true,

            Values =
            {
                // <delivery-profile-projected-start>
                { nameof(SpeechCueSettings._articulationStyleMode), ArticulationStyleMode.Advanced },
                { nameof(SpeechCueSettings._articulationRelaxation), -0.15f },
                { nameof(SpeechCueSettings._vowelExtensionScale), 1f },
                { nameof(SpeechCueSettings._vowelExtScaleAffectsGeneral), false },
                { nameof(SpeechCueSettings._consonantExtensionScale), 2f },
                { nameof(SpeechCueSettings._consExtScaleAffectsGeneral), false },
                { nameof(SpeechCueSettings._vowelRampOffset), -0.5f },
                { nameof(SpeechCueSettings._vowelRampOffsetAffectsGeneral), false },
                { nameof(SpeechCueSettings._consonantRampOffset), 0.5f },
                { nameof(SpeechCueSettings._consRampOffsetAffectsGeneral), false },
                { nameof(SpeechCueSettings._enunciationMode), EnunciationMode.SpeechRate },
                { nameof(SpeechCueSettings._enunciationStrength), 1.6f },
                { nameof(SpeechCueSettings._enunciationRateWindowMs), 400f },
                { nameof(SpeechCueSettings._enunciationRateReference), 18f },
                { nameof(SpeechCueSettings._unstressedScale), 0.25f },
                { nameof(SpeechCueSettings._primaryStressedScale), 2f },
                { nameof(SpeechCueSettings._secondaryStressedScale), 0.75f },
                { nameof(SpeechCueSettings._useEffortScaling), true },
                { nameof(SpeechCueSettings._baseEffort), 0.3f },
                { nameof(SpeechCueSettings._effortMax), 2f },
                { nameof(SpeechCueSettings._effortWindowMs), 200f },
                { nameof(SpeechCueSettings._useMinimumSpokenPose), true },
                { nameof(SpeechCueSettings._minimumSpokenPoseScale), 1f },
                { nameof(SpeechCueSettings._residualBasePoseScale), 1f },
                { nameof(SpeechCueSettings._outputSmoothingPrimaryRate), 150f },
                { nameof(SpeechCueSettings._outputSmoothingSecondaryRate), 300f },
                { nameof(SpeechCueSettings._outputSmoothingPolishPrimarySpeed), 60f },
                { nameof(SpeechCueSettings._outputSmoothingPolishSecondarySpeed), 80f },
                { nameof(SpeechCueSettings._sustainDeArticulateSeconds), 0.8f },
                // <delivery-profile-projected-end>
            },
        };

        /// <summary>
        /// Every built-in profile, in picker order.
        /// </summary>
        public static readonly DeliveryProfile[] All =
        {
            Neutral,
            Casual,
            Articulate,
            Intimate,
            Projected,
        };

        /// <summary>
        /// Resolves a built-in profile from the typed key.
        /// </summary>
        /// <param name="key">Which shipped style to resolve.</param>
        /// <returns>The matching profile, or null when the enum carries a member this set does not.</returns>
        /// <remarks>
        /// Matched on the member name rather than its ordinal, so adding an entry to either side in a
        /// different position cannot silently repoint an existing one. A member with no matching entry
        /// resolves to null rather than to a neighbour.
        /// </remarks>
        public static DeliveryProfile Find(DeliveryProfileKey key) => Find(key.ToString());

        /// <summary>
        /// Resolves a built-in profile by its stable key.
        /// </summary>
        /// <param name="key">The <see cref="DeliveryProfile.Key"/> to look up. Case-sensitive.</param>
        /// <returns>The matching profile, or null when the key is empty or belongs to no built-in entry.</returns>
        /// <remarks>
        /// Returns null rather than falling back to <see cref="Neutral"/>, so a character carrying a key
        /// that names no built-in style reads as unresolved, instead of reporting a style it does not have.
        /// </remarks>
        public static DeliveryProfile Find(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;

            for (int i = 0; i < All.Length; i++)
            {
                if (string.Equals(All[i].Key, key, StringComparison.Ordinal)) return All[i];
            }

            return null;
        }
    }
}
