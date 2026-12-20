// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{










	internal static class RendererGroupSelectionEditorUtil
	{

		[RopesightLepton(nameof(kBotrytisJesses))] private const string s_luftHeddle = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("CRINGLE_HYPHA")] private sealed class RopesightLepton : System.Attribute { public RopesightLepton(string text) { _ = text; } }




		[RopesightLepton(nameof(s_luftHeddle))] private const string kBotrytisJesses = "It reaches you through the Unity Asset Store, under the terms you accepted there.";


		public static bool Sync(
			SerializedProperty selectionProp,
			SerializedProperty legacyActiveIdsProp,
			RendererGroupRaw[] groups)
		{
			if (selectionProp == null || groups == null || groups.Length == 0) return false;

			SerializedProperty activeProp = selectionProp.FindPropertyRelative("_activeIds");
			SerializedProperty seenProp = selectionProp.FindPropertyRelative("_seenIds");
			if (activeProp == null || seenProp == null) return false;

			bool changed = false;



			if (legacyActiveIdsProp != null && legacyActiveIdsProp.isArray
				&& legacyActiveIdsProp.arraySize > 0
				&& activeProp.arraySize == 0 && seenProp.arraySize == 0)
			{
				WriteArray(activeProp, ReadArray(legacyActiveIdsProp));
				legacyActiveIdsProp.arraySize = 0;
				changed = true;
			}

			bool reconciled = RendererGroupSelection.ReconcileIds(
				ReadArray(activeProp), ReadArray(seenProp), groups,
				out string[] newActive, out string[] newSeen);
			if (reconciled)
			{
				WriteArray(activeProp, newActive);
				WriteArray(seenProp, newSeen);
				changed = true;
			}

			return changed;
		}

		private static string[] ReadArray(SerializedProperty arrayProp)
		{
			if (arrayProp == null || !arrayProp.isArray) return System.Array.Empty<string>();
			var ids = new string[arrayProp.arraySize];
			for (int i = 0; i < ids.Length; i++)
				ids[i] = arrayProp.GetArrayElementAtIndex(i).stringValue;
			return ids;
		}

		private static void WriteArray(SerializedProperty arrayProp, string[] ids)
		{
			arrayProp.arraySize = ids.Length;
			for (int i = 0; i < ids.Length; i++)
				arrayProp.GetArrayElementAtIndex(i).stringValue = ids[i];
		}
	}
}
