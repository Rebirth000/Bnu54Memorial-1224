// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if FACECUE_NANINOVEL
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	/// <summary>
	/// Lets a FaceCue character speak in Naninovel, and tells FaceCue what Naninovel knows about its conversation.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Put it on the FaceCue character's prefab that Naninovel uses as a generic actor, or on a character in the scene
	/// that takes part in dialogue mode, and make it the FaceCue Brain's Dialogue State Source. The OneClick Wizard does
	/// both. Whenever the character speaks a line, its mouth follows the voice wherever Naninovel plays it.
	/// </para>
	/// <para>
	/// The scene needs a <see cref="FaceCueNaninovelIntegrationManager"/>, which follows every line and fills in each
	/// bridge. When the game runs without one, the first bridge makes one with the default settings.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueNaninovelIntegrationManager"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Naninovel Bridge")]
	public class FaceCueNaninovelBridge : FaceCueDialogueToolBridge
	{
		private FaceCueNaninovelIntegrationManager _manager;
		private DialogueConversation _facts;
		private bool _active;
		private bool _started;

		/// <summary>
		/// The Integration Manager following this bridge's lines, or null when none is running.
		/// </summary>
		public FaceCueNaninovelIntegrationManager Manager => _manager;

		/// <inheritdoc/>
		protected override DialogueSourceState ToolState => _active ? DialogueSourceState.Active : DialogueSourceState.Inactive;

		/// <inheritdoc/>
		protected override DialogueConversation ToolConversation => _active ? _facts : default;

		private void OnEnable()
		{
			FaceCueNaninovelIntegrationManager manager = FaceCueNaninovelIntegrationManager.Active;
			if (manager == null && _started) manager = FaceCueNaninovelIntegrationManager.MakeDefault();
			if (manager != null) manager.Register(this);
		}



		private void Start()
		{
			_started = true;
			if (_manager != null) return;
			FaceCueNaninovelIntegrationManager manager = FaceCueNaninovelIntegrationManager.Active
			                                             ?? FaceCueNaninovelIntegrationManager.MakeDefault();
			manager.Register(this);
		}

		private void OnDisable()
		{
			if (_manager != null) _manager.Unregister(this);
			ClearFacts();
			FaceCueVoiceFollow.Release(Character);
		}

		internal void AttachTo(FaceCueNaninovelIntegrationManager manager) => _manager = manager;

		internal void Detach(FaceCueNaninovelIntegrationManager manager)
		{
			if (_manager != manager) return;
			_manager = null;
			ClearFacts();
		}


		internal DialogueConversationBuilder BeginLine(DialogueConversationId conversation, DialogueLineKind kind)
		{
			Builder.Begin(conversation, kind);
			return Builder;
		}

		internal void EndLine()
		{
			_facts = Builder.Build();
			_active = true;
		}


		internal void RebuildLine() => _facts = Builder.Build();


		internal DialogueConversationBuilder LineBuilder => Builder;

		internal bool IsActive => _active;

		internal void ClearFacts()
		{
			_active = false;
			_facts = default;
		}
	}
}
#endif
