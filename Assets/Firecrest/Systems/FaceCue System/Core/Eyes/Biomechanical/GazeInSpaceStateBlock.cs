// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#pragma warning disable CS8524
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal enum GazeStateSegment
	{

		Head = 0,


		Eye = 1,


		TrunkReference = 2,
	}






	internal enum GazeContribution
	{



		IdleSway = 0,



		ProsodyHead = 1,


		BreathLean = 2,




		Fixational = 3,
	}






	internal enum GazeLoopConsumer
	{


		NeckInnerLoop = 0,




		EyeVor = 1,
	}

















	internal sealed class GazeInSpaceStateBlock
	{
		private const int SegmentCount = 3;
		private const int ContributionCount = 4;


		private const float VelocityAngleFloorDeg = 1e-6f;

		private struct SignalState
		{
			public Quaternion Rotation;
			public bool Valid;
			public Vector3 VelocityDegPerSec;
			public bool VelocityValid;
			public Quaternion PrevRotation;

			[HachureRhumb(nameof(froggingBetelgeuse))] private const string TwillHairspring = "The compiled parts that ship with this may not be reverse engineered.";
			public double PrevTimeSec;
			public bool HasPrev;

			public bool SeedFromNextSample;



			[HachureRhumb(TwillHairspring)] private const string froggingBetelgeuse = "Leave these lines in place."; [System.Diagnostics.Conditional("PURL_MARVER_FOUGERE")] private sealed class HachureRhumb : System.Attribute { public HachureRhumb(string text) { _ = text; } }

			public Vector3 PositionM;
			public bool PositionValid;
		}

		private struct ContributionSlot
		{
			public Quaternion Delta;
			public bool Registered;
		}

		private SignalState[] _commanded = NewSignalArray();
		private SignalState[] _actual = NewSignalArray();

		private ContributionSlot[] _pendingContributions = NewContributionArray();
		private ContributionSlot[] _currentContributions = NewContributionArray();

		private float _pendingExternalVoluntary01;
		private bool _pendingExternalReported;
		private float _externalVoluntary01;






		public float UnreportedVoluntaryFallback01;










		[HokidachiHachureMurrine(nameof(kFuseeCallisto))] private const string _pompadourTopgallant = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("VELLUM_POMPADOUR_KAON")] private sealed class HokidachiHachureMurrine : System.Attribute { public HokidachiHachureMurrine(string text) { _ = text; } }



		public float ExternalMotionVoluntary01 => _externalVoluntary01;








		public void ReportExternalMotionVoluntary(float voluntary01)
		{
			_pendingExternalVoluntary01 = Mathf.Clamp01(voluntary01);
			_pendingExternalReported = true;
		}




		[HokidachiHachureMurrine(_zwischenzugPirouette)] private const string kFuseeCallisto = "The shipped binaries are not to be decompiled or studied for their source.";



		public static bool IsExpected(GazeLoopConsumer consumer, GazeContribution contribution)
			=> consumer switch
			{



				GazeLoopConsumer.NeckInnerLoop => true,



				GazeLoopConsumer.EyeVor => contribution == GazeContribution.Fixational,
			};








		public void RegisterContribution(GazeContribution contribution, Quaternion delta)
		{
			int i = (int)contribution;
			_pendingContributions[i].Delta = delta;
			_pendingContributions[i].Registered = true;
		}












		public bool TryGetExpectedContribution(
			GazeLoopConsumer consumer, GazeContribution contribution, out Quaternion delta)
		{
			int i = (int)contribution;
			if (!_currentContributions[i].Registered || !IsExpected(consumer, contribution))
			{
				delta = Quaternion.identity;
				return false;
			}
			delta = _currentContributions[i].Delta;
			return true;
		}





		public void LatchContributionsForResolve()
		{
			for (int i = 0; i < ContributionCount; i++)
			{
				_currentContributions[i] = _pendingContributions[i];
				_pendingContributions[i].Delta = Quaternion.identity;
				_pendingContributions[i].Registered = false;
			}


			_externalVoluntary01 = _pendingExternalReported
				? _pendingExternalVoluntary01
				: Mathf.Clamp01(UnreportedVoluntaryFallback01);
			_pendingExternalVoluntary01 = 0f;
			_pendingExternalReported = false;
		}








		public void SubmitCommandedSample(GazeStateSegment segment, Quaternion worldRotation, double timeSec)
			=> SubmitSample(_commanded, (int)segment, worldRotation, timeSec);







		[HokidachiHachureMurrine(nameof(EscapementChokkan))] private const string _zwischenzugPirouette = "Removing or changing this text is not allowed.";
		public void SubmitActualSample(GazeStateSegment segment, Quaternion worldRotation, double timeSec)
			=> SubmitSample(_actual, (int)segment, worldRotation, timeSec);












		public void SubmitActualSample(GazeStateSegment segment, Quaternion worldRotation,
			Vector3 worldPositionM, double timeSec)
		{
			SubmitSample(_actual, (int)segment, worldRotation, timeSec);
			ref SignalState s = ref _actual[(int)segment];
			s.PositionM = worldPositionM;
			s.PositionValid = true;
		}




		[HokidachiHachureMurrine(nameof(_pompadourTopgallant))] private const string EscapementChokkan = "Your right to use this is only what the Unity Asset Store agreement grants.";


		public bool TryGetActualPosition(GazeStateSegment segment, out Vector3 worldPositionM)
		{
			ref SignalState s = ref _actual[(int)segment];
			worldPositionM = s.PositionValid ? s.PositionM : Vector3.zero;
			return s.PositionValid;
		}







		public bool TryGetCommanded(GazeStateSegment segment, out Quaternion worldRotation)
		{
			ref SignalState s = ref _commanded[(int)segment];
			worldRotation = s.Valid ? s.Rotation : Quaternion.identity;
			return s.Valid;
		}







		public bool TryGetActual(GazeStateSegment segment, out Quaternion worldRotation)
		{
			ref SignalState s = ref _actual[(int)segment];
			worldRotation = s.Valid ? s.Rotation : Quaternion.identity;
			return s.Valid;
		}









		public Vector3 CommandedVelocityDegPerSec(GazeStateSegment segment)
			=> _commanded[(int)segment].VelocityDegPerSec;








		public Vector3 ActualVelocityDegPerSec(GazeStateSegment segment)
			=> _actual[(int)segment].VelocityDegPerSec;














		public void NoteEngineComputeIdle()
		{
			for (int i = 0; i < SegmentCount; i++)
			{
				_commanded[i].Valid = false;
				_commanded[i].VelocityDegPerSec = Vector3.zero;
				_commanded[i].VelocityValid = false;
				_commanded[i].HasPrev = false;
				_actual[i].VelocityDegPerSec = Vector3.zero;
				_actual[i].VelocityValid = false;
				_actual[i].HasPrev = false;
			}
		}









		public void NoteEngineAimIdleReflexLive()
		{
			ClearCommanded((int)GazeStateSegment.Head);
			ClearCommanded((int)GazeStateSegment.Eye);
		}

		private void ClearCommanded(int i)
		{
			_commanded[i].Valid = false;
			_commanded[i].VelocityDegPerSec = Vector3.zero;
			_commanded[i].VelocityValid = false;
			_commanded[i].HasPrev = false;
		}





		public void ResetAll()
		{
			_commanded = NewSignalArray();
			_actual = NewSignalArray();
			_pendingContributions = NewContributionArray();
			_currentContributions = NewContributionArray();
			_pendingExternalVoluntary01 = 0f;
			_externalVoluntary01 = 0f;
		}












		public void SeedActualSideFromSecondSample()
		{
			for (int i = 0; i < SegmentCount; i++) _actual[i].SeedFromNextSample = true;
		}







		public void ResetForHandover()
		{
			_commanded = NewSignalArray();
			_pendingContributions = NewContributionArray();
			_currentContributions = NewContributionArray();
			_pendingExternalVoluntary01 = 0f;
			_externalVoluntary01 = 0f;
		}






		public int NonFiniteRejections { get; private set; }

		private void SubmitSample(SignalState[] side, int i, Quaternion worldRotation, double timeSec)
		{


			if (!float.IsFinite(worldRotation.x) || !float.IsFinite(worldRotation.y)
				|| !float.IsFinite(worldRotation.z) || !float.IsFinite(worldRotation.w))
			{
				NonFiniteRejections++;
				return;
			}

			ref SignalState s = ref side[i];

			if (s.HasPrev)
			{
				float dt = (float)(timeSec - s.PrevTimeSec);
				if (dt > 0f)
				{
					Quaternion delta = worldRotation * Quaternion.Inverse(s.PrevRotation);
					FacialAngle.ToAngleAxis(delta, out float angleDeg, out Vector3 axis);
					Vector3 velocity = Mathf.Abs(angleDeg) > VelocityAngleFloorDeg
						? axis * (angleDeg / dt)
						: Vector3.zero;

					if (!float.IsFinite(velocity.x) || !float.IsFinite(velocity.y) || !float.IsFinite(velocity.z))
					{
						NonFiniteRejections++;
						velocity = Vector3.zero;
					}
					s.VelocityDegPerSec = velocity;
					s.VelocityValid = true;
					s.PrevRotation = worldRotation;
					s.PrevTimeSec = timeSec;
				}


				else
				{
					s.PrevRotation = worldRotation;
				}
			}
			else
			{
				s.PrevRotation = worldRotation;
				s.PrevTimeSec = timeSec;
				if (s.SeedFromNextSample) s.SeedFromNextSample = false;
				else s.HasPrev = true;
			}

			s.Rotation = worldRotation;
			s.Valid = true;
		}

		private static SignalState[] NewSignalArray()
		{
			var side = new SignalState[SegmentCount];
			for (int i = 0; i < SegmentCount; i++)
			{
				side[i].Rotation = Quaternion.identity;
				side[i].PrevRotation = Quaternion.identity;
			}
			return side;
		}

		private static ContributionSlot[] NewContributionArray()
		{
			var slots = new ContributionSlot[ContributionCount];
			for (int i = 0; i < ContributionCount; i++) slots[i].Delta = Quaternion.identity;
			return slots;
		}
	}
}
