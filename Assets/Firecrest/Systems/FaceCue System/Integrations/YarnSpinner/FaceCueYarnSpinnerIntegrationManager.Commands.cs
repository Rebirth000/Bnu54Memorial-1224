// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	public partial class FaceCueYarnSpinnerIntegrationManager
	{
		private enum CommandKind
		{
			Emotion,
			Think,
			Gaze,
		}


		[SerializeField, HideInInspector] private string[] _dismissedCommandClashes = Array.Empty<string>();





		internal static void EnsureCommands(DialogueRunner? runner)
		{
#if FACECUE_YARN_SPINNER_BEFORE_3_3
			if (runner != null) RunnerCommands.RegisterOn(runner);
#else
			RegisterOnce();
#endif
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetCommandStatics()
		{
#if FACECUE_YARN_SPINNER_BEFORE_3_3
			RunnerCommands.Reset();
#else
			s_registered = false;
			s_arrived.Clear();
#endif
		}

#if FACECUE_YARN_SPINNER_BEFORE_3_3


		private sealed class RunnerCommands
		{
			private static readonly List<DialogueRunner> s_runners = new List<DialogueRunner>();

			private readonly DialogueRunner _runner;

			private RunnerCommands(DialogueRunner runner) => _runner = runner;

			internal static void Reset() => s_runners.Clear();

			internal static void RegisterOn(DialogueRunner runner)
			{
				for (int i = s_runners.Count - 1; i >= 0; i--)
					if (s_runners[i] == null) s_runners.RemoveAt(i);
				if (s_runners.Contains(runner)) return;
				s_runners.Add(runner);

				var commands = new RunnerCommands(runner);
				runner.AddCommandHandler(YarnCommands.EmotionName, new Func<string[], YarnTask>(commands.Emotion));
				runner.AddCommandHandler(YarnCommands.ThinkName, new Func<string[], YarnTask>(commands.Think));
				runner.AddCommandHandler(YarnCommands.GazeName, new Func<string[], YarnTask>(commands.Gaze));
				runner.AddCommandHandler(YarnCommands.Prefix + YarnCommands.EmotionName, new Func<string[], YarnTask>(commands.FaceCueEmotion));
				runner.AddCommandHandler(YarnCommands.Prefix + YarnCommands.ThinkName, new Func<string[], YarnTask>(commands.FaceCueThink));
				runner.AddCommandHandler(YarnCommands.Prefix + YarnCommands.GazeName, new Func<string[], YarnTask>(commands.FaceCueGaze));
			}

			private YarnTask Emotion(params string[] words) =>
				Dispatch(CommandKind.Emotion, YarnCommands.EmotionName, words, _runner, CancellationToken.None);

			private YarnTask Think(params string[] words) =>
				Dispatch(CommandKind.Think, YarnCommands.ThinkName, words, _runner, CancellationToken.None);

			private YarnTask Gaze(params string[] words) =>
				Dispatch(CommandKind.Gaze, YarnCommands.GazeName, words, _runner, CancellationToken.None);

			private YarnTask FaceCueEmotion(params string[] words) =>
				Dispatch(CommandKind.Emotion, YarnCommands.Prefix + YarnCommands.EmotionName, words, _runner, CancellationToken.None);

			private YarnTask FaceCueThink(params string[] words) =>
				Dispatch(CommandKind.Think, YarnCommands.Prefix + YarnCommands.ThinkName, words, _runner, CancellationToken.None);

			private YarnTask FaceCueGaze(params string[] words) =>
				Dispatch(CommandKind.Gaze, YarnCommands.Prefix + YarnCommands.GazeName, words, _runner, CancellationToken.None);
		}
#else
		private static bool s_registered;


		private struct Arrived
		{
			internal CancellationToken Key;
			internal DialogueRunner? Runner;
		}

		private static readonly List<Arrived> s_arrived = new List<Arrived>();


		private static void RegisterOnce()
		{
			if (s_registered) return;
			s_registered = true;
			ActionInvoker.AddCommandHandler(YarnCommands.EmotionName,
				(Func<string[], LineCancellationToken, YarnTask>)((words, token) =>
					FromYarn(CommandKind.Emotion, YarnCommands.EmotionName, words, token)));
			ActionInvoker.AddCommandHandler(YarnCommands.ThinkName,
				(Func<string[], LineCancellationToken, YarnTask>)((words, token) =>
					FromYarn(CommandKind.Think, YarnCommands.ThinkName, words, token)));
			ActionInvoker.AddCommandHandler(YarnCommands.GazeName,
				(Func<string[], LineCancellationToken, YarnTask>)((words, token) =>
					FromYarn(CommandKind.Gaze, YarnCommands.GazeName, words, token)));
			ActionInvoker.AddCommandHandler(YarnCommands.Prefix + YarnCommands.EmotionName,
				(Func<string[], LineCancellationToken, YarnTask>)((words, token) =>
					FromYarn(CommandKind.Emotion, YarnCommands.Prefix + YarnCommands.EmotionName, words, token)));
			ActionInvoker.AddCommandHandler(YarnCommands.Prefix + YarnCommands.ThinkName,
				(Func<string[], LineCancellationToken, YarnTask>)((words, token) =>
					FromYarn(CommandKind.Think, YarnCommands.Prefix + YarnCommands.ThinkName, words, token)));
			ActionInvoker.AddCommandHandler(YarnCommands.Prefix + YarnCommands.GazeName,
				(Func<string[], LineCancellationToken, YarnTask>)((words, token) =>
					FromYarn(CommandKind.Gaze, YarnCommands.Prefix + YarnCommands.GazeName, words, token)));
		}


		internal static void CommandArrived(DialogueRunner? runner, string text, CancellationToken key)
		{
			if (!IsFaceCueCommand(text)) return;

			for (int i = s_arrived.Count - 1; i >= 0; i--)
				if (s_arrived[i].Runner == null || s_arrived[i].Runner == runner) s_arrived.RemoveAt(i);
			s_arrived.Add(new Arrived { Key = key, Runner = runner });
		}

		private static YarnTask FromYarn(CommandKind kind, string name, string[] words, LineCancellationToken token)
		{
			DialogueRunner? runner = null;
			for (int i = 0; i < s_arrived.Count; i++)
			{
				if (!s_arrived[i].Key.Equals(token.NextContentToken)) continue;
				runner = s_arrived[i].Runner;
				s_arrived.RemoveAt(i);
				break;
			}
			return Dispatch(kind, name, words, runner, token.HurryUpToken);
		}

		private static bool IsFaceCueCommand(string text)
		{
			int end = 0;
			while (end < text.Length && !char.IsWhiteSpace(text[end])) end++;
			string first = text.Substring(0, end);
			return first == YarnCommands.EmotionName || first == YarnCommands.ThinkName || first == YarnCommands.GazeName
			       || first == YarnCommands.Prefix + YarnCommands.EmotionName || first == YarnCommands.Prefix + YarnCommands.ThinkName
			       || first == YarnCommands.Prefix + YarnCommands.GazeName;
		}
#endif



		private static YarnTask Dispatch(CommandKind kind, string name, string[] words, DialogueRunner? runner, CancellationToken hurry)
		{
			FaceCueYarnSpinnerIntegrationManager? manager = Active;
			if (manager == null) manager = MakeDefault(forCommand: true);
			var ctx = new YarnCommands.Context { Manager = manager, Runner = runner, Name = name, Hurry = hurry };
			ctx.All.Add(name);
			if (words != null) ctx.All.AddRange(words);
			IReadOnlyList<string> given = words ?? Array.Empty<string>();
			try
			{
				switch (kind)
				{
					case CommandKind.Emotion: return YarnEmotionCommand.Run(ctx, given);
					case CommandKind.Think: return YarnThinkCommand.Run(ctx, given);
					default: return YarnGazeCommand.Run(ctx, given);
				}
			}
			catch (Exception e)
			{

				Debug.LogException(e, ctx.Where);
				return YarnTask.CompletedTask;
			}
		}


		internal string? NextSpeaker(YarnCommands.Context ctx, out YarnNextSpeaker.Refusal refusal)
		{
			YarnConversation? conversation = ConversationOf(ctx.Runner);
			if (ctx.Runner == null || conversation == null)
			{
				refusal = YarnNextSpeaker.Refusal.NoRunner;
				return null;
			}
			YarnProject? project = ctx.Runner.YarnProject;
			if (project == null)
			{
				refusal = YarnNextSpeaker.Refusal.NoScript;
				return null;
			}
			return YarnNextSpeaker.Find(ctx.Runner, ctx.All, conversation.Line?.TextID, id => SpeakerOfLine(project, id),
				out refusal);
		}



		internal static string? SpeakerOfLine(YarnProject project, string lineId)
		{
			Localization? text = project.baseLocalization;
			if (text == null) return "";
			string source = (project.lineMetadata != null ? project.lineMetadata.GetShadowLineSource(lineId) : null) ?? lineId;
			string? raw = text.GetLocalizedString(source);
			if (string.IsNullOrEmpty(raw)) return "";
			return SpeakerName(raw!);
		}





		internal object? CommandLineFor(DialogueRunner? runner)
		{
			YarnConversation? conversation = ConversationOf(runner);
			if (conversation == null) return null;
			return conversation.NextCommandLine ??= new object();
		}

		private YarnConversation? ConversationOf(DialogueRunner? runner)
		{
			if (runner == null) return null;
			for (int i = 0; i < _conversations.Count; i++)
				if (_conversations[i].Runner == runner) return _conversations[i];
			return null;
		}


		private void AdvanceCommandLine(YarnConversation conversation)
		{
			EndLineEffects(conversation.CommandLine);
			conversation.CommandLine = conversation.NextCommandLine;
			conversation.NextCommandLine = null;
		}


		private void EndCommandLines(YarnConversation conversation)
		{
			EndLineEffects(conversation.CommandLine);
			EndLineEffects(conversation.NextCommandLine);
			conversation.CommandLine = null;
			conversation.NextCommandLine = null;
		}

		private void Update() => UpdateKeptEffects();




		internal bool IsClashDismissed(string key)
		{
			for (int i = 0; i < _dismissedCommandClashes.Length; i++)
				if (string.Equals(_dismissedCommandClashes[i], key, StringComparison.Ordinal)) return true;
			return false;
		}
	}
}
#endif
