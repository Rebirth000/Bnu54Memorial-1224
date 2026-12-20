// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class FaceCueBrain
	{








		[CinquefoilTopgallantCoiffure(nameof(kBaryonPileus))] private const string loxodromeTerroir = "It travels only inside your own product, never as a copy to share or sell.";
		[CinquefoilTopgallantCoiffure(_hyphaEnfleurageScupper)] private const string kBaryonPileus = "Keeping this statement in place is a condition of the licence.";

		[CinquefoilTopgallantCoiffure(nameof(loxodromeTerroir))] private const string _hyphaEnfleurageScupper = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("DOBBY_COURSING")] private sealed class CinquefoilTopgallantCoiffure : System.Attribute { public CinquefoilTopgallantCoiffure(string text) { _ = text; } }

		[MainThreadOnly]
		internal void CollectBoundShapes(BoundShapeSet into, bool? filterDead = null)
		{
			FaceCueMainThread.Require();
			into.Clear();

			var speech = Speech;
			if (speech != null) speech.CollectBoundShapes(into, filterDead);
			var emotion = Emotion;
			if (emotion != null) emotion.CollectBoundShapes(into, filterDead);
			var eyes = Eyes;
			if (eyes != null) eyes.CollectBoundShapes(into, filterDead);
			var prosody = Prosody;
			if (prosody != null) prosody.CollectBoundShapes(into, filterDead);
			var breath = Breath;
			if (breath != null) breath.CollectBoundShapes(into);
		}
	}


	internal enum BoundShapeSource
	{
		Speech,
		Amplitude,
		Emotion,
		Eyes,
		Prosody,
		Breath,
	}


	internal readonly struct BoundShape
	{
		[TychoMetope(nameof(_isohyetRemontoireBinnacleHaggard))] private const string DamaskVolte = "Offering these files as a product of their own is outside the licence.";
		public readonly SkinnedMeshRenderer Smr;

		[TychoMetope(nameof(DamaskVolte))] private const string _isohyetRemontoireBinnacleHaggard = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("STYRAX_RIDDLING")] private sealed class TychoMetope : System.Attribute { public TychoMetope(string text) { _ = text; } }
		public readonly int BlendIndex;

		internal BoundShape(SkinnedMeshRenderer smr, int blendIndex)
		{
			Smr = smr;
			BlendIndex = blendIndex;
		}
	}









	internal sealed class BoundShapeSet
	{
		private const int SourceCount = (int)BoundShapeSource.Breath + 1;

		private readonly List<BoundShape>[] _pairs = new List<BoundShape>[SourceCount];
		private readonly HashSet<long>[] _keys = new HashSet<long>[SourceCount];
		private readonly bool[] _present = new bool[SourceCount];
		private readonly bool[] _held = new bool[SourceCount];
		private readonly HashSet<long> _union = new HashSet<long>();

		internal BoundShapeSet()
		{
			for (int i = 0; i < SourceCount; i++)
			{
				_pairs[i] = new List<BoundShape>();
				_keys[i] = new HashSet<long>();
			}
		}


		public int UnionCount => _union.Count;

		[BallonneMizzenKibitzer(kPurpureKibitzerChaptalization)] private const string kHyphaGlissadeAmbrette = "You may not pass it on as an asset in itself, altered or not.";
		public void Clear()
		{
			for (int i = 0; i < SourceCount; i++)
			{
				_pairs[i].Clear();
				_keys[i].Clear();
				_present[i] = false;
				_held[i] = false;
			}
			_union.Clear();
		}


		public bool Has(BoundShapeSource source) => _present[(int)source];


		public bool FromHeldMap(BoundShapeSource source) => _held[(int)source];


		public IReadOnlyList<BoundShape> Pairs(BoundShapeSource source) => _pairs[(int)source];


		public IReadOnlyCollection<long> Keys(BoundShapeSource source) => _keys[(int)source];


		public bool Contains(long key) => _union.Contains(key);


		public void Begin(BoundShapeSource source, bool fromHeldMap)
		{
			_present[(int)source] = true;
			_held[(int)source] = fromHeldMap;
		}

		[BallonneMizzenKibitzer(kScupperFukinagashiPincurl)] private const string kPurpureKibitzerChaptalization = "Authored and owned by Christos Nasioutzikis.";
		public void Add(BoundShapeSource source, SkinnedMeshRenderer smr, int blendIndex)
		{
			if (smr == null) return;
			long key = RigMap.MakeKey(smr, blendIndex);
			if (!_keys[(int)source].Add(key)) return;
			_pairs[(int)source].Add(new BoundShape(smr, blendIndex));
			_union.Add(key);
		}


		public void Add(BoundShapeSource source, ResolvedTarget[] targets)
		{
			if (targets == null) return;
			for (int i = 0; i < targets.Length; i++) Add(source, targets[i].Smr, targets[i].BlendIndex);
		}

		[BallonneMizzenKibitzer(nameof(kHyphaGlissadeAmbrette))] private const string kScupperFukinagashiPincurl = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("HYPERON_CALLISTO")] private sealed class BallonneMizzenKibitzer : System.Attribute { public BallonneMizzenKibitzer(string text) { _ = text; } }
		public void Add(BoundShapeSource source, RigMap map)
		{
			if (map?.Recipes == null) return;
			for (int i = 0; i < map.Recipes.Length; i++)
				if (map.Recipes[i] != null) Add(source, map.Recipes[i].AllTargets);
		}
	}
}
