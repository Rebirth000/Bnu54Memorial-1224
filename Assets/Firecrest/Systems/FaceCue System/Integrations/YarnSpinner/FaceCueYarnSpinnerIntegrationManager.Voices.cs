// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if FACECUE_YARN_SPINNER
#nullable enable
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{

	internal sealed class YarnVoiceLine
	{
		internal FaceCueYarnSpinnerIntegrationManager? Manager;
		internal FaceCueVoiceOverPresenter? Presenter;
		internal FaceCueCharacter? Speaker;
		internal FaceCueYarnSpinnerBridge? Bridge;
		internal AudioSource Source = null!;
		internal AudioClip? Clip;
		internal bool Bark;
		internal bool HoldsMouth;

		internal bool Silenced;

		internal float SilentFor;
		internal int Order;

		internal string? Language;

		internal bool Sounding => !Silenced && Source != null && Source.isPlaying && ReferenceEquals(Source.clip, Clip);

		internal void Clear()
		{
			Manager = null;
			Presenter = null;
			Speaker = null;
			Bridge = null;
			Source = null!;
			Clip = null;
			Bark = false;
			HoldsMouth = false;
			Silenced = false;
			SilentFor = 0f;
			Order = 0;
			Language = null;
		}
	}

	public partial class FaceCueYarnSpinnerIntegrationManager
	{
		private static readonly List<YarnVoiceLine> _spareLines = new List<YarnVoiceLine>();
		private static int _lineOrder;

		private readonly List<YarnVoiceLine> _playing = new List<YarnVoiceLine>();

		private static void ResetVoiceStatics()
		{
			_spareLines.Clear();
			_lineOrder = 0;
		}





		internal static YarnVoiceLine BeginVoice(FaceCueVoiceOverPresenter presenter, DialogueRunner? runner,
			LocalizedLine line, AudioClip clip, bool chosenOption)
		{
			YarnVoiceLine voice = TakeLine();
			voice.Presenter = presenter;
			voice.Clip = clip;
			voice.Order = ++_lineOrder;
			voice.Bark = presenter.RunnerPlays == YarnRunnerPlays.Barks;
			voice.Source = presenter.OwnSource;

			FaceCueYarnSpinnerIntegrationManager? manager = Active;
			if (manager == null) return voice;
			voice.Manager = manager;
			manager.Heard(presenter);
			manager.FollowRunnerLanguage(runner);
			manager.Begin(voice, line, chosenOption);
			manager.FollowLineLanguage(voice, runner, line);
			return voice;
		}

		private void Begin(YarnVoiceLine voice, LocalizedLine line, bool chosenOption)
		{
			FaceCueCharacter? speaker = SpeakerOf(line, chosenOption, out FaceCueYarnSpinnerBridge? bridge);
			voice.Speaker = speaker;
			voice.Bridge = bridge;
			_playing.Add(voice);

			if (speaker == null)
			{

				FaceCueVoiceFollow.Follow(voice.Source, (FaceCueCharacter)null!);
				return;
			}

			YarnVoiceLine? holder = MouthHolder(speaker);
			bool takes = holder == null || Outranks(voice, holder);
			if (_overlappingLine != YarnOverlappingLine.PlaysOn && holder != null && holder.Sounding)
			{
				if (!takes)
				{
					voice.Silenced = true;
					voice.SilentFor = _overlappingLine == YarnOverlappingLine.Muted ? SecondsLeft(voice.Clip!, voice.Source, 0f) : 0f;
					return;
				}
				Silence(holder);
			}

			voice.Source = SourceFor(voice, speaker, bridge);
			if (!takes) return;
			if (holder != null) holder.HoldsMouth = false;
			voice.HoldsMouth = true;
			MoveMouth(speaker, voice.Source);
		}



		private FaceCueCharacter? SpeakerOf(LocalizedLine line, bool chosenOption, out FaceCueYarnSpinnerBridge? bridge)
		{
			string? name = line.CharacterName;
			if (!string.IsNullOrEmpty(name))
			{
				bridge = BridgeFor(name);
				return bridge != null ? bridge.Character : null;
			}

			bridge = null;
			if ((chosenOption ? _chosenOptions : _otherUnnamedLines) != YarnUnnamedLine.GoToPlayer) return null;
			FaceCueCharacter? player = PlayerReference.Character;
			bridge = BridgeOf(player);
			return player;
		}



		private bool Outranks(YarnVoiceLine line, YarnVoiceLine other)
		{
			if (_mouthPriority == YarnMouthPriority.ConversationFirst && line.Bark != other.Bark) return !line.Bark;
			return line.Order > other.Order;
		}

		private AudioSource SourceFor(YarnVoiceLine voice, FaceCueCharacter speaker, FaceCueYarnSpinnerBridge? bridge)
		{
			YarnLineAudioSource route = _linesPlayOn;
			if (bridge != null && bridge.LinesPlayOn != YarnCharacterLineAudioSource.Inherit)
				route = bridge.LinesPlayOn == YarnCharacterLineAudioSource.CharacterOwn
					? YarnLineAudioSource.CharacterOwn
					: YarnLineAudioSource.YarnSpinner;
			if (route == YarnLineAudioSource.YarnSpinner) return voice.Source;

			AudioSource own = FaceCueVoiceFollow.OwnAudioSource(speaker);
			if (own == null) return voice.Source;
			if (!own.isPlaying) return own;

			if (YarnLineOn(own, voice) || _whenBusy == YarnWhenBusy.PlayBeside) return voice.Source;
			own.Stop();
			return own;
		}

		private bool YarnLineOn(AudioSource source, YarnVoiceLine except)
		{
			for (int i = 0; i < _playing.Count; i++)
				if (!ReferenceEquals(_playing[i], except) && ReferenceEquals(_playing[i].Source, source) && _playing[i].Sounding)
					return true;
			return false;
		}



		internal static void EndVoice(YarnVoiceLine voice)
		{
			FaceCueYarnSpinnerIntegrationManager? manager = voice.Manager;
			if (manager != null) manager.End(voice);
			voice.Clear();
			_spareLines.Add(voice);
		}

		private void End(YarnVoiceLine voice)
		{
			int index = _playing.IndexOf(voice);
			if (index < 0) return;
			_playing.RemoveAt(index);
			if (voice.Language != null) RefreshVoiceLanguage();
			if (!voice.HoldsMouth || voice.Speaker == null) return;

			voice.HoldsMouth = false;
			YarnVoiceLine? next = NextSounding(voice.Speaker);
			if (next != null)
			{
				next.HoldsMouth = true;

				if (next.Language != null) ApplyVoiceLanguage(next.Language);
				MoveMouth(voice.Speaker, next.Source);
			}
			else if (ReferenceEquals(FaceCueVoiceFollow.GetFollowed(voice.Speaker), voice.Source))
				FaceCueVoiceFollow.Release(voice.Speaker);
		}


		internal void PresenterDisabled(FaceCueVoiceOverPresenter presenter)
		{
			for (int i = _playing.Count - 1; i >= 0; i--)
				if (i < _playing.Count && ReferenceEquals(_playing[i].Presenter, presenter)) End(_playing[i]);

			EndConversation(presenter);
		}


		private void ReleaseVoices()
		{
			for (int i = 0; i < _playing.Count; i++)
			{
				YarnVoiceLine voice = _playing[i];
				if (voice.HoldsMouth && voice.Speaker != null) FaceCueVoiceFollow.Release(voice.Speaker);
				voice.HoldsMouth = false;
				voice.Manager = null;
			}
			_playing.Clear();
		}



		private YarnVoiceLine? MouthHolder(FaceCueCharacter speaker)
		{
			for (int i = 0; i < _playing.Count; i++)
				if (_playing[i].HoldsMouth && ReferenceEquals(_playing[i].Speaker, speaker)) return _playing[i];
			return null;
		}


		private YarnVoiceLine? NextSounding(FaceCueCharacter speaker)
		{
			YarnVoiceLine? best = null;
			for (int i = 0; i < _playing.Count; i++)
			{
				YarnVoiceLine candidate = _playing[i];
				if (!ReferenceEquals(candidate.Speaker, speaker) || !candidate.Sounding) continue;
				if (best == null || Outranks(candidate, best)) best = candidate;
			}
			return best;
		}

		private static void MoveMouth(FaceCueCharacter speaker, AudioSource source)
		{
			if (ReferenceEquals(source, FaceCueVoiceFollow.OwnAudioSource(speaker))) FaceCueVoiceFollow.Release(speaker);
			else FaceCueVoiceFollow.Follow(source, speaker);
		}



		private void Silence(YarnVoiceLine voice)
		{
			if (_overlappingLine == YarnOverlappingLine.Muted)
				voice.SilentFor = SecondsLeft(voice.Clip!, voice.Source, voice.Source.time);
			voice.Source.Stop();
		}


		private static float SecondsLeft(AudioClip clip, AudioSource source, float from)
		{
			float pitch = Mathf.Abs(source.pitch);
			return Mathf.Max(0f, clip.length - from) / (pitch > 0.01f ? pitch : 1f);
		}

		private static YarnVoiceLine TakeLine()
		{
			int last = _spareLines.Count - 1;
			if (last < 0) return new YarnVoiceLine();
			YarnVoiceLine line = _spareLines[last];
			_spareLines.RemoveAt(last);
			return line;
		}
	}
}
#endif
