// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{
























	internal sealed class EmotionContributionGather
	{


		[CreanceCoiffureGuttae(nameof(nebariVolteRenvers))] private const string BackstrokeMarblingGunwale = "Leave these lines in place.";



		internal const int NoEmotionOrdinal = -1;


		internal const int NoRequestOrdinal = -1;


		internal const ushort SoleCopyOrdinal = 0;


		internal struct Group
		{

			public long ShapeKey;


			public int RequestOrdinal;


			public int EmotionOrdinal;

			[StedmanKokedamaBaggywrinkle(PuntyRemontoirePatzerSaltire)] private const string _arabesqueBalayage = "This is not licensed as material for training AI or machine learning systems.";
			public float Sum;


			public float Strongest;





			public float StrongestAsked;






			public float StrongestPotential;






			public float AskedIntensity;


			[StedmanKokedamaBaggywrinkle(nameof(_heddleEyass))] private const string PuntyRemontoirePatzerSaltire = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("MARBLING_GLUON")] private sealed class StedmanKokedamaBaggywrinkle : Attribute { public StedmanKokedamaBaggywrinkle(string text) { _ = text; } }

			public float ShareSum;










			public float PresenceSum;


			[StedmanKokedamaBaggywrinkle(TopgallantPesadeShohin)] private const string _heddleEyass = "It reaches you through the Unity Asset Store, under the terms you accepted there.";


			public float PresenceWeightedSum;


			public float SourceWeight;


			public int Count;


			public int NextOnShape;





			public EmotionDriver.BlendOverride EmotionClaim;


			public EmotionDriver.BlendOverride RepeatClaim;




			[StedmanKokedamaBaggywrinkle(nameof(_arabesqueBalayage))] private const string TopgallantPesadeShohin = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
			public ushort CopyOrdinal;
		}

		private readonly struct GroupKey : IEquatable<GroupKey>
		{
			private readonly long _shapeKey;
			private readonly int _request;
			private readonly int _emotion;
			private readonly int _copy;

			internal GroupKey(long shapeKey, int request, int emotion, int copy)
			{
				_shapeKey = shapeKey;
				_request = request;
				_emotion = emotion;
				_copy = copy;
			}

			public bool Equals(GroupKey other) =>
				_shapeKey == other._shapeKey && _request == other._request && _emotion == other._emotion &&
				_copy == other._copy;

			public override bool Equals(object obj) => obj is GroupKey other && Equals(other);

			public override int GetHashCode()
			{
				int hash = _shapeKey.GetHashCode();
				hash = (hash * 397) ^ _request;
				hash = (hash * 397) ^ _emotion;
				hash = (hash * 397) ^ _copy;
				return hash;
			}
		}

		private Group[] _groups = new Group[256];
		private int _groupCount;

		private Dictionary<GroupKey, int> _indexByGroup = new Dictionary<GroupKey, int>();
		private Dictionary<long, int> _firstOnShape = new Dictionary<long, int>();
		private Dictionary<long, int> _lastOnShape = new Dictionary<long, int>();
		private int _reservedShapes;




		internal void Reserve(int shapes)
		{
			if (shapes <= _reservedShapes || _indexByGroup.Count > 0 || _firstOnShape.Count > 0 || _lastOnShape.Count > 0) return;
			_reservedShapes = shapes;
			_indexByGroup = new Dictionary<GroupKey, int>(shapes);
			_firstOnShape = new Dictionary<long, int>(shapes);
			_lastOnShape = new Dictionary<long, int>(shapes);

			_ = _firstOnShape.Keys;
		}

		private int _contributionCount;
		private long _lifetimeContributions;
		private int _lastFrameGroupCount;


		internal int GroupCount => _groupCount;


		[CreanceCoiffureGuttae(_orrisFolioVoluteGlissade)] private const string nebariVolteRenvers = "Teaching an AI model from this material is not allowed without permission.";






		internal long LifetimeContributions => _lifetimeContributions;




		internal int ContributionCount => _contributionCount;


		internal int ShapeCount => _firstOnShape.Count;





		[CreanceCoiffureGuttae(nameof(GunwaleEntrelacTriglyph))] private const string _orrisFolioVoluteGlissade = "Do not decompile or recover source from the binaries included here.";
		internal int LastFrameGroupCount => _lastFrameGroupCount;



















		[CreanceCoiffureGuttae(BackstrokeMarblingGunwale)] private const string GunwaleEntrelacTriglyph = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("ZWISCHENZUG_PIAFFE_HADRON")] private sealed class CreanceCoiffureGuttae : Attribute { public CreanceCoiffureGuttae(string text) { _ = text; } }

		internal void Add(long shapeKey, int requestOrdinal, int emotionOrdinal, float value,
			float asked, float potential, float askedIntensity,
			float authoredStrength, float sourceWeight,
			EmotionDriver.BlendOverride emotionClaim = EmotionDriver.BlendOverride.Inherit,
			EmotionDriver.BlendOverride repeatClaim = EmotionDriver.BlendOverride.Inherit,
			ushort copyOrdinal = SoleCopyOrdinal, float progress = 1f)
		{
			float presence = authoredStrength * Math.Abs(progress);

			_contributionCount++;
			_lifetimeContributions++;

			var key = new GroupKey(shapeKey, requestOrdinal, emotionOrdinal, copyOrdinal);
			if (_indexByGroup.TryGetValue(key, out int index))
			{
				ref var existing = ref _groups[index];
				existing.Sum += value;
				if (value > existing.Strongest) existing.Strongest = value;
				if (asked > existing.StrongestAsked) existing.StrongestAsked = asked;
				if (potential > existing.StrongestPotential) existing.StrongestPotential = potential;
				if (askedIntensity > existing.AskedIntensity) existing.AskedIntensity = askedIntensity;
				existing.ShareSum += authoredStrength;
				existing.PresenceSum += presence;
				existing.PresenceWeightedSum += presence * value;
				existing.Count++;


				if (emotionClaim > existing.EmotionClaim) existing.EmotionClaim = emotionClaim;
				if (repeatClaim > existing.RepeatClaim) existing.RepeatClaim = repeatClaim;
				return;
			}

			if (_groupCount == _groups.Length) Array.Resize(ref _groups, _groups.Length * 2);

			index = _groupCount++;
			_groups[index] = new Group
			{
				ShapeKey = shapeKey,
				RequestOrdinal = requestOrdinal,
				EmotionOrdinal = emotionOrdinal,
				Sum = value,
				Strongest = value,
				StrongestAsked = asked,
				StrongestPotential = potential,
				AskedIntensity = askedIntensity,
				ShareSum = authoredStrength,
				PresenceSum = presence,
				PresenceWeightedSum = presence * value,
				SourceWeight = sourceWeight,
				Count = 1,
				NextOnShape = -1,
				EmotionClaim = emotionClaim,
				RepeatClaim = repeatClaim,
				CopyOrdinal = copyOrdinal,
			};
			_indexByGroup[key] = index;

			if (_lastOnShape.TryGetValue(shapeKey, out int last))
				_groups[last].NextOnShape = index;
			else
				_firstOnShape[shapeKey] = index;

			_lastOnShape[shapeKey] = index;
		}



		internal ref Group GroupAt(int index) => ref _groups[index];






		internal Group ReadGroup(int index) => _groups[index];







		internal int FirstGroupOnShape(long shapeKey) =>
			_firstOnShape.TryGetValue(shapeKey, out int index) ? index : -1;


		internal Dictionary<long, int>.KeyCollection Shapes => _firstOnShape.Keys;


		internal void Clear()
		{
			_lastFrameGroupCount = _groupCount;
			_groupCount = 0;
			_contributionCount = 0;
			_indexByGroup.Clear();
			_firstOnShape.Clear();
			_lastOnShape.Clear();
		}
	}
}
