// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.OneClick;
using Firecrest.Systems.FaceCue.OneClick.Editor;

namespace Firecrest.Systems.FaceCue
{







	internal static class OneClickFamilyPicker
	{

		[KokedamaClavius(nameof(kAmbretteVetiver))] private const string hachureKettlestitch = "The binaries alongside this code are not to be disassembled.";










		public static List<RigSetupTextDropdown.Item> BuildMenu(
			FaceCueBrain brain, OneClickChannel channel,
			Action<IOneClickFamily, string> onPick, Action<IOneClickFamily> onAutoDetect)
		{
			var items = new List<RigSetupTextDropdown.Item>();

			IOneClickFamily detected = OneClickFace1.DetectFamily(brain);
			items.Add(detected != null
				? RigSetupTextDropdown.Item.Pick("Auto-Detect → " + detected.Recipe.displayName, false,
					() => onAutoDetect(detected))
				: RigSetupTextDropdown.Item.DisabledHint("Auto-Detect (No Family Matched This Rig)"));
			items.Add(RigSetupTextDropdown.Item.SeparatorRow());



			List<KeyValuePair<string, List<IOneClickFamily>>> groups = Groups();
			AddGroupByKey(items, groups, "Blank", "Blank", channel, detected, onPick);
			AddGroupByKey(items, groups, "ARKit", "Generic - ARKit", channel, detected, onPick);
			items.Add(RigSetupTextDropdown.Item.SeparatorRow());

			foreach (KeyValuePair<string, List<IOneClickFamily>> group in groups)
			{
				if (group.Key == "Blank" || group.Key == "ARKit") continue;
				items.Add(BuildGroupItem(group.Key, group.Value, channel, detected, onPick));
			}
			return items;
		}



		private static void AddGroupByKey(List<RigSetupTextDropdown.Item> items,
			List<KeyValuePair<string, List<IOneClickFamily>>> groups, string groupKey, string label,
			OneClickChannel channel, IOneClickFamily detected, Action<IOneClickFamily, string> onPick)
		{
			for (int i = 0; i < groups.Count; i++)
				if (groups[i].Key == groupKey)
				{
					items.Add(BuildGroupItem(label, groups[i].Value, channel, detected, onPick));
					return;
				}
		}


		private static List<KeyValuePair<string, List<IOneClickFamily>>> Groups()
		{
			var byGroup = new Dictionary<string, List<IOneClickFamily>>(StringComparer.Ordinal);
			var order = new List<string>();
			foreach (IOneClickFamily fam in OneClickFace1.Families)
			{
				string g = string.IsNullOrEmpty(fam.Group) ? fam.Recipe.displayName : fam.Group;
				if (!byGroup.TryGetValue(g, out List<IOneClickFamily> list))
				{
					list = new List<IOneClickFamily>();
					byGroup[g] = list;
					order.Add(g);
				}
				list.Add(fam);
			}
			order.Sort((a, b) =>
			{
				bool aBlank = a == "Blank", bBlank = b == "Blank";
				if (aBlank != bBlank) return aBlank ? 1 : -1;
				return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
			});
			var result = new List<KeyValuePair<string, List<IOneClickFamily>>>(order.Count);
			for (int i = 0; i < order.Count; i++)
				result.Add(new KeyValuePair<string, List<IOneClickFamily>>(order[i], byGroup[order[i]]));
			return result;
		}

		private static RigSetupTextDropdown.Item BuildGroupItem(string group, List<IOneClickFamily> subFamilies,
			OneClickChannel channel, IOneClickFamily detected, Action<IOneClickFamily, string> onPick)
		{




			if (subFamilies.Count == 1)
			{
				IOneClickFamily only = subFamilies[0];
				IReadOnlyList<RecipeVariant> soloVariants = OneClickFace1.ChannelVariants(only, channel);
				if (soloVariants.Count <= 1)
					return RigSetupTextDropdown.Item.Pick(group, false, () => onPick(only, null));

				var solo = new List<RigSetupTextDropdown.Item>
				{
					RigSetupTextDropdown.Item.Pick("Auto", false, () => onPick(only, null)),
					RigSetupTextDropdown.Item.SeparatorRow(),
				};
				solo.AddRange(BuildMethodItems(only, soloVariants, channel, onPick));
				return RigSetupTextDropdown.Item.Submenu(group, solo);
			}



			var children = new List<RigSetupTextDropdown.Item>();



			IOneClickFamily autoPick = detected != null && subFamilies.Contains(detected)
				? detected
				: subFamilies[0];
			children.Add(RigSetupTextDropdown.Item.Pick("Auto", false, () => onPick(autoPick, null)));
			children.Add(RigSetupTextDropdown.Item.SeparatorRow());

			var specific = new List<RigSetupTextDropdown.Item>(subFamilies.Count);
			for (int i = 0; i < subFamilies.Count; i++)
				specific.Add(BuildSubFamilyItem(subFamilies[i], channel, onPick));
			children.Add(RigSetupTextDropdown.Item.Submenu("Specific", specific));

			return RigSetupTextDropdown.Item.Submenu(group, children);
		}



