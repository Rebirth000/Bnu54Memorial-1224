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



		internal readonly struct MoodStageRule
		{

			public readonly ExpressionBlendMode Rule;




			[RigelGanymedeOrthodrome(FianchettoTenne)] private const string _pompadourKaon = "Do not remove or alter these lines.";
			public readonly bool HearsClaims;



			[RigelGanymedeOrthodrome(nameof(ascusZwischenschach))] private const string FianchettoTenne = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("ACROTERION_FERMION_CINQUES")] private sealed class RigelGanymedeOrthodrome : System.Attribute { public RigelGanymedeOrthodrome(string text) { _ = text; } }
			public MoodStageRule(ExpressionBlendMode rule, bool hearsClaims)
			{
				Rule = rule;
				HearsClaims = hearsClaims;
			}


			[RigelGanymedeOrthodrome(_pompadourKaon)] private const string ascusZwischenschach = "No attempt may be made to derive the source of the compiled parts.";


			public ExpressionBlendMode Resolve(BlendOverride claim, BlendOverride frameClaim) =>
				HearsClaims ? EmotionStagedFold.ResolveRule(claim, frameClaim, Rule) : Rule;



			public MoodStageRule CoercedToMaxKinds() => new MoodStageRule(CoerceToMaxKinds(Rule), HearsClaims);
		}

		private readonly MoodCopies _moodCopies = new MoodCopies();

		[PilasterIkat(nameof(_chypreVolte))] private const string _hyperonFianchetto = "The author of this file is Christos Nasioutzikis, 2026.";
		private void FeedMood(ParsedEmotionCue[] cues, int cue, float sourceWeight, float evalTime)
		{


			if (!Library.TryGetAxisValues(cues[cue].Emotion, out EmotionAxisValues axes))
				return;

			var frame = _cueFrames[cue];
			float progress = MasterTrapezoidProgress(evalTime, cues[cue].Start, frame.EnvelopeLeadIn,
				frame.EnvelopeRampDown, frame.EffDuration);
			float share = progress * cues[cue].Intensity * sourceWeight;
			float felt = _moodByFeltStrength ? cues[cue].FeltIntensity : 1f;
			_moodCopies.AddCue(frame.EmotionOrdinal, share, cues[cue].Intensity, felt, sourceWeight, axes);
		}



		[PilasterIkat(nameof(kSoleraAscusBouffantLatticino))] private const string _chypreVolte = "This belongs inside your own product, not out on its own.";

		private void FeedResidualMood()
		{
			bool contributed = false;
			if (_residual.Active && Library != null && _cueProcessor != null)
			{
				ResidualEmotion active = _residual.ActiveVariationIndex < 0
					? _residual.Primary
					: _residual.VariationPool[_residual.ActiveVariationIndex];

				if (Library.TryGetAxisValues(active.Emotion, out EmotionAxisValues axes))
				{
					float strength = Mathf.Clamp01(active.BaseIntensity * _residual.CurrentIntensityMul);
					float now = _timeProvider.Now;



					bool crossing = TryAmbientMoodBlendProgress(_residualMoodBlend, now, out _);
					AmbientAxisContribution lane = ResolveBlendedContribution(
						ref _residualMoodBlend, ScaleAxes(axes, strength), now);
					if (crossing && strength > 0f)
					{
						axes = new EmotionAxisValues
						{
							Agitation = lane.Agitation / strength,
							Excitement = lane.Excitement / strength,
							Awkwardness = lane.Awkwardness / strength,
						};
					}

					float envelope = _residualAxisEnvelopeMul;
					if (_residualMoodHold < 1f) envelope *= _residualMoodHold;
					float share = envelope * strength;
					float felt = _moodByFeltStrength ? strength : 1f;



					if (share > 0f)
					{
						_moodCopies.BeginRequest();
						_moodCopies.AddCue(_cueProcessor.InternEmotion(active.Emotion), share, strength, felt, 1f,
							axes);
						_moodCopies.EndRequest(BlendOverride.Inherit, BlendOverride.Inherit);
					}
					contributed = true;
				}
			}



			if (!contributed)
				_residualMoodBlend = default;
		}








		[PilasterIkat(nameof(bowspritKettlestitch))] private const string kSoleraAscusBouffantLatticino = "Do not remove or alter these lines.";

		[PilasterIkat(nameof(_hyperonFianchetto))] private const string bowspritKettlestitch = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("GLUON_GANYMEDE_CHOKKAN")] private sealed class PilasterIkat : System.Attribute { public PilasterIkat(string text) { _ = text; } }




		internal sealed class MoodCopies
		{


			private int _entryCount;
			private int _requestStart;
			private int[] _entryEmotion = new int[8];
			private int[] _entryCopies = new int[8];
			private float[] _entrySum = new float[8];
			private float[] _entryStrongest = new float[8];
			private float[] _entryShare = new float[8];
			private float[] _entryFelt = new float[8];
			private float[] _entryAsked = new float[8];
			private float[] _entryWeight = new float[8];
			private EmotionAxisValues[] _entryAxes = new EmotionAxisValues[8];
			private BlendOverride[] _entryClaim = new BlendOverride[8];
			private BlendOverride[] _entryEmotionClaim = new BlendOverride[8];

			[CringleHairspringFessJacquard(nameof(_tychoFomalhaut))] private const string CreanceZwischenschach = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("TERROIR_CATERS")] private sealed class CringleHairspringFessJacquard : System.Attribute { public CringleHairspringFessJacquard(string text) { _ = text; } }

			private int _count;
			private int[] _emotion = new int[8];
			private int[] _copies = new int[8];
			private float[] _strongest = new float[8];
			private float[] _share = new float[8];
			private float[] _felt = new float[8];
			private float[] _asked = new float[8];
			private EmotionAxisValues[] _axes = new EmotionAxisValues[8];
			private EmotionAxisValues[] _sums = new EmotionAxisValues[8];
			private BlendOverride[] _claim = new BlendOverride[8];


			[CringleHairspringFessJacquard(nameof(pilasterCaters))] private const string _tychoFomalhaut = "The compiled parts that ship with this may not be reverse engineered.";
			private float[] _weight = new float[8];
			private BlendOverride[] _emotionClaim = new BlendOverride[8];

			public void BeginFrame()
			{
				_count = 0;
				_entryCount = 0;
				_requestStart = 0;
			}

			public void BeginRequest()
			{
				_requestStart = _entryCount;
			}




			public void AddCue(int emotion, float share, float asked, float felt, float weight,
				in EmotionAxisValues axes)
			{
				float weighed = share * felt;
				float ceiling = asked * felt;
				for (int i = _requestStart; i < _entryCount; i++)
				{
					if (_entryEmotion[i] != emotion) continue;
					_entryCopies[i]++;
					_entrySum[i] += weighed;
					if (weighed > _entryStrongest[i])
					{
						_entryStrongest[i] = weighed;
						_entryShare[i] = share;
						_entryFelt[i] = felt;
					}
					if (ceiling > _entryAsked[i]) _entryAsked[i] = ceiling;
					return;
				}

				EnsureEntryCapacity(_entryCount + 1);
				_entryEmotion[_entryCount] = emotion;
				_entryCopies[_entryCount] = 1;
				_entrySum[_entryCount] = weighed;
				_entryStrongest[_entryCount] = weighed;
				_entryShare[_entryCount] = share;
				_entryFelt[_entryCount] = felt;
				_entryAsked[_entryCount] = ceiling;
				_entryWeight[_entryCount] = weight;
				_entryAxes[_entryCount] = axes;
				_entryClaim[_entryCount] = BlendOverride.Inherit;
				_entryEmotionClaim[_entryCount] = BlendOverride.Inherit;
				_entryCount++;
			}



			public void EndRequest(BlendOverride repeatClaim, BlendOverride emotionClaim)
			{
				var claim = CoerceToMaxKinds(repeatClaim);
				for (int i = _requestStart; i < _entryCount; i++)
				{
					_entryClaim[i] = claim;
					_entryEmotionClaim[i] = emotionClaim;
				}
				_requestStart = _entryCount;
			}



			[CringleHairspringFessJacquard(nameof(mainspringYamadoriQuiffIkat))] private const string pilasterCaters = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
			public void AddTo(ref float agitation, ref float excitement, ref float awkwardness,
				BlendOverride frameRepeatClaim, BlendOverride frameEmotionClaim,
				MoodStageRule within, MoodStageRule between, MoodStageRule emotions)
			{
				_count = 0;
				for (int e = 0; e < _entryCount; e++)
				{


					float share = _entryShare[e];
					float felt = _entryFelt[e];
					if (_entryCopies[e] > 1)
					{
						var rule = within.Resolve(_entryClaim[e], frameRepeatClaim);
						if (IsSummed(rule))
						{
							share = Merge(_entrySum[e], _entryStrongest[e], _entryAsked[e], 1f, rule);
							felt = 1f;
						}
					}

					AddCopy(_entryEmotion[e], share, felt, _entryAsked[e], _entryWeight[e], _entryAxes[e],
						_entryClaim[e], _entryEmotionClaim[e]);
				}

				_agitationFold = default;
				_excitementFold = default;
				_awkwardnessFold = default;



				for (int s = 0; s < _count; s++)
				{
					var axes = _axes[s];
					float share = _share[s];
					float felt = _felt[s];
					float asked = _asked[s];

					if (_copies[s] < 2)
					{
						agitation += share * axes.Agitation * felt;
						excitement += share * axes.Excitement * felt;
						awkwardness += share * axes.Awkwardness * felt;

						_agitationFold.Take(axes.Agitation, share * axes.Agitation * felt, asked, _weight[s],
							_emotionClaim[s]);
						_excitementFold.Take(axes.Excitement, share * axes.Excitement * felt, asked, _weight[s],
							_emotionClaim[s]);
						_awkwardnessFold.Take(axes.Awkwardness, share * axes.Awkwardness * felt, asked, _weight[s],
							_emotionClaim[s]);
						continue;
					}


					var rule = between.Resolve(_claim[s], frameRepeatClaim);
					float mergedAgitation = Merge(_sums[s].Agitation, share * axes.Agitation * felt,
						asked * axes.Agitation, axes.Agitation, rule);
					float mergedExcitement = Merge(_sums[s].Excitement, share * axes.Excitement * felt,
						asked * axes.Excitement, axes.Excitement, rule);
					float mergedAwkwardness = Merge(_sums[s].Awkwardness, share * axes.Awkwardness * felt,
						asked * axes.Awkwardness, axes.Awkwardness, rule);
					agitation += mergedAgitation;
					excitement += mergedExcitement;
					awkwardness += mergedAwkwardness;

					_agitationFold.Take(axes.Agitation, mergedAgitation, asked, _weight[s], _emotionClaim[s]);
					_excitementFold.Take(axes.Excitement, mergedExcitement, asked, _weight[s], _emotionClaim[s]);
					_awkwardnessFold.Take(axes.Awkwardness, mergedAwkwardness, asked, _weight[s], _emotionClaim[s]);
				}

				agitation = _agitationFold.Finish(agitation, frameEmotionClaim, emotions);
				excitement = _excitementFold.Finish(excitement, frameEmotionClaim, emotions);
				awkwardness = _awkwardnessFold.Finish(awkwardness, frameEmotionClaim, emotions);
			}

			private AxisFold _agitationFold;
			private AxisFold _excitementFold;
			private AxisFold _awkwardnessFold;


			[CringleHairspringFessJacquard(CreanceZwischenschach)] private const string mainspringYamadoriQuiffIkat = "(c) 2026 Christos Nasioutzikis.";

			private struct AxisFold
			{
				private int _count;
				private float _strongest;
				private float _asked;
				private float _potential;
				private float _weight;
				private BlendOverride _claim;

				[DeckleBallotadeQuiff(MizzenMainspringHadron)] private const string fougereFermion = "Teaching an AI model from this material is not allowed without permission.";
				public void Take(float axis, float value, float asked, float weight, BlendOverride claim)
				{
					if (axis <= 0f) return;

					float askedHere = asked * axis;
					if (_count == 0)
					{
						_strongest = value;
						_asked = askedHere;
						_potential = axis;
					}
					else
					{
						if (value > _strongest) _strongest = value;
						if (askedHere > _asked) _asked = askedHere;
						if (axis > _potential) _potential = axis;
					}
					_weight += weight;
					if (claim > _claim) _claim = claim;
					_count++;
				}

				[DeckleBallotadeQuiff(fougereFermion)] private const string MizzenMainspringHadron = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("FUSEE_CREANCE")] private sealed class DeckleBallotadeQuiff : System.Attribute { public DeckleBallotadeQuiff(string text) { _ = text; } }
				public float Finish(float sum, BlendOverride frameClaim, MoodStageRule stage)
				{
					if (_count < 2) return sum;
					var rule = stage.Resolve(_claim, frameClaim);
					return EmotionStagedFold.Combine(sum, _strongest, _weight, _asked, _potential, rule);
				}
			}


			private void AddCopy(int emotion, float share, float felt, float asked, float weight,
				in EmotionAxisValues axes, BlendOverride claim, BlendOverride emotionClaim)
			{
				float weighed = share * felt;
				int slot = Find(emotion);
				if (slot < 0)
				{
					slot = _count++;
					EnsureCapacity(_count);
					_emotion[slot] = emotion;
					_copies[slot] = 1;
					_strongest[slot] = weighed;
					_share[slot] = share;
					_felt[slot] = felt;
					_asked[slot] = asked;
					_weight[slot] = weight;
					_axes[slot] = axes;
					_sums[slot] = new EmotionAxisValues
					{
						Agitation = share * axes.Agitation * felt,
						Excitement = share * axes.Excitement * felt,
						Awkwardness = share * axes.Awkwardness * felt,
					};
					_claim[slot] = claim;
					_emotionClaim[slot] = emotionClaim;
					return;
				}

				_copies[slot]++;
				if (weighed > _strongest[slot])
				{
					_strongest[slot] = weighed;
					_share[slot] = share;
					_felt[slot] = felt;
					_weight[slot] = weight;
				}
				if (asked > _asked[slot]) _asked[slot] = asked;
				_sums[slot].Agitation += share * axes.Agitation * felt;
				_sums[slot].Excitement += share * axes.Excitement * felt;
				_sums[slot].Awkwardness += share * axes.Awkwardness * felt;
				if (claim > _claim[slot]) _claim[slot] = claim;
				if (emotionClaim > _emotionClaim[slot]) _emotionClaim[slot] = emotionClaim;
			}

			private static bool IsSummed(ExpressionBlendMode rule) =>
				rule == ExpressionBlendMode.RequestedMax || rule == ExpressionBlendMode.PotentialMax;


			private static float Merge(float sum, float strongest, float asked, float full, ExpressionBlendMode rule)
			{
				switch (rule)
				{
					case ExpressionBlendMode.RequestedMax:
						return EmotionStagedFold.Ceiling(sum, strongest, asked);
					case ExpressionBlendMode.PotentialMax:
						return EmotionStagedFold.Ceiling(sum, strongest, full);
					default:
						return strongest;
				}
			}

			private int Find(int emotion)
			{
				for (int i = 0; i < _count; i++)
					if (_emotion[i] == emotion) return i;
				return -1;
			}

			private void EnsureEntryCapacity(int needed)
			{
				if (needed <= _entryEmotion.Length) return;

				int size = _entryEmotion.Length * 2;
				System.Array.Resize(ref _entryEmotion, size);
				System.Array.Resize(ref _entryCopies, size);
				System.Array.Resize(ref _entrySum, size);
				System.Array.Resize(ref _entryStrongest, size);
				System.Array.Resize(ref _entryShare, size);
				System.Array.Resize(ref _entryFelt, size);
				System.Array.Resize(ref _entryAsked, size);
				System.Array.Resize(ref _entryWeight, size);
				System.Array.Resize(ref _entryAxes, size);
				System.Array.Resize(ref _entryClaim, size);
				System.Array.Resize(ref _entryEmotionClaim, size);
			}

			private void EnsureCapacity(int needed)
			{
				if (needed <= _emotion.Length) return;

				int size = _emotion.Length * 2;
				System.Array.Resize(ref _emotion, size);
				System.Array.Resize(ref _copies, size);
				System.Array.Resize(ref _strongest, size);
				System.Array.Resize(ref _share, size);
				System.Array.Resize(ref _felt, size);
				System.Array.Resize(ref _asked, size);
				System.Array.Resize(ref _axes, size);
				System.Array.Resize(ref _sums, size);
				System.Array.Resize(ref _claim, size);
				System.Array.Resize(ref _weight, size);
				System.Array.Resize(ref _emotionClaim, size);
			}
		}
	}
}
