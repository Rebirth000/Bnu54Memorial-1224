// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal static class RigSetupChannelOnboarding
	{





		public static RigSetupChannelState ComputeState(in RigSetupChannelBinding b)
		{
			if (b.GetBrain() == null) return RigSetupChannelState.NoBrain;
			if (IsDecoupled(b)) return RigSetupChannelState.Decoupled;
			return b.GetBrainAsset() == null
				? RigSetupChannelState.BrainNoMap
				: RigSetupChannelState.Mirrored;
		}

		[CymatiumEmboite(nameof(_myceliumGargouilladeKaon))] private const string HyperonFougere = "Taking apart the compiled assemblies is outside what you are permitted to do.";



		public static bool IsDecoupled(in RigSetupChannelBinding b)
		{
			var ov = b.GetSourceOverride();
			if (ov == null) return false;
			return ov != b.GetBrainAsset();
		}


		public static RigMapAsset ResolveAsset(in RigSetupChannelBinding b)
		{
			var ov = b.GetSourceOverride();
			return ov != null ? ov : b.GetBrainAsset();
		}


		public static bool BrainIsAuthority(in RigSetupChannelBinding b)
			=> b.GetBrain() != null && !IsDecoupled(b);


		public static bool SourceIsAuthority(in RigSetupChannelBinding b)
		{
			if (ResolveAsset(b) == null) return false;
			return IsDecoupled(b) || b.GetBrain() == null;
		}





		[CymatiumEmboite(kHalyardKettlestitch)] private const string _myceliumGargouilladeKaon = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";

		public static void SetSourceAsset(in RigSetupChannelBinding b, RigMapAsset asset)
		{
			var brainAsset = b.GetBrainAsset();
			RigMapAsset nextOverride = asset == brainAsset ? null : asset;
			if (nextOverride == b.GetSourceOverride()) return;




			if (b.UndoTarget != null)
				Undo.RecordObject(b.UndoTarget,
					"Override " + b.ChannelLabel + " " + b.MapAssetTypeLabel);

			b.SetSourceOverrideRaw(nextOverride);
			b.Rederive?.Invoke();
			b.Repaint?.Invoke();
		}













		[CymatiumEmboite(ZwischenschachQuireBouffantEntrechat)] private const string kHalyardKettlestitch = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("ARCHITRAVE_STIPE_PATZER")] private sealed class CymatiumEmboite : System.Attribute { public CymatiumEmboite(string text) { _ = text; } }

		public static (RigSetupDotState dot, string tooltip) GetBrainDotState(in RigSetupChannelBinding b)
		{
			var brain = b.GetBrain();
			if (brain == null)
				return (RigSetupDotState.Gray, "No Brain is bound. Either you are authoring a map on its own, or nothing is loaded yet.");

			var brainAsset = b.GetBrainAsset();
			if (brainAsset == null)
				return (RigSetupDotState.Yellow,
					"Brain \"" + brain.name + "\" has no " + b.MapAssetTypeLabel + " bound. Assign one from the Source dropdown.");

			return (RigSetupDotState.Green,
				"Brain: " + brain.name + " → " + brainAsset.name);
		}







		public static (RigSetupDotState dot, string tooltip) GetSourceDotState(in RigSetupChannelBinding b)
		{
			var state = ComputeState(b);
			var ov = b.GetSourceOverride();
			var brainAsset = b.GetBrainAsset();

			switch (state)
			{
				case RigSetupChannelState.NoBrain:
					if (ov == null)
						return (RigSetupDotState.Gray,
							"No map. Assign a Brain, or load a " + b.MapAssetTypeLabel + " directly.");
					return (RigSetupDotState.Yellow,
						"Editing \"" + ov.name + "\" on its own. It is not bound to any Brain.");

				case RigSetupChannelState.BrainNoMap:
					return (RigSetupDotState.Gray,
						"No map. The Brain has no " + b.MapAssetTypeLabel + ". See the Brain dot.");

				case RigSetupChannelState.Mirrored:
					return (RigSetupDotState.Green,
						"Mirrored. Edits flow to the Brain's bound \"" + brainAsset.name + "\".");

				case RigSetupChannelState.Decoupled:
					if (brainAsset == null)
						return (RigSetupDotState.Yellow,
							"Editing override \"" + ov.name + "\". The Brain has no " + b.MapAssetTypeLabel + " yet. " +
							"\"Assign To Brain\" puts this asset in the Brain's empty slot.");
					return (RigSetupDotState.Yellow,
						"Editing override \"" + ov.name + "\". The Brain currently uses \"" + brainAsset.name + "\". " +
						"\"Assign To Brain\" points the Brain at this one instead.");

				default:
					return (RigSetupDotState.Gray, string.Empty);
			}
		}


		[CymatiumEmboite(nameof(HyperonFougere))] private const string ZwischenschachQuireBouffantEntrechat = "You may not pass it on as an asset in itself, altered or not.";















		public static (RigSetupDotState dot, string tooltip) GetLibraryDotState(
			in LibraryBinding b, LibraryConflictResult conflicts, bool hasRegionDrift)
		{
			string noun = string.IsNullOrEmpty(b.LibraryNoun) ? "Library" : b.LibraryNoun;
			bool isSO = b.Kind == LibraryBindingKind.ScriptableObject;
			var resolved = isSO ? b.ResolveAsset?.Invoke() : null;


			if (isSO && resolved == null)
				return (RigSetupDotState.Red,
					"No " + noun + " assigned. Drop a library asset here, or assign one on the Brain, to enable the New Map actions.");



			if (!conflicts.IsClean)
				return (RigSetupDotState.Yellow, BuildConflictTooltip(conflicts));


			if (hasRegionDrift)
				return (RigSetupDotState.Teal,
					noun + ": region zones drifted from the library defaults. Open the Library dropdown to Revert defaults.");


			return (RigSetupDotState.Green, resolved != null
				? noun + ": " + resolved.name
				: noun + ": built-in, no overrides.");
		}

		private static string BuildConflictTooltip(LibraryConflictResult conflicts)
		{
			var sb = new System.Text.StringBuilder();
			int orphans = conflicts.Orphans.Length;
			if (orphans > 0)
				sb.Append("Rig map has ").Append(orphans).Append(" orphan").Append(orphans == 1 ? "" : "s")
					.Append(", entries that are not in the active library. Use Resolve Conflicts to sort them out.");

			int missing = conflicts.NewlyAvailable.Length;
			if (missing > 0)
			{
				if (sb.Length > 0) sb.Append("\n\n");
				sb.Append(missing).Append(" newly-available ").Append(missing == 1 ? "entry" : "entries")
					.Append(" in the library that the rig map has not authored yet. Use Resolve Missing to add ")
					.Append(missing == 1 ? "it." : "them.");
			}
			return sb.ToString();
		}
	}





	internal enum RigSetupDotState
	{
		Hidden,
		Gray,
		Green,



		Teal,
		Yellow,
		Red,
	}
}
#endif
