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
		private struct FollowedSpeech
		{
			internal Speech Speech;
			internal FaceCueCharacter Character;
			internal AudioSource Source;
		}

		private readonly List<FollowedSpeech> _followedSpeech = new List<FollowedSpeech>();

		private void FollowSpeechAudio(Speech speech, FaceCueAdventureCreatorBridge bridge, AudioSource played)
		{
			FaceCueCharacter character = bridge.Character;
			SpeakerContext speaker = character != null ? character.Speaker : null;
			if (played == null || speaker == null || ReferenceEquals(speaker.AudioSource, played)) return;
			FaceCueVoiceFollow.Follow(played, character);
			_followedSpeech.Add(new FollowedSpeech { Speech = speech, Character = character, Source = played });
		}


		private void ReleaseSpeechAudio(Speech speech)
		{
			for (int i = _followedSpeech.Count - 1; i >= 0; i--)
			{
				if (!ReferenceEquals(_followedSpeech[i].Speech, speech)) continue;
				Release(_followedSpeech[i]);
				_followedSpeech.RemoveAt(i);
			}
		}

		private void ReleaseAllSpeechAudio()
		{
			for (int i = _followedSpeech.Count - 1; i >= 0; i--) Release(_followedSpeech[i]);
			_followedSpeech.Clear();
		}

		private static void Release(in FollowedSpeech followed)
		{
			if (followed.Character != null && followed.Source != null
			    && ReferenceEquals(FaceCueVoiceFollow.GetFollowed(followed.Character), followed.Source))
				FaceCueVoiceFollow.Release(followed.Character);
		}
	}
}
#endif
