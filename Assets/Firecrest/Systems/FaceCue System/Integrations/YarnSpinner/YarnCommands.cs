// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using UnityEngine;
using Yarn.Unity;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal static class YarnCommands
	{

		internal enum LengthKind
		{

			Own,
			Seconds,

			Line,

			Hold,
		}

		internal const string EmotionName = "emotion";
		internal const string ThinkName = "think";
		internal const string GazeName = "gaze";

		internal const string Prefix = "facecue_";

		internal const string SpeakerWord = "speaker";
		internal const string PlayerWord = "player";
		internal const string ClearWord = "clear";
		internal const string LineWord = "line";
		internal const string HoldWord = "hold";
		internal const string WaitWord = "wait";
		internal const string DelayName = "delay";
		internal const string UntilName = "until";



#if FACECUE_YARN_SPINNER_BEFORE_3_3
		internal static readonly bool ContinueReachesCommands = false;
#else
		internal static readonly bool ContinueReachesCommands = true;
#endif

		private static readonly HashSet<string> s_warned = new HashSet<string>();


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetWarningsForSession() => s_warned.Clear();


		internal sealed class Context
		{
			internal FaceCueYarnSpinnerIntegrationManager Manager = null!;
			internal DialogueRunner? Runner;
			internal string Name = "";

			internal readonly List<string> All = new List<string>(8);

			internal CancellationToken Hurry;

			internal Object? Where => Runner != null ? Runner : Manager;

			internal string Node => Runner != null && Runner.Dialogue != null ? Runner.Dialogue.CurrentNode ?? "" : "";
		}


		internal sealed class Words
		{
			internal readonly List<string> Slots = new List<string>(3);
			internal readonly List<string> Switches = new List<string>(4);
			internal readonly List<string> Names = new List<string>(4);
			internal readonly List<string> Values = new List<string>(4);
			internal readonly List<string> Ignored = new List<string>(2);
			internal bool Clear;
			internal LengthKind Length;
			internal float Seconds = -1f;
			internal float Delay;
			internal bool Wait;

			internal string Slot(int index) => index < Slots.Count ? Slots[index] : "";

			internal bool Has(string word)
			{
				for (int i = 0; i < Switches.Count; i++)
					if (string.Equals(Switches[i], word, StringComparison.OrdinalIgnoreCase)) return true;
				return false;
			}

			internal bool TryGet(string name, out string value)
			{
				for (int i = 0; i < Names.Count; i++)
				{
					if (!string.Equals(Names[i], name, StringComparison.OrdinalIgnoreCase)) continue;
					value = Values[i];
					return true;
				}
				value = "";
				return false;
			}
		}



		internal static bool Read(Context ctx, IReadOnlyList<string> words, int slots, string[] switches, string[] names,
			out Words read)
		{
			read = new Words();
			float number = -1f;
			for (int i = 0; i < words.Count; i++)
			{
				string word = words[i] ?? "";
				if (word.Length == 0) continue;
				if (i == 1 && read.Slots.Count == 1 && string.Equals(word, ClearWord, StringComparison.OrdinalIgnoreCase))
				{
					read.Clear = true;
					continue;
				}

				int equals = word.IndexOf('=');
				if (equals > 0)
				{
					string name = word.Substring(0, equals);
					if (IsOneOf(name, names) || IsOneOf(name, DelayName, UntilName))
					{
						read.Names.Add(name);
						read.Values.Add(word.Substring(equals + 1));
						continue;
					}
				}

				if (IsOneOf(word, switches) || IsOneOf(word, LineWord, HoldWord, WaitWord)) read.Switches.Add(word);
				else if (read.Slots.Count < slots) read.Slots.Add(word);
				else if (number < 0f && TryNumber(word, out float seconds) && seconds >= 0f) number = seconds;
				else read.Ignored.Add(word);
			}

			for (int i = 0; i < read.Ignored.Count; i++) WarnIgnored(ctx, read.Ignored[i]);
			read.Wait = read.Has(WaitWord);
			if (read.TryGet(DelayName, out string delayText))
			{
				if (TryNumber(delayText, out float delay) && delay >= 0f) read.Delay = delay;
				else WarnIgnored(ctx, DelayName + "=" + delayText);
			}
			return ReadLength(ctx, read, number);
		}



		private static bool ReadLength(Context ctx, Words read, float number)
		{
			read.Length = LengthKind.Own;
			if (read.TryGet(UntilName, out string untilText))
			{
				if (TryNumber(untilText, out float until))
				{
					read.Length = LengthKind.Seconds;
					read.Seconds = until - read.Delay;
					if (number >= 0f) WarnIgnored(ctx, number.ToString(CultureInfo.InvariantCulture));
					return read.Seconds > 0f;
				}
				WarnIgnored(ctx, UntilName + "=" + untilText);
			}
			if (number >= 0f)
			{
				read.Length = LengthKind.Seconds;
				read.Seconds = number;
				return number > 0f;
			}
			for (int i = 0; i < read.Switches.Count; i++)
			{
				string word = read.Switches[i];
				LengthKind asked = string.Equals(word, LineWord, StringComparison.OrdinalIgnoreCase) ? LengthKind.Line
					: string.Equals(word, HoldWord, StringComparison.OrdinalIgnoreCase) ? LengthKind.Hold
					: LengthKind.Own;
				if (asked == LengthKind.Own) continue;
				if (read.Length == LengthKind.Own) read.Length = asked;
				else WarnIgnored(ctx, word);
			}
			return true;
		}

		internal static bool TryNumber(string text, out float value) =>
			float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);


		internal static float? Optional(Context ctx, Words read, string name)
		{
			if (!read.TryGet(name, out string text)) return null;
			if (TryNumber(text, out float value)) return value;
			WarnIgnored(ctx, name + "=" + text);
			return null;
		}

		private static bool IsOneOf(string word, string[] list)
		{
			for (int i = 0; i < list.Length; i++)
				if (string.Equals(list[i], word, StringComparison.OrdinalIgnoreCase)) return true;
			return false;
		}

		private static bool IsOneOf(string word, string a, string b) =>
			string.Equals(word, a, StringComparison.OrdinalIgnoreCase) || string.Equals(word, b, StringComparison.OrdinalIgnoreCase);

		private static bool IsOneOf(string word, string a, string b, string c) =>
			IsOneOf(word, a, b) || string.Equals(word, c, StringComparison.OrdinalIgnoreCase);

		internal static bool IsSpeaker(string word) => string.Equals(word, SpeakerWord, StringComparison.OrdinalIgnoreCase);





		internal static FaceCueBrain? Subject(Context ctx, Words read)
		{
			string who = read.Slot(0);
			if (who.Length == 0)
			{
				WarnNamesNothing(ctx, "Character");
				return null;
			}
			if (IsSpeaker(who))
			{
				string? next = ctx.Manager.NextSpeaker(ctx, out YarnNextSpeaker.Refusal refusal);
				if (next == null)
				{
					WarnSpeakerUnknown(ctx, refusal);
					return null;
				}
				who = next;
			}
			FaceCueYarnSpinnerBridge? bridge = ctx.Manager.BridgeFor(who);
			if (bridge != null && bridge.Character is FaceCueBrain brain) return brain;
			WarnNoCharacter(ctx, who);
			return null;
		}



		internal static DialogueCharacterRef Target(Context ctx, string target)
		{
			if (string.Equals(target, PlayerWord, StringComparison.OrdinalIgnoreCase) && ctx.Manager.BridgeFor(target) == null)
			{
				DialogueCharacterRef player = ctx.Manager.PlayerReference;
				if (player.IsEmpty) WarnNoTarget(ctx, target);
				return player;
			}
			string name = target;
			if (IsSpeaker(target))
			{
				string? next = ctx.Manager.NextSpeaker(ctx, out YarnNextSpeaker.Refusal refusal);
				if (next == null)
				{
					WarnSpeakerUnknown(ctx, refusal);
					return default;
				}
				name = next;
			}
			FaceCueYarnSpinnerBridge? bridge = ctx.Manager.BridgeFor(name);
			if (bridge != null && bridge.Character != null) return DialogueCharacterRef.Resolve(bridge.Character, bridge.transform, name);

			GameObject? found = IsSpeaker(target) ? null : GameObject.Find(name);
			if (found != null) return DialogueCharacterRef.Resolve(found);
			WarnNoTarget(ctx, name);
			return default;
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




		internal static async YarnTask UntilFinished(IDriveHandle? handle, Context ctx)
		{
			if (handle == null) return;
			var finished = new FinishedFlag();
			handle.Finished += finished.Set;
			try
			{
				await YarnTask.WaitUntil(finished.IsSet, ctx.Hurry).SuppressCancellationThrow();
				if (!finished.Done) handle.Release();
			}
			finally
			{
				handle.Finished -= finished.Set;
			}
		}


		internal static async YarnTask UntilLookEnds(FaceCueBrain brain, object owner, float seconds, Context ctx)
		{
			await YarnTask.Delay(TimeSpan.FromSeconds(seconds), ctx.Hurry).SuppressCancellationThrow();
			if (ctx.Hurry.IsCancellationRequested && brain != null) brain.TryReleaseLookTargetOverride(owner);
		}


		internal static async YarnTask AfterDelay(float seconds)
		{
			await YarnTask.Delay(TimeSpan.FromSeconds(seconds), CancellationToken.None);
		}

		private sealed class FinishedFlag
		{
			internal bool Done;
			internal void Set(IDriveHandle _) => Done = true;
			internal bool IsSet() => Done;
		}



		private static string Where(Context ctx) =>
			ctx.Node.Length > 0 ? " In the node " + FaceCueConsole.Value(ctx.Node) + "." : "";

		private static string Headline(Context ctx) => "FaceCue Command " + FaceCueConsole.Value(ctx.Name);

		internal static void WarnIgnored(Context ctx, string word)
		{
			if (!s_warned.Add(ctx.Name + "|ignored|" + word)) return;
			FaceCueConsole.Warning(
				Headline(ctx) + " Ignored " + FaceCueConsole.Value(word) + ".",
				"It is not one of the command's settings, or not a value it can read, so the command plays without it. Check " +
				"it against the FaceCue commands on the Yarn Spinner page of the FaceCue documentation." + Where(ctx),
				ctx.Where);
		}

		internal static void WarnNamesNothing(Context ctx, string what)
		{
			if (!s_warned.Add(ctx.Name + "|nothing|" + what)) return;
			FaceCueConsole.Warning(
				Headline(ctx) + " Names No " + what + ".",
				(what == "Character"
					? "Its first word is the character: a Yarn Character's name, or speaker for whoever speaks the next line."
					: "The " + what.ToLowerInvariant() + " comes straight after the character, and it is missing.") +
				" So nothing plays." + Where(ctx),
				ctx.Where);
		}

		internal static void WarnNoCharacter(Context ctx, string who)
		{
			if (!s_warned.Add(ctx.Name + "|character|" + who)) return;
			FaceCueConsole.Warning(
				Headline(ctx) + " Found No FaceCue Character for " + FaceCueConsole.Value(who) + ".",
				"The command plays on a FaceCue character, and no FaceCue Yarn Spinner Bridge has " + FaceCueConsole.Value(who) +
				" as its Yarn Character, so nothing plays. Set FaceCue up on this character with a bridge, or check the name's " +
				"spelling and capitals against the Yarn scripts." + Where(ctx),
				ctx.Where);
		}

		internal static void WarnNoTarget(Context ctx, string target)
		{
			if (!s_warned.Add(ctx.Name + "|target|" + target)) return;
			FaceCueConsole.Warning(
				Headline(ctx) + " Found Nobody Named " + FaceCueConsole.Value(target) + ".",
				"Whom to look at is a Yarn Character's name, player, speaker, or the name of an object in the scene, and " +
				"nothing has this one, so nothing plays." + Where(ctx),
				ctx.Where);
		}

		internal static void WarnLooksAtItself(Context ctx, FaceCueBrain brain, string word)
		{
			if (!s_warned.Add(ctx.Name + "|itself|" + word)) return;
			FaceCueConsole.Warning(
				Headline(ctx) + " Has " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + " Look at Itself.",
				"Who looks and whom it looks at are both " + FaceCueConsole.Value(word) + ", and a character can't look at " +
				"itself, so nothing plays and the character keeps the look it has. Name someone else to look at." + Where(ctx),
				ctx.Where);
		}

		internal static void WarnSpeakerUnknown(Context ctx, YarnNextSpeaker.Refusal refusal)
		{
			if (!s_warned.Add(ctx.Name + "|speaker|" + refusal + "|" + ctx.Node)) return;
			string why = refusal switch
			{
				YarnNextSpeaker.Refusal.DifferentSpeakers =>
					"Which line comes next depends on how the dialogue goes from here, and those lines have different speakers.",
				YarnNextSpeaker.Refusal.Narration => "The next line names no speaker.",
				YarnNextSpeaker.Refusal.MenuFirst => "A set of choices comes before the next line.",
				YarnNextSpeaker.Refusal.EndFirst => "The dialogue ends before another line.",
				YarnNextSpeaker.Refusal.JumpNamedAtRunTime =>
					"The dialogue jumps to a node it names only while the game runs, so the next line can't be read ahead.",
				YarnNextSpeaker.Refusal.NoText =>
					"This Yarn Project keeps its lines in Unity Localization, where FaceCue can't read who speaks a line before it plays.",
				YarnNextSpeaker.Refusal.NoRunner =>
					"This Dialogue Runner has no FaceCue Voice Over presenter, so FaceCue doesn't follow its dialogue.",
				_ => "FaceCue couldn't find the command in the Yarn script to read on from it.",
			};
			FaceCueConsole.Warning(
				Headline(ctx) + " Can't Tell Who Speaks Next.",
				why + " So nothing plays. Name the character in place of speaker." + Where(ctx),
				ctx.Where);
		}

		internal static void WarnNoEmotionDriver(Context ctx, FaceCueBrain brain)
		{
			if (!s_warned.Add("emotion|driver|" + brain.GetInstanceKey())) return;
			FaceCueConsole.Warning(
				Headline(ctx) + " Found No Emotion Driver on " + FaceCueConsole.Value(brain.name) + ".",
				"The character has no Emotion driver, so the emotion does not play. Add an Emotion driver to the character." +
				Where(ctx),
				ctx.Where);
		}

		internal static void WarnEmotionCannotHold(Context ctx)
		{
			if (!s_warned.Add("emotion|hold|")) return;
			FaceCueConsole.Warning(
				Headline(ctx) + " Can't Hold an Emotion.",
				"An emotion always ends, so hold plays it in its own timing. Give it a length to make it last longer." + Where(ctx),
				ctx.Where);
		}

		internal static void WarnCannotWait(Context ctx)
		{
			if (!s_warned.Add(ctx.Name + "|wait|")) return;
			FaceCueConsole.Warning(
				Headline(ctx) + " Can't Be Waited For.",
				"It lasts until its line ends or until it is cleared, so the dialogue would never go on. It plays without " +
				"waiting. Give it a length to wait for it." + Where(ctx),
				ctx.Where);
		}

		internal static void WarnNoLine(Context ctx)
		{
			if (!s_warned.Add(ctx.Name + "|no line|")) return;
			FaceCueConsole.Warning(
				Headline(ctx) + " Has No Line to End With.",
				"Its Dialogue Runner has no FaceCue Voice Over presenter, so FaceCue can't tell when the next line ends, and " +
				"the effect plays as if it had no length. Add the FaceCue Voice Over presenter to the runner, or give the " +
				"command a length." + Where(ctx),
				ctx.Where);
		}
	}
}
#endif
