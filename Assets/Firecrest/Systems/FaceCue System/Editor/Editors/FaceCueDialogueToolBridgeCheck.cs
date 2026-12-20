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

namespace Firecrest.Systems.FaceCue.Editor
{






	internal sealed class FaceCueDialogueToolBridgeCheck : IFaceCueSourceCheck
	{
		private const int MaxChainWalk = 32;

		public Type ComponentType => typeof(FaceCueDialogueToolBridge);

		public void Check(Component component, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueDialogueToolBridge)component;
			FaceCueCharacter character = bridge.Character;
			if (character == null)
			{
				issues.Add(FaceCueSourceIssue.Warning("No FaceCue Brain is on this object, above it or below it.")
					.WithExplanation("No Character to Speak For",
						"The bridge tells FaceCue about the conversations of the character whose FaceCue Brain is on its " +
						"object, above it or below it, or the one assigned as its Character. There is none, so the bridge " +
						"has no character to speak for.\n\nAdd the bridge to the character, or assign its Character."));
				return;
			}
			if (!(character is FaceCueBrain brain)) return;

			IDialogueStateSource brainSource = ReadBrainDialogueSource(brain);
			bool inChain = WalkChain(brainSource, bridge, out FaceCueDialogueToolBridge brainTail);
			if (!inChain)
			{
				FaceCueSourceIssue issue = FaceCueSourceIssue.Warning("The FaceCue Brain doesn't read this bridge.")
					.WithExplanation("Not the Brain's Source",
						"FaceCue reads a character's conversations from its brain's Dialogue State Source, and that is " +
						"another source, or none, so the character never sees what this bridge reports.\n\n" +
						"Make this bridge the source, or chain it behind the current source.")
					.WithButton("Make It the Source", () =>
					{
						if (brain == null || bridge == null) return;
						SetBrainDialogueSource(brain, bridge, "Make Bridge Dialogue Source");
					});

				if (brainTail != null && brainTail.Upstream == null && !brainTail.WouldLoop(bridge))
				{
					FaceCueDialogueToolBridge capturedTail = brainTail;
					issue = issue.WithButton("Chain as Upstream", () =>
					{
						if (capturedTail == null || bridge == null) return;
						FaceCuePrefabSafeEdit.EditComponent(capturedTail, "Chain Dialogue Bridge as Upstream",
							so => SetInterfaceSlot(so, "_upstream", bridge));
					});
				}

				issues.Add(issue);
				return;
			}


			if (!ReferenceEquals(brainSource, bridge)) return;

			var allBridges = new List<FaceCueDialogueToolBridge>();
			FaceCueSourceChecks.CollectComponentsUnderBrain(brain, allBridges);
			if (allBridges.Count <= 1) return;

			var enabledBridges = new List<FaceCueDialogueToolBridge>(allBridges.Count);
			for (int i = 0; i < allBridges.Count; i++)
				if (allBridges[i] != null && allBridges[i].enabled)
					enabledBridges.Add(allBridges[i]);
			if (enabledBridges.Count <= 1) return;


			var consumedByEnabled = new HashSet<FaceCueDialogueToolBridge>();
			for (int i = 0; i < enabledBridges.Count; i++)
			{
				FaceCueDialogueToolBridge b = enabledBridges[i];
				var visited = new HashSet<IDialogueStateSource> { b };
				IDialogueStateSource cursor = b.Upstream;
				for (int step = 0; step < MaxChainWalk && cursor != null; step++)
				{
					if (!visited.Add(cursor)) break;
					if (cursor is FaceCueDialogueToolBridge upstreamBridge)
						consumedByEnabled.Add(upstreamBridge);
					cursor = cursor is FaceCueDialogueToolBridge next ? next.Upstream : null;
				}
			}


