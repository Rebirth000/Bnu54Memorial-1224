// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_NANINOVEL
using System.Collections.Generic;
using Naninovel;
using Naninovel.Commands;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	internal sealed class NaninovelLookAhead
	{

		internal delegate bool EndpointResolver(string path, string hostScriptPath, out string scriptPath, out string label);


		private const int MaxSteps = 256;
		private const int Unreadable = -1;

		internal struct NextLine
		{

			internal string Authors;

			internal string VoicePath;
			internal DialogueLineCertainty Certainty;
			internal DialogueLineTiming When;
		}

		private struct Step
		{
			internal int Index;

			internal int Level;
			internal DialogueLineCertainty Certainty;
			internal bool PastMenu;

			internal string PendingVoice;
		}

		private readonly List<NextLine> _found = new List<NextLine>();
		private readonly List<Step> _pending = new List<Step>();
		private readonly HashSet<int> _seen = new HashSet<int>();

		private readonly Dictionary<Command, int> _targets = new Dictionary<Command, int>();
		private readonly Dictionary<Command, string> _voicePaths = new Dictionary<Command, string>();

		private Script _script;
		private ScriptPlaylist _playlist;
		private EndpointResolver _resolve;
		private bool _autoVoicing;
		private string _defaultAuthor;

		internal IReadOnlyList<NextLine> Found => _found;


		internal bool MenuNext { get; private set; }

		internal void Clear()
		{
			_found.Clear();
			_pending.Clear();
			_seen.Clear();
			MenuNext = false;
		}


		internal void Forget()
		{
			Clear();
			_targets.Clear();
			_voicePaths.Clear();
			_script = null;
			_playlist = null;
			_resolve = null;
		}







		internal void Walk(Script script, int index, EndpointResolver resolve, bool autoVoicing, string defaultAuthor)
		{
			Clear();
			if (script == null || script.Playlist == null) return;
			if (!ReferenceEquals(script, _script))
			{
				_targets.Clear();
				_voicePaths.Clear();
				_script = script;
			}
			_playlist = script.Playlist;
			_resolve = resolve;
			_autoVoicing = autoVoicing;
			_defaultAuthor = defaultAuthor;

			Command played = _playlist.GetCommandByIndex(index);
			if (played == null) return;
			_seen.Add(index);
			Push(index + 1, played.Indent, DialogueLineCertainty.Certain, false, null);

			for (int steps = 0; _pending.Count > 0 && steps < MaxSteps; steps++)
			{
				int last = _pending.Count - 1;
				Step step = _pending[last];
				_pending.RemoveAt(last);
				Visit(step);
			}
			_pending.Clear();
		}

		private void Visit(Step step)
		{
			Command command = _playlist.GetCommandByIndex(step.Index);
			if (command == null || command.Indent < step.Level)
			{
				LeaveBlock(step);
				return;
			}

			if (command.Indent > step.Level || !_seen.Add(step.Index)) return;

			bool conditional = !(command is BeginIf) && !(command is Else)
			                   && (Command.Assigned(command.ConditionalExpression)
			                       || Command.Assigned(command.InvertedConditionalExpression));
			DialogueLineCertainty maybe = Worse(step.Certainty, DialogueLineCertainty.Possible);
			int next = step.Index + 1;

			switch (command)
			{
				case PrintText print:
					string authors = AuthorsOf(print, out bool known);
					if (!known) return;
					AddFound(authors, step.PendingVoice ?? AutoVoiceOf(print), conditional ? maybe : step.Certainty, step.PastMenu);

					if (conditional) Push(next, step.Level, maybe, step.PastMenu, null);
					return;

				case PlayVoice voice:
					if (conditional || !Command.Assigned(voice.VoicePath) || voice.VoicePath.DynamicValue)
					{
						Push(next, step.Level, step.Certainty, step.PastMenu, null);
						return;
					}
					if (Command.Assigned(voice.AuthorId) && !voice.AuthorId.DynamicValue && !string.IsNullOrEmpty(voice.AuthorId.Value))
					{
						AddFound(voice.AuthorId.Value, voice.VoicePath.Value, step.Certainty, step.PastMenu);
						return;
					}
					Push(next, step.Level, step.Certainty, step.PastMenu, voice.VoicePath.Value);
					return;

				case RequireChoice _:
					VisitChoiceChain(step);
					return;

				case AddChoice add:

					FollowOption(add, step.Index, Worse(step.Certainty, DialogueLineCertainty.OneOfSeveral), Unreadable);
					Push(After(step.Index), step.Level, step.Certainty, step.PastMenu, step.PendingVoice);
					return;

				case Goto jump:
					int target = TargetOf(jump, jump.Path);
					if (conditional)
					{
						Push(next, step.Level, maybe, step.PastMenu, null);
						PushAt(target, maybe, step.PastMenu);
						return;
					}
					PushAt(target, step.Certainty, step.PastMenu);
					return;

				case BeginIf _:

					if (_playlist.IsEnteringNestedAt(step.Index)) VisitConditional(step);
					return;

				case Else _:

					Push(AfterConditional(step.Index), step.Level, step.Certainty, step.PastMenu, null);
					return;

				case Stop _:
				case ExitDialogue _:
					if (conditional) Push(next, step.Level, maybe, step.PastMenu, null);
					return;

				case Gosub _:
				case SelectRandom _:
				case While _:
					return;


				case Group _:
				case Await _:
				case ExecuteAsync _:
				case TransitionScene _:
					Push(After(step.Index), step.Level, step.Certainty, step.PastMenu, step.PendingVoice);
					return;
			}

			if (command is Command.INestedHost && _playlist.IsEnteringNestedAt(step.Index)) return;
			if (!IsReadable(command)) return;
			Push(next, step.Level, step.Certainty, step.PastMenu, step.PendingVoice);
		}


		private void LeaveBlock(Step step)
		{
			if (step.Level <= 0) return;
			int host = HostOf(step.Index, step.Level - 1);
			if (host < 0) return;
			Command hostCommand = _playlist[host];
			if (hostCommand is BeginIf || hostCommand is Else)
				Push(AfterConditional(host), hostCommand.Indent, step.Certainty, step.PastMenu, null);
			else if (hostCommand is RequireChoice)
				Push(AfterChoiceChain(host), hostCommand.Indent, step.Certainty, step.PastMenu, null);
		}

		private void VisitConditional(Step step)
		{
			int ifIndex = step.Index;
			int indent = _playlist[ifIndex].Indent;
			bool closed = false;
			for (int i = After(ifIndex); _playlist.GetCommandByIndex(i) is Else other && other.Indent == indent; i = After(i))
				if (!Command.Assigned(other.ConditionalExpression) && !Command.Assigned(other.InvertedConditionalExpression))
					closed = true;


			DialogueLineCertainty certainty = Worse(step.Certainty,
				closed ? DialogueLineCertainty.OneOfSeveral : DialogueLineCertainty.Possible);
			int after = AfterConditional(ifIndex);

			PushBranch(ifIndex, indent, after, certainty, step);
			for (int i = After(ifIndex); _playlist.GetCommandByIndex(i) is Else other && other.Indent == indent; i = After(i))
			{
				_seen.Add(i);
				PushBranch(i, indent, after, certainty, step);
			}
			if (!closed) Push(after, indent, certainty, step.PastMenu, step.PendingVoice);
		}


		private void PushBranch(int head, int indent, int after, DialogueLineCertainty certainty, Step step)
		{
			if (_playlist.IsEnteringNestedAt(head)) Push(head + 1, indent + 1, certainty, step.PastMenu, step.PendingVoice);
			else Push(after, indent, certainty, step.PastMenu, step.PendingVoice);
		}

		private void VisitChoiceChain(Step step)
		{
			if (step.Certainty == DialogueLineCertainty.Certain && !step.PastMenu) MenuNext = true;
			DialogueLineCertainty certainty = Worse(step.Certainty, DialogueLineCertainty.OneOfSeveral);
			int after = AfterChoiceChain(step.Index);
			int indent = _playlist[step.Index].Indent;

			bool plain = false;
			for (int i = step.Index; i < after; i = After(i))
			{
				if (!(_playlist.GetCommandByIndex(i) is RequireChoice choice)) break;
				_seen.Add(i);
				plain |= FollowOption(choice, i, certainty, after);
			}

			if (plain) Push(after, indent, certainty, true, null);
		}


		private bool FollowOption(AddChoice choice, int index, DialogueLineCertainty certainty, int after)
		{
			if (_playlist.IsEnteringNestedAt(index))
			{
				Push(index + 1, choice.Indent + 1, certainty, true, null);
				return false;
			}
			if (Command.Assigned(choice.GotoPath))
			{
				PushAt(TargetOf(choice, choice.GotoPath), certainty, true);
				return false;
			}
			if (Command.Assigned(choice.GosubPath)) return false;
			return after >= 0;
		}




		private int After(int index)
		{
			Command command = _playlist.GetCommandByIndex(index);
			if (command == null) return _playlist.Count;
			int i = index + 1;
			while (i < _playlist.Count && _playlist[i].Indent > command.Indent) i++;
			return i;
		}

		private int AfterConditional(int member)
		{
			int indent = _playlist[member].Indent;
			int i = After(member);
			while (_playlist.GetCommandByIndex(i) is Else other && other.Indent == indent) i = After(i);
			return i;
		}



		private int AfterChoiceChain(int first)
		{
			int indent = _playlist[first].Indent;
			int i = first;
			while (true)
			{
				int next = After(i);
				if (!(_playlist.GetCommandByIndex(next) is RequireChoice choice) || choice.Indent != indent || LabelBetween(i, next))
					return next;
				i = next;
			}
		}

		private bool LabelBetween(int from, int to)
		{
			int line = _script.GetLineIndexForPlaylistIndex(to);
			string label = line >= 0 ? _script.GetLabelForLine(line) : null;
			return label != null && _script.GetPlaylistIndexForLabel(label) > from;
		}

		private int HostOf(int index, int hostIndent)
		{
			for (int i = System.Math.Min(index, _playlist.Count) - 1; i >= 0; i--)
			{
				Command command = _playlist[i];
				if (command.Indent < hostIndent) return Unreadable;
				if (command.Indent == hostIndent) return command is Command.INestedHost ? i : Unreadable;
			}
			return Unreadable;
		}


		private int TargetOf(Command command, StringParameter path)
		{
			if (_targets.TryGetValue(command, out int kept)) return kept;
			int target = Unreadable;
			if (_resolve != null && Command.Assigned(path) && !path.DynamicValue
			    && _resolve(path.Value, _script.Path, out string scriptPath, out string label)
			    && string.Equals(scriptPath, _script.Path, System.StringComparison.Ordinal))
				target = string.IsNullOrEmpty(label) ? 0 : _script.GetPlaylistIndexForLabel(label);
			_targets[command] = target;
			return target;
		}

		private string AutoVoiceOf(PrintText print)
		{
			if (!_autoVoicing) return null;
			if (_voicePaths.TryGetValue(print, out string kept)) return kept;
			string path = AutoVoiceResolver.Resolve(print.Text);
			if (string.IsNullOrEmpty(path)) path = null;
			_voicePaths[print] = path;
			return path;
		}

		private string AuthorsOf(PrintText print, out bool known)
		{
			known = true;
			if (!Command.Assigned(print.AuthorId)) return _defaultAuthor;
			if (print.AuthorId.DynamicValue)
			{
				known = false;
				return null;
			}
			string authors = print.AuthorId.Value;
			return string.IsNullOrEmpty(authors) ? null : authors;
		}


		private static bool IsReadable(Command command)
		{
			System.Reflection.Assembly assembly = command.GetType().Assembly;
			return assembly == typeof(Command).Assembly || assembly == typeof(NaninovelLookAhead).Assembly;
		}

		private void AddFound(string authors, string voicePath, DialogueLineCertainty certainty, bool pastMenu)
		{
			_found.Add(new NextLine
			{
				Authors = authors,
				VoicePath = voicePath,
				Certainty = certainty,
				When = pastMenu ? DialogueLineTiming.Later : DialogueLineTiming.AfterCurrentLine,
			});
		}

		private void PushAt(int index, DialogueLineCertainty certainty, bool pastMenu)
		{
			Command command = _playlist.GetCommandByIndex(index);
			if (command != null) Push(index, command.Indent, certainty, pastMenu, null);
		}

		private void Push(int index, int level, DialogueLineCertainty certainty, bool pastMenu, string pendingVoice)
		{
			if (index < 0 || index >= _playlist.Count) return;
			_pending.Add(new Step
			{
				Index = index,
				Level = level,
				Certainty = certainty,
				PastMenu = pastMenu,
				PendingVoice = pendingVoice,
			});
		}


		private static DialogueLineCertainty Worse(DialogueLineCertainty a, DialogueLineCertainty b) =>
			(int)a >= (int)b ? a : b;
	}
}
#endif
