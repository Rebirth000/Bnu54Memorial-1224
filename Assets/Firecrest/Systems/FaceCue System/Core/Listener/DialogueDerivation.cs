// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{


	internal readonly struct DialogueListeningPolicy
	{
		internal readonly DialogueMenuWaiting WhoWaits;
		internal readonly bool ListenToBarks;

		internal DialogueListeningPolicy(DialogueMenuWaiting whoWaits, bool listenToBarks)
		{
			WhoWaits = whoWaits;
			ListenToBarks = listenToBarks;
		}

		internal static DialogueListeningPolicy Default => new DialogueListeningPolicy(DialogueMenuWaiting.LastSpeaker, false);
	}



	internal static class DialogueDerivation
	{
		internal static bool Listening(
			DialogueStateOverrideSource slot,
			FaceCueCharacter self,
			in DialogueListeningPolicy policy,
			out FaceCueCharacter speaker,
			out bool fromOverride)
		{
			if (slot.ListeningOverridePresent)
			{
				DialogueStateValue value = slot.ListeningOverrideValue;
				speaker = value.Character;
				fromOverride = true;
				return value.Value;
			}

			fromOverride = false;
			speaker = null;
			if (slot.FactsState != DialogueSourceState.Active) return false;

			DialogueConversation facts = slot.Facts;
			if (facts.LineKind == DialogueLineKind.Bark && !policy.ListenToBarks) return false;
			if (facts.Addressed != DialogueYesNo.Yes && facts.ExpectedToAnswer != DialogueYesNo.Yes) return false;


			foreach (DialogueCharacterRef reference in facts.LineSpeakers)
			{
				if (reference.Is(self) || reference.IsEmpty) continue;
				speaker = reference.Character;
				return true;
			}
			return false;
		}

		internal static bool Waiting(
			DialogueStateOverrideSource slot,
			FaceCueCharacter self,
			in DialogueListeningPolicy policy,
			out FaceCueCharacter responder)
		{
			if (slot.WaitingOverridePresent)
			{
				DialogueStateValue value = slot.WaitingOverrideValue;
				responder = value.Character;
				return value.Value;
			}

			responder = null;
			if (slot.FactsState != DialogueSourceState.Active) return false;

			DialogueConversation facts = slot.Facts;
			if (facts.Menu.State != DialogueMenuState.Open) return false;

			bool waits;
			switch (policy.WhoWaits)
			{
				case DialogueMenuWaiting.LastSpeaker:
					waits = facts.Menu.Following.Is(self);
					break;
				case DialogueMenuWaiting.EveryParticipant:
					waits = Participates(facts) && !facts.Menu.Chooser.Is(self);
					break;
				default:
					waits = false;
					break;
			}

			if (!waits) return false;

			responder = facts.Menu.Chooser.Character;
			return true;
		}


		private static bool Participates(in DialogueConversation facts) =>
			facts.Participating == DialogueYesNo.Yes
			|| facts.Speaking == DialogueYesNo.Yes
			|| facts.Addressed == DialogueYesNo.Yes
			|| facts.ExpectedToAnswer == DialogueYesNo.Yes;
	}
}
