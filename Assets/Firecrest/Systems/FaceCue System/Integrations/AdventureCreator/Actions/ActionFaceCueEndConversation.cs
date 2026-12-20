// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if FACECUE_ADVENTURE_CREATOR
using AC;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	/// <summary>
	/// The FaceCue End Conversation action: ends the conversation a FaceCue Begin Conversation action started.
	/// </summary>
	/// <remarks>
	/// It calls <see cref="FaceCueAdventureCreatorIntegrationManager.EndConversation"/> on the scene's Integration Manager,
	/// and does nothing when no such conversation is open. In a scene with no Integration Manager, one is added with the
	/// default settings, as the other FaceCue actions do.
	/// </remarks>
	[System.Serializable]
	public class ActionFaceCueEndConversation : Action
	{
		/// <inheritdoc/>
		public override ActionCategory Category => ActionCategory.ThirdParty;

		/// <inheritdoc/>
		public override string Title => "FaceCue End Conversation";

		/// <inheritdoc/>
		public override string Description => "Ends the conversation a FaceCue Begin Conversation action started.";

		/// <inheritdoc/>
		public override float Run()
		{
			FaceCueAdventureCreatorIntegrationManager.ActiveOrMade().EndConversation();
			return 0f;
		}

		/// <inheritdoc/>
		public override void Skip() => Run();
	}
}
#endif
