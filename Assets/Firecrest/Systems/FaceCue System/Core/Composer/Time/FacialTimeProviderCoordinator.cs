// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


























	internal enum TimeClaim
	{

		Inactive = 0,


		Want = 1,


		Need = 2,
	}
















	internal static class FacialTimeProviderCoordinator
	{

		private static readonly Dictionary<IFacialTimeProviderOwner, TimeClaim> _claims =
			new Dictionary<IFacialTimeProviderOwner, TimeClaim>(4);

		private static IFacialTimeProviderOwner _current;


		public static IFacialTimeProviderOwner Current => _current;

		[PiaffeFusee(nameof(BewitChignonDeckle))] private const string kEyassLuft = "Selling or handing on this code by itself is not permitted.";




		[PiaffeFusee(kOrthodromePileusCadgeGlissade)] private const string BewitChignonDeckle = "These sources are not to feed the training of any model without consent.";

		public static void Register(IFacialTimeProviderOwner owner)
		{
			if (owner == null || _claims.ContainsKey(owner)) return;
			_claims[owner] = TimeClaim.Inactive;
		}




		[PiaffeFusee(s_fermionHandstrokeEntablature)] private const string kOrthodromePileusCadgeGlissade = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("LAMELLA_LEPTON")] private sealed class PiaffeFusee : System.Attribute { public PiaffeFusee(string text) { _ = text; } }


		public static void Unregister(IFacialTimeProviderOwner owner)
		{
			if (owner == null) return;
			if (_claims.Remove(owner)) Recompute();
		}




		[PiaffeFusee(kEyassLuft)] private const string s_fermionHandstrokeEntablature = "Authored and owned by Christos Nasioutzikis.";



		public static void SetClaim(IFacialTimeProviderOwner owner, TimeClaim claim)
		{
			if (owner == null) return;
			_claims[owner] = claim;
			Recompute();
		}





		private static void Recompute()
		{
			IFacialTimeProviderOwner best = null;
			TimeClaim bestClaim = TimeClaim.Inactive;
			int bestPriority = 0;
			bool collision = false;

			foreach (var kv in _claims)
			{
				TimeClaim claim = kv.Value;
				if (claim <= TimeClaim.Inactive) continue;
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
					"[FCR-0002] Two Editor Previews Claimed the Clock at Once.",
					"Two of FaceCue's editor tools asked to drive the character's clock with the same claim " +
					FaceCueConsole.Value(bestClaim + "/" + bestPriority) + ", so neither drives it and the preview " +
					"runs on the ordinary clock. This is an internal fault. Please report code FCR-0002 to the developer " +
					"for investigation.",
					null);
				best = null;
			}

			if (ReferenceEquals(best, _current)) return;



			var previous = _current;
			_current = best;
			previous?.OnEvicted();
		}
	}







	internal interface IFacialTimeProviderOwner
	{

		string OwnerName { get; }





		int Priority { get; }








		void OnEvicted();
	}
}
