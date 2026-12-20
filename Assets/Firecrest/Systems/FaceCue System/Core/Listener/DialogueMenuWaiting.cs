// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Which characters wait on the player while the player's response menu is open.
	/// </summary>
	/// <seealso cref="ListenerContext.WhoWaitsAtMenu"/>
	public enum DialogueMenuWaiting
	{
		/// <summary>The character whose line the menu follows waits.</summary>
		[InspectorName("The Last Speaker")]
		LastSpeaker,

		/// <summary>Every character taking part in the conversation waits, except the one choosing.</summary>
		[InspectorName("Every Participant")]
		EveryParticipant,

		/// <summary>No character waits because of the menu.</summary>
		Nobody,
	}
}
