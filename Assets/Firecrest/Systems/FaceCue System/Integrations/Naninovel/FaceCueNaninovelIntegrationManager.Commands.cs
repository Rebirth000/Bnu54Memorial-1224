// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using Naninovel;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	public partial class FaceCueNaninovelIntegrationManager
	{

		[Serializable]
		internal sealed class HeldCommandEffect
		{
			public int Kind;
			public string Who;
			public string Target;
			public int Part;
			public float Relaxation = -1f;
			public float Balance = -1f;
			public bool LookAway = true;
			public int Vertical;
			public int Side;
			public float VerticalDeg = -1f;
			public float HorizontalDeg = -1f;
			public float HeadShare = -1f;
			public float EyeStretch = -1f;
			public float AwayPace = -1f;
			public float BackPace = -1f;
		}

		[Serializable]
		internal sealed class HeldCommandEffects
		{
			public List<HeldCommandEffect> Effects = new List<HeldCommandEffect>();
		}

		[Tooltip("What a FaceCue command on a line of its own does when it names no character.\n\n" +
		         "Go to Next Speaker: it plays on whoever speaks the next line.\n" +
		         "Play Nothing: it does nothing and says so in the console. Name its character with who:.\n\n" +
		         "A command written inside a line always plays on that line's speaker.")]
		[SerializeField] private bool _commandsDefaultToNextSpeaker = true;


		[SerializeField, HideInInspector] private string[] _dismissedCommandClashes = Array.Empty<string>();

		private object _commandLine;
		private object _nextCommandLine;
		private string _commandLineScript;
		private int _commandLineIndex = -1;
		private string _commandLineAuthors;

		private readonly NaninovelLookAhead _commandWalk = new NaninovelLookAhead();
		private readonly List<HeldCommandEffect> _held = new List<HeldCommandEffect>();
		private List<HeldCommandEffect> _heldToRestore;
		private Action<GameStateMap> _onSerializeHeld;
		private Func<GameStateMap, Awaitable> _onDeserializeHeld;

		/// <summary>
		/// Whether a FaceCue command that sits on a line of its own and names no character plays on whoever speaks the next
		/// line.
		/// </summary>
		/// <remarks>
		/// Read when such a command runs. The next line is read ahead in the script, and a command whose next line is
		/// uncertain, narration, or spoken by more than one character plays on nobody and says so in the console. False,
		/// every such command needs <c>who:</c>. A command written inside a line plays on that line's speaker either way.
		/// </remarks>
		public bool CommandsDefaultToNextSpeaker
		{
			get => _commandsDefaultToNextSpeaker;
			set => _commandsDefaultToNextSpeaker = value;
		}

		/// <summary>
		/// Naninovel's own clock, so a FaceCue command's look lasts as many seconds as Naninovel counts.
		/// </summary>
		protected override float EffectTime => Engine.Initialized && Engine.Time != null ? Engine.Time.Time : Time.time;

		internal bool CommandsSkipping => _skipping;

		private void HookCommands()
		{
			if (_state == null) return;
			_onSerializeHeld ??= SerializeHeld;
			_onDeserializeHeld ??= DeserializeHeld;
			_state.AddOnGameSerializeTask(_onSerializeHeld);
			_state.AddOnGameDeserializeTask(_onDeserializeHeld);
		}

		private void UnhookCommands()
		{
			if (_state != null)
			{
				_state.RemoveOnGameSerializeTask(_onSerializeHeld);
				_state.RemoveOnGameDeserializeTask(_onDeserializeHeld);
			}
			EndCommandEffects();
		}

		private void EndCommandEffects()
		{
			EndAllEffects();
			_held.Clear();
			_heldToRestore = null;
			_commandLine = null;
			_nextCommandLine = null;
			_commandLineScript = null;
			_commandLineIndex = -1;
			_commandLineAuthors = null;
		}

		private void UpdateCommands()
		{
			UpdateKeptEffects();
			if (_heldToRestore != null) RestoreHeld();
		}




		private void AdvanceCommandLine(string authors)
		{
			FindPrinting(out Script script, out int index);
			string path = script != null ? script.Path : null;
			int line = script != null && index >= 0 ? script.GetLineIndexForPlaylistIndex(index) : -1;
			if (line >= 0 && line == _commandLineIndex && string.Equals(path, _commandLineScript, StringComparison.Ordinal))
				return;

			EndLineEffects(_commandLine);
			_commandLine = _nextCommandLine;
			_nextCommandLine = null;
			_commandLineScript = path;
			_commandLineIndex = line;
			_commandLineAuthors = authors;
		}


		private void EndCommandLines()
		{
			EndLineEffects(_commandLine);
			EndLineEffects(_nextCommandLine);
			_commandLine = null;
			_nextCommandLine = null;
			_commandLineScript = null;
			_commandLineIndex = -1;
			_commandLineAuthors = null;
		}

		private bool IsOnCurrentLine(Command command)
		{
			PlaybackSpot spot = command.PlaybackSpot;
			return _commandLineIndex >= 0 && spot.LineIndex == _commandLineIndex &&
			       string.Equals(spot.ScriptPath, _commandLineScript, StringComparison.Ordinal);
		}


		internal object CommandLineFor(Command command)
		{
			if (IsOnCurrentLine(command)) return _commandLine ??= new object();
			return _nextCommandLine ??= new object();
		}




		internal bool TryDefaultAuthor(Command command, ExecutionContext ctx, out string id, out bool readAhead)
		{
			id = null;
			readAhead = !IsOnCurrentLine(command);
			if (!readAhead)
			{
				id = SingleAuthor(_commandLineAuthors);
				return id != null;
			}

			if (!_commandsDefaultToNextSpeaker || _resolveEndpoint == null) return false;
			IScriptTrack track = ctx.Track;
			Script script = track != null ? track.PlayedScript : null;
			if (script == null || track.PlayedIndex < 0) return false;

			_commandWalk.Walk(script, track.PlayedIndex, _resolveEndpoint, _autoVoicing, _defaultAuthor);
			IReadOnlyList<NaninovelLookAhead.NextLine> found = _commandWalk.Found;
			for (int i = 0; i < found.Count; i++)
			{
				string author = SingleAuthor(found[i].Authors);
				if (author == null || (id != null && !string.Equals(id, author, StringComparison.Ordinal)))
				{
					id = null;
					break;
				}
				id = author;
			}
			_commandWalk.Clear();
			return id != null;
		}


		internal DialogueCharacterRef CommandReferenceFor(string actorId) => ReferenceFor(actorId, BridgeFor(actorId));


		internal DialogueCharacterRef CommandTargetFor(string id) =>
			string.Equals(id, NaninovelCommands.PlayerWord, StringComparison.OrdinalIgnoreCase)
			&& BridgeFor(id) == null && (_characters == null || !_characters.ActorExists(id))
				? PlayerReference
				: CommandReferenceFor(id);



		internal void RecordHeld(HeldCommandEffect effect) => _held.Add(effect);


		internal bool IsClashDismissed(string key)
		{
			for (int i = 0; i < _dismissedCommandClashes.Length; i++)
				if (string.Equals(_dismissedCommandClashes[i], key, StringComparison.Ordinal)) return true;
			return false;
		}


		internal void ClearCommandEffects(FaceCueBrain character, string who, DialogueEffectKind kind)
		{
			ClearEffects(character, kind);
			for (int i = _held.Count - 1; i >= 0; i--)
				if (_held[i].Kind == (int)kind && string.Equals(_held[i].Who, who, StringComparison.Ordinal))
					_held.RemoveAt(i);
		}

		private void SerializeHeld(GameStateMap state)
		{
			if (Active != this) return;
			var saved = new HeldCommandEffects();
			saved.Effects.AddRange(_held);
			state.SetState(saved);
		}


		private Awaitable DeserializeHeld(GameStateMap state)
		{
			if (Active != this) return Async.Completed;
			EndAllEffects();
			_held.Clear();
			HeldCommandEffects saved = state.GetState<HeldCommandEffects>();
			_heldToRestore = saved != null && saved.Effects.Count > 0 ? new List<HeldCommandEffect>(saved.Effects) : null;
			return Async.Completed;
		}

		private void RestoreHeld()
		{
			List<HeldCommandEffect> restore = _heldToRestore;
			_heldToRestore = null;
			for (int i = 0; i < restore.Count; i++)
			{
				HeldCommandEffect effect = restore[i];
				if (!(CommandReferenceFor(effect.Who).Character is FaceCueBrain brain)) continue;
				if (effect.Kind == (int)DialogueEffectKind.Thinking) FaceCueThinking.StartHeld(this, brain, effect);
				else if (effect.Kind == (int)DialogueEffectKind.Gaze) FaceCueGaze.StartHeld(this, brain, effect);
			}
		}
	}
}
#endif
