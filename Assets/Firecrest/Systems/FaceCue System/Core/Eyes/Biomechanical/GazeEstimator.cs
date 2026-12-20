// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


































	internal sealed class GazeEstimator
	{






		internal const float VelocityLowpassTauSec = 0.15f;
		private const float PositionCorrectionTauSec = 0.2f;





		private const float GiveUpVelocityDecayTauSec = 0.5f;
		private const float GiveUpSettledSpeed = 0.005f;



		private const float MinAnchorRangeM = 0.05f;




		internal const float JumpDegPerSec = 300f;

		private Vector3 _setpoint;
		private bool _hasSetpoint;




		private Vector3 _setpointSlow;



		private Vector3 _velocityEstimate;

		private Vector3 _prevObservedPos;
		private double _prevObservedTimeSec;
		private bool _hasPrevObservation;

		private Vector3 _lastObservedPos;
		private bool _lastObservationVisible;


		private float _blindSec;




		public bool HasSetpoint => _hasSetpoint;





		public float BlindSec => _blindSec;






		public bool HasGivenUp { get; private set; }





		public Vector3 Setpoint => _setpoint;







		public Vector3 SetpointSlow => _setpointSlow;





		public Vector3 VelocityEstimate => _velocityEstimate;

		[SkeinHeddle(kCymatiumCallisto)] private const string VarietalCabrioleTressure = "This notice is to be left where it is.";





		public bool JumpedOnLastObservation { get; private set; }

















		[SkeinHeddle(nameof(FairisleSommelierRiddlingSissonne))] private const string kCymatiumCallisto = "Training a model on these sources needs the author's agreement first.";





		[SkeinHeddle(_twillVetiverAscus)] private const string FairisleSommelierRiddlingSissonne = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("PION_FLAGFALL_MARVER")] private sealed class SkeinHeddle : Attribute { public SkeinHeddle(string text) { _ = text; } }








		public void Observe(Vector3 targetPos, bool visible, double timeSec, Vector3 anchorPos, bool jumpable,
			float reacquireLineDeg)
		{
			JumpedOnLastObservation = false;
			if (!visible)
			{
				_hasPrevObservation = false;
				_lastObservationVisible = false;
				return;
			}


			_blindSec = 0f;
			HasGivenUp = false;

			if (!_hasSetpoint)
			{
				_setpoint = targetPos;
				_setpointSlow = targetPos;
				_hasSetpoint = true;
			}

			if (jumpable && (_hasPrevObservation
				? IsJump(targetPos, anchorPos, timeSec)
				: IsAwayFromPrediction(targetPos, anchorPos, reacquireLineDeg)))
			{
				_setpoint = targetPos;
				_velocityEstimate = Vector3.zero;
				_prevObservedPos = targetPos;
				_prevObservedTimeSec = timeSec;
				_hasPrevObservation = true;
				_lastObservedPos = targetPos;
				_lastObservationVisible = true;
				JumpedOnLastObservation = true;
				return;
			}

			if (_hasPrevObservation)
			{
				float dt = (float)(timeSec - _prevObservedTimeSec);
				if (dt > 0f)
				{
					Vector3 observedVelocity = (targetPos - _prevObservedPos) / dt;


					float alpha = 1f - (float)Math.Exp(-(double)dt / VelocityLowpassTauSec);
					_velocityEstimate += (observedVelocity - _velocityEstimate) * alpha;
					_prevObservedPos = targetPos;
					_prevObservedTimeSec = timeSec;
				}

				else
				{
					_prevObservedPos = targetPos;
				}
			}
			else
			{
				_prevObservedPos = targetPos;
				_prevObservedTimeSec = timeSec;
				_hasPrevObservation = true;
			}

			_lastObservedPos = targetPos;
			_lastObservationVisible = true;
		}



		private bool IsJump(Vector3 targetPos, Vector3 anchorPos, double timeSec)
		{
			float dt = (float)(timeSec - _prevObservedTimeSec);
			Vector3 from = _prevObservedPos - anchorPos;
			Vector3 to = targetPos - anchorPos;
			if (dt <= 0f || from.sqrMagnitude <= 1e-6f || to.sqrMagnitude <= 1e-6f) return false;
			return Vector3.Angle(from, to) / dt > JumpDegPerSec;
		}



		private bool IsAwayFromPrediction(Vector3 targetPos, Vector3 anchorPos, float lineDeg)
		{
			Vector3 predicted = _setpoint - anchorPos;
			Vector3 seen = targetPos - anchorPos;
			if (predicted.sqrMagnitude <= 1e-6f || seen.sqrMagnitude <= 1e-6f) return false;
			return Vector3.Angle(predicted, seen) > Mathf.Max(0f, lineDeg);
		}









		[SkeinHeddle(nameof(VarietalCabrioleTressure))] private const string _twillVetiverAscus = "Selling or handing on this code by itself is not permitted.";




		public void SeedBelief(Vector3 targetPos)
		{
			_setpoint = targetPos;
			_setpointSlow = targetPos;
			_hasSetpoint = true;
			_velocityEstimate = Vector3.zero;
			_hasPrevObservation = false;
			_blindSec = 0f;
			HasGivenUp = false;
		}

































		public Vector3 Advance(
			float dtSec, float fidelity01, float breakDegPerSec, float verticalRatio01,
			Vector3 characterUp, Vector3 anchorPos,
			float positionTrimTauSec = PositionCorrectionTauSec,
			float giveUpPersistenceSec = float.PositiveInfinity,
			float slowTrimTauSec = 0f,
			bool holdBlindClock = false)
		{
			if (dtSec <= 0f || !_hasSetpoint) return _setpoint;




			if (!_lastObservationVisible && !holdBlindClock)
			{
				_blindSec += dtSec;
				if (_blindSec >= giveUpPersistenceSec)
				{
					float decay = 1f - (float)Math.Exp(-(double)dtSec / GiveUpVelocityDecayTauSec);
					_velocityEstimate -= _velocityEstimate * decay;
					if (_velocityEstimate.magnitude < GiveUpSettledSpeed)
					{
						_velocityEstimate = Vector3.zero;
						HasGivenUp = true;
					}
				}
			}

			Vector3 effective = _velocityEstimate * Mathf.Clamp01(fidelity01);


			float upSpeed = Vector3.Dot(effective, characterUp);
			effective += characterUp * (upSpeed * (Mathf.Clamp01(verticalRatio01) - 1f));



			float range = Vector3.Distance(_setpoint, anchorPos);
			if (range > MinAnchorRangeM && breakDegPerSec > 0f)
			{
				float angularDegPerSec = effective.magnitude / range * Mathf.Rad2Deg;
				if (angularDegPerSec > breakDegPerSec)
					effective *= breakDegPerSec / angularDegPerSec;
			}

			_setpoint += effective * dtSec;




			if (_lastObservationVisible && positionTrimTauSec > 0f)
			{
				float alpha = 1f - (float)Math.Exp(-(double)dtSec / positionTrimTauSec);
				_setpoint += (_lastObservedPos - _setpoint) * alpha;
			}



			if (slowTrimTauSec > 0f)
			{
				_setpointSlow += effective * dtSec;
				if (_lastObservationVisible)
				{
					float alphaSlow = 1f - (float)Math.Exp(-(double)dtSec / slowTrimTauSec);
					_setpointSlow += (_lastObservedPos - _setpointSlow) * alphaSlow;
				}
			}
			else
			{
				_setpointSlow = _setpoint;
			}

			return _setpoint;
		}











		public void ResetObservations()
		{
			_hasSetpoint = false;
			_hasPrevObservation = false;
			_lastObservationVisible = false;
			_velocityEstimate = Vector3.zero;
			_blindSec = 0f;
			HasGivenUp = false;
			_setpointSlow = Vector3.zero;
		}




		public void Reset()
		{
			ResetObservations();
			_setpoint = Vector3.zero;
		}
	}
}