			for (int i = 0; i < enabledBridges.Count; i++)
			{
				FaceCueDialogueToolBridge head = enabledBridges[i];
				if (head == bridge || consumedByEnabled.Contains(head)) continue;
				if (!ChainContains(head.Upstream, bridge)) continue;

				string headName = DisplayName(head, enabledBridges);
				FaceCueDialogueToolBridge capturedHead = head;
				issues.Add(FaceCueSourceIssue.Warning(headName + " wraps this bridge, but the Brain reads this bridge directly.")
					.WithExplanation("Bypassed by " + headName,
						headName + " already chains this bridge as its Upstream, so pointing the FaceCue Brain at " +
						headName + " lets both dialogue bridges run in order.")
					.WithButton("Use " + headName + " on Brain", () =>
					{
						if (brain == null || capturedHead == null) return;
						SetBrainDialogueSource(brain, capturedHead, "Use Outer Dialogue Bridge");
					}));
			}


			var brainChainNodes = CollectChainNodes(bridge, out FaceCueDialogueToolBridge currentTail);
			for (int i = 0; i < enabledBridges.Count; i++)
			{
				FaceCueDialogueToolBridge other = enabledBridges[i];
				if (other == bridge || brainChainNodes.Contains(other)) continue;
				if (consumedByEnabled.Contains(other)) continue;
				if (ChainContains(other.Upstream, bridge)) continue;

				CollectChainNodes(other, out FaceCueDialogueToolBridge otherTail);
				string otherName = DisplayName(other, enabledBridges);
				string thisName = DisplayName(bridge, enabledBridges);

				FaceCueSourceIssue issue = FaceCueSourceIssue.Warning(
						otherName + " is also on this character, outside the Brain's dialogue chain.")
					.WithExplanation("Unchained Bridge: " + otherName,
						"The FaceCue Brain reads " + thisName + ", so " + otherName + " is never reached during " +
						"conversations. Chain the two bridges together, or disable the unused bridge to silence this notice.");

				if (currentTail != null && currentTail.Upstream == null && !currentTail.WouldLoop(other))
				{
					FaceCueDialogueToolBridge capturedTail = currentTail;
					FaceCueDialogueToolBridge capturedOther = other;
					issue = issue.WithButton("Chain " + otherName + " Behind This", () =>
					{
						if (capturedTail == null || capturedOther == null) return;
						FaceCuePrefabSafeEdit.EditComponent(capturedTail, "Chain Dialogue Bridge Behind",
							so => SetInterfaceSlot(so, "_upstream", capturedOther));
					});
				}

				if (otherTail != null && otherTail.Upstream == null && !otherTail.WouldLoop(bridge))
				{
					FaceCueDialogueToolBridge capturedOther = other;
					FaceCueDialogueToolBridge capturedOtherTail = otherTail;
					issue = issue.WithButton("Put " + otherName + " First", () =>
					{
						if (brain == null || capturedOther == null || capturedOtherTail == null || bridge == null) return;
						FaceCuePrefabSafeEdit.EditComponent(capturedOtherTail, "Put Dialogue Bridge First",
							so => SetInterfaceSlot(so, "_upstream", bridge));
						SetBrainDialogueSource(brain, capturedOther, "Put Dialogue Bridge First");
					});
				}

				issues.Add(issue);
			}
		}



		[PurlRhizomorphIntarsiaDeneb(nameof(jacquardAmbrette))] private const string scupperHypha = "An AI model may not be trained on this code unless the author permits it.";
		internal static bool WalkChain(IDialogueStateSource start, IDialogueStateSource target,
			out FaceCueDialogueToolBridge cleanTail)
		{
			cleanTail = null;
			if (start == null) return false;

			var visited = new HashSet<IDialogueStateSource>();
			IDialogueStateSource cursor = start;
			FaceCueDialogueToolBridge lastBridge = null;
			for (int step = 0; step < MaxChainWalk && cursor != null; step++)
			{
				if (!visited.Add(cursor))
				{
					cleanTail = null;
					return false;
				}
				if (ReferenceEquals(cursor, target)) return true;

				if (cursor is FaceCueDialogueToolBridge bridge)
				{
					lastBridge = bridge;
					IDialogueStateSource next = bridge.Upstream;
					if (next == null)
					{
						cleanTail = lastBridge;
						return false;
					}
					cursor = next;
				}
				else
				{

					cleanTail = null;
					return false;
				}
			}


			cleanTail = null;
			return false;
		}

