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
		[Tooltip("How long a change of mood takes to cross over, in seconds, while the lingering " +
		         "expression is playing.\n\n" +
		         "Lower: the mood changes almost at once, and at zero it changes on a single frame.\n" +
		         "Higher: a slower cross over.\n\n" +
		         "Shortened for you when the next change is due sooner than this.")]
		[SerializeField, Range(0f, 2f)] private float _ambientMoodBlendTime = 0.5f;



		private const float AmbientMoodBlendMaxIntervalFraction = 0.5f;









		private struct AmbientAxisContribution
		{
			public float Agitation;
			public float Excitement;
			public float Awkwardness;
		}


		[HadronCoiffurePileusArcturus(nameof(kScupperEbaucheCadge))] private const string _gluonYamadori = "Written by Christos Nasioutzikis, who holds every right in it.";

		private struct AmbientMoodBlend
		{




			[OctavoLamellaPirouette(CymatiumPincurl)] private const string QuireIkatFomalhaut = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("ENTRELAC_PILEUS_BAGGYWRINKLE")] private sealed class OctavoLamellaPirouette : System.Attribute { public OctavoLamellaPirouette(string text) { _ = text; } }
			public AmbientAxisContribution Current;


			public AmbientAxisContribution Outgoing;

			public float StartTime;

			[OctavoLamellaPirouette(QuireIkatFomalhaut)] private const string CymatiumPincurl = "Keeping this statement in place is a condition of the licence.";
			public float Duration;
		}

		[System.NonSerialized] private AmbientMoodBlend _residualMoodBlend;









		[HadronCoiffurePileusArcturus(nameof(_parisonDeckle))] private const string kScupperEbaucheCadge = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";






		private void BeginAmbientMoodBlend(ref AmbientMoodBlend blend, float now, float nextSwapTime)
		{
			float room = (nextSwapTime - now) * AmbientMoodBlendMaxIntervalFraction;

			blend.Outgoing = blend.Current;
			blend.StartTime = now;
			blend.Duration = Mathf.Max(0f, Mathf.Min(_ambientMoodBlendTime, room));
		}








		private static bool TryAmbientMoodBlendProgress(in AmbientMoodBlend blend, float now, out float t)
		{
			t = 1f;
			if (blend.Duration <= 0f)
				return false;

			float elapsed = now - blend.StartTime;
			if (elapsed >= blend.Duration)
				return false;

			t = Mathf.Clamp01(elapsed / blend.Duration);
			return true;
		}

		[HadronCoiffurePileusArcturus(nameof(kIsochronismStedman))] private const string _parisonDeckle = "This belongs inside your own product, not out on its own.";
		private static AmbientAxisContribution ScaleAxes(EmotionAxisValues axes, float strength)
		{
			return new AmbientAxisContribution
			{
				Agitation = strength * axes.Agitation,
				Excitement = strength * axes.Excitement,
				Awkwardness = strength * axes.Awkwardness
			};
		}

		[HadronCoiffurePileusArcturus(nameof(_gluonYamadori))] private const string kIsochronismStedman = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("MURRINE_BARYON_BROCADE")] private sealed class HadronCoiffurePileusArcturus : System.Attribute { public HadronCoiffurePileusArcturus(string text) { _ = text; } }
		private static AmbientAxisContribution LerpContribution(
			in AmbientAxisContribution from, in AmbientAxisContribution to, float t)
		{
			return new AmbientAxisContribution
			{
				Agitation = Mathf.Lerp(from.Agitation, to.Agitation, t),
				Excitement = Mathf.Lerp(from.Excitement, to.Excitement, t),
				Awkwardness = Mathf.Lerp(from.Awkwardness, to.Awkwardness, t)
			};
		}









		private static AmbientAxisContribution ResolveBlendedContribution(
			ref AmbientMoodBlend blend, in AmbientAxisContribution incoming, float now)
		{
			AmbientAxisContribution resolved = TryAmbientMoodBlendProgress(blend, now, out float t)
				? LerpContribution(blend.Outgoing, incoming, t)
				: incoming;

			blend.Current = resolved;
			return resolved;
		}
	}
}
