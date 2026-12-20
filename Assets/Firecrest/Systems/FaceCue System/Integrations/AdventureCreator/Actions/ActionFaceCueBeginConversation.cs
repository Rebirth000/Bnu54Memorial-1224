// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if FACECUE_ADVENTURE_CREATOR
using AC;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	/// <summary>
	/// The FaceCue Begin Conversation action: every line from here on belongs to one conversation, until a FaceCue End
	/// Conversation action.
	/// </summary>
	/// <remarks>
	/// It calls <see cref="FaceCueAdventureCreatorIntegrationManager.BeginConversation"/> on the scene's Integration
	/// Manager. In a scene with none, one is added with the default settings, as the other FaceCue actions do.
	/// </remarks>
	[System.Serializable]
	public class ActionFaceCueBeginConversation : Action
	{
		/// <summary>
		/// A name for the conversation, so the same conversation keeps the same value each time it starts. Empty gives
		/// each start a value of its own.
		/// </summary>
		public string conversationName = string.Empty;

		/// <inheritdoc/>
		public override ActionCategory Category => ActionCategory.ThirdParty;

		/// <inheritdoc/>
		public override string Title => "FaceCue Begin Conversation";

		/// <inheritdoc/>
		public override string Description =>
			"Every line from here on belongs to one conversation for FaceCue, until a FaceCue End Conversation action.";

		/// <inheritdoc/>
		public override float Run()
		{
			FaceCueAdventureCreatorIntegrationManager.ActiveOrMade().BeginConversation(conversationName);
			return 0f;
		}

		/// <inheritdoc/>
		public override void Skip() => Run();

#if UNITY_EDITOR
		/// <inheritdoc/>
		public override void ShowGUI()
		{
			conversationName = EditorGUILayout.TextField(new GUIContent("Conversation name:",
				"A name for this conversation, so it keeps the same identity each time it starts. Leave it empty for a " +
				"new one each time."), conversationName);
		}

		/// <inheritdoc/>
		public override string SetLabel() => conversationName;
#endif
	}
}
#endif
