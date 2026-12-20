// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_ADVENTURE_CREATOR
using System;
using Firecrest.Systems.FaceCue.OneClick;
using Firecrest.Systems.FaceCue.OneClick.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	internal sealed class FaceCueAdventureCreatorOneClickSetup : IOneClickSourceSetup, IOneClickSourcePriority, IOneClickAudioPreference
	{
		public Type SourceType => typeof(FaceCueAdventureCreatorBridge);

		public int BasePriority => OneClickSourcePriorityBands.Integration;

		public int Priority => 100;

		public int EvaluateContext(OneClickSourceContext context)
		{
			if (context == null || context.Character == null) return 0;
			return FindChar(context.Character) != null ? OneClickSourcePriorityBands.Integration : 0;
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

			AC.Char character = FindChar(context.Character);
			if (character == null) return false;

			if (character.speechAudioSource != null
				&& OneClickAudioPreferences.IndexOfCandidate(context.Candidates, character.speechAudioSource) >= 0)
			{
				preferred = character.speechAudioSource;
				strength = OneClickAudioPreferenceStrength.Explicit;
				reason = "Assigned as Speech Audio Source on the Adventure Creator character.";
				return true;
			}

			AudioSource uniqueOnChar = OneClickAudioPreferences.FindUniqueCandidateOn(character.gameObject, context.Candidates);
			if (uniqueOnChar != null)
			{
				preferred = uniqueOnChar;
				strength = OneClickAudioPreferenceStrength.CoLocated;
				reason = "On the same object as the Adventure Creator character.";
				return true;
			}

			return false;
		}

		public Component SetUp(OneClickSourceSetupContext context)
		{
			GameObject root = context.CharacterRoot;
			AC.Char character = FindChar(root);
			GameObject host = character != null ? character.gameObject : root;

			var bridge = host.GetComponent<FaceCueAdventureCreatorBridge>();
			if (bridge == null) bridge = (FaceCueAdventureCreatorBridge)context.AddComponent(host, context.SourceType);

			if (character != null && character.speechAudioSource == null && context.AudioSource != null)
				AdventureCreatorSceneSetup.SetSpeechAudioSource(character, context.AudioSource, context.RecordUndo);
			return bridge;
		}

		private static AC.Char FindChar(GameObject root)
		{
			if (root == null) return null;
			AC.Char character = root.GetComponentInParent<AC.Char>();
			if (character == null) character = root.GetComponentInChildren<AC.Char>(true);
			return character;
		}
	}
}
#endif
