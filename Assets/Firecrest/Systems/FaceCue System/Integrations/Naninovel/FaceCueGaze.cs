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
	/// The Naninovel command <c>@gaze</c>: makes a character look at another character or at the player.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Written <c>@gaze Yuko</c>, with the target first: a Naninovel character's ID, <c>player</c> for the Integration
	/// Manager's Player Reference, or <c>speaker</c> for whoever speaks the line the command belongs to. <c>who:</c> names
	/// the character who looks. Without it, or with <c>who:speaker</c>, it is whoever speaks the line the command belongs
	/// to: the line it is written inside, or for a command on a line of its own, the next line. Also written
	/// <c>@facecueGaze</c>, a name a game's own command can't take.
	/// </para>
	/// <para>
	/// With no <c>time:</c>, or <c>time:hold</c>, the look stays until it is cleared or another look on the character
	/// replaces it. A number is how long the look lasts, whether its line ends first or not, and <c>time:line</c> keeps it
	/// until the line ends. <c>delay:</c> starts it that many seconds after the command, without holding up the script, and
	/// <c>until:</c> gives an end instead of a length, both counted from the command. <c>wait!</c> holds up the script until a
	/// timed look has ended. While a look is set, the character looks there in place of wherever it would look otherwise. A
	/// look at the character itself, such as <c>@gaze speaker who:Yuko</c> on a line Yuko speaks, does nothing, and the
	/// character keeps the look it has.
	/// </para>
	/// <para>
	/// A target with FaceCue on it is looked at as a character, which follows it as it moves. Anyone else is looked at on the
	/// head when they have a humanoid Animator, otherwise where their object stands. <c>at:</c> sets where on a character to
	/// look: <c>Eyes</c>, <c>Mouth</c> or <c>Body</c>. <c>relaxation:</c> sets how calmly the head turns into the look, and
	/// <c>balance:</c> how much of it the eyes carry, both from 0 to 1.
	/// </para>
	/// <para>
	/// <c>@gaze clear</c> gives back the looks these commands set on a character. A look your own code set is never given
	/// back.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// @gaze Yuko time:line
	/// Kohaku: Yuko, look at this.
	/// </code>
	/// </example>
	[Doc(
		"Makes a FaceCue character look at another character, or at the player.",
		"The target is a Naninovel character's ID, `player` or `speaker`. Without `who`, or with `who:speaker`, the one who " +
		"looks is whoever speaks the line the command belongs to: the line it is written inside, or for a command on a line " +
		"of its own, the next line. Also written `@facecueGaze`, a name a game's own command can't take. Without " +
		"`time`, the look stays until `@gaze clear` or the character's next look. While a look is set, the character looks " +
		"there in place of wherever it would look otherwise. A look at the character itself does nothing.",
		"; Kohaku looks at Yuko while she says her line.\n@gaze Yuko time:line\nKohaku: Yuko, look at this.",
		"; Yuko glances at the player's mouth for two seconds.\n@gaze player who:Yuko time:2 at:Mouth",
		"; Yuko looks at Kohaku until told otherwise, then stops.\n@gaze Kohaku who:Yuko\n@gaze clear who:Yuko"
	)]
	[Serializable, Alias("gaze")]
	public class FaceCueGaze : Command
	{

		internal virtual string Name => "gaze";

		/// <summary>Who to look at: a Naninovel character's ID, <c>player</c> or <c>speaker</c>, or <c>clear</c>.</summary>
		[Doc("Who to look at: a Naninovel character's ID, `player` for the Integration Manager's Player Reference, or `speaker` " +
		     "for whoever speaks the line the command belongs to. `clear` " +
		     "gives back the looks these commands set on the character.")]
		[Alias(NamelessParameterAlias), RequiredParameter, ActorContext(CharactersConfiguration.DefaultPathPrefix)]
		public StringParameter Target;

		/// <summary>The Naninovel ID of the character who looks. Left out, or <c>speaker</c>, whoever speaks the line.</summary>
		[Doc("The Naninovel ID of the character who looks. Left out, or `speaker`, whoever speaks the line the command belongs to.")]
		[Alias("who"), ActorContext(CharactersConfiguration.DefaultPathPrefix)]
		public StringParameter Who;

		/// <summary>How long the look lasts in seconds, <c>line</c> or <c>hold</c>.</summary>
		[Doc("How long the look lasts, in seconds, or `line` to end it with its line. Left out, or `hold`, until cleared.")]
		[Alias("time")]
		public StringParameter Length;

		/// <summary>Seconds after the command that the look starts.</summary>
		[Doc("How many seconds after the command the look starts. The script goes on meanwhile.")]
		[Alias("delay")]
		public DecimalParameter StartDelay;

		/// <summary>Seconds after the command that the look ends, in place of a length.</summary>
		[Doc("How many seconds after the command the look ends, in place of `time`.")]
		[Alias("until")]
		public DecimalParameter End;

		/// <summary>Where on a character to look: Eyes, Mouth or Body.</summary>
		[Doc("Where on a character to look: `Eyes`, `Mouth` or `Body`. Left out, the eyes.")]
		[Alias("at"), ConstantContext(typeof(LookAtPart))]
		public StringParameter At;

		/// <summary>How calmly the head turns into the look, from 0 to 1.</summary>
		[Doc("How calmly the head turns into the look, from 0 (brisk) to 1.")]
		[Alias("relaxation")]
		public DecimalParameter Relaxation;

		/// <summary>How much of the look the eyes carry against the head and body, from 0 to 1.</summary>
		[Doc("How much of the look the eyes carry against the head and body, from 0 to 1.")]
		[Alias("balance")]
		public DecimalParameter Balance;

		/// <summary>Whether the script waits for a timed look to end.</summary>
		[Doc("Whether the script waits for the look to end before it goes on. Only a look with a length can be waited for.")]
		[Alias("wait")]
		public BooleanParameter Wait;

		/// <inheritdoc/>
		public override async Awaitable Execute(ExecutionContext ctx)
		{
			FaceCueNaninovelIntegrationManager manager = NaninovelCommands.Manager();
			FaceCueBrain brain = NaninovelCommands.Subject(manager, this, Name, Who, ctx, out string who);
			if (brain == null) return;

			if (NaninovelCommands.IsClear(Target))
			{
				manager.ClearCommandEffects(brain, who, DialogueEffectKind.Gaze);
				return;
			}
			string target = NaninovelCommands.Text(Target);
			if (target.Length == 0)
			{
				NaninovelCommands.WarnNamesNothing(this, Name, "Target");
				return;
			}
			string written = target;

			if (NaninovelCommands.IsSpeaker(target) && !TargetSpeaker(manager, ctx, ref target)) return;
			if (NaninovelCommands.LooksAtItself(this, Name, brain, manager.CommandTargetFor(target), NaninovelCommands.Text(Who),
				    written))
				return;
			if (!NaninovelCommands.TryReadTiming(this, Name, Length, StartDelay, End, out NaninovelCommands.Timing timing)) return;

			bool held = timing.Kind == NaninovelCommands.LengthKind.Own || timing.Kind == NaninovelCommands.LengthKind.Hold;
			if (manager.CommandsSkipping && !held) return;

			bool waits = NaninovelCommands.Waits(Wait);
			if (waits && timing.Kind != NaninovelCommands.LengthKind.Seconds)
			{
				NaninovelCommands.WarnCannotWait(this, Name);
				waits = false;
			}
			if (!waits && timing.Delay <= 0f)
			{
				Look(manager, brain, who, target, timing);
				return;
			}
			if (!waits)
			{
				ctx.Track.RegisterCompletion(this, LookLater(ctx, manager, brain, who, target, timing, false));
				return;
			}
			using (CompleteOnContinueWhenEnabled(ref ctx))
				await LookLater(ctx, manager, brain, who, target, timing, true);
		}

		private async Awaitable LookLater(ExecutionContext ctx, FaceCueNaninovelIntegrationManager manager, FaceCueBrain brain,
			string who, string target, NaninovelCommands.Timing timing, bool waitForEnd)
		{
			if (timing.Delay > 0f) await Async.Delay(TimeSpan.FromSeconds(timing.Delay), ctx.Token);
			bool held = timing.Kind == NaninovelCommands.LengthKind.Own || timing.Kind == NaninovelCommands.LengthKind.Hold;

			if (brain == null || (ctx.Token.Completed && !held)) return;
			object owner = Look(manager, brain, who, target, timing);
			if (waitForEnd && owner != null) await NaninovelCommands.UntilLookEnds(brain, owner, timing.Seconds, ctx);
		}

		private object Look(FaceCueNaninovelIntegrationManager manager, FaceCueBrain brain, string who, string target,
			NaninovelCommands.Timing timing)
		{
			DialogueCharacterRef aim = manager.CommandTargetFor(target);
			if (aim.IsEmpty)
			{
				NaninovelCommands.WarnNoTarget(this, target);
				return null;
			}
			var effect = new FaceCueNaninovelIntegrationManager.HeldCommandEffect
			{
				Kind = (int)DialogueEffectKind.Gaze,
				Who = who,
				Target = target,
				Part = (int)ReadPart(),
				Relaxation = Assigned(Relaxation) ? Relaxation.Value : -1f,
				Balance = Assigned(Balance) ? Balance.Value : -1f,
			};
			float length = timing.Kind == NaninovelCommands.LengthKind.Seconds ? timing.Seconds : -1f;
			object line = timing.Kind == NaninovelCommands.LengthKind.Line ? manager.CommandLineFor(this) : null;
			bool held = timing.Kind == NaninovelCommands.LengthKind.Own || timing.Kind == NaninovelCommands.LengthKind.Hold;
			return SetLook(manager, brain, aim, effect, length, line, held);
		}


		internal static void StartHeld(FaceCueNaninovelIntegrationManager manager, FaceCueBrain brain,
			FaceCueNaninovelIntegrationManager.HeldCommandEffect effect)
		{
			DialogueCharacterRef aim = manager.CommandTargetFor(effect.Target);
			if (!aim.IsEmpty) SetLook(manager, brain, aim, effect, -1f, null, true);
		}

		private static object SetLook(FaceCueNaninovelIntegrationManager manager, FaceCueBrain brain, DialogueCharacterRef aim,
			FaceCueNaninovelIntegrationManager.HeldCommandEffect effect, float length, object line, bool held)
		{
			var style = new LookStyle
			{
				PaceRelaxation = effect.Relaxation >= 0f ? effect.Relaxation : (float?)null,
				LookBalance = effect.Balance >= 0f ? effect.Balance : (float?)null,
			};
			var owner = new object();
			if (aim.Character != null)
			{
				manager.ClearCommandEffects(brain, effect.Who, DialogueEffectKind.Gaze);
				brain.SetLookTargetCharacter(owner, aim.Character, (LookAtPart)effect.Part, style);
			}
			else
			{
				manager.ClearCommandEffects(brain, effect.Who, DialogueEffectKind.Gaze);
				brain.SetLookTarget(owner, NaninovelCommands.LookPointOf(aim.Transform), style);
			}
			manager.KeepGaze(brain, owner, length, line, false);
			if (held) manager.RecordHeld(effect);
			return owner;
		}

		private bool TargetSpeaker(FaceCueNaninovelIntegrationManager manager, ExecutionContext ctx, ref string target)
		{
			if (manager.TryDefaultAuthor(this, ctx, out string author, out bool readAhead))
			{
				target = author;
				return true;
			}
			NaninovelCommands.WarnNoSpeakerTarget(this, Name, readAhead);
			return false;
		}

		private LookAtPart ReadPart()
		{
			string text = NaninovelCommands.Text(At);
			if (text.Length == 0) return LookAtPart.Eyes;
			if (!char.IsDigit(text[0]) && Enum.TryParse(text, true, out LookAtPart part)) return part;
			NaninovelCommands.WarnIgnored(this, Name, "at:" + text);
			return LookAtPart.Eyes;
		}
	}
}
#endif
