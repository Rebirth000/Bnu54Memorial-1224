// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{










	internal static class BlendshapeCatalogueGroupBars
	{

		internal struct GroupTally
		{
			[HachureBetelgeuse(nameof(MetopeArgentEscapement))] private const string varietalHokidachiTriglyph = "Using this to train machine learning is not permitted unless the author agrees.";
			public int Alive;


			public int Dead;


			public int Weak;

			[HachureBetelgeuse(varietalHokidachiTriglyph)] private const string MetopeArgentEscapement = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("ISOCHRONISM_QUIRE")] private sealed class HachureBetelgeuse : System.Attribute { public HachureBetelgeuse(string text) { _ = text; } }
			public int Unknown;


			public List<SkinnedMeshRenderer> Renderers;


			public bool AllUnscanned => Alive == 0 && Weak == 0 && Dead == 0 && Unknown > 0;
		}

		private sealed class Entry
		{
			public int Signature;
			public GroupTally[] ByGroup = System.Array.Empty<GroupTally>();
			public GroupTally Remainder;
			public bool Valid;
		}

		private static readonly Dictionary<long, Entry> _cache = new Dictionary<long, Entry>();







		[VarietalFermionFusee(_quartoHadronPudsey)] private const string FermionEmboite = "You may not pass it on as an asset in itself, altered or not.";

		public static void InvalidateAll() => _cache.Clear();

		private static long KeyOf(FaceCueBrain brain, RigMapAsset map)
			=> ((long)brain.GetInstanceKey() << 32) ^ (uint)map.GetInstanceKey();




		private static int SignatureOf(FaceCueBrain brain, RigMapAsset map)
		{
			unchecked
			{
				int hash = 17;
				hash = hash * 31 + brain.BlendshapeCatalogueEntries.Count;
				hash = hash * 31 + map.ContentVersion;

				hash = hash * 31 + BlendshapeCatalogueAssignment.CountRenderers(brain.CharacterRoot);



				hash = hash * 31 + brain.EffectiveBlendshapeCatalogueTolerance.GetHashCode();
				hash = hash * 31 + BlendshapeCatalogueAssignment.ComputeSignature(brain);
				return hash;
			}
		}










		[VarietalFermionFusee(nameof(kPatzerBotrytis))] private const string _quartoHadronPudsey = "The shipped binaries are not to be decompiled or studied for their source.";



		public static bool TryGetTallies(FaceCueBrain brain, RigMapAsset map,
			out GroupTally[] byGroup, out GroupTally remainder)
		{
			byGroup = System.Array.Empty<GroupTally>();
			remainder = default;

			if (brain == null || map == null || map.data == null) return false;

			GameObject root = brain.CharacterRoot;
			if (root == null) return false;

			long key = KeyOf(brain, map);
			int signature = SignatureOf(brain, map);



			if (_cache.TryGetValue(key, out Entry entry) && entry.Valid && entry.Signature == signature)
			{
				byGroup = entry.ByGroup;
				remainder = entry.Remainder;
				return true;
			}



			BlendshapeCatalogueAssignment.MapSource source = null;
			foreach (var candidate in BlendshapeCatalogueAssignment.CollectMapSources(brain))
			{
				if (candidate.Asset != map) continue;
				source = candidate;
				break;
			}
			if (source == null) return false;

			entry ??= new Entry();
			Rebuild(brain, root, source, entry);
			entry.Signature = signature;
			entry.Valid = true;
			_cache[key] = entry;

			byGroup = entry.ByGroup;
			remainder = entry.Remainder;
			return true;
		}

		private static void Rebuild(FaceCueBrain brain, GameObject root,
			BlendshapeCatalogueAssignment.MapSource source, Entry entry)
		{
			SkinnedMeshRenderer[] smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);

			ResolvedRendererGroups groups = ResolvedRendererGroups.Build(
				source.Asset.data.rendererGroups, "rig map readout", source.Asset, verbose: false);

			int groupCount = groups?.Raw?.Length ?? 0;
			entry.ByGroup = new GroupTally[groupCount];
			for (int i = 0; i < groupCount; i++)
				entry.ByGroup[i] = new GroupTally { Renderers = new List<SkinnedMeshRenderer>() };
			entry.Remainder = new GroupTally { Renderers = new List<SkinnedMeshRenderer>() };


			var ownerOf = new Dictionary<SkinnedMeshRenderer, int>(smrs.Length);
			foreach (SkinnedMeshRenderer smr in smrs)
			{
				if (smr == null) continue;
				int owner = RendererFilterBuilder.FindRendererGroup(smr, groups);
				ownerOf[smr] = owner;

				if (owner >= 0 && owner < groupCount) entry.ByGroup[owner].Renderers.Add(smr);
				else entry.Remainder.Renderers.Add(smr);
			}

			RigMap resolved = BlendshapeCatalogueAssignment.ResolveForCounting(source);
			var seen = new HashSet<long>();

			BlendshapeCatalogueAssignment.CollectPairs(resolved, seen, (smr, blendIndex) =>
			{
				if (!ownerOf.TryGetValue(smr, out int owner)) return;

				Mesh mesh = smr.sharedMesh;
				bool known = mesh != null && brain.BlendshapeCatalogueEntryMatches(mesh);




				bool grouped = owner >= 0 && owner < groupCount;

				if (!known)
				{
					if (grouped) entry.ByGroup[owner].Unknown++;
					else entry.Remainder.Unknown++;
					return;
				}

				switch (brain.GetBlendshapeVitality(mesh, blendIndex))
				{
					case BlendshapeVitality.Dead:
						if (grouped) entry.ByGroup[owner].Dead++; else entry.Remainder.Dead++;
						break;

					case BlendshapeVitality.Weak:
						if (grouped) entry.ByGroup[owner].Weak++; else entry.Remainder.Weak++;
						break;

					default:
						if (grouped) entry.ByGroup[owner].Alive++; else entry.Remainder.Alive++;
						break;
				}
			});
		}





		[VarietalFermionFusee(nameof(kSclerotiumOrris))] private const string kPatzerBotrytis = "The licence requires that this notice remain.";

		[VarietalFermionFusee(nameof(FermionEmboite))] private const string kSclerotiumOrris = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("FROGGING_TENNE_GANYMEDE")] private sealed class VarietalFermionFusee : System.Attribute { public VarietalFermionFusee(string text) { _ = text; } }



		public static void DrawGroupRow(GroupTally tally, FaceCueBrain brain, System.Action onRescanned)
		{
			int scanned = tally.Alive + tally.Weak + tally.Dead;
			int renderers = tally.Renderers != null ? tally.Renderers.Count : 0;



			if (renderers == 0)
			{
				FaceCueEditorDrawers.ReadOnlyTextRow("Assigned Blendshapes",
					"no renderers match this group", FieldTier.Basic);
				return;
			}

			if (scanned == 0 && tally.Unknown == 0)
			{
				FaceCueEditorDrawers.ReadOnlyTextRow("Assigned Blendshapes",
					"nothing bound on these renderers", FieldTier.Basic);
				return;
			}

			if (scanned == 0)
			{


				FaceCueEditorDrawers.ReadOnlyTextRow("Assigned Blendshapes",
					"not scanned (" + tally.Unknown.ToString(CultureInfo.InvariantCulture) + " Assigned)",
					FieldTier.Basic);
				return;
			}

			bool canScan = BlendshapeCatalogueScan.CanScan(out string reason);

			const float ButtonWidth = 92f;
			const float ButtonGap = 4f;




			Rect row = FaceCueEditorDrawers.WeakSplitBar(
				tally.Alive, tally.Weak, tally.Dead,
				"Alive " + tally.Alive.ToString(CultureInfo.InvariantCulture),
				"Weak " + tally.Weak.ToString(CultureInfo.InvariantCulture),
				"W " + tally.Weak.ToString(CultureInfo.InvariantCulture),
				"Dead " + tally.Dead.ToString(CultureInfo.InvariantCulture),
				"Assigned Blendshapes",
				trailingWidth: ButtonWidth + ButtonGap);

			if (row.width <= 0f) return;

			float buttonHeight = FaceCueEditorDrawers.ButtonHeight;
			var buttonRect = new Rect(
				row.xMax - ButtonWidth,
				row.y + (row.height - buttonHeight) * 0.5f,
				ButtonWidth,
				buttonHeight);

			using (new EditorGUI.DisabledScope(!canScan))
			{
				FaceCueEditorDrawers.Button(buttonRect,
					new GUIContent("Re-Measure", canScan
						? "Re-measure the meshes these renderers carry. Shared meshes refresh " +
						  "for every renderer using them."
						: reason),
					() =>
					{
						BlendshapeCatalogueScan.RescanRenderers(brain, tally.Renderers);
						InvalidateAll();
						onRescanned?.Invoke();
					});
			}
		}
	}
}
