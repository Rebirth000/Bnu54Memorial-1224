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
	/// One clip on a <see cref="FaceCueEmotionTrack"/>: an emotion the bound
	/// character plays while the playhead is inside it.
	/// </summary>
	/// <remarks>
	/// Two authoring modes: leave <see cref="EmotionJson"/> empty and the clip
	/// plays <see cref="EmotionName"/> at <see cref="Intensity"/> across its span,
	/// with the ease lengths as that emotion's own rise and fall. Or drop a baked
	/// emotion cue file in and the clip plays its cues at the clip's local time,
	/// Clip In and Speed honored, the eases a plain fade of the recording.
	/// </remarks>
	public class FaceCueEmotionClip : PlayableAsset, ITimelineClipAsset
	{
		/// <summary>What an emotion clip plays.</summary>
		public enum SourceMode
		{
			/// <summary>A single emotion across the clip, rising and falling over its ease lengths.</summary>
			Emotion,

			/// <summary>A baked emotion cue file, evaluated at the clip's local time.</summary>
			CueFile,
		}

		[Tooltip("What this clip plays.\n\n" +
		         "Emotion: one emotion across the whole clip, rising and falling over the clip's ease lengths.\n" +
		         "Cue File: a baked emotion cue file, played at the clip's local time.")]
		public SourceMode Mode = SourceMode.Emotion;

		[Tooltip("The emotion this clip plays across its span.")]
		public string EmotionName;

		[Tooltip("How strongly the emotion plays.")]
		[Range(0f, 1f)] public float Intensity = 1f;

		[Tooltip("The baked emotion cue file this clip plays (the emotion .json the baker wrote).")]
		public TextAsset EmotionJson;




		/// <summary>
		/// The rule this clip's emotion follows where it meets a different emotion, or
		/// <see cref="EmotionDriver.BlendOverride.Inherit"/> to follow the character's setting.
		/// </summary>
		[Tooltip("Which rule this clip's emotion follows when it meets a different emotion. Leave it on the " +
		         "character's setting unless this one moment wants a different feel.")]
		public EmotionDriver.BlendOverride EmotionBlend = EmotionDriver.BlendOverride.Inherit;

		/// <summary>
		/// The rule this clip's emotion follows where it meets another copy of itself, or
		/// <see cref="EmotionDriver.BlendOverride.Inherit"/> to follow the character's settings.
		/// </summary>
		/// <remarks>
		/// <para>
		/// It covers every copy: two cues of one emotion inside a Cue File clip's recording, and the
		/// same emotion from any other clip, line or script. Left on Inherit, the first follow the
		/// character's Repeat Blend Within and the second its Repeat Blend Between.
		/// </para>
		/// <para>
		/// Repeats only combine by the three Max rules. Additive plays here as Potential Max, and
		/// Weighted Average plays as Contributed Max.
		/// </para>
		/// </remarks>
		[Tooltip("Which rule this clip's emotion follows wherever it meets another copy of itself, inside this " +
		         "clip or from anything else playing it. Leave it on the character's setting unless this one " +
		         "moment wants a different feel.")]
		public EmotionDriver.BlendOverride RepeatBlend = EmotionDriver.BlendOverride.Inherit;

		/// <summary>
		/// Whether this clip leaves a residual mood on the character when its emotion ends, the faint trace a
		/// spoken line leaves behind.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The mood is the last emotion the clip reached, and it arrives as that emotion falls away. It only
		/// plays on a character with Enable Residual Mood on.
		/// </para>
		/// <para>
		/// A clip the playhead leaves before its end, or whose Timeline stops partway through it, follows the
		/// character's interruption setting for a Timeline clip: one that clears the emotion leaves no mood. Any
		/// emotion clip starting clears a mood still standing, the way a new line does, whatever this is set to.
		/// </para>
		/// </remarks>
		[Tooltip("Leaves a faint trace of this clip's emotion on the face after the clip ends, the Residual " +
		         "Mood a spoken line leaves.\n\n" +
		         "Turn it on where the character should carry the feeling into the moment that follows, " +
		         "instead of settling back to a neutral face.")]
		public bool LeaveResidualMood;







		[SerializeField, HideInInspector] private float _seededRise = -1f;
		[SerializeField, HideInInspector] private float _seededFall = -1f;
		[SerializeField, HideInInspector] private bool _riseIsAuthors;
		[SerializeField, HideInInspector] private bool _fallIsAuthors;


		internal bool RiseWasSeeded => _seededRise >= 0f;


		internal bool FallWasSeeded => _seededFall >= 0f;


		internal float SeededRise => _seededRise;


		internal float SeededFall => _seededFall;








		internal bool RiseFollowsEmotion => _seededRise >= 0f && !_riseIsAuthors;


		internal bool FallFollowsEmotion => _seededFall >= 0f && !_fallIsAuthors;







		internal void MarkSeeded(float rise, float fall)
		{
			MarkSeeded(true, rise);
			MarkSeeded(false, fall);
		}







		internal void MarkSeeded(bool isRise, float seconds)
		{
			if (isRise)
			{
				_seededRise = Mathf.Max(0f, seconds);
				_riseIsAuthors = false;
			}
			else
			{
				_seededFall = Mathf.Max(0f, seconds);
				_fallIsAuthors = false;
			}
		}



		internal void MarkAuthors(bool isRise)
		{
			if (isRise) _riseIsAuthors = true;
			else _fallIsAuthors = true;
		}


















		internal void ResolveRiseAndFall(double storedRise, double storedFall, string emotion,
			EmotionLibrary library, float driverRampUp, float driverRampDown,
			out float rise, out float fall)
		{
			rise = RiseFollowsEmotion
				? DefaultFor(emotion, library, driverRampUp, driverRampDown, true)
				: Mathf.Max(0f, (float)storedRise);

			fall = FallFollowsEmotion
				? DefaultFor(emotion, library, driverRampUp, driverRampDown, false)
				: Mathf.Max(0f, (float)storedFall);
		}










		internal static float DefaultFor(string emotion, EmotionLibrary library,
			float driverRampUp, float driverRampDown, bool isRise)
		{
			if (library == null || string.IsNullOrEmpty(emotion))
				return Mathf.Max(0f, isRise ? driverRampUp : driverRampDown);

			return Mathf.Max(0f, EnvelopeComputer.ResolveRamp(
				EmotionCueData.RampUnspecified, emotion, library, driverRampUp, driverRampDown, isRise));
		}

		/// <summary>The name this clip plays, <see cref="EmotionName"/> trimmed.</summary>
		/// <returns>The authored name, trimmed, or null when the clip names nothing.</returns>
		public string ResolveEmotionName() => EmotionVocabulary.Normalize(EmotionName);











		internal static float CueFileFade(TimelineClip trackClip, double clipTime)
		{
			if (trackClip == null) return 1f;

			double easeIn = trackClip.easeInDuration;
			double easeOut = trackClip.easeOutDuration;
			if (easeIn <= Mathf.Epsilon && easeOut <= Mathf.Epsilon) return 1f;





			double scale = trackClip.timeScale;
			double elapsed = scale > 0.0 ? (clipTime - trackClip.clipIn) / scale : clipTime;

			float weight = 1f;

			if (easeIn > Mathf.Epsilon)
				weight *= EvaluateFadeCurve(trackClip.mixInCurve, (float)(elapsed / easeIn));

			if (easeOut > Mathf.Epsilon)
				weight *= EvaluateFadeCurve(trackClip.mixOutCurve,
					(float)((elapsed - (trackClip.duration - easeOut)) / easeOut));

			return weight;
		}



		private static float EvaluateFadeCurve(AnimationCurve curve, float fraction)
		{
			if (curve == null || curve.length == 0) return Mathf.Clamp01(fraction);
			return Mathf.Clamp01(curve.Evaluate(fraction));
		}

		/// <inheritdoc />
		/// <remarks>
		/// A clip playing a single emotion declines Clip In and Speed. There is no recorded content
		/// to skip into, so the emotion covers whatever the clip shows and a shorter clip is simply a
		/// quicker performance. A cue file keeps both, because entering a recording part-way through
		/// and playing it faster are real things to ask for.
		/// <para>
		/// Blending is kept in both modes. Timeline zeroes the ease lengths along with the blend
		/// durations without it, which would take the rise and fall away.
		/// </para>
		/// </remarks>
		public ClipCaps clipCaps => Mode == SourceMode.CueFile
			? ClipCaps.Blending | ClipCaps.ClipIn | ClipCaps.SpeedMultiplier
			: ClipCaps.Blending;

		/// <inheritdoc />
		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			var playable = ScriptPlayable<FaceCueEmotionClipBehaviour>.Create(graph);
			var behaviour = playable.GetBehaviour();
			behaviour.CueFileMode = Mode == SourceMode.CueFile;
			behaviour.Emotion = ResolveEmotionName();
			behaviour.Intensity = Intensity;
			behaviour.EmotionJson = EmotionJson;
			behaviour.DisplayName = name;
			behaviour.Clip = this;
			behaviour.OwnerKey = EmotionClipOwner.KeyFor(owner, this);
			return playable;
		}
	}

	/// <summary>
	/// Runtime driver for one emotion clip: registers a contributor on the bound
	/// character's additive emotion channel and feeds it the clip's local time.
	/// A clip that reaches its end lets its emotion finish its own fall instead of cutting. One cut short, by the
	/// playhead jumping away or the Timeline stopping, follows the character's interruption setting.
	/// </summary>
	/// <remarks>
	/// Timeline's own weight is not consulted. A clip inside the playhead is fully
	/// on, and overlapping clips are both on, so how they meet is the character's
	/// blend setting rather than a crossfade. A cue-file clip is the one exception
	/// and computes its fade from its own ease lengths.
	/// </remarks>
	public class FaceCueEmotionClipBehaviour : PlayableBehaviour
	{
		/// <summary>True when the clip plays a baked cue file instead of a single emotion.</summary>
		public bool CueFileMode;

		/// <summary>The single emotion for span mode, as authored. Null when the clip names nothing.</summary>
		public string Emotion;

		/// <summary>Span-mode intensity.</summary>
		public float Intensity = 1f;

		/// <summary>The baked cue data for cue-file mode.</summary>
		public TextAsset EmotionJson;

		/// <summary>Clip asset name, for diagnostics.</summary>
		public string DisplayName;

		/// <summary>
		/// The clip asset this behaviour plays, read every frame so an edit on its inspector reaches
		/// the face while the playhead is parked instead of waiting for the current source to end.
		/// </summary>
		public FaceCueEmotionClip Clip;






		internal TimelineClip TrackClip;





		internal long OwnerKey;




		private sealed class TimeFeed : IAudioTimeSource
		{
			public float Value;
			public float AudioTime => Value;
		}

		private EmotionDriver _driver;
		private EmotionCueSource _source;
		private TimeFeed _feed;
		private bool _warnedNoDriver;
		private bool _yieldedToDuplicate;




		private double _lastPlayedTime = -1.0;
		private double _lastPlayedAdvance;


		private double _playedEnd;



		private float _appliedIntensity = float.NaN;
		private string _appliedEmotion;
		private float _appliedRise = float.NaN;
		private float _appliedFall = float.NaN;


		private string _authoredName;
		private string _authoredNameTrimmed;

		/// <inheritdoc />
		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			var brain = playerData as FaceCueBrain;
			if (brain == null) return;

			if (_driver == null)
			{
				_driver = brain.GetComponent<EmotionDriver>();
				if (_driver == null)
				{
					if (!_warnedNoDriver)
					{
						_warnedNoDriver = true;
						FaceCueConsole.Warning(
							"Emotion Clip Has No Emotion Driver for Clip " + FaceCueConsole.Value(DisplayName) +
							" on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
							"The clip plays through the Emotion driver of the character its track is bound to, and " +
							"that character has none, so the clip shows nothing. Add an Emotion driver to the " +
							"character, or bind the track to a character that has one.",
							brain);
					}
					return;
				}
			}


			if (CueFileMode && EmotionJson == null) return;
			if (!CueFileMode && Emotion == null) return;



			if (_source != null && _source.Retired)
			{


				if (_source.Replaced)
				{
					EmotionClipOwner.WarnDuplicate(OwnerKey, DisplayName, _driver);
					_yieldedToDuplicate = true;
				}
				_source = null;
				_feed = null;
			}

			if (_yieldedToDuplicate) return;




			if (AtEnd(playable) && CanCarryARelease(playable))
			{
				if (_source != null && !_source.Draining) _source.BeginDrain();
				return;
			}

			if (_source == null)
			{
				AcquireSource(playable);
			}
			else
			{



				_source.CancelDrain();
			}

			SyncAuthoredValues(playable);
			SyncBlendOverrides();

			double clipTime = playable.GetTime();
			_feed.Value = (float)clipTime;



			_source.Weight = CueFileMode ? FaceCueEmotionClip.CueFileFade(TrackClip, clipTime) : 1f;


			if (CueFileMode && TrackClip != null)
				_source.PlayableEnd = (float)(TrackClip.clipIn + TrackClip.duration * TrackClip.timeScale);



			if (_lastPlayedTime >= 0.0)
			{
				double advance = clipTime - _lastPlayedTime;
				if (advance > 0.0) _lastPlayedAdvance = advance;
			}
			_lastPlayedTime = clipTime;
			_playedEnd = ClipEnd(playable);
		}

		/// <inheritdoc />
		public override void OnBehaviourPause(Playable playable, FrameData info)
		{



			bool leftTheClip = info.effectiveWeight <= 0f || AtEnd(playable);
			if (!leftTheClip) return;




			bool ranToEnd = RanToEnd(ClipEnd(playable));




			if (_driver != null && !CanCarryARelease(playable))
			{
				_driver.DiscardEmotionSource(_source);
				_source = null;
				_feed = null;
				return;
			}




			if (ranToEnd || _driver == null)
			{
				_source?.BeginDrain();
				return;
			}




			switch (_driver.TimelineExitInterruption)
			{
				case EmotionDriver.InterruptedEmotionMode.Clear:
					_driver.DiscardEmotionSource(_source);
					_source = null;
					_feed = null;
					break;

				case EmotionDriver.InterruptedEmotionMode.RampDown:
					_driver.RampDownSourceNow(_source);
					break;

				default:
					_source?.BeginDrain();
					break;
			}
		}

		/// <inheritdoc />
		public override void OnPlayableDestroy(Playable playable)
		{






			if (_driver != null && !Application.isPlaying)
			{
				_driver.DiscardEmotionSource(_source);
			}
			else if (_driver != null && _source != null && !_source.Draining && !_source.Retired &&
			         !RanToEnd(_playedEnd))
			{



				_driver.InterruptWhenUnclaimed(_source, _driver.TimelineExitInterruption);
			}
			else
			{

				_source?.BeginDrain();
			}

			_source = null;
			_feed = null;
		}

		private const double EndTolerance = 1e-3;



		private double ClipEnd(Playable playable) => TrackClip != null
			? TrackClip.clipIn + TrackClip.duration * TrackClip.timeScale
			: playable.GetDuration();

		private bool AtEnd(Playable playable) => playable.GetTime() >= ClipEnd(playable) - EndTolerance;


		private bool RanToEnd(double end)
		{
			double endWindow = _lastPlayedAdvance > 0.0 ? _lastPlayedAdvance * 1.5 : 1e-3;
			return _lastPlayedTime >= 0.0 && end - _lastPlayedTime <= endWindow;
		}





		private static bool CanCarryARelease(Playable playable) =>
			Application.isPlaying && playable.GetGraph().IsPlaying();









		private void SyncAuthoredValues(Playable playable)
		{
			if (Clip == null || CueFileMode || _source == null || _source.Draining) return;

			float intensity = Mathf.Clamp01(Clip.Intensity);
			string emotion = AuthoredName();
			if (emotion == null) return;

			if (_driver != null && _driver.Library != null &&
			    _driver.Library.TryResolveName(emotion, out string resolved))
				emotion = resolved;

			ReadRiseAndFall(out float rise, out float fall);

			if (intensity.Equals(_appliedIntensity) &&
			    rise.Equals(_appliedRise) && fall.Equals(_appliedFall) &&
			    string.Equals(emotion, _appliedEmotion, System.StringComparison.Ordinal)) return;

			var cues = _source.Cues?.Cues;
			if (cues == null || cues.Length == 0) return;



			var span = FaceCueEmotionSpanCue.Build(
				emotion, intensity, playable.GetDuration(),
				_driver != null ? _driver.Library : null, rise, fall);

			cues[0] = span.Cue;
			_source.IgnoreSecondaryStagger = span.IgnoreSecondaryStagger;
			_source.ExemptFromMinCueDuration = span.ExemptFromMinCueDuration;

			Intensity = span.Cue.Intensity;
			Emotion = span.Cue.Emotion;
			_appliedIntensity = span.Cue.Intensity;
			_appliedEmotion = span.Cue.Emotion;
			_appliedRise = rise;
			_appliedFall = fall;
		}



		private string AuthoredName()
		{
			string authored = Clip.EmotionName;
			if (!ReferenceEquals(authored, _authoredName))
			{
				_authoredName = authored;
				_authoredNameTrimmed = EmotionVocabulary.Normalize(authored);
			}
			return _authoredNameTrimmed;
		}



		private void SyncBlendOverrides()
		{
			if (Clip == null || _source == null) return;
			_source.EmotionBlendOverride = Clip.EmotionBlend;
			_source.RepeatBlendOverride = Clip.RepeatBlend;
		}



		private ParsedEmotionCue[] _readCues;
		private EmotionCueData _fileCues;

		private EmotionCueData FileCues()
		{
			ParsedEmotionCue[] read = _driver.CueFileCues(EmotionJson);
			if (!ReferenceEquals(read, _readCues))
			{
				_readCues = read;
				_fileCues = null;
				if (read != null)
				{
					_fileCues = new EmotionCueData();
					_fileCues.ReplaceCues(new ParsedEmotionCue[read.Length]);
				}
			}
			if (_fileCues == null) return null;
			System.Array.Copy(_readCues, _fileCues.Cues, _readCues.Length);
			return _fileCues;
		}

		private void AcquireSource(Playable playable)
		{


			_lastPlayedTime = -1.0;
			_lastPlayedAdvance = 0.0;

			_feed = new TimeFeed();
			_source = _driver.RegisterEmotionSource(
				"emotion track (" + DisplayName + ")", DriveSourceScope.Explicit, selfTimed: false, ownerKey: OwnerKey);
			_source.TimeSource = _feed;
			_source.TimelineClip = true;
			if (Clip != null && Clip.LeaveResidualMood)
			{
				_source.FeedsResidual = true;
				_source.LeavesResidualAtFall = true;
			}


			_driver.FadeOutResidualMood(EmotionLayerReason.EmotionClipStarted);

			if (CueFileMode)
			{
				_source.Cues = FileCues();
				return;
			}


			ReadRiseAndFall(out float rise, out float fall);
			var span = FaceCueEmotionSpanCue.Build(
				Emotion, Intensity, playable.GetDuration(), _driver.Library, rise, fall);

			var data = new EmotionCueData();
			data.ReplaceCues(new[] { span.Cue });
			_source.Cues = data;

			_appliedIntensity = span.Cue.Intensity;
			_appliedEmotion = span.Cue.Emotion;
			_appliedRise = rise;
			_appliedFall = fall;
			_source.IgnoreSecondaryStagger = span.IgnoreSecondaryStagger;
			_source.ExemptFromMinCueDuration = span.ExemptFromMinCueDuration;
		}





		private void ReadRiseAndFall(out float rise, out float fall)
		{
			if (TrackClip == null || Clip == null)
			{
				rise = 0f;
				fall = 0f;
				return;
			}

			Clip.ResolveRiseAndFall(
				TrackClip.easeInDuration, TrackClip.easeOutDuration, Emotion,
				_driver != null ? _driver.Library : null,
				_driver != null ? _driver.DefaultRampUp : 0f,
				_driver != null ? _driver.DefaultRampDown : 0f,
				out rise, out fall);
		}
	}







	internal static class EmotionClipOwner
	{
		private const string TimelineCopySuffix = " [Timeline]";
		private const ulong FnvOffset = 14695981039346656037UL;
		private const ulong FnvPrime = 1099511628211UL;

		private static readonly System.Collections.Generic.HashSet<long> s_warned =
			new System.Collections.Generic.HashSet<long>();


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_warned.Clear();
		}








		internal static long KeyFor(GameObject director, Object clip)
		{
			ulong hash = Mix(FnvOffset, clip != null ? clip.GetInstanceKey() : 0);

			Transform node = director != null ? director.transform : null;
			while (node != null)
			{
				Transform copy = TimelineCopyHolding(node);
				if (copy == null)
				{
					hash = Mix(hash, node.gameObject.GetInstanceKey());
					break;
				}

				for (Transform t = node; t != copy; t = t.parent)
				{
					hash = Mix(hash, t.name);
					hash = Mix(hash, t.GetSiblingIndex());
				}
				hash = Mix(hash, copy.name);
				node = copy.parent;
			}

			long key = unchecked((long)hash);
			return key != 0 ? key : 1;
		}







		internal static void WarnDuplicate(long key, string clipName, EmotionDriver driver)
		{
			if (!s_warned.Add(key)) return;

			FaceCueConsole.Warning(
				"Emotion Clip Playing Twice for Clip " + FaceCueConsole.Value(clipName) + " on Character " +
				FaceCueConsole.Value(driver != null ? FaceCueConsole.CharacterName(driver) : "") + ".",
				"Two copies of this Timeline clip reached the character at the same moment, so only one of them plays. " +
				"This happens when copies of one Timeline prefab are placed under the same parent, or when one " +
				"GameObject holds two directors playing the same Timeline. Give each copy its own parent, or bind each " +
				"one to its own character.",
				driver);
		}



		private static Transform TimelineCopyHolding(Transform node)
		{
			for (Transform t = node; t != null; t = t.parent)
			{
				if ((t.gameObject.hideFlags & HideFlags.DontSaveInEditor) == 0) return null;
				if (t.name.EndsWith(TimelineCopySuffix, System.StringComparison.Ordinal)) return t;
			}
			return null;
		}

		private static ulong Mix(ulong hash, int value)
		{
			unchecked
			{
				for (int i = 0; i < 4; i++)
				{
					hash ^= (byte)(value >> (i * 8));
					hash *= FnvPrime;
				}
			}
			return hash;
		}


		private static ulong Mix(ulong hash, string value)
		{
			unchecked
			{
				for (int i = 0; i < value.Length; i++)
				{
					hash ^= value[i];
					hash *= FnvPrime;
				}
				hash ^= 0xFFFF;
				hash *= FnvPrime;
			}
			return hash;
		}
	}
}
#endif
