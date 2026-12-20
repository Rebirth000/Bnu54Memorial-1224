// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#if FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal static class YarnThinkCommand
	{
		private const string NoLookAwayWord = "nolookaway";
		private const string UpWord = "up";
		private const string DownWord = "down";
		private const string LeftWord = "left";
		private const string RightWord = "right";
		private const string VerticalName = "vertical";
		private const string HorizontalName = "horizontal";
		private const string AwayName = "away";
		private const string BackName = "back";
		private const string HeadShareName = "headshare";
		private const string EyeStretchName = "eyestretch";

		private static readonly string[] s_switches = { NoLookAwayWord, UpWord, DownWord, LeftWord, RightWord };
		private static readonly string[] s_names = { VerticalName, HorizontalName, AwayName, BackName, HeadShareName, EyeStretchName };

		internal static YarnTask Run(YarnCommands.Context ctx, IReadOnlyList<string> words)
		{
			bool plays = YarnCommands.Read(ctx, words, 1, s_switches, s_names, out YarnCommands.Words read);
			FaceCueBrain? brain = YarnCommands.Subject(ctx, read);
			if (brain == null) return YarnTask.CompletedTask;
			if (read.Clear)
			{
				ctx.Manager.ClearEffects(brain, DialogueEffectKind.Thinking);
				return YarnTask.CompletedTask;
			}
			if (!plays) return YarnTask.CompletedTask;

			bool waits = read.Wait;
			if (waits && (read.Length == YarnCommands.LengthKind.Line || read.Length == YarnCommands.LengthKind.Hold))
			{
				YarnCommands.WarnCannotWait(ctx);
				waits = false;
			}
			if (!waits && read.Delay <= 0f)
			{
				Think(ctx, brain, read);
				return YarnTask.CompletedTask;
			}
			if (!waits)
			{
				ThinkLater(ctx, brain, read).Forget();
				return YarnTask.CompletedTask;
			}
			return ThinkAndWait(ctx, brain, read);
		}

		private static async YarnTask ThinkLater(YarnCommands.Context ctx, FaceCueBrain brain, YarnCommands.Words read)
		{
			await YarnCommands.AfterDelay(read.Delay);
			if (brain != null && ctx.Manager != null && ctx.Manager.isActiveAndEnabled) Think(ctx, brain, read);
		}

		private static async YarnTask ThinkAndWait(YarnCommands.Context ctx, FaceCueBrain brain, YarnCommands.Words read)
		{
			if (read.Delay > 0f)
			{
				await YarnTask.Delay(TimeSpan.FromSeconds(read.Delay), ctx.Hurry).SuppressCancellationThrow();

				if (ctx.Hurry.IsCancellationRequested || brain == null) return;
			}
			IDriveHandle? handle = Think(ctx, brain, read);
			await YarnCommands.UntilFinished(handle, ctx);
		}

		private static IDriveHandle? Think(YarnCommands.Context ctx, FaceCueBrain brain, YarnCommands.Words read)
		{
			bool lookAway = !read.Has(NoLookAwayWord);
			LookAwayRequest request = ReadRequest(ctx, read);

			IDriveHandle handle;
			object? line = null;
			switch (read.Length)
			{
				case YarnCommands.LengthKind.Hold:
					handle = brain.HoldThinking(lookAway, request);
					break;
				case YarnCommands.LengthKind.Line:
					line = ctx.Manager.CommandLineFor(ctx.Runner);
					if (line == null)
					{
						YarnCommands.WarnNoLine(ctx);
						handle = brain.StartThinking(-1f, lookAway, request);
					}
					else handle = brain.HoldThinking(lookAway, request);
					break;
				case YarnCommands.LengthKind.Seconds:
					handle = brain.StartThinking(read.Seconds, lookAway, request);
					break;
				default:
					handle = brain.StartThinking(-1f, lookAway, request);
					break;
			}
			ctx.Manager.KeepEffect(DialogueEffectKind.Thinking, brain, handle, line, false);
			return handle;
		}

		private static LookAwayRequest ReadRequest(YarnCommands.Context ctx, YarnCommands.Words read)
		{
			var request = new LookAwayRequest();
			if (read.Has(UpWord)) request.Vertical = LookAwayVertical.Up;
			else if (read.Has(DownWord)) request.Vertical = LookAwayVertical.Down;
			if (read.Has(LeftWord)) request.Side = LookAwaySide.Left;
			else if (read.Has(RightWord)) request.Side = LookAwaySide.Right;
			request.VerticalDeg = YarnCommands.Optional(ctx, read, VerticalName);
			request.HorizontalDeg = YarnCommands.Optional(ctx, read, HorizontalName);
			request.AwayPaceMs = YarnCommands.Optional(ctx, read, AwayName);
			request.BackPaceMs = YarnCommands.Optional(ctx, read, BackName);
			request.HeadShare = YarnCommands.Optional(ctx, read, HeadShareName);
			request.EyeStretch = YarnCommands.Optional(ctx, read, EyeStretchName);
			return request;
		}
	}
}
#endif
