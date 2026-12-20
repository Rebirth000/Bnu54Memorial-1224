// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if FACECUE_ARTICY_IMPORTER
using System.Collections.Generic;
using Articy.Unity;
using Articy.Unity.Interfaces;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	internal sealed class ArticyFlowReader
	{

		internal struct Step
		{
			internal ArticyObject Node;
			internal ulong Pin;
		}


		private const int MaxPassThrough = 64;

		private readonly Dictionary<ulong, ulong[]> _speakersByDialogue = new Dictionary<ulong, ulong[]>();
		private readonly Dictionary<ulong, string> _clipByAsset = new Dictionary<ulong, string>();
		private readonly Dictionary<(ulong, ulong), Step[]> _next = new Dictionary<(ulong, ulong), Step[]>();
		private readonly List<ulong> _ids = new List<ulong>();
		private readonly List<Step> _steps = new List<Step>();
		private readonly List<Step> _frontier = new List<Step>();
		private readonly List<Step> _found = new List<Step>();
		private readonly HashSet<ulong> _seen = new HashSet<ulong>();
		private readonly List<Step> _reach = new List<Step>();
		private readonly HashSet<ulong> _reachSeen = new HashSet<ulong>();

		internal void Forget()
		{
			_speakersByDialogue.Clear();
			_clipByAsset.Clear();
			_next.Clear();
			_frontier.Clear();
			_found.Clear();
			_seen.Clear();
		}

		internal static bool IsLine(IFlowObject node) => node is IDialogueFragment;

		internal static ulong SpeakerOf(IFlowObject node)
		{
			ArticyObject speaker = node is IObjectWithSpeaker withSpeaker ? withSpeaker.Speaker : null;
			return speaker != null ? speaker.Id : 0;
		}

		internal static ArticyObject DialogueOf(ArticyObject node)
		{
			for (ArticyObject walk = node; walk != null; walk = walk.Parent)
				if (walk is IDialogue) return walk;
			return null;
		}


		internal static bool HasMenuText(IFlowObject node)
		{
			ArticyString menu = node is IObjectWithLocalizableMenuText localized ? localized.MenuText
				: node is IObjectWithMenuText plain ? plain.MenuText
				: null;
			return menu != null && !string.IsNullOrEmpty(menu.UnresolvedValue);
		}


		internal ulong[] SpeakersOf(ArticyObject dialogue)
		{
			if (dialogue == null) return System.Array.Empty<ulong>();
			if (_speakersByDialogue.TryGetValue(dialogue.Id, out ulong[] kept)) return kept;

			_ids.Clear();
			List<ArticyObject> children = dialogue.Children;
			if (children != null)
			{
				for (int i = 0; i < children.Count; i++)
				{
					ulong speaker = SpeakerOf(children[i]);
					if (speaker != 0 && !_ids.Contains(speaker)) _ids.Add(speaker);
				}
			}
			kept = _ids.ToArray();
			_ids.Clear();
			_speakersByDialogue[dialogue.Id] = kept;
			return kept;
		}



		internal string ClipNameOf(IFlowObject line, out bool voiced)
		{
			voiced = false;
			ArticyMultiLanguageString text = line is IObjectWithLocalizableText withText ? withText.Text : null;
			ArticyRef voice = text != null ? text.VOAssetRef : null;
			if (voice == null || !voice.HasReference) return null;
			voiced = true;
			if (_clipByAsset.TryGetValue(voice.id, out string name)) return name;

			string path = voice.GetObject() is IAsset asset ? asset.AssetRefPath : null;
			name = string.IsNullOrEmpty(path) ? null : System.IO.Path.GetFileNameWithoutExtension(path);
			_clipByAsset[voice.id] = name;
			return name;
		}


		internal static bool TryStepOf(IFlowObject target, out Step step)
		{
			step = default;
			if (target is ArticyObject node)
			{
				step = new Step { Node = node };
				return true;
			}
			if (target is IInputPin input && input.Owner != null)
			{
				step = new Step { Node = input.Owner, Pin = input.Id };
				return true;
			}
			if (target is IOutputPin output && output.Owner != null)
			{
				step = new Step { Node = output.Owner, Pin = output.Id };
				return true;
			}
			return false;
		}



		internal void Walk(List<Step> start, int lastStep, System.Action<ArticyObject, int> onLine)
		{
			_frontier.Clear();
			_seen.Clear();
			for (int i = 0; i < start.Count; i++)
			{
				if (start[i].Node == null) continue;
				_frontier.Add(start[i]);
				_seen.Add(start[i].Node.Id);
			}

			for (int depth = 2; depth <= lastStep && _frontier.Count > 0; depth++)
			{
				_found.Clear();
				int passThrough = MaxPassThrough;
				for (int f = 0; f < _frontier.Count; f++) Expand(_frontier[f], ref passThrough);
				_frontier.Clear();
				for (int i = 0; i < _found.Count; i++)
				{
					onLine(_found[i].Node, depth);
					_frontier.Add(_found[i]);
				}
			}
			_frontier.Clear();
			_found.Clear();
		}



		internal bool ReachesLine(IFlowObject target)
		{
			if (target == null) return false;
			if (IsLine(target)) return true;
			if (!TryStepOf(target, out Step start)) return false;

			_reach.Clear();
			_reachSeen.Clear();
			_reach.Add(start);
			_reachSeen.Add(start.Node.Id);
			for (int i = 0; i < _reach.Count && i < MaxPassThrough; i++)
			{
				Step[] next = Successors(_reach[i]);
				for (int n = 0; n < next.Length; n++)
				{
					Step step = next[n];
					if (step.Node == null) continue;
					if (IsLine(step.Node))
					{
						_reach.Clear();
						return true;
					}
					if (_reachSeen.Add(step.Node.Id)) _reach.Add(step);
				}
			}
			_reach.Clear();
			return false;
		}


		private void Expand(Step from, ref int passThrough)
		{
			Step[] next = Successors(from);
			for (int i = 0; i < next.Length; i++)
			{
				Step step = next[i];
				if (step.Node == null || !_seen.Add(step.Node.Id)) continue;
				if (IsLine(step.Node)) _found.Add(step);
				else if (passThrough-- > 0) Expand(step, ref passThrough);
			}
		}

		private Step[] Successors(Step from)
		{
			(ulong, ulong) key = (from.Node.Id, from.Pin);
			if (_next.TryGetValue(key, out Step[] kept)) return kept;

			_steps.Clear();
			ArticyObject node = from.Node;
			bool container = node is IDialogue || node is IFlowFragment;
			if (node is IJump jump)
			{
				if (jump.Target != null) _steps.Add(new Step { Node = jump.Target, Pin = jump.TargetPin });
			}

			else if (from.Pin != 0 && container && AddInputPin(node, from.Pin)) { }
			else if (from.Pin != 0 && AddOutputPin(node, from.Pin)) { }
			else if (container) AddInputPin(node, 0);
			else AddOutputPin(node, 0);

			kept = _steps.ToArray();
			_steps.Clear();
			_next[key] = kept;
			return kept;
		}


		private bool AddInputPin(ArticyObject node, ulong pin)
		{
			if (!(node is IInputPinsOwner owner)) return false;
			List<IInputPin> pins = owner.GetInputPins();
			if (pins == null) return false;
			bool any = false;
			for (int i = 0; i < pins.Count; i++)
			{
				if (pins[i] == null || (pin != 0 && pins[i].Id != pin)) continue;
				AddConnections(pins[i].GetOutgoingConnections());
				any = true;
			}
			return any;
		}

		private bool AddOutputPin(ArticyObject node, ulong pin)
		{
			if (!(node is IOutputPinsOwner owner)) return false;
			List<IOutputPin> pins = owner.GetOutputPins();
			if (pins == null) return false;
			bool any = false;
			for (int i = 0; i < pins.Count; i++)
			{
				if (pins[i] == null || (pin != 0 && pins[i].Id != pin)) continue;
				AddConnections(pins[i].GetOutgoingConnections());
				any = true;
			}
			return any;
		}

		private void AddConnections(List<IOutgoingConnection> connections)
		{
			if (connections == null) return;
			for (int i = 0; i < connections.Count; i++)
			{
				IOutgoingConnection connection = connections[i];
				if (connection != null && connection.Target != null)
					_steps.Add(new Step { Node = connection.Target, Pin = connection.TargetPin });
			}
		}
	}
}
#endif
