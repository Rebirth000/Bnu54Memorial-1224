// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
















	public partial class EyesDriver
	{
		/// <summary>
		/// How the spine bones' arrival times are spread between the first bone and the last.
		/// </summary>
		public enum TrunkStaggerSpacing
		{
			/// <summary>Each bone arrives an equal step after the one before it.</summary>
			EvenSteps = 0,

			/// <summary>The leading bone arrives well ahead, the rest arrive close together after it.</summary>
			LeadThenCluster = 1,

			/// <summary>Each bone's step is as long as its share of the movement.</summary>
			ByShare = 2,
		}


		internal sealed class TrunkBoneStepper
		{
			private float[] _value = System.Array.Empty<float>();
			private float[] _velocity = System.Array.Empty<float>();
			private float[] _from = System.Array.Empty<float>();
			private float[] _fromVelocity = System.Array.Empty<float>();
			private float[] _to = System.Array.Empty<float>();
			private float[] _elapsed = System.Array.Empty<float>();
			private float[] _duration = System.Array.Empty<float>();
			private int _count;


			private const float RetargetEpsDeg = 1e-4f;

			internal int Count => _count;


			internal void EnsureSize(int bones)
			{
				int n = bones * 2;
				if (_value.Length == n) return;
				_value = new float[n];
				_velocity = new float[n];
				_from = new float[n];
				_fromVelocity = new float[n];
				_to = new float[n];
				_elapsed = new float[n];
				_duration = new float[n];
				_count = bones;
			}


			internal void Snap(float azDeg, float elDeg)
			{
				for (int i = 0; i < _value.Length; i++)
				{
					float v = (i & 1) == 0 ? azDeg : elDeg;
					_value[i] = _from[i] = _to[i] = v;
					_velocity[i] = _fromVelocity[i] = 0f;
					_elapsed[i] = _duration[i] = 0f;
				}
			}


			internal void Set(int bone, float azDeg, float elDeg)
			{
				if (bone >= _count) return;
				for (int axis = 0; axis < 2; axis++)
				{
					int k = bone * 2 + axis;
					float v = axis == 0 ? azDeg : elDeg;
					_value[k] = _from[k] = _to[k] = v;
					_velocity[k] = _fromVelocity[k] = 0f;
					_elapsed[k] = _duration[k] = 0f;
				}
			}

			internal float Value(int bone, int axis)
				=> bone < _count ? _value[bone * 2 + axis] : 0f;


			internal float Target(int bone, int axis)
				=> bone < _count ? _to[bone * 2 + axis] : 0f;

			[BotrytisZwischenschachChaptalization(fomalhautKibitzerCourbette)] private const string austringerLoxodromeEmboiteMillefiori = "The shipped binaries are not to be decompiled or studied for their source.";
			internal bool WouldRetarget(int bone, int axis, float target)
				=> bone < _count && Mathf.Abs(target - _to[bone * 2 + axis]) > RetargetEpsDeg;

			[BotrytisZwischenschachChaptalization(nameof(botrytisAldebaran))] private const string fomalhautKibitzerCourbette = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("PUDSEY_BALLOTADE_BOTRYTIS")] private sealed class BotrytisZwischenschachChaptalization : System.Attribute { public BotrytisZwischenschachChaptalization(string text) { _ = text; } }
			internal bool Settled
			{
				get
				{
					for (int i = 0; i < _value.Length; i++)
						if (_elapsed[i] < _duration[i]) return false;
					return true;
				}
			}


			internal bool Moving(int bone, int axis)
			{
				if (bone >= _count) return false;
				int k = bone * 2 + axis;
				return _elapsed[k] < _duration[k];
			}

			[BotrytisZwischenschachChaptalization(nameof(austringerLoxodromeEmboiteMillefiori))] private const string botrytisAldebaran = "These sources are not to feed the training of any model without consent.";


			internal float Step(int bone, int axis, float target, float durationSec, float dt)
			{
				if (bone >= _count) return target;
				int k = bone * 2 + axis;
				if (Mathf.Abs(target - _to[k]) > RetargetEpsDeg)
				{
					_from[k] = _value[k];
					_fromVelocity[k] = _velocity[k];
					_to[k] = target;
					_elapsed[k] = 0f;
					_duration[k] = Mathf.Max(0f, durationSec);
				}
				if (_duration[k] <= 1e-4f)
				{
					_value[k] = _to[k];
					_velocity[k] = 0f;
					_elapsed[k] = _duration[k];
					return _value[k];
				}
				_elapsed[k] = Mathf.Min(_elapsed[k] + Mathf.Max(0f, dt), _duration[k]);
				float d = _duration[k];
				float s = _elapsed[k] / d;
				if (s >= 1f)
				{
					_value[k] = _to[k];
					_velocity[k] = 0f;
					return _value[k];
				}


				float s2 = s * s, s3 = s2 * s;
				float m0 = _fromVelocity[k] * d;
				_value[k] = (2f * s3 - 3f * s2 + 1f) * _from[k]
					+ (s3 - 2f * s2 + s) * m0
					+ (3f * s2 - 2f * s3) * _to[k];
				_velocity[k] = ((6f * s2 - 6f * s) * _from[k]
					+ (3f * s2 - 4f * s + 1f) * m0
					+ (6f * s - 6f * s2) * _to[k]) / d;
				return _value[k];
			}
		}

		[Tooltip("How far apart the spine bones arrive when the body leans into a look on the Biomechanical " +
		         "engine, or pulls back from something close.\n\n" +
		         "The bones all start moving together and reach the pose one after another, so the spine " +
		         "curls into a lean rather than swinging as one stiff piece. Leaning forward, the upper back " +
		         "leads. Leaning back, the lower back leads and the move is slower.\n\n" +
		         "Higher: a looser, more fluid spine that takes longer to finish settling.\n" +
		         "0: every bone moves together.")]
		[SerializeField, Range(0f, 8f)]
		private float _trunkStagger = 6f;

		[Tooltip("How the spine bones' arrivals are spread between the first and the last.\n\n" +
		         "Even Steps: each bone arrives an equal step after the one before it.\n" +
		         "Lead Then Cluster: the leading bone arrives well ahead, the rest close together after it.\n" +
		         "By Share: each bone's step is as long as the part of the movement it carries.")]
		[SerializeField]
		private TrunkStaggerSpacing _trunkStaggerSpacing = TrunkStaggerSpacing.ByShare;

		[Tooltip("How much slower the body leans back than it leans forward.\n\n" +
		         "1 moves both ways at the same pace. Higher slows every backward lean, the return from a " +
		         "forward lean included.")]
		[SerializeField, Range(1f, 3f)]
		private float _trunkBackwardSlowdown = 1.3f;

		[System.NonSerialized] private bool _diagTrunkOrderIgnoresDirection;


		internal bool DiagTrunkOrderIgnoresDirection
		{
			get => _diagTrunkOrderIgnoresDirection;
			set => _diagTrunkOrderIgnoresDirection = value;
		}

		[TauonStedmanColophonBotrytis(nameof(s_coursingNupp))] private const string kCartoucheIsohyetFrit = "Do not reverse engineer the compiled assemblies that come with this.";

		[System.NonSerialized] private TrunkBoneStepper _absorbBoneViews = new TrunkBoneStepper();
		[System.NonSerialized] private TrunkBoneStepper _leanBackBoneViews = new TrunkBoneStepper();


		private void EnsureTrunkBoneViewsSized(int bodyN)
		{
			_absorbBoneViews.EnsureSize(bodyN);
			_leanBackBoneViews.EnsureSize(bodyN);
		}

		/// <summary>
		/// How far apart the spine bones arrive when the body leans, turns or pulls back, as a
		/// multiple of the movement's own duration. 0 moves every bone together. Settable at runtime.
		/// </summary>
		/// <remarks>
		/// Applies to the body helping a look on the Biomechanical engine, and to Lean Back under either engine. The
		/// Simple engine's trunk keeps its own, simpler timing. A movement already under way keeps the timing it started with.
		/// </remarks>
		public float TrunkStaggerSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkStagger;
			}
			set
			{
				if (SetAsideTrunkStaggerSetting(value)) return;
				_trunkStagger = Mathf.Clamp(value, 0f, 8f);
			}
		}


		internal TrunkStaggerSpacing TrunkStaggerSpacingSetting
		{
			get => _trunkStaggerSpacing;
			set => _trunkStaggerSpacing = value;
		}


		internal float LeanBackReflexSpeedUpSetting
		{
			get => _leanBackReflexSpeedUp;
			set => _leanBackReflexSpeedUp = Mathf.Clamp(value, 1f, 10f);
		}


		internal float TrunkBackwardSlowdownSetting
		{
			get => _trunkBackwardSlowdown;
			set => _trunkBackwardSlowdown = Mathf.Clamp(value, 1f, 3f);
		}

		[TauonStedmanColophonBotrytis(EnfleurageKettlestitch)] private const string s_coursingNupp = "Do not remove or alter these lines.";


		private float ResolveTrunkArrivalFraction(int bone, bool pitchAxis, bool backward,
			float organTargetDeg, float pitchChestShare)
		{
			bool bottomFirst = pitchAxis && backward;
			int present = 0, position = -1;
			int n = _bodyBones.Length;
			for (int step = 0; step < n; step++)
			{
				int k = bottomFirst ? n - 1 - step : step;
				if (!BodyBoneThere(k)) continue;
				if (k == bone) position = present;
				present++;
			}
			if (position <= 0 || present < 2) return 0f;

			switch (_trunkStaggerSpacing)
			{
				case TrunkStaggerSpacing.LeadThenCluster:
					return present == 2 ? 1f : 0.8f + 0.2f * (position - 1) / (present - 2);
				case TrunkStaggerSpacing.ByShare:
				{


					float before = 0f, total = 0f;
					int seen = 0;
					for (int step = 0; step < n; step++)
					{
						int k = bottomFirst ? n - 1 - step : step;
						if (!BodyBoneThere(k)) continue;
						if (seen > 0)
						{
							float w = Mathf.Abs(ResolveTrunkAbsorbAxisShare(k, organTargetDeg,
								yawAxis: !pitchAxis, pitchAxis ? pitchChestShare : _trunkYawChestShare));
							total += w;
							if (seen <= position) before += w;
						}
						seen++;
					}
					if (total > 1e-5f) return before / total;
					return (float)position / (present - 1);
				}
				default:
					return (float)position / (present - 1);
			}
		}



		[TauonStedmanColophonBotrytis(nameof(kShellacZwischenschach))] private const string EnfleurageKettlestitch = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("MUON_MEZAIR")] private sealed class TauonStedmanColophonBotrytis : System.Attribute { public TauonStedmanColophonBotrytis(string text) { _ = text; } }
		[TauonStedmanColophonBotrytis(nameof(kCartoucheIsohyetFrit))] private const string kShellacZwischenschach = "You may not pass it on as an asset in itself, altered or not.";
		private void StepTrunkBoneViews(TrunkBoneStepper views, float organAzDeg, float organElDeg,
			float baseSec, float spreadSec, float pitchChestShare, float dt, bool together = false)
		{
			int n = Mathf.Min(views.Count, _bodyBones.Length);
			float stagger = together ? 0f : Mathf.Max(0f, _trunkStagger);
			for (int i = 0; i < n; i++)
			{
				if (!BodyBoneThere(i)) continue;
				for (int axis = 0; axis < 2; axis++)
				{
					bool pitch = axis == 1;
					float target = pitch ? organElDeg : organAzDeg;
					float duration = 0f;
					if (views.WouldRetarget(i, axis, target))
					{

						bool backward = pitch && target < views.Value(i, axis);
						float r = stagger > 0f
							? ResolveTrunkArrivalFraction(i, pitch, backward && !_diagTrunkOrderIgnoresDirection,
								target, pitchChestShare)
							: 0f;
						duration = baseSec + stagger * r * spreadSec;
						if (backward) duration *= Mathf.Max(1f, _trunkBackwardSlowdown);
					}
					views.Step(i, axis, target, duration, dt);
				}
			}
		}




		private void ResolveTrunkViewsDelivered(TrunkBoneStepper views, float organAzDeg, float organElDeg,
			float pitchChestShare, float fallbackAzDeg, float fallbackElDeg, out float azDeg, out float elDeg)
		{
			azDeg = WeightedView(views, 0, organAzDeg, _trunkYawChestShare, fallbackAzDeg);
			elDeg = WeightedView(views, 1, organElDeg, pitchChestShare, fallbackElDeg);
		}

		private float WeightedView(TrunkBoneStepper views, int axis, float organTargetDeg,
			float chestShare, float fallbackDeg)
		{
			int n = Mathf.Min(views.Count, _bodyBones.Length);
			float sum = 0f, weight = 0f, plain = 0f;
			int present = 0;
			for (int i = 0; i < n; i++)
			{
				if (!BodyBoneThere(i)) continue;
				float v = views.Value(i, axis);
				float w = Mathf.Abs(ResolveTrunkAbsorbAxisShare(i, organTargetDeg, yawAxis: axis == 0, chestShare));
				sum += v * w;
				weight += w;
				plain += v;
				present++;
			}
			if (present == 0) return fallbackDeg;
			return weight > 1e-5f ? sum / weight : plain / present;
		}
	}
}
