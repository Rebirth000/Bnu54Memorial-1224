// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if FACECUE_ADVENTURE_CREATOR
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	internal static class AdventureCreatorActionEditorHooks
	{
		private static FaceCueBrain s_brain;
		private static string[] s_names;

		[InitializeOnLoadMethod]
		private static void Hook() => ActionFaceCueEmotion.EditorEmotionNames = NamesFor;


		private static string[] NamesFor(FaceCueBrain brain)
		{
			if (brain == s_brain && s_names != null) return s_names;
			s_brain = brain;
			IReadOnlyList<string> declared = LibraryResolver.LoadEmotionLibrary(brain).DeclaredEmotions;
			var names = new List<string>(declared.Count);
			for (int i = 0; i < declared.Count; i++)
				if (!EmotionVocabulary.IsNeutral(declared[i])) names.Add(declared[i]);
			s_names = names.ToArray();
			return s_names;
		}
	}
}
#endif
