// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Which input made a character listen, as <see cref="ListenerContext.ListeningDecidedBy"/> reports it.
	/// </summary>
	public enum ListeningInput
	{
		/// <summary>The character is not listening.</summary>
		None = 0,

		/// <summary>
		/// Your code told it to, through <see cref="FaceCueBrain.SetListeningToSpeaker(bool, FaceCueCharacter)"/>
		/// or one of its other forms.
		/// </summary>
		DirectCall = 1,

		/// <summary>The character's dialogue-state source says someone is speaking to it.</summary>
		DialogueSource = 2,
	}
}
