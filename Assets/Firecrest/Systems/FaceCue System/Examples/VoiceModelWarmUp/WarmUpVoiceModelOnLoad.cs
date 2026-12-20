// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// This script is a worked example of loading Live Viseme's voice model
// before a character needs it. The model loads once per run and takes
// noticeably longer than anything else about a spoken line, so a loading
// screen or a menu is the natural place to pay for it.
//
// The project's own Voice Model Warm-Up setting, under a Speech driver's
// Optimization section, covers the common cases without any code. Reach
// for this instead when the moment is yours to choose:
//   - a loading bar that wants the model loaded as one of its steps
//   - a title screen that warms up while the player reads it
//   - a game that only ever speaks in some of its scenes
//
// FaceCueRecognizer.WarmUpModel returns once the model is loaded, and
// WarmUpModelInBackground returns immediately. Either is safe to call
// more than once: the second call costs nothing.
//
// =====================================================================

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Examples
{
	/// <summary>
	/// Loads Live Viseme's voice model when this object starts, so the first spoken line does not wait for it.
	/// </summary>
	/// <remarks>
	/// Place it on an object in a loading screen or a menu scene. Loading in the background keeps the scene running,
	/// and a character that speaks before it finishes starts its mouth once the model is ready.
	/// </remarks>
	/// <example>
	/// <code>
	/// // the same thing from your own loading sequence, without this component
	/// FaceCueRecognizer.WarmUpModelInBackground();
	/// </code>
	/// </example>
	public sealed class WarmUpVoiceModelOnLoad : MonoBehaviour
	{
		[Tooltip("Loads the voice model without holding up the scene.\n\n" +
		         "On, the scene keeps running while the model loads, and a character that speaks before it is ready " +
		         "starts moving its mouth once it is. Off, everything waits here until the model is loaded, which " +
		         "suits a loading bar that counts this as one of its steps.")]
		[SerializeField] private bool _loadInBackground = true;

		private void Start()
		{
			if (_loadInBackground) FaceCueRecognizer.WarmUpModelInBackground();
			else FaceCueRecognizer.WarmUpModel();
		}
	}
}
