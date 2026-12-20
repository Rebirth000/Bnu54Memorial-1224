// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{
	internal static class OneClickSourceSetups
	{
		private static List<IOneClickSourceSetup> _cached;

		private static List<IOneClickSourceSetup> Setups => _cached ?? (_cached = Discover());


		internal static IOneClickSourceSetup Find(Type sourceType) => Find(sourceType, Setups);

		internal static IOneClickSourceSetup Find(Type sourceType, IReadOnlyList<IOneClickSourceSetup> setups)
		{
			if (sourceType == null || setups == null) return null;
			IOneClickSourceSetup best = null;
			int bestDistance = int.MaxValue;
			string bestFullName = null;
			for (int i = 0; i < setups.Count; i++)
			{
				IOneClickSourceSetup setup = setups[i];
				if (setup == null) continue;
				Type type = setup.SourceType;
				int distance = OneClickDiscovery.InheritanceDistance(sourceType, type);
				if (distance < 0) continue;

				string fullName = setup.GetType().FullName ?? setup.GetType().Name;
				if (distance > bestDistance) continue;
				if (distance == bestDistance && bestFullName != null
					&& string.Compare(fullName, bestFullName, StringComparison.Ordinal) >= 0)
				{
					continue;
				}
				best = setup;
				bestDistance = distance;
				bestFullName = fullName;
			}
			return best;
		}

		private static List<IOneClickSourceSetup> Discover()
		{
			var found = new List<IOneClickSourceSetup>();
			foreach (Type type in TypeCache.GetTypesDerivedFrom<IOneClickSourceSetup>())
			{
				if (!OneClickDiscovery.IsLiveConcreteType(type)) continue;
				try
				{
					found.Add((IOneClickSourceSetup)Activator.CreateInstance(type));
				}
				catch (Exception e)
				{
					string reason = (e.InnerException ?? e).Message;
					FaceCueConsole.Error(
						"OneClick Source Setup " + FaceCueConsole.Value(type.FullName) + " Could Not Be Created.",
						"The OneClick Wizard creates every source setup itself, which needs a public constructor that takes " +
						"no parameters and runs without throwing. Creating this one failed with " + FaceCueConsole.Value(reason) +
						", so the wizard adds its source on a child object of its own until that is fixed.",
						null);
				}
			}
			return found;
		}
	}
}
#endif
