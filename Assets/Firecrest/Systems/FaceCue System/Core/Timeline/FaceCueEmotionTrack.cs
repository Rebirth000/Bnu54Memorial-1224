// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_TIMELINE
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue
{









	/// <summary>
	/// Timeline track that plays emotions on a character. Bind the character's
	/// <see cref="FaceCueBrain"/> and author <see cref="FaceCueEmotionClip"/>s on
	/// it: a single emotion spanning the clip, or a baked emotion cue file.
	/// </summary>
	/// <remarks>
	/// Emotion is the additive channel: clips on this track layer with each
	/// other, with a playing line's emotion, and with script-driven
	/// <c>Play</c> calls, rather than replacing them. Overlapping clips are both
	/// fully on, and how they combine is the character's own blend setting.
	/// <para>
	/// On a clip playing a single emotion, the ease-in and ease-out lengths are
	/// that emotion's rise and fall, so it arrives and leaves the way it does on
	/// a spoken line, each expression in its authored order and on its own curve.
	/// On a clip playing a cue file they stay a plain fade of the recording.
	/// </para>
	/// </remarks>
	[DisplayName("FaceCue/Emotion")]
	[TrackColor(0.85f, 0.55f, 0.30f)]
	[TrackBindingType(typeof(FaceCueBrain))]
	[TrackClipType(typeof(FaceCueEmotionClip))]
	public sealed class FaceCueEmotionTrack : TrackAsset
	{












		protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
		{
			Playable playable = base.CreatePlayable(graph, gameObject, clip);

			if (playable.IsValid() && playable.GetPlayableType() == typeof(FaceCueEmotionClipBehaviour))
				((ScriptPlayable<FaceCueEmotionClipBehaviour>)playable).GetBehaviour().TrackClip = clip;

			return playable;
		}
	}
}
#endif
