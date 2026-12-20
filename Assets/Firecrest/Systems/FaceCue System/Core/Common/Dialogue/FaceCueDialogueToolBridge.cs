// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The base of a dialogue tool's bridge: the component on a character that tells FaceCue what the tool knows about
	/// the character's conversation.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Derive from it to connect a dialogue tool. Report what the tool knows through <see cref="ToolState"/> and
	/// <see cref="ToolConversation"/>, built with <see cref="Builder"/> when a line starts, and assign the bridge to the
	/// character's <see cref="FaceCueBrain.DialogueStateSource"/>. FaceCue reads <see cref="State"/> and
	/// <see cref="PrimaryConversation"/>, which this base answers.
	/// </para>
	/// <para>
	/// A bridge can pass on another source's facts, its <see cref="Upstream"/>, such as a second dialogue tool's bridge
	/// on the same character. While the upstream is Active, the bridge reports everything the upstream reports, facts
	/// it leaves unknown included. Otherwise it reports its own tool's facts. A chain that would lead back to the
	/// bridge is refused.
	/// </para>
	/// <para>
	/// Its inspector draws the rows every bridge shares, then the derived class's own fields. A derived class's editor
	/// can draw its rows itself by deriving from the bridge's editor.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// public class MyToolBridge : FaceCueDialogueToolBridge
	/// {
	///     private DialogueConversation _conversation;
	///     private bool _inConversation;
	///
	///     protected override DialogueSourceState ToolState =>
	///         _inConversation ? DialogueSourceState.Active : DialogueSourceState.Inactive;
	///
	///     protected override DialogueConversation ToolConversation => _conversation;
	///
	///     // call it from your dialogue tool when a line starts
	///     public void OnLineStarted(DialogueConversationId conversation, GameObject speaker)
	///     {
	///         _inConversation = true;
	///         Builder.Begin(conversation, DialogueLineKind.Conversation);
	///         DialogueCharacterRef speakerRef = DialogueCharacterRef.Resolve(speaker);
	///         Builder.AddLineSpeaker(speakerRef);
	///         Builder.Speaking = speakerRef.Is(Character) ? DialogueYesNo.Yes : DialogueYesNo.No;
	///         _conversation = Builder.Build();
	///     }
	/// }
	/// </code>
	/// </example>
	/// <seealso cref="FaceCueDialogueToolManager"/>
	/// <seealso cref="IDialogueStateSource"/>
	public abstract class FaceCueDialogueToolBridge : MonoBehaviour, IDialogueStateSource
	{
		[BetelgeuseFomalhautTourbillon(FingerfehlerBinnacleFrit)] private const string SillageOudJesses = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("RIGEL_BINNACLE_BALLONNE")] private sealed class BetelgeuseFomalhautTourbillon : System.Attribute { public BetelgeuseFomalhautTourbillon(string text) { _ = text; } }
		private const int MaxChainLength = 32;

		[Tooltip("The FaceCue character this bridge speaks for. Leave it empty to use the FaceCue Brain on this " +
		         "object, above it or below it.")]
		[SerializeField] private FaceCueCharacter _character;

		[Tooltip("Another source of conversation facts for this character, such as a second dialogue tool's bridge.\n\n" +
		         "While it has something to say, this bridge passes on everything it reports. Otherwise this bridge " +
		         "reports its own dialogue tool's view. Leave it empty when one dialogue tool drives this character.")]
		[SerializeField] private InterfaceReference<IDialogueStateSource> _upstream = new InterfaceReference<IDialogueStateSource>();

		private readonly DialogueConversationBuilder _builder = new DialogueConversationBuilder();
		private FaceCueCharacter _resolvedCharacter;
		private IDialogueStateSource _runtimeUpstream;
		private bool _reading;

		/// <summary>
		/// The FaceCue character this bridge speaks for: the one assigned in the inspector, otherwise the first found on
		/// this object, then above it, then below it. Null when there is none.
		/// </summary>
		/// <remarks>Readable in the editor as well as while the game runs.</remarks>
		public FaceCueCharacter Character
		{
			get
			{
				if (_character != null) return _character;
				if (Application.isPlaying && _resolvedCharacter != null) return _resolvedCharacter;
				FaceCueCharacter found = GetComponentInParent<FaceCueCharacter>();
				if (found == null) found = GetComponentInChildren<FaceCueCharacter>();
				if (Application.isPlaying) _resolvedCharacter = found;
				return found;
			}
		}

		/// <summary>
		/// The source whose facts this bridge passes on while it is Active, or null for none.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Assigning a source whose own upstreams lead back to this bridge is refused with a setup warning, and the
		/// upstream stays as it was. Assigning this bridge itself is refused the same way.
		/// </para>
		/// <para>
		/// A destroyed upstream reads as null. Assigning takes effect at once, also while the game runs.
		/// </para>
		/// </remarks>
		public IDialogueStateSource Upstream
		{
			get => ResolveUpstream();
			set
			{
				if (value is Object unityObject && unityObject == null) value = null;
				if (value != null && WouldLoop(value))
				{
					WarnLoop(value);
					return;
				}

				bool savable = value is Object;
				_upstream.Value = savable ? value : null;
				_runtimeUpstream = savable ? null : value;
			}
		}

		/// <summary>
		/// Whether the bridge has anything to say right now: Active while its upstream is Active, otherwise its own
		/// dialogue tool's <see cref="ToolState"/>.
		/// </summary>
		public DialogueSourceState State
		{
			get
			{
				if (_reading) return DialogueSourceState.Inactive;
				_reading = true;
				try
				{
					return ActiveUpstream() != null ? DialogueSourceState.Active : ToolState;
				}
				finally
				{
					_reading = false;
				}
			}
		}

		/// <summary>
		/// The facts of the character's conversation: the upstream's while it is Active, otherwise the bridge's own
		/// dialogue tool's <see cref="ToolConversation"/>.
		/// </summary>
		/// <remarks>
		/// The upstream's facts are passed on whole, the ones it leaves unknown included, so one line's facts never
		/// mix two dialogue tools' views.
		/// </remarks>
		public DialogueConversation PrimaryConversation
		{
			get
			{
				if (_reading) return default;
				_reading = true;
				try
				{
					IDialogueStateSource upstream = ActiveUpstream();
					return upstream != null ? upstream.PrimaryConversation : ToolConversation;
				}
				finally
				{
					_reading = false;
				}
			}
		}

		/// <summary>
		/// Whether the bridge's own dialogue tool has anything to say right now about the character.
		/// </summary>
		/// <remarks>
		/// Read every frame while no upstream is Active, so return it cheaply and without side effects. Return
		/// <see cref="DialogueSourceState.Active"/> while the character is in one of the tool's conversations, or
		/// speaks a bark, and <see cref="DialogueSourceState.Inactive"/> otherwise.
		/// </remarks>
		protected abstract DialogueSourceState ToolState { get; }

		/// <summary>
		/// The facts the bridge's own dialogue tool knows about the character's conversation, read while
		/// <see cref="ToolState"/> is Active and no upstream is.
		/// </summary>
		/// <remarks>
		/// Read every frame, so build the value when a line starts, with <see cref="Builder"/>, and return the same
		/// value until the next line. When the character is in more than one of the tool's conversations, return the
		/// one where it speaks or is spoken to, otherwise the one it joined last.
		/// </remarks>
		protected abstract DialogueConversation ToolConversation { get; }

		/// <summary>
		/// A builder kept for this bridge, for building <see cref="ToolConversation"/> without creating garbage.
		/// </summary>
		/// <seealso cref="DialogueConversationBuilder"/>
		protected DialogueConversationBuilder Builder => _builder;

		/// <summary>
		/// Checks the inspector's upstream for a chain that leads back to this bridge, and clears it if it does.
		/// </summary>
		/// <remarks>
		/// A class that overrides it calls this base version first.
		/// </remarks>
		protected virtual void OnValidate() => RefuseSerializedLoop();

		/// <summary>
		/// Checks the scene's upstream for a chain that leads back to this bridge, and clears it if it does.
		/// </summary>
		/// <remarks>
		/// A class that overrides it calls this base version first.
		/// </remarks>
		protected virtual void Awake() => RefuseSerializedLoop();

		[BetelgeuseFomalhautTourbillon(nameof(SillageOudJesses))] private const string FingerfehlerBinnacleFrit = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		private IDialogueStateSource ActiveUpstream()
		{
			IDialogueStateSource upstream = ResolveUpstream();
			return upstream != null && upstream.State == DialogueSourceState.Active ? upstream : null;
		}


		private IDialogueStateSource ResolveUpstream()
		{
			if (_runtimeUpstream != null) return _runtimeUpstream;
			Object stored = _upstream.UnderlyingObject;
			if (stored == null) return null;
			return stored as IDialogueStateSource;
		}

		internal bool WouldLoop(IDialogueStateSource candidate)
		{
			IDialogueStateSource walk = candidate;
			for (int i = 0; i < MaxChainLength; i++)
			{
				if (ReferenceEquals(walk, this)) return true;
				if (!(walk is FaceCueDialogueToolBridge bridge)) return false;
				walk = bridge.ResolveUpstream();
				if (walk == null) return false;
			}
			return true;
		}

		private void RefuseSerializedLoop()
		{
			IDialogueStateSource upstream = ResolveUpstream();
			if (upstream == null || !WouldLoop(upstream)) return;
			WarnLoop(upstream);
			_upstream.Value = null;
			_runtimeUpstream = null;
		}

		private void WarnLoop(IDialogueStateSource upstream)
		{
			string upstreamName = upstream is Object unityObject ? unityObject.name : upstream.GetType().Name;
			FaceCueConsole.Warning(
				"Dialogue Upstream Refused on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The upstream " + FaceCueConsole.Value(upstreamName) + " passes on facts from this bridge, so the two would " +
				"wait on each other and neither would ever report anything. The upstream was left out. Choose which " +
				"dialogue tool passes on the other's facts, and give an upstream to that one only.",
				this);
		}
	}
}
