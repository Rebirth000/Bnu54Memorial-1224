// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The kinds of effect a dialogue tool's commands start on a character, as its Integration Manager keeps them.
	/// </summary>
	/// <seealso cref="FaceCueDialogueToolManager.KeepEffect"/>
	/// <seealso cref="FaceCueDialogueToolManager.KeepGaze"/>
	/// <seealso cref="FaceCueDialogueToolManager.ClearEffects"/>
	public enum DialogueEffectKind
	{
		/// <summary>An emotion played on the character.</summary>
		Emotion,

		/// <summary>A moment of thinking, with or without a look away.</summary>
		Thinking,

		/// <summary>A look at someone or something.</summary>
		Gaze,
	}
}
