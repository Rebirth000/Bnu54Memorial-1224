// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if FACECUE_ARTICY_IMPORTER
using System.Collections.Generic;
using Articy.Unity;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	public partial class FaceCueArticyIntegrationManager
	{


		internal const float DefaultVoiceStartWait = 1f;

		private readonly Dictionary<ulong, DialogueConversationId> _dialogueIds = new Dictionary<ulong, DialogueConversationId>();
		private int _barkCount;
		private readonly List<FaceCueArticyBridge> _concerned = new List<FaceCueArticyBridge>();
		private readonly List<DialogueCharacterRef> _cast = new List<DialogueCharacterRef>();
		private readonly List<ArticyFlowReader.Step> _walkStart = new List<ArticyFlowReader.Step>();
		private System.Action<ArticyObject, int> _onFurtherLine;
		private ArticyFlowTrack _walking;

		/// <summary>How many conversations and barks the manager is following right now, one per flow player at most.</summary>
		public int ActiveConversationCount => CountConversations();

		/// <summary>
		/// The conversation or bark at <paramref name="index"/> among the ones being followed, and who takes part in it.
		/// </summary>
		/// <param name="index">From 0 to <see cref="ActiveConversationCount"/> minus 1.</param>
		/// <param name="participants">A list to fill with its participants, or null. It is cleared first.</param>
		/// <returns>The conversation's value, as the characters' facts carry it.</returns>
		/// <exception cref="System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is out of range.</exception>
		/// <remarks>The participants are the characters holding its current line and the ones added from code, less the ones removed. For readouts: call it rather less than once a frame.</remarks>
		public DialogueConversationId GetActiveConversation(int index, List<DialogueCharacterRef> participants = null)
		{
			ArticyFlowTrack track = ConversationAt(index) ?? throw new System.ArgumentOutOfRangeException(nameof(index));
			if (participants != null)
			{
				participants.Clear();
				for (int i = 0; i < track.InLine.Count; i++)
				{
					if (track.InLine[i] == null) continue;
					DialogueCharacterRef participant = BridgeReference(track.InLine[i]);
					if (!track.Changes.IsRemoved(participant) && !track.Changes.IsAdded(participant)) participants.Add(participant);
				}
				for (int i = 0; i < track.Changes.AddedCount; i++) participants.Add(track.Changes.GetAdded(i));
			}
			return track.Conversation;
		}

		private int CountConversations()
		{
			int count = 0;
			for (int i = 0; i < _tracks.Count; i++)
				if (_tracks[i].InConversation) count++;
			return count;
		}

		private ArticyFlowTrack ConversationAt(int index)
		{
			for (int i = 0; i < _tracks.Count; i++)
			{
				if (!_tracks[i].InConversation) continue;
				if (index-- == 0) return _tracks[i];
			}
			return null;
		}



		internal void OnFlowPlayerPaused(ArticyFlowTrack track, IFlowObject paused)
		{
			track.LastPaused = paused;
			track.PausedFrame = Time.frameCount;
			if (Active != this) return;

			StopVoiceWait(track);
			object startOn = track.FlowPlayer.StartOn;
			bool restarted = !ReferenceEquals(startOn, track.LastStartOn);
			track.LastStartOn = startOn;

			if (!ArticyFlowReader.IsLine(paused) || !(paused is ArticyObject line))
			{


				if (restarted || ArticyFlowReader.DialogueOf(paused as ArticyObject) == null)
				{
					EndConversation(track);
					return;
				}
				if (track.Line == null) return;
				track.ChoiceFollows = false;
				track.MenuOpen = false;
				track.Call = ArticyFlowTrack.MenuCall.None;
				BuildFacts(track);
				return;
			}

			bool bark = IsBarkFlowPlayer(track.FlowPlayer);
			if (restarted || bark || track.IsBark) EndConversation(track);

			track.ResetLine();
			track.Line = line;
			track.Speaker = ArticyFlowReader.SpeakerOf(paused);
			track.Speakers = _reader.SpeakersOf(ArticyFlowReader.DialogueOf(line));
			track.ClipName = _reader.ClipNameOf(paused, out track.Voiced);
			if (!track.InConversation) Open(track, bark, line);

			RefreshVoiceLanguage();
			KeepCaretakersHooked();
			BuildFacts(track);
			StartVoiceWait(track);
			RefreshSharedVoices();
		}

		internal void OnBranchesUpdated(ArticyFlowTrack track, IList<Branch> branches)
		{
			if (Active != this || track.Line == null || !ReferenceEquals(track.LastPaused, track.Line)) return;
			ReadBranches(track, branches);
			track.BranchesKnown = true;
			BuildFacts(track);
			AfterVoice(track);
		}

		private void Open(ArticyFlowTrack track, bool bark, ArticyObject line)
		{
			track.InConversation = true;
			track.IsBark = bark;
			if (bark)
			{



				track.Conversation = DialogueConversationId.FromTool(ConversationPrefix,
					"bark:0x" + line.Id.ToString("X16") + ":" + (++_barkCount).ToString(System.Globalization.CultureInfo.InvariantCulture));
				return;
			}
			ArticyObject dialogue = ArticyFlowReader.DialogueOf(line) ?? line;
			if (!_dialogueIds.TryGetValue(dialogue.Id, out track.DialogueConversation))
			{
				track.DialogueConversation = GetConversationId("0x" + dialogue.Id.ToString("X16"));
				_dialogueIds[dialogue.Id] = track.DialogueConversation;
			}

			int number = 1;
			while (NumberTaken(track, number)) number++;
			track.Number = number;
			track.Conversation = number == 1
				? track.DialogueConversation
				: GetConversationId("0x" + dialogue.Id.ToString("X16") + "#" + number.ToString(System.Globalization.CultureInfo.InvariantCulture));
		}

		private bool NumberTaken(ArticyFlowTrack track, int number)
		{
			for (int i = 0; i < _tracks.Count; i++)
			{
				ArticyFlowTrack other = _tracks[i];
				if (other != track && other.InConversation && !other.IsBark && other.Number == number
				    && other.DialogueConversation.Equals(track.DialogueConversation))
					return true;
			}
			return false;
		}



		private void EndConversation(ArticyFlowTrack track)
		{
			StopVoiceWait(track);
			bool released = false;
			for (int i = 0; i < track.InLine.Count; i++)
			{
				FaceCueArticyBridge bridge = track.InLine[i];
				if (bridge == null || !bridge.Holds(track)) continue;
				bridge.ClearFacts(track);
				released = true;
			}
			track.InLine.Clear();
			track.InConversation = false;
			track.Number = 0;
			track.IsBark = false;
			track.Conversation = default;
			track.ResetLine();
			track.Changes.Clear();
			if (!released) return;
			for (int i = 0; i < _tracks.Count; i++)
				if (_tracks[i] != track && _tracks[i].InConversation) BuildFacts(_tracks[i]);
		}


		private void ReadBranches(ArticyFlowTrack track, IList<Branch> branches)
		{
			track.NextLines.Clear();
			_walkStart.Clear();
			int valid = 0;
			int validLines = 0;
			int waysOn = 0;
			bool withMenuText = false;
			int count = branches != null ? branches.Count : 0;
			for (int i = 0; i < count; i++)
			{
				Branch branch = branches[i];

				IFlowObject target = branch != null && branch.IsValid ? branch.Target : null;
				if (target == null) continue;
				valid++;
				if (ArticyFlowReader.IsLine(target))
				{
					validLines++;
					if (ArticyFlowReader.HasMenuText(target)) withMenuText = true;
				}
				if (_reader.ReachesLine(target)) waysOn++;
				if (ArticyFlowReader.TryStepOf(target, out ArticyFlowReader.Step step)) _walkStart.Add(step);
			}

			track.ValidBranches = valid;
			track.WaysOn = waysOn;
			track.ChoiceFollows = !track.IsBark && ArticyFactRules.ChoiceFollows(_choicesAre, valid, withMenuText);
			if (track.Call == ArticyFlowTrack.MenuCall.None && !track.ChoiceFollows) track.MenuOpen = false;
			if (track.IsBark) return;

			if (_lookAhead == 0) return;
			DialogueLineCertainty certainty = ArticyFactRules.CertaintyFor(validLines);
			for (int i = 0; i < count; i++)
			{
				Branch branch = branches[i];
				if (branch != null && branch.IsValid && ArticyFlowReader.IsLine(branch.Target))
					AddNextLine(track, branch.Target, certainty, DialogueLineTiming.AfterCurrentLine);
			}
			if (_lookAhead <= DefaultLookAhead) return;

			if (_onFurtherLine == null) _onFurtherLine = OnFurtherLine;
			_walking = track;
			_reader.Walk(_walkStart, _lookAhead, _onFurtherLine);
			_walking = null;
		}

		private void OnFurtherLine(ArticyObject line, int step) =>
			AddNextLine(_walking, line, DialogueLineCertainty.Possible, DialogueLineTiming.Later);


		private void AddNextLine(ArticyFlowTrack track, IFlowObject line, DialogueLineCertainty certainty, DialogueLineTiming when)
		{
			ulong speaker = ArticyFlowReader.SpeakerOf(line);
			if (track == null || speaker == 0) return;
			string clip = _reader.ClipNameOf(line, out bool voiced);
			if (!voiced || string.IsNullOrEmpty(clip)) return;
			track.NextLines.Add(new ArticyFlowTrack.NextLine
			{
				Speaker = speaker,
				ClipName = clip,
				Certainty = certainty,
				When = when,
			});
		}



		private void BuildFacts(ArticyFlowTrack track)
		{
			if (!track.InConversation || track.Line == null) return;
			bool bark = track.IsBark;
			ulong player = PlayerEntityId;

			Resolve(track.Speaker, out FaceCueArticyBridge speakerBridge, out DialogueCharacterRef speakerRef);
			ResolvePlayer(out FaceCueArticyBridge playerBridge, out DialogueCharacterRef playerRef);

			bool addressKnown = false;
			DialogueCharacterRef addressee = default;
			FaceCueArticyBridge addresseeBridge = null;
			if (!bark)
			{
				switch (ArticyFactRules.WhomFor(track.Speaker, track.Speakers, _twoPersonConversations, _soleSpeakerTalksToPlayer,
					        player, out ulong other))
				{
					case ArticyFactRules.Addressee.OtherSpeaker:
						Resolve(other, out addresseeBridge, out addressee);
						addressKnown = !addressee.IsEmpty;
						break;
					case ArticyFactRules.Addressee.Player:
						addressee = playerRef;
						addresseeBridge = playerBridge;
						addressKnown = !addressee.IsEmpty;
						break;
				}
			}
			bool awaitsPlayer = !bark && (track.Call == ArticyFlowTrack.MenuCall.Open
			                              || (track.Call == ArticyFlowTrack.MenuCall.None && track.ChoiceFollows));


			if (track.LineIsNew)
			{
				track.LineIsNew = false;
				track.Changes.Rejoin(speakerRef);
				if (addressKnown) track.Changes.Rejoin(addressee);
				if (awaitsPlayer) track.Changes.Rejoin(playerRef);
			}



			_concerned.Clear();
			if (!bark && track.Speakers != null)
				for (int i = 0; i < track.Speakers.Length; i++) AddUnlessRemoved(track, OwnerOf(track.Speakers[i], player, playerBridge));
			AddOne(_concerned, speakerBridge);
			AddOne(_concerned, addresseeBridge);
			if (awaitsPlayer) AddOne(_concerned, playerBridge);
			for (int i = 0; i < track.NextLines.Count; i++)
				AddUnlessRemoved(track, OwnerOf(track.NextLines[i].Speaker, player, playerBridge));
			for (int i = 0; i < track.Changes.AddedCount; i++) AddOne(_concerned, track.Changes.GetAddedBridge(i) as FaceCueArticyBridge);
			for (int i = 0; i < track.InLine.Count; i++)
				if (track.InLine[i] != null && !_concerned.Contains(track.InLine[i])) track.InLine[i].ClearFacts(track);
			track.InLine.Clear();
			for (int i = 0; i < _concerned.Count; i++) track.InLine.Add(_concerned[i]);
			_concerned.Clear();

			DialogueResponseMenu menu = track.MenuOpen
				? new DialogueResponseMenu { State = DialogueMenuState.Open, Following = speakerRef, Chooser = playerRef }
				: new DialogueResponseMenu { State = DialogueMenuState.Closed };


			_cast.Clear();
			if (!bark && track.Speakers != null)
				for (int i = 0; i < track.Speakers.Length; i++)
				{
					Resolve(track.Speakers[i], out _, out DialogueCharacterRef member);
					if (!member.IsEmpty && !track.Changes.IsRemoved(member)) _cast.Add(member);
				}
			for (int i = 0; i < track.Changes.AddedCount; i++) _cast.Add(track.Changes.GetAdded(i));
			for (int i = 0; i < track.InLine.Count; i++)
			{
				FaceCueArticyBridge bridge = track.InLine[i];
				bool speaks = speakerBridge != null && bridge == speakerBridge;
				bool addressed = addressKnown && bridge == addresseeBridge;
				bool chooses = awaitsPlayer && bridge == playerBridge;
				bool central = speaks || addressed || chooses;
				if (!bridge.MayHold(track, central)) continue;

				DialogueConversationBuilder builder = bridge.BeginLine(track.Conversation,
					bark ? DialogueLineKind.Bark : DialogueLineKind.Conversation);
				builder.Participating = DialogueYesNo.Yes;

				builder.Speaking = speaks ? DialogueYesNo.Yes : DialogueYesNo.No;
				if (addressKnown) builder.Addressed = addressed ? DialogueYesNo.Yes : DialogueYesNo.No;
				if (!speakerRef.IsEmpty) builder.AddLineSpeaker(speakerRef);
				for (int c = 0; c < _cast.Count; c++) builder.AddParticipant(_cast[c]);
				if (speaks)
				{
					if (addressKnown) builder.AddAddressee(addressee);
					if (awaitsPlayer && !playerRef.IsEmpty) builder.AddAwaitingFrom(playerRef);
					builder.Voicing = track.Voiced ? DialogueVoicing.Voiced : DialogueVoicing.Silent;
				}
				if (chooses)
				{
					builder.ExpectedToAnswer = DialogueYesNo.Yes;
					if (!speakerRef.IsEmpty) builder.AddAwaitedBy(speakerRef);
				}
				for (int n = 0; n < track.NextLines.Count; n++)
				{
					ArticyFlowTrack.NextLine next = track.NextLines[n];
					if (OwnerOf(next.Speaker, player, playerBridge) != bridge) continue;
					builder.AddNextLine(new DialogueNextLine { ClipName = next.ClipName, Certainty = next.Certainty, When = next.When });
				}

				if (!bark) builder.Menu = menu;
				bridge.EndLine(track, central);
			}
		}


		private void Resolve(ulong entity, out FaceCueArticyBridge bridge, out DialogueCharacterRef reference)
		{
			if (entity != 0 && entity == PlayerEntityId)
			{
				ResolvePlayer(out bridge, out reference);
				return;
			}
			bridge = BridgeForEntity(entity);
			if (bridge != null)
			{
				reference = BridgeReference(bridge);
				return;
			}
			ArticyReference tag = entity != 0 ? SceneTagFor(entity) : null;
			reference = tag != null ? DialogueCharacterRef.Resolve(tag.gameObject) : default;
		}



		private void ResolvePlayer(out FaceCueArticyBridge bridge, out DialogueCharacterRef reference)
		{
			ulong player = PlayerEntityId;
			bridge = BridgeForEntity(player);
			if (bridge != null)
			{
				reference = BridgeReference(bridge);
				return;
			}
			ArticyReference tag = player != 0 && _playerReference == FaceCueArticyPlayerReference.PreferArticyReference
				? SceneTagFor(player)
				: null;
			reference = tag != null ? DialogueCharacterRef.Resolve(tag.gameObject) : PlayerReference;
			bridge = BridgeOf(reference.Character);
		}


		private static DialogueCharacterRef BridgeReference(FaceCueArticyBridge bridge) =>
			bridge.Character != null
				? DialogueCharacterRef.Resolve(bridge.Character, bridge.transform)
				: DialogueCharacterRef.Resolve(bridge.gameObject);

		private FaceCueArticyBridge OwnerOf(ulong entity, ulong player, FaceCueArticyBridge playerBridge) =>
			entity != 0 && entity == player ? playerBridge : BridgeForEntity(entity);

		private static void AddOne(List<FaceCueArticyBridge> into, FaceCueArticyBridge bridge)
		{
			if (bridge != null && bridge.isActiveAndEnabled && !into.Contains(bridge)) into.Add(bridge);
		}

		private void AddUnlessRemoved(ArticyFlowTrack track, FaceCueArticyBridge bridge)
		{
			if (bridge != null && track.Changes.RemovedCount > 0 && track.Changes.IsRemoved(BridgeReference(bridge))) return;
			AddOne(_concerned, bridge);
		}



		private void JoinConversation(ArticyFlowTrack track, Transform participant)
		{
			if (participant == null) return;
			if (track == null || !track.InConversation)
			{
				WarnNoConversationForParticipant(participant, true, "Articy");
				return;
			}
			if (track.IsBark) return;
			DialogueCharacterRef reference = ParticipantReference(participant, out FaceCueArticyBridge bridge);
			if (reference.IsEmpty) return;
			track.Changes.Add(reference, bridge);
			BuildFacts(track);
		}

		private void LeaveConversation(ArticyFlowTrack track, Transform participant)
		{
			if (participant == null) return;
			if (track == null || !track.InConversation)
			{
				WarnNoConversationForParticipant(participant, false, "Articy");
				return;
			}
			if (track.IsBark) return;
			DialogueCharacterRef reference = ParticipantReference(participant, out _);
			if (reference.IsEmpty) return;
			track.Changes.Remove(reference);
			BuildFacts(track);
		}


		private static DialogueCharacterRef ParticipantReference(Transform participant, out FaceCueArticyBridge bridge)
		{
			bridge = participant.GetComponentInParent<FaceCueArticyBridge>();
			if (bridge == null) bridge = participant.GetComponentInChildren<FaceCueArticyBridge>();
			return bridge != null ? BridgeReference(bridge) : DialogueCharacterRef.Resolve(participant.gameObject);
		}



		private void CallMenu(ArticyFlowTrack track, bool open)
		{
			if (track == null || track.Line == null || track.IsBark) return;
			track.Call = open ? ArticyFlowTrack.MenuCall.Open : ArticyFlowTrack.MenuCall.Closed;
			track.MenuOpen = open;
			BuildFacts(track);
		}



		private void StartVoiceWait(ArticyFlowTrack track)
		{
			track.VoiceStarted = false;
			track.VoiceDone = false;
			Resolve(track.Speaker, out FaceCueArticyBridge speaker, out _);
			SpeakerContext context = speaker != null && speaker.Character != null ? speaker.Character.Speaker : null;
			if (context == null)
			{
				track.VoiceDone = true;
				return;
			}

			if (!AnyTrackWaitsOn(context, track))
			{
				context.VoiceStarted += _onVoiceStarted;
				context.VoiceStopped += _onVoiceStopped;
			}
			track.VoiceSpeaker = context;
			if (!track.Voiced)
			{


				track.VoiceDone = true;
				return;
			}

			track.VoiceSource = context.AudioSource;
			IVoiceSource voice = context.VoiceSource;
			track.SpeakerVoiceSource = voice;
			track.VoiceSourceBusyAtPause = voice != null && voice.IsPlaying;
			track.VoiceSourceLineAtPause = voice != null ? voice.LineNumber : 0;
			track.VoiceStartBy = Time.unscaledTime + Mathf.Max(0f, _voiceStartWait);
		}

		private void StopVoiceWait(ArticyFlowTrack track)
		{
			SpeakerContext context = track.VoiceSpeaker;
			track.VoiceSpeaker = null;
			track.VoiceSource = null;
			track.SpeakerVoiceSource = null;
			if (context == null || AnyTrackWaitsOn(context, track)) return;
			context.VoiceStarted -= _onVoiceStarted;
			context.VoiceStopped -= _onVoiceStopped;
		}

		private bool AnyTrackWaitsOn(SpeakerContext context, ArticyFlowTrack except)
		{
			for (int i = 0; i < _tracks.Count; i++)
				if (_tracks[i] != except && ReferenceEquals(_tracks[i].VoiceSpeaker, context)) return true;
			return false;
		}

		private void OnVoiceStarted(SpeakerContext context)
		{
			for (int i = 0; i < _tracks.Count; i++)
			{
				ArticyFlowTrack track = _tracks[i];
				if (!ReferenceEquals(track.VoiceSpeaker, context)) continue;
				if (!track.VoiceDone) track.VoiceStarted = true;
				if (track.Voiced || track.Line == null) continue;
				track.Voiced = true;
				track.VoicedByGame = true;
				BuildFacts(track);
			}
		}



		private void OnVoiceStopped(SpeakerContext context)
		{
			if (context.IsVoicePlaying) return;
			for (int i = _tracks.Count - 1; i >= 0; i--)
			{
				ArticyFlowTrack track = _tracks[i];
				if (!ReferenceEquals(track.VoiceSpeaker, context)) continue;
				if (track.VoicedByGame && _silentOnceVoiceEnds && track.Voiced && track.Line != null)
				{
					track.Voiced = false;
					BuildFacts(track);
					continue;
				}
				if (!track.VoiceStarted || track.VoiceDone) continue;
				track.VoiceDone = true;
				StopVoiceWait(track);
				AfterVoice(track);
			}
		}




		private void WaitForLine(ArticyFlowTrack track)
		{
			if (track.Line == null) return;
			if (!track.BranchesKnown && Time.frameCount > track.PausedFrame)
				OnBranchesUpdated(track, track.FlowPlayer.AvailableBranches);
			SpeakerContext context = track.VoiceSpeaker;
			if (context == null || track.VoiceDone) return;

			IVoiceSource voice = track.SpeakerVoiceSource;

			if (voice is UnityEngine.Object unityObject && unityObject == null) voice = null;
			if (!track.VoiceStarted)
			{
				if (voice != null && voice.IsPlaying
				    && (!track.VoiceSourceBusyAtPause || voice.LineNumber != track.VoiceSourceLineAtPause))
				{
					track.VoiceStarted = true;
					track.HeardOnVoiceSource = true;
					track.VoiceSourceLine = voice.LineNumber;
					return;
				}
				if (Time.unscaledTime <= track.VoiceStartBy || (track.VoiceSource != null && track.VoiceSource.isPlaying)) return;
			}
			else if (!track.HeardOnVoiceSource || (voice != null && voice.IsPlaying && voice.LineNumber == track.VoiceSourceLine))
			{
				return;
			}
			track.VoiceDone = true;
			StopVoiceWait(track);
			AfterVoice(track);
		}


		private void AfterVoice(ArticyFlowTrack track)
		{
			if (!track.VoiceDone || !track.BranchesKnown || track.Line == null) return;
			if (track.IsBark)
			{
				EndConversation(track);
				return;
			}
			bool changed = false;
			if (!track.AfterVoiceDone)
			{
				track.AfterVoiceDone = true;
				if (_silentOnceVoiceEnds && track.Voiced)
				{
					track.Voiced = false;
					changed = true;
				}
			}
			if (track.Call == ArticyFlowTrack.MenuCall.None && track.ChoiceFollows && !track.MenuOpen)
			{
				track.MenuOpen = true;
				changed = true;
			}
			if (track.WaysOn == 0 && track.Call != ArticyFlowTrack.MenuCall.Open)
			{
				EndConversation(track);
				return;
			}
			if (changed) BuildFacts(track);
		}
	}
}
#endif
