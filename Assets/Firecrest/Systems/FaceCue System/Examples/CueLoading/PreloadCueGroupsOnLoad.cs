// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// This script is a worked example of loading whole streamable groups of a
// Cue Registry before their lines play. The first line to play from a
// streamable group loads that group, which is quick, but on very low-end or
// older mobile devices, or a busy one, it can show as a stall on that line's
// first frame. Loading the groups a scene needs when it starts
// keeps every line's first frame smooth there too.
//
// Each character's On First Load setting already handles this on its own.
// Reach for this when you know ahead of time which groups a scene uses:
//   - a level or episode whose dialogue sits in one or two groups
//   - a very large group, thousands of lines, that you would rather load once
//   - a loading screen that counts the cues as one of its steps
//
// FaceCueRegistry.PreloadGroup returns once the group is loaded, and
// PreloadGroupAsync returns a request to wait on. A loaded group stays
// loaded for the rest of the run, and asking for it again costs nothing.
//
// =====================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Examples
{
	/// <summary>
	/// Loads chosen streamable groups of one or more Cue Registries when this object starts, so their lines do not
	/// load them when they first play.
	/// </summary>
	/// <remarks>
	/// Place it in the scene whose dialogue the groups hold, or in a loading screen before it. Loading in the
	/// background keeps the scene running, and a line that plays before its group has loaded loads it on the spot.
	/// </remarks>
	/// <example>
	/// <code>
	/// // the same thing from your own loading sequence, without this component
	/// yield return registry.PreloadGroupAsync("Chapter 2");
	/// </code>
	/// </example>
	public sealed class PreloadCueGroupsOnLoad : MonoBehaviour
	{
		/// <summary>One streamable group to load, named by its registry and its name in that registry.</summary>
		[Serializable]
		public struct GroupToLoad
		{
			/// <summary>The registry the group belongs to.</summary>
			public FaceCueRegistry Registry;

			/// <summary>The group's name, as the Cue Registry window shows it.</summary>
			public string Group;
		}

		[Tooltip("The Cue Registries whose streamable groups you can pick from below.")]
		[SerializeField] private FaceCueRegistry[] _registries = Array.Empty<FaceCueRegistry>();

		[Tooltip("The streamable groups to load when this object starts.")]
		[SerializeField] private List<GroupToLoad> _groups = new List<GroupToLoad>();

		[Tooltip("Loads the groups without holding up the scene.\n\n" +
		         "On, the scene keeps running while the groups load, and a line that plays before its group is ready " +
		         "loads it on the spot. Off, everything waits here until every group is loaded, which suits a loading " +
		         "screen that counts this as one of its steps.")]
		[SerializeField] private bool _loadInBackground = true;

		/// <summary>The registries whose streamable groups can be picked.</summary>
		public IReadOnlyList<FaceCueRegistry> Registries => _registries;

		/// <summary>The streamable groups this component loads.</summary>
		public IReadOnlyList<GroupToLoad> Groups => _groups;

		/// <summary>True once every chosen group has finished loading.</summary>
		public bool IsDone { get; private set; }

		private IEnumerator Start()
		{
			if (!_loadInBackground)
			{
				foreach (var g in _groups)
					if (g.Registry != null) g.Registry.PreloadGroup(g.Group);
				IsDone = true;
				yield break;
			}

			// start every group at once, then wait for them all: they load side by side
			var requests = new List<CueGroupPreload>(_groups.Count);
			foreach (var g in _groups)
				if (g.Registry != null) requests.Add(g.Registry.PreloadGroupAsync(g.Group));
			foreach (var request in requests)
				yield return request;
			IsDone = true;
		}
	}
}
