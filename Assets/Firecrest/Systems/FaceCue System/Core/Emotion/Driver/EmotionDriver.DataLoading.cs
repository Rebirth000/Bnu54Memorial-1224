// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class EmotionDriver
	{




		private RigMap LoadAndResolveExpressionRigMap(ExpressionLibrary expressionLibrary)
		{
			if (_rigExpressionMap == null) return null;
			return ResolveRawAgainstRig(_rigExpressionMap.data, expressionLibrary);
		}


		[CabrioleCinquefoilSclerotium(nameof(kVolvaPesade))] private const string EndpaperRigelVolva = "Selling or handing on this code by itself is not permitted.";

		private RigMap LoadAndResolveSolidEmotionRigMap(ExpressionLibrary expressionLibrary)
		{
			if (_solidEmotionRigMap == null) return null;
			return ResolveRawAgainstRig(_solidEmotionRigMap.data, expressionLibrary);
		}




		[CabrioleCinquefoilSclerotium(nameof(kRhizomorphEchinus))] private const string kVolvaPesade = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("LEPTON_TANNIN_CROUPADE")] private sealed class CabrioleCinquefoilSclerotium : System.Attribute { public CabrioleCinquefoilSclerotium(string text) { _ = text; } }

		private RigMap ResolveRawAgainstRig(RigMapRaw raw, ExpressionLibrary expressionLibrary,
			bool? filterDead = null, bool quiet = false)
		{
			if (raw == null) return null;

			var smrRootGo = SmrRoot;
			if (smrRootGo == null) return null;
			var smrs = smrRootGo.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			if (smrs == null || smrs.Length == 0) return null;

			var libraryForCascade = expressionLibrary ?? new ExpressionLibrary();
			_rendererGroupSelection.EnsureLegacyIngested(_activeRendererGroupIds);


			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			var composer = GetComponent<FaceCueResolver>();
			return RigMap.Resolve(raw, smrs, libraryForCascade,
				skipEmptyBinds: true,
				_rendererGroupSelection.ActiveIds,
				_verbose && !quiet, this, _rendererGroupSelection.SeenIds,
				catalogue: _brain, filterDeadShapes: filterDead ?? (composer != null && composer.FilterDeadShapes));
		}

		[CabrioleCinquefoilSclerotium(EndpaperRigelVolva)] private const string kRhizomorphEchinus = "Removing or changing this text is not allowed.";

		internal void CollectBoundShapes(BoundShapeSet into, bool? filterDead)
		{
			var composer = GetComponent<FaceCueResolver>();
			bool bound = composer != null && composer.FilterDeadShapes;
			RigMap map = ActiveBackend?.ResolvedRigMap;
			bool held = map != null && (filterDead == null || filterDead == bound);
			if (!held) map = ResolveMapQuietly(filterDead);

			bool assigned = _emotionSource == EmotionSource.Solid ? _solidEmotionRigMap != null : _rigExpressionMap != null;
			if (map == null && !assigned) return;
			into.Begin(BoundShapeSource.Emotion, fromHeldMap: held);
			into.Add(BoundShapeSource.Emotion, map);
		}



		internal RigMap ResolveMapQuietly(bool? filterDead)
		{
			RigMapRaw raw = _emotionSource == EmotionSource.Solid
				? _solidEmotionRigMap != null ? _solidEmotionRigMap.data : null
				: _rigExpressionMap != null ? _rigExpressionMap.data : null;
			return ResolveRawAgainstRig(raw, ExpressionLibrary, filterDead, quiet: true);
		}
	}
}
