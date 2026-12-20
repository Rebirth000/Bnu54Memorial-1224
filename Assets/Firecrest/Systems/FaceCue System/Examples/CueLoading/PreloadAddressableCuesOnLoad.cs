// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// This script is a worked example of loading the cue files of lines found
// through Addressables before those lines play, and keeping them loaded while
// the scene runs. A line loads its own cue files in the background when it first
// plays, which is quick when the files ship with the game. When they come from a
// server, each line's first play waits on the download, and the face joins the
// line late. Loading them when the scene starts means every line finds its files
// already there.
//
// Each character's On First Load setting already handles a late file on its own.
// Reach for this when you know ahead of time which lines a scene uses:
//   - dialogue for a level or an episode served from a server
//   - a loading screen that counts the cues as one of its steps
//
// It uses Addressables' own calls only. Give the cue files a label in the
// Addressables Groups window, then pick that label here. The files stay loaded
// while this object exists, and are let go when it is destroyed.
//
// It also starts Addressables, even with no label picked. Until something
// starts Addressables, the first line that looks its cues up there starts it,
// and that line's first frame pays for it, which with a large catalog is a
// visible hitch. Place this in a loading scene and that cost lands where
// nobody sees it.
//
// =====================================================================

#if FACECUE_ADDRESSABLES
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Firecrest.Systems.FaceCue.Examples
{
	/// <summary>
	/// Starts Addressables and loads every cue file under chosen Addressables labels when this object starts, and keeps
	/// them loaded until it is destroyed, so lines found through Addressables find their cue files already there.
	/// </summary>
	/// <remarks>
	/// Place it in the scene whose dialogue the labels hold, or in a loading screen before it. The files load in the
	/// background, so the scene keeps running, and a line that plays before they are in loads its own as usual. A
	/// loading screen can wait on <see cref="IsDone"/>. With no label chosen it only starts Addressables, so the first
	/// line that looks its cues up there does not have to.
	/// </remarks>
	/// <example>
	/// <code>
	/// // a loading screen waiting for the cue files before it moves on
	/// yield return new WaitUntil(() => preloader.IsDone);
	/// </code>
	/// </example>
	public sealed class PreloadAddressableCuesOnLoad : MonoBehaviour
	{
		[Tooltip("The Addressables labels whose cue files load when this object starts.\n\n" +
		         "Give the cue files a label of their own in the Addressables Groups window, so nothing else loads with them.")]
		[SerializeField] private List<string> _labels = new List<string>();

		// one per label, held so the files stay loaded
		private readonly List<AsyncOperationHandle<IList<TextAsset>>> _loads = new List<AsyncOperationHandle<IList<TextAsset>>>();

		/// <summary>The Addressables labels whose cue files this component loads.</summary>
		public IReadOnlyList<string> Labels => _labels;

		/// <summary>True once Addressables has started and the files under every chosen label have finished loading.</summary>
		public bool IsDone { get; private set; }

		private IEnumerator Start()
		{
			// started here, so the first line that looks its cues up doesn't pay for it
			var start = Addressables.InitializeAsync(false);
			yield return start;
			Addressables.Release(start);

			// start every label at once, then wait for them all: they load side by side
			foreach (string label in _labels)
				if (!string.IsNullOrEmpty(label))
					_loads.Add(Addressables.LoadAssetsAsync<TextAsset>(label, null));
			foreach (var load in _loads)
				yield return load;
			IsDone = true;
		}

		// lets the files go, so they can unload once no line holds them either
		private void OnDestroy()
		{
			foreach (var load in _loads)
				if (load.IsValid()) Addressables.Release(load);
			_loads.Clear();
		}
	}
}
#endif
