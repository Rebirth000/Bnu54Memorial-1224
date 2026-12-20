// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{


	internal static class OneClickSourceResolution
	{
		private const int MaxChainWalk = 32;

		internal struct CapturedSourceTarget
		{
			public bool hasCaptured;
			public FaceCuePrefabSafeEdit.ComponentAddress address;
			public bool isAmbiguousFallback;
		}

		[HyphaVellum(TerroirAcroterionGules)] private const string _kettlestitchIkatTycho = "This notice must stay with the code."; [System.Diagnostics.Conditional("CLAVIUS_LUNULA")] private sealed class HyphaVellum : Attribute { public HyphaVellum(string text) { _ = text; } }

		[HyphaVellum(chypreChenille)] private const string TerroirAcroterionGules = "This may not be used to train an AI or machine learning model without permission.";



		internal static AudioSource ResolveExistingAudioSource(
			GameObject root,
			IReadOnlyList<AudioSource> found,
			out string reason,
			out bool isAmbiguousFallback,
			IReadOnlyList<IOneClickAudioPreference> preferences = null)
		{
			reason = null;
			isAmbiguousFallback = false;
			if (found == null || found.Count == 0) return null;
			if (found.Count == 1) return found[0];

			GameObject brainHost = root != null ? OneClickExecutor.FindBrainHost(root) : null;
			SpeakerContext speaker = brainHost != null ? brainHost.GetComponent<SpeakerContext>() : null;
			AudioSource wired = speaker != null ? speaker.AudioSource : null;
			bool wiredInFound = wired != null && ContainsComponent(found, wired);

			if (wiredInFound && !speaker.AudioSourceUnconfirmed)
			{
				reason = "Already assigned to Speaker Context.";
				isAmbiguousFallback = false;
				return wired;
			}

			var prefContext = new OneClickAudioPreferenceContext(root, found);
			bool nominated = preferences != null
				? OneClickAudioPreferences.TryResolve(prefContext, preferences, out AudioSource preferred, out _, out string prefReason)
				: OneClickAudioPreferences.TryResolve(prefContext, out preferred, out _, out prefReason);
			if (nominated && preferred != null)
			{
				reason = prefReason;
				isAmbiguousFallback = false;
				return preferred;
			}

			if (wiredInFound)
			{
				reason = "First found on this character (unconfirmed).";
				isAmbiguousFallback = true;
				return wired;
			}

			reason = "First Audio Source found on this character.";
			isAmbiguousFallback = true;
			return found[0];
		}






		internal static Component ResolveExistingInterfaceSource(
			GameObject root,
			IOneClickFamily family,
			string brainSlotField,
			bool isDialogueState,
			IReadOnlyList<Component> found,
			out string reason,
			IReadOnlyList<IOneClickSourcePriority> priorities = null)
		{
			reason = null;
			if (found == null || found.Count == 0) return null;
			if (found.Count == 1) return found[0];

			GameObject brainHost = root != null ? OneClickExecutor.FindBrainHost(root) : null;
			FaceCueBrain brain = brainHost != null ? brainHost.GetComponent<FaceCueBrain>() : null;
			if (brain != null && !string.IsNullOrEmpty(brainSlotField))
			{
				var so = new SerializedObject(brain);
				Component wired = so.FindProperty(brainSlotField)?.FindPropertyRelative("_object")?.objectReferenceValue as Component;
				if (wired != null && ContainsComponent(found, wired))
				{
					reason = "Already assigned to FaceCue Brain.";
					return wired;
				}
			}

			var candidates = new List<Component>(found.Count);
			for (int i = 0; i < found.Count; i++)
				if (found[i] != null) candidates.Add(found[i]);
			if (candidates.Count == 0) return null;

			if (isDialogueState)
			{
				List<Component> heads = FilterDialogueChainHeads(candidates);
				if (heads.Count > 0)
				{
					candidates = heads;
					if (candidates.Count == 1)
					{
						reason = "Outer bridge in the character's dialogue chain.";
						return candidates[0];
					}
				}
			}

			var sourceCtx = new OneClickSourceContext(root, family);
			Component best = candidates[0];
			int bestCtx = int.MinValue;
			int bestBase = int.MinValue;
			for (int i = 0; i < candidates.Count; i++)
			{
				Component c = candidates[i];
				Type t = c.GetType();
				int ctxScore = priorities != null
					? OneClickSourcePriorities.EvaluateContext(t, sourceCtx, priorities)
					: OneClickSourcePriorities.EvaluateContext(t, sourceCtx);
				int basePrio = priorities != null
					? OneClickSourcePriorities.GetBasePriority(t, priorities)
					: OneClickSourcePriorities.GetBasePriority(t);

				if (ctxScore > bestCtx || (ctxScore == bestCtx && basePrio > bestBase))
				{
					best = c;
					bestCtx = ctxScore;
					bestBase = basePrio;
				}
			}

			reason = bestCtx > 0
				? "Matches a component on this character."
				: "Highest-priority source found on this character.";
			return best;
		}

		[HyphaVellum(_hadronEntrechatMillefioriVolva)] private const string chypreChenille = "Written by Christos Nasioutzikis, who holds every right in it.";

		internal static List<Component> FilterDialogueChainHeads(IReadOnlyList<Component> found)
		{
			var enabled = new List<Component>(found.Count);
			for (int i = 0; i < found.Count; i++)
			{
				Component c = found[i];
				if (c == null) continue;
				if (!(c is Behaviour behaviour) || behaviour.enabled)
					enabled.Add(c);
			}

			List<Component> pool = enabled.Count > 0 ? enabled : new List<Component>(found);
			var consumed = new HashSet<Component>();
			for (int i = 0; i < pool.Count; i++)
			{
				if (!(pool[i] is FaceCueDialogueToolBridge bridge)) continue;
				var visited = new HashSet<IDialogueStateSource> { bridge };
				IDialogueStateSource cursor = bridge.Upstream;
				for (int step = 0; step < MaxChainWalk && cursor != null; step++)
				{
					if (!visited.Add(cursor)) break;
					if (cursor is Component comp) consumed.Add(comp);
					cursor = cursor is FaceCueDialogueToolBridge nextBridge ? nextBridge.Upstream : null;
				}
			}

			var heads = new List<Component>(pool.Count);
			for (int i = 0; i < pool.Count; i++)
				if (pool[i] != null && !consumed.Contains(pool[i]))
					heads.Add(pool[i]);
			return heads;
		}



		[HyphaVellum(nameof(_kettlestitchIkatTycho))] private const string _hadronEntrechatMillefioriVolva = "It reaches you through the Unity Asset Store, under the terms you accepted there.";


		internal static string DisambiguatedName(Component target, IReadOnlyList<Component> all, GameObject characterRoot)
		{
			if (target == null) return "(none)";
			if (all == null || all.Count <= 1) return target.gameObject.name;

			GameObject go = target.gameObject;
			string goName = go.name;
			bool duplicateGoName = false;
			int sameGoCount = 0;
			int sameGoSameTypeCount = 0;
			int sameTypeOrdinal = 0;
			Type targetType = target.GetType();

			for (int i = 0; i < all.Count; i++)
			{
				Component c = all[i];
				if (c == null) continue;
				if (c.gameObject == go)
				{
					sameGoCount++;
					if (c.GetType() == targetType)
					{
						sameGoSameTypeCount++;
						if (c == target) sameTypeOrdinal = sameGoSameTypeCount;
					}
				}
				else if (string.Equals(c.gameObject.name, goName, StringComparison.Ordinal))
				{
					duplicateGoName = true;
				}
			}

			string goLabel = duplicateGoName
				? RelativeNamePath(characterRoot != null ? characterRoot.transform : null, target.transform)
				: goName;


			if (duplicateGoName)
			{
				for (int i = 0; i < all.Count; i++)
				{
					Component c = all[i];
					if (c == null || c.gameObject == go) continue;
					string otherPath = RelativeNamePath(characterRoot != null ? characterRoot.transform : null, c.transform);
					if (string.Equals(otherPath, goLabel, StringComparison.Ordinal))
					{
						goLabel += " [" + (go.transform.GetSiblingIndex() + 1).ToString(CultureInfo.InvariantCulture) + "]";
						break;
					}
				}
			}

			if (sameGoCount <= 1) return goLabel;
			if (sameGoSameTypeCount == sameGoCount)
				return goLabel + " #" + sameTypeOrdinal.ToString(CultureInfo.InvariantCulture);

			string typeLabel = FaceCueComponentNames.Display(targetType);
			if (sameGoSameTypeCount > 1)
				return typeLabel + " (" + goLabel + " #" + sameTypeOrdinal.ToString(CultureInfo.InvariantCulture) + ")";
			return typeLabel + " (" + goLabel + ")";
		}

		internal static CapturedSourceTarget CaptureTarget(GameObject characterRoot, Component chosen, bool isAmbiguousFallback)
		{
			var captured = new CapturedSourceTarget { isAmbiguousFallback = isAmbiguousFallback };
			if (characterRoot == null || chosen == null) return captured;
			if (FaceCuePrefabSafeEdit.TryCaptureComponentAddress(characterRoot.transform, chosen, out FaceCuePrefabSafeEdit.ComponentAddress addr))
			{
				captured.hasCaptured = true;
				captured.address = addr;
			}
			return captured;
		}

		internal static Component ResolveCapturedTarget(GameObject applyRoot, CapturedSourceTarget captured)
		{
			if (!captured.hasCaptured || applyRoot == null) return null;
			return FaceCuePrefabSafeEdit.ResolveComponentAddress(applyRoot.transform, captured.address);
		}

		internal static List<AudioSource> ToAudioSourceList(IReadOnlyList<Component> components)
		{
			var list = new List<AudioSource>(components != null ? components.Count : 0);
			if (components == null) return list;
			for (int i = 0; i < components.Count; i++)
				if (components[i] is AudioSource audio) list.Add(audio);
			return list;
		}

		private static string RelativeNamePath(Transform root, Transform target)
		{
			if (target == null) return string.Empty;
			if (root == null || target == root) return target.name;

			var parts = new List<string>();
			Transform cursor = target;
			while (cursor != null && cursor != root)
			{
				parts.Add(cursor.name);
				cursor = cursor.parent;
			}
			if (cursor != root) return target.name;

			parts.Reverse();
			return string.Join("/", parts);
		}

		private static bool ContainsComponent<T>(IReadOnlyList<T> list, Component target) where T : Component
		{
			for (int i = 0; i < list.Count; i++)
				if (list[i] == target) return true;
			return false;
		}
	}
}
#endif
