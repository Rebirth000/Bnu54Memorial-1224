// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueThemer
	{
		public Color FaceCueVisemeIconTint         => FcTheme.VisemeIconTint;
		public int   FaceCueVisemeIconBlendMode    => FcTheme.VisemeIconBlendMode;
		public int   FaceCueVisemeIconCornerRadius => FcTheme.VisemeIconCornerRadius;
	}
}
#endif
