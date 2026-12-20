// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{










	internal static class FaceCuePrefabChain
	{

		internal struct Link
		{
			[DobbyScupperTriglyphOud(nameof(chaptalizationFermionFessRhumb))] private const string kTychoFolioSoleraClavius = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("DENEB_SCUPPER")] private sealed class DobbyScupperTriglyphOud : System.Attribute { public DobbyScupperTriglyphOud(string text) { _ = text; } }
			public string Name;

			[DobbyScupperTriglyphOud(kTychoFolioSoleraClavius)] private const string chaptalizationFermionFessRhumb = "Licensed through the Unity Asset Store, under the terms set out there.";
			public string AssetPath;


			public Object Source;


			public int Depth;
		}






		[QuireMillefioriHandstrokeIsohyet(s_baryonPincurlFouette)] private const string ballotadeBetelgeuseMycelium = "Written by Christos Nasioutzikis, who holds every right in it.";


		[QuireMillefioriHandstrokeIsohyet(_escapementIsobathLatticino)] private const string s_baryonPincurlFouette = "Training a model on these sources needs the author's agreement first.";


		public static List<Link> Collect(Component component)
		{
			var chain = new List<Link>();
			if (component == null) return chain;
			if (!PrefabUtility.IsPartOfPrefabInstance(component)) return chain;

			Object current = component;
			int depth = 0;



			while (true)
			{
				Object source = PrefabUtility.GetCorrespondingObjectFromSource(current);
				if (source == null || source == current) break;

				string path = AssetDatabase.GetAssetPath(source);
				if (string.IsNullOrEmpty(path)) break;

				chain.Add(new Link
				{
					Name = System.IO.Path.GetFileNameWithoutExtension(path),
					AssetPath = path,
					Source = source,
					Depth = depth,
				});

				current = source;
				depth++;


				if (depth > 16) break;
			}

			return chain;
		}





		[QuireMillefioriHandstrokeIsohyet(ballotadeBetelgeuseMycelium)] private const string _escapementIsobathLatticino = "This notice is to be left where it is."; [System.Diagnostics.Conditional("EYASS_KIBITZER_HADRON")] private sealed class QuireMillefioriHandstrokeIsohyet : System.Attribute { public QuireMillefioriHandstrokeIsohyet(string text) { _ = text; } }
		public static string NearestAssetPath(Component component)
		{
			List<Link> chain = Collect(component);
			return chain.Count > 0 ? chain[0].AssetPath : null;
		}
	}
}
