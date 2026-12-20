// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if FACECUE_ARTICY_IMPORTER
namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	internal static class ArticyFactRules
	{
		internal enum Addressee
		{
			Unknown,

			OtherSpeaker,
			Player,
		}


		internal static Addressee WhomFor(ulong speaker, ulong[] speakers, bool twoPerson, bool soleSpeakerTalksToPlayer,
			ulong playerEntity, out ulong other)
		{
			other = 0;
			if (!twoPerson || speaker == 0 || speakers == null) return Addressee.Unknown;
			if (speakers.Length == 2)
			{
				if (speakers[0] == speaker) other = speakers[1];
				else if (speakers[1] == speaker) other = speakers[0];
				else return Addressee.Unknown;
				return Addressee.OtherSpeaker;
			}
			if (speakers.Length == 1 && soleSpeakerTalksToPlayer && speakers[0] == speaker && speaker != playerEntity)
				return Addressee.Player;
			return Addressee.Unknown;
		}

		internal static bool ChoiceFollows(FaceCueArticyChoices rule, int validBranches, bool anyWithMenuText)
		{
			switch (rule)
			{
				case FaceCueArticyChoices.LinesWithMenuText: return anyWithMenuText;
				case FaceCueArticyChoices.SeveralBranches: return validBranches > 1;
				default: return false;
			}
		}


		internal static DialogueLineCertainty CertaintyFor(int validLines)
		{
			if (validLines == 1) return DialogueLineCertainty.Certain;
			return validLines > 1 ? DialogueLineCertainty.OneOfSeveral : DialogueLineCertainty.Unspecified;
		}
	}
}
#endif
