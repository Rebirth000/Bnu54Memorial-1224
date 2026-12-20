// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_DIALOGUE_SYSTEM
using System;
using System.Collections.Generic;
using System.Globalization;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	internal static class FaceCueSequencerCommands
	{

		internal enum LengthKind
		{

			Own,
			Seconds,

			Line,

			Hold,
		}

		internal const string LineWord = "line";
		internal const string HoldWord = "hold";
		internal const string UntilName = "until";
		private const string ClearWord = "clear";

		private static readonly HashSet<string> s_warned = new HashSet<string>();


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetWarningsForSession() => s_warned.Clear();


		internal sealed class Arguments
		{
			internal readonly List<string> Slots = new List<string>(4);
			internal readonly List<string> Words = new List<string>(4);
			internal readonly List<string> Names = new List<string>(4);
			internal readonly List<string> Values = new List<string>(4);
			internal readonly List<string> Ignored = new List<string>(2);
			internal bool Clear;

			internal string Slot(int index) => index < Slots.Count ? Slots[index] : "";

			internal bool Has(string word)
			{
				for (int i = 0; i < Words.Count; i++)
					if (string.Equals(Words[i], word, StringComparison.OrdinalIgnoreCase)) return true;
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
				value = null;
				return false;
			}
		}



		internal static Arguments Read(string[] parameters, int slotCount, string[] words, string[] names)
		{
			var args = new Arguments();
			if (parameters == null) return args;
			for (int i = 0; i < parameters.Length; i++)
			{
				string arg = parameters[i] != null ? parameters[i].Trim() : "";
				if (i == 0 && string.Equals(arg, ClearWord, StringComparison.OrdinalIgnoreCase))
				{
					args.Clear = true;
					continue;
				}

				int equals = arg.IndexOf('=');
				if (equals > 0)
				{
					string name = arg.Substring(0, equals).Trim();
					if (Contains(names, name))
					{
						args.Names.Add(name);
						args.Values.Add(arg.Substring(equals + 1).Trim());
						continue;
					}
				}

				if (arg.Length > 0 && Contains(words, arg)) args.Words.Add(arg);
				else if (args.Slots.Count < slotCount) args.Slots.Add(arg);
				else if (arg.Length > 0) args.Ignored.Add(arg);
			}
			return args;
		}

		private static bool Contains(string[] list, string value)
		{
			for (int i = 0; i < list.Length; i++)
				if (string.Equals(list[i], value, StringComparison.OrdinalIgnoreCase)) return true;
			return false;
		}

		internal static bool TryNumber(string text, out float value) =>
			float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);



		internal static float NumberOr(string text, float fallback, string command, string shownAs, Object context)
		{
			if (string.IsNullOrEmpty(text)) return fallback;
			if (TryNumber(text, out float value)) return value;
			WarnIgnored(command, shownAs, context);
			return fallback;
		}

		internal static float? OptionalNumber(Arguments args, string name, string command, Object context)
		{
			if (!args.TryGet(name, out string text)) return null;
			if (TryNumber(text, out float value)) return value;
			WarnIgnored(command, name + "=" + text, context);
			return null;
		}




		internal static bool TryLength(Arguments args, int slot, float lineStartedAt, string command, Object context,
			out LengthKind kind, out float seconds)
		{
			kind = LengthKind.Own;
			seconds = -1f;
			if (args.TryGet(UntilName, out string untilText))
			{
				if (TryNumber(untilText, out float until))
				{
					kind = LengthKind.Seconds;
					seconds = until - (DialogueTime.time - lineStartedAt);
				}
				else WarnIgnored(command, UntilName + "=" + untilText, context);
			}

			string text = args.Slot(slot);
			if (kind == LengthKind.Own && text.Length > 0)
			{
				if (!TryNumber(text, out float value)) WarnIgnored(command, text, context);
				else if (value >= 0f)
				{
					kind = LengthKind.Seconds;
					seconds = value;
				}
			}

			for (int i = 0; i < args.Words.Count; i++)
			{
				string word = args.Words[i];
				LengthKind asked = string.Equals(word, LineWord, StringComparison.OrdinalIgnoreCase) ? LengthKind.Line
					: string.Equals(word, HoldWord, StringComparison.OrdinalIgnoreCase) ? LengthKind.Hold
					: LengthKind.Own;
				if (asked == LengthKind.Own) continue;
				if (kind == LengthKind.Own) kind = asked;
				else WarnIgnored(command, word, context);
			}
			return kind != LengthKind.Seconds || seconds > 0f;
		}

		internal static FaceCueDialogueSystemIntegrationManager ManagerFor(Sequencer sequencer)
		{
			FaceCueDialogueSystemIntegrationManager manager =
				sequencer != null ? sequencer.GetComponent<FaceCueDialogueSystemIntegrationManager>() : null;
			if (manager == null && DialogueManager.hasInstance)
			{
				manager = DialogueManager.instance.GetComponent<FaceCueDialogueSystemIntegrationManager>();

				if (manager == null) manager = FaceCueDialogueSystemIntegrationManager.AddDefault(DialogueManager.instance, forCommand: true);
			}
			return manager != null && manager.isActiveAndEnabled ? manager : null;
		}


		internal static FaceCueBrain SubjectBrain(string command, string specifier, Transform speaker, Transform listener,
			Object context)
		{
			Transform subject = SequencerTools.GetSubject(specifier, speaker, listener);
			if (subject == null)
			{
				WarnNoObject(command, string.IsNullOrEmpty(specifier) ? "speaker" : specifier, context);
				return null;
			}

			FaceCueBrain brain = BrainOf(subject);
			if (brain == null) WarnNoCharacter(command, subject, context);
			return brain;
		}



		internal static FaceCueBrain BrainOf(Transform subject) => CharacterOf(subject) as FaceCueBrain;

		internal static FaceCueCharacter CharacterOf(Transform subject)
		{
			FaceCueCharacter character = null;
			FaceCueDialogueSystemBridge bridge = BridgeOn(subject);
			if (bridge != null) character = bridge.Character;
			if (character == null) character = DialogueCharacterRef.Resolve(subject.gameObject).Character;
			return character;
		}

		private static FaceCueDialogueSystemBridge BridgeOn(Transform subject)
		{
			FaceCueDialogueSystemBridge bridge = subject.GetComponent<FaceCueDialogueSystemBridge>();
			if (bridge == null) bridge = subject.GetComponentInParent<FaceCueDialogueSystemBridge>();
			if (bridge == null) bridge = subject.GetComponentInChildren<FaceCueDialogueSystemBridge>();
			return bridge;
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




		internal static bool ClaimOnce(string key) => s_warned.Add(key);

		internal static void WarnIgnoredArguments(string command, Arguments args, Object context)
		{
			for (int i = 0; i < args.Ignored.Count; i++) WarnIgnored(command, args.Ignored[i], context);
		}

		internal static void WarnIgnored(string command, string argument, Object context)
		{
			if (!s_warned.Add(command + "|ignored|" + argument)) return;
			DialogueSystemConsole.Warning(
				command + " Ignored " + DialogueSystemConsole.Value(argument) + ".",
				"It is not one of the command's settings, or not a value the command can read, so the command plays without " +
				"it. Check it against the FaceCue commands on the Dialogue System page of the FaceCue documentation.",
				context);
		}

		internal static void WarnNoManager(Object context)
		{
			if (!s_warned.Add("|manager|")) return;
			DialogueSystemConsole.Warning(
				"FaceCue Commands Need the Dialogue System Integration Manager.",
				"Without a FaceCue Dialogue System Integration Manager on the Dialogue Manager, nothing can give a look back " +
				"or end a thought held until cleared, so those do not play, and nothing ends an effect with its line, so " +
				"emotions and thoughts run their own length. Add the manager to the Dialogue Manager's object.",
				context);
		}

		internal static void WarnNamesNothing(string command, string what, Object context)
		{
			if (!s_warned.Add(command + "|nothing|")) return;
			DialogueSystemConsole.Warning(
				command + " Names No " + what + ".",
				"Its first argument is the " + what.ToLowerInvariant() + ", and it is empty, so nothing plays.",
				context);
		}

		internal static void WarnNoObject(string command, string specifier, Object context)
		{
			if (!s_warned.Add(command + "|object|" + specifier)) return;
			DialogueSystemConsole.Warning(
				command + " Found No Object for " + DialogueSystemConsole.Value(specifier) + ".",
				"The Dialogue System found nothing by that name in the scene, so nothing plays. Check the name, or use " +
				"speaker, listener or actor:Name.",
				context);
		}

		internal static void WarnLooksAtItself(string command, string specifier, bool subjectLeftOut, FaceCueBrain brain,
			Object context)
		{
			if (!s_warned.Add(command + "|itself|" + (subjectLeftOut ? "" : specifier))) return;
			DialogueSystemConsole.Warning(
				command + " Has " + DialogueSystemConsole.Value(brain.name) + " Look at Itself.",
				(subjectLeftOut
					? "Its target is " + DialogueSystemConsole.Value(specifier) + ", and with no subject named, the one who " +
					  "looks is the line's speaker as well."
					: "Its target and its subject are both " + DialogueSystemConsole.Value(specifier) + ".") +
				" A character can't look at itself, so nothing plays and the character keeps the look it has. Name someone " +
				"else as the target.",
				context);
		}

		private static void WarnNoCharacter(string command, Transform subject, Object context)
		{
			if (!s_warned.Add(command + "|character|" + subject.name)) return;
			DialogueSystemConsole.Warning(
				command + " Found No FaceCue Character on " + DialogueSystemConsole.Value(subject.name) + ".",
				"The command plays on a FaceCue character, and this object has none, so nothing plays. Name a character " +
				"FaceCue is set up on, or set FaceCue up on this one.",
				context);
		}

		internal static void WarnNoEmotionDriver(FaceCueBrain brain, Object context)
		{
			if (!s_warned.Add("|emotion driver|" + brain.name)) return;
			DialogueSystemConsole.Warning(
				"FaceCueEmotion Found No Emotion Driver on " + DialogueSystemConsole.Value(brain.name) + ".",
				"The character has no Emotion driver, so the emotion does not play. Add an Emotion driver to the character.",
				context);
		}

		internal static void WarnNoLine(string command, Object context)
		{
			if (!s_warned.Add(command + "|no line|")) return;
			DialogueSystemConsole.Warning(
				command + " Has No Line to End With.",
				"This sequence belongs to no line, so the effect plays as if it had no length. Give it a length instead.",
				context);
		}

		internal static void WarnEmotionCannotHold(Object context)
		{
			if (!s_warned.Add("|emotion hold|")) return;
			DialogueSystemConsole.Warning(
				"FaceCueEmotion Can't Be Held.",
				"An emotion always ends, so hold plays it in its own timing. Give it a length to make it last longer.",
				context);
		}
	}
}
#endif
