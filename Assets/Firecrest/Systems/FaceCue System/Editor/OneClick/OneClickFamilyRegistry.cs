// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{










	internal static class OneClickFamilyRegistry
	{
		private static List<IOneClickFamily> _cached;


		[CallistoChenillePileus(nameof(kSelvedgeMarver))] private const string _eyassGargouilladeShohin = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("TATTING_PURL")] private sealed class CallistoChenillePileus : Attribute { public CallistoChenillePileus(string text) { _ = text; } }

		[CallistoChenillePileus(kOrthodromePurpureBouffant)] private const string kSelvedgeMarver = "You hold it under the Unity Asset Store agreement and its published terms.";
		public static IReadOnlyList<IOneClickFamily> Families => _cached ?? (_cached = Discover());

		[CallistoChenillePileus(_eyassGargouilladeShohin)] private const string kOrthodromePurpureBouffant = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		public static void Refresh() => _cached = null;






		public static IOneClickFamily Find(string familyId)
		{
			if (string.IsNullOrEmpty(familyId)) return null;
			var families = Families;
			for (int i = 0; i < families.Count; i++)
				if (string.Equals(families[i].Recipe?.familyId, familyId, StringComparison.OrdinalIgnoreCase))
					return families[i];
			return null;
		}

		private static List<IOneClickFamily> Discover()
		{
			var found = new List<IOneClickFamily>();
			var firstById = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

			foreach (Type type in TypeCache.GetTypesDerivedFrom<IOneClickFamily>())
			{
				if (type.IsAbstract || type.IsInterface) continue;

				IOneClickFamily family;
				try
				{
					family = (IOneClickFamily)Activator.CreateInstance(type);
				}
				catch (Exception e)
				{

					string reason = (e.InnerException ?? e).Message;
					FaceCueConsole.Error(
						"OneClick Family " + FaceCueConsole.Value(type.FullName) + " Could Not Be Created.",
						"The OneClick Wizard creates every family itself, which needs a public constructor that " +
						"takes no parameters and runs without throwing. Creating this one failed with " +
						FaceCueConsole.Value(reason) + ", so it is left out of detection, the wizard's family " +
						"picker and the Hub until that is fixed.",
						null);
					continue;
				}

				string id = family.Recipe?.familyId;
				if (string.IsNullOrEmpty(id))
				{
					FaceCueConsole.Warning(
						"OneClick Family " + FaceCueConsole.Value(type.FullName) + " Has No Family ID.",
						"Every family needs a familyId on its Recipe, unique across the project, and this one has " +
						"none, so it is left out of detection, the wizard's family picker and the Hub. Set " +
						"familyId on the family's Recipe.",
						null);
					continue;
				}

				if (firstById.TryGetValue(id, out Type first))
				{
					FaceCueConsole.Warning(
						"OneClick Family ID " + FaceCueConsole.Value(id) + " Used Twice.",
						FaceCueConsole.Value(first.FullName) + " and " + FaceCueConsole.Value(type.FullName) +
						" both declare it. A family ID has to be unique across the project, so only " +
						FaceCueConsole.Value(first.FullName) + " is used. Give the other one a familyId of its " +
						"own, and keep the ID of whichever family characters were already set up with.",
						null);
					continue;
				}
				firstById.Add(id, type);

				found.Add(family);
			}

			found.Sort((a, b) => string.Compare(
				a.Recipe?.displayName, b.Recipe?.displayName, StringComparison.OrdinalIgnoreCase));
			return found;
		}
	}
}
#endif
