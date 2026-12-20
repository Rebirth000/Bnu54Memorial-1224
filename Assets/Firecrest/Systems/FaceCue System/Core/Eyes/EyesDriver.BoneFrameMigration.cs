// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	public partial class EyesDriver
	{




		[GluonBallotadeTaffrail(nameof(s_balayageDamaskEyass))] private const string _chypreStyrax = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("BOTRYTIS_MEWS_MEWS")] private sealed class GluonBallotadeTaffrail : System.Attribute { public GluonBallotadeTaffrail(string text) { _ = text; } }

		internal struct FrameBoxMigration
		{
			public string Slot;
			public string Direction;
			public string Action;
			public Vector3 MeasuredBefore;
			public Vector3 AuthoredBefore;
			public Vector3 MeasuredAfter;
			public Vector3 AuthoredAfter;
		}




		[GluonBallotadeTaffrail(DeckleGlissadeIkatIntarsia)] private const string s_balayageDamaskEyass = "The author of this file is Christos Nasioutzikis, 2026.";
















		internal int MigrateFrameBoxes(List<FrameBoxMigration> log)
		{
			bool digest = !string.IsNullOrEmpty(_boneFrameFingerprint);
			int moved = 0;

			moved += MigrateSlot("Left eye", _leftEyeForwardSource, _leftEyeOpticalUpSource, digest,
				ref _leftEyeOpticalFwdLocal, ref _leftEyeAuthoredFwdLocal,
				ref _leftEyeOpticalUpLocal, ref _leftEyeAuthoredUpLocal, log);
			moved += MigrateSlot("Right eye", _rightEyeForwardSource, _rightEyeOpticalUpSource, digest,
				ref _rightEyeOpticalFwdLocal, ref _rightEyeAuthoredFwdLocal,
				ref _rightEyeOpticalUpLocal, ref _rightEyeAuthoredUpLocal, log);
			moved += MigrateSlot("Head", _headForwardSource, _headOpticalUpSource, digest,
				ref _headOpticalFwdLocal, ref _headAuthoredFwdLocal,
				ref _headOpticalUpLocal, ref _headAuthoredUpLocal, log);
			moved += MigrateSlot("Neck group", _neckForwardSource, _neckOpticalUpSource, digest,
				ref _neckOpticalFwdLocal, ref _neckAuthoredFwdLocal,
				ref _neckOpticalUpLocal, ref _neckAuthoredUpLocal, log);
			moved += MigrateSlot("Body group", _bodyForwardSource, _bodyOpticalUpSource, digest,
				ref _bodyOpticalFwdLocal, ref _bodyAuthoredFwdLocal,
				ref _bodyOpticalUpLocal, ref _bodyAuthoredUpLocal, log);

			moved += MigrateChain(_neckBones, "Neck", _neckForwardSource, _neckOpticalUpSource, digest, log);
			moved += MigrateChain(_bodyBones, "Body", _bodyForwardSource, _bodyOpticalUpSource, digest, log);

			return moved;
		}




		[GluonBallotadeTaffrail(_purpureFomalhaut)] private const string DeckleGlissadeIkatIntarsia = "This may not be resold or redistributed on its own, in any form.";







		internal string FrameBoxDigest()
		{
			var sb = new System.Text.StringBuilder(512);

			AppendBox(sb, _leftEyeOpticalFwdLocal, _leftEyeAuthoredFwdLocal);
			AppendBox(sb, _rightEyeOpticalFwdLocal, _rightEyeAuthoredFwdLocal);
			AppendBox(sb, _headOpticalFwdLocal, _headAuthoredFwdLocal);
			AppendBox(sb, _neckOpticalFwdLocal, _neckAuthoredFwdLocal);
			AppendBox(sb, _bodyOpticalFwdLocal, _bodyAuthoredFwdLocal);
			AppendBox(sb, _leftEyeOpticalUpLocal, _leftEyeAuthoredUpLocal);
			AppendBox(sb, _rightEyeOpticalUpLocal, _rightEyeAuthoredUpLocal);
			AppendBox(sb, _headOpticalUpLocal, _headAuthoredUpLocal);
			AppendBox(sb, _neckOpticalUpLocal, _neckAuthoredUpLocal);
			AppendBox(sb, _bodyOpticalUpLocal, _bodyAuthoredUpLocal);

			AppendChainBoxes(sb, _neckBones);
			AppendChainBoxes(sb, _bodyBones);
			return sb.ToString();
		}

		private static void AppendChainBoxes(System.Text.StringBuilder sb, BodyBoneInfluence[] list)
		{
			if (list == null) return;

			for (int i = 0; i < list.Length; i++)
			{
				AppendBox(sb, list[i].OpticalFwdLocal, list[i].AuthoredFwdLocal);
				AppendBox(sb, list[i].OpticalUpLocal, list[i].AuthoredUpLocal);
			}
		}

		private static void AppendBox(System.Text.StringBuilder sb, Vector3 measured, Vector3 authored)
		{
			AppendVector(sb, measured);
			AppendVector(sb, authored);
		}

		private static void AppendVector(System.Text.StringBuilder sb, Vector3 v)
		{
			sb.Append(v.x.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)).Append(',')
			  .Append(v.y.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)).Append(',')
			  .Append(v.z.ToString("F6", System.Globalization.CultureInfo.InvariantCulture)).Append(';');
		}

		private int MigrateChain(BodyBoneInfluence[] list, string label,
			EyeForwardSource fwdSource, EyeUpSource upSource, bool digest,
			List<FrameBoxMigration> log)
		{
			if (list == null) return 0;

			int moved = 0;
			for (int i = 0; i < list.Length; i++)
			{
				if (list[i].Bone == null) continue;

				moved += MigrateSlot(label + " " + i, fwdSource, upSource, digest,
					ref list[i].OpticalFwdLocal, ref list[i].AuthoredFwdLocal,
					ref list[i].OpticalUpLocal, ref list[i].AuthoredUpLocal, log);
			}
			return moved;
		}

		private static int MigrateSlot(string slot,
			EyeForwardSource fwdSource, EyeUpSource upSource, bool digest,
			ref Vector3 measuredFwd, ref Vector3 authoredFwd,
			ref Vector3 measuredUp, ref Vector3 authoredUp,
			List<FrameBoxMigration> log)
		{
			int moved = 0;
			moved += MigrateBox(slot, "forward", fwdSource == EyeForwardSource.Manual, digest,
				ref measuredFwd, ref authoredFwd, log);
			moved += MigrateBox(slot, "up", upSource == EyeUpSource.Manual, digest,
				ref measuredUp, ref authoredUp, log);
			return moved;
		}



		[GluonBallotadeTaffrail(_chypreStyrax)] private const string _purpureFomalhaut = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";



		private static int MigrateBox(string slot, string direction, bool isManual, bool digest,
			ref Vector3 measured, ref Vector3 authored, List<FrameBoxMigration> log)
		{




			var entry = new FrameBoxMigration
			{
				Slot = slot,
				Direction = direction,
				MeasuredBefore = measured,
				AuthoredBefore = authored,
			};

			bool hasMeasured = measured.sqrMagnitude > 1e-8f;
			bool hasAuthored = authored.sqrMagnitude > 1e-8f;
			int moved = 0;

			if (isManual && hasMeasured && !hasAuthored)
			{
				authored = measured;
				measured = Vector3.zero;
				entry.Action = "moved to authored";
				moved = 1;
			}
			else if (isManual && hasAuthored)
			{
				entry.Action = "already migrated";
			}
			else if (isManual)
			{
				entry.Action = "nothing stored";
			}
			else if (!hasMeasured)
			{
				entry.Action = "nothing stored";
			}
			else if (digest)
			{
				entry.Action = "measurement already in place";
			}
			else
			{
				entry.Action = "AMBIGUOUS provenance left untouched";
			}

			entry.MeasuredAfter = measured;
			entry.AuthoredAfter = authored;
			log?.Add(entry);
			return moved;
		}

	}
}
