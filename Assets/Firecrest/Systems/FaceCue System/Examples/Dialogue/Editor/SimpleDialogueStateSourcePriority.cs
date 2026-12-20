// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using Firecrest.Systems.FaceCue.Integrations.Dialogue;
using Firecrest.Systems.FaceCue.OneClick;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// Places the shipped example <see cref="SimpleDialogueStateSource"/> in the Example priority band so
	/// custom sources and third-party dialogue integrations rank above it in the OneClick Wizard.
	/// </summary>
	public sealed class SimpleDialogueStateSourcePriority : IOneClickSourcePriority
	{
		/// <inheritdoc/>
		public Type SourceType => typeof(SimpleDialogueStateSource);

		/// <inheritdoc/>
		public int BasePriority => OneClickSourcePriorityBands.Example;

		/// <inheritdoc/>
		public int EvaluateContext(OneClickSourceContext context) => 0;
	}
}
#endif
