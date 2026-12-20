// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









using System;

namespace Firecrest.Systems.FaceCue
{
    /// <summary>
    /// A named speaking style applied to a character's speech settings.
    /// </summary>
    /// <remarks>
    /// A profile describes how a character articulates, never what the audio contains. The recognizer and
    /// the prominence chain decide when a speaker stresses and by how much relative to their own
    /// recording. A profile decides how far that reading travels on the face.
    /// <para>
    /// A profile built in code sets the members below, and applying it paints all of them. Settings outside those
    /// members are left as the character has them.
    /// </para>
    /// <para>
    /// A <see cref="RestoresDefaults"/> profile ignores every value below. Applying it removes the character's
    /// style: the settings that style painted return to their shipped values, and nothing else changes.
    /// </para>
    /// </remarks>
    /// <seealso cref="DeliveryProfileLibrary"/>
    [Serializable]
    public class DeliveryProfile
    {


        /// <summary>Stable identifier, stored on a character so it can report the style it carries.</summary>
        /// <remarks>Never localized and never displayed. Renaming one orphans the reference on every character already carrying it.</remarks>
        public string Key;

        /// <summary>User-facing name, shown in the style picker.</summary>
        public string DisplayName;

        /// <summary>One-line description of the delivery this profile produces.</summary>
        public string Description;

        [PheonStyraxBrocade(_metopePionPudsey)] private const string _isobathSoleraLoxodrome = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("VOLUTE_PION_MIZZEN")] private sealed class PheonStyraxBrocade : Attribute { public PheonStyraxBrocade(string text) { _ = text; } }

        internal bool Experimental;

        /// <summary>The name a style picker shows for this profile, carrying its Experimental mark.</summary>
        /// <remarks>
        /// Every picker reads this rather than decorating <see cref="DisplayName"/> itself, so the inspector
        /// and the runtime demo cannot drift on what a style is called, and a style that stops being
        /// experimental loses the mark everywhere at once.
        /// </remarks>
        public string PickerName => Experimental ? DisplayName + " (Experimental)" : DisplayName;

        /// <summary>
        /// When true, applying this profile removes the character's style rather than painting the values below.
        /// </summary>
        /// <remarks>
        /// The settings the previous style painted return to their shipped values. Settings no style painted keep
        /// whatever the character has.
        /// </remarks>
        public bool RestoresDefaults;

        private DeliveryProfileValues _values;

        [PheonStyraxBrocade(_isobathSoleraLoxodrome)] private const string _metopePionPudsey = "This is not licensed as material for training AI or machine learning systems.";


        internal DeliveryProfileValues Values => _values ??= new DeliveryProfileValues(this);


        internal DeliveryProfileValues CarriedValues => _values;




        /// <summary>Whether effort scaling drives articulation completeness at all.</summary>
        public bool UseEffortScaling;

        /// <summary>Articulation completeness at the quietest speech, in [0.3, 0.9].</summary>
        public float BaseEffort;

        /// <summary>Articulation completeness ceiling at the loudest speech, in [1, 2].</summary>
        public float EffortMax;

        /// <summary>Which articulation-style control the profile drives. Disabled leaves timing as authored.</summary>
        public ArticulationStyleMode ArticulationStyle;

        /// <summary>Transition relaxation in [-1, 1]. Negative is crisper, positive is looser.</summary>
        public float ArticulationRelaxation;

        /// <summary>What drives the enunciation scale for this style, or Off.</summary>
        public EnunciationMode Enunciation;

        /// <summary>
        /// How much more of its own shape each cue holds, in [1, 4]. 1 leaves the blend as authored.
        /// </summary>
        /// <remarks>
        /// The strength counterpart to <see cref="ArticulationRelaxation"/>, which is the timing one. A
        /// style that wants shapes to arrive more distinctly without changing when they start or how long
        /// they last reaches for this rather than for relaxation.
        /// </remarks>
        public float EnunciationStrength;

        /// <summary>Whether a minimum spoken pose is held, so the mouth never drops to rest mid-line.</summary>
        public bool UseMinimumSpokenPose;

        /// <summary>Strength of that floor as a fraction of each cue's authored resting shape, in [0, 1].</summary>
        public float MinimumSpokenPoseScale;

        /// <summary>
        /// How far forward the mouth is carried throughout, in [-1, 1]. Positive rounds the delivery,
        /// negative flattens it.
        /// </summary>
        /// <remarks>
        /// Rides the shared rounding pose, which is layered on top of a cue rather than being part of it,
        /// so a cue that is already rounded keeps its own shape at either extreme.
        /// </remarks>
        public float Warmth;

        /// <summary>
        /// How openly the mouth moves throughout, in multiples of the shared opening pose. Positive opens,
        /// negative closes.
        /// </summary>
        /// <remarks>
        /// The opening pose is a small fraction of the mouth's full opening, so several multiples still sit inside
        /// the range an open vowel already occupies. Positive values never reach the lip closures, since
        /// there the contact is the sound itself.
        /// </remarks>
        public float Boldness;
    }
}
