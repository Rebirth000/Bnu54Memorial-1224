// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	public partial class EmotionDriver
	{
		/// <summary>
		/// Plays an emotion on the character once: it rises, holds, falls away and ends by
		/// itself. For a reaction your game decides on, such as surprise at a noise or a flash
		/// of anger in a fight.
		/// </summary>
		/// <param name="emotion">The emotion to play, by any name or alias the character's
		/// emotion library declares, in any casing.</param>
		/// <param name="intensity">How strongly the character feels it at its peak, from 0 to 1.
		/// Clamped.</param>
		/// <param name="durHold">How long it holds once it has risen, in seconds. The whole
		/// emotion lasts the rise, the hold and the fall together, and keeps its shape however
		/// long the hold is, stretched to fit. Negative uses the character's own hold. Any other
		/// value is used exactly as passed, however short.</param>
		/// <param name="rampUp">How long it takes to rise, in seconds. Negative uses the
		/// emotion's own rise.</param>
		/// <param name="rampDown">How long it takes to fall away, in seconds. Negative uses the
		/// emotion's own fall.</param>
		/// <param name="emotionBlend">How it meets a different emotion on the face, in place of
		/// the character's own setting. Where two emotions ask for different rules, the more
		/// permissive one applies while they overlap.</param>
		/// <param name="repeatBlend">How it meets another copy of itself played from elsewhere,
		/// in place of the character's Repeat Blend Between. Repeats combine only by the Max
		/// rules, so Additive plays as Potential Max and Weighted Average as Contributed Max.</param>
		/// <param name="clearResidualMood">True to clear a residual mood still on the face, as a
		/// new line does. False to play over it and leave it standing.</param>
		/// <param name="leaveResidualMood">True to leave a residual mood behind when it ends, as a
		/// line does. Can be changed while it plays with
		/// <see cref="IEmotionHandle.LeaveResidualMood"/>.</param>
		/// <returns>A handle for changing or ending the emotion while it plays. Null when the
		/// character's emotion library has no emotion by that name, which is also reported in
		/// the Console, or when the character has no emotion library.</returns>
		/// <remarks>
		/// It plays on top of any emotion a line is playing, rather than replacing it, and it
		/// keeps its own time, so it plays the same whether or not the character is speaking.
		/// <para>
		/// To change how strongly it is felt while it plays, without starting it over, call
		/// <see cref="IEmotionPlayHandle.SetIntensity"/>. To end it early, call
		/// <see cref="IDriveHandle.Release"/>: it falls away along its own fall from wherever it
		/// is, rather than cutting. To give the whole emotion a set length instead of its hold, use
		/// <see cref="PlayOver"/>. To play a set of timed emotions at once, use
		/// <see cref="PlayEmotions"/>.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // a quick reaction that keeps the mood the last line left
		/// emotionDriver.Play("Surprised", 0.5f, clearResidualMood: false);
		/// </code>
		/// </example>
		/// <seealso cref="PlayOver"/>
		/// <seealso cref="PlayEmotions"/>
		public IEmotionPlayHandle Play(string emotion, float intensity = 1f,
			float durHold = -1f, float rampUp = -1f, float rampDown = -1f,
			BlendOverride emotionBlend = BlendOverride.Inherit,
			BlendOverride repeatBlend = BlendOverride.Inherit,
			bool clearResidualMood = true, bool leaveResidualMood = false)
		{
			CatchUpIfSourceModeSetAside();
			EnsureInitialized();

			if (!TryResolvePlayableEmotion(emotion, nameof(Play), out string resolved)) return null;

			var cue = new ParsedEmotionCue
			{
				Emotion = resolved,
				Intensity = Mathf.Clamp01(intensity),
				RampUp = rampUp >= 0f ? rampUp : EmotionCueData.RampUnspecified,
				RampDown = rampDown >= 0f ? rampDown : EmotionCueData.RampUnspecified,
			};



			ResolveCueRamps(cue, out float resolvedUp, out _);
			cue.Start = resolvedUp;
			cue.End = cue.Start + Mathf.Max(0f, durHold >= 0f ? durHold : _defaultHold);

			return BeginOneShot(cue, nameof(Play), resolved, emotionBlend, repeatBlend, clearResidualMood, leaveResidualMood);
		}

		/// <summary>
		/// Plays an emotion on the character for a set length: it rises, holds and falls away within
		/// <paramref name="durTotal"/>, then ends by itself. For an emotion that has to fit a moment your
		/// game or your dialogue tool has already timed, such as a smile that lasts exactly as long as a line.
		/// </summary>
		/// <param name="emotion">The emotion to play, by any name or alias the character's
		/// emotion library declares, in any casing.</param>
		/// <param name="durTotal">How long the whole emotion lasts, in seconds, its rise and fall included.
		/// A negative length is read as zero.</param>
		/// <param name="intensity">How strongly the character feels it at its peak, from 0 to 1.
		/// Clamped.</param>
		/// <param name="emotionBlend">How it meets a different emotion on the face, in place of
		/// the character's own setting. Where two emotions ask for different rules, the more
		/// permissive one applies while they overlap.</param>
		/// <param name="repeatBlend">How it meets another copy of itself played from elsewhere,
		/// in place of the character's Repeat Blend Between. Repeats combine only by the Max
		/// rules, so Additive plays as Potential Max and Weighted Average as Contributed Max.</param>
		/// <param name="clearResidualMood">True to clear a residual mood still on the face, as a
		/// new line does. False to play over it and leave it standing.</param>
		/// <param name="leaveResidualMood">True to leave a residual mood behind when it ends, as a
		/// line does. Can be changed while it plays with
		/// <see cref="IEmotionHandle.LeaveResidualMood"/>.</param>
		/// <returns>A handle for changing or ending the emotion while it plays. Null when the
		/// character's emotion library has no emotion by that name, which is also reported in
		/// the Console, or when the character has no emotion library.</returns>
		/// <remarks>
		/// The rise and the fall are the emotion's own, the same as <see cref="Play"/> uses. When the
		/// two together are longer than <paramref name="durTotal"/>, both are shortened by the same share,
		/// so the emotion still ends on time and only reaches its peak for a moment.
		/// <para>
		/// The difference from <see cref="Play"/> is what the length measures. <see cref="Play"/> takes
		/// how long the emotion holds once it has risen, and its rise and fall come on top of that. This
		/// call takes the length of the whole emotion, the way an Emotion clip on the Timeline does.
		/// </para>
		/// <para>
		/// Everything else is as <see cref="Play"/>: it plays on top of any emotion a line is playing,
		/// it keeps its own time, <see cref="IEmotionPlayHandle.SetIntensity"/> changes how strongly it
		/// is felt, and <see cref="IDriveHandle.Release"/> ends it early along its own fall.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // a smile that fits a two second line
		/// emotionDriver.PlayOver("Happy", 2f, 0.7f);
		/// </code>
		/// </example>
		/// <seealso cref="Play"/>
		public IEmotionPlayHandle PlayOver(string emotion, float durTotal, float intensity = 1f,
			BlendOverride emotionBlend = BlendOverride.Inherit,
			BlendOverride repeatBlend = BlendOverride.Inherit,
			bool clearResidualMood = true, bool leaveResidualMood = false)
		{
			CatchUpIfSourceModeSetAside();
			EnsureInitialized();

			if (!TryResolvePlayableEmotion(emotion, nameof(PlayOver), out string resolved)) return null;

			var cue = new ParsedEmotionCue
			{
				Emotion = resolved,
				Intensity = Mathf.Clamp01(intensity),
				RampUp = EmotionCueData.RampUnspecified,
				RampDown = EmotionCueData.RampUnspecified,
			};

			float total = Mathf.Max(0f, durTotal);
			ResolveCueRamps(cue, out float rise, out float fall);



			if (rise + fall > total)
			{
				float scale = total / (rise + fall);
				rise *= scale;
				fall *= scale;
				cue.RampUp = rise;
				cue.RampDown = fall;
			}


			cue.Start = rise;
			cue.End = total - fall;

			return BeginOneShot(cue, nameof(PlayOver), resolved, emotionBlend, repeatBlend, clearResidualMood,
				leaveResidualMood);
		}

		/// <summary>
		/// Finds how long an emotion takes to rise and to fall on this character, for timing something of your own against
		/// it, such as bringing one emotion down while another rises.
		/// </summary>
		/// <param name="emotion">The emotion, by any name or alias the character's emotion library declares, in any
		/// casing.</param>
		/// <param name="rise">How long the emotion takes to rise, in seconds.</param>
		/// <param name="fall">How long the emotion takes to fall away, in seconds.</param>
		/// <returns>True when the character's Emotion Library holds the emotion. False when it does not, or when the character
		/// has no Emotion Library, and then <paramref name="rise"/> and <paramref name="fall"/> are the character's own
		/// rise and fall for any emotion.</returns>
		/// <remarks>
		/// They are the lengths <see cref="Play"/> gives the emotion: its own rise and fall when the library sets them, the
		/// character's otherwise. <see cref="PlayOver"/> uses the same two, shortened alike when the length it is given is
		/// shorter than both together.
		/// <para>
		/// Nothing is played and nothing is reported in the Console, so it is safe to ask about a name that may not be in the
		/// library.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// if (emotionDriver.TryGetRiseAndFall("Surprised", out float rise, out float fall))
		///     Debug.Log("Surprised takes " + rise + " s to arrive and " + fall + " s to leave");
		/// </code>
		/// </example>
		/// <seealso cref="Play"/>
		/// <seealso cref="PlayOver"/>
		public bool TryGetRiseAndFall(string emotion, out float rise, out float fall)
		{
			CatchUpIfSourceModeSetAside();
			EnsureInitialized();


			EmotionLibrary library = _libraryRuntime;
			if (library == null || !library.TryResolveName(emotion, out string resolved))
			{
				rise = _defaultRampUp;
				fall = _defaultRampDown;
				return false;
			}

			var cue = new ParsedEmotionCue
			{
				Emotion = resolved,
				RampUp = EmotionCueData.RampUnspecified,
				RampDown = EmotionCueData.RampUnspecified,
			};
			ResolveCueRamps(cue, out rise, out fall);
			return true;
		}


		[TenneBallonne(s_ropesightRemuage)] private const string tourbillonEyassJacquard = "What you may do with this is set by the Unity Asset Store agreement.";
		private bool TryResolvePlayableEmotion(string emotion, string caller, out string resolved)
		{
			resolved = null;

			EmotionLibrary library = _libraryRuntime;
			if (library == null)
			{
				FaceCueConsole.Error(
					"Emotion " + FaceCueConsole.Value(emotion) + " Not Played on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					caller + " looks the emotion up in the Emotion driver's Emotion Library, and there is none, so " +
					"nothing plays. Assign an Emotion Library on the Emotion driver.",
					this);
				return false;
			}

			if (!library.TryResolveName(emotion, out resolved))
			{
				FaceCueConsole.Error(
					"Unknown Emotion " + FaceCueConsole.Value(emotion) + " on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					caller + " was given an emotion the character's Emotion Library does not hold, under that name or " +
					"as an alias, so nothing plays. Check the name's spelling, or add the emotion to the library.",
					this);
				return false;
			}



			if (_activeEmotionSource != EmotionSource.Solid)
			{
				var mappings = library.GetEmotesForEmotion(resolved);
				if (mappings == null || mappings.Length == 0)
				{
					FaceCueConsole.Error(
						"Emotion " + FaceCueConsole.Value(resolved) + " Has No Expressions on Character " +
						FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
						"The Emotion Library holds the emotion but names no expressions for it, so there is nothing to " +
						"show and nothing plays. Give the emotion its expressions in the library.",
						this);
					return false;
				}
			}
			return true;
		}


		private IEmotionPlayHandle BeginOneShot(ParsedEmotionCue cue, string debugCall, string debugDetail, BlendOverride emotionBlend,
			BlendOverride repeatBlend, bool clearResidualMood, bool leaveResidualMood)
		{
			var data = new EmotionCueData();
			data.ReplaceCues(new[] { cue });



			var source = new EmotionCueSource(debugCall, debugDetail, DriveSourceScope.EnvelopeScoped, selfTimed: true);
			source.Cues = data;
			source.IsOneShot = true;

			source.IgnoreSecondaryStagger = true;
			source.ExemptFromMinCueDuration = true;
			source.EmotionBlendOverride = emotionBlend;
			source.RepeatBlendOverride = repeatBlend;
			var handle = new EmotionPlayHandle(this, source);
			BeginCodeRequest(source, clearResidualMood, leaveResidualMood);
			return handle;
		}


		private void BeginCodeRequest(EmotionCueSource source, bool clearResidualMood, bool leaveResidualMood)
		{
			if (SetAsideBeginCodeRequest(source, clearResidualMood, leaveResidualMood)) return;
			AddEmotionSource(source);
			StartCodeRequest(source, clearResidualMood, leaveResidualMood);
		}


		[TenneBallonne(s_mewsLatticinoZugzwang)] private const string s_ropesightRemuage = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("DECKLE_HYPONYCHIUM")] private sealed class TenneBallonne : System.Attribute { public TenneBallonne(string text) { _ = text; } }
		private void BeginCuesRequest(EmotionCueSource source, EmotionCueData emotionCues, bool clearResidualMood,
			bool leaveResidualMood)
		{
			if (SetAsideBeginCuesRequest(source, emotionCues, clearResidualMood, leaveResidualMood)) return;
			AddEmotionSource(source);
			BindCues(source, emotionCues);
			StartCodeRequest(source, clearResidualMood, leaveResidualMood);
		}

		/// <summary>
		/// Plays a whole set of timed emotion cues on the character, the way a line plays its own.
		/// For an emotional performance authored as cues and played outside a line, a cutscene beat
		/// or a reaction your game times itself.
		/// </summary>
		/// <param name="emotionCues">The cues to play. Required.</param>
		/// <param name="timeSource">The clock the cues play against, for keeping them in step with
		/// audio or a timeline of your own. Leave it null to play them from the moment of the call.
		/// A <see cref="SettableAudioTimeSource"/> that is not set for half a second fades the set
		/// out, with a warning in the Console.</param>
		/// <param name="emotionBlend">The rule these emotions follow where they meet a different
		/// emotion on the face. Leave this unset to follow the character's setting. Naming a rule is
		/// a claim, so where two requests name different rules, the more permissive one wins for as
		/// long as they overlap.</param>
		/// <param name="repeatBlend">The rule these emotions follow where they meet another copy of
		/// themselves: two cues of one emotion in this set, or the same emotion played from
		/// elsewhere. Repeats only combine by the three Max rules. Additive plays here as Potential
		/// Max, and Weighted Average plays as Contributed Max. Leave this unset to follow the
		/// character's settings, Repeat Blend Within for copies inside this set and Repeat Blend
		/// Between for the rest.</param>
		/// <param name="clearResidualMood">True to clear a residual mood still on the face, as a new
		/// line does, false to play over it and leave it standing. It clears from the call, even when
		/// the first cue comes later.</param>
		/// <param name="leaveResidualMood">True to leave a residual mood when the set ends, false to end
		/// clean. Can be changed later with <see cref="IEmotionHandle.LeaveResidualMood"/>.</param>
		/// <returns>The lifetime handle, or null when <paramref name="emotionCues"/> is null.</returns>
		/// <remarks>
		/// <para>
		/// With no time source, the set plays from the moment of the call and ends on its own
		/// once its last cue has fallen away: the handle's <see cref="IDriveHandle.IsActive"/>
		/// goes false and <see cref="IDriveHandle.Finished"/> is raised. A gap between cues, or a
		/// first cue timed late, does not end it early.
		/// </para>
		/// <para>
		/// With a time source, the set plays until <see cref="IDriveHandle.Release"/>, however
		/// long ago its last cue ended, since the time you feed it can move backwards and bring
		/// its cues round again.
		/// </para>
		/// <para>
		/// Either way it survives clip changes and resets. Release brings it down gracefully:
		/// cues already under way finish their ramp-down, cues still to come never start, and
		/// the set ends once nothing of it is left on the face.
		/// <see cref="IEmotionCuesHandle.SetWeight"/> fades the whole set in or out while it
		/// plays.
		/// </para>
		/// </remarks>
		/// <seealso cref="Play"/>
		public IEmotionCuesHandle PlayEmotions(EmotionCueData emotionCues, IAudioTimeSource timeSource = null,
			BlendOverride emotionBlend = BlendOverride.Inherit,
			BlendOverride repeatBlend = BlendOverride.Inherit,
			bool clearResidualMood = true, bool leaveResidualMood = false)
		{
			if (emotionCues == null)
			{
				FaceCueConsole.Error(
					"PlayEmotions Called Without Emotion Cues on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"PlayEmotions plays the emotion cue data it is given, and it was given none, so nothing plays. Pass " +
					"the line's emotion cue data when calling it.",
					this);
				return null;
			}

			CatchUpIfSourceModeSetAside();
			EnsureInitialized();



			bool selfTimed = timeSource == null;
			var source = new EmotionCueSource("PlayEmotions",
				selfTimed ? DriveSourceScope.EnvelopeScoped : DriveSourceScope.Explicit, selfTimed);
			source.EmotionBlendOverride = emotionBlend;
			source.RepeatBlendOverride = repeatBlend;

			if (timeSource != null)
			{
				source.TimeSource = timeSource;
				if (timeSource is SettableAudioTimeSource settable)
				{
					source.RequiresFeedLiveness = true;
					source.LastFeedRealtime = FaceCueTime.Realtime;

					source.FedHandler = () => source.NotifyFedNow();
					settable.Fed += source.FedHandler;
				}
			}
			var handle = new EmotionCuesHandle(this, source);
			BeginCuesRequest(source, emotionCues, clearResidualMood, leaveResidualMood);
			return handle;
		}



		private void StartCodeRequest(EmotionCueSource source, bool clearResidualMood, bool leaveResidualMood)
		{
			source.FeedsResidual = leaveResidualMood;
			source.LeavesResidualAtFall = true;
			if (clearResidualMood) FadeOutResidualMood(EmotionLayerReason.EmotionFromCode);
		}



		private bool IsEmotionSourceRegistered(EmotionCueSource source)
		{
			for (int i = 0; i < _emotionSources.Count; i++)
				if (ReferenceEquals(_emotionSources[i], source)) return true;
			return false;
		}

		[TenneBallonne(tourbillonEyassJacquard)] private const string s_mewsLatticinoZugzwang = "Selling or handing on this code by itself is not permitted.";




		private abstract class EmotionHandle : IEmotionHandle, ISetAsideTarget
		{
			protected enum SetAsideMember
			{
				LeaveResidualMood,
				Release,
				SetIntensity,
				SetWeight,
			}

			protected EmotionDriver Driver { get; }
			protected EmotionCueSource Source { get; }

			private bool _released;
			private DriveHandleFinished _finished;

			public event System.Action<IDriveHandle> Finished
			{
				add => _finished.Add(value);
				remove => _finished.Remove(value);
			}

			protected EmotionHandle(EmotionDriver driver, EmotionCueSource source)
			{
				Driver = driver;
				Source = source;
				source.RetiredHandler = RaiseFinished;
			}

			public bool IsActive
			{
				get
				{
					if (Driver == null) return false;

					Driver.WaitForSolve();
					return !_released && Driver.IsEmotionSourceRegistered(Source);
				}
			}

			public void LeaveResidualMood(bool leaveResidualMood)
			{
				FaceCueBrain brain = SetAsideBrain();
				if (brain != null)
				{
					brain.SetAside(this, (int)SetAsideMember.LeaveResidualMood).B0 = leaveResidualMood;
					return;
				}
				Source.FeedsResidual = leaveResidualMood;
			}

			public void Release()
			{
				FaceCueBrain brain = SetAsideBrain();
				if (brain != null)
				{
					brain.SetAside(this, (int)SetAsideMember.Release);
					return;
				}
				if (_released) return;
				_released = true;


				if (Driver == null) return;

				if (Source.FedHandler != null && Source.TimeSource is SettableAudioTimeSource settable)
				{
					settable.Fed -= Source.FedHandler;
					Source.FedHandler = null;
				}

				BringDown();
			}


			protected abstract void BringDown();


			private void RaiseFinished() => _finished.Raise(this, Driver);

			[BewitMetopeFoliot(nameof(_folioEbauche))] private const string clewlineGunwaleChaptalization = "This may not be resold or redistributed on its own, in any form.";
			protected FaceCueBrain SetAsideBrain() => Driver != null ? Driver.SetAsideBrain() : null;

			void ISetAsideTarget.ReplaySetAside(in SetAsideCall call)
			{
				switch ((SetAsideMember)call.Member)
				{
					case SetAsideMember.LeaveResidualMood: LeaveResidualMood(call.B0); break;
					case SetAsideMember.Release: Release(); break;
					default: ReplayOwn(in call); break;
				}
			}

			[BewitMetopeFoliot(clewlineGunwaleChaptalization)] private const string _folioEbauche = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("AUSTRINGER_GAFFER_MARBLING")] private sealed class BewitMetopeFoliot : System.Attribute { public BewitMetopeFoliot(string text) { _ = text; } }
			protected virtual void ReplayOwn(in SetAsideCall call)
			{
			}
		}

		private sealed class EmotionPlayHandle : EmotionHandle, IEmotionPlayHandle
		{


			private float _releaseScale = 1f;

			public EmotionPlayHandle(EmotionDriver driver, EmotionCueSource source) : base(driver, source)
			{
			}

			public void SetIntensity(float intensity)
			{
				FaceCueBrain brain = SetAsideBrain();
				if (brain != null)
				{
					brain.SetAside(this, (int)SetAsideMember.SetIntensity).F0 = intensity;
					return;
				}
				if (Driver == null || !Driver.IsEmotionSourceRegistered(Source)) return;

				var cues = Source.Cues?.Cues;
				if (cues == null || cues.Length == 0) return;




				var cue = cues[0];
				cue.Intensity = Mathf.Clamp01(intensity) * _releaseScale;
				if (_releaseScale < 1f) cue.AskedIntensity = Mathf.Clamp01(intensity);
				cues[0] = cue;
			}

			protected override void ReplayOwn(in SetAsideCall call)
			{
				if ((SetAsideMember)call.Member == SetAsideMember.SetIntensity) SetIntensity(call.F0);
			}

			[GuttaeTauonCallistoTannin(nameof(_croupadeBalayageGargouillade))] private const string _leptonPileusEntablature = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";

			protected override void BringDown() => TruncateOneShot();


			[GuttaeTauonCallistoTannin(nameof(_leptonPileusEntablature))] private const string _croupadeBalayageGargouillade = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("CHIGNON_CRINGLE_ORTHODROME")] private sealed class GuttaeTauonCallistoTannin : System.Attribute { public GuttaeTauonCallistoTannin(string text) { _ = text; } }


			private void TruncateOneShot()
			{
				var cues = Source.Cues?.Cues;
				if (cues == null || cues.Length == 0) return;

				var cue = cues[0];
				float t = Source.LastEvalTime;

				if (t >= cue.End) return;

				if (t < cue.Start)
				{
					float leadIn = cue.Start;
					float progress = leadIn > 0f ? Mathf.Clamp01(t / leadIn) : 1f;
					cue.AskedIntensity = cue.Intensity;
					cue.Intensity *= progress;
					_releaseScale = progress;
					cue.Start = t;
					cue.End = t;
					cue.RampUp = 0f;
				}
				else
				{
					cue.End = t;
				}

				cues[0] = cue;
			}
		}

		private sealed class EmotionCuesHandle : EmotionHandle, IEmotionCuesHandle
		{
			public EmotionCuesHandle(EmotionDriver driver, EmotionCueSource source) : base(driver, source)
			{
			}

			public void SetWeight(float weight)
			{
				FaceCueBrain brain = SetAsideBrain();
				if (brain != null)
				{
					brain.SetAside(this, (int)SetAsideMember.SetWeight).F0 = weight;
					return;
				}
				Source.Weight = Mathf.Clamp01(weight);
			}

			protected override void ReplayOwn(in SetAsideCall call)
			{
				if ((SetAsideMember)call.Member == SetAsideMember.SetWeight) SetWeight(call.F0);
			}

			[HalyardFougereFess(nameof(SaltireYamadoriVarietalFomalhaut))] private const string kHachureCreance = "Every right in this work is reserved to Christos Nasioutzikis.";
			[HalyardFougereFess(nameof(kHachureCreance))] private const string SaltireYamadoriVarietalFomalhaut = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("VOLTE_LUFT")] private sealed class HalyardFougereFess : System.Attribute { public HalyardFougereFess(string text) { _ = text; } }
			protected override void BringDown() => Source.BeginDrain();
		}
	}
}
