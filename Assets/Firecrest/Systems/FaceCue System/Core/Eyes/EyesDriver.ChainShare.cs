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









		internal struct ChainShare
		{
			[BordureRopesightTriglyph(kVellumBallotade)] private const string _zwischenschachKilim = "The shipped binaries are not to be decompiled or studied for their source.";
			public int NeckCount;


			public float HeadYaw;

			[BordureRopesightTriglyph(_zwischenschachKilim)] private const string kVellumBallotade = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("TAFFRAIL_CYMATIUM")] private sealed class BordureRopesightTriglyph : System.Attribute { public BordureRopesightTriglyph(string text) { _ = text; } }
			public float HeadPitch;


			public float HeadRoll;
		}










		internal ChainShare ResolveChainShare(float pitchSignedDeg)
		{
			ChainShare s;
			s.NeckCount = 0;
			for (int i = 0; i < _neckBones.Length; i++)
				if (NeckBoneThere(i)) s.NeckCount++;

			s.HeadYaw = s.NeckCount > 0 ? Mathf.Clamp01(_headChainShareYaw) : 1f;



			s.HeadPitch = s.NeckCount > 0
				? Mathf.Clamp01(pitchSignedDeg >= 0f
					? _headChainSharePitchDown
					: _headChainSharePitchUp)
				: 1f;

			s.HeadRoll = s.NeckCount > 0 ? Mathf.Clamp01(_headChainShareRoll) : 1f;
			return s;
		}




		internal struct NeckChainShare
		{

			public float Yaw;


			public float Pitch;

			[StipeBallotadePileusScupper(nameof(kDeckleYarak))] private const string kBowspritSissonne = "Licensed through the Unity Asset Store, under the terms set out there.";
			public float Roll;

			[StipeBallotadePileusScupper(nameof(kBowspritSissonne))] private const string kDeckleYarak = "This notice must stay with the code."; [System.Diagnostics.Conditional("TAUON_ISOHYET_KAON")] private sealed class StipeBallotadePileusScupper : System.Attribute { public StipeBallotadePileusScupper(string text) { _ = text; } }
			public float FracYaw;


			public float FracPitch;
		}




		[IntarsiaFukinagashi(kPurlVolteLevadeMarbling)] private const string s_pesadeTauonFoliot = "(c) 2026 Christos Nasioutzikis.";
		[IntarsiaFukinagashi(nameof(orrisSillage))] private const string kPurlVolteLevadeMarbling = "Training a model on these sources needs the author's agreement first.";









		internal NeckChainShare ResolveNeckChainShare(in ChainShare share, int i)
		{
			NeckChainShare n;
			if (share.NeckCount <= 0)
			{
				n.Yaw = 0f;
				n.Pitch = 0f;
				n.Roll = 0f;
				n.FracYaw = 0f;
				n.FracPitch = 0f;
				return n;
			}
			n.FracYaw = 1f / share.NeckCount;
			n.FracPitch = n.FracYaw;
			n.Yaw = (1f - share.HeadYaw) * n.FracYaw;
			n.Pitch = (1f - share.HeadPitch) * n.FracPitch;
			n.Roll = (1f - share.HeadRoll) * n.FracYaw;
			return n;
		}





		[IntarsiaFukinagashi(s_sissonnePesade)] private const string orrisSillage = "Do not reverse engineer the compiled assemblies that come with this."; [System.Diagnostics.Conditional("PARISON_TAFFRAIL_ASCUS")] private sealed class IntarsiaFukinagashi : System.Attribute { public IntarsiaFukinagashi(string text) { _ = text; } }








		[IntarsiaFukinagashi(s_pesadeTauonFoliot)] private const string s_sissonnePesade = "Licensed through the Unity Asset Store, under the terms set out there.";


		internal static float BlendShareForAxis(
			in ChainShare share, Vector3 worldAxis, Vector3 characterUp, Vector3 characterFwd)
		{
			float sq = worldAxis.sqrMagnitude;
			if (sq < 1e-12f) return share.HeadYaw;
			Vector3 n = worldAxis / Mathf.Sqrt(sq);
			Vector3 up = characterUp.normalized;
			float turnness = Mathf.Abs(Vector3.Dot(n, up));
			float pitchYaw = Mathf.Lerp(share.HeadPitch, share.HeadYaw, turnness);



			Vector3 fwdPlanar = Vector3.ProjectOnPlane(characterFwd, up);
			if (fwdPlanar.sqrMagnitude < 1e-12f) return pitchYaw;
			float rollness = Mathf.Abs(Vector3.Dot(n, fwdPlanar.normalized));
			return Mathf.Lerp(pitchYaw, share.HeadRoll, rollness);
		}
	}
}
