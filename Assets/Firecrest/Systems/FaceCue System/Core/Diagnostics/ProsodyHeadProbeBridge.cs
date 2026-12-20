// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal struct ProsodyHeadUpstreamSample
	{
		public Transform HeadBone;
		public float Dt;
		public float Energy;
		public float PitchTargetRaw;
		public float SmoothPitchPre;
		public float SmoothPitchPost;
		public float LastEnergyForYawPre;
		public float LastEnergyForYawPost;
		public float YawTargetPre;
		public float YawTargetPost;
		public float SmoothYawPre;
		public float SmoothYawPost;
		public float ClampedPitch;
		public float ClampedYaw;


		public Quaternion PushedQuat;
	}





	internal struct ProsodyHeadComposerSnapshot
	{
		public Quaternion BoneCurrent;
		public char BasePosePath;
		public Quaternion BasePoseUsed;
		public Quaternion LastWrittenObserved;
	}




	internal interface IProsodyHeadProbe
	{

		void RecordUpstream(in ProsodyHeadUpstreamSample sample);


		bool TryRecordSnapshot(Transform bone, in ProsodyHeadComposerSnapshot snapshot);


		bool TryRecordResolve(Transform bone, Quaternion resolvedRotation);
	}




	internal interface IProsodyHeadStepSource
	{

		bool TakeStep(object motion);


		void Fill(object motion, ref ProsodyHeadUpstreamSample sample);
	}





	internal static class ProsodyHeadProbeBridge
	{
		public static IProsodyHeadProbe Active { get; set; }


		public static IProsodyHeadStepSource StepSource { get; set; }
	}
}
#endif
