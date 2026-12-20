// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if FACECUE_DIALOGUE_SYSTEM
using System.Collections.Generic;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using CharacterInfo = PixelCrushers.DialogueSystem.CharacterInfo;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
	public partial class FaceCueDialogueSystemIntegrationManager
	{
		private struct BarkLine
		{
			internal Transform Speaker;
			internal float StartedAt;
		}

		private readonly List<BarkLine> _barkLines = new List<BarkLine>();

		/// <summary>
		/// The Dialogue System's own clock, so a FaceCue command's look lasts as many seconds as the Dialogue System counts.
		/// </summary>
		protected override float EffectTime => DialogueTime.time;


		private void OnConversationLineEnd(Subtitle subtitle)
		{
			Track track = subtitle != null ? TrackFor(subtitle.activeConversationRecord) : null;
			if (track != null) EndLineEffects(track);
		}


		internal object LineFor(Sequencer sequencer, Transform speaker, out float startedAt)
		{
			ConversationView view = sequencer != null ? sequencer.conversationView : null;
			if (view != null)
			{
				for (int i = 0; i < _tracks.Count; i++)
				{
					Track track = _tracks[i];
					if (track.IsBark || track.Record == null || track.Record.conversationView != view) continue;
					startedAt = track.LineStartedAt;
					return track;
				}
			}
			else if (speaker != null)
			{
				for (int i = 0; i < _barkLines.Count; i++)
				{
					if (_barkLines[i].Speaker != speaker) continue;
					startedAt = _barkLines[i].StartedAt;
					return speaker;
				}
			}
			startedAt = DialogueTime.time;
			return null;
		}



		internal DialogueCharacterRef GazeTargetFor(object line, Transform target)
		{
			if (target == null) return default;
			FaceCueDialogueSystemBridge bridge = BridgeFor(target);
			CharacterInfo info = null;
			if (line is Track track)
			{
				if (track.LineSpeaker != null && track.LineSpeaker.transform == target) info = track.LineSpeaker;
				else if (track.LineListener != null && track.LineListener.transform == target) info = track.LineListener;
			}
			if (info == null && bridge == null && IsPlayerActor(target)) return PlayerReferenceFor(target, null);
			return ReferenceFor(target, info, bridge);
		}

		private static bool IsPlayerActor(Transform target)
		{
			DialogueDatabase database = DialogueManager.masterDatabase;
			if (database == null) return false;
			DialogueActor actor = DialogueActor.GetDialogueActorComponent(target);
			string name = actor != null && !string.IsNullOrEmpty(actor.actor) ? actor.actor : target.name;
			return database.IsPlayer(name);
		}


		private void StartBarkLine(Transform speaker)
		{
			if (speaker == null) return;
			EndBarkLine(speaker);
			_barkLines.Add(new BarkLine { Speaker = speaker, StartedAt = DialogueTime.time });
		}

		private void EndBarkLine(Transform speaker)
		{
			if (speaker == null) return;
			EndLineEffects(speaker);
			for (int i = _barkLines.Count - 1; i >= 0; i--)
				if (_barkLines[i].Speaker == speaker) _barkLines.RemoveAt(i);
		}

		private void DropBarkLinesOfDestroyedSpeakers()
		{
			for (int i = _barkLines.Count - 1; i >= 0; i--)
				if (_barkLines[i].Speaker == null) _barkLines.RemoveAt(i);
		}
	}
}
#endif
