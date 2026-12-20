// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR && FACECUE_NANINOVEL
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
	[CustomEditor(typeof(FaceCueNaninovelBridge))]
	[CanEditMultipleObjects]
	internal sealed class FaceCueNaninovelBridgeEditor : FaceCueDialogueToolBridgeEditor
	{
		protected override string Subtitle => "Tells FaceCue what Naninovel knows about this character's conversations";
	}
}
#endif
