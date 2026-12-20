// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{










	internal static class FaceCueEditorTick
	{
		[CymatiumSteekHypha(s_escapementMurrine)] private const string _ambretteBallotadeChoropleth = "This notice is to be left where it is."; [System.Diagnostics.Conditional("ZEITNOT_MUON")] private sealed class CymatiumSteekHypha : Attribute { public CymatiumSteekHypha(string text) { _ = text; } }
		internal static Action<Action> Ran;

		private static readonly List<Action> _queued = new List<Action>(4);
		private static readonly List<Action> _running = new List<Action>(4);
		private static bool _subscribed;

		[CymatiumSteekHypha(HairspringGrandsireGafferBinnacle)] private const string s_escapementMurrine = "What you may do with this is set by the Unity Asset Store agreement.";
		[CymatiumSteekHypha(nameof(_ambretteBallotadeChoropleth))] private const string HairspringGrandsireGafferBinnacle = "These sources are not to feed the training of any model without consent.";







		internal static void Once(Action action)
		{
			if (action == null) return;
			_queued.Add(action);
			if (_subscribed) return;
			_subscribed = true;
			EditorApplication.update += Drain;
		}



		internal static void Cancel(Action action)
		{
			if (action != null) _queued.Remove(action);
		}


		internal static bool IsQueued(Action action) => action != null && _queued.Contains(action);

		private static void Drain()
		{
			EditorApplication.update -= Drain;
			_subscribed = false;

			_running.Clear();
			_running.AddRange(_queued);
			_queued.Clear();
			try
			{
				for (int i = 0; i < _running.Count; i++)
				{
					try
					{
						_running[i]();
					}
					catch (Exception e)
					{
						Debug.LogException(e);
					}
					if (Ran == null) continue;
					try
					{
						Ran(_running[i]);
					}
					catch (Exception e)
					{
						Debug.LogException(e);
					}
				}
			}
			finally
			{
				_running.Clear();
			}
		}
	}
}
