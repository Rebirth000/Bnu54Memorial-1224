// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if FACECUE_ARTICY_IMPORTER
using System.Collections.Generic;
using Articy.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	internal sealed class ArticyFlowTrack
	{
		internal enum MenuCall
		{
			None,
			Open,
			Closed,
		}


		internal struct NextLine
		{
			internal ulong Speaker;
			internal string ClipName;
			internal DialogueLineCertainty Certainty;
			internal DialogueLineTiming When;
		}

		internal readonly ArticyFlowPlayer FlowPlayer;
		internal readonly OnFlowPlayerPausedCallback OnPaused;
		internal readonly OnBranchesUpdatedCallback OnBranches;
		internal FaceCueArticyFlowListener Listener;

		internal IFlowObject LastPaused;
		internal object LastStartOn;
		internal int PausedFrame;
		internal bool WarnedMissedPause;


		internal bool InConversation;
		internal bool IsBark;
		internal DialogueConversationId Conversation;

		internal DialogueConversationId DialogueConversation;
		internal int Number;


		internal ArticyObject Line;
		internal ulong Speaker;
		internal ulong[] Speakers;
		internal bool Voiced;

		internal string ClipName;
		internal bool BranchesKnown;
		internal int ValidBranches;

		internal int WaysOn;
		internal bool ChoiceFollows;
		internal bool MenuOpen;
		internal MenuCall Call;
		internal readonly List<NextLine> NextLines = new List<NextLine>();



		internal SpeakerContext VoiceSpeaker;
		internal UnityEngine.AudioSource VoiceSource;
		internal IVoiceSource SpeakerVoiceSource;
		internal bool VoiceSourceBusyAtPause;
		internal int VoiceSourceLineAtPause;
		internal bool HeardOnVoiceSource;
		internal int VoiceSourceLine;
		internal bool VoiceStarted;

		internal bool VoicedByGame;
		internal bool VoiceDone;
		internal float VoiceStartBy;
		internal bool AfterVoiceDone;


		internal readonly List<FaceCueArticyBridge> InLine = new List<FaceCueArticyBridge>();


		internal bool LineIsNew;

		internal bool VoiceLooked;


		internal readonly DialogueParticipantChanges Changes = new DialogueParticipantChanges();

		internal ArticyFlowTrack(ArticyFlowPlayer flowPlayer, FaceCueArticyIntegrationManager manager)
		{
			FlowPlayer = flowPlayer;
			OnPaused = paused => manager.OnFlowPlayerPaused(this, paused);
			OnBranches = branches => manager.OnBranchesUpdated(this, branches);
		}

		internal void ResetLine()
		{
			Line = null;
			Speaker = 0;
			Speakers = null;
			Voiced = false;
			ClipName = null;
			BranchesKnown = false;
			ValidBranches = 0;
			WaysOn = 0;
			ChoiceFollows = false;
			MenuOpen = false;
			Call = MenuCall.None;
			NextLines.Clear();
			HeardOnVoiceSource = false;
			VoiceStarted = false;
			VoicedByGame = false;
			VoiceDone = false;
			AfterVoiceDone = false;
			LineIsNew = true;
			VoiceLooked = false;
		}
	}
}
#endif
