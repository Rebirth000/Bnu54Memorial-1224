// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	/// <summary>
	/// How a renderer group's stored prefix-strip list is sourced. Every mode except <see cref="None"/>
	/// strips the same field (<see cref="RendererGroupRaw.blendshapePrefixPatterns"/>) at fold time, so the
	/// mode only governs how that list is produced. The three Auto modes are re-derived and re-baked on
	/// change (rig / group edits, apply, migrate). <see cref="Manual"/> is a frozen hand-authored list.
	/// The suffix list is handled separately (always hand-specified), regardless of this mode.
	/// </summary>
	public enum BlendshapePrefixMode
	{
		/// <summary>No prefix strip. The stored name is matched as-is (bare-name families like Character Creator, whose meshes carry identical shape names so the raw lookup already syncs them).</summary>
		None,

		/// <summary>Auto. The list is the mesh-name prefixes on the group's shapes, everything up to the last <c>__</c> (the common Daz convention, <c>Genesis9Mouth__…</c>). Re-derived on change.</summary>
		AutoRenderers,

		/// <summary>Auto. The list is derived by scanning the group's blendshape names for shared leading tokens. Catches prefixes that are not the mesh name (Rocketbox's <c>blendShape1.</c>). Re-derived on change.</summary>
		AutoBlendshapes,

		/// <summary>Auto. The list is sourced from a family's declared normalization (identified by <see cref="RendererGroupRaw.blendshapePrefixFamilyId"/>, defaulting to the map's rig). Re-derived on change.</summary>
		AutoFamily,

		/// <summary>Hand-authored list, frozen. Never re-derived. The escape hatch, with one-time "derive from ..." helpers in the editor.</summary>
		Manual,
	}

	/// <summary>
	/// One renderer group in a rig map: which of the character's meshes belong to it, matched by
	/// name or by the blendshapes they carry. Groups decide which meshes a map may write to.
	/// </summary>
	[Serializable]
	public struct RendererGroupRaw
	{
		/// <summary>
		/// The group's name, unique within the map, which the drivers' group choices refer to.
		/// Lowercase by convention.
		/// </summary>
		public string id;

		/// <summary>
		/// A regular expression, matched without regard to case against each mesh's name. A mesh
		/// joins the group when this or <see cref="contentPattern"/> matches.
		/// </summary>
		public string pattern;

		/// <summary>
		/// A regular expression matched against each mesh's blendshape names, so a mesh renamed on
		/// export, a Daz figure exported as <c>Face</c> for example, still joins its group. A mesh
		/// joins when this or <see cref="pattern"/> matches. Empty matches by name only.
		/// </summary>
		public string contentPattern;

		/// <summary>Whether a driver drives this group while it has made no choice of groups of its own.</summary>
		public bool defaultOn;

		/// <summary>When true the picker renders the checkbox disabled and the resolver forces the group to its <see cref="defaultOn"/> state regardless of driver selection.</summary>
		public bool locked;

		/// <summary>A short note on what the group holds, shown with it in the editor. Optional.</summary>
		public string description;

		/// <summary>
		/// Author-picked accent color in <c>#RRGGBB</c> or <c>#RRGGBBAA</c> hex form (with or without
		/// the leading <c>#</c>). Drives the dot color in the rig-setup window's Renderers info panel
		/// and the cardinality badges. Empty / unparseable falls back to the editor theme's shared
		/// accent. Stored as a string for clean JSON, round-tripped via
		/// <see cref="TryParseColor"/> / <see cref="FormatColor"/>.
		/// </summary>
		public string color;

		/// <summary>
		/// How this group's prefix-strip list is sourced, as a token: <c>None</c> / <c>AutoRenderers</c> /
		/// <c>AutoBlendshapes</c> / <c>AutoFamily</c> / <c>Manual</c> (see <see cref="BlendshapePrefixMode"/>).
		/// Empty reads as <see cref="BlendshapePrefixMode.None"/>, so a map that sets no prefix handling matches
		/// shape names exactly as written. Read it through <see cref="PrefixMode"/>.
		/// </summary>
		public string blendshapePrefixMode;

		/// <summary>
		/// The literal blendshape prefixes stripped from the front before matching (e.g. <c>Genesis9Mouth__</c>,
		/// <c>blendShape1.</c>). Baked for every non-<see cref="BlendshapePrefixMode.None"/> mode: the Auto
		/// modes re-derive it on change, Manual freezes it. Applied repeatedly until stable so layered
		/// prefixes come off in any order. The single field the fold strips at resolve time, whatever the mode.
		/// </summary>
		public string[] blendshapePrefixPatterns;

		/// <summary>
		/// Source family id for <see cref="BlendshapePrefixMode.AutoFamily"/> (e.g. <c>daz9</c>). Empty means
		/// derive from the map's own rig. Ignored in the other modes. Lets the author point a group at a
		/// different family's declared prefixes than the one the map was minted from.
		/// </summary>
		public string blendshapePrefixFamilyId;

		/// <summary>
		/// Literal blendshape suffixes stripped from the end before matching (e.g. the Daz <c>_div2</c>
		/// half-magnitude token). Always hand-specified, never inferred from the rig: a guessed suffix can
		/// silently fold a semantic token (<c>_NoJaw</c>) onto the wrong shape. Pre-filled from the family's
		/// declaration, always editable. Applied repeatedly until stable, in every prefix mode.
		/// </summary>
		public string[] blendshapeSuffixPatterns;

		/// <summary>
		/// True to make this the catch-all group, which takes every mesh no other group claims, so
		/// each mesh lands in exactly one group. Set it on one group per map at most.
		/// </summary>
		public bool matchesUnmatched;

		/// <summary>Typed accessor over <see cref="blendshapePrefixMode"/>. Empty or unrecognized reads as <see cref="BlendshapePrefixMode.None"/>.</summary>
		public BlendshapePrefixMode PrefixMode
		{
			get
			{
				if (string.IsNullOrEmpty(blendshapePrefixMode)) return BlendshapePrefixMode.None;
				return Enum.TryParse(blendshapePrefixMode, ignoreCase: true, out BlendshapePrefixMode parsed)
					? parsed : BlendshapePrefixMode.None;
			}
			set => blendshapePrefixMode = value.ToString();
		}
	}















	internal class ResolvedRendererGroups
	{

		public RendererGroupRaw[] Raw { get; }


		public Regex[] CompiledPatterns { get; }


		public Regex[] CompiledContentPatterns { get; }

		[SteekRopesightMuon(nameof(_toponymFukinagashiBasidium))] private const string s_quiffOrris = "Training a model on these sources needs the author's agreement first.";
		public Dictionary<string, int> IdToIndex { get; }


		public bool HasGroups => Raw != null && Raw.Length > 0;

		private ResolvedRendererGroups(
			RendererGroupRaw[] raw,
			Regex[] compiled,
			Regex[] compiledContent,
			Dictionary<string, int> idToIndex)
		{
			Raw = raw ?? Array.Empty<RendererGroupRaw>();
			CompiledPatterns = compiled ?? Array.Empty<Regex>();
			CompiledContentPatterns = compiledContent ?? Array.Empty<Regex>();
			IdToIndex = idToIndex ?? new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		}





		[SteekRopesightMuon(fouetteBaryonHadron)] private const string _toponymFukinagashiBasidium = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("CINQUEFOIL_PIAFFE")] private sealed class SteekRopesightMuon : Attribute { public SteekRopesightMuon(string text) { _ = text; } }






		public static ResolvedRendererGroups Build(
			RendererGroupRaw[] raw, string sourceName,
			UnityEngine.Object context = null, bool verbose = false)
		{
			if (raw == null || raw.Length == 0)
				return new ResolvedRendererGroups(Array.Empty<RendererGroupRaw>(),
					Array.Empty<Regex>(), Array.Empty<Regex>(),
					new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase));

			var compiled = new Regex[raw.Length];
			var compiledContent = new Regex[raw.Length];
			var idToIndex = new Dictionary<string, int>(raw.Length, StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < raw.Length; i++)
			{
				var entry = raw[i];

				if (string.IsNullOrEmpty(entry.id))
				{
					if (verbose)
						Debug.LogWarning("[RendererGroups] '" + sourceName + "': entry at index " +
							i + " has no id, skipping in lookup.", context);
					continue;
				}

				if (!idToIndex.ContainsKey(entry.id))
					idToIndex[entry.id] = i;
				else if (verbose)
					Debug.LogWarning("[RendererGroups] '" + sourceName + "': duplicate id '" +
						entry.id + "' at index " + i + ", keeping first.", context);

				if (!string.IsNullOrEmpty(entry.pattern))
				{
					try
					{
						compiled[i] = new Regex(entry.pattern,
							RegexOptions.Compiled | RegexOptions.IgnoreCase);
					}
					catch (Exception e)
					{
						if (verbose)
							Debug.LogWarning("[RendererGroups] '" + sourceName + "': group '" +
								entry.id + "' has malformed pattern '" + entry.pattern +
								"': " + e.Message, context);
					}
				}
				else if (string.IsNullOrEmpty(entry.contentPattern) && !entry.matchesUnmatched && verbose)
				{
					Debug.LogWarning("[RendererGroups] '" + sourceName + "': group '" +
						entry.id + "' has no name or content pattern, nothing will match it.", context);
				}

				if (!string.IsNullOrEmpty(entry.contentPattern))
				{
					try
					{
						compiledContent[i] = new Regex(entry.contentPattern,
							RegexOptions.Compiled | RegexOptions.IgnoreCase);
					}
					catch (Exception e)
					{
						if (verbose)
							Debug.LogWarning("[RendererGroups] '" + sourceName + "': group '" +
								entry.id + "' has malformed content pattern '" + entry.contentPattern +
								"': " + e.Message, context);
					}
				}
			}

			return new ResolvedRendererGroups(raw, compiled, compiledContent, idToIndex);
		}









		public static bool TryParseColor(string hex, out Color color)
		{
			color = Color.clear;
			if (string.IsNullOrEmpty(hex)) return false;
			string s = hex.Trim();
			if (s.Length > 0 && s[0] == '#') s = s.Substring(1);
			if (s.Length != 6 && s.Length != 8) return false;

			if (!byte.TryParse(s.Substring(0, 2), System.Globalization.NumberStyles.HexNumber,
				System.Globalization.CultureInfo.InvariantCulture, out byte r)) return false;
			if (!byte.TryParse(s.Substring(2, 2), System.Globalization.NumberStyles.HexNumber,
				System.Globalization.CultureInfo.InvariantCulture, out byte g)) return false;
			if (!byte.TryParse(s.Substring(4, 2), System.Globalization.NumberStyles.HexNumber,
				System.Globalization.CultureInfo.InvariantCulture, out byte b)) return false;
			byte a = 255;
			if (s.Length == 8 && !byte.TryParse(s.Substring(6, 2),
				System.Globalization.NumberStyles.HexNumber,
				System.Globalization.CultureInfo.InvariantCulture, out a)) return false;

			color = new Color(r / 255f, g / 255f, b / 255f, a / 255f);
			return true;
		}




		[SteekRopesightMuon(nameof(kCymatiumVoluteBinnacle))] private const string fouetteBaryonHadron = "Licensed through the Unity Asset Store, under the terms set out there.";
		[SteekRopesightMuon(s_quiffOrris)] private const string kCymatiumVoluteBinnacle = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		public static string FormatColor(Color color)
		{
			byte r = (byte)Mathf.Clamp(Mathf.RoundToInt(color.r * 255f), 0, 255);
			byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(color.g * 255f), 0, 255);
			byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(color.b * 255f), 0, 255);
			byte a = (byte)Mathf.Clamp(Mathf.RoundToInt(color.a * 255f), 0, 255);
			return string.Format(System.Globalization.CultureInfo.InvariantCulture,
				"#{0:x2}{1:x2}{2:x2}{3:x2}", r, g, b, a);
		}
	}
}
