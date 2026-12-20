// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

	public partial class EyesDriver
	{
		/// <summary>Has no effect. Always reads false.</summary>
		[Obsolete("No longer has an effect.")]
		public bool BiomechanicalStopShortEnabled
		{
			get => false;
			set { }
		}

		/// <summary>Has no effect. Always reads false.</summary>
		[Obsolete("No longer has an effect.")]
		public bool BiomechanicalSettlingEnabled
		{
			get => false;
			set { }
		}

		/// <summary>Has no effect. Always reads true.</summary>
		[Obsolete("No longer has an effect.")]
		public bool BiomechanicalFollowThroughResidualMode
		{
			get => true;
			set { }
		}

		/// <summary>Has no effect. Always reads 6.</summary>
		[Obsolete("No longer has an effect.")]
		public float BiomechanicalFollowThroughResidualAzDeg
		{
			get => 6f;
			set { }
		}

		/// <summary>Has no effect. Always reads 6.</summary>
		[Obsolete("No longer has an effect.")]
		public float BiomechanicalFollowThroughResidualElDeg
		{
			get => 6f;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.85.</summary>
		[Obsolete("No longer has an effect.")]
		public float BiomechanicalFollowThroughFraction
		{
			get => 0.85f;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.8.</summary>
		[Obsolete("No longer has an effect.")]
		public float BiomechanicalFollowThroughSec
		{
			get => 0.8f;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.5.</summary>
		[Obsolete("No longer has an effect.")]
		public float ShareRatioWithinReachSetting
		{
			get => 0.5f;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.5.</summary>
		[Obsolete("No longer has an effect.")]
		public float ShareRatioBeyondReachSetting
		{
			get => 0.5f;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.5.</summary>
		[Obsolete("No longer has an effect.")]
		public float PeripheryPreferenceWithinReachSetting
		{
			get => 0.5f;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.5.</summary>
		[Obsolete("No longer has an effect.")]
		public float PeripheryPreferenceBeyondReachSetting
		{
			get => 0.5f;
			set { }
		}

		/// <summary>Has no effect. Always reads false.</summary>
		[Obsolete("No longer has an effect.")]
		public bool OutOfReachAccelerateSetting
		{
			get => false;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.5.</summary>
		[Obsolete("No longer has an effect.")]
		public float AddressIntentDefaultSetting
		{
			get => 0.5f;
			set { }
		}

		/// <summary>Has no effect. Always reads 3.</summary>
		[Obsolete("No longer has an effect.")]
		public float TrunkSettleProximityMarginSetting
		{
			get => 3f;
			set { }
		}

		/// <summary>Has no effect. Always reads 2.5.</summary>
		[Obsolete("No longer has an effect.")]
		public float TrunkReliefEaseSecSetting
		{
			get => 2.5f;
			set { }
		}

		/// <summary>Has no effect. Always reads 1.</summary>
		[Obsolete("No longer has an effect. To keep the body out of looks, turn off TrunkParticipatesAtSettleSetting.")]
		public float TrunkRelief01Setting
		{
			get => 1f;
			set { }
		}

		/// <summary>Has no effect. Always reads true.</summary>
		[Obsolete("Use TrunkParticipatesAtSettleSetting.")]
		public bool TrunkParticipatesAtReliefSetting
		{
			get => true;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.55. <see cref="LeanBackKeptDistanceSetting"/> sets how close something may come.</summary>
		[Obsolete("No longer has an effect. Use LeanBackKeptDistanceSetting.")]
		public float LeanBackRangeSetting
		{
			get => 0.55f;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.2.</summary>
		[Obsolete("No longer has an effect.")]
		public float LeanBackCounterCurveSetting
		{
			get => 0.2f;
			set { }
		}

		/// <summary>Has no effect. Always reads 0.4.</summary>
		[Obsolete("No longer has an effect.")]
		public float LeanBackHeadLeadSecSetting
		{
			get => 0.4f;
			set { }
		}

		/// <summary>
		/// Tells the character where its look target is. The second argument has no effect, so this is the same
		/// call as <see cref="NoticeLookTarget(Vector3)"/>.
		/// </summary>
		/// <param name="worldPosition">Where the character should now believe its target is, in world space.</param>
		/// <param name="addressIntent01">Not used.</param>
		/// <remarks>
		/// How much a look turns the head and body toward its target is set with the look, through
		/// <see cref="LookStyle.LookBalance"/> on <see cref="FaceCueBrain.SetLookTarget(object, Transform, in LookStyle)"/>.
		/// </remarks>
		/// <seealso cref="NoticeLookTarget(Vector3)"/>
		/// <seealso cref="LookStyle.LookBalance"/>
		[Obsolete("Use NoticeLookTarget(Vector3). The second argument no longer has an effect. How much a look turns the " +
		          "head and body is set with the look: give FaceCueBrain.SetLookTarget a LookStyle with a LookBalance.")]
		public void NoticeLookTarget(Vector3 worldPosition, float addressIntent01)
			=> NoticeLookTarget(worldPosition);
	}
}
