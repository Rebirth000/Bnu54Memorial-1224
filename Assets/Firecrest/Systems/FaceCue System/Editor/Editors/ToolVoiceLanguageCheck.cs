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
	internal sealed class ToolVoiceLanguageCheck : IFaceCueSourceCheck
	{
		public Type ComponentType => typeof(FaceCueDialogueToolManager);

		public void Check(Component component, List<FaceCueSourceIssue> issues)
		{
			string tool = ToolVoiceLanguageRows.ToolOf(component);
			if (tool == null) return;
			if (VoiceLanguageWriters.Follows != VoiceLanguageFollows.OneTool) return;
			string named = VoiceLanguageWriters.FollowedTool;
			if (ToolVoiceLanguageRows.IsInstalled(named)) return;

			issues.Add(FaceCueSourceIssue.Warning("Voice Language Follows names " + named + ", which isn't in this project.")
				.WithExplanation("Followed Tool Not in the Project",
					"Voice Language Follows names " + named + ", a dialogue tool this project doesn't have, so the voice " +
					"language follows the dialogue tool running in the scene, as on Automatic.\n\n" +
					"Follow " + tool + " to have this Integration Manager set it, or pick another choice for Voice Language " +
					"Follows.")
				.WithButton("Follow " + tool, () => ToolVoiceLanguageRows.Follow(tool)));
		}
	}
}
#endif
