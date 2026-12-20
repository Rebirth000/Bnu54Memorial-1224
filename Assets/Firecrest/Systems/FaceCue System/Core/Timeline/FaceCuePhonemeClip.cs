// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_TIMELINE
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// One clip on a <see cref="FaceCuePhonemeTrack"/>: a span of baked phoneme
	/// cues the bound character mouths while the playhead is inside it.
	/// </summary>
	/// <remarks>
	/// Cue data comes from <see cref="CueJson"/> (a baked cue file dropped in
	/// directly) or, when that is empty, from <see cref="RegistryClipId"/>
	/// resolved through the character's normal cue registry chain. Clip In and
	/// Speed are honored, the cues evaluate at the clip's local time.
	/// </remarks>
	public class FaceCuePhonemeClip : PlayableAsset, ITimelineClipAsset
	{
		[Tooltip("The baked phoneme cue file this clip mouths (the .json the baker wrote for the line).")]
		public TextAsset CueJson;

		[Tooltip("Used when no cue file is set above: the clip name to resolve through the character's " +
		         "cue registry, the same lookup a playing voice clip uses.")]
		public string RegistryClipId;

		/// <inheritdoc />
		public ClipCaps clipCaps => ClipCaps.Blending | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

		/// <inheritdoc />
		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			var playable = ScriptPlayable<FaceCuePhonemeClipBehaviour>.Create(graph);
			var behaviour = playable.GetBehaviour();
			behaviour.CueJson = CueJson;
			behaviour.RegistryClipId = RegistryClipId;
			behaviour.DisplayName = name;
			return playable;
		}
	}

	/// <summary>
	/// Per-clip data carrier for the phoneme track. Holds the authored cue
	/// references and lazily resolves them once against the bound character.
	/// The track mixer does the driving, this behaviour only resolves.
	/// </summary>
	public class FaceCuePhonemeClipBehaviour : PlayableBehaviour
	{
		/// <summary>Authored cue JSON, or null.</summary>
		public TextAsset CueJson;

		/// <summary>Registry fallback id, used when <see cref="CueJson"/> is empty.</summary>
		public string RegistryClipId;

		/// <summary>Clip asset name, for diagnostics.</summary>
		public string DisplayName;





		internal TimelineClip TrackClip;

		private const double EndTolerance = 1e-3;

		private PhonemeCueData _phoneme;
		private EmotionCueData _emotion;
		private string _lookupClipId;
		private bool _resolveAttempted;





		internal string LookupClipId => _lookupClipId;


		internal bool CuesPending { get; private set; }








		internal bool AtEnd(Playable playable)
		{
			double end = TrackClip != null
				? TrackClip.clipIn + TrackClip.duration * TrackClip.timeScale
				: playable.GetDuration();
			return playable.GetTime() >= end - EndTolerance;
		}

		/// <summary>
		/// Resolves the clip's cue data against the bound character, once. JSON
		/// parsing needs the character's viseme names, so resolution waits for the
		/// first frame the mixer has the binding.
		/// </summary>
		/// <param name="speaker">The bound character's speaker.</param>
		/// <param name="speech">The bound character's speech driver, for the viseme table.</param>
		/// <param name="phoneme">The resolved phoneme cues, or null.</param>
		/// <param name="emotion">Emotion cues riding the registry entry, or null. JSON clips carry none.</param>
		public void Resolve(SpeakerContext speaker, SpeechDriver speech,
			out PhonemeCueData phoneme, out EmotionCueData emotion)
		{
			if (!_resolveAttempted)
			{
				_resolveAttempted = true;

				if (CueJson != null)
				{

					var names = speech != null ? speech.VisemeNamesOfMap() : null;

					if (names != null && (speaker == null || !speaker.TryGetCueFileData(CueJson, names, out _phoneme)))
					{
						_phoneme = PhonemeCueData.Load(CueJson.text, names, false);
						if (speaker != null) speaker.KeepCueFileData(CueJson, _phoneme);
					}
				}
				else if (!string.IsNullOrEmpty(RegistryClipId) && speaker != null)
				{
					_lookupClipId = RegistryClipId;
					var bundle = speaker.ResolveCueBundle(_lookupClipId);
					_phoneme = bundle.Phoneme;
					_emotion = bundle.Emotion;

					CuesPending = speaker.IsCueLoadPending(_lookupClipId);
					if (CuesPending) _resolveAttempted = false;
				}



			}

			phoneme = _phoneme;
			emotion = _emotion;
		}
	}
}
#endif
