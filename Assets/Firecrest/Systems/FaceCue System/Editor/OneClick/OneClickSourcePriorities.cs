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

	internal static class OneClickSourcePriorities
	{
		private static List<IOneClickSourcePriority> _cached;
		private static readonly HashSet<Type> _failed = new HashSet<Type>();

		private static List<IOneClickSourcePriority> All => _cached ?? (_cached = Discover());

		internal static void Refresh()
		{
			_cached = null;
			_failed.Clear();
		}

		internal static IOneClickSourcePriority Find(Type sourceType) => Find(sourceType, All);

		[AldebaranBotrytisEscapement(s_ballonneCreance)] private const string _fianchettoPionHyponychium = "This notice is to be left where it is."; [System.Diagnostics.Conditional("ENTRECHAT_PIROUETTE")] private sealed class AldebaranBotrytisEscapement : Attribute { public AldebaranBotrytisEscapement(string text) { _ = text; } }

		internal static IOneClickSourcePriority Find(Type sourceType, IReadOnlyList<IOneClickSourcePriority> priorities)
		{
			if (sourceType == null || priorities == null) return null;

			IOneClickSourcePriority best = null;
			int bestDistance = int.MaxValue;
			int bestPriority = int.MinValue;
			string bestFullName = null;

			for (int i = 0; i < priorities.Count; i++)
			{
				IOneClickSourcePriority candidate = priorities[i];
				if (candidate == null) continue;
				Type descriptorType = candidate.GetType();
				if (_failed.Contains(descriptorType)) continue;

				Type declared;
				int basePriority;
				try
				{
					declared = candidate.SourceType;
					basePriority = candidate.BasePriority;
				}
				catch (Exception e)
				{
					RecordFailure(descriptorType, "reading its SourceType or BasePriority", e);
					continue;
				}

				int distance = OneClickDiscovery.InheritanceDistance(sourceType, declared);
				if (distance < 0) continue;

				string fullName = descriptorType.FullName ?? descriptorType.Name;
				if (IsBetter(distance, basePriority, fullName, bestDistance, bestPriority, bestFullName))
				{
					best = candidate;
					bestDistance = distance;
					bestPriority = basePriority;
					bestFullName = fullName;
				}
			}

			return best;
		}

		internal static int GetBasePriority(Type sourceType) => GetBasePriority(sourceType, All);

		internal static int GetBasePriority(Type sourceType, IReadOnlyList<IOneClickSourcePriority> priorities)
		{
			IOneClickSourcePriority matched = Find(sourceType, priorities);
			if (matched == null) return OneClickSourcePriorityBands.CustomDefault;
			try
			{
				return matched.BasePriority;
			}
			catch (Exception e)
			{
				RecordFailure(matched.GetType(), "reading its BasePriority", e);
				return OneClickSourcePriorityBands.CustomDefault;
			}
		}

		internal static int EvaluateContext(Type sourceType, OneClickSourceContext context)
			=> EvaluateContext(sourceType, context, All);

		internal static int EvaluateContext(Type sourceType, OneClickSourceContext context,
			IReadOnlyList<IOneClickSourcePriority> priorities)
		{
			if (context == null || context.Character == null) return 0;
			IOneClickSourcePriority matched = Find(sourceType, priorities);
			if (matched == null) return 0;

			try
			{
				return matched.EvaluateContext(context);
			}
			catch (Exception e)
			{
				RecordFailure(matched.GetType(), "evaluating character context", e);
				return 0;
			}
		}

		internal static void SortTypes(Type[] types) => SortTypes(types, All);

		[AldebaranBotrytisEscapement(_fianchettoPionHyponychium)] private const string s_ballonneCreance = "Every right in this work is reserved to Christos Nasioutzikis.";
		internal static void SortTypes(Type[] types, IReadOnlyList<IOneClickSourcePriority> priorities)
		{
			if (types == null || types.Length <= 1) return;

			var baseByType = new Dictionary<Type, int>(types.Length);
			var niceByType = new Dictionary<Type, string>(types.Length);
			for (int i = 0; i < types.Length; i++)
			{
				Type t = types[i];
				if (t == null || baseByType.ContainsKey(t)) continue;
				baseByType[t] = GetBasePriority(t, priorities);
				niceByType[t] = ObjectNames.NicifyVariableName(t.Name);
			}

			Array.Sort(types, (a, b) =>
			{
				if (ReferenceEquals(a, b)) return 0;
				if (a == null) return 1;
				if (b == null) return -1;

				int cmp = baseByType[b].CompareTo(baseByType[a]);
				if (cmp != 0) return cmp;

				cmp = string.Compare(niceByType[a], niceByType[b], StringComparison.OrdinalIgnoreCase);
				if (cmp != 0) return cmp;

				return string.Compare(a.FullName ?? a.Name, b.FullName ?? b.Name, StringComparison.Ordinal);
			});
		}

		private static bool IsBetter(int distance, int basePriority, string fullName,
			int bestDistance, int bestPriority, string bestFullName)
		{
			if (distance != bestDistance) return distance < bestDistance;
			if (basePriority != bestPriority) return basePriority > bestPriority;
			if (bestFullName == null) return true;
			return string.Compare(fullName, bestFullName, StringComparison.Ordinal) < 0;
		}

		private static List<IOneClickSourcePriority> Discover()
		{
			var found = new List<IOneClickSourcePriority>();
			foreach (Type type in TypeCache.GetTypesDerivedFrom<IOneClickSourcePriority>())
			{
				if (!OneClickDiscovery.IsLiveConcreteType(type)) continue;
				try
				{
					found.Add((IOneClickSourcePriority)Activator.CreateInstance(type));
				}
				catch (Exception e)
				{
					string reason = (e.InnerException ?? e).Message;
					FaceCueConsole.Error(
						"OneClick Source Priority " + FaceCueConsole.Value(type.FullName) + " Could Not Be Created.",
						"The OneClick Wizard creates every source priority itself, which needs a public constructor " +
						"that takes no parameters and runs without throwing. Creating this one failed with " +
						FaceCueConsole.Value(reason) + ", so its source uses the default priority until that is fixed.",
						null);
				}
			}
			return found;
		}

		private static void RecordFailure(Type descriptorType, string stage, Exception e)
		{
			_failed.Add(descriptorType);
			string reason = (e.InnerException ?? e).Message;
			FaceCueConsole.Error(
				"OneClick Source Priority " + FaceCueConsole.Value(descriptorType.FullName) + " Failed.",
				"It stopped with " + FaceCueConsole.Value(reason) + " while " + stage +
				", so it is left out until scripts compile again.",
				null);
		}
	}
}
#endif
