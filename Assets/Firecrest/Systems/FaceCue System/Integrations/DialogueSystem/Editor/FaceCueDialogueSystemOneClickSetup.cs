// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.OneClick;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	internal sealed class FaceCueDialogueSystemOneClickSetup : IOneClickSourceSetup, IOneClickSourcePriority, IOneClickAudioPreference
	{
		public Type SourceType => typeof(FaceCueDialogueSystemBridge);

		public int BasePriority => OneClickSourcePriorityBands.Integration;

		public int Priority => 100;

		public int EvaluateContext(OneClickSourceContext context)
		{
			if (context == null || context.Character == null) return 0;
			return DialogueActor.GetDialogueActorComponent(context.Character.transform) != null
				? OneClickSourcePriorityBands.Integration
				: 0;
		}

		public bool TryFindPreferredAudioSource(
			OneClickAudioPreferenceContext context,
			out AudioSource preferred,
			out OneClickAudioPreferenceStrength strength,
			out string reason)
		{
			preferred = null;
			strength = OneClickAudioPreferenceStrength.None;
			reason = null;

			if (context == null || context.Character == null || context.Candidates == null || context.Candidates.Count == 0)
				return false;

			DialogueActor actor = DialogueActor.GetDialogueActorComponent(context.Character.transform);
			if (actor == null) return false;

			if (actor.audioSource != null && ContainsCandidate(context.Candidates, actor.audioSource))
			{
				preferred = actor.audioSource;
				strength = OneClickAudioPreferenceStrength.Explicit;
				reason = "Assigned on the character's Dialogue Actor.";
				return true;
			}

			AudioSource uniqueOnActor = FindUniqueCandidateOn(actor.gameObject, context.Candidates);
			if (uniqueOnActor != null)
			{
				preferred = uniqueOnActor;
				strength = OneClickAudioPreferenceStrength.CoLocated;
				reason = "On the same object as the character's Dialogue Actor.";
				return true;
			}

			return false;
		}

		public Component SetUp(OneClickSourceSetupContext context)
		{
			GameObject root = context.CharacterRoot;
			DialogueActor actor = DialogueActor.GetDialogueActorComponent(root.transform);
			GameObject host = actor != null ? actor.gameObject : root;

			var bridge = host.GetComponent<FaceCueDialogueSystemBridge>();
			if (bridge == null) bridge = (FaceCueDialogueSystemBridge)context.AddComponent(host, context.SourceType);
			if (actor == null) actor = (DialogueActor)context.AddComponent(host, typeof(DialogueActor));


			if (actor.audioSource == null && context.AudioSource != null)
				DialogueSystemSetup.SetDialogueActorAudioSource(actor, context.AudioSource, context.RecordUndo);
			return bridge;
		}

		private static bool ContainsCandidate(IReadOnlyList<AudioSource> candidates, AudioSource target)
		{
			for (int i = 0; i < candidates.Count; i++)
				if (candidates[i] == target) return true;
			return false;
		}

		private static AudioSource FindUniqueCandidateOn(GameObject host, IReadOnlyList<AudioSource> candidates)
		{
			if (host == null) return null;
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
	}
}
#endif
