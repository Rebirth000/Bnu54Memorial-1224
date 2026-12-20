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
	/// Timeline track that drives a character's mouth from baked phoneme cue
	/// data, no audio involved. Bind the character's <see cref="FaceCueBrain"/>
	/// and author <see cref="FaceCuePhonemeClip"/>s on it.
	/// </summary>
	/// <remarks>
	/// The mouth is an exclusive channel: when clips overlap in a crossfade, the
	/// stronger clip owns it, switching on the blend midpoint with the pose
	/// carried across on the smoother. Against other mouth owners (a voice line
	/// through the audio path, a script's <c>PlayPhonemes</c>), the most recently
	/// started utterance wins and releases hand back, the channel's normal
	/// arbitration.
	/// </remarks>
	[DisplayName("FaceCue/Phoneme Cues")]
	[TrackColor(0.30f, 0.65f, 0.80f)]
	[TrackBindingType(typeof(FaceCueBrain))]
	[TrackClipType(typeof(FaceCuePhonemeClip))]
	public class FaceCuePhonemeTrack : TrackAsset
	{

		[Tooltip("Whether the lines on this track keep time with their sound.\n\n" +
		         "On: each line follows its sound on an Audio track of the same Timeline, when its character's " +
		         "Timeline Lines Follow is set to Sound.\n" +
		         "Off: every line on this track keeps the Timeline's own time.")]
		[SerializeField] private bool _followSound = true;


		internal bool FollowSound
		{
			get => _followSound;
			set => _followSound = value;
		}

		/// <inheritdoc />
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			var mixer = ScriptPlayable<FaceCuePhonemeMixerBehaviour>.Create(graph, inputCount);


			mixer.GetBehaviour().Track = this;
			return mixer;
		}

		/// <inheritdoc />
		protected override Playable CreatePlayable(PlayableGraph graph, GameObject gameObject, TimelineClip clip)
		{
			Playable playable = base.CreatePlayable(graph, gameObject, clip);


			if (playable.IsValid() && playable.GetPlayableType() == typeof(FaceCuePhonemeClipBehaviour))
				((ScriptPlayable<FaceCuePhonemeClipBehaviour>)playable).GetBehaviour().TrackClip = clip;

			return playable;
		}
	}
}
#endif
