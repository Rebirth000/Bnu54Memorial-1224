// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if FACECUE_DIALOGUE_SYSTEM
using System.Collections;
using System.Collections.Generic;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using CharacterInfo = PixelCrushers.DialogueSystem.CharacterInfo;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	/// <summary>
	/// How the Dialogue System knows which actor a character is.
	/// </summary>
	public enum FaceCueDialogueSystemIdentity
	{
		/// <summary>The character's Dialogue Actor names it.</summary>
		[InspectorName("From Dialogue Actor")]
		DialogueActor,

		/// <summary>The actor is chosen on the bridge, for a character with no Dialogue Actor.</summary>
		[InspectorName("Chosen Here")]
		ChosenHere,
	}

	/// <summary>
	/// Tells FaceCue what the Dialogue System knows about this character's conversations: who speaks to whom, the
	/// response menu, and the lines that may come next.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Put it on the character the Dialogue System knows, beside its Dialogue Actor, and make it the FaceCue Brain's
	/// Dialogue State Source. The OneClick Wizard does both. The scene's Dialogue Manager needs a
	/// <see cref="FaceCueDialogueSystemIntegrationManager"/>, which follows every conversation and fills in each bridge.
	/// With none there, the first bridge to start adds one with the default settings.
	/// </para>
	/// <para>
	/// The bridge reports while its character is in one of the Dialogue System's conversations, or speaks or is the
	/// target of a bark. When it is in more than one at once, it reports the one where it speaks or is spoken to,
	/// otherwise the one with the latest line.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueDialogueSystemIntegrationManager"/>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Dialogue System Bridge")]
	public class FaceCueDialogueSystemBridge : FaceCueDialogueToolBridge
	{
		[Tooltip("How the Dialogue System knows which actor this character is.\n\n" +
		         "From Dialogue Actor: the Dialogue Actor on this character names it, as in the Dialogue System's own scenes.\n" +
		         "Chosen Here: pick the actor below, for a character with no Dialogue Actor.")]
		[SerializeField] private FaceCueDialogueSystemIdentity _identity = FaceCueDialogueSystemIdentity.DialogueActor;

		[Tooltip("The Dialogue Actor that names this character. Leave it empty to use the one on this object, below it or " +
		         "above it.")]
		[SerializeField] private DialogueActor _dialogueActor;

		[Tooltip("The Dialogue System actor this character plays.")]
		[ActorPopup(true)]
		[SerializeField] private string _actor;

		[Tooltip("Lets this character's mouth follow its lines when they play on one of the Integration Manager's Shared " +
		         "Voice Sources.\n\n" +
		         "Off, the mouth stays on the character's own Audio Source, for a character whose voice always plays there. " +
		         "A line played with FaceCueAudioWait is followed either way.")]
		[SerializeField] private bool _followSharedVoiceSources = true;



#pragma warning disable 0414
		[HideInInspector]
		[SerializeField] private List<string> _dismissedSetupNotes = new List<string>();
#pragma warning restore 0414

		private readonly List<Part> _parts = new List<Part>();
		private readonly List<Part> _spareParts = new List<Part>();
		private Part _primary;
		private int _order;
		private FaceCueDialogueSystemIntegrationManager _manager;
		private int _registration;
		private string _candidateName;
		private string _registeredName;



		private string _readFrom;
		private DialogueDatabase _readIn;
		private int _readActorCount = -1;
		private string _readName;


		internal sealed class Part
		{
			internal object Track;
			internal readonly DialogueConversationBuilder Builder = new DialogueConversationBuilder();
			internal DialogueConversation Facts;
			internal bool SpeaksOrIsAddressed;
			internal int Order;
		}

		/// <summary>
		/// How the Dialogue System knows which actor this character is.
		/// </summary>
		/// <remarks>
		/// Changing it while the game runs takes effect the next time the bridge is enabled.
		/// </remarks>
		public FaceCueDialogueSystemIdentity Identity
		{
			get => _identity;
			set => _identity = value;
		}

		/// <summary>
		/// The Dialogue Actor that names this character: the one assigned on the bridge, otherwise the one the Dialogue
		/// System itself would find on this object, below it or above it. Null when there is none.
		/// </summary>
		public DialogueActor DialogueActor =>
			_dialogueActor != null ? _dialogueActor : DialogueActor.GetDialogueActorComponent(transform);

		/// <summary>
		/// The name of the Dialogue System actor this character plays: its Dialogue Actor's actor, or the actor chosen on
		/// the bridge, as <see cref="Identity"/> says. Empty when none is set.
		/// </summary>
		/// <remarks>
		/// The Dialogue System can store an actor by its name or by its GUID in the dialogue database. Either way this is
		/// the actor's name in the database: the Dialogue Manager's while the game runs, and in the editor the database the
		/// scene's Dialogue Manager starts with. When that database holds no such actor, or there is none, it is the stored
		/// value as it is.
		/// </remarks>
		public string ActorName
		{
			get
			{
				string stored = StoredActor;
				if (string.IsNullOrEmpty(stored)) return string.Empty;
				DialogueDatabase database = ActorDatabase;
				int actorCount = database != null ? database.actors.Count : -1;
				if (string.Equals(stored, _readFrom) && database == _readIn && actorCount == _readActorCount) return _readName;

				Actor actor = database != null ? database.GetActor(stored) : null;
				_readName = actor != null ? actor.Name : stored;
				_readFrom = stored;
				_readIn = database;
				_readActorCount = actorCount;
				return _readName;
			}
		}


		private string StoredActor
		{
			get
			{
				if (_identity == FaceCueDialogueSystemIdentity.ChosenHere) return _actor;
				DialogueActor actor = DialogueActor;
				return actor != null ? actor.actor : null;
			}
		}



		private static DialogueDatabase ActorDatabase
		{
			get
			{
				if (!DialogueManager.hasInstance) return null;
				DialogueSystemController controller = DialogueManager.instance;
				if (controller.databaseManager != null) return controller.databaseManager.masterDatabase;
				return Application.isPlaying ? null : controller.initialDatabase;
			}
		}

		/// <summary>
		/// Whether this character's mouth follows its lines when they play on one of the Integration Manager's
		/// <see cref="FaceCueDialogueSystemIntegrationManager.SharedVoiceSources"/>.
		/// </summary>
		/// <remarks>
		/// False keeps the mouth on the character's own Audio Source for every line found on a shared object, for a
		/// character whose voice always plays on its own. A line played with the <c>FaceCueAudioWait</c> sequencer command
		/// is followed either way. Changing it while a line plays takes effect from the next line.
		/// </remarks>
		public bool FollowSharedVoiceSources
		{
			get => _followSharedVoiceSources;
			set => _followSharedVoiceSources = value;
		}

		/// <summary>
		/// The Integration Manager on the scene's Dialogue Manager, or null when there is none.
		/// </summary>
		public FaceCueDialogueSystemIntegrationManager Manager
		{
			get
			{
				if (_manager != null) return _manager;
				if (!DialogueManager.hasInstance) return null;
				_manager = DialogueManager.instance.GetComponent<FaceCueDialogueSystemIntegrationManager>();
				return _manager;
			}
		}

		/// <inheritdoc/>
		protected override DialogueSourceState ToolState =>
			_primary != null ? DialogueSourceState.Active : DialogueSourceState.Inactive;

		/// <inheritdoc/>
		protected override DialogueConversation ToolConversation => _primary != null ? _primary.Facts : default;

		private void OnEnable()
		{
			if (_identity == FaceCueDialogueSystemIdentity.ChosenHere && !string.IsNullOrEmpty(_actor))
				StartCoroutine(RegisterActorAtEndOfFrame(++_registration));
			FaceCueDialogueSystemIntegrationManager manager = Manager;
			if (manager != null) manager.Register(this);
		}



		private void Start()
		{
			if (Manager != null || !DialogueManager.hasInstance) return;
			_manager = FaceCueDialogueSystemIntegrationManager.AddDefault(DialogueManager.instance);
		}

		private void OnDisable()
		{
			UnregisterActor();
			if (_manager != null) _manager.Unregister(this);
			ClearParts();

			FaceCueVoiceFollow.Release(Character);
		}




		private IEnumerator RegisterActorAtEndOfFrame(int registration)
		{
			_candidateName = ActorName;
			CharacterInfo.RegisterCandidateActorTransform(_candidateName, transform);
			yield return new WaitForEndOfFrame();

			if (registration != _registration) yield break;
			string actorName = ActorName;
			if (actorName != _candidateName) CharacterInfo.UnregisterCandidateActorTransform(_candidateName, transform);
			_candidateName = null;
			_registeredName = actorName;
			CharacterInfo.RegisterActorTransform(actorName, transform);
		}


		private void UnregisterActor()
		{
			_registration++;
			if (!string.IsNullOrEmpty(_candidateName))
			{
				CharacterInfo.UnregisterCandidateActorTransform(_candidateName, transform);
				_candidateName = null;
			}

			string actorName = _registeredName;
			_registeredName = null;
			if (string.IsNullOrEmpty(actorName) || CharacterInfo.GetRegisteredActorTransform(actorName) != transform) return;
			CharacterInfo.UnregisterActorTransform(actorName, transform);
			ForgetInActiveConversations(actorName);
		}


		private static void ForgetInActiveConversations(string actorName)
		{
			if (!DialogueManager.isConversationActive) return;
			DialogueDatabase database = ActorDatabase;
			Actor actor = database != null ? database.GetActor(actorName) : null;
			if (actor == null) return;
			List<ActiveConversationRecord> conversations = DialogueManager.instance.activeConversations;
			for (int i = 0; i < conversations.Count; i++)
				if (conversations[i].conversationModel != null) conversations[i].conversationModel.ClearCharacterInfo(actor.id);
		}


		internal DialogueConversationBuilder BeginLine(object track)
		{
			Part part = Find(track);
			if (part == null)
			{
				part = _spareParts.Count > 0 ? TakeSpare() : new Part();
				part.Track = track;
				part.Facts = default;
				part.SpeaksOrIsAddressed = false;
				_parts.Add(part);
			}
			return part.Builder;
		}


		internal void EndLine(object track, bool speaksOrIsAddressed)
		{
			Part part = Find(track);
			if (part == null) return;
			part.Facts = part.Builder.Build();
			part.SpeaksOrIsAddressed = speaksOrIsAddressed;
			part.Order = ++_order;
			PickPrimary();
		}


		internal void Rebuild(object track, DialogueResponseMenu menu)
		{
			Part part = Find(track);
			if (part == null) return;
			part.Builder.Menu = menu;
			part.Facts = part.Builder.Build();
		}

		internal bool IsIn(object track) => Find(track) != null;


		internal DialogueConversationBuilder BuilderFor(object track) => Find(track)?.Builder;


		internal void Rebuild(object track)
		{
			Part part = Find(track);
			if (part != null) part.Facts = part.Builder.Build();
		}

		internal void Leave(object track)
		{
			for (int i = _parts.Count - 1; i >= 0; i--)
			{
				if (!ReferenceEquals(_parts[i].Track, track)) continue;
				Release(i);
			}
			PickPrimary();
		}

		internal void ClearParts()
		{
			for (int i = _parts.Count - 1; i >= 0; i--) Release(i);
			_primary = null;
		}

		private Part Find(object track)
		{
			for (int i = 0; i < _parts.Count; i++)
				if (ReferenceEquals(_parts[i].Track, track)) return _parts[i];
			return null;
		}

		private Part TakeSpare()
		{
			int last = _spareParts.Count - 1;
			Part part = _spareParts[last];
			_spareParts.RemoveAt(last);
			return part;
		}

		private void Release(int index)
		{
			Part part = _parts[index];
			_parts.RemoveAt(index);
			part.Track = null;
			part.Facts = default;
			part.Order = 0;
			_spareParts.Add(part);
		}


		private void PickPrimary()
		{
			Part best = null;
			for (int i = 0; i < _parts.Count; i++)
			{
				Part part = _parts[i];
				if (part.Order == 0) continue;
				if (best == null
				    || (part.SpeaksOrIsAddressed && !best.SpeaksOrIsAddressed)
				    || (part.SpeaksOrIsAddressed == best.SpeaksOrIsAddressed && part.Order > best.Order))
					best = part;
			}
			_primary = best;
		}
	}
}
#endif
