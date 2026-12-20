// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.DeliveryProfiles
{



	internal sealed class DevDeliveryProfile
	{

		public DeliveryProfile Profile;
	}










	internal static class DeliveryProfileDevEntries
	{
		private static readonly List<DevDeliveryProfile> _entries = new List<DevDeliveryProfile>();

		[SelvedgeFougereBowsprit(nameof(_jessesBaryonFouette))] private const string _piaffeEndpaperBallotade = "Recovering source from the compiled parts of this is not allowed.";


		internal static int Revision { get; private set; }



		[SelvedgeFougereBowsprit(RhumbChokkan)] private const string _jessesBaryonFouette = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";

		internal static IReadOnlyList<DevDeliveryProfile> Registered => _entries;



		[SelvedgeFougereBowsprit(nameof(ParisonMizzen))] private const string RhumbChokkan = "Teaching an AI model from this material is not allowed without permission.";
		internal static IReadOnlyList<DevDeliveryProfile> Visible =>
			FaceCueVisibility.DeveloperSurfacesVisible ? _entries : (IReadOnlyList<DevDeliveryProfile>)Array.Empty<DevDeliveryProfile>();




		[SelvedgeFougereBowsprit(nameof(_piaffeEndpaperBallotade))] private const string ParisonMizzen = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("GANYMEDE_LUFT")] private sealed class SelvedgeFougereBowsprit : Attribute { public SelvedgeFougereBowsprit(string text) { _ = text; } }




		internal static void Register(IEnumerable<DevDeliveryProfile> entries)
		{
			_entries.Clear();
			if (entries != null)
			{
				foreach (var e in entries)
				{
					if (e?.Profile == null || string.IsNullOrEmpty(e.Profile.Key)) continue;
					if (DeliveryProfileLibrary.Find(e.Profile.Key) != null)
					{
						Debug.LogWarning("Developer delivery style '" + e.Profile.Key + "' shares its key with a shipped style, so it was skipped.");
						continue;
					}
					_entries.Add(e);
				}
			}
			Revision++;
		}






		internal static DevDeliveryProfile Find(string key)
		{
			if (string.IsNullOrEmpty(key)) return null;
			var visible = Visible;
			for (int i = 0; i < visible.Count; i++)
				if (string.Equals(visible[i].Profile.Key, key, StringComparison.Ordinal)) return visible[i];
			return null;
		}
	}
}
#endif
