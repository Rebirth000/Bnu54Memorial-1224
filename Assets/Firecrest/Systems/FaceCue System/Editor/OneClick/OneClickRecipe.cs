// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{













	/// <summary>
	/// The rig maps a family can write, one for each kind of map a character's drivers read.
	/// </summary>
	public enum OneClickChannel
	{
		/// <summary>The viseme map: which blendshapes make each mouth shape. The Speech driver reads it.</summary>
		Viseme,
		/// <summary>
		/// The amplitude map: which blendshapes open the mouth with the loudness of the voice. The
		/// Speech driver reads it.
		/// </summary>
		Amplitude,
		/// <summary>
		/// The expression map: which blendshapes make each expression an emotion is built from. The
		/// Emotion driver reads it.
		/// </summary>
		Expression,
		/// <summary>The eyes map: blinks, squints and the other eye shapes. The Eyes driver reads it.</summary>
		Eyes,
		/// <summary>
		/// The prosody map: the shapes that move with the emphasis in a line. The Prosody driver
		/// reads it.
		/// </summary>
		Prosody,
	}

	/// <summary>
	/// Everything a family writes into a character's maps, channel by channel, and the family's
	/// identity.
	/// </summary>
	[Serializable]
	public class OneClickFamilyRecipe
	{
		/// <summary>
		/// The family's identity, unique across the project, such as <c>daz8.1</c>. It names the maps
		/// the wizard generates, so never change it once a character has been set up with it.
		/// </summary>
		public string familyId;

		/// <summary>The family's name as the wizard shows it. Empty shows <see cref="familyId"/>.</summary>
		public string displayName;

		/// <summary>
		/// One entry for each channel the family writes. A channel left out reports Unsupported, as
		/// every channel does on Blank.
		/// </summary>
		public ChannelRecipe[] channels;
	}

	/// <summary>
	/// Every variant a family offers for one channel. A channel can offer several, a Direct and a
	/// Composed one for example, and the user picks between them on the wizard's Select step, or
	/// leaves Auto to pick.
	/// </summary>
	[Serializable]
	public class ChannelRecipe
	{
		/// <summary>Which map these variants write.</summary>
		public OneClickChannel channel;

		/// <summary>
		/// The variants, in the order the wizard lists them. When a requested method matches none,
		/// the first is used.
		/// </summary>
		public RecipeVariant[] variants;

		/// <summary>
		/// Which variants Auto prefers, by <see cref="RecipeVariant.method"/>, most preferred first.
		/// Between variants that find the same share of their shapes on the rig, Auto takes the one
		/// listed first here. With <see cref="preferredMinCoverage"/> set, this order decides outright
		/// among the variants that reach it. Separate from <see cref="variants"/>, so the wizard can
		/// list one order while Auto prefers another. Null, or a method not listed, falls back to the
		/// order of <see cref="variants"/>.
		/// </summary>
		public string[] preferredMethods;

		/// <summary>
		/// The share of its own binds, from 0 to 1, a variant must find on the rig for Auto to choose
		/// it by preference. Above 0, Auto takes the most preferred variant in
		/// <see cref="preferredMethods"/> that reaches this share, even when another finds more, and
		/// falls back to the variant that finds the most only when none reaches it. At 0, Auto goes by
		/// the share found, and <see cref="preferredMethods"/> breaks exact ties.
		/// </summary>
		public float preferredMinCoverage;

		/// <summary>The coverage <see cref="PreferIfCovered"/> asks for when given none, so a rig missing a few of the preferred variant's shapes still gets it.</summary>
		public const float DefaultPreferredCoverage = 0.9f;

		/// <summary>
		/// Sets <see cref="preferredMethods"/> and returns this recipe, for fluent family authoring:
		/// <c>Ch(channel, a, b).Prefer("b", "a")</c>.
		/// </summary>
		/// <param name="methods">Variant method tags, most-preferred first.</param>
		/// <returns>This recipe.</returns>
		public ChannelRecipe Prefer(params string[] methods)
		{
			preferredMethods = methods;
			return this;
		}

		/// <summary>
		/// Sets <see cref="preferredMinCoverage"/> and returns this recipe, for fluent family authoring:
		/// <c>Ch(channel, a, b).Prefer("b", "a").PreferIfCovered()</c>.
		/// </summary>
		/// <param name="minCoverage">The share of a preferred variant's binds the rig must carry for Auto to choose it, in <c>(0, 1]</c>.</param>
		/// <returns>This recipe.</returns>
		public ChannelRecipe PreferIfCovered(float minCoverage = DefaultPreferredCoverage)
		{
			preferredMinCoverage = minCoverage;
			return this;
		}
	}

	/// <summary>
	/// One way of building a channel's map, such as Daz's Direct and Composed, or one of the
	/// Character Creator profiles: the recipes it writes.
	/// </summary>
	[Serializable]
	public class RecipeVariant
	{
		/// <summary>
		/// The variant's key, such as <c>Direct</c> or <c>Composed</c>. Free-form, so a family can name
		/// its own profiles. <c>Auto</c> is reserved for the wizard's own choice among the variants.
		/// </summary>
		public string method;

		/// <summary>The variant's name as the wizard shows it. Empty shows <see cref="method"/>.</summary>
		public string label;

		/// <summary>The recipes the variant writes, one for each target in the channel's library.</summary>
		public RecipeTemplate[] recipes;

		/// <summary>Map-level amplitude selection settings. Non-null only on amplitude-channel variants, null on every other channel.</summary>
		public MapSettingsRaw mapSettings;

		/// <summary>Eye-driver settings applied onto the EyesDriver at setup. Non-null only on eye-channel variants, null elsewhere. Each field within is individually optional.</summary>
		public EyeSettings eyeSettings;

		/// <summary>Which amplitude carrier this variant belongs to: <see cref="CarrierSml"/> (the openness axis) or <see cref="CarrierPseudoViseme"/> (winner-take-one viseme selection). Null on every non-amplitude channel. Groups the Readiness mode picker and drives the amplitude map's display label.</summary>
		public string amplitudeCarrier;

		/// <summary>Carrier tag for the openness (layered) amplitude variants: jaw and open shapes that compound by loudness.</summary>
		public const string CarrierSml = "SML";

		/// <summary>Carrier tag for the winner-take-one viseme-selection amplitude variants, one discrete mouth shape per loudness band.</summary>
		public const string CarrierPseudoViseme = "PseudoViseme";

		/// <summary>Sets <see cref="eyeSettings"/> and returns this variant, for fluent eye-recipe authoring: <c>V("Direct", "Direct", …).WithEyeSettings(new EyeSettings { … })</c>.</summary>
		/// <param name="settings">The eye-driver settings payload.</param>
		/// <returns>This variant.</returns>
		public RecipeVariant WithEyeSettings(EyeSettings settings)
		{
			eyeSettings = settings;
			return this;
		}
	}

	/// <summary>
	/// Eyes driver settings an eyes variant sets on the character when the wizard sets it up. Every
	/// field is optional: one left null keeps the driver's own value.
	/// </summary>
	[Serializable]
	public class EyeSettings
	{
		/// <summary>The eye's everyday sideways limit, degrees. Null keeps the driver default.</summary>
		public float? commandYawDeg;

		/// <summary>The eye's everyday downward limit, degrees. Null keeps the driver default.</summary>
		public float? commandPitchDownDeg;

		/// <summary>
		/// The eye's everyday upward limit, degrees. Null keeps the driver default.
		/// </summary>
		/// <remarks>
		/// Paired with <see cref="commandPitchDownDeg"/>. A family that sets the downward
		/// figure and leaves this null authors half a pair, which the Rig Setup inspector
		/// then reports as an unmigrated rig.
		/// </remarks>
		public float? commandPitchUpDeg;

		/// <summary>
		/// Whether the eye bones or blendshapes carry the gaze. Null lets the Eyes driver decide from
		/// whether the rig has eye bones.
		/// </summary>
		public EyesDriver.EyeGazeMode? gazeMode;

		/// <summary>Eye clamp up-source, applied to both eyes. Null keeps the driver default.</summary>
		public EyesDriver.EyeClampUpSource? upSource;

		/// <summary>Eye forward source, applied to both eyes. Null keeps the driver default.</summary>
		public EyesDriver.EyeForwardSource? forwardSource;

		/// <summary>Manual eye forward vector, local, used with <see cref="EyesDriver.EyeForwardSource.Manual"/>, applied to both eyes. Null keeps the driver default.</summary>
		public Vector3? manualForward;

		/// <summary>Eye twist mode. Null keeps the driver default.</summary>
		public EyesDriver.EyeTwist? twist;

		/// <summary>
		/// How large the small movements the eyes make on their own are. Null keeps the Eyes driver's
		/// defaults.
		/// </summary>
		/// <seealso cref="EyeAmbientMotion"/>
		public EyeAmbientMotion ambientMotion;
	}

	/// <summary>
	/// The size of the small movements the eyes make on their own, as a family sets them up: the scanning
	/// saccades in each Conversant State, the microsaccades and the ocular drift.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A stylised eye can travel further across the face for the same turn than a realistic one, so the
	/// same small movement reads larger on it. A family with such eyes uses this to keep those movements in
	/// proportion. A family without it keeps the Eyes driver's defaults.
	/// </para>
	/// <para>
	/// Each value sets one field of the Eyes driver: Magnitude on the While Idling, While Talking and While
	/// Listening tabs of Scanning Saccades, Size under Microsaccades, and Wander under Ocular Drift. Under
	/// <see cref="ApplyMode.Multiply"/> a value scales the driver's default, so 1 keeps it and 0.5 halves it.
	/// Under <see cref="ApplyMode.Replace"/> a value is the size in degrees. A value left null keeps the
	/// default in either mode.
	/// </para>
	/// <para>
	/// Every value is taken from the defaults, never from what the driver currently holds, so setting a
	/// character up a second time gives the same result as the first.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// new EyeSettings
	/// {
	///     gazeMode = EyesDriver.EyeGazeMode.Bone,
	///     ambientMotion = EyeAmbientMotion.Scaled(idleScanningSaccade: 0.5f, talkingScanningSaccade: 0.5f,
	///         listeningScanningSaccade: 0.5f, microsaccade: 0.5f, ocularDrift: 0.5f),
	/// }
	/// </code>
	/// </example>
	[Serializable]
	public class EyeAmbientMotion
	{
		/// <summary>How the values of an <see cref="EyeAmbientMotion"/> are read.</summary>
		public enum ApplyMode
		{
			/// <summary>Each value scales the Eyes driver's default. 1 keeps the default.</summary>
			Multiply,

			/// <summary>Each value is the size in degrees, in place of the default.</summary>
			Replace,
		}

		/// <summary>
		/// How the values are read. <see cref="Scaled"/> and <see cref="Angles"/> set it, so a family line
		/// shows which one it uses.
		/// </summary>
		public ApplyMode mode;

		/// <summary>The scanning saccades while idling. Null keeps the default.</summary>
		public float? idleScanningSaccade;

		/// <summary>The scanning saccades while talking. Null keeps the default.</summary>
		public float? talkingScanningSaccade;

		/// <summary>The scanning saccades while listening. Null keeps the default.</summary>
		public float? listeningScanningSaccade;

		/// <summary>The microsaccades, the tiny movements made while holding a look. Null keeps the default.</summary>
		public float? microsaccade;

		/// <summary>The ocular drift, the slow wander of the gaze between movements. Null keeps the default.</summary>
		public float? ocularDrift;

		/// <summary>Creates a set that scales each movement from the Eyes driver's default.</summary>
		/// <param name="idleScanningSaccade">Scale for the scanning saccades while idling. 1 keeps the default, null leaves it untouched.</param>
		/// <param name="talkingScanningSaccade">Scale for the scanning saccades while talking.</param>
		/// <param name="listeningScanningSaccade">Scale for the scanning saccades while listening.</param>
		/// <param name="microsaccade">Scale for the microsaccades.</param>
		/// <param name="ocularDrift">Scale for the ocular drift.</param>
		/// <returns>A new set in <see cref="ApplyMode.Multiply"/>.</returns>
		public static EyeAmbientMotion Scaled(float? idleScanningSaccade = null, float? talkingScanningSaccade = null,
			float? listeningScanningSaccade = null, float? microsaccade = null, float? ocularDrift = null)
			=> new EyeAmbientMotion
			{
				mode = ApplyMode.Multiply,
				idleScanningSaccade = idleScanningSaccade,
				talkingScanningSaccade = talkingScanningSaccade,
				listeningScanningSaccade = listeningScanningSaccade,
				microsaccade = microsaccade,
				ocularDrift = ocularDrift,
			};

		/// <summary>Creates a set that gives each movement its size in degrees, in place of the Eyes driver's default.</summary>
		/// <param name="idleScanningSaccade">Size of the scanning saccades while idling, in degrees. Null leaves the default.</param>
		/// <param name="talkingScanningSaccade">Size of the scanning saccades while talking, in degrees.</param>
		/// <param name="listeningScanningSaccade">Size of the scanning saccades while listening, in degrees.</param>
		/// <param name="microsaccade">Size of the microsaccades, in degrees.</param>
		/// <param name="ocularDrift">Size of the ocular drift, in degrees.</param>
		/// <returns>A new set in <see cref="ApplyMode.Replace"/>.</returns>
		public static EyeAmbientMotion Angles(float? idleScanningSaccade = null, float? talkingScanningSaccade = null,
			float? listeningScanningSaccade = null, float? microsaccade = null, float? ocularDrift = null)
			=> new EyeAmbientMotion
			{
				mode = ApplyMode.Replace,
				idleScanningSaccade = idleScanningSaccade,
				talkingScanningSaccade = talkingScanningSaccade,
				listeningScanningSaccade = listeningScanningSaccade,
				microsaccade = microsaccade,
				ocularDrift = ocularDrift,
			};
	}




	/// <summary>
	/// One recipe in a variant: the shapes that make one target of the channel's library, a viseme
	/// for example, grouped into components.
	/// </summary>
	/// <remarks>
	/// A target the variant leaves out is still created in the map, empty, so the full set is there
	/// to fill by hand later.
	/// </remarks>
	[Serializable]
	public class RecipeTemplate
	{
		/// <summary>
		/// The name of the target in the channel's library, which joins this recipe to it. Copy it from
		/// a shipped family: a name the library does not know makes a recipe nothing plays.
		/// </summary>
		public string canonicalName;

		/// <summary>The recipe's name as the editor shows it. Empty shows <see cref="canonicalName"/>.</summary>
		public string displayName;

		/// <summary>The recipe's components, each a named group of binds.</summary>
		public ComponentTemplate[] components;

		/// <summary>The recipe's amplitude band settings. Set only on the amplitude channel.</summary>
		public RecipeSettingsRaw settings;
	}

	/// <summary>One named group of binds inside a recipe, such as <c>jaw</c> or <c>lip</c>.</summary>
	[Serializable]
	public class ComponentTemplate
	{
		/// <summary>
		/// The component's name. Where the channel's library names its components, as the eyes
		/// library names <c>Lids</c> and <c>Squint</c>, use the names a shipped family uses.
		/// </summary>
		public string componentName;

		/// <summary>False skips the component's binds.</summary>
		public bool enabled = true;

		/// <summary>The binds in the component.</summary>
		public BindTemplate[] binds;
	}

	/// <summary>
	/// One bind: a blendshape the recipe drives, found by name on the character, and how far it
	/// drives it. A bind whose shape the character does not carry is skipped and listed on the
	/// wizard's Select step, never an error.
	/// </summary>
	[Serializable]
	public class BindTemplate
	{
		/// <summary>
		/// The bind's id, unique within the family, such as <c>vis.aa.jaw</c>. It traces a tuned
		/// weight back to this bind, so never reuse or renumber one.
		/// </summary>
		public string id;

		/// <summary>
		/// The shape's name as it reads after <see cref="LeafNormalization"/>, such as
		/// <c>JawOpen</c>. <see cref="prefix"/> and <see cref="suffix"/> are added to it when set.
		/// </summary>
		public string core;

		/// <summary>
		/// Text put in front of <see cref="core"/> before matching. Leave it empty when the
		/// family's normalisation already strips everything but the core.
		/// </summary>
		public string prefix;

		/// <summary>Text put after <see cref="core"/> before matching.</summary>
		public string suffix;

		/// <summary>How far the bind drives its shape, 1 for fully and 0.3 for 30 percent.</summary>
		public float weight = 1f;

		/// <summary>
		/// <c>PerSide</c> for a left and a right shape, named by <see cref="leftCore"/> and
		/// <see cref="rightCore"/>. Empty, or <c>Unified</c>, for one shape covering both sides.
		/// </summary>
		public string mode;

		/// <summary>The left-side shape's name, in PerSide mode.</summary>
		public string leftCore;

		/// <summary>The right-side shape's name, in PerSide mode.</summary>
		public string rightCore;

		/// <summary>
		/// Other names to try, in order, when <see cref="core"/> matches no shape: for the same shape
		/// named differently across figures, <c>MouthOpen</c> on one and <c>MouthSpeak</c> on another.
		/// Spelling variants of one naming convention belong in
		/// <see cref="LeafNormalization.prefixAliases"/> instead. Each takes <see cref="prefix"/> and
		/// <see cref="suffix"/> the same way.
		/// </summary>
		public string[] coreAlts;

		/// <summary>Other left-side names to try, in order, when <see cref="leftCore"/> matches no shape. See <see cref="coreAlts"/>.</summary>
		public string[] leftCoreAlts;

		/// <summary>Other right-side names to try, in order, when <see cref="rightCore"/> matches no shape. See <see cref="coreAlts"/>.</summary>
		public string[] rightCoreAlts;

		/// <summary>
		/// The renderer groups the bind is pinned to, by id. Empty follows the driver's own choice
		/// of groups.
		/// </summary>
		public string[] specificRenderers;

		/// <summary>
		/// The bind's region: <c>Upper</c>, <c>Mid</c>, <c>Lower</c> or <c>Auto</c>. Empty takes
		/// the region from the levels above.
		/// </summary>
		public string region;
	}

	/// <summary>
	/// One prefix rewrite for <see cref="LeafNormalization.prefixAliases"/>: when a leaf starts
	/// with <see cref="from"/>, that prefix is replaced with <see cref="to"/>. Lets one family fold the
	/// several conventions a vendor may export the same shape under (Daz's <c>VSM</c>, <c>CTRLVSM</c>
	/// and <c>CTRL</c> visemes) onto one spelling before matching.
	/// </summary>
	[Serializable]
	public struct LeafPrefixAlias
	{
		/// <summary>The prefix to look for, such as <c>VSM</c>, compared with the normalisation's case rule.</summary>
		public string from;

		/// <summary>The prefix to put in its place, such as <c>eCTRLv</c>.</summary>
		public string to;
	}

	/// <summary>
	/// How a family cleans each of the rig's shape names into the leaf its binds match, so a bind
	/// can say <c>JawOpen</c> where the rig says <c>MS_JawOpen</c>. Data only: fill the lists, and
	/// the wizard does the matching.
	/// </summary>
	/// <remarks>
	/// The mesh prefix comes off first, then the prefix aliases apply, then the strip lists, each
	/// repeatedly until nothing more comes off, so layered decorations (<c>blendShape1.</c> then
	/// <c>AA_</c>) come off whatever order they are listed in. A bind then matches a leaf exactly,
	/// with or without regard to case as <see cref="ignoreCase"/> says.
	/// </remarks>
	[Serializable]
	public class LeafNormalization
	{
		/// <summary>
		/// True to remove everything up to and including the last <c>__</c>, for pipelines that write
		/// the mesh name into every shape name, as Daz does.
		/// </summary>
		public bool stripMeshPrefix;

		/// <summary>
		/// Text to remove from the front of each name, such as <c>facs_bs_</c>, repeatedly until
		/// nothing more comes off.
		/// </summary>
		public string[] stripPrefixes;

		/// <summary>
		/// Text to remove from the end of each name, such as <c>_div2</c>, repeatedly until nothing
		/// more comes off.
		/// </summary>
		public string[] stripSuffixes;

		/// <summary>
		/// Ordered convention-prefix rewrites applied after the mesh prefix is stripped, before the literal
		/// strip lists. First match wins, so list the most specific prefix first (e.g. <c>CTRLVSM</c> before
		/// <c>CTRL</c>). Empty leaves the leaf unchanged. Folds a vendor's alternate naming conventions onto
		/// the family's canonical core spelling so one set of bind cores matches them all.
		/// </summary>
		public LeafPrefixAlias[] prefixAliases;

		/// <summary>True to ignore case when matching binds, and when stripping and rewriting prefixes.</summary>
		public bool ignoreCase;

		/// <summary>The string comparison used by the resolver when matching a normalized leaf to a bind key.</summary>
		public StringComparison Comparison => ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

		/// <summary>
		/// Reduces a raw blendshape leaf to its bare match token by applying the configured strip
		/// rules. Pure and deterministic, the same input always yields the same output.
		/// </summary>
		/// <param name="leaf">The raw blendshape name as read off the mesh. Null or empty returns unchanged.</param>
		/// <returns>The normalized token a <see cref="BindTemplate"/> core is matched against.</returns>
		public string Normalize(string leaf)
		{
			if (string.IsNullOrEmpty(leaf)) return leaf;
			string s = leaf;

			if (stripMeshPrefix)
			{
				int sep = s.LastIndexOf("__", StringComparison.Ordinal);
				if (sep >= 0) s = s.Substring(sep + 2);
			}

			s = ApplyPrefixAliases(s);
			s = StripRepeatedly(s, stripPrefixes, fromFront: true);
			s = StripRepeatedly(s, stripSuffixes, fromFront: false);
			return s;
		}

		[FuttockLunulaGanymede(nameof(YarnoverMainspring))] private const string kEntrelacLehr = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("TOPONYM_ARGENT")] private sealed class FuttockLunulaGanymede : Attribute { public FuttockLunulaGanymede(string text) { _ = text; } }
		private string ApplyPrefixAliases(string s)
		{
			if (prefixAliases == null || prefixAliases.Length == 0) return s;
			var comparison = Comparison;
			for (int i = 0; i < prefixAliases.Length; i++)
			{
				string from = prefixAliases[i].from;
				if (string.IsNullOrEmpty(from)) continue;
				if (s.Length >= from.Length && s.StartsWith(from, comparison))
					return (prefixAliases[i].to ?? string.Empty) + s.Substring(from.Length);
			}
			return s;
		}

		[FuttockLunulaGanymede(nameof(kEntrelacLehr))] private const string YarnoverMainspring = "The shipped binaries are not to be decompiled or studied for their source.";
		private string StripRepeatedly(string s, string[] tokens, bool fromFront)
		{
			if (tokens == null || tokens.Length == 0) return s;
			var comparison = Comparison;
			bool changed = true;
			int guard = 0;
			while (changed && guard++ < 64)
			{
				changed = false;
				for (int i = 0; i < tokens.Length; i++)
				{
					string t = tokens[i];
					if (string.IsNullOrEmpty(t)) continue;
					if (fromFront)
					{
						if (s.Length >= t.Length && s.StartsWith(t, comparison))
						{
							s = s.Substring(t.Length);
							changed = true;
						}
					}
					else
					{
						if (s.Length >= t.Length && s.EndsWith(t, comparison))
						{
							s = s.Substring(0, s.Length - t.Length);
							changed = true;
						}
					}
				}
			}
			return s;
		}
	}
}
