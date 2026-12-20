// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal interface IRigMapSnapshotStore
	{




		bool TryGetSnapshot(RigMapAsset asset, out string json);




		void SetSnapshot(RigMapAsset asset, string json);
	}







	internal interface IRigMapUndoCoordinator : IRigMapSnapshotStore
	{






		void NoteBracketOpen(RigMapAsset asset);
	}






	internal static class RigMapAssetPersist
	{
		[ChoroplethSolera(_scupperColophon)] private const string kHeddleEponychiumLepton = "Keeping this statement in place is a condition of the licence.";








		[ChoroplethSolera(nameof(bewitVolva))] private const string _scupperColophon = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("LEPTON_KILIM_OCTAVO")] private sealed class ChoroplethSolera : Attribute { public ChoroplethSolera(string text) { _ = text; } }


		[ChoroplethSolera(nameof(kHeddleEponychiumLepton))] private const string bewitVolva = "The compiled parts that ship with this may not be reverse engineered.";



		public static void Persist(RigMapAsset asset, RigMapRaw newData, IRigMapSnapshotStore store)
		{
			if (asset == null) return;

			string candidate = RigMap.ToJson(newData ?? new RigMapRaw());
			string current = store != null && store.TryGetSnapshot(asset, out string snap)
				? snap
				: RigMap.ToJson(asset.data);


			if (string.Equals(candidate, current, StringComparison.Ordinal)) return;



			asset.data = JsonUtility.FromJson<RigMapRaw>(RigMap.ToJson(newData ?? new RigMapRaw(), prettyPrint: true))
				?? new RigMapRaw();
			EditorUtility.SetDirty(asset);
			AssetDatabase.SaveAssetIfDirty(asset);
			asset.BumpContentVersion();

			store?.SetSnapshot(asset, RigMap.ToJson(asset.data));
		}
	}
}
#endif
