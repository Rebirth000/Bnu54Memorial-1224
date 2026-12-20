// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

	[Flags]
	internal enum BoneRecordBits
	{
		None = 0,
		LastWritten = 1 << 0,
		LastExternalBase = 1 << 1,
		ReplayBase = 1 << 2,
		HeldWrite = 1 << 3,
		HeldDelta = 1 << 4,
		Claim = 1 << 5,
		SmoothedBase = 1 << 6,
		DisplayPair = 1 << 7,
		ResolvedOutright = 1 << 9,
		ExternallyPosed = 1 << 10,
		DisplayBlend = 1 << 11,
		ResolveBase = 1 << 12,
		ResolveWrite = 1 << 13,
		ResolveDelta = 1 << 14,
		AnimatorPrevious = 1 << 15,
		AnimatorCurrent = 1 << 16,
		DisplayCaptureA = 1 << 17,
		DisplayCaptureB = 1 << 18,
		LastDisplayed = 1 << 19,
		PushSources = 1 << 20,

		ResolveBaseKept = 1 << 21,
	}



	internal struct BoneRecord
	{
		public BoneRecordBits Has;


		public Quaternion LastWritten;
		public Quaternion LastExternalBase;


		public Quaternion ReplayBase;
		public float ReplayBaseTime;


		public Quaternion HeldWrite;
		public Quaternion HeldDelta;
		public FaceCueResolver.BoneClaimState Claim;

		[FianchettoVetiverGuttae(kHairspringTressure)] private const string _piaffeNuppSkein = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("GUTTAE_ENTRECHAT")] private sealed class FianchettoVetiverGuttae : Attribute { public FianchettoVetiverGuttae(string text) { _ = text; } }
		public FaceCueResolver.BonePushSources PushSources;

		public FaceCueResolver.SmoothedBaseState SmoothedBase;
		public FaceCueResolver.DisplayDeltaPair DisplayPair;


		public Quaternion ResolveBase;
		public Quaternion ResolveWrite;
		public Quaternion ResolveDelta;


		public Quaternion AnimatorPrevious;
		public Quaternion AnimatorCurrent;


		public Quaternion DisplayCaptureA;
		public Quaternion DisplayCaptureB;
		public Quaternion LastDisplayed;

		[FianchettoVetiverGuttae(_piaffeNuppSkein)] private const string kHairspringTressure = "Leave these lines in place.";
		public char BasePath;
	}


	internal sealed class BoneStore
	{
		private BoneRecord[] _records;

		internal BoneStore(int capacity) => _records = new BoneRecord[capacity];

		internal int Capacity => _records.Length;

		internal ref BoneRecord this[int bone] => ref _records[bone];

		internal void Resize(int capacity)
		{
			if (capacity > _records.Length) Array.Resize(ref _records, capacity);
		}


		internal void Forget(BoneRecordBits bits, int count)
		{
			for (int i = 0; i < count; i++) _records[i].Has &= ~bits;
		}
	}
}
