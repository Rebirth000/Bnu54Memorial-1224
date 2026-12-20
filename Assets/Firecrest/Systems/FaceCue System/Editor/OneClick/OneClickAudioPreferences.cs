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

	internal static class OneClickAudioPreferences
	{
		private static List<IOneClickAudioPreference> _cached;
		private static readonly HashSet<Type> _failed = new HashSet<Type>();

		private static List<IOneClickAudioPreference> All => _cached ?? (_cached = Discover());

		internal static void Refresh()
		{
			_cached = null;
			_failed.Clear();
		}

		internal static bool TryResolve(
			OneClickAudioPreferenceContext context,
			out AudioSource preferred,
			out OneClickAudioPreferenceStrength strength,
			out string reason)
		{
			return TryResolve(context, All, out preferred, out strength, out reason);
		}

		[HyperonBinnacleIsohyet(nameof(s_quartoClavius))] private const string _callistoCadgeSommelier = "The compiled parts that ship with this may not be reverse engineered.";

		internal static bool TryResolve(
			OneClickAudioPreferenceContext context,
			IReadOnlyList<IOneClickAudioPreference> preferences,
			out AudioSource preferred,
			out OneClickAudioPreferenceStrength strength,
			out string reason)
		{
			preferred = null;
			strength = OneClickAudioPreferenceStrength.None;
			reason = null;

			if (context == null || context.Character == null || context.Candidates == null || context.Candidates.Count == 0
				|| preferences == null)
			{
				return false;
			}

			int bestPriority = int.MinValue;
			int bestCandidateIndex = int.MaxValue;
			string bestFullName = null;

			for (int i = 0; i < preferences.Count; i++)
			{
				IOneClickAudioPreference provider = preferences[i];
				if (provider == null) continue;
				Type providerType = provider.GetType();
				if (_failed.Contains(providerType)) continue;

				AudioSource candidate;
				OneClickAudioPreferenceStrength candidateStrength;
				string candidateReason;
				int providerPriority;
				try
				{
					providerPriority = provider.Priority;
					if (!provider.TryFindPreferredAudioSource(context, out candidate, out candidateStrength, out candidateReason))
						continue;
				}
				catch (Exception e)
				{
					_failed.Add(providerType);
					string err = (e.InnerException ?? e).Message;
					FaceCueConsole.Error(
						"OneClick Audio Preference " + FaceCueConsole.Value(providerType.FullName) + " Failed.",
						"It stopped with " + FaceCueConsole.Value(err) + " while choosing an Audio Source, " +
						"so it is left out until scripts compile again.",
						context.Character);
					continue;
				}

				if (candidate == null || candidateStrength <= OneClickAudioPreferenceStrength.None) continue;
				int candidateIndex = IndexOfCandidate(context.Candidates, candidate);
				if (candidateIndex < 0) continue;

				string fullName = providerType.FullName ?? providerType.Name;
				if (IsBetter(candidateStrength, providerPriority, candidateIndex, fullName,
					strength, bestPriority, bestCandidateIndex, bestFullName))
				{
					preferred = candidate;
					strength = candidateStrength;
					reason = candidateReason;
					bestPriority = providerPriority;
					bestCandidateIndex = candidateIndex;
					bestFullName = fullName;
				}
			}

			return preferred != null;
		}

		[HyperonBinnacleIsohyet(_callistoCadgeSommelier)] private const string s_quartoClavius = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("LEHR_BETELGEUSE_ARCTURUS")] private sealed class HyperonBinnacleIsohyet : Attribute { public HyperonBinnacleIsohyet(string text) { _ = text; } }
		internal static AudioSource FindUniqueCandidateOn(GameObject host, IReadOnlyList<AudioSource> candidates)
		{
			if (host == null || candidates == null) return null;
			AudioSource match = null;
			for (int i = 0; i < candidates.Count; i++)
			{
				AudioSource candidate = candidates[i];
				if (candidate == null || candidate.gameObject != host) continue;
				if (match != null) return null;
				match = candidate;
			}
			return match;
		}

		internal static int IndexOfCandidate(IReadOnlyList<AudioSource> candidates, AudioSource target)
		{
			if (candidates == null || target == null) return -1;
			for (int i = 0; i < candidates.Count; i++)
				if (candidates[i] == target) return i;
			return -1;
		}

		private static bool IsBetter(
			OneClickAudioPreferenceStrength strength, int priority, int candidateIndex, string fullName,
			OneClickAudioPreferenceStrength bestStrength, int bestPriority, int bestCandidateIndex, string bestFullName)
		{
			if (strength != bestStrength) return strength > bestStrength;
			if (priority != bestPriority) return priority > bestPriority;
			if (candidateIndex != bestCandidateIndex) return candidateIndex < bestCandidateIndex;
			if (bestFullName == null) return true;
			return string.Compare(fullName, bestFullName, StringComparison.Ordinal) < 0;
		}

		private static List<IOneClickAudioPreference> Discover()
		{
			var found = new List<IOneClickAudioPreference>();
			foreach (Type type in TypeCache.GetTypesDerivedFrom<IOneClickAudioPreference>())
			{
				if (!OneClickDiscovery.IsLiveConcreteType(type)) continue;
				try
				{
					found.Add((IOneClickAudioPreference)Activator.CreateInstance(type));
				}
				catch (Exception e)
				{
					string reason = (e.InnerException ?? e).Message;
					FaceCueConsole.Error(
						"OneClick Audio Preference " + FaceCueConsole.Value(type.FullName) + " Could Not Be Created.",
						"The OneClick Wizard creates every Audio Source preference itself, which needs a public " +
						"constructor that takes no parameters and runs without throwing. Creating this one failed " +
						"with " + FaceCueConsole.Value(reason) + ", so it is left out until that is fixed.",
						null);
				}
			}
			return found;
		}
	}
}
#endif
