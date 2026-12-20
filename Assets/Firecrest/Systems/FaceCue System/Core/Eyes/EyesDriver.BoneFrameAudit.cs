// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
















	public partial class EyesDriver
	{
		private const float FrameAuditOkDeg = 5f;
		private const float FrameAuditBrokenDeg = 45f;



		private const float FrameAuditOffBindDeg = 0.5f;






		private const float FrameAuditClampUpDeg = 15f;






		private const float FrameAuditFwdDisagreeDeg = 1f;

		private struct BoneFrameRow
		{
			public string Rig;
			public int RigInstanceId;
			public bool RigActive;
			public string Engine;
			public string PostResolve;

			public string Slot;
			public string BoneName;
			public string ForwardSource;
			public bool ForwardCaptured;
			public string FrameRung;
			public Vector3 ResolvedFwd;

			public Vector3 WouldDetectFwd;
			public float FwdDisagreementDeg;
			public bool StaleGradeable;
			public float AuthoredVsMeasuredDeg;
			public bool OverrideGradeable;
			public float OffBindDeg;
			public bool OffBindKnown;
			public float ParentOffBindDeg;
			public bool ParentOffBindKnown;
			public bool BindChainResolved;
			public bool SkipsDrivenAncestor;
			public float ClampUpToCharacterUpDeg;
			public bool ClampUpGradeable;

			public Vector3 DerivedUp;
			public Vector3 RawAnatomicalUp;
			public Vector3 ProjectedAnatomicalUp;
			public float DivergenceDeg;

			public Vector3 CharacterUp;
			public string CharacterUpBranch;

			public string ClampUpSource;
			public Vector3 ResolvedClampUp;
			public bool ClampUpKnown;

			public Vector3 RollUp;
			public string RollUpSource;

			public Quaternion RestLocal;
			public Quaternion ParentBindWorld;
			public bool RestFrameKnown;

			public string RestProvenance;
			public bool Gradeable;
			public string SkipReason;
		}










		[ContextMenu("Audit Bone Frames")]
		internal void AuditBoneFrames()
		{
			if (SetAsideAuditBoneFrames()) return;
			AuditBoneFramesInScene();
		}











		internal static void AuditBoneFramesInScene()
		{

#if UNITY_6000_6_OR_NEWER
			var drivers = new List<EyesDriver>(FindObjectsByType<EyesDriver>(FindObjectsInactive.Include));
#elif UNITY_2022_2_OR_NEWER
			var drivers = new List<EyesDriver>(
				FindObjectsByType<EyesDriver>(FindObjectsInactive.Include, FindObjectsSortMode.None));
#else
			var drivers = new List<EyesDriver>(FindObjectsOfType<EyesDriver>(true));
#endif
			if (drivers.Count == 0)
			{
				Debug.LogWarning("[FrameAudit] No EyesDriver in the open scene. This survey measures "
					+ "scene instances, so it needs a scene with characters in it.");
				return;
			}



			drivers.Sort((a, b) =>
			{
				int byName = string.CompareOrdinal(a.gameObject.name, b.gameObject.name);
				return byName != 0 ? byName : a.GetInstanceKey().CompareTo(b.GetInstanceKey());
			});

			var rows = new List<BoneFrameRow>();
			foreach (EyesDriver d in drivers)
				if (d != null) d.CollectBoneFrameRows(rows);

			int broken = 0, suspect = 0, skipped = 0, ungradeable = 0;
			int untrusted = 0, groupRung = 0, axisRung = 0;
			int staleGraded = 0, stale = 0, overrideGraded = 0, overridden = 0;
			int offBind = 0, clampUpGraded = 0, clampUpWrong = 0;
			foreach (BoneFrameRow r in rows)
			{
				string v = BoneFrameVerdict(r);
				if (v == "NO FRAME") skipped++;
				else if (v == "UNGRADEABLE") ungradeable++;
				else if (v == "BROKEN") broken++;
				else if (v == "SUSPECT") suspect++;

				if (ResolvesOffGroupRung(r)) groupRung++;
				if (ResolvesOffAxisRung(r)) axisRung++;



				if (r.StaleGradeable) { staleGraded++; if (ForwardIsStale(r)) stale++; }
				if (r.OverrideGradeable) { overrideGraded++; if (ForwardIsOverridden(r)) overridden++; }

				if (r.SkipReason == null && !r.BindChainResolved) untrusted++;

				if (r.ClampUpGradeable)
				{
					clampUpGraded++;
					if (r.ClampUpToCharacterUpDeg > FrameAuditClampUpDeg) clampUpWrong++;
				}




				if ((r.OffBindKnown && r.OffBindDeg > FrameAuditOffBindDeg)
					|| (r.ParentOffBindKnown && r.ParentOffBindDeg > FrameAuditOffBindDeg)) offBind++;
			}

			string path = WriteBoneFrameReport(rows, drivers.Count,
				broken, suspect, skipped, ungradeable, untrusted, groupRung, axisRung,
				staleGraded, stale, overrideGraded, overridden);
			string summary = "[FrameAudit] " + rows.Count + " slots across " + drivers.Count
				+ " characters: " + broken + " broken, " + suspect + " suspect, "
				+ ungradeable + " ungradeable (no rest anchor), " + skipped + " skipped."


				+ "\n  Frame rungs: " + (rows.Count - groupRung - axisRung) + " row(s) on their own "
				+ "captured frame, " + groupRung + " fell back to the group's vector, "
				+ axisRung + " to the snapped axis."
				+ "\n  Forward stale, the stored vector no longer matches the rig: "
				+ (staleGraded == 0
					? "NOTHING GRADED. No row reads a stored vector of its own with a rest anchor "
					  + "behind it, so this run says nothing about staleness."
					: stale + " of " + staleGraded + " graded row(s) exceed "
					  + FrameAuditFwdDisagreeDeg.ToString("0.0", CultureInfo.InvariantCulture) + " deg.")
				+ "\n  Forward overridden, the authored box differs from the measured one: "
				+ (overrideGraded == 0
					? "NOTHING GRADED. No slot holds both a measurement and a hand-typed vector, so "
					  + "there is no override anywhere to compare."
					: overridden + " of " + overrideGraded + " graded row(s) exceed "
					  + FrameAuditFwdDisagreeDeg.ToString("0.0", CultureInfo.InvariantCulture)
					  + " deg. An override is a choice, not a fault.")
				+ (untrusted > 0 ? "\n  " + untrusted + " row(s) have a level in their bind walk with "
					+ "no rest anchor, so that level falls back to its live pose and the would-detect "
					+ "column is exact only while the rig sits at bind." : "")


				+ "\n  Gate 1, Detected resolves to character up at rest: "
				+ (clampUpGraded == 0
					? "NOTHING GRADED. No row is on Detected, at bind and outside the neck, so this "
					  + "run says nothing about the clamp frame."
					: clampUpWrong + " of " + clampUpGraded + " graded row(s) exceed "
					  + FrameAuditClampUpDeg.ToString("0.#", CultureInfo.InvariantCulture)
					  + " deg. Neck rows are excluded, a gravity bias of 1 returns world up whatever "
					  + "the source was so they cannot fail this.")
				+ "\n  " + offBind + " row(s) sit more than "
				+ FrameAuditOffBindDeg.ToString("0.0", CultureInfo.InvariantCulture)
				+ " deg off bind on the bone or its parent."
				+ (offBind == 0 ? " Nothing in the scene is posed, so this run cannot tell a "
					+ "pose-independent measurement from a pose-dependent one." : "")
				+ "\n  " + path;


			if (broken > 0 || ungradeable > 0 || stale > 0 || clampUpWrong > 0)
				Debug.LogWarning(summary, drivers[0]);
			else Debug.Log(summary, drivers[0]);
		}

		private void CollectBoneFrameRows(List<BoneFrameRow> rows)
		{


			ResolveEngineAncestors();

			Vector3 characterUp = ResolveCharacterUp();
			string branch = CharacterUpBranchName();
			string rig = gameObject.name;
			int id = gameObject.GetInstanceKey();
			bool active = gameObject.activeInHierarchy;
			string engine = _chainDistributionMode.ToString();
			string postResolve = _eyePostResolveStrategy.ToString();








			Vector3 EyeRollUp(OpticalFrame frame)
				=> _eyeRollFromWorldUp ? frame.UpLocal : Vector3.zero;






			string RollUpLabel(EyeUpSource source, Vector3 measured, Vector3 authored)
			{
				if (!_eyeRollFromWorldUp) return "bind roll";
				if (source == EyeUpSource.Axis) return "Derived";
				return StoredBoxFor(source, measured, authored).sqrMagnitude > 1e-8f
					? (source == EyeUpSource.Manual ? "Authored" : "Measured")
					: "Derived";
			}

			void Add(string slot, Transform bone, Vector3 resolvedFwd,
				Vector3 measuredFwd, Vector3 authoredFwd,
				EyeForwardSource fwdSource, EyeClampUpSource upSource, BoneFrameRung rung,
				Vector3 rollUp, string rollUpSource)
			{
				rows.Add(BuildBoneFrameRow(rig, id, active, engine, postResolve, slot, bone,
					resolvedFwd, measuredFwd, authoredFwd, fwdSource, upSource,
					characterUp, branch, rung, rollUp, rollUpSource));
			}

			void AddSlot(string slot, Transform bone, Vector3 resolvedFwd,
				Vector3 measuredFwd, Vector3 authoredFwd,
				EyeForwardSource fwdSource, EyeClampUpSource upSource,
				Vector3 rollUp, string rollUpSource)
			{
				Add(slot, bone, resolvedFwd, measuredFwd, authoredFwd, fwdSource, upSource,
					SlotFrameRung(fwdSource, StoredBoxFor(fwdSource, measuredFwd, authoredFwd)),
					rollUp, rollUpSource);
			}

			AddSlot("Left eye", _leftEyeBone, LeftEyeOpticalFwd,
				_leftEyeOpticalFwdLocal, _leftEyeAuthoredFwdLocal,
				_leftEyeForwardSource, _leftEyeUpSource,
				EyeRollUp(LeftEyeOpticalFrame),
				RollUpLabel(_leftEyeOpticalUpSource, _leftEyeOpticalUpLocal, _leftEyeAuthoredUpLocal));
			AddSlot("Right eye", _rightEyeBone, RightEyeOpticalFwd,
				_rightEyeOpticalFwdLocal, _rightEyeAuthoredFwdLocal,
				_rightEyeForwardSource, _rightEyeUpSource,
				EyeRollUp(RightEyeOpticalFrame),
				RollUpLabel(_rightEyeOpticalUpSource, _rightEyeOpticalUpLocal, _rightEyeAuthoredUpLocal));
			AddSlot("Head", _headBone, HeadOpticalFwd,
				_headOpticalFwdLocal, _headAuthoredFwdLocal,
				_headForwardSource, _headUpSource, Vector3.zero, "bind roll");






			for (int i = 0; i < _neckBones.Length; i++)
			{
				NeckOpticalFrameAt(i, out Vector3 neckFwd, out _, out BoneFrameRung neckRung);
				Add("Neck " + i, _neckBones[i].Bone, neckFwd,
					_neckBones[i].OpticalFwdLocal, _neckBones[i].AuthoredFwdLocal,
					_neckForwardSource, _neckUpSource, neckRung, Vector3.zero, "bind roll");
			}
			for (int i = 0; i < _bodyBones.Length; i++)
			{
				BodyOpticalFrameAt(i, out Vector3 bodyFwd, out _, out BoneFrameRung bodyRung);
				Add("Body " + i, _bodyBones[i].Bone, bodyFwd,
					_bodyBones[i].OpticalFwdLocal, _bodyBones[i].AuthoredFwdLocal,
					_bodyForwardSource, _bodyUpSource, bodyRung, Vector3.zero, "bind roll");
			}
		}




		private string CharacterUpBranchName()
		{
			if (CharacterUpReferenceThere) return "upReference";
			if (_brain != null && _brain.CharacterRoot != null) return "brainCharacterRoot";
			return "driverTransform";
		}

		private BoneFrameRow BuildBoneFrameRow(
			string rig, int rigId, bool rigActive, string engine, string postResolve,
			string slot, Transform bone, Vector3 resolvedFwd,
			Vector3 measuredFwd, Vector3 authoredFwd,
			EyeForwardSource fwdSource, EyeClampUpSource upSource,
			Vector3 characterUp, string characterUpBranch, BoneFrameRung rung,
			Vector3 rollUp, string rollUpSource)
		{
			Vector3 storedFwd = StoredBoxFor(fwdSource, measuredFwd, authoredFwd);
			var row = new BoneFrameRow
			{
				Rig = rig,
				RigInstanceId = rigId,
				RigActive = rigActive,
				Engine = engine,
				PostResolve = postResolve,
				Slot = slot,
				BoneName = bone != null ? bone.name : "-",
				ForwardSource = bone != null ? fwdSource.ToString() : "-",
				FrameRung = bone != null ? rung.ToString() : "-",
				ClampUpSource = bone != null ? upSource.ToString() : "-",
				CharacterUp = characterUp,
				CharacterUpBranch = characterUpBranch,
				DivergenceDeg = float.NaN,
				RestProvenance = "-",
			};



			if (bone == null)
			{
				row.SkipReason = "no bone assigned";
				return row;
			}

			row.ForwardCaptured = storedFwd.sqrMagnitude > 1e-8f;
			row.ResolvedFwd = resolvedFwd;
			row.DerivedUp = EyesGazeMath.CanonicalLocalUp(resolvedFwd);






			row.RollUp = rollUp;
			row.RollUpSource = rollUpSource;




			bool restResolved = BoneRestUtil.TryResolveModelRest(bone, _restPoseSource, allowAvatar: true,
				out Quaternion authoredRest, out _, out BoneRestSource restSource);
			row.RestProvenance = restResolved ? restSource.ToString() : "livePoseFallback";
			row.Gradeable = restResolved;

			if (restResolved)
			{
				row.OffBindKnown = true;
				row.OffBindDeg = Quaternion.Angle(bone.localRotation, authoredRest);
			}














			row.WouldDetectFwd = CaptureOpticalFwd(bone, ResolveDetectionReference());

			if (bone.parent != null
				&& BoneRestUtil.TryResolveModelRest(bone.parent, _restPoseSource, allowAvatar: true,
					out Quaternion parentRest, out _, out _))
			{
				row.ParentOffBindKnown = true;
				row.ParentOffBindDeg = Quaternion.Angle(bone.parent.localRotation, parentRest);
			}




			row.BindChainResolved = BindChainRestsResolve(bone.parent);




			row.FwdDisagreementDeg = row.WouldDetectFwd.sqrMagnitude > 1e-8f
				? Vector3.Angle(resolvedFwd, row.WouldDetectFwd)
				: float.NaN;






			row.StaleGradeable = rung == BoneFrameRung.Own
				&& restResolved
				&& row.WouldDetectFwd.sqrMagnitude > 1e-8f;





			row.OverrideGradeable = measuredFwd.sqrMagnitude > 1e-8f
				&& authoredFwd.sqrMagnitude > 1e-8f;
			row.AuthoredVsMeasuredDeg = row.OverrideGradeable
				? Vector3.Angle(authoredFwd, measuredFwd)
				: float.NaN;








			Quaternion hierarchyParentRot = ParentWorldOrIdentity(bone);
			Transform ancestor = EngineAncestorFor(bone);
			Quaternion ancestorRot = ancestor != null ? ancestor.rotation : hierarchyParentRot;
			row.ResolvedClampUp = ResolveClampUp(bone, hierarchyParentRot, ancestorRot, characterUp);
			row.ClampUpKnown = true;




			row.SkipsDrivenAncestor = bone.parent != null && ancestor != null && bone.parent != ancestor;














			row.ClampUpGradeable = UpSourceFor(bone) == EyeClampUpSource.Detected
				&& ClampGravityBiasFor(bone) < 1f
				&& row.OffBindKnown && row.OffBindDeg <= FrameAuditOffBindDeg
				&& row.ParentOffBindKnown && row.ParentOffBindDeg <= FrameAuditOffBindDeg;
			row.ClampUpToCharacterUpDeg = row.ClampUpGradeable
				? Vector3.Angle(row.ResolvedClampUp, characterUp)
				: float.NaN;









			Quaternion restLocal = ResolveRestForCapture(bone);
			Quaternion parentBindWorld = BindWorldRotation(bone.parent);
			Vector3 rawAnatomical =
				Quaternion.Inverse(parentBindWorld * restLocal) * characterUp.normalized;
			row.RawAnatomicalUp = rawAnatomical;










			row.RestLocal = restLocal;
			row.ParentBindWorld = parentBindWorld;
			row.RestFrameKnown = true;



			Vector3 anatomical = Vector3.ProjectOnPlane(rawAnatomical, resolvedFwd);
			if (anatomical.sqrMagnitude < 1e-8f)
			{



				row.SkipReason = "up runs along the resolved forward ("
					+ Vector3.Angle(rawAnatomical, resolvedFwd).ToString("0.0", CultureInfo.InvariantCulture)
					+ " deg apart), so the forward is wrong, not the up";
				return row;
			}

			row.ProjectedAnatomicalUp = anatomical.normalized;
			row.DivergenceDeg = Vector3.Angle(row.DerivedUp, row.ProjectedAnatomicalUp);
			return row;
		}












		private static bool ForwardIsStale(BoneFrameRow r)
			=> r.StaleGradeable
				&& !float.IsNaN(r.FwdDisagreementDeg)
				&& r.FwdDisagreementDeg > FrameAuditFwdDisagreeDeg;



		private static bool ForwardIsOverridden(BoneFrameRow r)
			=> r.OverrideGradeable
				&& !float.IsNaN(r.AuthoredVsMeasuredDeg)
				&& r.AuthoredVsMeasuredDeg > FrameAuditFwdDisagreeDeg;





		private static bool ResolvesOffGroupRung(BoneFrameRow r) => r.FrameRung == "Group";


		private static bool ResolvesOffAxisRung(BoneFrameRow r) => r.FrameRung == "Axis";

		private static string BoneFrameVerdict(BoneFrameRow r)
		{
			if (r.SkipReason != null) return "NO FRAME";
			if (!r.Gradeable) return "UNGRADEABLE";
			if (r.DivergenceDeg > FrameAuditBrokenDeg) return "BROKEN";
			if (r.DivergenceDeg > FrameAuditOkDeg) return "SUSPECT";
			return "ok";
		}

		private static string WriteBoneFrameReport(List<BoneFrameRow> rows, int rigCount,
			int broken, int suspect, int skipped, int ungradeable, int untrusted,
			int groupRung, int axisRung,
			int staleGraded, int stale, int overrideGraded, int overridden)
		{
			var csv = new StringBuilder(1 << 16);
			csv.AppendLine("rig,rigInstanceId,rigActive,engine,postResolve,slot,bone,"
				+ "fwdSource,fwdCaptured,frameRung,resolvedFwdX,resolvedFwdY,resolvedFwdZ,"
				+ "wouldDetectFwdX,wouldDetectFwdY,wouldDetectFwdZ,fwdDisagreementDeg,"
				+ "staleGradeable,authoredVsMeasuredDeg,"
				+ "boneOffBindDeg,parentOffBindDeg,bindChainRestsResolved,skipsDrivenAncestor,"
				+ "clampUpToCharacterUpDeg,"
				+ "derivedUpX,derivedUpY,derivedUpZ,"
				+ "rawAnatomicalUpX,rawAnatomicalUpY,rawAnatomicalUpZ,"
				+ "projectedAnatomicalUpX,projectedAnatomicalUpY,projectedAnatomicalUpZ,divergenceDeg,"
				+ "characterUpX,characterUpY,characterUpZ,characterUpBranch,"
				+ "clampUpSource,resolvedClampUpX,resolvedClampUpY,resolvedClampUpZ,"
				+ "rollUpSource,rollUpX,rollUpY,rollUpZ,"
				+ "restProvenance,"
				+ "restLocalX,restLocalY,restLocalZ,restLocalW,"
				+ "parentBindWorldX,parentBindWorldY,parentBindWorldZ,parentBindWorldW,"
				+ "gradeable,verdict,skipReason");

			foreach (BoneFrameRow r in rows)
			{
				csv.Append(Q(r.Rig)).Append(',')
				   .Append(r.RigInstanceId).Append(',')
				   .Append(r.RigActive ? 1 : 0).Append(',')
				   .Append(r.Engine).Append(',')
				   .Append(r.PostResolve).Append(',')
				   .Append(Q(r.Slot)).Append(',')
				   .Append(Q(r.BoneName)).Append(',')
				   .Append(r.ForwardSource).Append(',')
				   .Append(r.ForwardCaptured ? 1 : 0).Append(',')
				   .Append(r.FrameRung).Append(',')
				   .Append(V3(r.ResolvedFwd)).Append(',')
				   .Append(V3(r.WouldDetectFwd)).Append(',')
				   .Append(float.IsNaN(r.FwdDisagreementDeg) ? "" : F(r.FwdDisagreementDeg)).Append(',')
				   .Append(r.StaleGradeable ? 1 : 0).Append(',')
				   .Append(float.IsNaN(r.AuthoredVsMeasuredDeg) ? "" : F(r.AuthoredVsMeasuredDeg)).Append(',')
				   .Append(r.OffBindKnown ? F(r.OffBindDeg) : "").Append(',')
				   .Append(r.ParentOffBindKnown ? F(r.ParentOffBindDeg) : "").Append(',')
				   .Append(r.BindChainResolved ? 1 : 0).Append(',')
				   .Append(r.SkipsDrivenAncestor ? 1 : 0).Append(',')
				   .Append(float.IsNaN(r.ClampUpToCharacterUpDeg) ? "" : F(r.ClampUpToCharacterUpDeg)).Append(',')
				   .Append(V3(r.DerivedUp)).Append(',')
				   .Append(V3(r.RawAnatomicalUp)).Append(',')
				   .Append(V3(r.ProjectedAnatomicalUp)).Append(',')
				   .Append(float.IsNaN(r.DivergenceDeg) ? "" : F(r.DivergenceDeg)).Append(',')
				   .Append(V3(r.CharacterUp)).Append(',')
				   .Append(r.CharacterUpBranch).Append(',')
				   .Append(r.ClampUpSource).Append(',')
				   .Append(r.ClampUpKnown ? V3(r.ResolvedClampUp) : ",,").Append(',')
				   .Append(r.RollUpSource).Append(',')
				   .Append(r.RollUp.sqrMagnitude > 1e-8f ? V3(r.RollUp) : ",,").Append(',')
				   .Append(r.RestProvenance).Append(',')
				   .Append(r.RestFrameKnown ? V4(r.RestLocal) : ",,,").Append(',')
				   .Append(r.RestFrameKnown ? V4(r.ParentBindWorld) : ",,,").Append(',')
				   .Append(r.Gradeable ? 1 : 0).Append(',')
				   .Append(BoneFrameVerdict(r)).Append(',')
				   .Append(Q(r.SkipReason)).AppendLine();
			}

			string dir = Path.Combine(Application.dataPath, "../Diagnostics/GazeShiftDynamics");
			Directory.CreateDirectory(dir);
			string stamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
			string csvPath = Path.GetFullPath(Path.Combine(dir, "bone_frame_audit_" + stamp + ".csv"));
			File.WriteAllText(csvPath, csv.ToString());

			WriteBoneFrameNote(dir, stamp, rows.Count, rigCount,
				broken, suspect, skipped, ungradeable, untrusted, groupRung, axisRung,
				staleGraded, stale, overrideGraded, overridden);
			return csvPath;
		}

		private static void WriteBoneFrameNote(string dir, string stamp, int rowCount, int rigCount,
			int broken, int suspect, int skipped, int ungradeable, int untrusted,
			int groupRung, int axisRung,
			int staleGraded, int stale, int overrideGraded, int overridden)
		{
			var sb = new StringBuilder(4096);
			sb.AppendLine("# Bone frame audit - is the derived up the anatomical up");
			sb.AppendLine();
			sb.AppendLine("Rows are in the companion CSV of the same timestamp. One row per driven bone.");
			sb.AppendLine();
			sb.AppendLine("## Read this before reading a verdict");
			sb.AppendLine();
			sb.AppendLine("**`divergenceDeg` is blind to a reversed forward, and always was.**");
			sb.AppendLine("`CanonicalLocalUp(-f)` is identically `CanonicalLocalUp(f)`: negating the forward");
			sb.AppendLine("negates both the dot product and the vector it scales, so the derived up is");
			sb.AppendLine("unchanged. The projection that squares the anatomical up to the forward is");
			sb.AppendLine("invariant to the plane normal's sign too, and the raw anatomical up never touches");
			sb.AppendLine("the forward at all. So a bone aimed by a forward pointing out of its own back");
			sb.AppendLine("reads `divergenceDeg = 0.000000, ok` on the up columns, correctly, while being");
			sb.AppendLine("comprehensively wrong.");
			sb.AppendLine();
			sb.AppendLine("**`fwdDisagreementDeg` is the column that sees it.** It is the angle between the");
			sb.AppendLine("forward this row resolved and the one a fresh detect would return. Grade the");
			sb.AppendLine("forward first, then the up.");
			sb.AppendLine();
			sb.AppendLine("⚠ **The forward's health is reported as two COUNTS in the console, never as a");
			sb.AppendLine("verdict.** The verdict column answers one question, whether this bone's derived up");
			sb.AppendLine("matches its anatomy, and a verdict returns the first thing it matches. A forward");
			sb.AppendLine("finding placed in that column short-circuits and hides a BROKEN row underneath it.");
			sb.AppendLine("Each count prints its own denominator, so a check that graded nothing cannot read");
			sb.AppendLine("the same as one that graded everything and found nothing.");
			sb.AppendLine();
			sb.AppendLine("**STALE** is the dangerous one: the row reads a stored vector of its OWN and the");
			sb.AppendLine("rig no longer agrees with it, which is a character re-rigged or re-exported under");
			sb.AppendLine("a frame captured from the old skeleton. Graded only on the `Own` rung with a rest");
			sb.AppendLine("anchor behind it. A `Group` row disagrees by construction and an `Axis` row has no");
			sb.AppendLine("stored answer to be stale, so neither is counted.");
			sb.AppendLine();
			sb.AppendLine("**OVERRIDDEN** is `authoredVsMeasuredDeg`, the angle between a slot's two stored");
			sb.AppendLine("boxes, graded wherever both hold something. An author who types a vector meant to,");
			sb.AppendLine("so it is a fact rather than a fault and never raises the log level. It is worth");
			sb.AppendLine("reporting because under a single box an override and a measurement were the same");
			sb.AppendLine("field and there was no comparison available to make.");
			sb.AppendLine();
			sb.AppendLine("**divergenceDeg** is the angle between the up the gaze math derives");
			sb.AppendLine("(`EyesGazeMath.CanonicalLocalUp`, a bind-independent perpendicular) and the bone's");
			sb.AppendLine("real anatomical up. Zero means the derived answer happens to be correct for that");
			sb.AppendLine("bone. Ninety means it is handing back a horizontal axis, and any consumer using it");
			sb.AppendLine("as a direction is working in a frame rotated by that much.");
			sb.AppendLine();
			sb.AppendLine("A consumer is exposed where the derived up is used as a **value**. Where it appears");
			sb.AppendLine("on both sides of a frame pair it largely cancels, but **not exactly**: substituting");
			sb.AppendLine("a different perpendicular gives `tan s = cos g * tan t` for a bone at excursion `g`,");
			sb.AppendLine("which is an isometry only at rest or at a 180 degree substitution. Off rest the");
			sb.AppendLine("residual is real, and it peaks around 15 degrees at a 45 degree diagonal on an");
			sb.AppendLine("unreachable glance, or about 6.7 degrees inside the shipping eye cone. Treat a");
			sb.AppendLine("cancelling pair as attenuating the divergence below, never as removing it.");
			sb.AppendLine();
			sb.AppendLine("**fwdCaptured** is whether this row's OWN stored box holds a captured vector. On a");
			sb.AppendLine("neck or body row that is the chain entry's own box, not the group representative,");
			sb.AppendLine("so a 0 there means this entry has never been captured rather than that the whole");
			sb.AppendLine("group is empty. A row reading 0 is silently degraded either way: the inspector");
			sb.AppendLine("shows the resolved value whichever box answered, so the states look identical to");
			sb.AppendLine("an author.");
			sb.AppendLine();
			sb.AppendLine("**frameRung** is which stored vector actually answered, reported by the resolver");
			sb.AppendLine("itself rather than worked out here. `Own` is this slot's or this entry's own");
			sb.AppendLine("capture, `Group` is a chain entry falling back to the group representative, and");
			sb.AppendLine("`Axis` is no stored vector anywhere on the ladder, leaving the row aimed down the");
			sb.AppendLine("snapped look axis.");
			sb.AppendLine();
			sb.AppendLine("⚠ **Read the rung, not the angle, to tell a fallback from a stale capture.** Both");
			sb.AppendLine("show up as a non-zero `fwdDisagreementDeg`, and a threshold cannot separate them.");
			sb.AppendLine("A `Group` row disagrees because it is framed against a different bone's");
			sb.AppendLine("measurement. An `Own` row that disagrees is reading its own measurement and that");
			sb.AppendLine("measurement no longer matches the rig, which is the more serious of the two.");
			sb.AppendLine();
			sb.AppendLine("**wouldDetectFwd** is what auto-setup's capture would return for this slot, taken");
			sb.AppendLine("through the same `CaptureOpticalFwd` the real detect calls. Both pose terms it");
			sb.AppendLine("consumes are bind terms, the bone's own resolved rest and a parent world composed");
			sb.AppendLine("from the chain's rests, so this column reads the same on a posed rig as on a rested");
			sb.AppendLine("one and the survey still writes nothing.");
			sb.AppendLine();
			sb.AppendLine("**bindChainRestsResolved** is the one exposure left. A level of that composed walk");
			sb.AppendLine("with no rest anchor falls back to its live local rotation, which is the bind answer");
			sb.AppendLine("only while that bone happens to sit at bind. Driven bones resolve across the whole");
			sb.AppendLine("library, so a 0 here means a **non-driven intermediate**, a bone in no roster, sitting");
			sb.AppendLine("between two the gaze drives. **boneOffBindDeg** and **parentOffBindDeg** stay as");
			sb.AppendLine("separate columns because a posed rig is worth knowing about on its own terms, and");
			sb.AppendLine("they are quantities rather than a verdict.");
			sb.AppendLine();
			sb.AppendLine("**clampUpToCharacterUpDeg** is GATE 1. `Detected` returns exactly character up at");
			sb.AppendLine("rest, so a correct build reads 0 here. A `Detected` whose capture never landed");
			sb.AppendLine("returns a perpendicular derived from the forward instead, which is a clean unit");
			sb.AppendLine("vector and, on every rig this mode exists for, 90 degrees away. Blank means the row");
			sb.AppendLine("is not gradeable, and there are three ways to be: the mode is not `Detected`, the");
			sb.AppendLine("bone or its parent is off bind (off rest `Detected` tracks its ancestor and");
			sb.AppendLine("diverging is then correct), or the group's gravity bias is 1.");
			sb.AppendLine();
			sb.AppendLine("⚠ **Neck rows are never gradeable and that is structural, not an oversight.** The");
			sb.AppendLine("neck ships a clamp gravity bias of 1, and `ResolveClampUp` returns `gravityUp`");
			sb.AppendLine("outright at that bias, so a neck row reads 0 whatever its source up was. Counting");
			sb.AppendLine("them would pad the gate with rows that cannot fail. The console prints the number");
			sb.AppendLine("GRADED beside the verdict for the same reason: a gate that stopped grading anything");
			sb.AppendLine("must not read the same as one that graded everything and found nothing.");
			sb.AppendLine();
			sb.AppendLine("**skipsDrivenAncestor** is 1 where a bone the gaze does not drive sits between this");
			sb.AppendLine("bone and its driven ancestor. On a contiguous chain the two are the same transform,");
			sb.AppendLine("which is why `EngineParent` and `HierarchyParent` agree on most rigs and diverge only");
			sb.AppendLine("here. It also bounds where a clamp operand handed the hierarchy parent instead of the");
			sb.AppendLine("driven ancestor could differ at all: a 0 row cannot tell the two apart.");
			sb.AppendLine();
			sb.AppendLine("⚠ The character's forward is still live, but a rigid rotation applied above the");
			sb.AppendLine("character frame cancels, because `referenceFwd` rotates with it. The exposure is to");
			sb.AppendLine("relative displacement between the character frame and the bone's parent chain. That");
			sb.AppendLine("frame comes from the brain: the wired character root, else the humanoid Animator,");
			sb.AppendLine("else the brain's own transform.");
			sb.AppendLine();
			sb.AppendLine("**resolvedClampUp** is the up the runtime hands this bone's clamp, post gravity");
			sb.AppendLine("bias, from the driver's own `ResolveClampUp` rather than a reimplementation. It is");
			sb.AppendLine("resolved after `ResolveEngineAncestors`, without which every row would print the");
			sb.AppendLine("null-ancestor fallback instead.");
			sb.AppendLine();
			sb.AppendLine("**rawAnatomicalUp** is the anatomical up before it is squared to the forward, taken");
			sb.AppendLine("against the pose the character was BUILT in rather than the pose it is in now. A rig");
			sb.AppendLine("does not become differently built when somebody bends it, so an oracle about its");
			sb.AppendLine("anatomy must not swing with the scene. ⚠ **resolvedClampUp on the same row reads LIVE**,");
			sb.AppendLine("deliberately, because that column answers what the solver would do right now and the");
			sb.AppendLine("clamp frame is meant to follow the head as it turns. Two neighbouring columns, two");
			sb.AppendLine("frames, and the difference is which question each one answers.");
			sb.AppendLine();
			sb.AppendLine("**projectedAnatomicalUp** is the same vector after that projection, which is what");
			sb.AppendLine("the divergence is measured against. Vectors print at six decimals: two decimals put");
			sb.AppendLine("a plus or minus 0.29 degree quantization floor on anything parsed out of this file,");
			sb.AppendLine("which is the same order as the inert band the phase reasons about.");
			sb.AppendLine();
			sb.AppendLine("**restProvenance** is which anchor supplied the bone's rest pose: `Avatar` from the");
			sb.AppendLine("humanoid skeleton, `PrefabSource` from the prefab, or `livePoseFallback` when");
			sb.AppendLine("neither resolved. A `livePoseFallback` row is marked **UNGRADEABLE**, because with");
			sb.AppendLine("no anchor the rest resolves to the bone's own current rotation and every comparison");
			sb.AppendLine("becomes the pose against itself. To make such a row gradeable, give the rig a real");
			sb.AppendLine("anchor: map it as humanoid so the Avatar skeleton answers, or make the character a");
			sb.AppendLine("prefab instance so the prefab source does. The same column tells you which rigs a");
			sb.AppendLine("rest-pose fingerprint will be blind on.");
			sb.AppendLine();
			sb.AppendLine("**rollUpSource** and **rollUp** are the up the solve is holding this bone against,");
			sb.AppendLine("which is a different question from every other up column here. `derivedUp` is the");
			sb.AppendLine("perpendicular the roll used before the anatomical up was wired in, and");
			sb.AppendLine("`rawAnatomicalUp` is the oracle those are graded against. Neither says which one the");
			sb.AppendLine("runtime is actually rolling about, and that is the thing a migration changes.");
			sb.AppendLine();
			sb.AppendLine("`Measured` is the bone's captured anatomical up, which is what makes the upright roll");
			sb.AppendLine("a Fick gimbal about character up: the eye's own horizontal axis stays level as it");
			sb.AppendLine("aims. **`bind roll` means the question does not arise on this");
			sb.AppendLine("row at all**: that solve preserves the bone's bind roll and reads no up. Every head,");
			sb.AppendLine("neck and body row reads `bind roll` by construction, and so does an eye whose twist is");
			sb.AppendLine("set to Bind. So the column also prints the upright roll's SCOPE, which until now was");
			sb.AppendLine("only ever stated in prose next to the table rather than in it.");
			sb.AppendLine();
			sb.AppendLine("**restLocal** and **parentBindWorld** are the two rotations the upright roll composes");
			sb.AppendLine("with, printed x y z w so a value read out of a prefab lines up without reordering.");
			sb.AppendLine("They are here so an acceptance band can be derived per rig rather than borrowed from");
			sb.AppendLine("a closed form pinned at identity. ⚠ **The roll is not invariant to either of them.**");
			sb.AppendLine("At one fixed divergence, varying only these two moves the same commanded glance");
			sb.AppendLine("between 0.4 and 22.8 degrees, so a band written against an identity rest and an");
			sb.AppendLine("identity parent red-lights correct code at both ends of that range.");
			sb.AppendLine();
			sb.AppendLine("⚠ **parentBindWorld is the BIND parent, not the live one**, matching");
			sb.AppendLine("`rawAnatomicalUp` and not `resolvedClampUp`. A band is only worth having if it");
			sb.AppendLine("reproduces, and read off a posed scene these columns would describe the pose. The");
			sb.AppendLine("runtime composes with a live or predicted parent, so a band derived here describes");
			sb.AppendLine("the rig at bind for a named glance, which is the condition a gate can actually pin.");
			sb.AppendLine();
			sb.AppendLine("**engine** and **postResolve** are per character. The Up Mode reaches behaviour");
			sb.AppendLine("through different paths per engine, and through the post-resolve trim only while");
			sb.AppendLine("postResolve is not None, so the live blast radius of an Up Mode change cannot be");
			sb.AppendLine("read off a row without both.");
			sb.AppendLine();
			sb.AppendLine("Read in editor mode, so the bones sit at the authored pose with no animator");
			sb.AppendLine("contribution. Nothing here was modified.");
			sb.AppendLine();
			sb.AppendLine("| characters | rows | broken | suspect | ungradeable | skipped |");
			sb.AppendLine("|---|---|---|---|---|---|");
			sb.AppendLine("| " + rigCount + " | " + rowCount + " | " + broken
				+ " | " + suspect + " | " + ungradeable + " | " + skipped + " |");
			sb.AppendLine();
			sb.AppendLine("| forward check | flagged | graded |");
			sb.AppendLine("|---|---|---|");
			sb.AppendLine("| stale, the stored vector no longer matches the rig | " + stale
				+ " | " + staleGraded + " |");
			sb.AppendLine("| overridden, the authored box differs from the measured one | " + overridden
				+ " | " + overrideGraded + " |");
			sb.AppendLine();
			sb.AppendLine("**" + (rowCount - groupRung - axisRung) + "** row(s) resolve off their own captured");
			sb.AppendLine("frame, **" + groupRung + "** fall back to their group's vector, and **" + axisRung
				+ "** reach neither and");
			sb.AppendLine("aim down the snapped axis. These counts print whatever they are, zero included: a");
			sb.AppendLine("line that appears only when something fell back cannot be told from a line nobody");
			sb.AppendLine("remembered to read.");
			sb.AppendLine();
			sb.AppendLine("**" + untrusted + "** row(s) carry an off-bind or unresolvable parent, so their");
			sb.AppendLine("would-detect column is not what auto-setup would write. A count of 0 means the");
			sb.AppendLine("whole scene was at bind when this ran.");

			File.WriteAllText(Path.Combine(dir, "bone_frame_audit_" + stamp + ".md"), sb.ToString());
		}



		private static string V3(Vector3 v)
			=> F(v.x) + "," + F(v.y) + "," + F(v.z);



		private static string V4(Quaternion q)
			=> F(q.x) + "," + F(q.y) + "," + F(q.z) + "," + F(q.w);

		private static string F(float f) => f.ToString("F6", CultureInfo.InvariantCulture);

		private static string Q(string s)
			=> "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
	}
}
#endif
