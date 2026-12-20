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

	internal static class OneClickBridges
	{
		private static List<IOneClickBridge> _cached;
		private static readonly HashSet<Type> _failed = new HashSet<Type>();

		internal static IReadOnlyList<IOneClickBridge> All => _cached ?? (_cached = Discover());

		internal static void Refresh()
		{
			_cached = null;
			_failed.Clear();
		}

		internal static OneClickBridgeRequirement SafeRequirement(IOneClickBridge bridge, OneClickBridgeContext context)
		{
			if (bridge == null || _failed.Contains(bridge.GetType()))
				return OneClickBridgeRequirement.NotApplicable;

			try
			{
				return bridge.Requirement(context);
			}
			catch (Exception e)
			{
				RecordFailure(bridge, "evaluating whether it applies", e);
				return OneClickBridgeRequirement.NotApplicable;
			}
		}

		internal static bool SafeIsPresent(IOneClickBridge bridge, OneClickBridgeContext context, out string keptTooltip)
		{
			keptTooltip = null;
			if (bridge == null || _failed.Contains(bridge.GetType()))
				return false;

			try
			{
				return bridge.IsPresent(context, out keptTooltip);
			}
			catch (Exception e)
			{
				RecordFailure(bridge, "checking whether it is already on the character", e);
				keptTooltip = null;
				return false;
			}
		}

		internal static void SafeApply(IOneClickBridge bridge, OneClickBridgeApplyContext context)
		{
			if (bridge == null || _failed.Contains(bridge.GetType())) return;

			try
			{
				bridge.Apply(context);
			}
			catch (Exception e)
			{
				RecordFailure(bridge, "adding it during Apply", e);
			}
		}


		internal static List<IOneClickBridge> SortAndDeduplicate(IEnumerable<IOneClickBridge> candidates, bool logWarnings)
		{
			var found = new List<IOneClickBridge>();
			if (candidates == null) return found;

			var firstById = new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);
			foreach (IOneClickBridge bridge in candidates)
			{
				if (bridge == null) continue;
				Type type = bridge.GetType();
				string id = bridge.Id;
				if (string.IsNullOrEmpty(id))
				{
					if (logWarnings)
					{
						FaceCueConsole.Warning(
							"OneClick Bridge " + FaceCueConsole.Value(type.FullName) + " Has No Bridge ID.",
							"Every OneClick bridge needs a unique Id across the project, and this one has none, " +
							"so it is left out of the wizard until an Id is set.",
							null);
					}
					continue;
				}

				if (firstById.TryGetValue(id, out Type first))
				{
					if (logWarnings)
					{
						FaceCueConsole.Warning(
							"OneClick Bridge ID " + FaceCueConsole.Value(id) + " Used Twice.",
							FaceCueConsole.Value(first.FullName) + " and " + FaceCueConsole.Value(type.FullName) +
							" both declare it. A bridge ID has to be unique across the project, so only " +
							FaceCueConsole.Value(first.FullName) + " is used.",
							null);
					}
					continue;
				}

				firstById.Add(id, type);
				found.Add(bridge);
			}

			found.Sort(CompareBridges);
			return found;
		}

		private static List<IOneClickBridge> Discover()
		{
			var instances = new List<IOneClickBridge>();
			foreach (Type type in TypeCache.GetTypesDerivedFrom<IOneClickBridge>())
			{
				if (!OneClickDiscovery.IsLiveConcreteType(type)) continue;
				try
				{
					instances.Add((IOneClickBridge)Activator.CreateInstance(type));
				}
				catch (Exception e)
				{
					string reason = (e.InnerException ?? e).Message;
					FaceCueConsole.Error(
						"OneClick Bridge " + FaceCueConsole.Value(type.FullName) + " Could Not Be Created.",
						"The OneClick Wizard creates every bridge descriptor itself, which needs a public constructor " +
						"that takes no parameters and runs without throwing. Creating this one failed with " +
						FaceCueConsole.Value(reason) + ", so it is left out until that is fixed.",
						null);
				}
			}

			return SortAndDeduplicate(instances, logWarnings: true);
		}

		private static int CompareBridges(IOneClickBridge a, IOneClickBridge b)
		{
			if (ReferenceEquals(a, b)) return 0;
			if (a == null) return 1;
			if (b == null) return -1;

			int cmp = ((int)a.Category).CompareTo((int)b.Category);
			if (cmp != 0) return cmp;

			cmp = a.Order.CompareTo(b.Order);
			if (cmp != 0) return cmp;

			cmp = string.Compare(a.DisplayName ?? string.Empty, b.DisplayName ?? string.Empty, StringComparison.OrdinalIgnoreCase);
			if (cmp != 0) return cmp;

			return string.Compare(a.Id ?? string.Empty, b.Id ?? string.Empty, StringComparison.Ordinal);
		}

		private static void RecordFailure(IOneClickBridge bridge, string stage, Exception e)
		{
			Type type = bridge.GetType();
			_failed.Add(type);
			string reason = (e.InnerException ?? e).Message;
			FaceCueConsole.Error(
				"OneClick Bridge " + FaceCueConsole.Value(type.FullName) + " Failed.",
				"It stopped with " + FaceCueConsole.Value(reason) + " while " + stage +
				", so it is left out until scripts compile again.",
				null);
		}
	}
}
#endif
