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
	/// <summary>
	/// Passes a flow player's pauses and branches to the <see cref="FaceCueArticyIntegrationManager"/>.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Add it to the flow player's object in the editor, beside the flow player. articy calls the callbacks a flow player has
	/// when it starts, so with this in place FaceCue hears each line as the flow player pauses on it, before your own code
	/// plays its voice. The Integration Manager's inspector adds one to every flow player in the open scenes.
	/// </para>
	/// <para>
	/// It changes nothing in the flow, and your own callbacks on the same object are called as before. A flow player without
	/// one is still followed, through its events.
	/// </para>
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/FaceCue Articy Flow Listener")]
	[DisallowMultipleComponent]
	public sealed class FaceCueArticyFlowListener : MonoBehaviour, IArticyFlowPlayerCallbacks
	{
		private FaceCueArticyIntegrationManager _manager;
		private ArticyFlowTrack _track;

		internal void Follow(FaceCueArticyIntegrationManager manager, ArticyFlowTrack track)
		{
			_manager = manager;
			_track = track;
		}

		/// <summary>Passes the flow player's pause to the Integration Manager.</summary>
		/// <param name="aObject">The object the flow player paused on, or null at the flow's end.</param>
		public void OnFlowPlayerPaused(IFlowObject aObject)
		{
			if (_manager != null && _track != null) _manager.OnFlowPlayerPaused(_track, aObject);
		}

		/// <summary>Passes the branches that follow the pause to the Integration Manager.</summary>
		/// <param name="aBranches">Every way on from the pause, valid or not.</param>
		public void OnBranchesUpdated(IList<Branch> aBranches)
		{
			if (_manager != null && _track != null) _manager.OnBranchesUpdated(_track, aBranches);
		}
	}
}
#endif
