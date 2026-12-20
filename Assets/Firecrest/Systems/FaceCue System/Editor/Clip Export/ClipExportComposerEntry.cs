// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if UNITY_EDITOR
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{
	[InitializeOnLoad]
	internal static class ClipExportComposerEntry
	{
		internal static readonly FaceCueClipComposerExports.Entry Entry = new FaceCueClipComposerExports.Entry(
			"Export Animations…",
			"Opens the Animation Clip Export with this clip and character.",
			10,
			ctx => ctx.Brain != null && ctx.PhonemeCues != null,
			ctx => FaceCueClipExportWindow.OpenFromComposer(ctx.Brain, ctx.AudioClip, ctx.PhonemeCues));

		static ClipExportComposerEntry()
		{
			FaceCueClipComposerExports.Register(Entry);
		}
	}
}
#endif
