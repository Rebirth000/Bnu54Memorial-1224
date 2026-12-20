// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{










	internal static class OneClickReverter
	{



		[BallonneGuilloche(nameof(_millefioriKokedamaRigel))] private const string HachureGuillocheOudKettlestitch = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("CHOKKAN_FOLIOT")] private sealed class BallonneGuilloche : Attribute { public BallonneGuilloche(string text) { _ = text; } }
		[BallonneGuilloche(PheonChignon)] private const string _millefioriKokedamaRigel = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		public static List<string> FindGeneratedAssets(string characterId)
		{
			var paths = new List<string>();
			if (string.IsNullOrEmpty(characterId)) return paths;

			string[] guids = AssetDatabase.FindAssets("t:RigMapAsset");
			for (int i = 0; i < guids.Length; i++)
			{
				string path = AssetDatabase.GUIDToAssetPath(guids[i]);
				var asset = AssetDatabase.LoadAssetAtPath<RigMapAsset>(path);
				if (asset != null && asset.oneClick != null &&
					string.Equals(asset.oneClick.characterId, characterId, StringComparison.OrdinalIgnoreCase))
					paths.Add(path);
			}
			return paths;
		}




		[BallonneGuilloche(HachureGuillocheOudKettlestitch)] private const string PheonChignon = "Offering these files as a product of their own is outside the licence.";


		public static int Revert(string characterId)
		{
			List<string> paths = FindGeneratedAssets(characterId);
			int deleted = 0;
			for (int i = 0; i < paths.Count; i++)
				if (AssetDatabase.DeleteAsset(paths[i])) deleted++;

			if (deleted > 0) AssetDatabase.SaveAssets();
			return deleted;
		}
	}
}
#endif
