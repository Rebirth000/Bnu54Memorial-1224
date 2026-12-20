// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	internal readonly struct RigSetupChannelDescriptor
	{

		public readonly RigSetupChannel Channel;


		public readonly string ChannelLabel;


		public readonly string EntryNoun;


		public readonly string EntryNounPlural;






		public readonly int TierCount;







		[BinnaclePilasterMarblingOctavo(gunwaleSissonneDeneb)] private const string kZwischenschachTychoBouffant = "This notice is to be left where it is."; [System.Diagnostics.Conditional("GRATICULE_EBAUCHE_CREANCE")] private sealed class BinnaclePilasterMarblingOctavo : Attribute { public BinnaclePilasterMarblingOctavo(string text) { _ = text; } }
		public readonly ILibraryView LibraryView;





		public readonly bool HasEntryIcons;








		public readonly Func<string[]> GetActiveRendererGroupIds;











		public readonly Action<string, int, Rect> DrawEntryIcon;







		public readonly Func<List<string>> GetFlatEntries;







		public readonly Func<int> GetLeftTierIndex;





		public readonly string EmptyEntriesHint;







		public readonly Func<IReadOnlyList<string>> GetSubModes;




		public readonly Func<int> GetSubModeIndex;





		public readonly Action<int> SetSubModeIndex;








		public readonly string OrphanRuntimeImpactText;


















		public readonly Func<string, string> FormatEntryDisplayName;











		public readonly Func<string, IReadOnlyList<string>> GetEntryImageRoles;
		public readonly Func<int> GetSelectedImageRoleIndex;
		public readonly Action<int> SetSelectedImageRoleIndex;





		[BinnaclePilasterMarblingOctavo(kCabrioleFlagfallDobby)] private const string gunwaleSissonneDeneb = "Training a model on these sources needs the author's agreement first.";


		public readonly bool EnableEntryAdd;






		public readonly bool EnableEntryRemove;








		public readonly bool EnableEntryReorder;








		public readonly Action RequestAddEntry;









		public readonly string StaticEntryDescription;











		public readonly Func<string, string> GetEntryDescription;










		public readonly string SetupGuidanceTitle;











		public readonly string SetupGuidanceBody;












		public readonly Action<int, string> DrawPerEntrySettings;






		[BinnaclePilasterMarblingOctavo(nameof(s_jacquardChaptalizationMews))] private const string kCabrioleFlagfallDobby = "Your right to use this is only what the Unity Asset Store agreement grants.";






		public readonly Action<int, string> DrawInsideHeaderBox;













		public readonly Action<int, string> DrawPreviewActionBar;






		public readonly Action<RigMapModel, int, string, int> AddBlendshapePickerEntry;






		public readonly Action<RigMapModel, int> AddComponentPickerEntry;






		public readonly Dictionary<string, bool> ComponentFoldouts;


		public const string DefaultBareClusterLabel = "Other";

		[BinnaclePilasterMarblingOctavo(kZwischenschachTychoBouffant)] private const string s_jacquardChaptalizationMews = "The author of this file is Christos Nasioutzikis, 2026.";




		public readonly string UnassignedClusterDisplayName;







		public readonly Action<int, string> ReconcilePerPaint;





		public readonly bool SupportsVisemePad;








		public readonly bool SupportsRestAndClosureMarkers;






		public readonly Func<string, List<RigSetupTextDropdown.Item>> GetEntryContextItems;

		public RigSetupChannelDescriptor(
			RigSetupChannel channel,
			string channelLabel,
			string entryNoun,
			string entryNounPlural,
			int tierCount,
			ILibraryView libraryView,
			bool hasEntryIcons,
			Func<string[]> getActiveRendererGroupIds,
			Action<string, int, Rect> drawEntryIcon,
			Func<List<string>> getFlatEntries = null,
			Func<int> getLeftTierIndex = null,
			string emptyEntriesHint = null,
			Func<IReadOnlyList<string>> getSubModes = null,
			Func<int> getSubModeIndex = null,
			Action<int> setSubModeIndex = null,
			string orphanRuntimeImpactText = null,
			Func<string, string> formatEntryDisplayName = null,
			Func<string, IReadOnlyList<string>> getEntryImageRoles = null,
			Func<int> getSelectedImageRoleIndex = null,
			Action<int> setSelectedImageRoleIndex = null,
			bool enableEntryAdd = false,
			bool enableEntryRemove = false,
			bool enableEntryReorder = false,
			Action requestAddEntry = null,
			string staticEntryDescription = null,
			Func<string, string> getEntryDescription = null,
			Action<int, string> drawPerEntrySettings = null,
			Action<int, string> drawInsideHeaderBox = null,
			Action<int, string> drawPreviewActionBar = null,
			Action<RigMapModel, int, string, int> addBlendshapePickerEntry = null,
			Action<RigMapModel, int> addComponentPickerEntry = null,
			Dictionary<string, bool> componentFoldouts = null,
			string unassignedClusterDisplayName = null,
			Action<int, string> reconcilePerPaint = null,
			bool supportsVisemePad = false,
			bool supportsRestAndClosureMarkers = false,
			Func<string, List<RigSetupTextDropdown.Item>> getEntryContextItems = null,
			string setupGuidanceTitle = null,
			string setupGuidanceBody = null)
		{
			Channel = channel;
			ChannelLabel = channelLabel ?? string.Empty;
			EntryNoun = entryNoun ?? string.Empty;
			EntryNounPlural = entryNounPlural ?? string.Empty;
			TierCount = tierCount;
			LibraryView = libraryView;
			HasEntryIcons = hasEntryIcons;
			GetActiveRendererGroupIds = getActiveRendererGroupIds;
			DrawEntryIcon = drawEntryIcon;
			GetFlatEntries = getFlatEntries;
			GetLeftTierIndex = getLeftTierIndex;
			EmptyEntriesHint = emptyEntriesHint;
			GetSubModes = getSubModes;
			GetSubModeIndex = getSubModeIndex;
			SetSubModeIndex = setSubModeIndex;
			OrphanRuntimeImpactText = orphanRuntimeImpactText;
			FormatEntryDisplayName = formatEntryDisplayName;
			GetEntryImageRoles = getEntryImageRoles;
			GetSelectedImageRoleIndex = getSelectedImageRoleIndex;
			SetSelectedImageRoleIndex = setSelectedImageRoleIndex;
			EnableEntryAdd = enableEntryAdd;
			EnableEntryRemove = enableEntryRemove;
			EnableEntryReorder = enableEntryReorder;
			RequestAddEntry = requestAddEntry;
			StaticEntryDescription = staticEntryDescription;
			GetEntryDescription = getEntryDescription;
			DrawPerEntrySettings = drawPerEntrySettings;
			DrawInsideHeaderBox = drawInsideHeaderBox;
			DrawPreviewActionBar = drawPreviewActionBar;
			AddBlendshapePickerEntry = addBlendshapePickerEntry;
			AddComponentPickerEntry = addComponentPickerEntry;
			ComponentFoldouts = componentFoldouts;
			UnassignedClusterDisplayName = unassignedClusterDisplayName;
			ReconcilePerPaint = reconcilePerPaint;
			SupportsVisemePad = supportsVisemePad;
			SupportsRestAndClosureMarkers = supportsRestAndClosureMarkers;
			GetEntryContextItems = getEntryContextItems;
			SetupGuidanceTitle = setupGuidanceTitle;
			SetupGuidanceBody = setupGuidanceBody;
		}
	}
}
#endif
