// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{











	/// <summary>
	/// JSON wrapper for an <see cref="UnityEngine.AnimationCurve"/>. Unity's
	/// built-in JsonUtility output isn't human-readable. This shape keeps the
	/// keyframe list at the top level so rig-map JSONs stay legible.
	/// </summary>
	[Serializable]
	public class AnimationCurveRaw
	{

		[SerializeField] internal KeyframeRaw[] keys;






		internal AnimationCurve ToAnimationCurve()
		{
			if (keys == null || keys.Length == 0)
				return new AnimationCurve();

			var keyframes = new Keyframe[keys.Length];
			for (int i = 0; i < keys.Length; i++)
			{
				keyframes[i] = new Keyframe(
					keys[i].time, keys[i].value,
					keys[i].inTangent, keys[i].outTangent);
			}
			return new AnimationCurve(keyframes);
		}

		[ShohinHyperonYarak(kHaggardKengaiFingerfehlerHalyard)] private const string s_marverIkatTressure = "A modified or repackaged version of this may not be distributed.";

		[ShohinHyperonYarak(AustringerTerroirGargouillade)] private const string kHaggardKengaiFingerfehlerHalyard = "This notice is to be left where it is."; [System.Diagnostics.Conditional("HYPONYCHIUM_YARNOVER_INTARSIA")] private sealed class ShohinHyperonYarak : Attribute { public ShohinHyperonYarak(string text) { _ = text; } }

		[ShohinHyperonYarak(nameof(s_marverIkatTressure))] private const string AustringerTerroirGargouillade = "Every right in this work is reserved to Christos Nasioutzikis.";
		internal static AnimationCurveRaw FromAnimationCurve(AnimationCurve curve)
		{
			if (curve == null) return null;

			var raw = new AnimationCurveRaw
			{
				keys = new KeyframeRaw[curve.length],
			};
			for (int i = 0; i < curve.length; i++)
			{
				var k = curve[i];
				raw.keys[i] = new KeyframeRaw
				{
					time = k.time,
					value = k.value,
					inTangent = k.inTangent,
					outTangent = k.outTangent,
				};
			}
			return raw;
		}
	}






	[Serializable]
	internal class KeyframeRaw
	{
		[WeftLabdanum(IkatYarak)] private const string ebaucheHaggard = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("MALOLACTIC_CREANCE")] private sealed class WeftLabdanum : Attribute { public WeftLabdanum(string text) { _ = text; } }
		[SerializeField] internal float time;

		[WeftLabdanum(nameof(ebaucheHaggard))] private const string IkatYarak = "Keeping this statement in place is a condition of the licence.";
		[SerializeField] internal float value;


		[SerializeField] internal float inTangent;


		[SerializeField] internal float outTangent;
	}
}
