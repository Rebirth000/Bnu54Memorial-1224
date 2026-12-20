// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if FACECUE_NANINOVEL
using System;
using Naninovel;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	/// <summary>
	/// The Naninovel command <c>@emotion</c>: plays an emotion on a character.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Written <c>@emotion Happy</c>, with the emotion first, by any name or alias the character's Emotion Library declares.
	/// <c>who:</c> names the character by its Naninovel ID. Without it, or with <c>who:speaker</c>, the emotion plays on
	/// whoever speaks the line the command belongs to: the line it is written inside, or for a command on a line of its
	/// own, the next line. Also written <c>@facecueEmotion</c>, a name a game's own command can't take.
	/// </para>
	/// <para>
	/// <c>time:</c> is a number of seconds, or <c>line</c>. A number is how long the whole emotion lasts, whether its line
	/// ends first or not. With no <c>time:</c> the emotion rises, holds and falls in its own timing. <c>line</c> plays it in
	/// its own timing and cuts it short, falling away from wherever it stands, if the line ends first. <c>delay:</c> starts
	/// it that many seconds after the command, without holding up the script, and <c>until:</c> gives an end instead of a
	/// length, both counted from the command. <c>wait!</c> holds up the script until the emotion has ended.
	/// </para>
	/// <para>
	/// <c>@emotion clear</c> ends the emotions these commands started on a character. An emotion your own code started is
	/// never ended.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// @emotion Surprised time:1.5 intensity:0.6
	/// Kohaku: You came back!
	/// </code>
	/// </example>
	[Doc(
		"Plays an emotion on a FaceCue character.",
		"The emotion is named as the character's Emotion Library names it. Without `who`, or with `who:speaker`, it plays on " +
		"whoever speaks the line the command belongs to: the line it is written inside, or for a command on a line of its " +
		"own, the next line. Also written `@facecueEmotion`, a name a game's own command can't take. " +
		"Without `time`, the emotion rises, holds and falls in its own timing. `@emotion clear` ends the emotions these " +
		"commands started on a character.",
		"; Kohaku looks surprised as her line starts.\n@emotion Surprised\nKohaku: You came back!",
		"; Yuko looks sad for three seconds, half as strongly.\n@emotion Sad who:Yuko time:3 intensity:0.5",
		"; An emotion that ends with the line, cued partway through it.\nKohaku: I thought[emotion Happy time:line] you had left."
	)]
	[Serializable, Alias("emotion")]
	public class FaceCueEmotion : Command
	{

		internal virtual string Name => "emotion";

		/// <summary>The emotion to play, or <c>clear</c> to end the ones these commands started.</summary>
		[Doc("The emotion to play, by any name or alias the character's Emotion Library declares, or `clear` to end the " +
		     "emotions these commands started on the character.")]
		[Alias(NamelessParameterAlias), RequiredParameter]
		public StringParameter Emotion;

		/// <summary>The Naninovel ID of the character it plays on. Left out, or <c>speaker</c>, whoever speaks the line.</summary>
		[Doc("The Naninovel ID of the character it plays on. Left out, or `speaker`, whoever speaks the line the command belongs to.")]
		[Alias("who"), ActorContext(CharactersConfiguration.DefaultPathPrefix)]
		public StringParameter Who;

		/// <summary>How long the whole emotion lasts in seconds, or <c>line</c>.</summary>
		[Doc("How long the whole emotion lasts, in seconds, its rise and fall included, or `line` to cut it short if its line " +
		     "ends first. Left out, the emotion's own timing.")]
		[Alias("time")]
		public StringParameter Length;

		/// <summary>Seconds after the command that the emotion starts.</summary>
		[Doc("How many seconds after the command the emotion starts. The script goes on meanwhile.")]
		[Alias("delay")]
		public DecimalParameter StartDelay;

		/// <summary>Seconds after the command that the emotion ends, in place of a length.</summary>
		[Doc("How many seconds after the command the emotion ends, in place of `time`.")]
		[Alias("until")]
		public DecimalParameter End;

		/// <summary>How strongly the character feels it at its peak, from 0 to 1.</summary>
		[Doc("How strongly the character feels it at its peak, from 0 to 1.")]
		[Alias("intensity"), ParameterDefaultValue("1")]
		public DecimalParameter Intensity;

		/// <summary>How the emotion meets a different emotion, by a blend rule's name.</summary>
		[Doc("How the emotion meets a different emotion, by a blend rule's name. Left out, the character's own setting.")]
		[Alias("blend"), ConstantContext(typeof(EmotionDriver.BlendOverride))]
		public StringParameter Blend;

		/// <summary>How the emotion meets another copy of itself, by a blend rule's name.</summary>
		[Doc("How the emotion meets another copy of itself, by a blend rule's name. Left out, the character's own setting.")]
		[Alias("repeat"), ConstantContext(typeof(EmotionDriver.BlendOverride))]
		public StringParameter Repeat;

		/// <summary>Whether the emotion leaves a residual mood when it ends.</summary>
		[Doc("Leaves a residual mood on the face when the emotion ends.")]
		[Alias("residualMood")]
		public BooleanParameter ResidualMood;

		/// <summary>Whether the script waits for the emotion to end.</summary>
		[Doc("Whether the script waits for the emotion to end before it goes on.")]
		[Alias("wait")]
		public BooleanParameter Wait;

		/// <inheritdoc/>
		public override async Awaitable Execute(ExecutionContext ctx)
		{
			FaceCueNaninovelIntegrationManager manager = NaninovelCommands.Manager();
			FaceCueBrain brain = NaninovelCommands.Subject(manager, this, Name, Who, ctx, out string who);
			if (brain == null) return;

			if (NaninovelCommands.IsClear(Emotion))
			{
				manager.ClearCommandEffects(brain, who, DialogueEffectKind.Emotion);
				return;
			}
			string emotion = NaninovelCommands.Text(Emotion);
			if (emotion.Length == 0)
			{
				NaninovelCommands.WarnNamesNothing(this, Name, "Emotion");
				return;
			}
			if (brain.Emotion == null)
			{
				NaninovelCommands.WarnNoEmotionDriver(this, brain);
				return;
			}
			if (!NaninovelCommands.TryReadTiming(this, Name, Length, StartDelay, End, out NaninovelCommands.Timing timing)) return;
			if (timing.Kind == NaninovelCommands.LengthKind.Hold)
			{
				NaninovelCommands.WarnEmotionCannotHold(this);
				timing.Kind = NaninovelCommands.LengthKind.Own;
			}
			if (manager.CommandsSkipping) return;

			bool waits = WaitsFor(timing);
			if (!waits && timing.Delay <= 0f)
			{
				Play(manager, brain, emotion, timing);
				return;
			}
			if (!waits)
			{
				ctx.Track.RegisterCompletion(this, PlayLater(ctx, manager, brain, emotion, timing, false));
				return;
			}
			using (CompleteOnContinueWhenEnabled(ref ctx))
				await PlayLater(ctx, manager, brain, emotion, timing, true);
		}


		internal bool WaitsFor(NaninovelCommands.Timing timing)
		{
			bool waits = NaninovelCommands.Waits(Wait);
			if (!waits || timing.Kind != NaninovelCommands.LengthKind.Line) return waits;
			NaninovelCommands.WarnCannotWait(this, Name);
			return false;
		}

		private async Awaitable PlayLater(ExecutionContext ctx, FaceCueNaninovelIntegrationManager manager, FaceCueBrain brain,
			string emotion, NaninovelCommands.Timing timing, bool waitForEnd)
		{
			if (timing.Delay > 0f) await Async.Delay(TimeSpan.FromSeconds(timing.Delay), ctx.Token);

			if (ctx.Token.Completed || brain == null) return;
			IEmotionPlayHandle handle = Play(manager, brain, emotion, timing);
			if (waitForEnd) await NaninovelCommands.UntilFinished(handle, ctx);
		}

		private IEmotionPlayHandle Play(FaceCueNaninovelIntegrationManager manager, FaceCueBrain brain, string emotion,
			NaninovelCommands.Timing timing)
		{
			EmotionDriver driver = brain.Emotion;
			if (driver == null) return null;
			float intensity = Assigned(Intensity) ? Intensity.Value : 1f;
			EmotionDriver.BlendOverride blend = ReadBlend(Blend, "blend");
			EmotionDriver.BlendOverride repeat = ReadBlend(Repeat, "repeat");
			bool residualMood = Assigned(ResidualMood) && ResidualMood.Value;

			IEmotionPlayHandle handle = timing.Kind == NaninovelCommands.LengthKind.Seconds
				? driver.PlayOver(emotion, timing.Seconds, intensity, blend, repeat, true, residualMood)
				: driver.Play(emotion, intensity, -1f, -1f, -1f, blend, repeat, true, residualMood);
			object line = timing.Kind == NaninovelCommands.LengthKind.Line ? manager.CommandLineFor(this) : null;
			manager.KeepEffect(DialogueEffectKind.Emotion, brain, handle, line, false);
			return handle;
		}


		private EmotionDriver.BlendOverride ReadBlend(StringParameter value, string name)
		{
			string text = NaninovelCommands.Text(value).Replace(" ", "");
			if (text.Length == 0) return EmotionDriver.BlendOverride.Inherit;
			if (!char.IsDigit(text[0]) && text[0] != '-' && Enum.TryParse(text, true, out EmotionDriver.BlendOverride rule))
				return rule;
			NaninovelCommands.WarnIgnored(this, Name, name + ":" + text);
			return EmotionDriver.BlendOverride.Inherit;
		}
	}
}
#endif
