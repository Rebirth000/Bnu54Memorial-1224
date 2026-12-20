// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using System.Globalization;
using Naninovel;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	internal static class NaninovelCommands
	{

		internal enum LengthKind
		{

			Own,
			Seconds,

			Line,

			Hold,
		}


		internal struct Timing
		{
			internal LengthKind Kind;
			internal float Seconds;
			internal float Delay;

			internal bool OpenEnded => Kind == LengthKind.Line || Kind == LengthKind.Hold;
		}

		internal const string LineWord = "line";
		internal const string HoldWord = "hold";
		internal const string ClearWord = "clear";
		internal const string PlayerWord = "player";

		internal const string SpeakerWord = "speaker";

		private static readonly HashSet<string> s_warned = new HashSet<string>();


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetWarningsForSession() => s_warned.Clear();

		internal static bool IsClear(StringParameter value) =>
			Command.Assigned(value) && string.Equals(value.Value?.Trim(), ClearWord, StringComparison.OrdinalIgnoreCase);

		internal static string Text(StringParameter value) => Command.Assigned(value) ? value.Value?.Trim() ?? "" : "";

		internal static bool IsSpeaker(string text) => string.Equals(text, SpeakerWord, StringComparison.OrdinalIgnoreCase);



		internal static bool LooksAtItself(Command command, string name, FaceCueBrain brain, DialogueCharacterRef aim,
			string writtenWho, string writtenTarget)
		{
			if (brain == null || aim.Character == null || aim.Character != brain) return false;
			string who = writtenWho.Length > 0 ? writtenWho : SpeakerWord;
			if (string.Equals(who, writtenTarget, StringComparison.OrdinalIgnoreCase))
				WarnLooksAtItself(command, name, brain, writtenWho.Length == 0, writtenTarget);
			return true;
		}



		internal static bool TryReadTiming(Command command, string name, StringParameter time, DecimalParameter delay,
			DecimalParameter until, out Timing timing)
		{
			timing = new Timing { Kind = LengthKind.Own, Seconds = -1f };
			if (Command.Assigned(delay) && delay.Value > 0f) timing.Delay = delay.Value;

			if (Command.Assigned(until))
			{
				timing.Kind = LengthKind.Seconds;
				timing.Seconds = until.Value - timing.Delay;
				if (Command.Assigned(time)) WarnIgnored(command, name, "time:" + Text(time));
				return timing.Seconds > 0f;
			}

			string text = Text(time);
			if (text.Length == 0) return true;
			if (string.Equals(text, LineWord, StringComparison.OrdinalIgnoreCase)) timing.Kind = LengthKind.Line;
			else if (string.Equals(text, HoldWord, StringComparison.OrdinalIgnoreCase)) timing.Kind = LengthKind.Hold;
			else if (float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float seconds))
			{
				if (seconds <= 0f) return false;
				timing.Kind = LengthKind.Seconds;
				timing.Seconds = seconds;
			}
			else WarnIgnored(command, name, "time:" + text);
			return true;
		}

		internal static float? Optional(DecimalParameter value) => Command.Assigned(value) ? value.Value : (float?)null;


		internal static FaceCueNaninovelIntegrationManager Manager()
		{
			FaceCueNaninovelIntegrationManager manager = FaceCueNaninovelIntegrationManager.Active;
			return manager != null ? manager : FaceCueNaninovelIntegrationManager.MakeDefault(forCommand: true);
		}



		internal static FaceCueBrain Subject(FaceCueNaninovelIntegrationManager manager, Command command, string name,
			StringParameter who, ExecutionContext ctx, out string id)
		{
			id = Text(who);
			if (IsSpeaker(id)) id = "";
			if (id.Length == 0 && !manager.TryDefaultAuthor(command, ctx, out id, out bool readAhead))
			{
				WarnNoSubject(command, name, readAhead);
				return null;
			}

			DialogueCharacterRef subject = manager.CommandReferenceFor(id);
			if (subject.Character is FaceCueBrain brain) return brain;
			WarnNoCharacter(command, name, id);
			return null;
		}

		internal static bool Waits(BooleanParameter wait) =>
			Command.Assigned(wait) ? wait.Value : Engine.GetConfiguration<ScriptPlayerConfiguration>().WaitByDefault;


		internal static async Awaitable UntilFinished(IDriveHandle handle, ExecutionContext ctx)
		{
			if (handle == null) return;
			bool finished = false;
			Action<IDriveHandle> onFinished = _ => finished = true;
			handle.Finished += onFinished;
			try
			{
				while (!finished && ctx.Token.EnsureNotCanceledOrCompleted()) await Async.NextFrame(ctx.Token);
				if (!finished) handle.Release();
			}
			finally
			{
				handle.Finished -= onFinished;
			}
		}


		internal static async Awaitable UntilLookEnds(FaceCueBrain brain, object owner, float seconds, ExecutionContext ctx)
		{
			float end = Engine.Time.Time + seconds;
			while (Engine.Time.Time < end && ctx.Token.EnsureNotCanceledOrCompleted()) await Async.NextFrame(ctx.Token);
			if (ctx.Token.Completed && brain != null) brain.TryReleaseLookTargetOverride(owner);
		}


		internal static Transform LookPointOf(Transform target)
		{
			Animator animator = target.GetComponentInChildren<Animator>();
			if (animator != null && animator.isHuman)
			{
				Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
				if (head != null) return head;
			}
			return target;
		}



		private static string Where(Command command)
		{
			PlaybackSpot spot = command.PlaybackSpot;
			return " At " + FaceCueConsole.Value(spot.ScriptPath) + ", line " + FaceCueConsole.Value(spot.LineNumber) + ".";
		}

		internal static void WarnIgnored(Command command, string name, string argument)
		{
			if (!s_warned.Add(name + "|ignored|" + argument)) return;
			FaceCueConsole.Warning(
				"@" + name + " Ignored " + FaceCueConsole.Value(argument) + ".",
				"It is not a value the command can read, so the command plays without it. Check it against the FaceCue " +
				"commands on the Naninovel page of the FaceCue documentation." + Where(command),
				null);
		}

		private static void WarnNoSubject(Command command, string name, bool readAhead)
		{
			if (!s_warned.Add(name + "|no subject|" + readAhead)) return;
			FaceCueConsole.Warning(
				"@" + name + " Names No Character.",
				(readAhead
					? "It sits on a line of its own, and the script doesn't say for certain who speaks next, or more than one " +
					  "character does, so nothing plays."
					: "Nobody it could play on speaks the line it belongs to, so nothing plays.") +
				" Name the character with who:." + Where(command),
				null);
		}

		internal static void WarnNoSpeakerTarget(Command command, string name, bool readAhead)
		{
			if (!s_warned.Add(name + "|speaker target|" + readAhead)) return;
			FaceCueConsole.Warning(
				"@" + name + " Can't Tell Who Speaks Next.",
				(readAhead
					? "It sits on a line of its own, and the script doesn't say for certain who speaks next, or more than one " +
					  "character does."
					: "Nobody it could look at speaks the line it belongs to.") +
				" So nothing plays. Name the character to look at in place of speaker." + Where(command),
				null);
		}

		private static void WarnNoCharacter(Command command, string name, string id)
		{
			if (!s_warned.Add(name + "|character|" + id)) return;
			FaceCueConsole.Warning(
				"@" + name + " Found No FaceCue Character for " + FaceCueConsole.Value(id) + ".",
				"The command plays on a FaceCue character, and this Naninovel character has none, so nothing plays. Set FaceCue " +
				"up on it with a FaceCue Naninovel Bridge." + Where(command),
				null);
		}

		internal static void WarnNoTarget(Command command, string id)
		{
			if (!s_warned.Add("gaze|target|" + id)) return;
			FaceCueConsole.Warning(
				"@gaze Found Nobody Named " + FaceCueConsole.Value(id) + ".",
				"The target is a Naninovel character's ID, player or speaker, and no character on stage has this one, so " +
				"nothing plays." + Where(command),
				null);
		}

		private static void WarnLooksAtItself(Command command, string name, FaceCueBrain brain, bool whoLeftOut, string word)
		{
			if (!s_warned.Add(name + "|itself|" + (whoLeftOut ? "" : word))) return;
			FaceCueConsole.Warning(
				"@" + name + " Has " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + " Look at Itself.",
				(whoLeftOut
					? "The target is " + FaceCueConsole.Value(word) + ", and without who: the one who looks is whoever speaks " +
					  "the line as well."
					: "who: and the target are both " + FaceCueConsole.Value(word) + ".") +
				" A character can't look at itself, so nothing plays and the character keeps the look it has. Name someone " +
				"else to look at." + Where(command),
				null);
		}

		internal static void WarnNamesNothing(Command command, string name, string what)
		{
			if (!s_warned.Add(name + "|nothing|")) return;
			FaceCueConsole.Warning(
				"@" + name + " Names No " + what + ".",
				"Its first value is the " + what.ToLowerInvariant() + ", and it is empty, so nothing plays." + Where(command),
				null);
		}

		internal static void WarnNoEmotionDriver(Command command, FaceCueBrain brain)
		{
			if (!s_warned.Add("emotion|driver|" + brain.name)) return;
			FaceCueConsole.Warning(
				"@emotion Found No Emotion Driver on " + FaceCueConsole.Value(brain.name) + ".",
				"The character has no Emotion driver, so the emotion does not play. Add an Emotion driver to the character." +
				Where(command),
				null);
		}

		internal static void WarnEmotionCannotHold(Command command)
		{
			if (!s_warned.Add("emotion|hold|")) return;
			FaceCueConsole.Warning(
				"@emotion Can't Be Held.",
				"An emotion always ends, so time:hold plays it in its own timing. Give it a length to make it last longer." +
				Where(command),
				null);
		}

		internal static void WarnCannotWait(Command command, string name)
		{
			if (!s_warned.Add(name + "|wait|")) return;
			FaceCueConsole.Warning(
				"@" + name + " Can't Be Waited For.",
				"It lasts until its line ends or until it is cleared, so the script would never go on. It plays without " +
				"waiting. Give it a length to wait for it." + Where(command),
				null);
		}
	}
}
#endif
