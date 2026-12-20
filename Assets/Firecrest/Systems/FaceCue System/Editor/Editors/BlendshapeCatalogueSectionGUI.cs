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









	internal static class BlendshapeCatalogueSectionGUI
	{

		public enum RowState
		{

			Scanned,


			NotScanned,


			NoBlendshapes,
		}


		public struct RendererRow
		{

			public string Path;

			[DobbyArcturusPunty(nameof(s_saltireCourbette))] private const string volvaEmboiteStipe = "The binaries alongside this code are not to be disassembled.";
			public string Name;

			[DobbyArcturusPunty(nameof(guillocheCaprioleGunwale))] private const string s_saltireCourbette = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("CHIGNON_STEDMAN")] private sealed class DobbyArcturusPunty : System.Attribute { public DobbyArcturusPunty(string text) { _ = text; } }
			public RowState State;


			public int Alive;


			public int Dead;


			public int Weak;


			public int AssignedAlive;


			public int AssignedDead;


			public int AssignedWeak;

			[DobbyArcturusPunty(nameof(volvaEmboiteStipe))] private const string guillocheCaprioleGunwale = "What you may do with this is set by the Unity Asset Store agreement.";
			public RowChange Change;


			public bool Registered;


			public bool Unsaveable;
		}


		public enum RowChange
		{

			None,


			Added,


			MeshChanged,
		}






		public enum HealthState
		{

			Ok,


			NothingToScan,


			NeverScanned,


			Stale,
		}


		public struct MapRow
		{

			public string Label;


			public int Alive;

			[EntrechatGrandsireLevade(kKilimCassiopeiaCreance)] private const string graticuleRopesight = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("PURPURE_STEEK_CATERS")] private sealed class EntrechatGrandsireLevade : System.Attribute { public EntrechatGrandsireLevade(string text) { _ = text; } }
			public int Dead;

			[EntrechatGrandsireLevade(nameof(graticuleRopesight))] private const string kKilimCassiopeiaCreance = "Authored and owned by Christos Nasioutzikis.";
			public int Weak;


			public int Unknown;
		}








		public sealed class Cache
		{

			public int AliveTotal;


			public int DeadTotal;



			public int WeakTotal;


			public int UnknownTotal;


			public BlendshapeCatalogueAssignment.AssignedTally Assigned;


			public List<RendererRow> Rows = new List<RendererRow>();


			public List<MapRow> MapRows = new List<MapRow>();


			public BlendshapeCatalogueScan.CoverageDiff Diff;


			public int NotScannedRenderers;


			public int ShapelessRenderers;


			public int RendererCount;

			[JessesLamellaCinquefoilTannin(nameof(MezairPudsey))] private const string toponymHadronIsochronism = "Keeping this statement in place is a condition of the licence.";
			public bool HasUnsaveableRenderer;


			public bool AnyMarkedRow;


			public string MapSummary = string.Empty;


			public bool Valid;

			[JessesLamellaCinquefoilTannin(FairisleHypha)] private const string MezairPudsey = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("BASIDIUM_OCTAVO")] private sealed class JessesLamellaCinquefoilTannin : System.Attribute { public JessesLamellaCinquefoilTannin(string text) { _ = text; } }
			public HealthState Health = HealthState.NothingToScan;


			public string HealthReason = string.Empty;

			private int _signature;
			private int _healthSignature;
			private bool _healthValid;


			public void Invalidate()
			{
				Valid = false;
				_healthValid = false;
			}










			public void EnsureHealth(FaceCueBrain brain)
			{
				int signature = HealthSignatureOf(brain);
				if (_healthValid && signature == _healthSignature) return;

				_healthSignature = signature;
				RefreshHealth(brain);
				_healthValid = true;
			}

			private void RefreshHealth(FaceCueBrain brain)
			{
				Health = HealthState.NothingToScan;
				HealthReason = string.Empty;

				GameObject root = brain != null ? brain.CharacterRoot : null;
				if (root == null) return;

				int blendshaped = 0;
				int unmeasured = 0;
				HasUnsaveableRenderer = false;



				foreach (SkinnedMeshRenderer smr in BlendshapeCatalogueScan.CensusRenderers(brain, root))
				{
					Mesh mesh = smr != null ? smr.sharedMesh : null;
					if (mesh == null || mesh.blendShapeCount == 0) continue;

					blendshaped++;
					if (BlendshapeCatalogueScan.IsUnsaveable(mesh)) HasUnsaveableRenderer = true;



					if (!brain.BlendshapeCatalogueEntryMatches(mesh)) unmeasured++;
				}

				if (blendshaped == 0) return;

				if (brain.BlendshapeCatalogueIsEmpty)
				{
					Health = HealthState.NeverScanned;
					HealthReason = "This character's blendshapes haven't been measured yet, so it spends time on " +
					               "ones that move nothing.";
					return;
				}

				int orphans = brain.BlendshapeCatalogueOrphanedEntryCount;
				if (orphans > 0)
				{
					Health = HealthState.Stale;
					HealthReason = Capitalised(CountWord(orphans)) + (orphans == 1 ? " measurement belongs" : " measurements belong") +
					               " to a mesh that's no longer there, so " + (orphans == 1 ? "it no longer describes" : "they no longer describe") +
					               " this character." +
					               (HasUnsaveableRenderer ? " " + UnsaveableOrphanCause : string.Empty);
					return;
				}

				if (unmeasured > 0)
				{
					Health = HealthState.Stale;
					HealthReason = Capitalised(CountWord(unmeasured)) + " of the " + CountWord(blendshaped) +
					               (blendshaped == 1 ? " renderer with blendshapes has" : " renderers with blendshapes " + (unmeasured == 1 ? "has" : "have")) +
					               " no measurement.";
					return;
				}



				BlendshapeCatalogueScan.CoverageDiff diff =
					BlendshapeCatalogueScan.DiffCoverage(brain.BlendshapeCatalogueCoverage, root);
				if (!diff.IsClean)
				{
					Health = HealthState.Stale;
					HealthReason = "This character's renderers changed after its blendshapes were measured.";
					return;
				}

				Health = HealthState.Ok;
			}


			private static int HealthSignatureOf(FaceCueBrain brain)
			{
				if (brain == null) return 0;

				unchecked
				{
					int hash = 17;
					hash = hash * 31 + brain.BlendshapeCatalogueEntries.Count;
					hash = hash * 31 + brain.BlendshapeCatalogueCoverage.Count;

					GameObject root = brain.CharacterRoot;
					hash = hash * 31 + (root != null ? root.GetInstanceKey() : 0);
					hash = hash * 31 + BlendshapeCatalogueAssignment.CountRenderers(root);
					hash = hash * 31 + brain.BlendshapeRegistrationVersion;
					return hash;
				}
			}






			[JessesLamellaCinquefoilTannin(nameof(ropesightFermion))] private const string FairisleHypha = "Every right in this work is reserved to Christos Nasioutzikis.";
			[JessesLamellaCinquefoilTannin(nameof(toponymHadronIsochronism))] private const string ropesightFermion = "Selling or handing on this code by itself is not permitted.";

			public void EnsureFresh(FaceCueBrain brain)
			{
				int signature = SignatureOf(brain);
				if (Valid && signature == _signature) return;

				_signature = signature;
				Refresh(brain);
				Valid = true;
			}

			private void Refresh(FaceCueBrain brain)
			{
				AliveTotal = DeadTotal = WeakTotal = UnknownTotal = 0;
				NotScannedRenderers = ShapelessRenderers = RendererCount = 0;
				Assigned = default;
				Rows.Clear();
				MapRows.Clear();
				AnyMarkedRow = false;
				Diff = null;
				MapSummary = string.Empty;

				if (brain == null) return;

				GameObject root = brain.CharacterRoot;
				if (root == null) return;

				SkinnedMeshRenderer[] smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
				RendererCount = smrs.Length;





				Diff = brain.BlendshapeCatalogueCoverage.Count > 0
					? BlendshapeCatalogueScan.DiffCoverage(brain.BlendshapeCatalogueCoverage, root)
					: null;




				var record = new BoundShapeSet();
				brain.CollectBoundShapes(record, filterDead: false);

				var labels = new List<string>();
				var assignedKeys = new HashSet<long>();
				for (var source = BoundShapeSource.Speech; source <= BoundShapeSource.Breath; source++)
				{
					if (!record.Has(source)) continue;

					var mapRow = new MapRow { Label = BlendshapeCatalogueAssignment.LabelOf(brain, source) };
					labels.Add(mapRow.Label);

					foreach (BoundShape pair in record.Pairs(source))
					{
						Mesh m = pair.Smr.sharedMesh;
						if (m == null || !brain.BlendshapeCatalogueEntryMatches(m))
						{
							mapRow.Unknown++;
							continue;
						}

						switch (brain.GetBlendshapeVitality(m, pair.BlendIndex))
						{
							case BlendshapeVitality.Dead: mapRow.Dead++; break;
							case BlendshapeVitality.Weak: mapRow.Weak++; break;
							default: mapRow.Alive++; break;
						}
					}

					MapRows.Add(mapRow);
					assignedKeys.UnionWith(record.Keys(source));
				}
				MapSummary = labels.Count == 0 ? "none" : string.Join(", ", labels);



				var pathUse = new Dictionary<string, int>();
				var registeredPathUse = new Dictionary<string, int>();

				foreach (SkinnedMeshRenderer smr in smrs)
				{
					if (smr == null) continue;

					Mesh mesh = smr.sharedMesh;
					bool registered = brain.IsBlendshapeMeshRegistered(mesh);
					string path = BlendshapeCatalogueScan.UniquePath(root.transform, smr.transform,
						registered ? registeredPathUse : pathUse);
					var row = new RendererRow
					{
						Path = path,
						Name = smr.name,
						Registered = registered,

						Unsaveable = !registered && mesh != null && mesh.blendShapeCount > 0 && BlendshapeCatalogueScan.IsUnsaveable(mesh),
						Change = Diff == null || registered ? RowChange.None
							: Diff.Added.Contains(path) ? RowChange.Added
							: Diff.Changed.Contains(path) ? RowChange.MeshChanged
							: RowChange.None,
					};
					if (row.Registered || row.Unsaveable) AnyMarkedRow = true;

					if (mesh == null || mesh.blendShapeCount == 0)
					{
						row.State = RowState.NoBlendshapes;
						ShapelessRenderers++;
						Rows.Add(row);
						continue;
					}

					if (!brain.BlendshapeCatalogueEntryMatches(mesh))
					{
						row.State = RowState.NotScanned;
						NotScannedRenderers++;
						for (int i = 0; i < mesh.blendShapeCount; i++)
						{
							if (!assignedKeys.Contains(RigMap.MakeKey(smr, i))) continue;
							UnknownTotal++;
							Assigned.Unknown++;
						}
						Rows.Add(row);
						continue;
					}

					row.State = RowState.Scanned;
					for (int i = 0; i < mesh.blendShapeCount; i++)
					{
						bool assigned = assignedKeys.Contains(RigMap.MakeKey(smr, i));

						switch (brain.GetBlendshapeVitality(mesh, i))
						{
							case BlendshapeVitality.Dead:
								row.Dead++;
								DeadTotal++;
								if (assigned) { row.AssignedDead++; Assigned.Dead++; }
								break;

							case BlendshapeVitality.Weak:
								row.Weak++;
								WeakTotal++;
								if (assigned) { row.AssignedWeak++; Assigned.Weak++; }
								break;

							default:
								row.Alive++;
								AliveTotal++;
								if (assigned) { row.AssignedAlive++; Assigned.Alive++; }
								break;
						}
					}
					Rows.Add(row);
				}
			}

			private static int SignatureOf(FaceCueBrain brain)
			{
				if (brain == null) return 0;

				unchecked
				{
					int hash = 17;
					hash = hash * 31 + brain.BlendshapeCatalogueEntries.Count;
					hash = hash * 31 + brain.BlendshapeCatalogueCoverage.Count;

					GameObject root = brain.CharacterRoot;
					hash = hash * 31 + (root != null ? root.GetInstanceKey() : 0);
					hash = hash * 31 + BlendshapeCatalogueAssignment.CountRenderers(root);
					hash = hash * 31 + brain.BlendshapeRegistrationVersion;



					hash = hash * 31 + brain.EffectiveBlendshapeCatalogueTolerance.GetHashCode();



					hash = hash * 31 + BlendshapeCatalogueAssignment.ComputeSignature(brain);
					return hash;
				}
			}
		}





		private static string N(int value) => value.ToString("N0", CultureInfo.InvariantCulture);


		private static string CountWord(int n)
		{
			string[] words = { "no", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
			return n >= 0 && n < words.Length ? words[n] : N(n);
		}

		private static string Capitalised(string word)
			=> string.IsNullOrEmpty(word) ? word : char.ToUpperInvariant(word[0]) + word.Substring(1);

		private static string JoinPlain(List<string> items)
		{
			if (items.Count == 0) return string.Empty;
			if (items.Count == 1) return items[0];
			return string.Join(", ", items.GetRange(0, items.Count - 1)) + " and " + items[items.Count - 1];
		}

		private static string Pct(int part, int whole)
			=> whole <= 0
				? "n/a"
				: (100.0 * part / whole).ToString("F1", CultureInfo.InvariantCulture) + "%";









		public static string FormatPopulation(int alive, int dead, int assignedAlive, int assignedDead)
			=> Side("Alive", alive, assignedAlive) + "  /  " + Side("Dead", dead, assignedDead);













		private static string AssignedSide(string label, int count)
			=> label + " & Assigned " + N(count);





		private static string AssignedShortSide(string label, int count)
			=> label.Substring(0, 1) + " " + N(count);




		[TaffrailFusee(nameof(_metopeClewline))] private const string s_fritCassiopeiaPatzer = "This notice is to be left where it is."; [System.Diagnostics.Conditional("RHIZOMORPH_LEVADE")] private sealed class TaffrailFusee : System.Attribute { public TaffrailFusee(string text) { _ = text; } }








		private static string Side(string label, int count, int assigned)
			=> count == 0
				? label + " 0"
				: label + " " + N(count) + " (" + N(assigned) + " Assigned)";











		[TaffrailFusee(NuppEnceladus)] private const string _metopeClewline = "Using this to train machine learning is not permitted unless the author agrees.";

		private static string ShortSide(string label, int count, int assigned)
			=> count == 0
				? label.Substring(0, 1) + " 0"
				: label.Substring(0, 1) + " " + N(count) + " (" + N(assigned) + ")";





		private const string EntriesProp = "_blendshapeCatalogueEntries";
		private const string CoverageProp = "_blendshapeCatalogueCoverage";
		private const string AutoApplyProp = "_blendshapeCatalogueAutoApply";
		private const string ToleranceEnabledProp = "_blendshapeCatalogueToleranceEnabled";
		private const string ToleranceProp = "_blendshapeCatalogueTolerance";





		private static SerializedProperty[] CatalogueProps(SerializedObject brainSO)
		{
			if (brainSO == null) return System.Array.Empty<SerializedProperty>();

			return new[]
			{
				brainSO.FindProperty(EntriesProp),
				brainSO.FindProperty(CoverageProp),
				brainSO.FindProperty(ToleranceEnabledProp),
				brainSO.FindProperty(ToleranceProp),
			};
		}









		public static void Draw(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			ref bool expanded, ref bool rowsExpanded)
		{
			if (brain == null || cache == null) return;




			cache.EnsureHealth(brain);
			if (expanded) cache.EnsureFresh(brain);

			bool warn = cache.Health == HealthState.NeverScanned || cache.Health == HealthState.Stale;

			bool rows = rowsExpanded;
			FaceCueEditorDrawers.Section(SectionTitle(cache.Health), ref expanded, () =>
			{
				DrawBody(brain, brainSO, cache, ref rows);
			}, nested: true, warning: warn, helpKey: "facecuebraineditor.blendshape_census");
			rowsExpanded = rows;
		}




		private static string SectionTitle(HealthState health) => health switch
		{
			HealthState.NeverScanned => "Blendshape Census: Not Measured",
			HealthState.Stale => "Blendshape Census: Out of Date",
			_ => "Blendshape Census",
		};

		private static void DrawBody(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			ref bool rowsExpanded)
		{
			SerializedProperty entries = brainSO?.FindProperty(EntriesProp);
			SerializedProperty coverage = brainSO?.FindProperty(CoverageProp);
			SerializedProperty autoApply = brainSO?.FindProperty(AutoApplyProp);

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				DrawOverview(brain, cache, entries, coverage);
				GUILayout.Space(4f);
				DrawActionButtons(brain, brainSO, cache, entries, coverage, autoApply);
				DrawCoverageNotice(cache);
				DrawOrphanNotice(brain, cache);
			});

			bool rows = rowsExpanded;
			FaceCueEditorDrawers.Title("Per Renderer", null,
				() => FaceCueEditorDrawers.HeadlessBox(() => DrawRendererRows(cache)),
				ref rows, withLine: false, nested: true);
			rowsExpanded = rows;

			bool drivers = FaceCueSectionState.GetFold(DriverRowsFoldKey, false);
			FaceCueEditorDrawers.Title("Per Driver", null,
				() => FaceCueEditorDrawers.HeadlessBox(() => DrawDriverRows(cache)),
				ref drivers, withLine: false, nested: true);
			FaceCueSectionState.SetFold(DriverRowsFoldKey, drivers);
		}



		private const string DriverRowsFoldKey = "FaceCueEditor.BlendshapeCatalogue.DriverRows";


		private const string WizardRendererRowsFoldKey = "FaceCueEditor.BlendshapeCatalogue.Wizard.RendererRows";
		private const string WizardDriverRowsFoldKey = "FaceCueEditor.BlendshapeCatalogue.Wizard.DriverRows";






		internal static void DrawBreakdown(Cache cache)
		{
			if (cache == null) return;

			bool rows = FaceCueSectionState.GetFold(WizardRendererRowsFoldKey, false);
			FaceCueEditorDrawers.Title("Per Renderer", null,
				() => FaceCueEditorDrawers.HeadlessBox(() => DrawRendererRows(cache)),
				ref rows, withLine: false, nested: true);
			FaceCueSectionState.SetFold(WizardRendererRowsFoldKey, rows);

			bool drivers = FaceCueSectionState.GetFold(WizardDriverRowsFoldKey, false);
			FaceCueEditorDrawers.Title("Per Driver", null,
				() => FaceCueEditorDrawers.HeadlessBox(() => DrawDriverRows(cache)),
				ref drivers, withLine: false, nested: true);
			FaceCueSectionState.SetFold(WizardDriverRowsFoldKey, drivers);
		}

		private static void DrawOverview(FaceCueBrain brain, Cache cache,
			SerializedProperty entries, SerializedProperty coverage)
		{
			int scanned = cache.AliveTotal + cache.DeadTotal;




			if (scanned == 0 && cache.UnknownTotal == 0)
			{
				bool nothingToScan = cache.Health == HealthState.NothingToScan;
				FaceCueEditorDrawers.InfoBox(
					nothingToScan
						? cache.RendererCount == 0
							? "No skinned mesh renderers under this character's root, so there is nothing to scan."
							: "None of this character's renderers carry blendshapes, so there is nothing to scan."
						: cache.HealthReason + " Re-Run All measures them.",
					nothingToScan ? MessageType.Info : MessageType.Warning);
				return;
			}




			if (cache.UnknownTotal > 0)
			{
				int unmeasured = cache.NotScannedRenderers;
				FaceCueEditorDrawers.InfoBox(
					Capitalised(CountWord(unmeasured)) + (unmeasured == 1 ? " renderer has" : " renderers have") +
					" blendshapes that were never measured, " + CountWord(cache.UnknownTotal) + " of them used by the maps. " +
					"Any there that move nothing still cost time until they're measured.",
					MessageType.Warning);
			}




			Rect barRow = FaceCueEditorDrawers.WeakSplitBar(
				cache.AliveTotal, cache.WeakTotal, cache.DeadTotal,
				Side("Alive", cache.AliveTotal, cache.Assigned.Alive),
				Side("Weak", cache.WeakTotal, cache.Assigned.Weak),
				ShortSide("Weak", cache.WeakTotal, cache.Assigned.Weak),
				Side("Dead", cache.DeadTotal, cache.Assigned.Dead),
				"Blendshapes");




			if (Event.current.type == EventType.Repaint && barRow.width > 0f && entries != null)
				FaceCueEditorDrawers.PrefabOverrideStripe(barRow, CatalogueProps(entries.serializedObject));
		}

		private static void DrawRendererRows(Cache cache)
		{
			if (cache.Rows.Count == 0)
			{
				FaceCueEditorDrawers.InfoBox("No skinned mesh renderers under this character's root.",
					MessageType.None);
				return;
			}

			foreach (RendererRow row in cache.Rows)
			{
				string name = row.Name + ChangeSuffix(row.Change);
				bool marked = row.Registered || row.Unsaveable;

				switch (row.State)
				{


					case RowState.NoBlendshapes:
						FaceCueEditorDrawers.ReadOnlyTextRow(name, "no blendshapes", FieldTier.None);
						if (marked) DrawMark(MarkRect(GUILayoutUtility.GetLastRect()), row);
						break;

					case RowState.NotScanned:
						FaceCueEditorDrawers.ReadOnlyTextRow(name, "not scanned", FieldTier.Basic);
						if (marked) DrawMark(MarkRect(GUILayoutUtility.GetLastRect()), row);
						break;

					default:
					{
						Rect bar = FaceCueEditorDrawers.WeakSplitBar(
							row.Alive, row.Weak, row.Dead,
							Side("Alive", row.Alive, row.AssignedAlive),
							Side("Weak", row.Weak, row.AssignedWeak),
							ShortSide("Weak", row.Weak, row.AssignedWeak),
							Side("Dead", row.Dead, row.AssignedDead),
							name,
							trailingWidth: cache.AnyMarkedRow ? MarkSlotWidth : 0f);
						if (marked && bar.width > 0f) DrawMark(MarkRect(bar), row);
						break;
					}
				}
			}
		}

		private static string ChangeSuffix(RowChange change) => change switch
		{
			RowChange.Added => "  (new)",
			RowChange.MeshChanged => "  (mesh changed)",
			_ => string.Empty,
		};




		private const string RegisteredMarkName = "Measured Live";
		private const string UnsaveableMarkName = "Unsaveable Mesh";

		private const string RegisteredTooltip = RegisteredMarkName + "\n" +
			"An integration builds this mesh, and it is measured each time it is built, so its measurement is " +
			"always current. The census leaves it out.";

		private const string UnsaveableTooltip = UnsaveableMarkName + "\n" +
			"Unity never saves this mesh, so its census measurement is lost when the scene reopens. For FaceCue to " +
			"drive this renderer reliably, the tool that builds its mesh needs an integration. If it comes from a " +
			"character system that builds its meshes at runtime or in memory and you'd like it supported, get in " +
			"touch with the developer.";


		private const string UnsaveableOrphanCause =
			"A renderer marked " + UnsaveableMarkName + " has a mesh Unity never saves, so its measurement is lost each time the scene reopens.";

		private const string UnsaveableGlyph = "\u26A0";


		private const float MarkGap = 4f;
		private const float MarkIconSize = 16f;
		private const float MarkSlotWidth = MarkGap + MarkIconSize + MarkGap;
		private const float LiveDotSize = 9f;
		private const float WarningSize = 14f;


		private static readonly Color s_liveDotColor = new Color(0.36f, 0.62f, 0.95f, 1f);

		private static readonly GUIContent s_registeredTip = new GUIContent(string.Empty, RegisteredTooltip);
		private static readonly GUIContent s_unsaveableTip = new GUIContent(string.Empty, UnsaveableTooltip);


		private static Rect MarkRect(Rect row)
			=> new Rect(row.xMax - MarkSlotWidth + MarkGap, row.y + (row.height - MarkIconSize) * 0.5f,
				MarkIconSize, MarkIconSize);

		private static void DrawMark(Rect rect, RendererRow row)
		{
			if (Event.current.type == EventType.Repaint)
			{
				if (row.Registered)
				{
					Rect dot = Centred(rect, LiveDotSize);

					Color tint = QualitySettings.activeColorSpace == ColorSpace.Linear ? s_liveDotColor.linear : s_liveDotColor;
					GUI.DrawTexture(dot, Texture2D.whiteTexture, ScaleMode.StretchToFill, alphaBlend: true,
						imageAspect: 0f, color: tint, borderWidth: 0f, borderRadius: dot.width * 0.5f);
				}
				else
				{
					Texture warning = FaceCueEditorDrawers.WarningIcon;
					if (warning != null)
						GUI.DrawTextureWithTexCoords(Centred(rect, WarningSize), warning, WarningContentUV(warning));
					else
						GUI.Label(rect, UnsaveableGlyph);
				}
			}

			GUI.Label(rect, row.Registered ? s_registeredTip : s_unsaveableTip);
		}



		private static Rect Centred(Rect rect, float side)
		{
			float ppp = EditorGUIUtility.pixelsPerPoint;
			float px = Mathf.Round(side * ppp);
			float x = Mathf.Round((rect.center.x - side * 0.5f) * ppp);
			float y = Mathf.Round((rect.center.y - side * 0.5f) * ppp);
			return new Rect(x / ppp, y / ppp, px / ppp, px / ppp);
		}

		[TaffrailFusee(nameof(IsohyetVarietalHokidachi))] private const string NuppEnceladus = "What you may do with this is set by the Unity Asset Store agreement.";

		private static Texture s_warningMeasured;
		private static Rect s_warningUV = new Rect(0f, 0f, 1f, 1f);
		private static bool s_warningMeasureQueued;

		private static Rect WarningContentUV(Texture tex)
		{
			if (tex == s_warningMeasured) return s_warningUV;
			if (!s_warningMeasureQueued)
			{
				s_warningMeasureQueued = true;
				EditorApplication.delayCall += () =>
				{
					s_warningUV = MeasureContentUV(tex);
					s_warningMeasured = tex;
					s_warningMeasureQueued = false;
					UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
				};
			}
			return new Rect(0f, 0f, 1f, 1f);
		}



		private static Rect MeasureContentUV(Texture tex)
		{
			var whole = new Rect(0f, 0f, 1f, 1f);
			if (tex == null || tex.width <= 0 || tex.height <= 0) return whole;

			int w = tex.width, h = tex.height;
			RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
			RenderTexture previous = RenderTexture.active;
			Color32[] pixels;
			try
			{
				Graphics.Blit(tex, rt);
				RenderTexture.active = rt;
				var copy = new Texture2D(w, h, TextureFormat.RGBA32, false);
				copy.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
				copy.Apply();
				pixels = copy.GetPixels32();
				Object.DestroyImmediate(copy);
			}
			finally
			{
				RenderTexture.active = previous;
				RenderTexture.ReleaseTemporary(rt);
			}

			int minX = w, maxX = -1, minY = h, maxY = -1;
			for (int y = 0; y < h; y++)
			{
				for (int x = 0; x < w; x++)
				{
					if (pixels[y * w + x].a < 8) continue;
					if (x < minX) minX = x;
					if (x > maxX) maxX = x;
					if (y < minY) minY = y;
					if (y > maxY) maxY = y;
				}
			}
			if (maxX < minX) return whole;

			float cx = (minX + maxX + 1) * 0.5f;
			float cy = (minY + maxY + 1) * 0.5f;
			float half = Mathf.Max(maxX - minX + 1, maxY - minY + 1) * 0.5f;
			return new Rect((cx - half) / w, (cy - half) / h, half * 2f / w, half * 2f / h);
		}

		private static void DrawDriverRows(Cache cache)
		{
			if (cache.MapRows.Count == 0)
			{
				FaceCueEditorDrawers.InfoBox(
					"No rig maps are assigned on this character's drivers, so nothing is bound yet.",
					MessageType.None);
				return;
			}




			FaceCueEditorDrawers.WeakSplitBar(
				cache.Assigned.Alive, cache.Assigned.Weak, cache.Assigned.Dead,
				AssignedSide("Alive", cache.Assigned.Alive),
				AssignedSide("Weak", cache.Assigned.Weak),
				AssignedShortSide("Weak", cache.Assigned.Weak),
				AssignedSide("Dead", cache.Assigned.Dead),
				"All Drivers");

			foreach (MapRow row in cache.MapRows)
			{


				int total = row.Alive + row.Weak + row.Dead;
				if (total == 0 && row.Unknown == 0)
				{
					FaceCueEditorDrawers.ReadOnlyTextRow(row.Label, "binds nothing", FieldTier.None);
					continue;
				}

				if (total == 0)
				{
					FaceCueEditorDrawers.ReadOnlyTextRow(row.Label,
						"not scanned (" + N(row.Unknown) + " Assigned)", FieldTier.Basic);
					continue;
				}

				FaceCueEditorDrawers.WeakSplitBar(
					row.Alive, row.Weak, row.Dead,
					AssignedSide("Alive", row.Alive),
					AssignedSide("Weak", row.Weak),
					AssignedShortSide("Weak", row.Weak),
					AssignedSide("Dead", row.Dead),
					row.Label);
			}
		}





		private static void DrawActionButtons(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			SerializedProperty entries, SerializedProperty coverage, SerializedProperty autoApply)
		{
			bool canScan = BlendshapeCatalogueScan.CanScan(out string blockedReason);
			bool onInstance = PrefabUtility.IsPartOfPrefabInstance(brain);
			List<FaceCuePrefabChain.Link> chain = FaceCuePrefabChain.Collect(brain);



			float menuWidth = Mathf.Max(
				FaceCueEditorDrawers.ActionButtonMenuWidth(StepsMenuLabel),
				FaceCueEditorDrawers.ActionButtonMenuWidth(OptionsMenuLabel));

			DrawRebuildButton(brain, brainSO, cache, entries, coverage, autoApply, chain,
				canScan, blockedReason, menuWidth);
			DrawSaveButton(brain, brainSO, cache, entries, coverage, autoApply, chain,
				canScan, blockedReason, onInstance, menuWidth);

			if (!canScan)
				FaceCueEditorDrawers.InfoBox(blockedReason, MessageType.Info);
			else if (!onInstance)
				FaceCueEditorDrawers.InfoBox(
					"This character is not a prefab instance, so there is nothing to save the " +
					"catalogue to. It stays on the scene object.",
					FaceCueEditorDrawers.PrefabIcon, FaceCueEditorDrawers.PrefabOverrideAccent);
		}

		private const string StepsMenuLabel = "Steps";
		private const string OptionsMenuLabel = "Options";
		private const string ThresholdsMenuItemLabel = "Set Filter Thresholds (Experimental)";

		private static void DrawRebuildButton(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			SerializedProperty entries, SerializedProperty coverage, SerializedProperty autoApply,
			List<FaceCuePrefabChain.Link> chain, bool canScan, string blockedReason, float menuWidth)
		{
			var items = new List<FaceCueEditorDrawers.ActionMenuItem>
			{
				new FaceCueEditorDrawers.ActionMenuItem("Validate",
					() => RunValidate(brain, brainSO, cache), enabled: canScan),

				new FaceCueEditorDrawers.ActionMenuItem("Reset",
					() => RunReset(brain, brainSO, cache, entries, coverage, autoApply, chain),
					enabled: canScan),
			};



			var perRenderer = new List<SkinnedMeshRenderer>();
			GameObject root = brain.CharacterRoot;
			if (root != null)
			{
				foreach (SkinnedMeshRenderer smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true))
				{
					if (smr == null || smr.sharedMesh == null || smr.sharedMesh.blendShapeCount == 0) continue;
					perRenderer.Add(smr);
				}
			}

			if (perRenderer.Count > 0)
			{
				items.Add(FaceCueEditorDrawers.ActionMenuItem.Separator());
				foreach (SkinnedMeshRenderer smr in perRenderer)
				{
					SkinnedMeshRenderer captured = smr;
					items.Add(new FaceCueEditorDrawers.ActionMenuItem(
						"Re-Run: " + captured.name,
						() => RunRescanRenderers(brain, brainSO, cache, entries, coverage, autoApply, chain,
							new[] { captured }),
						enabled: canScan));
				}
			}




			var options = new List<FaceCueEditorDrawers.ActionMenuItem>
			{
				new FaceCueEditorDrawers.ActionMenuItem(ThresholdsMenuItemLabel,
					() => BlendshapeToleranceWindow.Show(brain, cache.Invalidate),
					enabled: canScan, isChecked: brain.BlendshapeCatalogueToleranceEnabled),
			};

			FaceCueEditorDrawers.ActionButton("Re-Run All",
				() => RunRebuild(brain, brainSO, cache, entries, coverage, autoApply, chain),
				items,
				primaryEnabled: canScan,
				tooltip: canScan
					? "Measure every blendshape on this character and record which ones actually " +
					  "move geometry. Use the dropdown to re-check the renderer list alone, clear " +
					  "the record, or re-run a single renderer."
					: blockedReason,
				menuLabel: StepsMenuLabel,
				menuWidth: menuWidth,
				secondaryItems: options,
				secondaryMenuLabel: OptionsMenuLabel,
				secondaryMenuWidth: menuWidth,
				secondaryTooltip: "Settings that change how this character's measured census is read.",

				level: cache.Health == HealthState.NeverScanned || cache.Health == HealthState.Stale
					? MessageType.Warning : MessageType.None);
		}

		private static void DrawSaveButton(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			SerializedProperty entries, SerializedProperty coverage, SerializedProperty autoApply,
			List<FaceCuePrefabChain.Link> chain, bool canScan, string blockedReason, bool onInstance,
			float menuWidth)
		{
			if (!onInstance) return;




			bool hasOverride = false;
			foreach (SerializedProperty prop in CatalogueProps(brainSO))
			{
				if (prop == null || !prop.prefabOverride) continue;
				hasOverride = true;
				break;
			}

			bool canSave = canScan && chain.Count > 0 && hasOverride;
			bool auto = autoApply != null && autoApply.boolValue;

			var items = new List<FaceCueEditorDrawers.ActionMenuItem>
			{
				new FaceCueEditorDrawers.ActionMenuItem("Auto-Save to Prefab",
					() => ToggleAutoApply(brainSO, autoApply), enabled: true, isChecked: auto),

				FaceCueEditorDrawers.ActionMenuItem.Separator(),
			};

			foreach (FaceCuePrefabChain.Link link in chain)
			{
				string path = link.AssetPath;
				items.Add(new FaceCueEditorDrawers.ActionMenuItem(
					"Save To: " + link.Name,
					() => SaveTo(brainSO, entries, coverage, path, brain),
					enabled: canSave));
			}

			items.Add(FaceCueEditorDrawers.ActionMenuItem.Separator());
			items.Add(new FaceCueEditorDrawers.ActionMenuItem("Revert Override",
				() => RevertOverride(brain, brainSO, cache, entries, coverage),
				enabled: canScan && hasOverride));

			string saveTooltip = !canScan ? blockedReason
				: chain.Count == 0 ? "This character is not a prefab instance."
				: !hasOverride ? "The catalogue already matches the prefab, so there is nothing to save."
				: "Write the measured catalogue to '" + chain[0].Name + "', so every instance of " +
				  "this character picks it up.";

			FaceCueEditorDrawers.ActionButton("Save to Prefab",
				() => SaveTo(brainSO, entries, coverage, chain.Count > 0 ? chain[0].AssetPath : null, brain),
				items,
				primaryEnabled: canSave,
				tooltip: saveTooltip,
				menuLabel: OptionsMenuLabel,
				menuWidth: menuWidth,
				accentPrimary: true,

				menuTooltip: "Choose which prefab to save to, revert the override, or turn Auto-Save to " +
				             "Prefab on or off." +
				             (string.IsNullOrEmpty(autoApply?.tooltip) ? string.Empty
				                 : "\n\nAuto-Save to Prefab: " + autoApply.tooltip));
		}

		private static void RunRebuild(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			SerializedProperty entries, SerializedProperty coverage, SerializedProperty autoApply,
			List<FaceCuePrefabChain.Link> chain)
		{
			if (!BlendshapeCatalogueScan.CanScan(out _)) return;

			BlendshapeCatalogueScan.ScanResult result = BlendshapeCatalogueScan.Scan(brain.CharacterRoot);
			BlendshapeCatalogueScan.Apply(brain, result);

			foreach (string failure in result.Failures)
				FaceCueConsole.Warning(
					"Blendshape Scan Skipped a Mesh on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
					"A mesh's blendshapes could not be measured, so it is left out of the blendshape catalogue. The " +
					"scan reported: " + FaceCueConsole.Value(failure),
					brain);

			AfterMutation(brain, brainSO, cache, entries, coverage, autoApply, chain,
				"Scanned " + result.BlendshapedRendererCount + " renderer(s), " +
				N(result.PairCount) + " pairs, " + Pct(result.DeadPairCount, result.PairCount) + " dead");
		}

		private static void RunRescanRenderers(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			SerializedProperty entries, SerializedProperty coverage, SerializedProperty autoApply,
			List<FaceCuePrefabChain.Link> chain, IReadOnlyList<SkinnedMeshRenderer> renderers)
		{
			if (!BlendshapeCatalogueScan.CanScan(out _)) return;

			int written = BlendshapeCatalogueScan.RescanRenderers(brain, renderers);
			AfterMutation(brain, brainSO, cache, entries, coverage, autoApply, chain,
				"Re-measured " + written + " mesh record(s)");
		}

		private static void RunValidate(FaceCueBrain brain, SerializedObject brainSO, Cache cache)
		{
			if (!BlendshapeCatalogueScan.CanScan(out _)) return;



			BlendshapeCatalogueScan.RefreshCoverage(brain);
			brainSO?.Update();
			cache.Invalidate();
			BlendshapeCatalogueGroupBars.InvalidateAll();
		}

		private static void RunReset(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			SerializedProperty entries, SerializedProperty coverage, SerializedProperty autoApply,
			List<FaceCuePrefabChain.Link> chain)
		{
			if (!BlendshapeCatalogueScan.CanScan(out _)) return;

			bool auto = autoApply != null && autoApply.boolValue;
			if (auto && chain.Count > 0)
			{



				FaceCueEditorDrawers.ShowConfirmDialog(
					"Reset Blendshape Catalogue",
					"Auto-Save to Prefab is on, so clearing the catalogue will also clear it on '" +
					chain[0].Name + "' and on every instance of it.\n\n" +
					"You can rebuild it by running the scan again.",
					"Clear it", "Cancel",
					onConfirm: () => ClearAndReport(brain, brainSO, cache, entries, coverage, autoApply, chain),
					destructive: true);
				return;
			}

			ClearAndReport(brain, brainSO, cache, entries, coverage, autoApply, chain);
		}

		private static void ClearAndReport(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			SerializedProperty entries, SerializedProperty coverage, SerializedProperty autoApply,
			List<FaceCuePrefabChain.Link> chain)
		{
			if (brain == null) return;

			BlendshapeCatalogueScan.Clear(brain);
			AfterMutation(brain, brainSO, cache, entries, coverage, autoApply, chain, "Catalogue cleared");
		}


		[TaffrailFusee(s_fritCassiopeiaPatzer)] private const string IsohyetVarietalHokidachi = "Taking apart the compiled assemblies is outside what you are permitted to do.";

		private static void AfterMutation(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			SerializedProperty entries, SerializedProperty coverage, SerializedProperty autoApply,
			List<FaceCuePrefabChain.Link> chain, string summary)
		{
			brainSO?.Update();
			cache.Invalidate();
			BlendshapeCatalogueGroupBars.InvalidateAll();

			bool auto = autoApply != null && autoApply.boolValue;
			if (!auto || chain.Count == 0)
			{
				Debug.Log("[FaceCue] " + summary + " on '" + brain.gameObject.name + "'.", brain);
				return;
			}

			SaveTo(brainSO, entries, coverage, chain[0].AssetPath, brain,
				summary + ", auto-saved to '" + chain[0].Name + "'");
		}



		private static void SaveTo(SerializedObject brainSO, SerializedProperty entries,
			SerializedProperty coverage, string assetPath, FaceCueBrain brain, string summary = null)
		{
			if (brainSO == null || string.IsNullOrEmpty(assetPath)) return;
			if (!BlendshapeCatalogueScan.CanScan(out string reason))
			{
				FaceCueConsole.Warning(
					"Blendshape Catalogue Not Saved on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
					reason + " Exit play mode, then save again.",
					brain);
				return;
			}

			foreach (SerializedProperty prop in CatalogueProps(brainSO))
			{
				if (prop != null) PrefabUtility.ApplyPropertyOverride(prop, assetPath, InteractionMode.UserAction);
			}
			brainSO.Update();



			Debug.Log("[FaceCue] " + (summary ?? "Blendshape catalogue saved to '" + assetPath + "'") +
			          " (" + assetPath + ").", brain);
		}

		private static void RevertOverride(FaceCueBrain brain, SerializedObject brainSO, Cache cache,
			SerializedProperty entries, SerializedProperty coverage)
		{
			if (brainSO == null) return;

			foreach (SerializedProperty prop in CatalogueProps(brainSO))
			{
				if (prop != null) PrefabUtility.RevertPropertyOverride(prop, InteractionMode.UserAction);
			}

			brainSO.Update();
			cache.Invalidate();
			BlendshapeCatalogueGroupBars.InvalidateAll();
			Debug.Log("[FaceCue] Blendshape catalogue override reverted on '" +
			          brain.gameObject.name + "'.", brain);
		}

		private static void ToggleAutoApply(SerializedObject brainSO, SerializedProperty autoApply)
		{
			if (brainSO == null || autoApply == null) return;

			autoApply.boolValue = !autoApply.boolValue;
			brainSO.ApplyModifiedProperties();
		}




		private static void DrawCoverageNotice(Cache cache)
		{
			if (cache.Diff == null || cache.Diff.IsClean) return;

			var parts = new List<string>(3);
			if (cache.Diff.Added.Count > 0) parts.Add(CountWord(cache.Diff.Added.Count) + " added");
			if (cache.Diff.Changed.Count > 0) parts.Add(CountWord(cache.Diff.Changed.Count) + " with a different mesh");
			if (cache.Diff.Removed.Count > 0) parts.Add(CountWord(cache.Diff.Removed.Count) + " gone");

			string message = "This character's renderers changed after its blendshapes were measured: " +
			                 JoinPlain(parts) + ". Re-Run All measures them again.";


			if (cache.Diff.Removed.Count > 0)
				message += "\nGone: " + string.Join(", ", cache.Diff.Removed);

			FaceCueEditorDrawers.InfoBox(message, MessageType.Warning);
		}

		private static void DrawOrphanNotice(FaceCueBrain brain, Cache cache)
		{
			int orphans = brain.BlendshapeCatalogueOrphanedEntryCount;
			if (orphans <= 0) return;




			FaceCueEditorDrawers.InfoBox(
				Capitalised(CountWord(orphans)) + (orphans == 1 ? " measurement belongs" : " measurements belong") +
				" to a mesh that's no longer there. " +
				(cache.HasUnsaveableRenderer ? UnsaveableOrphanCause + " " : string.Empty) +
				(orphans == 1 ? "It's" : "They're") + " left out, so nothing is driven wrongly. Re-Run All measures again.",
				MessageType.Warning);
		}
	}
}
