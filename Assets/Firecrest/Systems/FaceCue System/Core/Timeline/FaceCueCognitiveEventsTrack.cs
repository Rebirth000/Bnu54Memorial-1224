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
	/// Timeline track for a character's thinking. Bind the character's <see cref="FaceCueBrain"/> and author
	/// <see cref="FaceCueThinkingClip"/>s on it, one per thought.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A Thinking clip does on a cutscene what a Thinking tag does on a spoken line: the character thinks for
	/// the length of the clip, and looks away for it. While a clip plays it has the thinking to itself, so a
	/// Thinking tag on a line playing underneath it adds nothing.
	/// </para>
	/// <para>
	/// Clips play in play mode only. Pausing the Timeline holds the look-away where it is. Clips do not blend
	/// or ease. Where two overlap, the later one takes over the look.
	/// </para>
	/// </remarks>
	[DisplayName("FaceCue/Cognitive Events")]
	[TrackColor(0.58f, 0.50f, 0.85f)]
	[TrackBindingType(typeof(FaceCueBrain))]
	[TrackClipType(typeof(FaceCueThinkingClip))]
	public sealed class FaceCueCognitiveEventsTrack : TrackAsset
	{







		protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
		{
			Playable playable = base.CreatePlayable(graph, gameObject, clip);

			if (playable.IsValid() && playable.GetPlayableType() == typeof(FaceCueThinkingClipBehaviour))
				((ScriptPlayable<FaceCueThinkingClipBehaviour>)playable).GetBehaviour().TrackClip = clip;

			return playable;
		}
	}
}
#endif
