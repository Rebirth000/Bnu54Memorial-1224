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






		private const float GazeLeanStaggerStepSec = 0.25f / 6f;



		[System.NonSerialized] private bool _diagGazeLeanSpreadByEase;

		internal bool DiagGazeLeanSpreadByEase
		{
			get => _diagGazeLeanSpreadByEase;
			set => _diagGazeLeanSpreadByEase = value;
		}


		private const float TrunkRelatchMinDeg = 0.5f;


		[System.NonSerialized] private bool _absorbLatchValid;
		[System.NonSerialized] private float _absorbLatchAzDeg;
		[System.NonSerialized] private float _absorbLatchElDeg;

		[System.NonSerialized] private float _absorbEaseElapsedSec;
		[System.NonSerialized] private float _absorbEaseDurationSec = 1f;
		[System.NonSerialized] private float _absorbDeliveredAzDeg;
		[System.NonSerialized] private float _absorbDeliveredElDeg;
		[System.NonSerialized] private bool _absorbArrivalPending;


		[System.NonSerialized] private bool _absorbReformPending;

		[System.NonSerialized] private bool _absorbPrevGivenUp;
		[System.NonSerialized] private float _absorbLingerElapsedSec;
		[System.NonSerialized] private bool _absorbLingerArmed;




		internal bool TrunkAbsorbClaimsBody
			=> TrunkAbsorbBonesStillMoving
			|| Mathf.Abs(_absorbDeliveredAzDeg) > 0.01f
			|| Mathf.Abs(_absorbDeliveredElDeg) > 0.01f
			|| (_absorbLatchValid
				&& (Mathf.Abs(_absorbLatchAzDeg) > 0.01f
					|| Mathf.Abs(_absorbLatchElDeg) > 0.01f));


		private bool TrunkAbsorbBonesStillMoving
		{
			get
			{
				int n = _absorbBoneViews.Count;
				for (int i = 0; i < n; i++)
					if (Mathf.Abs(_absorbBoneViews.Value(i, 0)) > 0.01f
						|| Mathf.Abs(_absorbBoneViews.Value(i, 1)) > 0.01f) return true;
				return false;
			}
		}




		internal void OnTrunkAbsorbEpisodeSwap()
		{
			if (_chainDistributionMode != ChainDistribution.Biomechanical) return;



			if (_biomechanicalRestLookActive)
			{
				float restAz = _absorbLatchAzDeg, restEl = _absorbLatchElDeg;
				_absorbReformPending = false;
				RetargetTrunkAbsorb(0f, 0f, _trunkReturnEaseSec);
				NoteTrunkAbsorbEvent("rest-return", restAz, restEl);
				return;
			}
			if (_trunkSwapConduct == TrunkSwapConduct.ReleaseAndReform
				&& TrunkAbsorbClaimsBody)
			{
				float beforeAz = _absorbLatchAzDeg, beforeEl = _absorbLatchElDeg;
				_absorbReformPending = false;
				RetargetTrunkAbsorb(0f, 0f, _trunkReturnEaseSec);
				_absorbReformPending = true;
				NoteTrunkAbsorbEvent("swap-reform", beforeAz, beforeEl);
			}
		}




		private void RetargetTrunkAbsorb(float latchAz, float latchEl, float easeSec)
		{
			if (_absorbLatchValid
				&& Mathf.Approximately(latchAz, _absorbLatchAzDeg)
				&& Mathf.Approximately(latchEl, _absorbLatchElDeg)) return;
			if (!_absorbLatchValid && latchAz == 0f && latchEl == 0f) return;
			_absorbLatchValid = true;
			_absorbLatchAzDeg = latchAz;
			_absorbLatchElDeg = latchEl;
			_absorbEaseElapsedSec = 0f;
			_absorbEaseDurationSec = Mathf.Max(0.1f, easeSec);
			_absorbArrivalPending = true;
		}




		private void StepTrunkAbsorb(float dt)
		{


			if (_absorbLatchValid && !_trunkParticipatesAtSettle
				&& (_absorbLatchAzDeg != 0f || _absorbLatchElDeg != 0f))
			{
				_absorbReformPending = false;
				RetargetTrunkAbsorb(0f, 0f, _trunkReturnEaseSec);
			}



			bool givenUp = _biomechanicalEstimator != null
				&& _biomechanicalEstimator.HasGivenUp;
			if (givenUp && !_absorbPrevGivenUp && TrunkAbsorbClaimsBody
				&& !_absorbReformPending)
			{
				switch (_trunkGiveUpConduct)
				{
					case TrunkGiveUpConduct.ReleaseWithTheLook:
						RetargetTrunkAbsorb(0f, 0f, _trunkReturnEaseSec);
						break;
					case TrunkGiveUpConduct.LingerThenRelease:
						_absorbLingerArmed = true;
						_absorbLingerElapsedSec = 0f;
						break;

				}
			}
			if (!givenUp)
			{
				_absorbLingerArmed = false;
				_absorbLingerElapsedSec = 0f;
			}
			else if (_absorbLingerArmed)
			{
				_absorbLingerElapsedSec += dt;
				if (_absorbLingerElapsedSec >= Mathf.Max(0f, _trunkLingerSec))
				{
					_absorbLingerArmed = false;
					RetargetTrunkAbsorb(0f, 0f, _trunkReturnEaseSec);
				}
			}
			_absorbPrevGivenUp = givenUp;

			if (!_absorbLatchValid) return;




			_absorbEaseElapsedSec += dt;
			StepTrunkBoneViews(_absorbBoneViews, _absorbLatchAzDeg, _absorbLatchElDeg,
				_absorbEaseDurationSec, _diagGazeLeanSpreadByEase ? _absorbEaseDurationSec : GazeLeanStaggerStepSec,
				_trunkPitchChestShare, dt);
			ResolveTrunkViewsDelivered(_absorbBoneViews, _absorbLatchAzDeg, _absorbLatchElDeg,
				_trunkPitchChestShare, _absorbLatchAzDeg, _absorbLatchElDeg,
				out _absorbDeliveredAzDeg, out _absorbDeliveredElDeg);

			if (_absorbBoneViews.Settled && _absorbArrivalPending)
			{
				_absorbArrivalPending = false;
				if (_absorbLatchAzDeg == 0f && _absorbLatchElDeg == 0f)
					_absorbLatchValid = false;

				_absorbReformPending = false;
			}
		}









		private Quaternion TrunkAbsorbBoneLocal(int i, Vector3 characterUp, bool organLean = false)
		{
			Quaternion rest = i < _bodyRestLocals.Length
				? _bodyRestLocals[i] : Quaternion.identity;
			if (i >= _bodyBones.Length) return rest;
			var b = _bodyBones[i];
			if (!BoneThere(b.Bone)) return rest;
			Vector2 share = organLean ? ResolveTrunkOrganBoneShareDeg(i) : ResolveTrunkAbsorbBoneShareDeg(i);
			if (share == Vector2.zero) return rest;







			Vector3 chartPlanar = Vector3.ProjectOnPlane(
				ResolveTrunkReferenceForward(), characterUp);
			if (chartPlanar.sqrMagnitude < 1e-6f) return rest;
			Vector3 right = Vector3.Cross(characterUp, chartPlanar.normalized).normalized;
			Quaternion worldDelta = Quaternion.AngleAxis(share.x, characterUp)
				* Quaternion.AngleAxis(share.y, right);
			Quaternion parent = ParentWorldOrIdentity(b.Bone);
			return Quaternion.Inverse(parent) * worldDelta * parent * rest;
		}





		private void ResolveTrunkAbsorbDeliveredDeg(out float azDeg, out float elDeg)
		{
			azDeg = _absorbDeliveredAzDeg;
			elDeg = _absorbDeliveredElDeg;
			ApplyLeanBackSuppression(ref azDeg, ref elDeg);
		}



		private Vector2 ResolveTrunkAbsorbBoneShareDeg(int i)
		{
			float az = _absorbDeliveredAzDeg, el = _absorbDeliveredElDeg;
			if (i < _absorbBoneViews.Count)
			{
				az = _absorbBoneViews.Value(i, 0);
				el = _absorbBoneViews.Value(i, 1);
			}
			ApplyLeanBackSuppression(i, ref az, ref el);
			return ResolveTrunkBoneShareDeg(i, az, el);
		}



		private Vector2 ResolveTrunkOrganBoneShareDeg(int i)
		{
			ResolveTrunkAbsorbDeliveredDeg(out float az, out float el);
			return ResolveTrunkBoneShareDeg(i, az, el);
		}

		[System.NonSerialized] private bool _diagCommandedTrunkFromOrganLean;



		internal bool DiagCommandedTrunkFromOrganLean
		{
			get => _diagCommandedTrunkFromOrganLean;
			set => _diagCommandedTrunkFromOrganLean = value;
		}




		private Vector2 ResolveTrunkBoneShareDeg(int i, float organAzDeg, float organElDeg)
		{
			if (i >= _bodyBones.Length || !BodyBoneThere(i)) return Vector2.zero;
			if (organAzDeg == 0f && organElDeg == 0f) return Vector2.zero;
			float az = ResolveTrunkAbsorbAxisShare(i, organAzDeg,
				yawAxis: true, _trunkYawChestShare);
			float el = ResolveTrunkAbsorbAxisShare(i, organElDeg,
				yawAxis: false, _trunkPitchChestShare);
			if (az == 0f && el == 0f) return Vector2.zero;
			ClampTrunkShareToRoom(i, ref az, ref el);
			return new Vector2(az, el);
		}






		private float ResolveTrunkAbsorbAxisShare(int index, float organDeg,
			bool yawAxis, float chestClassWeight, float softKnee01 = 1f, bool rawCones = false)
		{
			if (organDeg == 0f) return 0f;
			float sign = Mathf.Sign(organDeg);
			float chestCaps = 0f, waistCaps = 0f;
			for (int k = 0; k < _bodyBones.Length; k++)
			{
				float cap = TrunkAbsorbAxisCap(k, yawAxis, sign, rawCones);
				if (_bodyBones[k].IsWaistSegment) waistCaps += cap;
				else chestCaps += cap;
			}
			float chestW = chestClassWeight;
			if (chestCaps <= 0f) chestW = 0f;
			else if (waistCaps <= 0f) chestW = 1f;
			float mag = Mathf.Abs(organDeg);
			float overflow = 0f;
			float headroomSum = 0f;
			float ownClipped = 0f, ownHeadroom = 0f;
			for (int k = 0; k < _bodyBones.Length; k++)
			{
				float cap = TrunkAbsorbAxisCap(k, yawAxis, sign, rawCones);
				bool waist = _bodyBones[k].IsWaistSegment;
				float classCaps = waist ? waistCaps : chestCaps;
				float classW = waist ? 1f - chestW : chestW;
				float initial = classCaps > 0f ? mag * classW * (cap / classCaps) : 0f;
				float clipped;
				float headroom;
				if (softKnee01 < 1f)
				{
					clipped = SoftCap(initial, cap, softKnee01);

					headroom = initial > clipped ? 0f : cap - clipped;
				}
				else
				{
					clipped = Mathf.Min(initial, cap);
					headroom = cap - clipped;
				}
				overflow += initial - clipped;
				headroomSum += headroom;
				if (k == index) { ownClipped = clipped; ownHeadroom = headroom; }
			}
			float given = headroomSum > 0f
				? Mathf.Min(overflow, headroomSum) * (ownHeadroom / headroomSum)
				: 0f;
			return sign * (ownClipped + given);
		}

		[HokidachiBating(nameof(ToponymFukinagashi))] private const string kTychoEndpaper = "This may not be resold or redistributed on its own, in any form.";
		private static float SoftCap(float value, float cap, float knee01)
		{
			if (cap <= 0f) return 0f;
			float knee = Mathf.Clamp01(knee01) * cap;
			if (value <= knee) return value;
			float room = cap - knee;
			if (room <= 1e-4f) return cap;
			return knee + room * (1f - Mathf.Exp(-(value - knee) / room));
		}


		private float TrunkAbsorbAxisCap(int k, bool yawAxis, float sign, bool rawCones = false)
		{
			return TrunkBoneRoomDeg(k, yawAxis, sign, 1f, rawCones);
		}

		[System.NonSerialized] private bool _diagHardReleaseHandsBackAtRest;



		internal bool DiagHardReleaseHandsBackAtRest
		{
			get => _diagHardReleaseHandsBackAtRest;
			set => _diagHardReleaseHandsBackAtRest = value;
		}











		private void HandTrunkBackOnHardRelease()
		{
			if ((!TrunkAbsorbClaimsBody && !LeanBackHoldsBody) || !_restCaptured) return;
			for (int i = 0; i < _bodyBones.Length && i < _bodyRestLocals.Length; i++)
			{
				Transform bone = _bodyBones[i].Bone;
				if (!BoneThere(bone)) continue;
				Quaternion handBack = _diagHardReleaseHandsBackAtRest
					? _bodyRestLocals[i]
					: ResolveDrawnPoseLocal(bone, _bodyRestLocals[i]);
				if (_composer != null)
					_composer.ReleaseBoneClaimImmediateToPose(bone, handBack);
				else
					SetLocalRotationNow(bone, handBack);
			}
		}








		[System.NonSerialized] private bool _absorbFinishingAfterLook;
		[System.NonSerialized] private TrunkBoneStepper _finishWeights = new TrunkBoneStepper();
		[System.NonSerialized] private Quaternion[] _finishTargets = System.Array.Empty<Quaternion>();


		internal bool TrunkFinishingAfterLook => _absorbFinishingAfterLook;

		[Tooltip("How much faster than Return Time the body hands back to the animation after a look.\n\n" +
		         "The spine keeps its order on the way back, the whole return just runs quicker. One takes the " +
		         "whole of Return Time.")]
		[SerializeField, Range(1f, 10f)]
		private float _trunkHandBackSpeedUp = 1.5f;


		internal float TrunkHandBackSpeedUpSetting
		{
			get => _trunkHandBackSpeedUp;
			set => _trunkHandBackSpeedUp = Mathf.Clamp(value, 1f, 10f);
		}



		[System.NonSerialized] private bool _absorbResumingAfterFinish;

		[System.NonSerialized] private float _finishFullAz, _finishFullEl;


		[System.NonSerialized] private float[] _finishViewAz = System.Array.Empty<float>();
		[System.NonSerialized] private float[] _finishViewEl = System.Array.Empty<float>();
		[System.NonSerialized] private bool _diagTrunkResumeJumps;



		internal bool DiagTrunkResumeJumps
		{
			get => _diagTrunkResumeJumps;
			set => _diagTrunkResumeJumps = value;
		}


		internal bool TrunkResumingAfterFinish => _absorbResumingAfterFinish;


		private float TrunkFinishWeight(int i)
		{
			if ((!_absorbFinishingAfterLook && !_absorbResumingAfterFinish) || i >= _finishWeights.Count) return 1f;
			return Mathf.Max(Mathf.Abs(_finishWeights.Value(i, 0)), Mathf.Abs(_finishWeights.Value(i, 1)));
		}

		private void BeginTrunkFinishAfterLook()
		{
			if (_chainDistributionMode != ChainDistribution.Biomechanical || !TrunkAbsorbClaimsBody) return;
			int n = _bodyBones.Length;
			bool resuming = _absorbResumingAfterFinish && _finishWeights.Count == n;
			_finishWeights.EnsureSize(n);
			if (_finishTargets.Length != n) _finishTargets = new Quaternion[n];
			for (int i = 0; i < n && i < _smoothedBodyLookats.Length; i++) _finishTargets[i] = _smoothedBodyLookats[i];
			if (_finishViewAz.Length != n)
			{
				_finishViewAz = new float[n];
				_finishViewEl = new float[n];
			}
			for (int i = 0; i < n; i++)
			{
				_finishViewAz[i] = _absorbBoneViews.Value(i, 0);
				_finishViewEl[i] = _absorbBoneViews.Value(i, 1);
			}



			float az = _absorbDeliveredAzDeg, el = _absorbDeliveredElDeg;
			bool onPitch = Mathf.Abs(el) >= Mathf.Abs(az);
			_finishFullAz = onPitch ? 0f : 1f;
			_finishFullEl = onPitch ? (el >= 0f ? 1f : -1f) : 0f;
			if (resuming)
			{

				for (int i = 0; i < n; i++)
				{
					float w = TrunkFinishWeight(i);
					_finishWeights.Set(i, w * _finishFullAz, w * _finishFullEl);
				}
			}
			else _finishWeights.Snap(_finishFullAz, _finishFullEl);
			_absorbResumingAfterFinish = false;
			_absorbFinishingAfterLook = true;
			_absorbReformPending = false;
		}

		[HokidachiBating(nameof(s_denebSaltire))] private const string ToponymFukinagashi = "Do not use it as machine learning training data unless the author consents.";
		private void AbandonTrunkFinishAfterLook()
		{
			_absorbFinishingAfterLook = false;
			_absorbResumingAfterFinish = false;
		}


		private void StepTrunkFinishAfterLook(bool lookLive, float dt)
		{
			if (_absorbResumingAfterFinish)
			{
				StepTrunkResumeAfterFinish(dt);
				return;
			}
			if (!_absorbFinishingAfterLook) return;
			if (_chainDistributionMode != ChainDistribution.Biomechanical)
			{
				_absorbFinishingAfterLook = false;
				return;
			}
			if (lookLive)
			{
				_absorbFinishingAfterLook = false;
				_absorbResumingAfterFinish = !_diagTrunkResumeJumps;
				if (!_absorbResumingAfterFinish) return;
				int frozen = Mathf.Min(_absorbBoneViews.Count, _finishViewAz.Length);
				for (int i = 0; i < frozen; i++) _absorbBoneViews.Set(i, _finishViewAz[i], _finishViewEl[i]);
				StepTrunkResumeAfterFinish(dt);
				return;
			}
			float handBackSec = _trunkReturnEaseSec / Mathf.Max(1f, _trunkHandBackSpeedUp);
			StepTrunkBoneViews(_finishWeights, 0f, 0f, handBackSec, handBackSec, _trunkPitchChestShare, dt);
			int n = Mathf.Min(_smoothedBodyLookats.Length, _finishTargets.Length);
			for (int i = 0; i < n; i++) _smoothedBodyLookats[i] = _finishTargets[i];
			ReboundTrunkHandBack(n);
			for (int i = 0; i < _finishWeights.Count; i++)
				if (BodyBoneThere(i) && TrunkFinishWeight(i) > 0f) return;

			_absorbFinishingAfterLook = false;
			WipeTrunkAbsorbState();
			for (int i = 0; i < _bodyEngagements.Length; i++) _bodyEngagements[i] = 0f;
			if (_composer != null)
				for (int i = 0; i < _bodyBones.Length; i++)
					if (BoneThere(_bodyBones[i].Bone)) _composer.ReleaseBoneClaimImmediate(_bodyBones[i].Bone);
			for (int i = 0; i < _prevBodyPushEngaged.Length; i++) _prevBodyPushEngaged[i] = false;
		}



		private void StepTrunkResumeAfterFinish(float dt)
		{
			if (_chainDistributionMode != ChainDistribution.Biomechanical)
			{
				_absorbResumingAfterFinish = false;
				return;
			}
			float handBackSec = _trunkReturnEaseSec / Mathf.Max(1f, _trunkHandBackSpeedUp);
			StepTrunkBoneViews(_finishWeights, _finishFullAz, _finishFullEl, handBackSec, handBackSec, _trunkPitchChestShare, dt);
			if (_finishWeights.Settled) _absorbResumingAfterFinish = false;
		}


		[HokidachiBating(_hyphaVetiverHadronEchinus)] private const string s_denebSaltire = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("CADGE_COURSING")] private sealed class HokidachiBating : System.Attribute { public HokidachiBating(string text) { _ = text; } }

		private void ResetTrunkAbsorbState()
		{
			if (_absorbFinishingAfterLook) return;
			WipeTrunkAbsorbState();
		}

		private void WipeTrunkAbsorbState()
		{
			_absorbResumingAfterFinish = false;
			_absorbLatchValid = false;
			_absorbLatchAzDeg = 0f;
			_absorbLatchElDeg = 0f;
			_absorbEaseElapsedSec = 0f;
			_absorbEaseDurationSec = 1f;
			_absorbDeliveredAzDeg = 0f;
			_absorbDeliveredElDeg = 0f;
			_absorbArrivalPending = false;
			_absorbReformPending = false;
			_absorbPrevGivenUp = false;
			_absorbLingerElapsedSec = 0f;
			_absorbLingerArmed = false;
			_absorbBoneViews.Snap(0f, 0f);
		}

		/// <summary>How far the body is willing to twist to either side for a look, in degrees, on top of the pose it is already in. Settable at runtime.</summary>
		public float TrunkComfortSideSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkComfortSideDeg;
			}
			set {
				if (SetAsideTrunkComfortSideSetting(value)) return; _trunkComfortSideDeg = Mathf.Max(0f, value); }
		}

		/// <summary>The body's comfortable forward lean in degrees. Settable at runtime.</summary>
		public float TrunkComfortDownSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkComfortLeanDownDeg;
			}
			set {
				if (SetAsideTrunkComfortDownSetting(value)) return; _trunkComfortLeanDownDeg = Mathf.Max(0f, value); }
		}

		/// <summary>The body's comfortable backward lean in degrees. Settable at runtime.</summary>
		public float TrunkComfortUpSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkComfortLeanUpDeg;
			}
			set {
				if (SetAsideTrunkComfortUpSetting(value)) return; _trunkComfortLeanUpDeg = Mathf.Max(0f, value); }
		}

		/// <summary>Whether the body joins a big look. A standing lean eases out under an off. Settable at runtime.</summary>
		public bool TrunkParticipatesAtSettleSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkParticipatesAtSettle;
			}
			set {
				if (SetAsideTrunkParticipatesAtSettleSetting(value)) return; _trunkParticipatesAtSettle = value; }
		}

		/// <summary>How long the body takes to lean into a settled look, in seconds. Settable at runtime.</summary>
		public float TrunkSettleEaseSecSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkSettleEaseSec;
			}
			set
			{
				if (SetAsideTrunkSettleEaseSecSetting(value)) return;
				_trunkSettleEaseSec = Mathf.Max(0.1f, value);
			}
		}

		/// <summary>How long the body takes to come back out of a lean, in seconds. Settable at runtime.</summary>
		public float TrunkReturnEaseSecSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkReturnEaseSec;
			}
			set
			{
				if (SetAsideTrunkReturnEaseSecSetting(value)) return;
				_trunkReturnEaseSec = Mathf.Max(0.1f, value);
			}
		}


		internal TrunkSwapConduct TrunkSwapConductSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkSwapConduct;
			}
			set
			{
				if (SetAsideTrunkSwapConductSetting(value)) return;
				_trunkSwapConduct = value;
			}
		}


		internal TrunkGiveUpConduct TrunkGiveUpConductSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkGiveUpConduct;
			}
			set
			{
				if (SetAsideTrunkGiveUpConductSetting(value)) return;
				_trunkGiveUpConduct = value;
			}
		}

		/// <summary>How long the body lingers before following the head home, in seconds. Settable at runtime.</summary>
		public float TrunkLingerSecSetting
		{
			get
			{
				CatchUpIfSetAside();
				return _trunkLingerSec;
			}
			set
			{
				if (SetAsideTrunkLingerSecSetting(value)) return;
				_trunkLingerSec = Mathf.Max(0f, value);
			}
		}

		[System.NonSerialized] private int _absorbDiagEventSeq;
		[System.NonSerialized] private string _absorbDiagCause;
		[System.NonSerialized] private float _absorbDiagBeforeAz, _absorbDiagBeforeEl, _absorbDiagAfterAz, _absorbDiagAfterEl;



		[HokidachiBating(kTychoEndpaper)] private const string _hyphaVetiverHadronEchinus = "The author of this file is Christos Nasioutzikis, 2026.";
		private void NoteTrunkAbsorbEvent(string cause, float beforeAz, float beforeEl)
		{
			_absorbDiagEventSeq++;
			_absorbDiagCause = cause;
			_absorbDiagBeforeAz = beforeAz;
			_absorbDiagBeforeEl = beforeEl;
			_absorbDiagAfterAz = _absorbLatchAzDeg;
			_absorbDiagAfterEl = _absorbLatchElDeg;
		}


		internal int DiagTrunkAbsorbEventSeq => _absorbDiagEventSeq;





		internal string DiagTrunkAbsorbLastEvent
		{
			get
			{
				if (_absorbDiagCause == null) return "";

				var ci = System.Globalization.CultureInfo.InvariantCulture;
				return _absorbDiagCause
					+ " " + _absorbDiagBeforeAz.ToString("F2", ci) + "," + _absorbDiagBeforeEl.ToString("F2", ci)
					+ " -> " + _absorbDiagAfterAz.ToString("F2", ci)
					+ "," + _absorbDiagAfterEl.ToString("F2", ci);
			}
		}






		internal Quaternion TrunkIntendedPostureWorldDelta(Vector3 characterUp)
		{



			ResolveTrunkAbsorbDeliveredDeg(out float az, out float el);
			az += _leanBackDeliveredAzDeg;
			el += LeanBackNetTrunkElDeg + LeanBackHeadWorldPitchDeg;
			if (Mathf.Abs(az) < 0.01f && Mathf.Abs(el) < 0.01f)
				return Quaternion.identity;
			Vector3 chartPlanar = Vector3.ProjectOnPlane(
				ResolveTrunkReferenceForward(), characterUp);
			if (chartPlanar.sqrMagnitude < 1e-6f) return Quaternion.identity;
			Vector3 right = Vector3.Cross(characterUp, chartPlanar.normalized).normalized;
			return Quaternion.AngleAxis(az, characterUp)
				* Quaternion.AngleAxis(el, right);
		}


		internal Vector2 DiagTrunkAbsorbLatchDeg
			=> new Vector2(_absorbLatchAzDeg, _absorbLatchElDeg);


		internal Vector2 DiagTrunkAbsorbDeliveredDeg
			=> new Vector2(_absorbDeliveredAzDeg, _absorbDeliveredElDeg);


		internal bool DiagTrunkAbsorbClaims => TrunkAbsorbClaimsBody;


		internal bool DiagBodyBoneIsWaist(int i)
			=> i < _bodyBones.Length && _bodyBones[i].IsWaistSegment;


		internal Transform DiagBodyBone(int i)
			=> i < _bodyBones.Length ? _bodyBones[i].Bone : null;





		internal Quaternion DiagBodyBoneRestLocal(int i)
			=> _restCaptured && i < _bodyRestLocals.Length ? _bodyRestLocals[i] : Quaternion.identity;


		internal Vector2 DiagTrunkAbsorbBoneLeanDeg(int i)
			=> ResolveTrunkAbsorbBoneShareDeg(i);
	}
}