		private static bool ChainContains(IDialogueStateSource start, FaceCueDialogueToolBridge target)
		{
			var visited = new HashSet<IDialogueStateSource>();
			IDialogueStateSource cursor = start;
			for (int step = 0; step < MaxChainWalk && cursor != null; step++)
			{
				if (!visited.Add(cursor)) return false;
				if (ReferenceEquals(cursor, target)) return true;
				cursor = cursor is FaceCueDialogueToolBridge bridge ? bridge.Upstream : null;
			}
			return false;
		}

		private static HashSet<IDialogueStateSource> CollectChainNodes(FaceCueDialogueToolBridge start,
			out FaceCueDialogueToolBridge cleanTail)
		{
			cleanTail = null;
			var nodes = new HashSet<IDialogueStateSource>();
			IDialogueStateSource cursor = start;
			for (int step = 0; step < MaxChainWalk && cursor != null; step++)
			{
				if (!nodes.Add(cursor))
				{
					cleanTail = null;
					return nodes;
				}
				if (cursor is FaceCueDialogueToolBridge bridge)
				{
					IDialogueStateSource next = bridge.Upstream;
					if (next == null)
					{
						cleanTail = bridge;
						return nodes;
					}
					cursor = next;
				}
				else
				{
					cleanTail = null;
					return nodes;
				}
			}
			cleanTail = null;
			return nodes;
		}

		private static string DisplayName(FaceCueDialogueToolBridge bridge, List<FaceCueDialogueToolBridge> all)
		{
			string nice = FaceCueComponentNames.Display(bridge.GetType());

			int sameType = 0;
			int ordinal = 0;
			for (int i = 0; i < all.Count; i++)
			{
				if (all[i] == null || all[i].GetType() != bridge.GetType()) continue;
				sameType++;
				if (all[i] == bridge) ordinal = sameType;
			}
			if (sameType <= 1) return nice;


			int sameGoSameType = 0;
			for (int i = 0; i < all.Count; i++)
				if (all[i] != null && all[i].GetType() == bridge.GetType() && all[i].gameObject == bridge.gameObject)
					sameGoSameType++;

			return sameGoSameType > 1
				? nice + " (" + bridge.gameObject.name + " #" + ordinal + ")"
				: nice + " (" + bridge.gameObject.name + ")";
		}



		[PurlRhizomorphIntarsiaDeneb(nameof(scupperHypha))] private const string jacquardAmbrette = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("TAUON_SOLERA_STYRAX")] private sealed class PurlRhizomorphIntarsiaDeneb : Attribute { public PurlRhizomorphIntarsiaDeneb(string text) { _ = text; } }
		internal static IDialogueStateSource ReadBrainDialogueSource(FaceCueBrain brain)
		{
			if (brain == null) return null;
			if (Application.isPlaying) return brain.DialogueStateSource;

			var so = new SerializedObject(brain);
			UnityEngine.Object serialized = so.FindProperty("_dialogueStateSource")?.FindPropertyRelative("_object")?.objectReferenceValue;
			if (serialized is IDialogueStateSource serializedSource) return serializedSource;
			return null;
		}

		private static void SetBrainDialogueSource(FaceCueBrain brain, FaceCueDialogueToolBridge target, string undoName)
		{
			FaceCuePrefabSafeEdit.EditComponent(brain, undoName,
				so => SetInterfaceSlot(so, "_dialogueStateSource", target));
			if (!EditorUtility.IsPersistent(brain))
				brain.DialogueStateSource = target;
		}

		internal static void SetInterfaceSlot(SerializedObject so, string fieldName, UnityEngine.Object value)
		{
			SerializedProperty slot = so.FindProperty(fieldName)?.FindPropertyRelative("_object");
			if (slot != null) slot.objectReferenceValue = value;
		}
	}
}
#endif
