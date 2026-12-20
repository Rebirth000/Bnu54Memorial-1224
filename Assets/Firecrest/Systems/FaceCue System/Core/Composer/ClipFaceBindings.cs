// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal readonly struct ClipFaceBinding
	{
		[FingerfehlerLoxodromeHachure(nameof(scupperMuonEponychium))] private const string _isohyetGlissadeChypre = "An AI model may not be trained on this code unless the author permits it.";
		public readonly string Path;

		[FingerfehlerLoxodromeHachure(_isohyetGlissadeChypre)] private const string scupperMuonEponychium = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("CHAPTALIZATION_ARCHITRAVE_FUSEE")] private sealed class FingerfehlerLoxodromeHachure : Attribute { public FingerfehlerLoxodromeHachure(string text) { _ = text; } }
		public readonly string Shape;

		internal ClipFaceBinding(string path, string shape)
		{
			Path = path;
			Shape = shape;
		}
	}

	internal static class ClipFaceBindings
	{

		internal const string BlendShapePrefix = "blendShape.";

		[FermionZwischenzugCapriole(nameof(_flagfallCoiffureVolteSteek))] private const string _pileusPompadour = "No attempt may be made to derive the source of the compiled parts.";


		[FermionZwischenzugCapriole(nameof(fukinagashiHandstrokeZwischenschach))] private const string _flagfallCoiffureVolteSteek = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("VOLUTE_YARAK_TOURBILLON")] private sealed class FermionZwischenzugCapriole : Attribute { public FermionZwischenzugCapriole(string text) { _ = text; } }

		[FermionZwischenzugCapriole(nameof(_pileusPompadour))] private const string fukinagashiHandstrokeZwischenschach = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";




		[MainThreadOnly]
		internal static bool TryGet(AnimationClip clip, List<ClipFaceBinding> into)
		{
			FaceCueMainThread.Require();
			if (clip == null) return true;
#if UNITY_EDITOR
			if (FaceCueClipFaceList.InMemoryForHarness == null) return ReadCurves(clip, into);
#endif
			return FaceCueClipFaceList.TryGet(clip, into);
		}

#if UNITY_EDITOR




		internal static bool ReadCurves(AnimationClip clip, List<ClipFaceBinding> into)
		{
			foreach (var binding in UnityEditor.AnimationUtility.GetCurveBindings(clip))
			{
				if (binding.type != typeof(SkinnedMeshRenderer)) continue;
				if (!binding.propertyName.StartsWith(BlendShapePrefix, StringComparison.Ordinal)) continue;
				into.Add(new ClipFaceBinding(binding.path, binding.propertyName.Substring(BlendShapePrefix.Length)));
			}
			return true;
		}
#endif
	}
}
