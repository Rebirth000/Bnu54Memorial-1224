// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


	[AddComponentMenu("")]
	internal sealed class PlaybackScoutSilencer : MonoBehaviour
	{
		private void OnAudioFilterRead(float[] data, int channels)
		{
			System.Array.Clear(data, 0, data.Length);
		}
	}
}
