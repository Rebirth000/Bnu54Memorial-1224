// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue.OneClick
{






	/// <summary>
	/// How the wizard recognises a family's rig: a list of signals tested against a character's
	/// names, each adding its weight to the family's score when it matches. The wizard offers the
	/// family that scores highest.
	/// </summary>
	/// <remarks>
	/// A required signal that matches nothing makes the family score zero, however well the rest
	/// match. A family with no signals is never detected, and is only set up when picked by hand.
	/// </remarks>
	[Serializable]
	public class FamilyFingerprint
	{
		/// <summary>
		/// Settles close calls between families. Among the families that score within the detection
		/// margin of the best score, the higher priority is offered, so give a more specific family a
		/// higher priority than a generic one it overlaps. When the closest of them share a priority,
		/// the wizard asks the user to choose.
		/// </summary>
		public int priority;

		/// <summary>The signals tested against the character's names.</summary>
		public FingerprintSignal[] signals;
	}

	/// <summary>Which of a character's names a <see cref="FingerprintSignal"/> is tested against.</summary>
	public enum SignalKind
	{
		/// <summary>The character's blendshape names.</summary>
		BlendshapeRegex,
		/// <summary>The character's bone names.</summary>
		BoneRegex,
	}

	/// <summary>
	/// One test in a family's fingerprint: a regular expression over the character's blendshape or
	/// bone names, how much a match counts, and whether the family needs it.
	/// </summary>
	[Serializable]
	public class FingerprintSignal
	{
		/// <summary>Whether the pattern is tested against blendshape names or bone names.</summary>
		public SignalKind kind;

		/// <summary>
		/// A regular expression, matched without regard to case against each name of that kind as
		/// the rig writes it, before any normalisation. One matching name is enough. A pattern that
		/// is not a valid regular expression never matches.
		/// </summary>
		public string pattern;

		/// <summary>
		/// How much a match adds to the family's score. Give the names only your pipeline produces
		/// more weight than generic ones.
		/// </summary>
		public float weight = 1f;

		/// <summary>
		/// True to make the family score zero unless this signal matches. Give it to a name only
		/// your pipeline produces, so the family never scores on someone else's rig.
		/// </summary>
		public bool required;
	}
}
