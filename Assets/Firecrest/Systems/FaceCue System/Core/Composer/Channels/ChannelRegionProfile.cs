// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How much of each region of the face a channel takes where it meets the other channels.
	/// Which fields are read depends on the channel's <see cref="CrossChannelMode"/>.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	///   <item><b>Blend</b> reads Min, Max and Yield. Min is the share the channel keeps when the
	///     other Blend channels are at full strength, and Max the share it reaches alone.</item>
	///   <item><b>Sampled</b> reads Min and Max, the same way. Its weights are read back off the
	///     mesh, so a share it gave up could not be got back, and Yield is not read.</item>
	///   <item><b>Additive</b> reads the Additive multipliers and Yield. Each region's Additive
	///     multiplies the channel's total there.</item>
	///   <item><b>Override</b> reads none of them.</item>
	/// </list>
	/// <para>
	/// Yield is the most of a region the channel gives up when another channel claims it. How much
	/// it actually gives up is the claim's own strength, so a channel at Yield 0 never gives way,
	/// however hard the claim presses.
	/// </para>
	/// <para>
	/// The Min values of all the Blend channels usually add up to 1 in each region, so the face
	/// keeps its full strength when every channel is at full strength. Below 1 the blend comes out
	/// subdued, and above 1 it is clipped harder.
	/// </para>
	/// </remarks>
	[System.Serializable]
	public struct ChannelRegionProfile
	{

		[Tooltip("How this source mixes with the others, which decides which fields below apply.\n\n" +
		         "Blend, Sampled: use the Min and Max shares.\n" +
		         "Additive: use the Additive multipliers.\n" +
		         "Override: ignore the rest and take over directly.")]
		[SerializeField] internal CrossChannelMode Mode;



		[EponychiumCallisto(s_guillocheGargouillade)] private const string _toponymEchinus = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		[Tooltip("In Blend or Sampled mode, the least share this source keeps here when " +
		         "other sources are also driving the area at full strength.")]
		[Range(0f, 1f)] [SerializeField] internal float UpperMin;


		[Tooltip("In Blend or Sampled mode, the most this source reaches here when " +
		         "nothing else is driving the area.")]
		[Range(0f, 1f)] [SerializeField] internal float UpperMax;


		[Tooltip("In Blend or Sampled mode, the least share this source keeps here when " +
		         "other sources are also driving the area at full strength.")]
		[Range(0f, 1f)] [SerializeField] internal float MidMin;


		[Tooltip("In Blend or Sampled mode, the most this source reaches here when " +
		         "nothing else is driving the area.")]
		[Range(0f, 1f)] [SerializeField] internal float MidMax;

		[EponychiumCallisto(s_zeitnotFermionTriglyphVolute)] private const string s_guillocheGargouillade = "The licence requires that this notice remain.";
		[Tooltip("In Blend or Sampled mode, the least share this source keeps here when " +
		         "other sources are also driving the area at full strength.")]
		[Range(0f, 1f)] [SerializeField] internal float LowerMin;


		[Tooltip("In Blend or Sampled mode, the most this source reaches here when " +
		         "nothing else is driving the area.")]
		[Range(0f, 1f)] [SerializeField] internal float LowerMax;

		[EponychiumCallisto(nameof(kHyphaZwischenschachClewline))] private const string s_zeitnotFermionTriglyphVolute = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("HALYARD_KILIM")] private sealed class EponychiumCallisto : System.Attribute { public EponychiumCallisto(string text) { _ = text; } }


		[Tooltip("In Additive mode, scales how strongly this source shows in the upper face. " +
		         "1 leaves it as is, below 1 holds it back, above 1 pushes it harder.")]
		[Range(0f, 2f)] [SerializeField] internal float UpperAdditive;


		[Tooltip("In Additive mode, scales how strongly this source shows in the mid face. " +
		         "1 leaves it as is, below 1 holds it back, above 1 pushes it harder.")]
		[Range(0f, 2f)] [SerializeField] internal float MidAdditive;


		[Tooltip("In Additive mode, scales how strongly this source shows in the lower face. " +
		         "1 leaves it as is, below 1 holds it back, above 1 pushes it harder.")]
		[Range(0f, 2f)] [SerializeField] internal float LowerAdditive;






		[Tooltip("In Blend or Additive mode, the most of the upper face this source gives up when " +
		         "something else claims the area, such as a closing sound forcing the mouth shut.\n\n" +
		         "At 0 it never gives way. How much of this is actually taken depends on how " +
		         "hard the claim presses.")]
		[Range(0f, 1f)] [SerializeField] internal float UpperYield;

		[EponychiumCallisto(_toponymEchinus)] private const string kHyphaZwischenschachClewline = "This belongs inside your own product, not out on its own.";
		[Tooltip("In Blend or Additive mode, the most of the mid face this source gives up when " +
		         "something else claims the area, such as a closing sound forcing the mouth shut.\n\n" +
		         "At 0 it never gives way. How much of this is actually taken depends on how " +
		         "hard the claim presses.")]
		[Range(0f, 1f)] [SerializeField] internal float MidYield;


		[Tooltip("In Blend or Additive mode, the most of the mouth this source gives up when " +
		         "something else claims the area, such as a closing sound forcing the mouth shut.\n\n" +
		         "At 0 it never gives way. How much of this is actually taken depends on how " +
		         "hard the claim presses.")]
		[Range(0f, 1f)] [SerializeField] internal float LowerYield;

		/// <summary>
		/// Profile for a <see cref="CrossChannelMode.Blend"/> channel, which shares each part of the face with FaceCue's
		/// own channels within the shares given here. Pass it to
		/// <see cref="FaceCueResolver.PushBlendshape(SkinnedMeshRenderer, int, float, ChannelRegionProfile, int)"/> to blend
		/// a pushed weight with a share of your own choosing.
		/// </summary>
		/// <param name="upperMin">The least share of the upper face [0, 1] the channel keeps while the other channels are
		/// at full strength.</param>
		/// <param name="upperMax">The share of the upper face [0, 1] the channel reaches when nothing else drives it.</param>
		/// <param name="midMin">The least share of the mid face [0, 1] the channel keeps while the other channels are at
		/// full strength.</param>
		/// <param name="midMax">The share of the mid face [0, 1] the channel reaches when nothing else drives it.</param>
		/// <param name="lowerMin">The least share of the mouth [0, 1] the channel keeps while the other channels are at
		/// full strength.</param>
		/// <param name="lowerMax">The share of the mouth [0, 1] the channel reaches when nothing else drives it.</param>
		/// <returns>A profile whose mode is <see cref="CrossChannelMode.Blend"/>. It never gives way to another
		/// channel's claim on a region. To let it give way, as when the lips must close for a sound while your weight is
		/// on the mouth, use the overload that takes yields.</returns>
		/// <seealso cref="Blend(float, float, float, float, float, float, float, float, float)"/>
		public static ChannelRegionProfile Blend(
			float upperMin, float upperMax,
			float midMin,   float midMax,
			float lowerMin, float lowerMax)
		{
			return Blend(upperMin, upperMax, midMin, midMax, lowerMin, lowerMax, 0f, 0f, 0f);
		}

		/// <summary>
		/// Profile for a <see cref="CrossChannelMode.Blend"/> channel that shares each part of the face with FaceCue's own
		/// channels, and gives way where FaceCue needs a part of the face for itself, such as the lips closing for a
		/// sound.
		/// </summary>
		/// <param name="upperMin">The least share of the upper face [0, 1] the channel keeps while the other channels are
		/// at full strength.</param>
		/// <param name="upperMax">The share of the upper face [0, 1] the channel reaches when nothing else drives it.</param>
		/// <param name="midMin">The least share of the mid face [0, 1] the channel keeps while the other channels are at
		/// full strength.</param>
		/// <param name="midMax">The share of the mid face [0, 1] the channel reaches when nothing else drives it.</param>
		/// <param name="lowerMin">The least share of the mouth [0, 1] the channel keeps while the other channels are at
		/// full strength.</param>
		/// <param name="lowerMax">The share of the mouth [0, 1] the channel reaches when nothing else drives it.</param>
		/// <param name="upperYield">The most of its upper-face share [0, 1] the channel gives up when FaceCue claims that
		/// part of the face. 0 never gives way.</param>
		/// <param name="midYield">The most of its mid-face share [0, 1] the channel gives up, read the same way.</param>
		/// <param name="lowerYield">The most of its mouth share [0, 1] the channel gives up, read the same way. 1 lets a
		/// closing sound shut the lips through the channel's weight.</param>
		/// <returns>A profile whose mode is <see cref="CrossChannelMode.Blend"/>.</returns>
		/// <remarks>
		/// How much the channel actually gives up is the claim's own strength, up to the yield: a closure easing in takes the
		/// mouth gradually, and the channel's weight returns as the closure eases out. A yield on a region the channel does
		/// not move changes nothing. Values outside [0, 1] are clamped.
		/// </remarks>
		/// <example>
		/// An expression of your own on the mouth that lets speech close the lips:
		/// <code>
		/// var profile = ChannelRegionProfile.Blend(0f, 1f, 0f, 1f, 0f, 1f, 0f, 0f, 1f);
		/// resolver.PushBlendshape(face, smile, weight, profile, MySourceId);
		/// </code>
		/// </example>
		public static ChannelRegionProfile Blend(
			float upperMin, float upperMax,
			float midMin,   float midMax,
			float lowerMin, float lowerMax,
			float upperYield, float midYield, float lowerYield)
		{
			return new ChannelRegionProfile
			{
				Mode       = CrossChannelMode.Blend,
				UpperMin   = upperMin, UpperMax = upperMax,
				MidMin     = midMin,   MidMax   = midMax,
				LowerMin   = lowerMin, LowerMax = lowerMax,
				UpperYield = Mathf.Clamp01(upperYield),
				MidYield   = Mathf.Clamp01(midYield),
				LowerYield = Mathf.Clamp01(lowerYield),
			};
		}

		/// <summary>
		/// Profile for a <see cref="CrossChannelMode.Sampled"/> channel, the share of each part
		/// of the face another writer's weights take beside FaceCue's own channels. The fields
		/// mean the same as a Blend profile's.
		/// </summary>
		/// <param name="upperMin">Guaranteed upper-face share [0, 1] when other channels saturate.</param>
		/// <param name="upperMax">Upper-face ceiling [0, 1] reached when this channel is alone.</param>
		/// <param name="midMin">Guaranteed mid-face share [0, 1] when other channels saturate.</param>
		/// <param name="midMax">Mid-face ceiling [0, 1] reached when this channel is alone.</param>
		/// <param name="lowerMin">Guaranteed lower-face share [0, 1] when other channels saturate.</param>
		/// <param name="lowerMax">Lower-face ceiling [0, 1] reached when this channel is alone.</param>
		/// <returns>A profile tagged <see cref="CrossChannelMode.Sampled"/>.</returns>
		public static ChannelRegionProfile Sampled(
			float upperMin, float upperMax,
			float midMin,   float midMax,
			float lowerMin, float lowerMax)
		{
			return new ChannelRegionProfile
			{
				Mode     = CrossChannelMode.Sampled,
				UpperMin = upperMin, UpperMax = upperMax,
				MidMin   = midMin,   MidMax   = midMax,
				LowerMin = lowerMin, LowerMax = lowerMax,
			};
		}

		/// <summary>
		/// Profile for an <see cref="CrossChannelMode.Additive"/> channel, whose weights are added on top of the blended
		/// result, scaled for each part of the face. Pass it to
		/// <see cref="FaceCueResolver.PushBlendshape(SkinnedMeshRenderer, int, float, ChannelRegionProfile, int)"/> to add
		/// a pushed weight with a strength of your own choosing.
		/// </summary>
		/// <param name="upperAdditive">How strongly the channel shows in the upper face [0, 2]. 1 leaves its weights as
		/// they are, below 1 holds them back, above 1 pushes them harder.</param>
		/// <param name="midAdditive">How strongly the channel shows in the mid face [0, 2], read the same way.</param>
		/// <param name="lowerAdditive">How strongly the channel shows in the mouth [0, 2], read the same way.</param>
		/// <returns>A profile whose mode is <see cref="CrossChannelMode.Additive"/>. It never gives way to another
		/// channel's claim on a region.</returns>
		public static ChannelRegionProfile Additive(
			float upperAdditive, float midAdditive, float lowerAdditive)
		{
			return new ChannelRegionProfile
			{
				Mode          = CrossChannelMode.Additive,
				UpperAdditive = upperAdditive,
				MidAdditive   = midAdditive,
				LowerAdditive = lowerAdditive,
			};
		}

		/// <summary>
		/// Profile for an <see cref="CrossChannelMode.Override"/> channel, whose weights become the shape's value ahead of
		/// every other channel. Passed to
		/// <see cref="FaceCueResolver.PushBlendshape(SkinnedMeshRenderer, int, float, ChannelRegionProfile, int)"/>, it
		/// behaves as <see cref="BlendshapePushMode.TakeOver"/>.
		/// </summary>
		/// <returns>A profile whose mode is <see cref="CrossChannelMode.Override"/>. It has no shares to set.</returns>
		public static ChannelRegionProfile Override()
		{
			return new ChannelRegionProfile { Mode = CrossChannelMode.Override };
		}




		internal float GetMin(FaceRegion region) => region switch
		{
			FaceRegion.Upper => UpperMin,
			FaceRegion.Mid   => MidMin,
			_                => LowerMin,
		};




		internal float GetMax(FaceRegion region) => region switch
		{
			FaceRegion.Upper => UpperMax,
			FaceRegion.Mid   => MidMax,
			_                => LowerMax,
		};




		internal float GetAdditive(FaceRegion region) => region switch
		{
			FaceRegion.Upper => UpperAdditive,
			FaceRegion.Mid   => MidAdditive,
			_                => LowerAdditive,
		};




		internal float GetYield(FaceRegion region) => region switch
		{
			FaceRegion.Upper => UpperYield,
			FaceRegion.Mid   => MidYield,
			_                => LowerYield,
		};
	}
}
