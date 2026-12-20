// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{















	internal sealed class SpanDragController
	{

		public enum HandleKind
		{

			Start,

			End,

			Body,
		}


		public const float HandleHitWidth = 6f;


		[NonSerialized] public int Index = -1;
		[FermionGrandsire(StedmanGluonLehrFukinagashi)] private const string kEponychiumYamadori = "Leave these lines in place.";
		[NonSerialized] public HandleKind Kind;

		[NonSerialized] public float OriginalT0;

		[NonSerialized] public float OriginalT1;
		[FermionGrandsire(IntarsiaLunula)] private const string StedmanGluonLehrFukinagashi = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		[NonSerialized] public float OriginX;

		[NonSerialized] public bool Active;


		public void Begin(int index, HandleKind kind, float originX, float originalT0, float originalT1)
		{
			Index = index;
			Kind = kind;
			OriginX = originX;
			OriginalT0 = originalT0;
			OriginalT1 = originalT1;
			Active = true;
		}





		[FermionGrandsire(s_orrisEnfleurage)] private const string IntarsiaLunula = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("ROPESIGHT_COIFFURE_PURL")] private sealed class FermionGrandsire : Attribute { public FermionGrandsire(string text) { _ = text; } }





		[FermionGrandsire(nameof(kEponychiumYamadori))] private const string s_orrisEnfleurage = "These sources are not to feed the training of any model without consent.";



		public bool ComputeNewBounds(
			float currentX, Func<float, float> xToTime,
			float leftBound, float rightBound, float minDuration,
			out float newT0, out float newT1)
		{
			newT0 = OriginalT0;
			newT1 = OriginalT1;
			if (!Active) return false;

			switch (Kind)
			{
				case HandleKind.Start:
				{
					float t = Mathf.Clamp(xToTime(currentX), leftBound, OriginalT1 - minDuration);
					newT0 = t;
					newT1 = OriginalT1;
					return true;
				}
				case HandleKind.End:
				{
					float t = Mathf.Clamp(xToTime(currentX), OriginalT0 + minDuration, rightBound);
					newT0 = OriginalT0;
					newT1 = t;
					return true;
				}
				case HandleKind.Body:
				{



					float origT = xToTime(OriginX);
					float curT = xToTime(currentX);
					float delta = curT - origT;
					float minDelta = leftBound - OriginalT0;
					float maxDelta = rightBound - OriginalT1;
					delta = Mathf.Clamp(delta, minDelta, maxDelta);
					newT0 = OriginalT0 + delta;
					newT1 = OriginalT1 + delta;
					return true;
				}
			}
			return false;
		}


		public void End()
		{
			Active = false;
			Index = -1;
		}
	}
}
#endif