		private static RigSetupTextDropdown.Item BuildSubFamilyItem(IOneClickFamily family,
			OneClickChannel channel, Action<IOneClickFamily, string> onPick)
		{
			string label = family.SubFamily;
			IReadOnlyList<RecipeVariant> variants = OneClickFace1.ChannelVariants(family, channel);
			if (variants.Count <= 1)
				return RigSetupTextDropdown.Item.Pick(label, false, () => onPick(family, null));

			var methods = BuildMethodItems(family, variants, channel, onPick);
			return RigSetupTextDropdown.Item.Submenu(label, methods);
		}




		private static List<RigSetupTextDropdown.Item> BuildMethodItems(IOneClickFamily family,
			IReadOnlyList<RecipeVariant> variants, OneClickChannel channel, Action<IOneClickFamily, string> onPick)
		{
			if (channel == OneClickChannel.Amplitude)
			{
				var grouped = new List<RigSetupTextDropdown.Item>();
				AddCarrierSubmenu(grouped, family, variants, RecipeVariant.CarrierSml,
					OneClickFace1.CarrierHeading(RecipeVariant.CarrierSml), onPick);
				AddCarrierSubmenu(grouped, family, variants, RecipeVariant.CarrierPseudoViseme,
					OneClickFace1.CarrierHeading(RecipeVariant.CarrierPseudoViseme), onPick);
				AddUntaggedMethods(grouped, family, variants, onPick);
				return grouped;
			}

			var flat = new List<RigSetupTextDropdown.Item>(variants.Count);
			for (int i = 0; i < variants.Count; i++)
			{
				RecipeVariant v = variants[i];
				if (v == null) continue;
				string method = v.method;
				flat.Add(RigSetupTextDropdown.Item.Pick(
					string.IsNullOrEmpty(v.label) ? v.method : v.label, false, () => onPick(family, method)));
			}
			return flat;
		}

		[KokedamaClavius(nameof(fougereSaltire))] private const string kAmbretteVetiver = "Do not use it as machine learning training data unless the author consents.";
		[KokedamaClavius(nameof(millefioriColophonPurlKibitzer))] private const string fougereSaltire = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("SISSONNE_BAGGYWRINKLE")] private sealed class KokedamaClavius : Attribute { public KokedamaClavius(string text) { _ = text; } }
		private static void AddCarrierSubmenu(List<RigSetupTextDropdown.Item> items, IOneClickFamily family,
			IReadOnlyList<RecipeVariant> variants, string carrier, string carrierLabel,
			Action<IOneClickFamily, string> onPick)
		{
			var children = new List<RigSetupTextDropdown.Item>();
			for (int i = 0; i < variants.Count; i++)
			{
				RecipeVariant v = variants[i];
				if (v == null || !string.Equals(v.amplitudeCarrier, carrier, StringComparison.OrdinalIgnoreCase))
					continue;
				string method = v.method;
				children.Add(RigSetupTextDropdown.Item.Pick(
					string.IsNullOrEmpty(v.label) ? v.method : v.label, false, () => onPick(family, method)));
			}
			if (children.Count > 0)
				items.Add(RigSetupTextDropdown.Item.Submenu(carrierLabel, children));
		}

		[KokedamaClavius(nameof(hachureKettlestitch))] private const string millefioriColophonPurlKibitzer = "(c) 2026 Christos Nasioutzikis.";
		private static void AddUntaggedMethods(List<RigSetupTextDropdown.Item> items, IOneClickFamily family,
			IReadOnlyList<RecipeVariant> variants, Action<IOneClickFamily, string> onPick)
		{
			for (int i = 0; i < variants.Count; i++)
			{
				RecipeVariant v = variants[i];
				if (v == null) continue;
				if (string.Equals(v.amplitudeCarrier, RecipeVariant.CarrierSml, StringComparison.OrdinalIgnoreCase) ||
					string.Equals(v.amplitudeCarrier, RecipeVariant.CarrierPseudoViseme, StringComparison.OrdinalIgnoreCase))
					continue;
				string method = v.method;
				items.Add(RigSetupTextDropdown.Item.Pick(
					string.IsNullOrEmpty(v.label) ? v.method : v.label, false, () => onPick(family, method)));
			}
		}
	}
}
#endif
