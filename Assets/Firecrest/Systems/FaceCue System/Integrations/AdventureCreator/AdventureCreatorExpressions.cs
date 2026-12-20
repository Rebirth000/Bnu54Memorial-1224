// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_ADVENTURE_CREATOR
using System.Collections.Generic;
using AC;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	internal sealed class AdventureCreatorExpressions
	{

		private const float PlanTolerance = 0.25f;
		private const int NoExpressionId = 99;

		internal enum LineMode
		{
			None,
			Waiting,
			Aside,
			Planned,
			Revealed,
		}

		private struct Fade
		{
			public IEmotionPlayHandle Handle;
			public float Start;
			public float Duration;
		}

		internal struct LineGap
		{
			public string Label;
			public float At;
		}


		internal sealed class State
		{
			internal DialogueLineEmotion Watch;
			internal IEmotionPlayHandle Outside;
			internal IDriveHandle OutsideThinking;
			internal Speech Line;
			internal LineMode Mode;
			internal bool Scrolls;
			internal float LineStart;
			internal float LineLength;
			internal bool HasPending;
			internal string Pending;
			internal IEmotionCuesHandle Planned;
			internal readonly List<LineGap> Gaps = new List<LineGap>();
			internal int NextGap;
			internal IEmotionPlayHandle Revealed;
			internal IDriveHandle RevealedThinking;
			internal AC.Char ShapeableTakenFrom;
			internal readonly HashSet<string> Reported = new HashSet<string>();
		}

		private readonly FaceCueAdventureCreatorIntegrationManager _manager;
		private readonly List<Fade> _fades = new List<Fade>();
		private readonly List<ParsedEmotionCue> _cues = new List<ParsedEmotionCue>();

		internal AdventureCreatorExpressions(FaceCueAdventureCreatorIntegrationManager manager)
		{
			_manager = manager;
		}

		internal bool Fading => _fades.Count > 0;



		internal void BeginLine(Speech speech, FaceCueAdventureCreatorBridge bridge)
		{
			if (speech == null || bridge == null) return;
			State state = StateOf(bridge);
			EndLine(bridge, state.Line);
			if (!Sync(bridge, state)) return;

			AC.Char speaker = speech.speaker;
			state.Line = speech;
			state.Mode = LineMode.Waiting;
			state.HasPending = false;
			state.Pending = null;
			state.LineStart = Time.time;
			state.Scrolls = speech.CanScroll();
			AudioClip clip = speech.hasAudio && speaker != null && speaker.speechAudioSource != null ? speaker.speechAudioSource.clip : null;
			state.LineLength = LineLength(speech, speaker, clip);
			ReadGaps(state, speech, speaker);

			state.Watch.BeginLine(clip);
			if (state.Watch.IsKnown) Settle(bridge, state);
		}

		internal void EndLine(FaceCueAdventureCreatorBridge bridge, Speech speech)
		{
			if (bridge == null) return;
			State state = bridge.ExpressionState;
			if (state == null || state.Line == null || !ReferenceEquals(state.Line, speech)) return;
			state.Watch.EndLine();
			state.Line = null;
			state.Mode = LineMode.None;
			state.Gaps.Clear();

			if (state.Planned != null) state.Planned.Release();
			state.Planned = null;
			if (state.Revealed != null) state.Revealed.Release();
			state.Revealed = null;
			Release(ref state.RevealedThinking);
		}

		private void Settle(FaceCueAdventureCreatorBridge bridge, State state)
		{
			if (state.Line == null || state.Mode != LineMode.Waiting) return;
			bool baked = state.Watch.Current == DialogueLineEmotion.State.Baked;
			if (baked && _manager.PreferenceFor(bridge) == FaceCueAdventureCreatorExpressionPreference.Baked)
			{
				state.Mode = LineMode.Aside;
				return;
			}
			if (_manager.TimingFor(bridge) == FaceCueAdventureCreatorLineTiming.Planned && state.Gaps.Count > 0)
			{
				state.Mode = LineMode.Planned;
				Plan(bridge, state, 0);
				return;
			}
			state.Mode = LineMode.Revealed;
			if (state.HasPending) Reveal(bridge, state, state.Pending);
		}



		internal void OnExpression(FaceCueAdventureCreatorBridge bridge, Expression expression)
		{
			if (bridge == null) return;
			State state = StateOf(bridge);
			if (!Sync(bridge, state)) return;
			string label = expression != null ? expression.label : null;
			if (state.Line != null) InLine(bridge, state, label);
			else OutsideLine(bridge, state, label);
		}

		private void OutsideLine(FaceCueAdventureCreatorBridge bridge, State state, string label)
		{
			IEmotionPlayHandle old = state.Outside;
			state.Outside = null;
			Release(ref state.OutsideThinking);

			switch (Classify(label))
			{
				case AdventureCreatorExpressionKind.Emotion:
					EmotionDriver emotion = EmotionOf(bridge);
					if (!Known(bridge, state, emotion, label, out float rise))
					{
						EndClean(old);
						return;
					}
					state.Outside = emotion.Play(label, leaveResidualMood: true);
					FadeOut(old, rise);
					return;
				case AdventureCreatorExpressionKind.Thinking:
					EndClean(old);
					FaceCueBrain brain = BrainOf(bridge);
					if (brain != null) state.OutsideThinking = brain.HoldThinking();
					return;
				default:
					EndClean(old);
					return;
			}
		}

		private void InLine(FaceCueAdventureCreatorBridge bridge, State state, string label)
		{

			EndClean(state.Outside);
			state.Outside = null;
			Release(ref state.OutsideThinking);

			switch (state.Mode)
			{
				case LineMode.Waiting:
					state.HasPending = true;
					state.Pending = label;
					return;
				case LineMode.Planned:
					FollowPlan(bridge, state, label);
					return;
				case LineMode.Revealed:
					Reveal(bridge, state, label);
					return;
			}
		}

		private void Reveal(FaceCueAdventureCreatorBridge bridge, State state, string label)
		{
			IEmotionPlayHandle old = state.Revealed;
			state.Revealed = null;
			Release(ref state.RevealedThinking);
			float left = TimeLeft(state);

			switch (Classify(label))
			{
				case AdventureCreatorExpressionKind.Emotion:
					EmotionDriver emotion = EmotionOf(bridge);
					if (!Known(bridge, state, emotion, label, out float rise))
					{
						EndClean(old);
						return;
					}
					state.Revealed = emotion.PlayOver(label, left, leaveResidualMood: true);
					FadeOut(old, rise);
					return;
				case AdventureCreatorExpressionKind.Thinking:
					EndClean(old);
					StartThinking(bridge, state, left);
					return;
				default:
					EndClean(old);
					return;
			}
		}





		private void FollowPlan(FaceCueAdventureCreatorBridge bridge, State state, string label)
		{
			int at = -1;
			for (int i = state.NextGap; i < state.Gaps.Count; i++)
			{
				if (state.Gaps[i].Label != label) continue;
				at = i;
				break;
			}
			if (at < 0) return;

			float now = Time.time - state.LineStart;
			if (state.Scrolls && (at != state.NextGap || Mathf.Abs(now - state.Gaps[at].At) > PlanTolerance))
			{
				float drift = now - state.Gaps[at].At;
				for (int i = at; i < state.Gaps.Count; i++)
				{
					LineGap gap = state.Gaps[i];
					gap.At += drift;
					state.Gaps[i] = gap;
				}
				state.LineLength += drift;
				if (state.Planned != null) state.Planned.Release();
				state.Planned = null;
				Plan(bridge, state, at);
			}
			state.NextGap = at + 1;


			if (Classify(label) == AdventureCreatorExpressionKind.Thinking)
			{
				Release(ref state.RevealedThinking);
				StartThinking(bridge, state, SegmentEnd(state, at) - now);
			}
		}




		private void Plan(FaceCueAdventureCreatorBridge bridge, State state, int from)
		{
			EmotionDriver emotion = EmotionOf(bridge);
			if (emotion == null) return;
			float now = Time.time - state.LineStart;
			_cues.Clear();
			for (int i = from; i < state.Gaps.Count; i++)
			{
				LineGap gap = state.Gaps[i];
				if (Classify(gap.Label) != AdventureCreatorExpressionKind.Emotion) continue;
				if (!Known(bridge, state, emotion, gap.Label, out float rise)) continue;
				float start = Mathf.Max(gap.At - now, rise);
				float end = Mathf.Max(SegmentEnd(state, i) - now, start);
				_cues.Add(new ParsedEmotionCue
				{
					Start = start,
					End = end,
					Emotion = gap.Label,
					Intensity = 1f,
					RampUp = EmotionCueData.RampUnspecified,
					RampDown = EmotionCueData.RampUnspecified,
				});
			}
			if (_cues.Count == 0) return;


			var data = new EmotionCueData();
			data.ReplaceCues(_cues.ToArray());
			state.Planned = emotion.PlayEmotions(data, leaveResidualMood: true);
		}

		private static float SegmentEnd(State state, int index)
			=> index + 1 < state.Gaps.Count ? state.Gaps[index + 1].At : state.LineLength;



		private static void ReadGaps(State state, Speech speech, AC.Char speaker)
		{
			state.Gaps.Clear();
			state.NextGap = 0;
			List<SpeechGap> gaps = AdventureCreatorSubtitles.GapsOf(speech);
			if (gaps == null || speaker == null) return;

			float charsPerSecond = KickStarter.speechManager != null ? KickStarter.speechManager.textScrollSpeed * 0.5f : 0f;
			float waits = 0f;
			for (int i = 0; i < gaps.Count; i++)
			{
				SpeechGap gap = gaps[i];
				if (gap.expressionID < 0)
				{
					if (gap.waitTime > 0f) waits += gap.waitTime;
					continue;
				}
				float at = state.Scrolls && charsPerSecond > 0f ? gap.characterIndex / charsPerSecond + waits : 0f;
				state.Gaps.Add(new LineGap { Label = LabelOf(speaker, gap.expressionID), At = at });
			}

			if (state.Scrolls && charsPerSecond > 0f) return;
			int count = state.Gaps.Count;
			for (int i = 0; i < count; i++)
			{
				LineGap gap = state.Gaps[i];
				gap.At = state.LineLength * i / count;
				state.Gaps[i] = gap;
			}
		}

		private static string LabelOf(AC.Char speaker, int id)
		{
			if (id == NoExpressionId || speaker.expressions == null) return "None";
			for (int i = 0; i < speaker.expressions.Count; i++)
				if (speaker.expressions[i] != null && speaker.expressions[i].ID == id) return speaker.expressions[i].label;
			return "None";
		}


		private static float LineLength(Speech speech, AC.Char speaker, AudioClip clip)
		{
			if (clip != null)
			{
				float pitch = speaker != null && speaker.speechAudioSource != null ? Mathf.Abs(speaker.speechAudioSource.pitch) : 1f;
				return clip.length / Mathf.Max(pitch, 0.01f);
			}
			float length = speech.TimeRemaining;
			if (speech.CanScroll() && KickStarter.speechManager != null && KickStarter.speechManager.textScrollSpeed > 0f)
			{
				string text = speech.log.fullText ?? "";
				length += text.Length / (KickStarter.speechManager.textScrollSpeed * 0.5f);
				List<SpeechGap> gaps = AdventureCreatorSubtitles.GapsOf(speech);
				if (gaps != null)
					for (int i = 0; i < gaps.Count; i++)
						if (gaps[i].expressionID < 0 && gaps[i].waitTime > 0f) length += gaps[i].waitTime;
			}
			return Mathf.Max(length, 0.1f);
		}

		private static float TimeLeft(State state) => Mathf.Max(state.LineLength - (Time.time - state.LineStart), 0.1f);




		private void FadeOut(IEmotionPlayHandle old, float duration)
		{
			if (old == null) return;
			old.LeaveResidualMood(false);
			if (duration <= 0f)
			{
				old.Release();
				return;
			}
			_fades.Add(new Fade { Handle = old, Start = Time.time, Duration = duration });
		}

		internal void Step()
		{
			for (int i = _fades.Count - 1; i >= 0; i--)
			{
				Fade fade = _fades[i];
				float t = (Time.time - fade.Start) / fade.Duration;
				if (t >= 1f)
				{
					fade.Handle.Release();
					_fades.RemoveAt(i);
					continue;
				}
				fade.Handle.SetIntensity(1f - t);
			}
		}

		private static void EndClean(IEmotionPlayHandle handle)
		{
			if (handle == null) return;
			handle.LeaveResidualMood(false);
			handle.Release();
		}

		private static void Release(ref IDriveHandle handle)
		{
			if (handle != null) handle.Release();
			handle = null;
		}

		private void StartThinking(FaceCueAdventureCreatorBridge bridge, State state, float length)
		{
			FaceCueBrain brain = BrainOf(bridge);
			if (brain != null) state.RevealedThinking = brain.StartThinking(Mathf.Max(length, 0.1f));
		}





		private bool Sync(FaceCueAdventureCreatorBridge bridge, State state)
		{
			FaceCueAdventureCreatorExpressionOwner owner = _manager.OwnerFor(bridge);
			AC.Char character = bridge.AdventureCreatorCharacter;
			if (owner == FaceCueAdventureCreatorExpressionOwner.FaceCue)
			{
				if (state.ShapeableTakenFrom == null && character != null && character.mapExpressionsToShapeable)
				{
					character.mapExpressionsToShapeable = false;
					state.ShapeableTakenFrom = character;
					Shapeable shapeable = character.GetShapeable();
					if (shapeable != null)
						shapeable.DisableAllKeys(character.expressionGroupID, character.expressionTransitionTime, MoveMethod.Smooth, null);
				}
			}
			else
			{
				GiveShapeableBack(state);
			}
			if (owner != FaceCueAdventureCreatorExpressionOwner.AdventureCreator) return true;
			Forget(bridge, state, keepShapeable: true);
			return false;
		}

		private static void GiveShapeableBack(State state)
		{
			if (state.ShapeableTakenFrom == null) return;
			state.ShapeableTakenFrom.mapExpressionsToShapeable = true;
			state.ShapeableTakenFrom = null;
		}


		internal void Forget(FaceCueAdventureCreatorBridge bridge)
		{
			State state = bridge != null ? bridge.ExpressionState : null;
			if (state != null) Forget(bridge, state, keepShapeable: false);
		}

		private void Forget(FaceCueAdventureCreatorBridge bridge, State state, bool keepShapeable)
		{
			EndLine(bridge, state.Line);
			EndClean(state.Outside);
			state.Outside = null;
			Release(ref state.OutsideThinking);
			if (!keepShapeable) GiveShapeableBack(state);
		}

		internal void ForgetAll(List<FaceCueAdventureCreatorBridge> bridges)
		{
			for (int i = 0; i < bridges.Count; i++)
				if (bridges[i] != null) Forget(bridges[i]);
			for (int i = 0; i < _fades.Count; i++) _fades[i].Handle.Release();
			_fades.Clear();
		}



		private State StateOf(FaceCueAdventureCreatorBridge bridge)
		{
			if (bridge.ExpressionState != null) return bridge.ExpressionState;
			var state = new State();
			state.Watch = new DialogueLineEmotion(bridge.Character, watch => Settle(bridge, state));
			bridge.ExpressionState = state;
			return state;
		}

		private static AdventureCreatorExpressionKind Classify(string label)
			=> label == null ? AdventureCreatorExpressionKind.None : AdventureCreatorExpressionNames.Classify(label);

		private static FaceCueBrain BrainOf(FaceCueAdventureCreatorBridge bridge)
		{
			FaceCueCharacter character = bridge.Character;
			if (character == null) return null;
			return character as FaceCueBrain ?? character.GetComponent<FaceCueBrain>();
		}

		private static EmotionDriver EmotionOf(FaceCueAdventureCreatorBridge bridge)
		{
			FaceCueBrain brain = BrainOf(bridge);
			return brain != null ? brain.Emotion : null;
		}



		private static bool Known(FaceCueAdventureCreatorBridge bridge, State state, EmotionDriver emotion, string label,
			out float rise)
		{
			rise = 0f;
			if (emotion == null) return false;
			if (emotion.TryGetRiseAndFall(label, out rise, out _)) return true;
			FaceCueBrain brain = BrainOf(bridge);
			if (brain != null && brain.Speaker != null && brain.Speaker.VerboseLogging && state.Reported.Add(label))
				Debug.Log(FaceCueConsole.Compose(
					"Expression " + FaceCueConsole.Value(label) + " Plays No Emotion on Character " +
					FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
					"Adventure Creator set an expression whose name the character's Emotion Library doesn't hold, so FaceCue " +
					"shows nothing for it. Name the expression after an emotion in the library, or add the emotion."), brain);
			return false;
		}
	}
}
#endif
