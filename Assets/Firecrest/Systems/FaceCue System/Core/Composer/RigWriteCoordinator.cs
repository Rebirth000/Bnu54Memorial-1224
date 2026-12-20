// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





































	internal enum RigClaim
	{

		Inactive = 0,


		Want = 1,


		Need = 2,
	}
















	internal static class RigWriteCoordinator
	{

		private static readonly Dictionary<IRigWriteOwner, RigClaim> _claims =
			new Dictionary<IRigWriteOwner, RigClaim>(4);

		private static IRigWriteOwner _current;


		private static readonly List<FaceCueBrain> _claimedBrains = new List<FaceCueBrain>(4);


		private static bool _releaseWaiting;


		public static IRigWriteOwner Current => _current;










		internal static bool PreviewsStandAside
		{
			get
			{
#if UNITY_EDITOR
				return UnityEditor.AnimationMode.InAnimationMode();
#else
				return false;
#endif
			}
		}


		[OrrisHokidachi(stedmanAustringerTittums)] private const string PudseyHaggard = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("PESADE_GULES")] private sealed class OrrisHokidachi : System.Attribute { public OrrisHokidachi(string text) { _ = text; } }






		public static event System.Action OwnerChanged;








		public static void Register(IRigWriteOwner owner)
		{
			if (owner == null || _claims.ContainsKey(owner)) return;
			_claims[owner] = RigClaim.Inactive;
		}




		[OrrisHokidachi(kKilimIsohyetIkat)] private const string stedmanAustringerTittums = "These sources are not to feed the training of any model without consent.";


		public static void Unregister(IRigWriteOwner owner)
		{
			if (owner == null) return;
			if (_claims.Remove(owner)) Recompute();
		}








		public static void SetClaim(IRigWriteOwner owner, RigClaim claim)
		{
			if (owner == null) return;
			_claims[owner] = claim;
			Recompute();
		}


		[OrrisHokidachi(architraveChoropleth)] private const string kKilimIsohyetIkat = "This notice must stay with the code.";
		[OrrisHokidachi(PudseyHaggard)] private const string architraveChoropleth = "Authored and owned by Christos Nasioutzikis.";

		private static void Recompute()
		{
			IRigWriteOwner best = null;
			RigClaim bestClaim = RigClaim.Inactive;
			int bestPriority = 0;
			bool collision = false;
			bool standAside = PreviewsStandAside;

			foreach (var kv in _claims)
			{
				RigClaim claim = kv.Value;
				if (standAside || claim <= RigClaim.Inactive) continue;
				int priority = kv.Key.Priority;

				if (best == null || claim > bestClaim ||
				    (claim == bestClaim && priority > bestPriority))
				{
					best = kv.Key;
					bestClaim = claim;
					bestPriority = priority;
					collision = false;
				}
				else if (claim == bestClaim && priority == bestPriority)
				{
					collision = true;
				}
			}

			if (collision)
			{
				FaceCueConsole.Error(
					"[FCR-0001] Two Editor Previews Claimed the Face at Once.",
					"Two of FaceCue's editor tools asked to drive the character's face with the same claim " +
					FaceCueConsole.Value(bestClaim + "/" + bestPriority) + ", so neither drives it and the preview " +
					"stays still. This is an internal fault. Please report code FCR-0001 to the developer for investigation.",
					null);
				best = null;
			}


			FaceCueBrain drivenBrain = (best as IRigWriteBrainOwner)?.RigBrain;
			RigRestSnapshot.Capture(drivenBrain);

			_claimedBrains.Clear();
			foreach (var kv in _claims)
				if (kv.Key is IRigWriteBrainOwner named && (kv.Value > RigClaim.Inactive || named.RigSessionOpen)
				    && named.RigBrain != null && !_claimedBrains.Contains(named.RigBrain))
					_claimedBrains.Add(named.RigBrain);

			if (ReferenceEquals(best, _current))
			{

				ReleaseOrWait(standAside);
				return;
			}



			var previous = _current;
			_current = best;
			try
			{
				previous?.OnEvicted();
				ReleaseOrWait(standAside);
			}
			finally
			{
				OwnerChanged?.Invoke();
			}
		}



		private static void ReleaseOrWait(bool standAside)
		{
			if (!standAside)
			{
				RigRestSnapshot.ReleaseAllExcept(_claimedBrains);
				return;
			}
#if UNITY_EDITOR
			if (_releaseWaiting || !RigRestSnapshot.AnyHeld) return;
			_releaseWaiting = true;
			UnityEditor.EditorApplication.update += ReleaseOnceAnimationModeEnds;
#endif
		}

#if UNITY_EDITOR
		private static void ReleaseOnceAnimationModeEnds()
		{
			if (PreviewsStandAside) return;
			UnityEditor.EditorApplication.update -= ReleaseOnceAnimationModeEnds;
			_releaseWaiting = false;


			try
			{
				Recompute();
			}
			catch (System.Exception e)
			{
				Debug.LogException(e);
			}
			finally
			{

				OwnerChanged?.Invoke();
			}
		}
#endif
	}






	internal interface IRigWriteOwner
	{

		string OwnerName { get; }





		int Priority { get; }







		void OnEvicted();
	}










	internal interface IRigWriteBrainOwner
	{

		FaceCueBrain RigBrain { get; }









		bool RigSessionOpen { get; }
	}

#if UNITY_EDITOR









	internal interface IRigWriteHoldsOverrideCleanup
	{

		bool HoldsOverrideCleanup { get; }
	}
#endif
}
