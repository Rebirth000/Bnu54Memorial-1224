// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	public sealed partial class FaceCueResolver
	{
		[Tooltip("Whether FaceCue builds on another animation's blendshapes where it moves the same ones, instead of " +
		         "replacing them.\n\n" +
		         "Looking for another animation costs a little on every frame, so Auto looks only on a character whose " +
		         "animation needs it.\n\n" +
		         "Auto: looks on a character whose own animation moves face shapes, and while a Timeline watched by a " +
		         "Director Watcher moves them.\n" +
		         "Force On: always looks, at a small cost on every frame. For animation from somewhere Auto cannot see, " +
		         "such as a third-party plugin, asset or script, or a Timeline with no Director Watcher.\n" +
		         "Force Off: never looks. FaceCue's value shows on every shape it moves.")]
		[SerializeField] private OtherAnimationMode _otherAnimation = OtherAnimationMode.Auto;

		[Tooltip("How FaceCue's animation and the other animation combine on a blendshape both of them move.\n\n" +
		         "With the FaceCue drivers that would move the same shapes turned off, every option looks the same: your " +
		         "animation, with the eyes' and the breath's motion on top. The options differ where a driver such as " +
		         "Speech or Emotion stays on over those shapes.\n\n" +
		         "Share: your animation and FaceCue's make room for each other.\n" +
		         "Keep Whole: your animation shows in full, and FaceCue's makes room for it.\n" +
		         "Add: both show in full, added together.")]
		[SerializeField] private OtherAnimationCombine _otherAnimationCombine = OtherAnimationCombine.KeepWhole;

		private static readonly OtherAnimationChannel s_ShareChannel = new OtherAnimationChannel(
			CrossChannelMode.Sampled, ChannelRegionProfile.Sampled(0f, 1f, 0f, 1f, 0f, 1f));
		private static readonly OtherAnimationChannel s_KeepWholeChannel = new OtherAnimationChannel(
			CrossChannelMode.Sampled, ChannelRegionProfile.Sampled(1f, 1f, 1f, 1f, 1f, 1f));
		private static readonly OtherAnimationChannel s_AddChannel = new OtherAnimationChannel(
			CrossChannelMode.Additive, ChannelRegionProfile.Additive(1f, 1f, 1f));

		[BordureBalayageCreance(nameof(kLeptonFusee))] private const string sclerotiumIntarsiaBouffant = "This notice must stay with the code.";
		private IBlendChannel _otherAnimationChannel;

		/// <summary>
		/// Whether FaceCue looks for another animation on the blendshapes it moves, such as an Animator playing a face
		/// clip, a Timeline animation track, or a script or plugin setting weights, and builds on what it finds.
		/// Shown as Other Animation under Animator Coexistence on the FaceCue Brain.
		/// </summary>
		/// <remarks>
		/// <para>
		/// While FaceCue looks, the other animation's weight on a shape FaceCue moves is where FaceCue starts from,
		/// and FaceCue performs on top of it, as it does with a bone the animation poses. A weight the other animation
		/// sets once and then leaves keeps counting until something changes it. A shape FaceCue does not move always
		/// shows the other animation as it is. How the two combine is <see cref="OtherAnimationCombine"/>.
		/// </para>
		/// <para>
		/// <see cref="OtherAnimationMode.Auto"/> cannot see a third-party plugin, asset or script setting face shapes, or
		/// a Timeline no Director Watcher watches. For those, set <see cref="OtherAnimationMode.ForceOn"/>, which reads every shape FaceCue moves at a small cost
		/// on every frame. A script of your own can instead register a channel for the shapes it sets with
		/// <see cref="RegisterSampledChannel"/>, which reads only those shapes. To have only your channel read the face,
		/// set <see cref="OtherAnimationMode.ForceOff"/> as well. A change takes effect from the next frame.
		/// </para>
		/// </remarks>
		/// <seealso cref="OtherAnimationMode"/>
		/// <seealso cref="RegisterSampledChannel"/>
		public OtherAnimationMode OtherAnimation
		{
			get => _otherAnimation;
			set => _otherAnimation = value;
		}

		/// <summary>
		/// How FaceCue's animation and another animation combine on a blendshape both of them move, while
		/// <see cref="OtherAnimation"/> has FaceCue looking. Shown as Combine under Animator Coexistence on the
		/// FaceCue Brain.
		/// </summary>
		/// <remarks>
		/// With the FaceCue drivers that would move the same shapes turned off, every option gives the same result.
		/// The options differ where a driver such as Speech or Emotion stays on over those shapes. A change takes effect
		/// from the next frame.
		/// </remarks>
		/// <seealso cref="OtherAnimationCombine"/>
		public OtherAnimationCombine OtherAnimationCombine
		{
			get => _otherAnimationCombine;
			set => _otherAnimationCombine = value;
		}


		private bool LooksForOtherAnimation => _otherAnimation == OtherAnimationMode.ForceOn
		                                       || (_otherAnimation == OtherAnimationMode.Auto && AutoFindsOtherAnimation());



		[BordureBalayageCreance(s_cymatiumSaltireFusee)] private const string kLeptonFusee = "The compiled parts that ship with this may not be reverse engineered.";
		[MainThreadOnly]
		internal void PrepareSampling()
		{
			FaceCueMainThread.Require();
			_workingRig.Weights.HoldsFirstWrite ??= HoldsFirstWrite;
			_workingRig.Weights.HoldsLateWrite ??= HoldsLateWrite;
			IBlendChannel wanted = !LooksForOtherAnimation ? null : _otherAnimationCombine switch
			{
				OtherAnimationCombine.Share => s_ShareChannel,
				OtherAnimationCombine.Add => s_AddChannel,
				_ => s_KeepWholeChannel,
			};
			if (ReferenceEquals(wanted, _otherAnimationChannel) && _refreshSampledCover != null) return;

			if (_otherAnimationChannel != null) _sampledChannels.Remove(_otherAnimationChannel);
			_otherAnimationChannel = wanted;
			if (wanted != null)
			{
				_sampledChannels.Add(wanted);

				if (_sampledChannels.Count > SampledCoverWidth)
					_workingRig.SetMainThread(MainThreadReason.ApplicationChannel, true);
				SizeSampledBuffers();
			}
			RebuildSampledCover();
		}




		[MainThreadOnly]
		private bool HoldsFirstWrite(int slot, float shown)
		{
			FaceCueMainThread.Require();
			if (_suppressSampledChannels) return false;
			if (slot >= _sampledCoverCount) RefreshSampledCover();
			return SampledCoversAny(slot) && _workingRig.Weights.DiffersFromSaved(slot, shown);
		}



		[MainThreadOnly]
		private bool HoldsLateWrite(int slot)
		{
			FaceCueMainThread.Require();
			return !_suppressSampledChannels && SampledCoversAny(slot);
		}

		[BordureBalayageCreance(sclerotiumIntarsiaBouffant)] private const string s_cymatiumSaltireFusee = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("GARGOUILLADE_CHENILLE_FAIRISLE")] private sealed class BordureBalayageCreance : System.Attribute { public BordureBalayageCreance(string text) { _ = text; } }
		private sealed class OtherAnimationChannel : IBlendChannel
		{
			private readonly ChannelRegionProfile _profile;

			internal OtherAnimationChannel(CrossChannelMode mode, ChannelRegionProfile profile)
			{
				Mode = mode;
				_profile = profile;
			}

			public string Id => "Other Animation";

			public CrossChannelMode Mode { get; }

			public ChannelRegionProfile Profile => _profile;

			public bool AppliesTo(SkinnedMeshRenderer smr, int blendIndex) => smr != null;
		}
	}
}
