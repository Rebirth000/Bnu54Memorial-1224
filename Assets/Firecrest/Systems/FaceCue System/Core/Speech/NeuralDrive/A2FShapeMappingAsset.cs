// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


// <neural-create-menu-start>
// <neural-create-menu-end>
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	/// <summary>
	/// Part of an experimental speech mode that is not supported, and is hidden in the inspector.
	/// </summary>
	public sealed class A2FShapeMappingAsset : ScriptableObject
	{

		[SerializeField] internal A2FShapeMappingRaw data = new A2FShapeMappingRaw();

#if UNITY_EDITOR && NEURAL_CREATE_MENU_VISIBLE



		private const string CreateMenuPath = "Assets/Create/FaceCue/A2F Shape Mapping";

		[UnityEditor.MenuItem(CreateMenuPath, priority = 400)]
		private static void CreateAsset() =>
			UnityEditor.ProjectWindowUtil.CreateAsset(
				CreateInstance<A2FShapeMappingAsset>(), "facecue_a2f_mapping.asset");
#endif
	}
}
