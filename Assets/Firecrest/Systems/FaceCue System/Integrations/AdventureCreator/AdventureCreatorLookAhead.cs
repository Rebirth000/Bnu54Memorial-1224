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
	internal sealed class AdventureCreatorLookAhead
	{

		private const int MaxSteps = 256;

		internal struct NextLine
		{
			internal ActionSpeech Action;
			internal AC.Char Speaker;
			internal DialogueLineCertainty Certainty;
			internal DialogueLineTiming When;
		}

		private struct Step
		{
			internal List<Action> Actions;
			internal int Index;
			internal bool Branched;
			internal bool PastMenu;
		}

		private readonly List<NextLine> _found = new List<NextLine>();
		private readonly List<Step> _pending = new List<Step>();
		private readonly HashSet<Action> _seen = new HashSet<Action>();

		internal IReadOnlyList<NextLine> Found => _found;





		internal static bool Starts(ActionList list, ActionList child, ActionListAsset childAsset)
		{
			if (list == null || list.actions == null || child == null) return false;
			for (int a = 0; a < list.actions.Count; a++)
			{
				Action action = list.actions[a];
				if (action == null) continue;
				if (action is ActionRunActionList run
				    && (run.actionList == child || (childAsset != null && run.invActionList == childAsset)))
					return true;
				if (action.endings == null) continue;
				for (int e = 0; e < action.endings.Count; e++)
				{
					ActionEnd ending = action.endings[e];
					if (ending == null || ending.resultAction != ResultAction.RunCutscene) continue;
					if (ending.linkedCutscene == child || (childAsset != null && ending.linkedAsset == childAsset)) return true;
				}
			}
			return false;
		}


		internal bool MenuNext { get; private set; }



		internal bool SpeakerUnknown { get; private set; }

		internal void Clear()
		{
			_found.Clear();
			_pending.Clear();
			_seen.Clear();
			MenuNext = false;
			SpeakerUnknown = false;
		}


		internal static bool FindPlaying(Speech speech, out ActionList list, out int index)
		{
			list = null;
			index = -1;
			if (speech == null) return false;
			if (KickStarter.actionListManager != null && Search(KickStarter.actionListManager.ActiveLists, speech, out list, out index))
				return true;
			return KickStarter.actionListAssetManager != null
			       && Search(KickStarter.actionListAssetManager.ActiveLists, speech, out list, out index);
		}

		private static bool Search(List<ActiveList> lists, Speech speech, out ActionList found, out int index)
		{
			found = null;
			index = -1;
			if (lists == null) return false;
			for (int l = 0; l < lists.Count; l++)
			{
				ActionList list = lists[l] != null ? lists[l].actionList : null;
				if (list == null || list.actions == null) continue;
				for (int a = 0; a < list.actions.Count; a++)
				{
					if (!(list.actions[a] is ActionSpeech play) || !play.isRunning || play.Speaker != speech.speaker) continue;
					if (speech.LineID >= 0 && play.lineID >= 0 && play.lineID != speech.LineID) continue;
					found = list;
					index = a;
					return true;
				}
			}
			return false;
		}


		internal void Walk(List<Action> actions, int index)
		{
			Clear();
			if (actions == null || index < 0 || index >= actions.Count || actions[index] == null) return;
			_seen.Add(actions[index]);
			FollowEndings(actions, index, branched: false, pastMenu: false);

			for (int steps = 0; _pending.Count > 0 && steps < MaxSteps; steps++)
			{
				int last = _pending.Count - 1;
				Step step = _pending[last];
				_pending.RemoveAt(last);
				Visit(step);
			}
			_pending.Clear();
		}

		private void Visit(Step step)
		{
			if (step.Actions == null || step.Index < 0 || step.Index >= step.Actions.Count) return;
			Action action = step.Actions[step.Index];
			if (action == null || !_seen.Add(action)) return;

			if (!action.isEnabled)
			{

				action.Upgrade();
				if (action.endings.Count > 0) Follow(step.Actions, step.Index, action.endings[0], step.Branched, step.PastMenu);
				return;
			}

			if (action is ActionSpeech play)
			{
				AC.Char speaker = SpeakerOf(play, out bool known);
				if (!known)
				{
					if (!step.PastMenu) SpeakerUnknown = true;
					return;
				}
				_found.Add(new NextLine
				{
					Action = play,
					Speaker = speaker,
					Certainty = step.Branched ? DialogueLineCertainty.OneOfSeveral : DialogueLineCertainty.Certain,
					When = step.PastMenu ? DialogueLineTiming.Later : DialogueLineTiming.AfterCurrentLine,
				});
				return;
			}

			if (action is ActionConversation menu)
			{
				VisitMenu(step, menu);
				return;
			}

			if (action is ActionRunActionList || !IsReadable(action)) return;
			FollowEndings(step.Actions, step.Index, step.Branched, step.PastMenu);
		}

		private void VisitMenu(Step step, ActionConversation menu)
		{
			if (!step.Branched && !step.PastMenu) MenuNext = true;
			if (menu.parameterID >= 0) return;
			if (menu.overrideOptions)
			{

				FollowEndings(step.Actions, step.Index, branched: true, pastMenu: true);
				return;
			}

			Conversation conversation = menu.conversation != null ? menu.conversation : menu.AssignFile(menu.constantID, menu.conversation);
			if (conversation == null || conversation.options == null) return;
			for (int i = 0; i < conversation.options.Count; i++)
			{
				ButtonDialog option = conversation.options[i];
				if (option == null || !option.isOn) continue;
				List<Action> optionActions = ActionsOf(conversation, option);
				if (optionActions != null) Push(optionActions, 0, branched: true, pastMenu: true);
			}
		}

		private static List<Action> ActionsOf(Conversation conversation, ButtonDialog option)
		{
			switch (conversation.interactionSource)
			{
				case InteractionSource.InScene:
					return option.dialogueOption != null ? option.dialogueOption.actions : null;
				case InteractionSource.AssetFile:
					return option.assetFile != null ? option.assetFile.actions : null;
				default:
					return null;
			}
		}

		private void FollowEndings(List<Action> actions, int index, bool branched, bool pastMenu)
		{
			Action action = actions[index];

			action.Upgrade();
			List<ActionEnd> endings = action.endings;
			if (endings == null || endings.Count == 0)
			{

				if (action.NumSockets > 0) Push(actions, index + 1, branched, pastMenu);
				return;
			}
			if (action.NumSockets <= 0) return;
			int count = Mathf.Min(endings.Count, Mathf.Max(action.NumSockets, 1));
			bool several = count > 1 && !action.RunAllOutputs;
			for (int e = 0; e < count; e++)
				Follow(actions, index, endings[e], branched || several, pastMenu);
		}

		private void Follow(List<Action> actions, int index, ActionEnd ending, bool branched, bool pastMenu)
		{
			if (ending == null) return;
			switch (ending.resultAction)
			{
				case ResultAction.Continue:
					Push(actions, index + 1, branched, pastMenu);
					break;
				case ResultAction.Skip:
					int target = ending.skipActionActual != null ? actions.IndexOf(ending.skipActionActual) : -1;
					if (target < 0) target = ending.skipAction;
					Push(actions, target, branched, pastMenu);
					break;
				default:

					break;
			}
		}

		private void Push(List<Action> actions, int index, bool branched, bool pastMenu)
		{
			if (index < 0 || index >= actions.Count) return;
			_pending.Add(new Step { Actions = actions, Index = index, Branched = branched, PastMenu = pastMenu });
		}


		private static bool IsReadable(Action action)
		{
			System.Reflection.Assembly assembly = action.GetType().Assembly;
			return assembly == typeof(Action).Assembly || assembly == typeof(AdventureCreatorLookAhead).Assembly;
		}

		private static AC.Char SpeakerOf(ActionSpeech play, out bool known)
		{
			known = false;
			if (play.parameterID >= 0) return null;
			known = true;
			if (play.isPlayer) return KickStarter.player;
			if (play.speaker != null) return play.speaker;

			return play.constantID != 0 ? play.AssignFile(play.constantID, play.speaker) : null;
		}
	}
}
#endif
