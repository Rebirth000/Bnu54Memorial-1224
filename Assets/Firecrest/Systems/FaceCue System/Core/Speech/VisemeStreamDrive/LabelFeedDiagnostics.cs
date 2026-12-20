// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{





















	internal enum LabelPumpStop
	{

		Pumped,


		NoSpeakerContext,


		NotLiveSource,


		UnsupportedReads,


		NoClip,


		NotStreamMode,


		MicBacked,


		NoManualFeed,
	}

	/// <summary>
	/// Why the manual feed did or did not recognize hops on its last advance.
	/// </summary>
	/// <remarks>
	/// <see cref="NoCompleteHop"/> is the normal resting value between hops, since the feed
	/// only produces when a whole hop of audio has been passed. Sustained across many frames
	/// it means the fed position is not advancing.
	/// </remarks>
	public enum LabelFeedStop
	{
		/// <summary>The last advance recognized at least one hop.</summary>
		Producing,

		/// <summary>The feed is not engaged, so nothing has advanced it.</summary>
		NotEngaged,

		/// <summary>The recognizer has no native context to feed.</summary>
		NoContext,

		/// <summary>No clip was handed to the advance.</summary>
		NoClip,

		/// <summary>The clip's audio data is not loaded yet, so its samples cannot be read.</summary>
		ClipLoading,

		/// <summary>The clip's sample rate or channel count is unusable. Mono and stereo only.</summary>
		UnsupportedFormat,

		/// <summary>The fed position has passed the end of the clip's samples.</summary>
		PastClipEnd,

		/// <summary>Less than one whole hop of new audio since the last advance.</summary>
		NoCompleteHop,
	}

	/// <summary>
	/// Snapshot of the manual label feed's state, read once per frame by the driver's verbose
	/// trace and by the inspector's chain readouts.
	/// </summary>
	/// <remarks>
	/// <see cref="LastHopPeak"/> is the reading that matters most: a feed producing
	/// hops whose peak reads silence is looking at the wrong audio, while a feed producing no
	/// hops at all never ran.
	/// </remarks>
	public readonly struct LabelFeedStatus
	{
		/// <summary>Whether the manual feed is engaged and owns the recognizer's input.</summary>
		public readonly bool Engaged;

		/// <summary>Whether the recognizer holds a live native context.</summary>
		public readonly bool ContextReady;

		/// <summary>Outcome of the most recent advance.</summary>
		public readonly LabelFeedStop Stop;

		/// <summary>Hops recognized on the most recent advance. 0 on a frame that produced nothing.</summary>
		public readonly int HopsLastAdvance;

		/// <summary>Hops recognized since the feed was created. Monotonic, unlike the per-anchor
		/// count, so a feed that keeps re-anchoring still reads as having produced.</summary>
		public readonly long HopsTotal;

		/// <summary>Peak absolute sample of the most recently fed hop, -1 before any hop.</summary>
		public readonly float LastHopPeak;

		/// <summary>
		/// Creates a status snapshot.
		/// </summary>
		/// <param name="engaged">Whether the manual feed is engaged.</param>
		/// <param name="contextReady">Whether the recognizer holds a live native context.</param>
		/// <param name="stop">Outcome of the most recent advance.</param>
		/// <param name="hopsLastAdvance">Hops recognized on the most recent advance.</param>
		/// <param name="hopsTotal">Hops recognized since the feed was created.</param>
		/// <param name="lastHopPeak">Peak absolute sample of the most recently fed hop.</param>
		public LabelFeedStatus(bool engaged, bool contextReady, LabelFeedStop stop,
			int hopsLastAdvance, long hopsTotal, float lastHopPeak)
		{
			Engaged = engaged;
			ContextReady = contextReady;
			Stop = stop;
			HopsLastAdvance = hopsLastAdvance;
			HopsTotal = hopsTotal;
			LastHopPeak = lastHopPeak;
		}

		/// <summary>A status for a source with no manual feed capability at all.</summary>
		public static LabelFeedStatus None =>
			new LabelFeedStatus(false, false, LabelFeedStop.NotEngaged, 0, 0, -1f);
	}
}
