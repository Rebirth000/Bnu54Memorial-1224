// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if FACECUE_ARTICY_IMPORTER
using Articy.Unity;
using Articy.Unity.Interfaces;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	/// <summary>
	/// Tells FaceCue what articy:draft's flow knows about a character's conversation: who speaks, whom a line is for, what
	/// comes next and when the player is choosing.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Put it on a FaceCue character that has lines in articy:draft, name the character's articy entity in
	/// <see cref="Entity"/>, and make it the FaceCue Brain's Dialogue State Source. A character already tagged with
	/// articy's Articy Reference component, naming its entity, needs no entity here.
	/// </para>
	/// <para>
	/// The scene needs a <see cref="FaceCueArticyIntegrationManager"/>, which follows every flow player and fills in each
	/// bridge. When the game runs without one, the first bridge makes one with the default settings.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueArticyIntegrationManager"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Articy Bridge")]
	public class FaceCueArticyBridge : FaceCueDialogueToolBridge
	{
		[Tooltip("The articy:draft entity this character plays. Its lines are this character's lines.\n\n" +
		         "Leave it empty to use the entity named by an Articy Reference on this character.")]
		[SerializeField] private ArticyRef _entity = new ArticyRef();

		[Tooltip("Lets this character's mouth follow its lines when they play on one of the Integration Manager's Shared " +
		         "Voice Sources.\n\n" +
		         "Off, the mouth stays on the character's own Audio Source, for a character whose voice always plays there.")]
		[SerializeField] private bool _followSharedVoiceSources = true;

		private FaceCueArticyIntegrationManager _manager;
		private DialogueConversation _facts;
		private bool _active;
		private bool _started;
		private object _holder;
		private bool _holderCentral;
		private ulong _entityId;
		private bool _entityResolved;

		/// <summary>
		/// The articy:draft entity this character plays, as named in the inspector.
		/// </summary>
		/// <remarks>
		/// When it names nothing, the character is matched through an Articy Reference on its object, or above it, that names
		/// an entity. Setting it takes effect from the next line.
		/// </remarks>
		public ArticyRef Entity
		{
			get => _entity;
			set
			{
				_entity = value;
				_entityResolved = false;
				if (_manager != null) _manager.ForgetBridgeLookups();
			}
		}

		/// <summary>
		/// Whether this character's mouth follows its lines when they play on one of the Integration Manager's
		/// <see cref="FaceCueArticyIntegrationManager.SharedVoiceSources"/>.
		/// </summary>
		/// <remarks>
		/// False keeps the mouth on the character's own Audio Source for every line found on a shared object, for a
		/// character whose voice always plays on its own. Changing it while a line plays takes effect from the next line.
		/// </remarks>
		public bool FollowSharedVoiceSources
		{
			get => _followSharedVoiceSources;
			set => _followSharedVoiceSources = value;
		}

		/// <summary>The Integration Manager following this bridge's lines, or null when none is running.</summary>
		public FaceCueArticyIntegrationManager Manager => _manager;

		/// <inheritdoc/>
		protected override DialogueSourceState ToolState => _active ? DialogueSourceState.Active : DialogueSourceState.Inactive;

		/// <inheritdoc/>
		protected override DialogueConversation ToolConversation => _active ? _facts : default;


		internal ulong EntityId
		{
			get
			{
				if (_entityResolved) return _entityId;
				_entityId = FindEntityId();
				_entityResolved = true;
				return _entityId;
			}
		}

		private ulong FindEntityId()
		{
			if (_entity != null && _entity.HasReference) return _entity.id;
			ArticyReference tag = GetComponentInParent<ArticyReference>();
			if (tag == null) tag = GetComponentInChildren<ArticyReference>();
			if (tag == null || tag.reference == null || !tag.reference.HasReference) return 0;
			return tag.reference.GetObject() is IEntity ? tag.reference.id : 0;
		}

		private void OnEnable()
		{
			FaceCueArticyIntegrationManager manager = FaceCueArticyIntegrationManager.Active;
			if (manager == null && _started) manager = FaceCueArticyIntegrationManager.MakeDefault();
			if (manager != null) manager.Register(this);
		}



		private void Start()
		{
			_started = true;
			if (_manager != null) return;
			FaceCueArticyIntegrationManager manager = FaceCueArticyIntegrationManager.Active
			                                         ?? FaceCueArticyIntegrationManager.MakeDefault();
			manager.Register(this);
		}

		private void OnDisable()
		{
			if (_manager != null) _manager.Unregister(this);
			ClearFacts(null);
		}

		/// <summary>
		/// Checks the inspector's upstream, and matches the character to its entity again from the next line.
		/// </summary>
		protected override void OnValidate()
		{
			base.OnValidate();
			_entityResolved = false;
		}

		internal void AttachTo(FaceCueArticyIntegrationManager manager) => _manager = manager;

		internal void Detach(FaceCueArticyIntegrationManager manager)
		{
			if (_manager != manager) return;
			_manager = null;
			ClearFacts(null);
		}



		internal bool MayHold(object holder, bool central) =>
			!_active || ReferenceEquals(_holder, holder) || central || !_holderCentral;

		internal DialogueConversationBuilder BeginLine(DialogueConversationId conversation, DialogueLineKind kind)
		{
			Builder.Begin(conversation, kind);
			return Builder;
		}

		internal void EndLine(object holder, bool central)
		{
			_facts = Builder.Build();
			_active = true;
			_holder = holder;
			_holderCentral = central;
		}

		internal bool Holds(object holder) => _active && ReferenceEquals(_holder, holder);


		internal void ClearFacts(object holder)
		{
			if (holder != null && !ReferenceEquals(_holder, holder)) return;
			_active = false;
			_facts = default;
			_holder = null;
			_holderCentral = false;
		}
	}
}
#endif
