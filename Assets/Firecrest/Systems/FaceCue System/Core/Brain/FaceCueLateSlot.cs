// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	[DefaultExecutionOrder(32000)]
	[AddComponentMenu("")]
	internal sealed class FaceCueLateSlot : MonoBehaviour
	{
		private static FaceCueLateSlot s_instance;

		internal static bool Present => s_instance != null;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_instance = null;
		}

		internal static void Ensure()
		{
			if (s_instance != null) return;
			var host = new GameObject("FaceCue Late Slot") { hideFlags = HideFlags.HideAndDontSave };
			DontDestroyOnLoad(host);
			s_instance = host.AddComponent<FaceCueLateSlot>();
		}

		internal static void Release()
		{
			if (s_instance == null) return;
			GameObject host = s_instance.gameObject;
			s_instance = null;
			Destroy(host);
		}

		private void LateUpdate()
		{
			FaceCueJobCoordinator.ApplyGroup(FacialApplyPoint.LateSlot);
			FaceCueJobCoordinator.SampleLookTargets(FacialApplyPoint.LateSlot);
		}

		private void OnDestroy()
		{
			if (s_instance == this) s_instance = null;
		}
	}
}
