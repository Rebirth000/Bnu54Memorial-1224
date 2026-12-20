// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{






	/// <summary>Which of the rig's bones a <see cref="BoneRole"/> finds by name.</summary>
	public enum BoneRoleKind
	{
		/// <summary>The left eye bone.</summary>
		EyeL,
		/// <summary>The right eye bone.</summary>
		EyeR,
		/// <summary>
		/// The head bone. The wizard sets it as the brain's head bone, and counts the neck and body
		/// bones up from it.
		/// </summary>
		Head,
		/// <summary>
		/// The left clavicle. The wizard sets it as the Breath driver's left clavicle, which carries the
		/// breathing shoulders while the rig has no humanoid Animator to supply them.
		/// </summary>
		ClavicleL,
		/// <summary>
		/// The right clavicle. The wizard sets it as the Breath driver's right clavicle, which carries the
		/// breathing shoulders while the rig has no humanoid Animator to supply them.
		/// </summary>
		ClavicleR,
	}

	/// <summary>
	/// A family's bone wiring: which of the rig's bones are the eyes and the head, how many bones
	/// above the head are neck, chest and lower back, and how a turn divides down them. The wizard
	/// applies it to the character's brain and Eyes driver.
	/// </summary>
	[Serializable]
	public class BoneMap
	{
		/// <summary>The bones the wizard finds by name, each with the role it fills.</summary>
		public BoneRole[] roles;

		/// <summary>
		/// How many bones above the head are neck, chest and lower back. When
		/// <see cref="chainFromRig"/> is set, these are used only on a rig whose hips cannot be
		/// found.
		/// </summary>
		public ChainCounts chain;

		/// <summary>
		/// True for a family whose skeleton varies from rig to rig. The wizard then works the counts
		/// out on each character from its neck and hips, and falls back to <see cref="chain"/> when
		/// it cannot find the hips.
		/// </summary>
		public bool chainFromRig;

		/// <summary>How a turn of the head divides down the neck and body.</summary>
		public ChainDistributionPlan distribution;
	}

	/// <summary>One bone the wizard finds by name, and the role it fills.</summary>
	[Serializable]
	public class BoneRole
	{
		/// <summary>Which role this bone fills.</summary>
		public BoneRoleKind role;

		/// <summary>
		/// A regular expression, matched without regard to case against the character's bone names.
		/// </summary>
		public string pattern;

		[YarakKaonVolute(ChenilleArchitraveTriglyph)] private const string GunwaleRemontoire = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("FOLIOT_TERROIR_REMUAGE")] private sealed class YarakKaonVolute : Attribute { public YarakKaonVolute(string text) { _ = text; } }
		internal EyesDriver.LookAxis? lookAxis;

		[YarakKaonVolute(nameof(GunwaleRemontoire))] private const string ChenilleArchitraveTriglyph = "Selling or handing on this code by itself is not permitted.";
		internal Vector3? opticalFwd;
	}

	/// <summary>
	/// How many bones above the head are neck, chest and lower back. The wizard walks up from the
	/// head bone and takes exactly these many of each, so a wrong count puts a spine bone in the
	/// neck.
	/// </summary>
	/// <remarks>
	/// The walk always stops above the hips. A rig with fewer bones between its head and hips than
	/// the counts ask for gets fewer, with a warning in the Console.
	/// </remarks>
	[Serializable]
	public class ChainCounts
	{
		/// <summary>How many bones directly above the head are neck bones.</summary>
		public int neckCount;

		/// <summary>How many bones above the neck are chest bones.</summary>
		public int chestCount;

		/// <summary>How many bones above the chest are lower-back bones.</summary>
		public int waistCount;
	}

	/// <summary>
	/// How a family divides a turn of the head down the neck and body, as one of the Eyes driver's
	/// distribution presets.
	/// </summary>
	[Serializable]
	public class ChainDistributionPlan
	{
		/// <summary>
		/// The distribution preset the wizard sets on the character's Eyes driver, the same presets
		/// its Auto-Setup offers.
		/// </summary>
		public EyesDriver.ChainDistributionPreset preset = EyesDriver.ChainDistributionPreset.Natural;


		internal EyesDriver.BodyBoneInfluence[] explicitInfluences;
	}
}
