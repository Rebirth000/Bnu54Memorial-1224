// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public sealed partial class FaceCueResolver
	{

		internal enum AutoAnswer
		{

			NotLooking,


			Looks,


			LooksUnchecked,
		}



		[System.NonSerialized] private bool _autoWorkedOut;
		[System.NonSerialized] private AutoAnswer _autoAnswer;
		[System.NonSerialized] private string _autoClip;
		[System.NonSerialized] private RuntimeAnimatorController _autoSeenController;
		[System.NonSerialized] private Animation _autoLegacy;
		[System.NonSerialized] private int _autoSeenLegacyClips;
		[System.NonSerialized] private int _autoSeenSlots;

		[System.NonSerialized] private BoundShapeSet _autoShapes;
		[System.NonSerialized] private BoundShapeSet _autoNoBrainShapes;

		[System.NonSerialized] private bool _autoRecordStale;
		[System.NonSerialized] private List<ClipFaceBinding> _autoBindings;


		[System.NonSerialized] private readonly HashSet<object> _autoTimelines = new HashSet<object>();
		[System.NonSerialized] private string _autoTimelineClip;

		[System.NonSerialized] private bool _autoLookedForUnwatched;

		[CatersWeftKokedamaChaptalization(s_argentGanymedeEyass)] private const string s_renversSelvedge = "This is not licensed as material for training AI or machine learning systems.";
		internal AutoAnswer AutoOtherAnimationAnswer =>
			_autoAnswer == AutoAnswer.NotLooking && _autoTimelines.Count > 0 ? AutoAnswer.Looks : _autoAnswer;


		internal string AutoOtherAnimationClip =>
			_autoAnswer == AutoAnswer.NotLooking && _autoTimelines.Count > 0 ? _autoTimelineClip : _autoClip;


		[MainThreadOnly]
		private bool AutoFindsOtherAnimation()
		{
			if (!_autoWorkedOut || AutoInputsMoved()) WorkOutAuto();
			return _autoAnswer != AutoAnswer.NotLooking || _autoTimelines.Count > 0;
		}

		private bool AutoInputsMoved()
		{
			Animator animator = _associatedAnimator;
			RuntimeAnimatorController controller = animator != null ? animator.runtimeAnimatorController : null;
			if (!ReferenceEquals(controller, _autoSeenController)) return true;
			if (_autoLegacy != null && _autoLegacy.GetClipCount() != _autoSeenLegacyClips) return true;
			return _workingRig.Weights.Count != _autoSeenSlots && NewShapeOutsideRecord();
		}


		[CatersWeftKokedamaChaptalization(GunwaleGlissade)] private const string s_argentGanymedeEyass = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("ROPESIGHT_MEZAIR_LEPTON")] private sealed class CatersWeftKokedamaChaptalization : System.Attribute { public CatersWeftKokedamaChaptalization(string text) { _ = text; } }
		private bool NewShapeOutsideRecord()
		{
			var weights = _workingRig.Weights;
			int count = weights.Count;
			bool outside = false;
			for (int slot = _autoSeenSlots; slot < count && !outside; slot++)
			{
				SkinnedMeshRenderer smr = weights.RendererAt(slot);
				if (smr is null) continue;
				outside = !_autoShapes.Contains(RigMap.MakeKey(smr, weights.BlendIndexAt(slot)));
			}
			_autoSeenSlots = count;
			if (outside) _autoRecordStale = true;
			return outside;
		}

		/// <summary>
		/// Checks this character's animation again for <see cref="OtherAnimationMode.Auto"/>, after a script adds,
		/// removes or replaces an Animator or Animation component on it while it runs.
		/// </summary>
		/// <remarks>
		/// Auto follows on its own when the character's Animator changes its controller, when its Animation component
		/// gains or loses a clip, and when the character is enabled again. An Animator or Animation component added
		/// while the character runs is not seen until this is called. Call it from the main thread. Under
		/// <see cref="OtherAnimationMode.ForceOn"/> and <see cref="OtherAnimationMode.ForceOff"/> it has no effect on
		/// the face.
		/// </remarks>
		/// <example>
		/// <code>
		/// var animation = character.AddComponent&lt;Animation&gt;();
		/// animation.AddClip(faceClip, "Face");
		/// animation.Play("Face");
		/// character.GetComponentInChildren&lt;FaceCueResolver&gt;().RefreshOtherAnimation();
		/// </code>
		/// </example>
		/// <seealso cref="OtherAnimation"/>
		[MainThreadOnly]
		public void RefreshOtherAnimation()
		{
			ResolveAssociatedAnimator();
			WorkOutAuto();
		}




		[MainThreadOnly]
		internal void WorkOutAutoNow() => WorkOutAuto();


		private void ForgetAutoAnswer() => _autoWorkedOut = false;


		[MainThreadOnly]
		internal bool AutoAnswerStale => !_autoWorkedOut || AutoInputsMoved();

		[MainThreadOnly]
		private void WorkOutAuto()
		{
			FaceCueMainThread.Require();


			_autoWorkedOut = false;
			_autoAnswer = AutoAnswer.NotLooking;
			_autoClip = null;
			_autoBindings ??= new List<ClipFaceBinding>(64);



			var brain = GetComponent<FaceCueBrain>();
			if (brain != null)
			{
				if (!Application.isPlaying || _autoRecordStale) brain.RecollectBoundShapes();
				_autoShapes = brain.HeldBoundShapes;
			}
			else _autoShapes = _autoNoBrainShapes ??= new BoundShapeSet();
			_autoRecordStale = false;
			_autoSeenSlots = _workingRig.Weights.Count;
			_autoWorkedOut = true;

			if (_associatedAnimator == null) ResolveAssociatedAnimator();
			Animator animator = _associatedAnimator;
			_autoSeenController = animator != null ? animator.runtimeAnimatorController : null;
			if (_autoSeenController != null)
			{

				foreach (AnimationClip clip in _autoSeenController.animationClips)
					if (Weigh(animator.transform, clip)) break;
			}

			GameObject root = brain != null ? brain.CharacterRoot : null;
			_autoLegacy = root != null ? root.GetComponentInChildren<Animation>(true) : null;
			if (_autoLegacy == null) _autoLegacy = GetComponentInParent<Animation>();
			_autoSeenLegacyClips = _autoLegacy != null ? _autoLegacy.GetClipCount() : 0;
			if (_autoLegacy != null && _autoAnswer != AutoAnswer.Looks)
			{
				foreach (AnimationState state in _autoLegacy)
					if (Weigh(_autoLegacy.transform, state.clip)) break;
			}
#if UNITY_EDITOR && FACECUE_TIMELINE
			WarnOfUnwatchedTimeline();
#endif
		}

