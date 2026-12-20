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
	/// The Naninovel command <c>@think</c>: makes a character stop and think.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Written <c>@think</c>. <c>who:</c> names the character by its Naninovel ID. Without it, or with <c>who:speaker</c>, the
	/// character is whoever speaks the line the command belongs to: the line it is written inside, or for a command on a
	/// line of its own, the next line. Also written <c>@facecueThink</c>, a name a game's own command can't take.
	/// </para>
	/// <para>
	/// <c>time:</c> is a number of seconds, <c>line</c> or <c>hold</c>. A number is how long the character thinks, whether its
	/// line ends first or not. With no <c>time:</c> it thinks for one thinking moment, as long as its Thinking look-away
	/// settings pick. <c>line</c> keeps it thinking until the line ends, and <c>hold</c> until it is cleared. <c>delay:</c>
	/// starts it that many seconds after the command, without holding up the script, and <c>until:</c> gives an end instead
	/// of a length, both counted from the command. <c>wait!</c> holds up the script until the thinking has ended.
	/// </para>
	/// <para>
	/// While thinking, the character looks away the way a person glances away while searching for a word. <c>!lookAway</c>
	/// keeps the eyes where they are. <c>up!</c> or <c>down!</c>, and <c>left!</c> or <c>right!</c>, set the direction, and
	/// either one alone leaves the other to the character. <c>vertical:</c> and <c>horizontal:</c> set how far the eyes go, in
	/// degrees. <c>away:</c> and <c>back:</c> set how quickly they go and come back, in milliseconds. <c>headShare:</c> and
	/// <c>eyeStretch:</c> set how much the head turns with them, from 0 to 1.
	/// </para>
	/// <para>
	/// <c>@think clear</c> ends the thinking these commands started on a character. Thinking your own code started is never
	/// ended.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// Yuko: What do you think?
	/// @think who:Kohaku time:2 down! left! wait!
	/// Kohaku: Hmm, maybe.
	/// </code>
	/// </example>
	[Doc(
		"Makes a FaceCue character stop and think, glancing away the way a person does while searching for a word.",
		"Without `who`, or with `who:speaker`, the character is whoever speaks the line the command belongs to: the line it " +
		"is written inside, or for a command on a line of its own, the next line. Also written `@facecueThink`, a name a " +
		"game's own command can't take. Without `time`, it thinks for one thinking moment. " +
		"`time:line` keeps it thinking until the line ends, `time:hold` until `@think clear`.",
		"; Kohaku thinks for two seconds before answering, the script waiting for her.\n@think time:2 wait!\nKohaku: Hmm, maybe.",
		"; Yuko thinks until cleared, glancing down and to the left.\n@think who:Yuko time:hold down! left!",
		"; And stops.\n@think clear who:Yuko"
	)]
	[Serializable, Alias("think")]
	public class FaceCueThinking : Command
	{

		internal virtual string Name => "think";

		/// <summary><c>clear</c> to end the thinking these commands started.</summary>
		[Doc("`clear` to end the thinking these commands started on the character.")]
		[Alias(NamelessParameterAlias)]
		public StringParameter Value;

		/// <summary>The Naninovel ID of the character who thinks. Left out, or <c>speaker</c>, whoever speaks the line.</summary>
		[Doc("The Naninovel ID of the character who thinks. Left out, or `speaker`, whoever speaks the line the command belongs to.")]
		[Alias("who"), ActorContext(CharactersConfiguration.DefaultPathPrefix)]
		public StringParameter Who;

		/// <summary>How long the character thinks in seconds, <c>line</c> or <c>hold</c>.</summary>
		[Doc("How long the character thinks, in seconds, `line` to think until its line ends, or `hold` to think until " +
		     "cleared. Left out, one thinking moment.")]
		[Alias("time")]
		public StringParameter Length;

		/// <summary>Seconds after the command that the thinking starts.</summary>
		[Doc("How many seconds after the command the thinking starts. The script goes on meanwhile.")]
		[Alias("delay")]
		public DecimalParameter StartDelay;

		/// <summary>Seconds after the command that the thinking ends, in place of a length.</summary>
		[Doc("How many seconds after the command the thinking ends, in place of `time`.")]
		[Alias("until")]
		public DecimalParameter End;

		/// <summary>Whether the eyes look away while the character thinks.</summary>
		[Doc("Whether the eyes look away while the character thinks. `!lookAway` keeps them where they are.")]
		[Alias("lookAway"), ParameterDefaultValue("true")]
		public BooleanParameter LookAway;

		/// <summary>Whether the eyes go up.</summary>
		[Doc("The eyes go up. Left out with `down`, the character picks.")]
		[Alias("up")]
		public BooleanParameter Up;

		/// <summary>Whether the eyes go down.</summary>
		[Doc("The eyes go down. Left out with `up`, the character picks.")]
		[Alias("down")]
		public BooleanParameter Down;

		/// <summary>Whether the eyes go to the left.</summary>
		[Doc("The eyes go to the left. Left out with `right`, the character picks.")]
		[Alias("left")]
		public BooleanParameter Left;

		/// <summary>Whether the eyes go to the right.</summary>
		[Doc("The eyes go to the right. Left out with `left`, the character picks.")]
		[Alias("right")]
		public BooleanParameter Right;

		/// <summary>How far the eyes go up or down, in degrees.</summary>
		[Doc("How far the eyes go up or down, in degrees.")]
		[Alias("vertical")]
		public DecimalParameter Vertical;

		/// <summary>How far the eyes go to the side, in degrees.</summary>
		[Doc("How far the eyes go to the side, in degrees.")]
		[Alias("horizontal")]
		public DecimalParameter Horizontal;

		/// <summary>How quickly the eyes go away, in milliseconds.</summary>
		[Doc("How quickly the eyes go away, in milliseconds.")]
		[Alias("away")]
		public DecimalParameter Away;

		/// <summary>How quickly the eyes come back, in milliseconds.</summary>
		[Doc("How quickly the eyes come back, in milliseconds.")]
		[Alias("back")]
		public DecimalParameter Back;

		/// <summary>How much the head turns along with the eyes, from 0 to 1.</summary>
		[Doc("How much the head turns along with the eyes, from 0 to 1.")]
		[Alias("headShare")]
		public DecimalParameter HeadShare;

		/// <summary>How far the eyes go before the head takes the rest of the look, from 0 to 1.</summary>
		[Doc("How far the eyes go before the head takes the rest of the look, from 0 to 1.")]
		[Alias("eyeStretch")]
		public DecimalParameter EyeStretch;

		/// <summary>Whether the script waits for the thinking to end.</summary>
		[Doc("Whether the script waits for the thinking to end before it goes on. Not with `line` or `hold`.")]
		[Alias("wait")]
		public BooleanParameter Wait;

		/// <inheritdoc/>
		public override async Awaitable Execute(ExecutionContext ctx)
		{
			FaceCueNaninovelIntegrationManager manager = NaninovelCommands.Manager();
			FaceCueBrain brain = NaninovelCommands.Subject(manager, this, Name, Who, ctx, out string who);
			if (brain == null) return;

			if (NaninovelCommands.IsClear(Value))
			{
				manager.ClearCommandEffects(brain, who, DialogueEffectKind.Thinking);
				return;
			}
			if (Assigned(Value)) NaninovelCommands.WarnIgnored(this, Name, NaninovelCommands.Text(Value));
			if (!NaninovelCommands.TryReadTiming(this, Name, Length, StartDelay, End, out NaninovelCommands.Timing timing)) return;
			if (manager.CommandsSkipping && timing.Kind != NaninovelCommands.LengthKind.Hold) return;

			bool waits = NaninovelCommands.Waits(Wait);
			if (waits && timing.OpenEnded)
			{
				NaninovelCommands.WarnCannotWait(this, Name);
				waits = false;
			}
			if (!waits && timing.Delay <= 0f)
			{
				Think(manager, brain, who, timing);
				return;
			}
			if (!waits)
			{
				ctx.Track.RegisterCompletion(this, ThinkLater(ctx, manager, brain, who, timing, false));
				return;
			}
			using (CompleteOnContinueWhenEnabled(ref ctx))
				await ThinkLater(ctx, manager, brain, who, timing, true);
		}

		private async Awaitable ThinkLater(ExecutionContext ctx, FaceCueNaninovelIntegrationManager manager, FaceCueBrain brain,
			string who, NaninovelCommands.Timing timing, bool waitForEnd)
		{
			if (timing.Delay > 0f) await Async.Delay(TimeSpan.FromSeconds(timing.Delay), ctx.Token);

			if (brain == null || (ctx.Token.Completed && timing.Kind != NaninovelCommands.LengthKind.Hold)) return;
			IDriveHandle handle = Think(manager, brain, who, timing);
			if (waitForEnd) await NaninovelCommands.UntilFinished(handle, ctx);
		}

		private IDriveHandle Think(FaceCueNaninovelIntegrationManager manager, FaceCueBrain brain, string who,
			NaninovelCommands.Timing timing)
		{
			bool lookAway = !Assigned(LookAway) || LookAway.Value;
			LookAwayRequest request = ReadRequest();
			if (timing.Kind == NaninovelCommands.LengthKind.Hold)
				return StartHeld(manager, brain, Record(who, lookAway, request));

			IDriveHandle handle;
			object line = null;
			if (timing.Kind == NaninovelCommands.LengthKind.Line)
			{
				handle = brain.HoldThinking(lookAway, request);
				line = manager.CommandLineFor(this);
			}
			else
			{
				handle = brain.StartThinking(timing.Kind == NaninovelCommands.LengthKind.Seconds ? timing.Seconds : -1f,
					lookAway, request);
			}
			manager.KeepEffect(DialogueEffectKind.Thinking, brain, handle, line, false);
			return handle;
		}


		internal static IDriveHandle StartHeld(FaceCueNaninovelIntegrationManager manager, FaceCueBrain brain,
			FaceCueNaninovelIntegrationManager.HeldCommandEffect effect)
		{
			var request = new LookAwayRequest
			{
				Vertical = (LookAwayVertical)effect.Vertical,
				Side = (LookAwaySide)effect.Side,
				VerticalDeg = Kept(effect.VerticalDeg),
				HorizontalDeg = Kept(effect.HorizontalDeg),
				HeadShare = Kept(effect.HeadShare),
				EyeStretch = Kept(effect.EyeStretch),
				AwayPaceMs = Kept(effect.AwayPace),
				BackPaceMs = Kept(effect.BackPace),
			};
			IDriveHandle handle = brain.HoldThinking(effect.LookAway, request);
			manager.KeepEffect(DialogueEffectKind.Thinking, brain, handle, null, false);
			manager.RecordHeld(effect);
			return handle;
		}

		private static float? Kept(float value) => value >= 0f ? value : (float?)null;

		private static float Keep(float? value) => value ?? -1f;

		private static FaceCueNaninovelIntegrationManager.HeldCommandEffect Record(string who, bool lookAway,
			LookAwayRequest request) =>
			new FaceCueNaninovelIntegrationManager.HeldCommandEffect
			{
				Kind = (int)DialogueEffectKind.Thinking,
				Who = who,
				LookAway = lookAway,
				Vertical = (int)request.Vertical,
				Side = (int)request.Side,
				VerticalDeg = Keep(request.VerticalDeg),
				HorizontalDeg = Keep(request.HorizontalDeg),
				HeadShare = Keep(request.HeadShare),
				EyeStretch = Keep(request.EyeStretch),
				AwayPace = Keep(request.AwayPaceMs),
				BackPace = Keep(request.BackPaceMs),
			};

		private LookAwayRequest ReadRequest()
		{
			var request = new LookAwayRequest();
			if (Assigned(Up) && Up.Value) request.Vertical = LookAwayVertical.Up;
			else if (Assigned(Down) && Down.Value) request.Vertical = LookAwayVertical.Down;
			if (Assigned(Left) && Left.Value) request.Side = LookAwaySide.Left;
			else if (Assigned(Right) && Right.Value) request.Side = LookAwaySide.Right;
			request.VerticalDeg = NaninovelCommands.Optional(Vertical);
			request.HorizontalDeg = NaninovelCommands.Optional(Horizontal);
			request.AwayPaceMs = NaninovelCommands.Optional(Away);
			request.BackPaceMs = NaninovelCommands.Optional(Back);
			request.HeadShare = NaninovelCommands.Optional(HeadShare);
			request.EyeStretch = NaninovelCommands.Optional(EyeStretch);
			return request;
		}
	}
}
#endif
