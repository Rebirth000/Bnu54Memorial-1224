// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if FACECUE_YARN_SPINNER
#nullable enable
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal static class YarnSpinnerRuntimeChecks
	{
		private static readonly HashSet<string> s_linesWithoutVoice = new HashSet<string>(System.StringComparer.Ordinal);
		private static readonly HashSet<DialogueRunner> s_runnersOnYarnsPresenter = new HashSet<DialogueRunner>();

		internal static void ResetForTests()
		{
			s_linesWithoutVoice.Clear();
			s_runnersOnYarnsPresenter.Clear();
		}



		internal static int WarnRunnersOnYarnsPresenter()
		{
#if UNITY_6000_6_OR_NEWER
			DialogueRunner[] runners = Object.FindObjectsByType<DialogueRunner>();
#elif UNITY_2023_1_OR_NEWER
			DialogueRunner[] runners = Object.FindObjectsByType<DialogueRunner>(FindObjectsSortMode.None);
#else
			DialogueRunner[] runners = Object.FindObjectsOfType<DialogueRunner>();
#endif
			int warned = 0;
			for (int i = 0; i < runners.Length; i++)
			{
				DialogueRunner runner = runners[i];
				bool yarns = false;
				bool faceCues = false;
				foreach (DialoguePresenterBase? presenter in runner.DialoguePresenters)
				{
					if (presenter is FaceCueVoiceOverPresenter) faceCues = true;
					else if (presenter is VoiceOverPresenter) yarns = true;
				}
				if (!yarns || faceCues || !s_runnersOnYarnsPresenter.Add(runner)) continue;
				warned++;
				FaceCueConsole.Warning(
					"Dialogue Runner " + FaceCueConsole.Value(runner.name) + " Uses Yarn Spinner's Voice Over Presenter.",
					"FaceCue follows a runner's voiced lines through the FaceCue Voice Over presenter, so this runner's lines " +
					"move no FaceCue character's mouth. Replace the presenter in the editor, from its context menu or the " +
					"FaceCue Yarn Spinner Integration Manager's inspector. A runner made while the game runs takes the change " +
					"through its prefab.",
					runner);
			}
			return warned;
		}

		internal static void WarnLineWithoutVoice(Object context, string lineId)
		{
			if (!s_linesWithoutVoice.Add(lineId ?? "")) return;
			FaceCueConsole.Warning(
				"Yarn Spinner Line " + FaceCueConsole.Value(lineId) + " Has No Voice.",
				"The FaceCue Voice Over presenter found no audio clip for this line, so the line moved on without one. " +
				"Pair a recording with the line in the Yarn Project, or leave the Voice Over presenter out of a Dialogue " +
				"Runner whose lines have no recordings.",
				context);
		}
	}
}
#endif
