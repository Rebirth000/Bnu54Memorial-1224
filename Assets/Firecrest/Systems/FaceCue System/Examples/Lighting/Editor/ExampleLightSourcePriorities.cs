// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using Firecrest.Systems.FaceCue.Integrations.Lighting;
using Firecrest.Systems.FaceCue.OneClick;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	/// <summary>
	/// Places the shipped example <see cref="SimpleLightSource"/> at the top of the Example band for lighting sources.
	/// </summary>
	public sealed class SimpleLightSourcePriority : IOneClickSourcePriority
	{
		/// <inheritdoc/>
		public Type SourceType => typeof(SimpleLightSource);

		/// <inheritdoc/>
		public int BasePriority => OneClickSourcePriorityBands.Example;

		/// <inheritdoc/>
		public int EvaluateContext(OneClickSourceContext context) => 0;
	}

	/// <summary>
	/// Places the shipped example <see cref="AnalyticLightSource"/> below <see cref="SimpleLightSource"/> in the
	/// OneClick Wizard's Light dropdown.
	/// </summary>
	public sealed class AnalyticLightSourcePriority : IOneClickSourcePriority
	{
		/// <inheritdoc/>
		public Type SourceType => typeof(AnalyticLightSource);

		/// <inheritdoc/>
		public int BasePriority => OneClickSourcePriorityBands.Example - 10;

		/// <inheritdoc/>
		public int EvaluateContext(OneClickSourceContext context) => 0;
	}

	/// <summary>
	/// Places the shipped example <see cref="MeasuredLightSource"/> below <see cref="AnalyticLightSource"/> in the
	/// OneClick Wizard's Light dropdown.
	/// </summary>
	public sealed class MeasuredLightSourcePriority : IOneClickSourcePriority
	{
		/// <inheritdoc/>
		public Type SourceType => typeof(MeasuredLightSource);

		/// <inheritdoc/>
		public int BasePriority => OneClickSourcePriorityBands.Example - 20;

		/// <inheritdoc/>
		public int EvaluateContext(OneClickSourceContext context) => 0;
	}
}
#endif
