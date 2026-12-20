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
	internal static class YarnEmotionCommand
	{
		private const string ResidualMoodWord = "residualmood";
		private const string IntensityName = "intensity";
		private const string BlendName = "blend";
		private const string RepeatName = "repeat";

		private static readonly string[] s_switches = { ResidualMoodWord };
		private static readonly string[] s_names = { IntensityName, BlendName, RepeatName };

		internal static YarnTask Run(YarnCommands.Context ctx, IReadOnlyList<string> words)
		{
			bool plays = YarnCommands.Read(ctx, words, 2, s_switches, s_names, out YarnCommands.Words read);
			FaceCueBrain? brain = YarnCommands.Subject(ctx, read);
			if (brain == null) return YarnTask.CompletedTask;
			if (read.Clear)
			{
				ctx.Manager.ClearEffects(brain, DialogueEffectKind.Emotion);
				return YarnTask.CompletedTask;
			}

			string emotion = read.Slot(1);
			if (emotion.Length == 0)
			{
				YarnCommands.WarnNamesNothing(ctx, "Emotion");
				return YarnTask.CompletedTask;
			}
			if (brain.Emotion == null)
			{
				YarnCommands.WarnNoEmotionDriver(ctx, brain);
				return YarnTask.CompletedTask;
			}
			if (!plays) return YarnTask.CompletedTask;
			if (read.Length == YarnCommands.LengthKind.Hold)
			{
				YarnCommands.WarnEmotionCannotHold(ctx);
				read.Length = YarnCommands.LengthKind.Own;
			}

			bool waits = read.Wait;
			if (waits && read.Length == YarnCommands.LengthKind.Line)
			{
				YarnCommands.WarnCannotWait(ctx);
				waits = false;
			}
			if (!waits && read.Delay <= 0f)
			{
				Play(ctx, brain, emotion, read);
				return YarnTask.CompletedTask;
			}
			if (!waits)
			{
				PlayLater(ctx, brain, emotion, read).Forget();
				return YarnTask.CompletedTask;
			}
			return PlayAndWait(ctx, brain, emotion, read);
		}

		private static async YarnTask PlayLater(YarnCommands.Context ctx, FaceCueBrain brain, string emotion, YarnCommands.Words read)
		{
			await YarnCommands.AfterDelay(read.Delay);
			if (brain != null && ctx.Manager != null && ctx.Manager.isActiveAndEnabled) Play(ctx, brain, emotion, read);
		}

		private static async YarnTask PlayAndWait(YarnCommands.Context ctx, FaceCueBrain brain, string emotion, YarnCommands.Words read)
		{
			if (read.Delay > 0f)
			{
				await YarnTask.Delay(TimeSpan.FromSeconds(read.Delay), ctx.Hurry).SuppressCancellationThrow();

				if (ctx.Hurry.IsCancellationRequested || brain == null) return;
			}
			IEmotionPlayHandle? handle = Play(ctx, brain, emotion, read);
			await YarnCommands.UntilFinished(handle, ctx);
		}

		private static IEmotionPlayHandle? Play(YarnCommands.Context ctx, FaceCueBrain brain, string emotion, YarnCommands.Words read)
		{
			EmotionDriver driver = brain.Emotion;
			if (driver == null) return null;
			float intensity = YarnCommands.Optional(ctx, read, IntensityName) ?? 1f;
			EmotionDriver.BlendOverride blend = ReadBlend(ctx, read, BlendName);
			EmotionDriver.BlendOverride repeat = ReadBlend(ctx, read, RepeatName);
			bool residualMood = read.Has(ResidualMoodWord);

			object? line = null;
			if (read.Length == YarnCommands.LengthKind.Line)
			{
				line = ctx.Manager.CommandLineFor(ctx.Runner);
				if (line == null) YarnCommands.WarnNoLine(ctx);
			}
			IEmotionPlayHandle handle = read.Length == YarnCommands.LengthKind.Seconds
				? driver.PlayOver(emotion, read.Seconds, intensity, blend, repeat, true, residualMood)
				: driver.Play(emotion, intensity, -1f, -1f, -1f, blend, repeat, true, residualMood);
			ctx.Manager.KeepEffect(DialogueEffectKind.Emotion, brain, handle, line, false);
			return handle;
		}


		private static EmotionDriver.BlendOverride ReadBlend(YarnCommands.Context ctx, YarnCommands.Words read, string name)
		{
			if (!read.TryGet(name, out string text)) return EmotionDriver.BlendOverride.Inherit;
			string compact = text.Replace(" ", "");
			if (compact.Length > 0 && !char.IsDigit(compact[0]) && compact[0] != '-'
			    && Enum.TryParse(compact, true, out EmotionDriver.BlendOverride rule))
				return rule;
			YarnCommands.WarnIgnored(ctx, name + "=" + text);
			return EmotionDriver.BlendOverride.Inherit;
		}
	}
}
#endif
