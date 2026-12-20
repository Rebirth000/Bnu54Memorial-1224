// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Prosody drive selection for baked speech (cue / neural clips). Persisted independently of
	/// the live selection so a character configured for both keeps each choice, and the runtime
	/// picks whichever matches the clip's resolved speech mode.
	/// </summary>
	public enum ProsodyBakedSelection
	{
		/// <summary>No prosody-driven brow or head motion on baked clips.</summary>
		None,

		/// <summary>Per-frame followers: the brow raise and energy head nod off the baked prosody signals.</summary>
		BakedSignal,

		/// <summary>A coordinated brow-and-head beat on the stressed syllables. Baked only, it needs stress data.</summary>
		Emphasis,
	}

	/// <summary>
	/// Prosody drive selection for live speech (mic / viseme stream). Emphasis is unavailable live
	/// since it needs baked stress data, so the live set offers only the per-frame signal follower.
	/// </summary>
	public enum ProsodyLiveSelection
	{
		/// <summary>No prosody-driven brow or head motion on live speech.</summary>
		None,

		/// <summary>Per-frame followers: the brow raise and energy head nod off the live signal.</summary>
		LiveSignal,
	}
}
