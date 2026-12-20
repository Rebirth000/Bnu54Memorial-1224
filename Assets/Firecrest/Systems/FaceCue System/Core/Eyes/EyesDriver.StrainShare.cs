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
		[SerializeField] private GazeStrainSettings _strainShare = new GazeStrainSettings();

		[System.NonSerialized] private GazeStrainClock _strainClock;
		[System.NonSerialized] private GazeStrainPlan _strainPlan;
		[System.NonSerialized] private GazeStrainPlan _strainHeadPlan;
		[System.NonSerialized] private float _strainGazeNormal = -1f;
		[System.NonSerialized] private float _strainHeadNormal = -1f;
		[System.NonSerialized] private float _strainLastLookAz;
		[System.NonSerialized] private float _strainLastLookEl;
		[System.NonSerialized] private float _strainWearPrice;


		private const float StrainTrunkRetargetDeg = 2f;

		private const float StrainEyeDownCapabilityMarginDeg = 5f;

		internal GazeStrainSettings StrainShareSettings
		{
			get => _strainShare;
			set => _strainShare = value;
		}

		internal GazeStrainPlan DiagStrainPlan => _strainPlan;
		internal GazeStrainPlan DiagStrainHeadPlan => _strainHeadPlan;
		internal GazeStrainClock DiagStrainClock => _strainClock;
		internal float DiagStrainWearPrice => _strainWearPrice;

		[QuartoPurlPompadourCassiopeia(nameof(_escutcheonPurlRemuage))] private const string BewitCreanceGuttae = "This notice is to be left where it is.";
		private float BiomechanicalSustainFinishSec => _strainShare.HeadFinishSec;


		private const float StrainSettleSecMax = 5f;

		[QuartoPurlPompadourCassiopeia(nameof(BewitCreanceGuttae))] private const string _escutcheonPurlRemuage = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("KETTLESTITCH_BALLONNE")] private sealed class QuartoPurlPompadourCassiopeia : System.Attribute { public QuartoPurlPompadourCassiopeia(string text) { _ = text; } }

		internal void ResolveEffectiveSettling(out LookSettling settling, out float settleDelaySec, out float settleTimeSec)
		{
			settling = _strainShare.Settling;
			settleDelaySec = _strainShare.SettleDelaySec;
			settleTimeSec = _strainShare.SettleTimeSec;
			if (ResolveBrainForSources() == null) return;

			LookStyle style = _brain.CurrentLookStyle;
			if (style.Settling.HasValue && IsDefinedSettling(style.Settling.Value)) settling = style.Settling.Value;
			if (style.SettleDelay.HasValue && !float.IsNaN(style.SettleDelay.Value))
				settleDelaySec = Mathf.Clamp(style.SettleDelay.Value, 0f, StrainSettleSecMax);
			if (style.SettleTime.HasValue && !float.IsNaN(style.SettleTime.Value))
				settleTimeSec = Mathf.Clamp(style.SettleTime.Value, 0f, StrainSettleSecMax);
		}

		private static bool IsDefinedSettling(LookSettling settling)
			=> settling == LookSettling.StraightIn || settling == LookSettling.LandShortAndSettle
			   || settling == LookSettling.LandShortAndStay;


		private static float ResolveStrainDriveStep(float dischargeStep, float toPlanDeg, float movementAlpha)
		{
			float drive = toPlanDeg * movementAlpha;
			return Mathf.Abs(drive) > Mathf.Abs(dischargeStep) ? drive : dischargeStep;
		}

		private void ResetStrainShare()
		{
			_strainClock = default;
			_strainPlan = default;
			_strainHeadPlan = default;
			_strainGazeNormal = -1f;
			_strainHeadNormal = -1f;
			_strainLastLookAz = 0f;
			_strainLastLookEl = 0f;
			_strainWearPrice = 0f;
		}

		private void ResolveStrainShareDemand(float dt, ref float headAz, ref float headEl, ref float eyeAz, ref float eyeEl)
		{
			float leanAz = _absorbDeliveredAzDeg, leanEl = _absorbDeliveredElDeg;
			float lookAz = eyeAz + leanAz, lookEl = eyeEl + leanEl;

			ResolveEffectiveSettling(out LookSettling settling, out float settleDelaySec, out float settleTimeSec);
			_strainClock.Step(_strainShare, settling, settleDelaySec, settleTimeSec, dt,
				_biomechanicalModeFast && _biomechanicalShiftClassFast,
				_biomechanicalLastErrMagDeg, _strainWearPrice, lookEl >= 0f,
				new GazeStrainTrio(_biomechanicalRetreatSideSec, _biomechanicalRetreatDownSec, _biomechanicalRetreatUpSec),
				_biomechanicalReleaseLatched,
				_strainShare.ComfortOn && _biomechanicalComfortPolicy == BiomechanicalComfortPolicy.Retreat);
			_strainClock.Resolve(_strainShare, out GazeStrainPrices prices);
			ResolveStrainSetup(prices, out GazeStrainSetup setup);

			GazeStrainShare.SolveLook(ref setup, _strainClock, EffectiveLookBalance,
				EffectiveLookBalanceTiring, lookAz, lookEl, ref _strainGazeNormal, out _strainPlan, out _strainWearPrice);
			eyeAz -= _strainPlan.OffAz;
			eyeEl -= _strainPlan.OffEl;




			float headLookAz = headAz + leanAz, headLookEl = headEl + leanEl;
			if (!(_biomechanicalModeFast && _biomechanicalShiftClassFast))
			{
				headLookAz = _strainLastLookAz;
				headLookEl = _strainLastLookEl;
			}
			_strainLastLookAz = lookAz;
			_strainLastLookEl = lookEl;
			if (Mathf.Abs(headLookAz - lookAz) < 0.01f && Mathf.Abs(headLookEl - lookEl) < 0.01f)
			{
				_strainHeadPlan = _strainPlan;
				_strainHeadNormal = _strainGazeNormal;
			}
			else GazeStrainShare.Solve(setup, headLookAz, headLookEl, ref _strainHeadNormal, out _strainHeadPlan);
			headAz = _strainHeadPlan.HeadAz;
			headEl = _strainHeadPlan.HeadEl;



			if (_biomechanicalEyeSaturated && !(_biomechanicalModeFast && _biomechanicalShiftClassFast)
				&& _biomechanicalEyePlantAz != null
				&& Mathf.Abs(_biomechanicalEyePlantAz.AngleDeg) - Mathf.Abs(_strainPlan.EyeAz) > setup.Ranges.EyeComfort.Side)
				headAz = headLookAz;

			StepStrainShareTrunk();
		}

		private void ResolveStrainSetup(in GazeStrainPrices prices, out GazeStrainSetup setup)
		{
			GazeStrainSettings s = _strainShare;
			ResolveBiomechanicalCervicalEnvelope(out float capAz, out float capDown, out float capUp);
			float cmdSide = EffectiveEyeCommandYawDeg;
			float cmdDown = EffectiveEyeCommandPitchDownDeg;
			float cmdUp = EffectiveEyeCommandPitchUpDeg;

			setup = default;
			setup.Prices = prices;
			setup.PeripheryCurve = s.PeripheryCurve;
			setup.Ranges.HeadComfort = new GazeStrainTrio(s.HeadYawComfortDeg,
				_biomechanicalHeadComfortPitchDownDeg, _biomechanicalHeadComfortPitchUpDeg);
			setup.Ranges.HeadCapability = _biomechanicalComfortPolicy == BiomechanicalComfortPolicy.LimitInsideComfort
				? setup.Ranges.HeadComfort
				: new GazeStrainTrio(capAz, capDown, capUp);

			setup.Ranges.EyeComfort = new GazeStrainTrio(0.5f * cmdSide, cmdDown, 0.5f * cmdUp);
			setup.Ranges.EyeCapability = new GazeStrainTrio(cmdSide, cmdDown + StrainEyeDownCapabilityMarginDeg, cmdUp);
			setup.Ranges.Periphery = new GazeStrainTrio(_biomechanicalPeripheralVisionHorizontalDeg,
				_biomechanicalPeripheralVisionDownDeg, _biomechanicalPeripheralVisionUpDeg);

			if (_trunkParticipatesAtSettle)
			{
				ResolveTrunkComfortEnvelope(out float side, out float down, out float up);
				ResolveTrunkCapabilityEnvelope(out float trunkCapSide, out float trunkCapDown, out float trunkCapUp);
				setup.Ranges.TrunkComfort = new GazeStrainTrio(side, down, up);
				setup.Ranges.TrunkCapability = new GazeStrainTrio(trunkCapSide, trunkCapDown, trunkCapUp);
			}

			setup.HeadJoin = new GazeStrainTrio(
				GazeStrainShare.ResolveHeadJoin(_biomechanicalStartThresholdYawDeg, setup.Ranges.EyeComfort.Side, s.Movement.EyeCost.Side),
				GazeStrainShare.ResolveHeadJoin(_biomechanicalStartThresholdGoingDownDeg, setup.Ranges.EyeComfort.Down, s.Movement.EyeCost.Down),
				GazeStrainShare.ResolveHeadJoin(_biomechanicalStartThresholdGoingUpDeg, setup.Ranges.EyeComfort.Up, s.Movement.EyeCost.Up));
			setup.HeadEarlyShare = s.HeadEarlyShare;
			setup.SmallLookEyeCostSide = s.Movement.EyeCost.Side;
			setup.EyeCostFadeFromDeg = _biomechanicalStartThresholdYawDeg;
			setup.EyeCostFadeToDeg = 2f * _biomechanicalStartThresholdYawDeg;
		}


		private void StepStrainShareTrunk()
		{
			if (_absorbReformPending) return;
			if (_biomechanicalEstimator != null && _biomechanicalEstimator.HasGivenUp) return;
			float wantAz = 0f, wantEl = 0f;
			if (_reachHasDemand && !_biomechanicalRestLookActive)
			{
				wantAz = _strainPlan.TrunkAz;
				wantEl = _strainPlan.TrunkEl;
			}
			float gap = Mathf.Max(Mathf.Abs(wantAz - _absorbLatchAzDeg), Mathf.Abs(wantEl - _absorbLatchElDeg));
			if (gap < TrunkRelatchMinDeg) return;
			if (_absorbArrivalPending && gap < StrainTrunkRetargetDeg) return;
			float beforeAz = _absorbLatchAzDeg, beforeEl = _absorbLatchElDeg;
			bool easingOff = Mathf.Abs(wantAz) <= Mathf.Abs(beforeAz) && Mathf.Abs(wantEl) <= Mathf.Abs(beforeEl);
			RetargetTrunkAbsorb(wantAz, wantEl, easingOff ? _trunkReturnEaseSec : _trunkSettleEaseSec);
			NoteTrunkAbsorbEvent("strain-share", beforeAz, beforeEl);
		}
	}
}
