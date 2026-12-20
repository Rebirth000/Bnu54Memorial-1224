// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal static class YarnGazeCommand
	{
		private const string EyesWord = "eyes";
		private const string MouthWord = "mouth";
		private const string BodyWord = "body";
		private const string RelaxationName = "relaxation";
		private const string BalanceName = "balance";

		private static readonly string[] s_switches = { EyesWord, MouthWord, BodyWord };
		private static readonly string[] s_names = { RelaxationName, BalanceName };

		internal static YarnTask Run(YarnCommands.Context ctx, IReadOnlyList<string> words)
		{
			bool plays = YarnCommands.Read(ctx, words, 2, s_switches, s_names, out YarnCommands.Words read);
			FaceCueBrain? brain = YarnCommands.Subject(ctx, read);
			if (brain == null) return YarnTask.CompletedTask;
			if (read.Clear)
			{
				ctx.Manager.ClearEffects(brain, DialogueEffectKind.Gaze);
				return YarnTask.CompletedTask;
			}

			string target = read.Slot(1);
			if (target.Length == 0)
			{
				YarnCommands.WarnNamesNothing(ctx, "Target");
				return YarnTask.CompletedTask;
			}
			if (!plays) return YarnTask.CompletedTask;

			DialogueCharacterRef aim = YarnCommands.Target(ctx, target);
			if (aim.IsEmpty) return YarnTask.CompletedTask;


			if (aim.Character != null && aim.Character == brain)
			{
				if (string.Equals(read.Slot(0), target, StringComparison.OrdinalIgnoreCase))
					YarnCommands.WarnLooksAtItself(ctx, brain, target);
				return YarnTask.CompletedTask;
			}

			bool waits = read.Wait;
			if (waits && read.Length != YarnCommands.LengthKind.Seconds)
			{
				YarnCommands.WarnCannotWait(ctx);
				waits = false;
			}
			if (!waits && read.Delay <= 0f)
			{
				Look(ctx, brain, aim, read);
				return YarnTask.CompletedTask;
			}
			if (!waits)
			{
				LookLater(ctx, brain, aim, read).Forget();
				return YarnTask.CompletedTask;
			}
			return LookAndWait(ctx, brain, aim, read);
		}

		private static async YarnTask LookLater(YarnCommands.Context ctx, FaceCueBrain brain, DialogueCharacterRef aim,
			YarnCommands.Words read)
		{
			await YarnCommands.AfterDelay(read.Delay);
			if (brain != null && ctx.Manager != null && ctx.Manager.isActiveAndEnabled) Look(ctx, brain, aim, read);
		}

		private static async YarnTask LookAndWait(YarnCommands.Context ctx, FaceCueBrain brain, DialogueCharacterRef aim,
			YarnCommands.Words read)
		{
			if (read.Delay > 0f)
			{
				await YarnTask.Delay(TimeSpan.FromSeconds(read.Delay), ctx.Hurry).SuppressCancellationThrow();

				if (ctx.Hurry.IsCancellationRequested || brain == null) return;
			}
			object? owner = Look(ctx, brain, aim, read);
			if (owner != null) await YarnCommands.UntilLookEnds(brain, owner, read.Seconds, ctx);
		}


		private static object? Look(YarnCommands.Context ctx, FaceCueBrain brain, DialogueCharacterRef aim, YarnCommands.Words read)
		{
			var style = new LookStyle
			{
				PaceRelaxation = YarnCommands.Optional(ctx, read, RelaxationName),
				LookBalance = YarnCommands.Optional(ctx, read, BalanceName),
			};
			LookAtPart part = read.Has(MouthWord) ? LookAtPart.Mouth : read.Has(BodyWord) ? LookAtPart.Body : LookAtPart.Eyes;
			var owner = new object();
			if (aim.Character != null)
			{
				ctx.Manager.ClearEffects(brain, DialogueEffectKind.Gaze);
				brain.SetLookTargetCharacter(owner, aim.Character, part, style);
			}
			else if (aim.Transform != null)
			{
				ctx.Manager.ClearEffects(brain, DialogueEffectKind.Gaze);
				brain.SetLookTarget(owner, YarnCommands.LookPointOf(aim.Transform), style);
			}
			else return null;

			float length = read.Length == YarnCommands.LengthKind.Seconds ? read.Seconds : -1f;
			object? line = null;
			if (read.Length == YarnCommands.LengthKind.Line)
			{
				line = ctx.Manager.CommandLineFor(ctx.Runner);
				if (line == null) YarnCommands.WarnNoLine(ctx);
			}
			ctx.Manager.KeepGaze(brain, owner, length, line, false);
			return owner;
		}
	}
}
#endif
