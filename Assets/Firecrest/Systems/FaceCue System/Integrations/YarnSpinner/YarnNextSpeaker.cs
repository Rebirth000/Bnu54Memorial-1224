// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using Yarn;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal static class YarnNextSpeaker
	{

		internal enum Refusal
		{
			None,
			NoRunner,
			NoScript,
			CommandNotPlaced,
			DifferentSpeakers,
			Narration,
			MenuFirst,
			EndFirst,
			JumpNamedAtRunTime,
			NoText,
		}

		private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;



		private static readonly PropertyInfo? s_nodes = typeof(Program).GetProperty("Nodes");
		private static readonly PropertyInfo? s_instructions = typeof(Node).GetProperty("Instructions");

		private static bool s_counterLooked;
		private static FieldInfo? s_vm;
		private static FieldInfo? s_state;
		private static FieldInfo? s_programCounter;


		internal static bool CounterReadable
		{
			get
			{
				LookForCounter();
				return s_programCounter != null;
			}
		}



		internal static string? Find(DialogueRunner? runner, IReadOnlyList<string> words, string? lastLineId,
			Func<string, string?> speakerOf, out Refusal refusal)
		{
			refusal = Refusal.NoRunner;
			if (runner == null) return null;
			return FindInProject(runner.YarnProject, runner.Dialogue.CurrentNode, ReadCounter(runner.Dialogue), words, lastLineId,
				speakerOf, out refusal);
		}


		internal static string? FindInProject(YarnProject? project, string? node, int counter, IReadOnlyList<string> words,
			string? lastLineId, Func<string, string?> speakerOf, out Refusal refusal)
		{
			refusal = Refusal.NoScript;
			IDictionary<string, Node>? nodes = project != null && project.Program != null ? NodesOf(project.Program) : null;
			if (nodes == null || node == null) return null;
			return FindIn(nodes, node, counter, words, lastLineId, speakerOf, out refusal);
		}


		internal static int IndexOfCommand(YarnProject project, string node, IReadOnlyList<string> words, int copy)
		{
			IDictionary<string, Node>? nodes = project.Program != null ? NodesOf(project.Program) : null;
			IList<Instruction>? list = nodes != null && nodes.TryGetValue(node, out Node found) ? InstructionsOf(found) : null;
			if (list == null) return -1;
			int seen = 0;
			for (int i = 0; i < list.Count; i++)
				if (IsCommand(list[i], words) && ++seen == copy) return i;
			return -1;
		}


		internal static string? FindIn(IDictionary<string, Node> nodes, string node, int counter, IReadOnlyList<string> words,
			string? lastLineId, Func<string, string?> speakerOf, out Refusal refusal)
		{
			refusal = Refusal.NoScript;
			IList<Instruction>? list = nodes.TryGetValue(node, out Node current) ? InstructionsOf(current) : null;
			if (list == null) return null;

			int at = PlaceByCounter(counter, list, words);
			if (at >= 0) return FirstSpeaker(nodes, node, at + 1, speakerOf, out refusal);

			List<int> places = PlaceByText(list, words, lastLineId);
			refusal = Refusal.CommandNotPlaced;
			string? speaker = null;
			for (int i = 0; i < places.Count; i++)
			{
				string? next = FirstSpeaker(nodes, node, places[i] + 1, speakerOf, out refusal);
				if (next == null) return null;
				if (speaker != null && !string.Equals(speaker, next, StringComparison.Ordinal))
				{
					refusal = Refusal.DifferentSpeakers;
					return null;
				}
				speaker = next;
			}
			return speaker;
		}

		internal static IDictionary<string, Node>? NodesOf(Program program) =>
			s_nodes != null ? s_nodes.GetValue(program) as IDictionary<string, Node> : null;

		internal static IList<Instruction>? InstructionsOf(Node node) =>
			s_instructions != null ? s_instructions.GetValue(node) as IList<Instruction> : null;

		private static void LookForCounter()
		{
			if (s_counterLooked) return;
			s_counterLooked = true;
			s_vm = typeof(Dialogue).GetField("vm", Fields);
			s_state = s_vm?.FieldType.GetField("state", Fields);
			s_programCounter = s_state?.FieldType.GetField("programCounter", Fields);
			if (s_programCounter != null && s_programCounter.FieldType != typeof(int)) s_programCounter = null;
		}


		private static int ReadCounter(Dialogue dialogue)
		{
			LookForCounter();
			if (s_programCounter == null) return -1;
			object? vm = s_vm!.GetValue(dialogue);
			object? state = vm != null ? s_state!.GetValue(vm) : null;
			return state != null ? (int)s_programCounter.GetValue(state) : -1;
		}


		private static int PlaceByCounter(int counter, IList<Instruction> list, IReadOnlyList<string> words)
		{
			for (int at = counter; at >= counter - 1 && at >= 0; at--)
				if (at < list.Count && IsCommand(list[at], words)) return at;
			return -1;
		}



		private static List<int> PlaceByText(IList<Instruction> list, IReadOnlyList<string> words, string? lastLineId)
		{
			var found = new List<int>(1);
			var starts = new List<int>(2);
			for (int i = 0; i < list.Count && lastLineId != null; i++)
			{
				Instruction ins = list[i];
				if (ins.InstructionTypeCase == Instruction.InstructionTypeOneofCase.RunLine && ins.RunLine.LineID == lastLineId)
					starts.Add(i + 1);
				else if (ins.InstructionTypeCase == Instruction.InstructionTypeOneofCase.AddOption && ins.AddOption.LineID == lastLineId)
					starts.Add(ins.AddOption.Destination);
			}
			if (starts.Count == 0) starts.Add(0);

			var seen = new HashSet<int>();
			var stack = new Stack<int>(starts);
			while (stack.Count > 0)
			{
				int i = stack.Pop();
				if (i < 0 || i >= list.Count || !seen.Add(i)) continue;
				Instruction ins = list[i];
				switch (ins.InstructionTypeCase)
				{
					case Instruction.InstructionTypeOneofCase.RunLine:
					case Instruction.InstructionTypeOneofCase.RunNode:
					case Instruction.InstructionTypeOneofCase.Return:
					case Instruction.InstructionTypeOneofCase.Stop:
					case Instruction.InstructionTypeOneofCase.PeekAndJump:
					case Instruction.InstructionTypeOneofCase.PeekAndRunNode:
					case Instruction.InstructionTypeOneofCase.PeekAndDetourToNode:
						break;
					case Instruction.InstructionTypeOneofCase.RunCommand:
						if (IsCommand(ins, words)) found.Add(i);
						stack.Push(i + 1);
						break;
					case Instruction.InstructionTypeOneofCase.ShowOptions:
					case Instruction.InstructionTypeOneofCase.SelectSaliencyCandidate:
						foreach (int d in Destinations(list, i)) stack.Push(d);
						if (i + 1 < list.Count && list[i + 1].InstructionTypeCase == Instruction.InstructionTypeOneofCase.JumpIfFalse)
							stack.Push(list[i + 1].JumpIfFalse.Destination);
						break;
					default:
						PushNext(list, i, stack);
						break;
				}
			}
			return found;
		}


		private static string? FirstSpeaker(IDictionary<string, Node> nodes, string startNode, int startIndex,
			Func<string, string?> speakerOf, out Refusal refusal)
		{
			refusal = Refusal.None;
			string? speaker = null;
			var seen = new HashSet<(string, int, string?, int)>();
			var paths = new Stack<Spot>();
			paths.Push(new Spot(startNode, startIndex, null));
			while (paths.Count > 0)
			{
				Spot s = paths.Pop();

				if (s.Depth > MaxDetours)
				{
					refusal = Refusal.JumpNamedAtRunTime;
					return null;
				}
				if (!seen.Add((s.Node, s.Index, s.Return?.Node, s.Return?.Index ?? -1))) continue;
				IList<Instruction>? list = nodes.TryGetValue(s.Node, out Node node) ? InstructionsOf(node) : null;
				if (list == null)
				{
					refusal = Refusal.JumpNamedAtRunTime;
					return null;
				}
				if (s.Index >= list.Count)
				{
					if (!Back(s, paths))
					{
						refusal = Refusal.EndFirst;
						return null;
					}
					continue;
				}

				Instruction ins = list[s.Index];
				switch (ins.InstructionTypeCase)
				{
					case Instruction.InstructionTypeOneofCase.RunLine:
						string? who = speakerOf(ins.RunLine.LineID);
						if (who == null)
						{
							refusal = Refusal.Narration;
							return null;
						}
						if (who.Length == 0)
						{
							refusal = Refusal.NoText;
							return null;
						}
						if (speaker != null && !string.Equals(speaker, who, StringComparison.Ordinal))
						{
							refusal = Refusal.DifferentSpeakers;
							return null;
						}
						speaker = who;
						break;
					case Instruction.InstructionTypeOneofCase.ShowOptions:
						refusal = Refusal.MenuFirst;
						return null;
					case Instruction.InstructionTypeOneofCase.SelectSaliencyCandidate:
						foreach (int d in Destinations(list, s.Index)) paths.Push(new Spot(s.Node, d, s.Return));
						if (CanSkipGroup(list, s.Index, out int skip)) paths.Push(new Spot(s.Node, skip, s.Return));
						break;
					case Instruction.InstructionTypeOneofCase.RunNode:
						paths.Push(new Spot(ins.RunNode.NodeName, 0, null));
						break;
					case Instruction.InstructionTypeOneofCase.DetourToNode:
						paths.Push(new Spot(ins.DetourToNode.NodeName, 0, new Spot(s.Node, s.Index + 1, s.Return)));
						break;
					case Instruction.InstructionTypeOneofCase.Return:
						if (!Back(s, paths))
						{
							refusal = Refusal.EndFirst;
							return null;
						}
						break;
					case Instruction.InstructionTypeOneofCase.Stop:
						refusal = Refusal.EndFirst;
						return null;
					case Instruction.InstructionTypeOneofCase.PeekAndJump:
					case Instruction.InstructionTypeOneofCase.PeekAndRunNode:
					case Instruction.InstructionTypeOneofCase.PeekAndDetourToNode:
						refusal = Refusal.JumpNamedAtRunTime;
						return null;
					default:
						Instruction.InstructionTypeOneofCase kind = ins.InstructionTypeCase;
						if (kind == Instruction.InstructionTypeOneofCase.JumpTo)
							paths.Push(new Spot(s.Node, ins.JumpTo.Destination, s.Return));
						else if (kind == Instruction.InstructionTypeOneofCase.JumpIfFalse)
						{
							paths.Push(new Spot(s.Node, s.Index + 1, s.Return));
							paths.Push(new Spot(s.Node, ins.JumpIfFalse.Destination, s.Return));
						}
						else paths.Push(new Spot(s.Node, s.Index + 1, s.Return));
						break;
				}
			}
			if (speaker == null) refusal = Refusal.EndFirst;
			return speaker;
		}

		private const int MaxDetours = 16;


		private sealed class Spot
		{
			internal readonly string Node;
			internal readonly int Index;
			internal readonly Spot? Return;
			internal readonly int Depth;

			internal Spot(string node, int index, Spot? back)
			{
				Node = node;
				Index = index;
				Return = back;
				Depth = back != null ? back.Depth + 1 : 0;
			}
		}



		private static bool Back(Spot s, Stack<Spot> paths)
		{
			if (s.Return == null) return false;
			paths.Push(s.Return);
			return true;
		}

		private static void PushNext(IList<Instruction> list, int i, Stack<int> stack)
		{
			Instruction ins = list[i];
			if (ins.InstructionTypeCase == Instruction.InstructionTypeOneofCase.JumpTo) stack.Push(ins.JumpTo.Destination);
			else if (ins.InstructionTypeCase == Instruction.InstructionTypeOneofCase.JumpIfFalse)
			{
				stack.Push(i + 1);
				stack.Push(ins.JumpIfFalse.Destination);
			}
			else stack.Push(i + 1);
		}


		private static IEnumerable<int> Destinations(IList<Instruction> list, int at)
		{
			for (int i = at - 1; i >= 0; i--)
			{
				Instruction ins = list[i];
				switch (ins.InstructionTypeCase)
				{
					case Instruction.InstructionTypeOneofCase.AddOption:
						yield return ins.AddOption.Destination;
						break;
					case Instruction.InstructionTypeOneofCase.AddSaliencyCandidate:
						yield return ins.AddSaliencyCandidate.Destination;
						break;
					case Instruction.InstructionTypeOneofCase.PushBool:
					case Instruction.InstructionTypeOneofCase.PushFloat:
					case Instruction.InstructionTypeOneofCase.PushString:
					case Instruction.InstructionTypeOneofCase.PushVariable:
					case Instruction.InstructionTypeOneofCase.CallFunc:
						break;
					default:
						yield break;
				}
			}
		}



		private static bool CanSkipGroup(IList<Instruction> list, int at, out int skip)
		{
			skip = -1;
			if (at + 1 >= list.Count || list[at + 1].InstructionTypeCase != Instruction.InstructionTypeOneofCase.JumpIfFalse)
				return false;
			skip = list[at + 1].JumpIfFalse.Destination;
			for (int i = at - 1; i > 0; i--)
			{
				if (list[i].InstructionTypeCase != Instruction.InstructionTypeOneofCase.AddSaliencyCandidate) break;
				Instruction condition = list[i - 1];
				if (condition.InstructionTypeCase != Instruction.InstructionTypeOneofCase.PushBool || !condition.PushBool.Value)
					return true;
				i--;
			}
			return false;
		}


		private static bool IsCommand(Instruction ins, IReadOnlyList<string> words)
		{
			if (ins.InstructionTypeCase != Instruction.InstructionTypeOneofCase.RunCommand) return false;
			List<string> written = new List<string>(DialogueRunner.SplitCommandText(ins.RunCommand.CommandText));
			if (written.Count != words.Count) return false;
			for (int i = 0; i < written.Count; i++)
			{
				if (written[i].IndexOf('{') >= 0) continue;
				if (!string.Equals(written[i], words[i], StringComparison.Ordinal)) return false;
			}
			return true;
		}
	}
}
#endif
