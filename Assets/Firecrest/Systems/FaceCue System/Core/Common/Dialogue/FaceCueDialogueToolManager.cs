// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The base of a dialogue tool's Integration Manager: the one component in the scene that holds what every
	/// character's bridge shares, such as who stands for the player.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Derive from it to connect a dialogue tool, and add the derived component once, usually beside the dialogue
	/// tool's own manager. Name the tool's conversations through <see cref="GetConversationId(int)"/>, which builds
	/// each one's value once and keeps it.
	/// </para>
	/// <para>
	/// The player is usually not a FaceCue character, so the dialogue facts name the player by a transform, the
	/// <see cref="PlayerStandIn"/>.
	/// </para>
	/// <para>
	/// It also keeps the emotions, thoughts and looks the tool's commands start, so each ends with its line unless it
	/// was held (<see cref="KeepEffect"/>, <see cref="KeepGaze"/>, <see cref="ClearEffects"/>). The derived manager
	/// reports each line's end through <see cref="EndLineEffects"/>.
	/// </para>
	/// </remarks>
	/// <seealso cref="FaceCueDialogueToolBridge"/>
	public abstract partial class FaceCueDialogueToolManager : MonoBehaviour
	{
		[Tooltip("What stands for the player when a character speaks to the player or waits for the player's answer, " +
		         "such as the player's camera or the player's character.\n\n" +
		         "Leave it empty to use the main camera, found the first time it is needed.")]
		[SerializeField] private Transform _playerStandIn;

		private readonly Dictionary<int, DialogueConversationId> _idsByNumber = new Dictionary<int, DialogueConversationId>();
		private readonly Dictionary<string, DialogueConversationId> _idsByName = new Dictionary<string, DialogueConversationId>();
		private Transform _resolvedStandIn;

		/// <summary>
		/// The transform that stands for the player in the dialogue facts: the one assigned in the inspector, otherwise
		/// the main camera's.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The main camera is looked for the first time this is read and kept after that, even if another camera
		/// becomes the main one. Assign the stand-in yourself when the player's view moves to another camera, or when
		/// something else should stand for the player.
		/// </para>
		/// <para>
		/// Null when nothing is assigned and the scene has no main camera yet. The main camera is looked for again on the
		/// next read, and again if the one kept is destroyed.
		/// </para>
		/// </remarks>
		public Transform PlayerStandIn
		{
			get
			{
				if (_playerStandIn != null) return _playerStandIn;

				if (_resolvedStandIn == null) _resolvedStandIn = MainCameraTransform();
				return _resolvedStandIn;
			}
			set
			{
				_playerStandIn = value;
				_resolvedStandIn = null;
			}
		}

		/// <summary>
		/// The player stand-in as a reference for the dialogue facts.
		/// </summary>
		/// <remarks>
		/// When the stand-in is part of a FaceCue character, such as the player's own character, the reference names
		/// that character. Otherwise it names the stand-in's transform. Read it when a line starts rather than every
		/// frame, since it searches the stand-in's hierarchy for a character.
		/// </remarks>
		public DialogueCharacterRef PlayerReference
		{
			get
			{
				Transform standIn = PlayerStandIn;
				return standIn != null ? DialogueCharacterRef.Resolve(standIn.gameObject) : default;
			}
		}

		/// <summary>
		/// The prefix that marks this dialogue tool's conversations, such as <c>dialoguesystem</c>.
		/// </summary>
		/// <remarks>
		/// Every dialogue tool uses its own prefix, so two tools never give two conversations the same value. Return
		/// the same string every time.
		/// </remarks>
		protected abstract string ConversationPrefix { get; }

		/// <summary>
		/// The value for the dialogue tool's conversation with this number.
		/// </summary>
		/// <param name="toolId">The dialogue tool's own number for the conversation.</param>
		/// <returns>The conversation's value, the same one every time for the same number.</returns>
		/// <remarks>
		/// The value is built the first time a number is asked for and kept, so asking again, on every line, creates no
		/// garbage.
		/// </remarks>
		/// <seealso cref="DialogueConversationId.FromTool(string, int)"/>
		public DialogueConversationId GetConversationId(int toolId)
		{
			if (_idsByNumber.TryGetValue(toolId, out DialogueConversationId id)) return id;
			id = DialogueConversationId.FromTool(ConversationPrefix, toolId);
			_idsByNumber.Add(toolId, id);
			return id;
		}

		/// <summary>
		/// The value for the dialogue tool's conversation with this name.
		/// </summary>
		/// <param name="toolId">The dialogue tool's own name for the conversation. Null or empty gives Unspecified.</param>
		/// <returns>The conversation's value, the same one every time for the same name.</returns>
		/// <remarks>
		/// The value is built the first time a name is asked for and kept, so asking again, on every line, creates no
		/// garbage. Names are compared letter for letter.
		/// </remarks>
		/// <seealso cref="DialogueConversationId.FromTool(string, string)"/>
		public DialogueConversationId GetConversationId(string toolId)
		{
			if (string.IsNullOrEmpty(toolId)) return default;
			if (_idsByName.TryGetValue(toolId, out DialogueConversationId id)) return id;
			id = DialogueConversationId.FromTool(ConversationPrefix, toolId);
			_idsByName.Add(toolId, id);
			return id;
		}

		private static Transform MainCameraTransform()
		{
			Camera main = Camera.main;
			return main != null ? main.transform : null;
		}



		private string _voiceLanguageTool;
		private bool _voiceLanguageFollowed;

		/// <summary>
		/// Whether this manager sets FaceCue's voice language right now.
		/// </summary>
		/// <remarks>
		/// True between <see cref="StartFollowingVoiceLanguage"/> and <see cref="StopFollowingVoiceLanguage"/>, while
		/// Voice Language Follows in FaceCue's project settings picks this dialogue tool, or is on Automatic and this is
		/// the running tool with the highest priority.
		/// </remarks>
		protected bool SetsVoiceLanguage => _voiceLanguageFollowed && VoiceLanguageWriters.IsChosen(this);

		/// <summary>
		/// The dialogue tool's language right now, by the tool's own name for it.
		/// </summary>
		/// <param name="language">
		/// The tool's name for the language, such as <c>"French"</c> or <c>"fr"</c>, or an empty string for the tool's
		/// default language, the one its lines are written in.
		/// </param>
		/// <returns>True when the tool can say, false while it is not ready, such as before it has loaded its options.</returns>
		/// <remarks>
		/// Override it in a manager whose class carries <see cref="FaceCueVoiceLanguageToolAttribute"/>. It is read when
		/// <see cref="RefreshVoiceLanguage"/> is called and this manager sets the voice language, so it runs at most once
		/// per call.
		/// </remarks>
		protected virtual bool TryGetToolVoiceLanguage(out string language)
		{
			language = "";
			return false;
		}

		/// <summary>
		/// Lists the dialogue tool's translated languages, by the tool's own names for them.
		/// </summary>
		/// <param name="translations">The list to fill, in any order. It arrives empty.</param>
		/// <returns>True when the tool can say, false while it is not ready, such as before it has loaded its options.</returns>
		/// <remarks>
		/// Override it in a manager whose class carries <see cref="FaceCueVoiceLanguageToolAttribute"/> and whose tool has a
		/// default language with no name of its own, the one <see cref="TryGetToolVoiceLanguage"/> reports as an empty
		/// string. While the project's Language Codes give that default language no code, FaceCue gives it the language its
		/// cues were baked in that none of these translations is in, so a line recorded in the default language and in a
		/// translation under one file name plays the cues of the language it is heard in. List only the translations that
		/// have recordings of their own. It is read the first time the default language needs a code, and again after the
		/// project's Language Codes or its cue registries change.
		/// </remarks>
		protected virtual bool GetToolTranslations(List<string> translations) => false;

		internal bool ListToolTranslations(List<string> translations) => GetToolTranslations(translations);

		/// <summary>
		/// Starts setting the voice language from the dialogue tool, when the project picks this tool.
		/// </summary>
		/// <remarks>
		/// Call it from the manager's <c>OnEnable</c>, and <see cref="StopFollowingVoiceLanguage"/> from its
		/// <c>OnDisable</c>. It does nothing for a manager whose class has no
		/// <see cref="FaceCueVoiceLanguageToolAttribute"/>. When this manager becomes the one setting the voice
		/// language, it reports the tool's language at once.
		/// </remarks>
		protected void StartFollowingVoiceLanguage()
		{
			if (_voiceLanguageFollowed) return;
			var attribute = GetType().GetCustomAttribute<FaceCueVoiceLanguageToolAttribute>(true);
			if (attribute == null) return;

			_voiceLanguageTool = attribute.ToolName;
			_voiceLanguageFollowed = true;
			VoiceLanguageWriters.Add(this, attribute.ToolName, attribute.Priority);
			RefreshVoiceLanguage();
		}

		/// <summary>
		/// Stops setting the voice language from the dialogue tool.
		/// </summary>
		/// <remarks>
		/// The voice language keeps the value last set. When another running dialogue tool takes over, it reports its own
		/// language at once.
		/// </remarks>
		protected void StopFollowingVoiceLanguage()
		{
			if (!_voiceLanguageFollowed) return;
			_voiceLanguageFollowed = false;
			VoiceLanguageWriters.Remove(this);
		}

		/// <summary>
		/// Reads the dialogue tool's language and, when this manager sets the voice language, sets it.
		/// </summary>
		/// <remarks>
		/// Call it when the tool says its language changed, and when a line starts, so a change the tool never announces
		/// still reaches the next line. It sets <see cref="FaceCueProjectSettings.VoiceLanguage"/> to the language's
		/// FaceCue code from the project's map for this tool, or the code read from the language's name when the map has
		/// none (for the default language, see <see cref="GetToolTranslations"/>), and <see cref="FaceCueLineNames.LanguageEnding"/> to the
		/// ending its files carry for it (<see cref="LanguageEndingFor"/>). It does nothing when this manager does not set the
		/// voice language.
		/// </remarks>
		/// <seealso cref="TryGetToolVoiceLanguage"/>
		public void RefreshVoiceLanguage()
		{
			if (!SetsVoiceLanguage) return;
			if (TryGetToolVoiceLanguage(out string language)) ApplyVoiceLanguage(language);
		}

		/// <summary>
		/// Sets the voice language from a language of the dialogue tool, when this manager sets the voice language.
		/// </summary>
		/// <param name="language">
		/// The tool's name for the language, or an empty string for its default language.
		/// </param>
		/// <remarks>
		/// For a line whose audio the tool plays in another language than its current one, such as a translation without a
		/// recording that plays the original's instead. Call it before the line's audio starts, and
		/// <see cref="RefreshVoiceLanguage"/> once the line has ended. A line keeps the cues it started with.
		/// </remarks>
		protected void ApplyVoiceLanguage(string language)
		{
			if (!SetsVoiceLanguage) return;
			language ??= "";
			FaceCueProjectSettings.VoiceLanguage = language.Length == 0
				? VoiceLanguageWriters.OriginalCodeFor(_voiceLanguageTool, this)
				: VoiceLanguageWriters.CodeFor(_voiceLanguageTool, language);
			FaceCueLineNames.LanguageEnding = LanguageEndingFor(language);
		}

		/// <summary>
		/// The ending the dialogue tool's audio file names carry for a language, which this manager sets as
		/// <see cref="FaceCueLineNames.LanguageEnding"/> while it sets the voice language.
		/// </summary>
		/// <param name="language">The tool's name for the language, or an empty string for its default language.</param>
		/// <returns>The ending, or an empty string when the tool's files carry none.</returns>
		/// <remarks>
		/// The tool's own name for the language unless overridden. Override it for a dialogue tool whose recordings share
		/// one file name in every language, and return an empty string.
		/// </remarks>
		protected virtual string LanguageEndingFor(string language) => language;
	}
}