#if UNITY_EDITOR && FACECUE_TIMELINE


		private void WarnOfUnwatchedTimeline()
		{
			if (_autoLookedForUnwatched || !Application.isPlaying || _otherAnimation != OtherAnimationMode.Auto) return;
			_autoLookedForUnwatched = true;
			var director = TimelineFaceAnimation.FindUnwatched(this);
			if (director == null) return;
			FaceCueConsole.Warning(
				"Face Timeline Unwatched on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"Director " + FaceCueConsole.Value(director.name) + " plays a Timeline that moves this character's face, " +
				"and no Director Watcher watches it, so Other Animation on Auto can't see it and FaceCue's own face shapes " +
				"show over the Timeline's while it plays. Add a Director Watcher to that director, or set Other Animation " +
				"to Force On.",
				director);
		}
#endif



		private bool Weigh(Transform animated, AnimationClip clip)
		{
			if (clip == null) return false;
			_autoBindings.Clear();
			if (!ClipFaceBindings.TryGet(clip, _autoBindings))
			{
				if (_autoAnswer == AutoAnswer.NotLooking)
				{
					_autoAnswer = AutoAnswer.LooksUnchecked;
					_autoClip = clip.name;
				}
				return false;
			}

			if (!BindingsKeyAShapeWeMove(animated)) return false;
			_autoAnswer = AutoAnswer.Looks;
			_autoClip = clip.name;
			return true;
		}


		private bool BindingsKeyAShapeWeMove(Transform animated)
		{
			for (int i = 0; i < _autoBindings.Count; i++)
			{
				ClipFaceBinding binding = _autoBindings[i];
				Transform at = binding.Path.Length == 0 ? animated : animated.Find(binding.Path);
				if (at == null) continue;
				var smr = at.GetComponent<SkinnedMeshRenderer>();
				Mesh mesh = smr != null ? smr.sharedMesh : null;
				if (mesh == null) continue;
				int index = mesh.GetBlendShapeIndex(binding.Shape);
				if (index >= 0 && _autoShapes.Contains(RigMap.MakeKey(smr, index))) return true;
			}
			return false;
		}


		[MainThreadOnly]
		internal bool UsesAnimator(Animator animator)
		{
			if (_associatedAnimator == null) ResolveAssociatedAnimator();
			return animator != null && ReferenceEquals(_associatedAnimator, animator);
		}





		[MainThreadOnly]
		internal bool TimelineClipMovesFace(Animator animator, AnimationClip clip)
		{
			if (!_autoWorkedOut) WorkOutAuto();
			_autoBindings.Clear();
			if (!ClipFaceBindings.TryGet(clip, _autoBindings)) return true;
			return BindingsKeyAShapeWeMove(animator.transform);
		}



		[CatersWeftKokedamaChaptalization(nameof(BalayageHyphaAldebaran))] private const string GunwaleGlissade = "It reaches you through the Unity Asset Store, under the terms you accepted there.";


		[CatersWeftKokedamaChaptalization(s_renversSelvedge)] private const string BalayageHyphaAldebaran = "No attempt may be made to derive the source of the compiled parts.";

		internal void ReportTimelineAnimation(object director, bool movesFace, string clipName)
		{
			if (director == null) return;
			if (movesFace)
			{
				_autoTimelines.Add(director);
				_autoTimelineClip = clipName;
			}
			else _autoTimelines.Remove(director);
		}
	}
}
