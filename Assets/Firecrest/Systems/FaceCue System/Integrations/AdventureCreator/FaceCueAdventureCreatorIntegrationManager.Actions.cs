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
	public partial class FaceCueAdventureCreatorIntegrationManager
	{

		internal sealed class ActionEffect
		{
			internal FaceCueAdventureCreatorIntegrationManager Manager;
			internal DialogueEffectKind Kind;
			internal FaceCueBrain Character;
			internal FaceCueAdventureCreatorActionLength Length;
			internal float Seconds;
			internal ActionLine Line;
			internal AC.Char LineSpeaker;
			internal bool LineSpeakerKnown;

			internal object Source;
			internal int Index;
			internal bool Pending;
			internal float StartAt;
			internal IDriveHandle Handle;
			internal object LookOwner;
			internal float EndAt = float.PositiveInfinity;
			internal bool Over;

			internal string Emotion;
			internal float Intensity = 1f;
			internal EmotionDriver.BlendOverride Blend;
			internal EmotionDriver.BlendOverride Repeat;
			internal bool ResidualMood;

			internal bool LookAway = true;
			internal LookAwayRequest Request;

			internal DialogueCharacterRef Target;
			internal LookAtPart Part;
			internal LookStyle Style;


			internal bool Held => Kind == DialogueEffectKind.Gaze
				? Length == FaceCueAdventureCreatorActionLength.Own
				: Kind == DialogueEffectKind.Thinking && Length == FaceCueAdventureCreatorActionLength.Hold;

			internal void OnFinished(IDriveHandle handle) => Over = true;
		}


		internal sealed class ActionLine
		{
			internal ActionList List;
			internal Speech Speech;
			internal bool Ended;
		}

		private readonly List<ActionLine> _actionLines = new List<ActionLine>();
		private readonly List<ActionEffect> _actionEffects = new List<ActionEffect>();
		private readonly List<ActionEffect> _pendingActionEffects = new List<ActionEffect>();
		private readonly AdventureCreatorLookAhead _actionWalk = new AdventureCreatorLookAhead();


		internal float? ClockForTests;

		/// <summary>
		/// The clock a FaceCue action's look and start delay are counted on: Unity's game time, which Adventure Creator's own
		/// waits follow.
		/// </summary>
		protected override float EffectTime => ClockForTests ?? Time.time;

		internal int ActionEffectCount => _actionEffects.Count;

		internal int PendingActionEffectCount => _pendingActionEffects.Count;


		internal static FaceCueAdventureCreatorIntegrationManager ActiveOrMade()
		{
			FaceCueAdventureCreatorIntegrationManager manager = Active;
			return manager != null ? manager : MakeDefault(MadeFor.Action);
		}



		internal ActionEffect RunAction(FaceCueAdventureCreatorAction action)
		{
			AC.Char speaker = null;
			bool known = false;
			ActionLine line = null;
			if (action.NeedsLine) line = LineFor(action, true, out speaker, out known);
			FaceCueBrain brain = SubjectFor(action, speaker, known, line != null, true);
			if (brain == null) return null;
			if (action.clear)
			{
				ClearActionEffects(brain, action.Kind);
				return null;
			}

			FaceCueAdventureCreatorActionLength length = EffectiveLength(action, line, true);
			if (length == FaceCueAdventureCreatorActionLength.Seconds && action.RuntimeSeconds <= 0f) return null;
			ActionEffect effect = MakeEffect(action, brain, length, line, speaker, known);
			if (!action.Fill(this, effect)) return null;

			if (action.RuntimeDelay > 0f)
			{
				effect.Pending = true;
				effect.StartAt = EffectTime + action.RuntimeDelay;
				_pendingActionEffects.Add(effect);
				return effect;
			}
			StartActionEffect(effect);
			return effect;
		}



		internal void SkipAction(FaceCueAdventureCreatorAction action)
		{

			AC.Char speaker = null;
			bool known = false;
			ActionLine line = null;
			if (action.NeedsLine) line = LineFor(action, false, out speaker, out known);
			FaceCueBrain brain = SubjectFor(action, speaker, known, line != null || known, true);
			if (brain == null) return;
			if (action.clear)
			{
				ClearActionEffects(brain, action.Kind);
				return;
			}

			object source = SourceOf(action, out int index);
			FaceCueAdventureCreatorActionLength length = EffectiveLength(action, line, false);
			for (int i = _pendingActionEffects.Count - 1; i >= 0; i--)
				if (IsFrom(_pendingActionEffects[i], source, index, brain, action.Kind))
				{
					_pendingActionEffects[i].Over = true;
					_pendingActionEffects.RemoveAt(i);
				}

			ActionEffect probe = MakeEffect(action, brain, length, null, speaker, known);
			bool held = probe.Held;
			bool alreadyHeld = false;
			for (int i = _actionEffects.Count - 1; i >= 0; i--)
			{
				ActionEffect started = _actionEffects[i];
				if (!IsFrom(started, source, index, brain, action.Kind)) continue;
				if (held && started.Held)
				{
					alreadyHeld = true;
					continue;
				}
				EndStarted(started);
				_actionEffects.RemoveAt(i);
			}

			if (!held || alreadyHeld || !action.Fill(this, probe)) return;
			StartActionEffect(probe);
		}

		internal bool IsOver(ActionEffect effect)
		{
			if (effect.Pending) return false;
			if (effect.Over || effect.Character == null) return true;
			return effect.Kind == DialogueEffectKind.Gaze && EffectTime >= effect.EndAt;
		}


		internal void ClearActionEffects(FaceCueBrain brain, DialogueEffectKind kind)
		{
			ClearEffects(brain, kind);
			for (int i = _actionEffects.Count - 1; i >= 0; i--)
			{
				ActionEffect effect = _actionEffects[i];
				if (effect.Kind != kind || effect.Character != brain) continue;
				effect.Over = true;
				_actionEffects.RemoveAt(i);
			}
		}

		private ActionEffect MakeEffect(FaceCueAdventureCreatorAction action, FaceCueBrain brain,
			FaceCueAdventureCreatorActionLength length, ActionLine line, AC.Char speaker, bool known) =>
			new ActionEffect
			{
				Manager = this,
				Kind = action.Kind,
				Character = brain,
				Length = length,
				Seconds = action.RuntimeSeconds,
				Line = line,
				LineSpeaker = speaker,
				LineSpeakerKnown = known,
				Source = SourceOf(action, out int index),
				Index = index,
			};

		private static bool IsFrom(ActionEffect effect, object source, int index, FaceCueBrain brain, DialogueEffectKind kind) =>
			effect.Kind == kind && effect.Index == index && effect.Character == brain && ReferenceEquals(effect.Source, source);


		private static object SourceOf(FaceCueAdventureCreatorAction action, out int index)
		{
			ActionList list = action.RuntimeList;
			index = list != null && list.actions != null ? list.actions.IndexOf(action) : -1;
			if (list is RuntimeActionList runtime && runtime.assetSource != null) return runtime.assetSource;
			return list != null ? (object)list : action;
		}


		private FaceCueAdventureCreatorActionLength EffectiveLength(FaceCueAdventureCreatorAction action, ActionLine line,
			bool warn)
		{
			FaceCueAdventureCreatorActionLength length = action.length;

			if (length == FaceCueAdventureCreatorActionLength.Hold && action.Kind != DialogueEffectKind.Thinking)
				length = FaceCueAdventureCreatorActionLength.Own;
			if (length == FaceCueAdventureCreatorActionLength.Line && line == null)
			{
				if (warn) AdventureCreatorActionWarnings.NoLine(action);
				length = FaceCueAdventureCreatorActionLength.Own;
			}
			return length;
		}



		private void StartActionEffect(ActionEffect effect)
		{
			if (effect.Character == null)
			{
				effect.Over = true;
				return;
			}
			object line = effect.Length == FaceCueAdventureCreatorActionLength.Line ? effect.Line : null;
			switch (effect.Kind)
			{
				case DialogueEffectKind.Emotion:
					StartEmotion(effect, line);
					break;
				case DialogueEffectKind.Thinking:
					StartThinking(effect, line);
					break;
				default:
					StartLook(effect, line);
					break;
			}
			if (!effect.Over) _actionEffects.Add(effect);
		}

		private void StartEmotion(ActionEffect effect, object line)
		{
			EmotionDriver driver = effect.Character.Emotion;
			if (driver == null)
			{
				effect.Over = true;
				return;
			}

			IEmotionPlayHandle handle = effect.Length == FaceCueAdventureCreatorActionLength.Seconds
				? driver.PlayOver(effect.Emotion, effect.Seconds, effect.Intensity, effect.Blend, effect.Repeat, true,
					effect.ResidualMood)
				: driver.Play(effect.Emotion, effect.Intensity, -1f, -1f, -1f, effect.Blend, effect.Repeat, true,
					effect.ResidualMood);
			KeepHandle(effect, handle, line);
		}

		private void StartThinking(ActionEffect effect, object line)
		{
			FaceCueBrain brain = effect.Character;
			IDriveHandle handle;
			if (effect.Length == FaceCueAdventureCreatorActionLength.Hold || effect.Length == FaceCueAdventureCreatorActionLength.Line)
				handle = brain.HoldThinking(effect.LookAway, effect.Request);
			else
				handle = brain.StartThinking(effect.Length == FaceCueAdventureCreatorActionLength.Seconds ? effect.Seconds : -1f,
					effect.LookAway, effect.Request);
			KeepHandle(effect, handle, line);
		}

		private void KeepHandle(ActionEffect effect, IDriveHandle handle, object line)
		{
			if (handle == null)
			{
				effect.Over = true;
				return;
			}
			effect.Handle = handle;
			handle.Finished += effect.OnFinished;
			KeepEffect(effect.Kind, effect.Character, handle, line, false);
		}


		private void StartLook(ActionEffect effect, object line)
		{
			FaceCueBrain brain = effect.Character;
			DialogueCharacterRef aim = effect.Target;
			var owner = new object();
			if (aim.Character != null)
			{
				ClearActionEffects(brain, DialogueEffectKind.Gaze);
				brain.SetLookTargetCharacter(owner, aim.Character, effect.Part, effect.Style);
			}
			else if (aim.Transform != null)
			{
				ClearActionEffects(brain, DialogueEffectKind.Gaze);
				brain.SetLookTarget(owner, LookPointOf(aim.Transform), effect.Style);
			}
			else
			{
				effect.Over = true;
				return;
			}

			effect.LookOwner = owner;
			float lookLength = effect.Length == FaceCueAdventureCreatorActionLength.Seconds ? effect.Seconds : -1f;
			if (lookLength >= 0f) effect.EndAt = EffectTime + lookLength;
			KeepGaze(brain, owner, lookLength, line, false);
		}


		private static void EndStarted(ActionEffect effect)
		{
			effect.Over = true;
			if (effect.Handle != null)
			{
				effect.Handle.Release();
				return;
			}
			if (effect.LookOwner != null && effect.Character != null) effect.Character.TryReleaseLookTargetOverride(effect.LookOwner);
		}


		private static Transform LookPointOf(Transform target)
		{
			Animator animator = target.GetComponentInChildren<Animator>();
			if (animator != null && animator.isHuman)
			{
				Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
				if (head != null) return head;
			}
			return target;
		}


		private void UpdateActionEffects()
		{
			UpdateKeptEffects();
			if (_pendingActionEffects.Count == 0 && _actionEffects.Count == 0) return;
			float now = EffectTime;


			for (int i = 0; i < _pendingActionEffects.Count;)
			{
				ActionEffect effect = _pendingActionEffects[i];
				if (effect.StartAt > now)
				{
					i++;
					continue;
				}
				_pendingActionEffects.RemoveAt(i);
				effect.Pending = false;

				if (effect.Length == FaceCueAdventureCreatorActionLength.Line && effect.Line != null && effect.Line.Ended)
				{
					effect.Over = true;
					continue;
				}
				StartActionEffect(effect);
			}

			for (int i = _actionEffects.Count - 1; i >= 0; i--)
			{
				ActionEffect effect = _actionEffects[i];
				if (effect.Over || effect.Character == null || effect.EndAt <= now)
				{
					effect.Over = true;
					_actionEffects.RemoveAt(i);
				}
			}
		}


		private void EndActionEffects()
		{
			EndAllEffects();
			for (int i = 0; i < _actionEffects.Count; i++) _actionEffects[i].Over = true;
			for (int i = 0; i < _pendingActionEffects.Count; i++) _pendingActionEffects[i].Over = true;
			for (int i = 0; i < _actionLines.Count; i++) _actionLines[i].Ended = true;
			_actionEffects.Clear();
			_pendingActionEffects.Clear();
			_actionLines.Clear();
		}

		private void OnBeforeLoading(SaveFile saveFile)
		{
			if (Active == this) EndActionEffects();
		}




		private void BindActionLine(Speech speech, ActionList list)
		{
			if (list == null) return;
			for (int i = 0; i < _actionLines.Count; i++)
			{
				ActionLine waiting = _actionLines[i];
				if (waiting.List != list || waiting.Speech != null) continue;
				waiting.Speech = speech;
				return;
			}
			_actionLines.Add(new ActionLine { List = list, Speech = speech });
		}

		private void EndActionLine(Speech speech)
		{
			for (int i = _actionLines.Count - 1; i >= 0; i--)
			{
				ActionLine line = _actionLines[i];
				if (!ReferenceEquals(line.Speech, speech)) continue;
				_actionLines.RemoveAt(i);
				EndLine(line);
			}
		}


		private void EndActionListLines(ActionList list)
		{
			for (int i = _actionLines.Count - 1; i >= 0; i--)
			{
				ActionLine line = _actionLines[i];
				if (line.List != list || line.Speech != null) continue;
				_actionLines.RemoveAt(i);
				EndLine(line);
			}
		}

		private void EndLine(ActionLine line)
		{
			line.Ended = true;
			EndLineEffects(line);
			for (int i = _actionEffects.Count - 1; i >= 0; i--)
			{
				ActionEffect effect = _actionEffects[i];
				if (effect.Length != FaceCueAdventureCreatorActionLength.Line || effect.Line != line) continue;
				effect.Over = true;
				_actionEffects.RemoveAt(i);
			}
		}



		private ActionLine LineFor(FaceCueAdventureCreatorAction action, bool bind, out AC.Char speaker, out bool known)
		{
			speaker = null;
			known = false;
			ActionList list = action.RuntimeList;
			if (list == null || list.actions == null) return null;

			for (int i = 0; i < _actionLines.Count; i++)
			{
				ActionLine playing = _actionLines[i];
				if (playing.List != list || playing.Speech == null) continue;
				speaker = playing.Speech.speaker;
				known = speaker != null;
				return playing;
			}

			if (!SpeakerAhead(action, list, out speaker, out known) || !bind) return null;
			for (int i = 0; i < _actionLines.Count; i++)
				if (_actionLines[i].List == list && _actionLines[i].Speech == null) return _actionLines[i];
			var waiting = new ActionLine { List = list };
			_actionLines.Add(waiting);
			return waiting;
		}



		private bool SpeakerAhead(FaceCueAdventureCreatorAction action, ActionList list, out AC.Char speaker, out bool known)
		{
			speaker = null;
			known = false;
			bool lineAhead = false;
			int index = list.actions.IndexOf(action);
			if (index < 0) return false;

			_actionWalk.Walk(list.actions, index);
			IReadOnlyList<AdventureCreatorLookAhead.NextLine> found = _actionWalk.Found;
			bool agree = !_actionWalk.SpeakerUnknown;
			lineAhead = _actionWalk.SpeakerUnknown;
			for (int i = 0; i < found.Count; i++)
			{
				if (found[i].When != DialogueLineTiming.AfterCurrentLine) continue;
				AC.Char next = found[i].Speaker;
				if (!lineAhead) speaker = next;
				else if (next != speaker) agree = false;
				lineAhead = true;
			}
			_actionWalk.Clear();
			known = lineAhead && agree && speaker != null;
			if (!known) speaker = null;
			return lineAhead;
		}




		private FaceCueBrain SubjectFor(FaceCueAdventureCreatorAction action, AC.Char lineSpeaker, bool speakerKnown,
			bool hasLine, bool warn)
		{
			FaceCueAdventureCreatorBridge bridge;
			string name;
			switch (action.character)
			{
				case FaceCueAdventureCreatorActionCharacter.Speaker:
					if (!speakerKnown || lineSpeaker == null)
					{
						if (warn) AdventureCreatorActionWarnings.NoSpeaker(action, hasLine);
						return null;
					}
					bridge = BridgeFor(lineSpeaker);
					name = lineSpeaker.GetName(Options.GetLanguage());
					break;
				case FaceCueAdventureCreatorActionCharacter.Player:
					Player player = KickStarter.player;
					if (player == null)
					{
						if (warn) AdventureCreatorActionWarnings.NoPlayer(action);
						return null;
					}
					bridge = BridgeFor(player);
					name = player.GetName(Options.GetLanguage());
					break;
				default:
					GameObject other = action.RuntimeOther;
					if (other == null)
					{
						if (warn) AdventureCreatorActionWarnings.NamesNoCharacter(action);
						return null;
					}
					bridge = BridgeOn(other.transform);
					name = other.name;
					break;
			}

			if (bridge == null)
			{
				if (warn) AdventureCreatorActionWarnings.NoBridge(action, name);
				return null;
			}
			if (bridge.Character is FaceCueBrain brain) return brain;
			if (warn) AdventureCreatorActionWarnings.NoCharacter(action, name);
			return null;
		}


		private static FaceCueAdventureCreatorBridge BridgeOn(Transform target)
		{
			FaceCueAdventureCreatorBridge found = target.GetComponent<FaceCueAdventureCreatorBridge>();
			if (found == null) found = target.GetComponentInParent<FaceCueAdventureCreatorBridge>();
			if (found == null) found = target.GetComponentInChildren<FaceCueAdventureCreatorBridge>();
			return found != null && found.isActiveAndEnabled ? found : null;
		}


		internal DialogueCharacterRef LookTargetFor(FaceCueAdventureCreatorActionTarget target, GameObject targetObject,
			ActionEffect effect)
		{
			switch (target)
			{
				case FaceCueAdventureCreatorActionTarget.Player:
					return PlayerReferenceFor(out _);
				case FaceCueAdventureCreatorActionTarget.Speaker:
					if (!effect.LineSpeakerKnown || effect.LineSpeaker == null) return default;
					return ReferenceFor(effect.LineSpeaker, BridgeFor(effect.LineSpeaker));
				default:
					return targetObject != null ? DialogueCharacterRef.Resolve(targetObject) : default;
			}
		}
	}
}
#endif
