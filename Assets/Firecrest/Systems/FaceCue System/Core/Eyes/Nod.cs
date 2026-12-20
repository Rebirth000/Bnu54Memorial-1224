// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// What a request for a nod came to.
	/// </summary>
	public enum NodOutcome
	{
		/// <summary>The nod started.</summary>
		Started = 0,

		/// <summary>A nod was already playing, and this one replaced it.</summary>
		Restarted = 1,

		/// <summary>Nothing played. <see cref="NodResult.Refusal"/> says why.</summary>
		Refused = 2,
	}

	/// <summary>
	/// Why a request for a nod was refused.
	/// </summary>
	public enum NodRefusal
	{
		/// <summary>Not refused.</summary>
		None = 0,

		/// <summary>The Eyes driver is not driving the head: it is disabled, or not set to Active.</summary>
		Inactive = 1,

		/// <summary>The character has no head bone for the nod to move.</summary>
		NoHead = 2,
	}

	/// <summary>
	/// The answer to a request for a nod: whether it played, and when.
	/// </summary>
	public readonly struct NodResult
	{
		/// <summary>Whether the nod started, replaced one already playing, or was refused.</summary>
		public NodOutcome Outcome { get; }

		/// <summary>Why the request was refused, or <see cref="NodRefusal.None"/> when it was not.</summary>
		public NodRefusal Refusal { get; }

		/// <summary>When the nod started, on the character's own clock, in seconds. Zero when refused.</summary>
		public float StartTime { get; }

		/// <summary>True when the nod plays, whether it started fresh or replaced one already playing.</summary>
		public bool Accepted => Outcome != NodOutcome.Refused;

		internal NodResult(NodOutcome outcome, NodRefusal refusal, float startTime)
		{
			Outcome = outcome;
			Refusal = refusal;
			StartTime = startTime;
		}

		internal static NodResult Refused(NodRefusal refusal)
			=> new NodResult(NodOutcome.Refused, refusal, 0f);
	}
}
