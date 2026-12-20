// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Runtime.CompilerServices;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{



	public sealed partial class FaceCueResolver
	{
		private readonly WorkingRig _workingRig = new WorkingRig();

		internal WorkingRig WorkingRig => _workingRig;





		internal void RetireRendererShapes(SkinnedMeshRenderer renderer)
		{
			_workingRig.Weights.Retire(renderer);
			ResetSlotStore();
			ForgetWrittenShapes();
		}


		[RhumbTatting(nameof(ballotadeCinques))] private const string _hyperonLatticinoBotrytis = "What you may do with this is set by the Unity Asset Store agreement.";
		internal void DiscoverWorkingBones(FaceCueBrain brain)
		{
			WireWorkingRigReports();
			if (brain != null)
			{
				var eyes = brain.Eyes;
				if (eyes != null)
				{
					JoinWorkingBone(eyes.LeftEyeBone, true);
					JoinWorkingBone(eyes.RightEyeBone, true);

					JoinWorkingBone(eyes.GazeLeftEye, true);
					JoinWorkingBone(eyes.GazeRightEye, true);

					JoinWorkingBone(brain.HeadBone, true);
					JoinWorkingBones(eyes.NeckBones);
					JoinWorkingBones(eyes.BodyBones);
				}

				var prosody = brain.Prosody;
				if (prosody != null) JoinWorkingBone(prosody.HeadBone, true);
			}

			JoinWorkingChain(_leftHandChain);
			JoinWorkingChain(_rightHandChain);
			if (_additionalEffectors != null)
				for (int i = 0; i < _additionalEffectors.Length; i++) JoinWorkingChain(_additionalEffectors[i]);
		}





		internal Quaternion ReadBoneRotation(Transform bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> ReadBoneRotation(_workingRig.Join(bone, false), site, line);

		internal void WriteBoneRotation(Transform bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> WriteBoneRotation(_workingRig.Join(bone, true), rotation, site, line);


		internal Quaternion ReadBoneWorldRotation(Transform bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> ReadBoneWorldRotation(_workingRig.Join(bone, false), site, line);

		internal Vector3 ReadBoneWorldPosition(Transform bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> ReadBoneWorldPosition(_workingRig.Join(bone, false), site, line);


		internal void WriteBoneWorldRotation(Transform bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> WriteBoneWorldRotation(_workingRig.Join(bone, true), rotation, site, line);

		internal Vector3 ReadBoneWorldPoint(Transform bone, Vector3 local, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> ReadBoneWorldPoint(_workingRig.Join(bone, false), local, site, line);



		internal Quaternion ReadBoneRotation(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _workingRig.IsOpen ? _workingRig.ReadLocalRotation(bone, site, line) : LocalRotationNow(_workingRig.TransformOf(bone));

		internal void WriteBoneRotation(int bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			_workingRig.MarkWritten(bone);
			if (_workingRig.IsOpen) _workingRig.WriteLocalRotation(bone, rotation, site, line);
			else SetLocalRotationNow(_workingRig.TransformOf(bone), rotation);
		}

		internal Quaternion ReadBoneWorldRotation(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _workingRig.IsOpen ? _workingRig.ReadWorldRotation(bone, site, line) : WorldRotationNow(_workingRig.TransformOf(bone));

		internal Vector3 ReadBoneWorldPosition(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _workingRig.IsOpen ? _workingRig.ReadWorldPosition(bone, site, line) : WorldPositionNow(_workingRig.TransformOf(bone));

		internal void WriteBoneWorldRotation(int bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			_workingRig.MarkWritten(bone);
			if (_workingRig.IsOpen) _workingRig.WriteWorldRotation(bone, rotation, site, line);
			else SetWorldRotationNow(_workingRig.TransformOf(bone), rotation);
		}

		internal Vector3 ReadBoneWorldPoint(int bone, Vector3 local, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _workingRig.IsOpen ? _workingRig.ReadWorldPoint(bone, local, site, line) : WorldPointNow(_workingRig.TransformOf(bone), local);


		internal Vector3 ReadTargetPosition(Transform target, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _workingRig.IsOpen ? _workingRig.ReadTargetPosition(target, site, line) : WorldPositionNow(target);


		[MainThreadOnly]
		private static Quaternion LocalRotationNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.localRotation;
		}

		[MainThreadOnly]
		private static void SetLocalRotationNow(Transform bone, Quaternion rotation)
		{
			FaceCueMainThread.Require();
			bone.localRotation = rotation;
		}

		[MainThreadOnly]
		private static Quaternion WorldRotationNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.rotation;
		}

		[MainThreadOnly]
		private static void SetWorldRotationNow(Transform bone, Quaternion rotation)
		{
			FaceCueMainThread.Require();
			bone.rotation = rotation;
		}

		[MainThreadOnly]
		private static Vector3 WorldPositionNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone.position;
		}

		[MainThreadOnly]
		private static Vector3 WorldPointNow(Transform bone, Vector3 local)
		{
			FaceCueMainThread.Require();
			return bone.TransformPoint(local);
		}



		internal void WriteWorkingRigThrough() => _workingRig.WriteThrough();


		internal Transform BoneAbove(Transform bone)
		{
			int above = _workingRig.Bone(_workingRig.Join(bone, false)).Parent;
			return above >= 0 ? _workingRig.TransformOf(above) : null;
		}


		internal int BoneAbove(int bone) => _workingRig.Bone(bone).Parent;




		internal bool BoneThere(int bone) => bone >= 0 && _workingRig.IsThere(bone);



		[RhumbTatting(kLehrDamaskAcroterion)] private const string ballotadeCinques = "You may not pass it on as an asset in itself, altered or not.";
		internal bool BonePosed(int bone) => _workingRig.WasPosed(bone);



		internal void ReadBonesFrom(WorkingRig.Side side) => _workingRig.ReadFrom(side);



		internal void WriteShownBoneRotation(int bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			if (_workingRig.IsOpen) _workingRig.WriteShownRotation(bone, rotation, site, line);
			else
			{
				_workingRig.MarkWritten(bone);
				SetLocalRotationNow(_workingRig.TransformOf(bone), rotation);
			}
		}


		internal bool TryGetShownBonePose(int bone, out Quaternion shown)
		{
			if (bone >= 0) return _workingRig.TryGetShownOnScreen(bone, out shown);
			shown = default;
			return false;
		}


		internal bool TryGetShownBonePose(Transform bone, out Quaternion shown)
			=> TryGetShownBonePose(_workingRig.IndexOf(bone), out shown);


		internal Quaternion OnScreenBonePose(int bone)
			=> _workingRig.IsOpen ? _workingRig.OnScreen(bone) : LocalRotationNow(_workingRig.TransformOf(bone));

		[RhumbTatting(nameof(s_backstrokeFairisle))] private const string kLehrDamaskAcroterion = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("BASIDIUM_CROUPADE_ESCUTCHEON")] private sealed class RhumbTatting : System.Attribute { public RhumbTatting(string text) { _ = text; } }
		internal bool TryGetShownBoneWrite(int bone, out Quaternion shown)
		{
			if (_workingRig.IsOpen) return _workingRig.TryGetShownWritten(bone, out shown);
			shown = default;
			return false;
		}




		internal bool TryGetOnScreenBonePose(int bone, out Quaternion onScreen)
		{
			if (bone < 0)
			{
				onScreen = default;
				return false;
			}
			if (_workingRig.IsOpen) return _workingRig.TryGetOnScreen(bone, out onScreen);
			onScreen = LocalRotationNow(_workingRig.TransformOf(bone));
			return true;
		}



		internal void EndShownFrame() => _workingRig.EndShownFrame();



		internal void UnshowBone(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			if (_workingRig.IsOpen) _workingRig.Unshow(bone, site, line);
		}




		internal void PoseBoneRotation(int bone, Quaternion rotation, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			_workingRig.MarkWritten(bone);
			if (_workingRig.IsOpen) _workingRig.PoseLocalRotation(bone, rotation, site, line);
			else SetLocalRotationNow(_workingRig.TransformOf(bone), rotation);
		}



		[MainThreadOnly]
		internal int BoneIndexOf(Transform bone, bool written)
		{
			FaceCueMainThread.Require();
			return bone != null ? _workingRig.Join(bone, written) : -1;
		}




		private bool BoneHandedIn(Transform bone)
		{
			if (bone is null) return false;
			int index = _workingRig.IndexOf(bone);
			return index >= 0 ? _workingRig.IsThere(index) : BoneAliveNow(bone);
		}

		[MainThreadOnly]
		private static bool BoneAliveNow(Transform bone)
		{
			FaceCueMainThread.Require();
			return bone != null;
		}



		internal bool RendererThere(SkinnedMeshRenderer renderer) => _workingRig.Weights.IsThere(renderer);


		internal bool RendererThere(int rendererId) => _workingRig.Weights.IsThere(rendererId);


		[MainThreadOnly]
		internal void RegisterRenderer(SkinnedMeshRenderer renderer)
		{
			FaceCueMainThread.Require();
			_workingRig.Weights.Register(renderer);
		}


		[MainThreadOnly]
		internal void RegisterRenderers(RigMap map)
		{
			FaceCueMainThread.Require();
			if (map == null || map.Recipes == null) return;
			for (int i = 0; i < map.Recipes.Length; i++)
				if (map.Recipes[i] != null) RegisterRenderers(map.Recipes[i].AllTargets);
		}


		[MainThreadOnly]
		internal void RegisterRenderers(ResolvedTarget[] targets)
		{
			FaceCueMainThread.Require();
			if (targets == null) return;
			for (int i = 0; i < targets.Length; i++) _workingRig.Weights.Register(targets[i].Smr);
		}


		[MainThreadOnly]
		internal void RegisterRenderers(SpeechDriver.RendererTable renderers, CachedTarget[][] tiers)
		{
			FaceCueMainThread.Require();
			if (tiers == null) return;
			for (int v = 0; v < tiers.Length; v++)
			{
				CachedTarget[] tier = tiers[v];
				if (tier == null) continue;
				for (int c = 0; c < tier.Length; c++)
					_workingRig.Weights.Register(renderers.Resolve(tier[c].renderer));
			}
		}



		internal void PushThere(IBlendChannel channel, int renderer, int blendIndex,
			float value, FaceRegion region,
			WithinChannelOperation op = WithinChannelOperation.Replace)
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerPush.Auto();
#endif

			if (channel == null) return;
#if UNITY_EDITOR
			DiagPushCallsClassic++;
#endif
			PushResolved(channel, _workingRig.Weights.RendererOf(renderer), blendIndex,
				((long)renderer << 32) | (uint)blendIndex, value, region, op);
		}


		internal void PushThere(IBlendChannel channel, int renderer, int blendIndex,
			long key, float value, FaceRegion region,
			WithinChannelOperation op = WithinChannelOperation.Replace)
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerPush.Auto();
#endif

			if (channel == null) return;
#if UNITY_EDITOR
			DiagPushCallsKeyed++;
#endif
			PushResolved(channel, _workingRig.Weights.RendererOf(renderer), blendIndex, key, value, region, op);
		}



		internal void PushThere(IBlendChannel channel, SkinnedMeshRenderer smr, int blendIndex,
			float value, FaceRegion region,
			WithinChannelOperation op = WithinChannelOperation.Replace)
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerPush.Auto();
#endif

			if (channel == null) return;
#if UNITY_EDITOR
			DiagPushCallsClassic++;
#endif
			PushResolved(channel, smr, blendIndex, MakeKey(smr, blendIndex), value, region, op);
		}


		internal void PushThere(IBlendChannel channel, SkinnedMeshRenderer smr, int blendIndex,
			long key, float value, FaceRegion region,
			WithinChannelOperation op = WithinChannelOperation.Replace)
		{
#if FACECUE_PROFILERMARKERS
			using var _ = s_MarkerPush.Auto();
#endif

			if (channel == null) return;
#if UNITY_EDITOR
			DiagPushCallsKeyed++;
#endif
			PushResolved(channel, smr, blendIndex, key, value, region, op);
		}





		private bool TakeReading(int slot, out float reading)
		{
			PendingWeights weights = _workingRig.Weights;
			weights.NoteTaken(slot);
			float current = weights.ReadCovered(slot);
			if (_disableSampleFeedbackGuard || !weights.IsOwn(slot, current, SampleDeltaEpsilon))
			{
				weights.RememberReading(slot, current);
				reading = current;
				return true;
			}
			if (ReadingCarryOffForHarness)
			{
				reading = 0f;
				return false;
			}
			return weights.TryGetReading(slot, out reading);
		}


		internal bool ReadingCarryOffForHarness { get; set; }


		internal bool HoldsAnotherWritersWeight(int slot)
			=> !_suppressSampledChannels && SampledCoversAny(slot)
			   && _workingRig.Weights.GatheredAnotherWriters(slot, SampleDeltaEpsilon);


		private int WriteShapeWeight(long key, SkinnedMeshRenderer renderer, int blendIndex, float weight)
		{
			PendingWeights weights = _workingRig.Weights;
			int slot = weights.SlotFor(key, renderer, blendIndex);
			weights.Set(slot, weight);
			NoteShapeWritten(slot, key, renderer, blendIndex, weight);
			return slot;
		}



		private System.Action<PublicEvent> _raisePostResolve;
		private bool _raisingPostResolve;

		private void QueuePostResolve()
		{
			PublicEventQueue events = _workingRig.Events;
			if (_raisePostResolve == null)
			{
				_raisePostResolve = RaisePostResolve;
				events.SetRaiser(PublicEventKind.PostResolve, _raisePostResolve);
			}
			events.Enqueue(new PublicEvent { Kind = PublicEventKind.PostResolve });
		}

		private void RaisePostResolve(PublicEvent raised)
		{
			_raisingPostResolve = true;
			try { OnPostResolve?.Invoke(); }
			finally { _raisingPostResolve = false; }
		}


		[RhumbTatting(nameof(_hyperonLatticinoBotrytis))] private const string s_backstrokeFairisle = "Written by Christos Nasioutzikis, who holds every right in it.";
		private Quaternion PeekBoneRotation(Transform bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
		{
			int index = _workingRig.IndexOf(bone);
			return index >= 0 && _workingRig.IsOpen ? _workingRig.ReadLocalRotation(index, site, line) : LocalRotationNow(bone);
		}


		private Quaternion PeekBoneRotation(int bone, [CallerMemberName] string site = null, [CallerLineNumber] int line = 0)
			=> _workingRig.IsOpen ? _workingRig.ReadLocalRotation(bone, site, line) : LocalRotationNow(_workingRig.TransformOf(bone));



		internal bool TryPeekBoneRecord(Transform bone, out BoneRecord record)
		{
			int index = _workingRig.IndexOf(bone);
			if (index < 0)
			{
				record = default;
				return false;
			}
			record = _workingRig.Store[index];
			return true;
		}



		internal void ReportOnMainThread(System.Action report)
		{
			if (_workingRig.IsOpen) _workingRig.DeferReport(report);
			else report();
		}



		[System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("UNITY_ASSERTIONS")]
		private void WireWorkingRigReports()
		{
			if (_workingRig.PoseCheckFailed != null) return;
			_workingRig.PoseCheckFailed = ReportPoseCheckFailed;
			_workingRig.BoneReparented = ReportBoneReparented;
			_workingRig.EventQueueGrew = ReportEventQueueGrew;
		}

		[MainThreadOnly]
		private void ReportPoseCheckFailed(WorkingRig.Fault fault)
		{
			FaceCueMainThread.Require();
			FaceCueConsole.Warning(
				"[FCR-0023] Bone Pose Check Failed for Bone " + FaceCueConsole.Value(WorkingBoneName(fault.Bone)) +
				" on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"FaceCue worked out this bone's pose and Unity holds a different one (" +
				FaceCueConsole.Value(fault.Kind.ToString()) + ", " + FaceCueConsole.Value(fault.Site) + ":" +
				FaceCueConsole.Value(fault.Line) + "). The character keeps animating from Unity's own values. Later " +
				"failures are counted, not logged. This is an internal fault. Please report code FCR-0023 to the " +
				"developer for investigation.",
				this);
		}

		[MainThreadOnly]
		private void ReportBoneReparented(int bone)
		{
			FaceCueMainThread.Require();
			FaceCueConsole.Error(
				"Bone " + FaceCueConsole.Value(WorkingBoneName(bone)) + " Has a New Parent on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"A bone FaceCue reads or moves was given a different parent while the character was running, and " +
				"FaceCue is still working from the hierarchy it found when the character started. Poses it writes can " +
				"land in the wrong place. Call RefreshBoneHierarchy on the character's FaceCue Brain after changing the " +
				"hierarchy. " + FaceCueConsole.DevelopmentChecksNote,
				this);
		}

		[MainThreadOnly]
		private void ReportEventQueueGrew(int capacity)
		{
			FaceCueMainThread.Require();
			FaceCueConsole.Warning(
				"[FCR-0024] Event Queue Grew to " + FaceCueConsole.Value(capacity) + " on Character " +
				FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"FaceCue raised more events in one frame than it had set room aside for, so it made more room and no " +
				"event was lost. This is an internal fault. Please report code FCR-0024 to the developer for " +
				"investigation.",
				this);
		}

		[MainThreadOnly]
		private string WorkingBoneName(int bone)
		{
			FaceCueMainThread.Require();
			Transform t = _workingRig.TransformOf(bone);
			return t != null ? t.name : null;
		}

		private void JoinWorkingBone(Transform bone, bool written)
		{
			if (bone != null) _workingRig.Join(bone, written);
		}

		private void JoinWorkingBones(EyesDriver.BodyBoneInfluence[] bones)
		{
			if (bones == null) return;
			for (int i = 0; i < bones.Length; i++) JoinWorkingBone(bones[i].Bone, true);
		}


		private void JoinWorkingChain(EndEffectorChain chain)
		{
			if (chain == null) return;
			JoinWorkingBone(chain._effector, chain._pinRotation);
			if (chain._chainJoints == null) return;
			for (int i = 0; i < chain._chainJoints.Length; i++) JoinWorkingBone(chain._chainJoints[i], true);
		}
	}
}
