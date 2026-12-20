// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;
#if FACECUE_FMOD
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using FMOD.Studio;
using FMODUnity;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.Fmod
{































	/// <summary>
	/// Where the FaceCue FMOD Bridge takes the name a line's cues are found by.
	/// </summary>
	public enum FmodCueName
	{
		/// <summary>
		/// The name of the audio file the line's voice plays, which is the name cues baked from that file carry.
		/// For a line played by its key, the file FMOD plays for that key, a localised line in the language FMOD
		/// has loaded. For a line followed in an event the game plays, the file the voice plays once it starts.
		/// The key is used when FMOD names no file.
		/// </summary>
		FromAudioFile = 0,

		/// <summary>The line's key itself.</summary>
		FromKey = 1,

		/// <summary>
		/// A name the game returns, through <see cref="FaceCueFmodBridge.CustomCueName"/> or a class that extends
		/// the bridge. A line the game returns no name for is handled as <see cref="FromAudioFile"/>.
		/// </summary>
		Custom = 2,
	}

	/// <summary>
	/// How much of a line's voice the FaceCue FMOD Bridge holds while the line plays, for Live Viseme and Live
	/// Amplitude to follow. Only a line played by its key is held, since only a key lets the bridge reach the voice.
	/// </summary>
	public enum FmodVoiceMemory
	{
		/// <summary>
		/// <see cref="Streamed"/> for a line whose bank is loaded into memory, as every bank is in a browser build,
		/// and <see cref="WholeLine"/> for a line whose bank is read from a file. Decided for each line. The default.
		/// </summary>
		Auto = 0,

		/// <summary>
		/// The whole line, decoded when it starts and held until it ends, about 200 KB for each second of a mono
		/// line at 48 kHz. Reads quickly from any bank.
		/// </summary>
		WholeLine = 1,

		/// <summary>
		/// A small, fixed amount, read a little at a time, whatever the line's length. From a bank loaded into
		/// memory it reads as quickly as <see cref="WholeLine"/>. From a bank loaded from a file, each jump to
		/// another part of the line costs a few milliseconds.
		/// </summary>
		Streamed = 2,
	}

	/// <summary>
	/// How the FaceCue FMOD Bridge finds a character's voice in an event it follows without a key.
	/// </summary>
	public enum FmodFollowedVoice
	{
		/// <summary>
		/// Every sound whose audio file has baked cues, another character's lines included. Music, effects and any other
		/// sound the event plays are left alone, and so is a line that is not baked.
		/// </summary>
		AllBakedFiles = 0,

		/// <summary>
		/// A sound whose audio file name starts with the bridge's <see cref="FaceCueFmodBridge.VoicePrefix"/>, whether its
		/// line is baked or not. For an event in which several characters speak, each through a bridge with a prefix of its
		/// own. A line that is not baked has no cues, so Live Viseme and Live Amplitude follow it as it plays. With no prefix
		/// set, the voice is found as <see cref="AllBakedFiles"/> finds it.
		/// </summary>
		PrefixedFiles = 1,
	}

#if FACECUE_FMOD
	/// <summary>
	/// What the FaceCue FMOD Bridge is doing with a microphone, as <see cref="FaceCueFmodBridge.MicrophoneState"/> reports it.
	/// </summary>
	public enum MicrophoneState
	{
		/// <summary>No microphone is in use.</summary>
		Stopped = 0,

		/// <summary>The bridge records a microphone, started by <see cref="FaceCueFmodBridge.StartMicrophone"/>, and the
		/// character speaks what it hears.</summary>
		Recording = 1,

		/// <summary>The game records a microphone, handed over by <see cref="FaceCueFmodBridge.FollowMicrophone"/>, and the
		/// character speaks what it hears.</summary>
		Following = 2,

		/// <summary>The microphone is paused by <see cref="FaceCueFmodBridge.PauseMicrophone"/>. It keeps recording, and the
		/// character holds still until <see cref="FaceCueFmodBridge.ResumeMicrophone"/>.</summary>
		Paused = 3,

		/// <summary>The bridge waits for its microphone: one that was disconnected, which it records again as soon as it is
		/// connected, or one asked for while the app was paused, which it records once the app is back.</summary>
		WaitingForDevice = 4,
	}

	/// <summary>
	/// What kept the FaceCue FMOD Bridge's microphone from giving the character a voice, as
	/// <see cref="FaceCueFmodBridge.MicrophoneProblem"/> reports it. Each is also reported in the Console.
	/// </summary>
	public enum MicrophoneProblem
	{
		/// <summary>Nothing has gone wrong.</summary>
		None = 0,

		/// <summary>No connected microphone matches the one <see cref="FaceCueFmodBridge.StartMicrophone"/> was given.</summary>
		NotFound = 1,

		/// <summary>The microphone was disconnected while the bridge recorded it.</summary>
		Lost = 2,

		/// <summary>The game records the microphone through FMOD: it already did, so the bridge left it alone, or it started
		/// recording it while the bridge did, which ended the bridge's recording. Follow the game's recording with
		/// <see cref="FaceCueFmodBridge.FollowMicrophone"/> instead.</summary>
		InUseByGame = 3,

		/// <summary>The app has not been given permission to use the microphone.</summary>
		NoPermission = 4,

		/// <summary>FMOD could not start the recording, or the recording handed to
		/// <see cref="FaceCueFmodBridge.FollowMicrophone"/> could not be read.</summary>
		DidNotStart = 5,

		/// <summary>The recording stopped while the character followed it: the game's, handed over by
		/// <see cref="FaceCueFmodBridge.FollowMicrophone"/>, stopped, was disconnected or gave way to a new recording, or the
		/// bridge's own was stopped outside the bridge. The bridge does not start it again by itself.</summary>
		NoLongerGivingAudio = 6,
	}
#endif

	/// <summary>
	/// Lets FaceCue follow a character's lines played through FMOD. Add it to the character, then call
	/// <see cref="Speak"/> with a line's key to play it, or <see cref="Follow"/> for an event the game plays itself.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A line is played by its key, the word FMOD knows it by, and its cues are found by a name. With FMOD's audio
	/// tables the two are usually the same word, the name of the line's audio file. Where a table gives a file a
	/// key of its own, as a localised table does, Cue Name decides which name the cues are found by.
	/// </para>
	/// <para>
	/// The bridge can be extended. A class that derives from it overrides <see cref="ResolveCueName"/> to name a
	/// line's cues its own way. It may also override the Unity messages the bridge uses, <c>Start</c>,
	/// <c>Update</c>, <c>OnDisable</c> and <c>OnDestroy</c>, and must then call the base method, or the bridge
	/// stops working.
	/// </para>
	/// <para>
	/// An event can play more than the voice: a click before it, music under it, other characters. A line played by
	/// <see cref="Speak"/>, or followed by its key or a list of keys, follows the sound of those lines alone. An event
	/// followed without a key finds its voice by Followed Voice, and each voice the event plays is spoken in turn.
	/// </para>
	/// <para>
	/// The bridge becomes the character's Voice Source when the game starts, unless one is already assigned. The
	/// character keeps its Audio Source if it has one, and a line on either is followed.
	/// </para>
	/// <para>
	/// FMOD plays a positioned event for a Studio Listener. A scene without one plays the event silently while the
	/// character still speaks, and the bridge reports that in the Console once.
	/// </para>
	/// <para>
	/// A Timeline's FMOD Event Track bound to the character, or to an object on it, is spoken with nothing to call,
	/// when a FaceCue Director Watcher watches the Timeline's director or the character has a FaceCue Director Auto
	/// Watcher. Each clip's event is followed as <c>Follow</c> follows an event the game plays.
	/// </para>
	/// <para>
	/// A live voice is spoken too, through Live Viseme or Live Amplitude: a microphone the bridge records with
	/// <c>StartMicrophone</c>, one the game records and hands over with <c>FollowMicrophone</c>, or another player's voice
	/// in voice chat, played on an FMOD channel and followed with <c>Follow</c>. The character speaks it for as long as it
	/// records or plays.
	/// </para>
	/// </remarks>
	[DisallowMultipleComponent]
	[AddComponentMenu("FaceCue/Integrations/FaceCue FMOD Bridge")]
	[HelpURL("https://facecue.net/help/fmod-bridge")]
	public class FaceCueFmodBridge : MonoBehaviour, IVoiceSource, IVoiceSamples, IVoiceOutputDelay, IVoiceSourceLogMessages
	{
		[Tooltip("The character this bridge voices. Leave it empty to use the FaceCue Brain on this object, or the " +
		         "nearest one above it.")]
		[SerializeField] private FaceCueBrain _character;

		[Tooltip("Which name a line's cues are found by.\n\n" +
		         "From Audio File: the name of the audio file the line's voice plays, which is the name cues baked " +
		         "from that file carry. A localised line is found in the language FMOD has loaded.\n" +
		         "From Key: the key itself.\n" +
		         "Custom: a name your own code returns, through FaceCueFmodBridge.CustomCueName or a class that " +
		         "extends the bridge.")]
		[SerializeField] private FmodCueName _cueName = FmodCueName.FromAudioFile;

		[Tooltip("How much of a line's voice the bridge holds while the line plays, for Live Viseme and Live Amplitude " +
		         "to follow. Only a line played by its key is held.\n\n" +
		         "Auto: Streamed for a line whose bank is loaded into memory, as in a browser build, Whole Line for one " +
		         "read from a file.\n" +
		         "Whole Line: the whole line, about 200 KB for each second of a mono line. Reads quickly from any bank.\n" +
		         "Streamed: a small, fixed amount. From a bank loaded from a file, reading it can stall the game for a few " +
		         "milliseconds at a time.")]
		[SerializeField] private FmodVoiceMemory _voiceMemory = FmodVoiceMemory.Auto;

		[Tooltip("How the character finds its voice in an event the game follows without naming the line, when the event " +
		         "plays more than the voice. Each voice it finds is spoken in turn.\n\n" +
		         "All Baked Files: every sound whose audio file has baked cues, another character's lines included. Music, " +
		         "effects, other sounds and lines that aren't baked are left alone.\n" +
		         "Prefixed Files: a sound whose audio file name starts with Voice Prefix, baked or not. A line that isn't baked " +
		         "plays in Live Viseme or Live Amplitude. Use it when several characters speak in one event, each with a prefix of " +
		         "its own. With Voice Prefix empty, it finds the voice as All Baked Files does.")]
		[SerializeField] private FmodFollowedVoice _followedVoice = FmodFollowedVoice.AllBakedFiles;

		[Tooltip("The start of the audio file names of this character's lines, such as akari_. A sound the event plays " +
		         "whose file name starts with it is this character's voice. Letter case is ignored. Left empty, the voice is " +
		         "found as under All Baked Files.")]
		[SerializeField] private string _voicePrefix = "";

		private SpeakerContext _speaker;


		private string _key;
		private string _cueId;
		private int _lineNumber;
		private bool _lineActive;
		private bool _voiceSounding;
		private bool _paused;
		private float _time;
		private float _pitch = 1f;
		private float _length;
		private float _timeStep;
		private float _outputDelay;

		/// <summary>The clip ID of the line being played, the name its cues are found by.</summary>
		/// <remarks>For a line followed in an event the game plays, the name can change once, when its voice starts and
		/// FMOD reports the audio file it plays. Null for a microphone or another player's voice, which have no cues.</remarks>
		public string ClipId => _cueId;

		/// <summary>
		/// The character this bridge voices: the FaceCue Brain assigned as its Character, or else the one on its object or
		/// the nearest one above it. Null when there is none.
		/// </summary>
		/// <remarks>Readable in the editor as well as while the game runs.</remarks>
		public FaceCueBrain Character => _character != null ? _character : GetComponentInParent<FaceCueBrain>();

		/// <summary>Where the bridge takes the name a line's cues are found by. Applies to the next line started.</summary>
		public FmodCueName CueName
		{
			get => _cueName;
			set => _cueName = value;
		}

		/// <summary>
		/// How much of a line's voice the bridge holds while the line plays, for Live Viseme and Live Amplitude to
		/// follow. Applies to the next line started.
		/// </summary>
		/// <remarks>
		/// <see cref="FmodVoiceMemory.Auto"/>, the default, streams a line whose bank is loaded into memory and holds
		/// the whole of a line whose bank is read from a file, which is the faster of the two for each.
		/// <see cref="FmodVoiceMemory.WholeLine"/> and <see cref="FmodVoiceMemory.Streamed"/> fix one way for every
		/// line. A baked line plays its cues the same way under all three.
		/// </remarks>
		public FmodVoiceMemory VoiceMemory
		{
			get => _voiceMemory;
			set => _voiceMemory = value;
		}

		/// <summary>
		/// How the bridge finds the character's voice in an event it follows without a key, when the event plays more than
		/// the voice. Applies to the next line followed.
		/// </summary>
		/// <remarks>
		/// With <see cref="FmodFollowedVoice.PrefixedFiles"/>, set <see cref="VoicePrefix"/> too. For an event in which two
		/// characters speak, give each character's bridge a prefix of its own and have both follow the same event.
		/// </remarks>
		public FmodFollowedVoice FollowedVoice
		{
			get => _followedVoice;
			set => _followedVoice = value;
		}

		/// <summary>
		/// The start of the audio file names of this character's lines, read when <see cref="FollowedVoice"/> is
		/// <see cref="FmodFollowedVoice.PrefixedFiles"/>. Letter case is ignored. An empty prefix finds the voice as
		/// <see cref="FmodFollowedVoice.AllBakedFiles"/> does. Applies to the next line followed.
		/// </summary>
		public string VoicePrefix
		{
			get => _voicePrefix;
			set => _voicePrefix = value ?? string.Empty;
		}

		/// <summary>Changes with every line the bridge starts or follows, and with each further voice a followed event
		/// plays.</summary>
		public int LineNumber => _lineNumber;

		/// <summary>True while the line's voice is sounding or paused. False before the voice starts inside its
		/// event, and from the moment it ends. A followed event that plays another voice afterwards begins a new line,
		/// with a new <see cref="LineNumber"/>.</summary>
		/// <remarks>For a microphone, true while it records, paused or not. For another player's voice, true while its
		/// channel plays.</remarks>
		public bool IsPlaying
		{
			get
			{
#if FACECUE_FMOD
				Settle();
#endif
				return _voiceSounding;
			}
		}

		/// <summary>True while the line's event is paused.</summary>
		/// <remarks>For a microphone, true while it is paused by PauseMicrophone. For another player's voice, true while its
		/// channel is paused.</remarks>
		public bool IsPaused
		{
			get
			{
#if FACECUE_FMOD
				Settle();
#endif
				return _voiceSounding && _paused;
			}
		}

		/// <summary>How far into the line the voice is, in seconds.</summary>
		public float LinePositionSeconds
		{
			get
			{
#if FACECUE_FMOD
				Settle();
#endif
				return _time;
			}
		}

		/// <summary>The event's playback speed, 1 as recorded.</summary>
		public float Pitch
		{
			get
			{
#if FACECUE_FMOD
				Settle();
#endif
				return _pitch;
			}
		}

		/// <summary>The line's length in seconds, 0 until its voice has started.</summary>
		/// <remarks>Always 0 for a microphone or another player's voice, which have no set end.</remarks>
		public float LineLengthSeconds => _length;

		/// <summary>The length of one of FMOD's mix blocks in seconds, the step the voice's position moves in.</summary>
		/// <remarks>0 while a line played from a Timeline keeps the Timeline's time, which moves smoothly. For a microphone,
		/// the step its recording arrives in, 0 until the first of it has arrived.</remarks>
#if FACECUE_FMOD
		public float PositionStepSeconds => LiveLine ? LiveStepSeconds : Paced ? 0f : _timeStep;
#else
		public float PositionStepSeconds => _timeStep;
#endif

		/// <summary>
		/// How long FMOD holds a moment of the line before its sound leaves the mixer, in seconds, so the character
		/// follows the voice as it sounds. It follows FMOD's own buffer settings.
		/// </summary>
		/// <remarks>0 while a line played from a Timeline keeps the Timeline's time rather than the sound's, and for a
		/// microphone, whose sound FMOD does not play.</remarks>
#if FACECUE_FMOD
		public float OutputDelaySeconds => LiveMicrophone ? 0f : Paced ? 0f : _outputDelay;
#else
		public float OutputDelaySeconds => _outputDelay;
#endif




		internal interface ITimelinePace
		{

			bool Paces { get; }


			double EventTime { get; }


			bool Holding { get; }
		}

		/// <summary>
		/// Names a line's cues for a bridge whose Cue Name is <see cref="FmodCueName.Custom"/>.
		/// </summary>
		/// <param name="bridge">The bridge about to play or follow the line, for a rule that differs by character.</param>
		/// <param name="key">The line's key, as the game passed it.</param>
		/// <returns>The name the line's cues are found by. Null or empty to have the bridge name this line as
		/// <see cref="FmodCueName.FromAudioFile"/> does.</returns>
		public delegate string CueNameDelegate(FaceCueFmodBridge bridge, string key);

		/// <summary>
		/// The game's own rule for naming a line's cues, asked by every bridge whose Cue Name is
		/// <see cref="FmodCueName.Custom"/>.
		/// </summary>
		/// <remarks>
		/// Assign it once, before the first line plays, for a project whose cues follow a naming of its own. It is
		/// cleared when a play session starts, so assign it from code that runs in each session, such as a method
		/// marked <c>RuntimeInitializeOnLoadMethod</c> or a component's <c>Awake</c>.
		/// </remarks>
		public static CueNameDelegate CustomCueName { get; set; }

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if FACECUE_FMOD
		private static void ResetForPlaySession()
		{
			s_listenerWarned = false;
			s_keysWarned.Clear();
			s_following.Clear();
			s_systemAudio.Clear();
			CustomCueName = null;
			s_loadsInBackground = Application.platform != RuntimePlatform.WebGLPlayer;
		}
#else
		private static void ResetForPlaySession()
		{
			CustomCueName = null;
		}
#endif

		/// <summary>
		/// Takes the character's Voice Source when none is assigned. An override must call the base method. Does nothing
		/// without FMOD for Unity in the project.
		/// </summary>
#if FACECUE_FMOD
		protected virtual void Start()
		{
			if (!EnsureSpeaker()) return;
			if (_speaker.VoiceSource == null) _speaker.SetVoiceSource(this);
		}
#else
		protected virtual void Start() { }
#endif

		/// <summary>
		/// Starts a line that was waiting for its cues, starts a microphone asked for while the app was paused, keeps a
		/// microphone's line going and finds a disconnected microphone again, and lets go of audio the bridge has finished
		/// with. An override must call the base method.
		/// Does nothing without FMOD for Unity in the project.
		/// </summary>
#if FACECUE_FMOD
		protected virtual void Update()
		{
			if (_startOnResume && !_appPaused) StartHeldMicrophone();
			if (_live != LiveKind.None) WatchLive();
			if (_letGo.Count > 0) ReleaseLetGo();
			if (!_startHeld) return;
			if (_heldFor != null && !_heldFor.IsDone) return;
			StartOwnedEvent();
		}
#else
		protected virtual void Update() { }
#endif

		/// <summary>
		/// Notes whether the app is paused, so a microphone asked for while it is starts once the app is back. An override must
		/// call the base method.
		/// Does nothing without FMOD for Unity in the project.
		/// </summary>
		/// <param name="paused">True as the app is paused, false as it resumes.</param>
#if FACECUE_FMOD
		protected virtual void OnApplicationPause(bool paused) => _appPaused = paused;
#else
		protected virtual void OnApplicationPause(bool paused) { }
#endif

		/// <summary>
		/// Ends the line in hand. An override must call the base method. Does nothing without FMOD for Unity in the project.
		/// </summary>
#if FACECUE_FMOD
		protected virtual void OnDisable()
		{
			Stop();
		}
#else
		protected virtual void OnDisable() { }
#endif

		/// <summary>
		/// Lets go of the line's audio. An override must call the base method. Does nothing without FMOD for Unity in the
		/// project.
		/// </summary>
#if FACECUE_FMOD
		protected virtual void OnDestroy()
		{
			CloseSamples();
			_tap?.Release();

			for (int i = 0; i < _letGo.Count; i++) _letGo[i].release();
			_letGo.Clear();
		}
#else
		protected virtual void OnDestroy() { }
#endif

		/// <summary>
		/// Gives the name a line's cues are found by, for the key the game passed. Called once for each line
		/// started, followed or preloaded.
		/// </summary>
		/// <param name="key">The line's key, as passed to <see cref="Speak"/>, <see cref="Follow"/> or
		/// <see cref="Preload"/>.</param>
		/// <returns>The name of the line's cues. Never null for a key that is not.</returns>
		/// <remarks>
		/// <para>
		/// The bridge's own answer follows Cue Name. Override it for a project that names its cues another way,
		/// and call the base method for the lines that rule does not cover.
		/// </para>
		/// <para>
		/// A line followed in an event the game plays is named again once its voice starts, from the audio file the
		/// voice plays, when the name came from this method's own From Audio File rule. A name an override gives
		/// itself, or a Custom or From Key name, is kept.
		/// </para>
		/// <para>Without FMOD for Unity in the project, it returns the key itself.</para>
		/// </remarks>
#if FACECUE_FMOD
		protected virtual string ResolveCueName(string key)
		{
			_resolvedFromAudioFile = false;
			if (string.IsNullOrEmpty(key) || _cueName == FmodCueName.FromKey) return key;

			if (_cueName == FmodCueName.Custom && CustomCueName != null)
			{
				string custom = CustomCueName(this, key);
				if (!string.IsNullOrEmpty(custom)) return custom;
			}

			_resolvedFromAudioFile = true;
			string fileName = AudioFileNameOf(key);
			return string.IsNullOrEmpty(fileName) ? key : fileName;
		}
#else
		protected virtual string ResolveCueName(string key) => key;
#endif

		/// <summary>
		/// For a line followed without its key, the sentence FaceCue's Console messages end with: how to give FaceCue the
		/// whole line's audio. Null for a line whose whole audio the bridge holds, and for a live voice, which has no whole
		/// line to give.
		/// </summary>
		/// <remarks>Null without FMOD for Unity in the project.</remarks>
#if FACECUE_FMOD
		public string WholeLineFix => HearsVoice ? WholeLineFixText : null;
#else
		public string WholeLineFix => null;
#endif

		/// <summary>
		/// Whether the line's audio can be read. <see cref="VoiceSamplesState.Ready"/> while the bridge holds the line's
		/// whole audio file, and while it captures a line it holds no copy of as the line plays.
		/// <see cref="VoiceSamplesState.Unavailable"/> when it can do neither.
		/// </summary>
		/// <remarks>For a microphone or another player's voice, <see cref="VoiceSamplesState.Preparing"/> until the first
		/// of its audio arrives, then <see cref="VoiceSamplesState.Ready"/>. Always
		/// <see cref="VoiceSamplesState.Unavailable"/> without FMOD for Unity in the project.</remarks>
#if FACECUE_FMOD
		public VoiceSamplesState SamplesState =>
			_live != LiveKind.None ? LiveSamplesState
			: _reading != null || HearsVoice ? VoiceSamplesState.Ready : VoiceSamplesState.Unavailable;
#else
		public VoiceSamplesState SamplesState => VoiceSamplesState.Unavailable;
#endif

		/// <summary>
		/// The sample rate of the line's audio in Hz: the audio file's own for the whole line, FMOD's mixing rate for a line
		/// followed as it plays. 0 when its samples can't be read.
		/// </summary>
		/// <remarks>For a microphone, the rate it is recorded at. 0 without FMOD for Unity in the project.</remarks>
#if FACECUE_FMOD
		public int SampleRate =>
			_live != LiveKind.None ? LiveSampleRate : _reading != null ? _reading.Rate : HearsVoice ? _tap.Rate : 0;
#else
		public int SampleRate => 0;
#endif

		/// <summary>The channel count of the line's voice.</summary>
		/// <remarks>0 without FMOD for Unity in the project.</remarks>
#if FACECUE_FMOD
		public int Channels =>
			_live != LiveKind.None ? LiveChannels : _reading != null ? _reading.Channels : HearsVoice ? _tap.Channels : 0;
#else
		public int Channels => 0;
#endif

		/// <summary>
		/// The length of the line's voice in samples per channel, 0 when its samples can't be read or its length is not
		/// known.
		/// </summary>
		/// <remarks>Always 0 for a microphone or another player's voice, and without FMOD for Unity in the project.</remarks>
#if FACECUE_FMOD
		public int SampleCount =>
			_live != LiveKind.None ? 0 : _reading != null ? _reading.Frames : HearsVoice ? _tap.LineSamples : 0;
#else
		public int SampleCount => 0;
#endif

		/// <summary>
		/// The first sample of the line's audio that can be read: 0 for the whole line, the oldest sample still kept for a
		/// line followed as it plays.
		/// </summary>
		/// <remarks>0 without FMOD for Unity in the project.</remarks>
#if FACECUE_FMOD
		public int FirstReadableSample =>
			_live != LiveKind.None ? LiveFirstReadable
			: _reading != null ? 0 : HearsVoice ? Math.Max(0, _tap.FirstReadable) : 0;
#else
		public int FirstReadableSample => 0;
#endif

		/// <summary>
		/// The last sample of the line's audio that can be read: the line's last for the whole line, the newest that has
		/// played for a line followed as it plays, -1 when there is none.
		/// </summary>
		/// <remarks>-1 without FMOD for Unity in the project.</remarks>
#if FACECUE_FMOD
		public int LastReadableSample
		{
			get
			{
				if (_live != LiveKind.None) return LiveLastReadable;
				if (_reading != null) return _reading.Frames - 1;
				if (!HearsVoice) return -1;

				_tap.ListenNow();
				return _tap.LastReadable;
			}
		}
#else
		public int LastReadableSample => -1;
#endif

		/// <summary>
		/// Fills an array with the line's audio as it was recorded, before the event's volume, distance and effects.
		/// </summary>
		/// <param name="destination">The array to fill, channels interleaved. Past the end of a copy of the line it is
		/// filled with silence.</param>
		/// <param name="startSample">Where the read starts, in samples per channel from the start of the line.</param>
		/// <returns>False when the line's samples can't be read there.</returns>
		/// <remarks>For a microphone, what it recorded, and for another player's voice, what has played of it. Always false
		/// without FMOD for Unity in the project.</remarks>
#if FACECUE_FMOD
		public bool ReadSamples(float[] destination, int startSample)
		{
			if (_live != LiveKind.None) return ReadLive(destination, startSample);
			if (_reading == null)
			{
				if (!HearsVoice || destination == null) return false;
				_tap.ListenNow();
				return _tap.Read(destination, startSample);
			}
			ReadLine line = _reading;
			if (line == null || line.Frames <= 0 || destination == null) return false;
			if (startSample < 0) startSample = 0;
			if (startSample >= line.Frames)
			{
				Array.Clear(destination, 0, destination.Length);
				return true;
			}

			int bytesPerSample = line.Format == FMOD.SOUND_FORMAT.PCM16 ? 2 : 4;
			byte[] bytes = ReadBufferOfLength(destination.Length * bytesPerSample);

			if (startSample != _decodeAt && line.Sound.seekData((uint)startSample) != FMOD.RESULT.OK)
			{
				_decodeAt = -1;
				return false;
			}

			FMOD.RESULT result = line.Sound.readData(bytes, out uint read);
			if (result != FMOD.RESULT.OK && result != FMOD.RESULT.ERR_FILE_EOF)
			{
				_decodeAt = -1;
				return false;
			}

			int samples = (int)read / bytesPerSample;
			if (bytesPerSample == 4)
			{
				Buffer.BlockCopy(bytes, 0, destination, 0, samples * 4);
			}
			else
			{
				for (int i = 0; i < samples; i++)
					destination[i] = (short)(bytes[i * 2] | (bytes[i * 2 + 1] << 8)) / 32768f;
			}
			if (samples < destination.Length) Array.Clear(destination, samples, destination.Length - samples);

			_decodeAt = startSample + samples / line.Channels;
			return true;
		}
#else
		public bool ReadSamples(float[] destination, int startSample) => false;
#endif

		/// <summary>
		/// True while the bridge follows a live voice: a microphone, or another player's voice followed on an FMOD channel.
		/// False for a line played through an event.
		/// </summary>
		/// <remarks>Always false without FMOD for Unity in the project.</remarks>
#if FACECUE_FMOD
		public bool IsLiveVoice => _live != LiveKind.None;
#else
		public bool IsLiveVoice => false;
#endif

#if FACECUE_FMOD
		[Tooltip("The FMOD event Speak plays a line through. Use an event with a programmer instrument, which plays " +
		         "the line whose key it is given.\n\nLeave it empty when the game plays its own events and calls " +
		         "Follow.")]
		[SerializeField] private EventReference _dialogueEvent;

		private EventInstance _instance;
		private bool _owned;
		private LineState _state;



		private bool _cueIdFollowsVoice;
		private bool _resolvedFromAudioFile;
		private FMOD.Channel _channel;
		private float _channelRate;
		private uint _lastPosition;
		private bool _voiceLoops;


		private FmodVoiceTap _tap;



		private double _voiceOffset;


		private ITimelinePace _pace;
		private bool Paced => _pace != null && _pace.Paces;



		private const double LateInRecordingSeconds = 0.1;
		private bool _ranAheadReported;




		private const int MaxGroupDepth = 12;
		private const int MemoryStartSize = 64;

		private readonly List<string> _voiceKeys = new List<string>(4);
		private readonly List<string> _voiceFiles = new List<string>(4);
		private bool _lineFromList;
		private FmodFollowedVoice _linePick;
		private string _linePrefix;
		private bool _lineHadVoice;
		private bool _lineSawSound;
		private string _otherFileSeen;





		private readonly HashSet<IntPtr> _endedChannels = new HashSet<IntPtr>(MemoryStartSize);
		private readonly HashSet<IntPtr> _followedChannels = new HashSet<IntPtr>(MemoryStartSize);
		private readonly HashSet<IntPtr> _otherChannels = new HashSet<IntPtr>(MemoryStartSize);
		private readonly Dictionary<IntPtr, int> _soundsJudged = new Dictionary<IntPtr, int>(MemoryStartSize);

		private readonly Dictionary<IntPtr, string> _pendingNames = new Dictionary<IntPtr, string>();
		private const int Undecided = -2;

		private readonly Dictionary<IntPtr, uint> _leftAt = new Dictionary<IntPtr, uint>(MemoryStartSize);

		private readonly Dictionary<IntPtr, int> _followedKeys = new Dictionary<IntPtr, int>(MemoryStartSize);


		private static readonly List<FaceCueFmodBridge> s_following = new List<FaceCueFmodBridge>(4);


		private int _settledFrame = -1;


		private static volatile bool s_loadsInBackground = true;


		private uint _pausedAt;
		private float _resumeSeenAt = -1f;
		private const float ResumeWaitSeconds = 0.25f;


		private bool _startHeld;
		private CuePreload _heldFor;

		private static bool s_listenerWarned;
		private static readonly HashSet<string> s_keysWarned = new HashSet<string>(StringComparer.Ordinal);
		private bool _notTheVoiceSourceWarned;
		private bool _noLineAskedWarned;
		private bool _noVoiceWarned;
		private bool _sharedEventWarned;
		private static readonly EVENT_CALLBACK s_onEvent = OnEvent;



		private static readonly int s_soundOffset = IntPtr.Size;
		private static readonly int s_subsoundIndexOffset = IntPtr.Size * 2;

		private const EVENT_CALLBACK_TYPE CallbackMask =
			EVENT_CALLBACK_TYPE.CREATE_PROGRAMMER_SOUND | EVENT_CALLBACK_TYPE.DESTROY_PROGRAMMER_SOUND |
			EVENT_CALLBACK_TYPE.SOUND_STOPPED | EVENT_CALLBACK_TYPE.DESTROYED;


		private sealed class LineState
		{
			public string Key;
			public volatile bool VoiceStopped;

			public volatile bool SoundAsked;

			public volatile IntPtr Sound;
		}



		private static bool IsOwnSound(LineState state, IntPtr sound)
		{
			IntPtr own = state.Sound;
			if (own == IntPtr.Zero || sound == IntPtr.Zero) return false;
			if (sound == own) return true;
			return new FMOD.Sound(sound).getSubSoundParent(out FMOD.Sound parent) == FMOD.RESULT.OK && parent.handle == own;
		}

		/// <summary>
		/// The event the bridge is playing or following, valid while <see cref="IsPlaying"/> is true.
		/// </summary>
		/// <remarks>Not valid for a microphone or another player's voice, which play through no event.</remarks>
		public EventInstance Event => _instance;

		/// <summary>
		/// Plays a line through the bridge's Dialogue Event on this character, and has the character speak it.
		/// </summary>
		/// <param name="key">The line's key in the FMOD audio table. Its cues are found by the name Cue Name gives
		/// for that key, which by default is the name of the audio file FMOD plays for it.</param>
		/// <returns>The event playing the line, for pausing it, stopping it or setting its parameters. An invalid
		/// instance when the line could not be started, which is also reported in the Console.</returns>
		/// <remarks>
		/// <para>
		/// The event is attached to this object, so a positioned event is heard from the character. A line already
		/// playing through an earlier <see cref="Speak"/> is stopped first.
		/// </para>
		/// <para>
		/// The line follows the character's On First Load setting. Under Delay the Audio the event is returned at
		/// once and starts when the line's cues have loaded, so stop it through <see cref="Stop"/> rather than on
		/// the instance while it is still waiting.
		/// </para>
		/// </remarks>
		public EventInstance Speak(string key)
		{
			if (!CanStart(key, keyRequired: true)) return default;
			if (_dialogueEvent.IsNull)
			{
				FaceCueConsole.Error(
					"FMOD Bridge Has No Dialogue Event on Character " + FaceCueConsole.Value(CharacterName) + ".",
					"Speak plays a line through the bridge's Dialogue Event, and none is assigned. Assign an event with a " +
					"programmer instrument to the FaceCue FMOD Bridge, or play the event yourself and call Follow.",
					this);
				return default;
			}
			return SpeakThrough(_dialogueEvent, key);
		}

		/// <summary>
		/// Plays a line through a dialogue event of the caller's choosing on this character, and has the character
		/// speak it.
		/// </summary>
		/// <param name="dialogueEvent">The event to play the line through. It needs a programmer instrument, which
		/// plays the line whose key it is given, as the bridge's Dialogue Event does.</param>
		/// <param name="key">The line's key in the FMOD audio table, named as for <see cref="Speak(string)"/>.</param>
		/// <returns>The event playing the line, for pausing it, stopping it or setting its parameters. An invalid
		/// instance when the line could not be started, which is also reported in the Console.</returns>
		/// <remarks>
		/// <para>
		/// For a game that plays its lines through more than one dialogue event, such as one heard over a radio and
		/// one heard in the room. It works as <see cref="Speak(string)"/> does, through the event passed instead of
		/// the bridge's Dialogue Event, which is left as it is.
		/// </para>
		/// <para>
		/// The event is attached to this object, so a positioned event is heard from the character. A line already
		/// playing through an earlier <see cref="Speak"/> is stopped first. The line follows the character's On First
		/// Load setting, as it does for <see cref="Speak(string)"/>.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// public EventReference radioDialogue;
		///
		/// public void SayOverTheRadio(string key)
		/// {
		///     bridge.Speak(radioDialogue, key);
		/// }
		/// </code>
		/// </example>
		public EventInstance Speak(EventReference dialogueEvent, string key)
		{
			if (!CanStart(key, keyRequired: true)) return default;
			if (dialogueEvent.IsNull)
			{
				FaceCueConsole.Error(
					"FMOD Bridge Given No Dialogue Event on Character " + FaceCueConsole.Value(CharacterName) + ".",
					"Speak was given an empty event for the line " + FaceCueConsole.Value(key) + ", so there is nothing to " +
					"play it through. Pass an event with a programmer instrument, or call Speak with the key alone to use " +
					"the bridge's Dialogue Event.",
					this);
				return default;
			}
			return SpeakThrough(dialogueEvent, key);
		}

		private EventInstance SpeakThrough(EventReference dialogueEvent, string key)
		{
			if (!KeyIsInATable(key))
			{
				WarnKeyNotFound(key,
					"No audio table FMOD has loaded holds the key " + FaceCueConsole.Value(key) + ", so there is no line " +
					"to play. Check the key's spelling, and load the bank that holds its audio table before the line plays.");
				return default;
			}

			Stop();

			EventInstance instance = RuntimeManager.CreateInstance(dialogueEvent);
			if (!instance.isValid()) return default;

			var state = new LineState { Key = key };
			instance.setUserData(GCHandle.ToIntPtr(GCHandle.Alloc(state)));
			instance.setCallback(s_onEvent, CallbackMask);
			RuntimeManager.AttachInstanceToGameObject(instance, gameObject);

			BeginLine(instance, key, owned: true, state);

			if (_speaker.VoiceSoundWaitsForCues(_cueId))
			{
				_heldFor = _speaker.PreloadCuesAsync(_cueId);
				_startHeld = !_heldFor.IsDone;
			}
			if (!_startHeld) StartOwnedEvent();
			return instance;
		}

		/// <summary>
		/// Has the character speak a line that an event the game started is playing.
		/// </summary>
		/// <param name="instance">The event playing the line. It stays the game's: the bridge sets no callback on
		/// it and never stops, pauses or releases it.</param>
		/// <param name="key">The line's key in the FMOD audio table, named as for <see cref="Speak"/>. For an event that
		/// plays a sound of its own, call <see cref="Follow(EventInstance)"/> instead.</param>
		/// <remarks>
		/// <para>
		/// Call it when the event is started, or at any point while it plays. The character joins where the voice
		/// is, speaks until the voice ends, and holds while the event is paused. An event with something ahead of the
		/// voice needs no offset: the character waits for the voice itself.
		/// </para>
		/// <para>
		/// The voice is the sound that plays the key's audio file, whatever else the event plays. If an audio table FMOD
		/// has loaded holds the key and the event never plays its file, the character does not speak, and the Console names
		/// the file the event played instead. If no loaded audio table holds the key, the Console says so, and the voice is
		/// found as for <see cref="Follow(EventInstance)"/>.
		/// </para>
		/// <para>
		/// With Cue Name on From Audio File, the line's cues are found by the name of the audio file the voice plays,
		/// which FMOD reports once the voice starts.
		/// </para>
		/// </remarks>
		public void Follow(EventInstance instance, string key)
		{
			if (!CanStart(key, keyRequired: true)) return;
			FollowEvent(instance, key, null);
		}

		/// <summary>
		/// Has the character speak the lines an event the game started is playing, finding its voice among the event's
		/// sounds by Followed Voice, and each line's cues by the audio file its voice plays.
		/// </summary>
		/// <param name="instance">The event playing the lines. It stays the game's: the bridge sets no callback on
		/// it and never stops, pauses or releases it.</param>
		/// <remarks>
		/// <para>
		/// The voice is found by <see cref="FollowedVoice"/>: a sound whose audio file has baked cues, or one whose file
		/// name starts with <see cref="VoicePrefix"/>. Music, effects and any other sound the event plays are left alone.
		/// Each voice the event plays is a line of its own, spoken in turn. A voice that starts while another is still
		/// sounding takes over from it, and the earlier one is picked up again if it is still sounding when the later one
		/// ends.
		/// </para>
		/// <para>
		/// Each line's cues are found by the name of the audio file its voice plays, which FMOD reports once the voice
		/// starts, so the character joins as the voice begins. Cues baked from that file carry that name.
		/// </para>
		/// <para>
		/// In Baked Phoneme the character follows each line's baked cues. In Live Viseme and Live Amplitude, and for a
		/// line that falls back to them, it follows the voice as it plays, so the mouth moves with each sound rather than
		/// just ahead of it. To load the cues ahead of time, call <see cref="Preload"/> with the audio file's name.
		/// </para>
		/// <para>
		/// For an event in which two characters speak, set both characters' bridges to
		/// <see cref="FmodFollowedVoice.PrefixedFiles"/>, each with a prefix of its own, and call Follow on both with the
		/// same event.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// EventInstance line = RuntimeManager.CreateInstance(lineEvent);
		/// line.start();
		/// bridge.Follow(line);
		/// line.release();
		/// </code>
		/// </example>
		public void Follow(EventInstance instance)
		{
			if (!CanStart(null, keyRequired: false)) return;
			FollowEvent(instance, null, null);
		}

		/// <summary>
		/// Has the character speak the lines an event the game started is playing, out of a set of line keys.
		/// </summary>
		/// <param name="instance">The event playing the lines. It stays the game's: the bridge sets no callback on
		/// it and never stops, pauses or releases it.</param>
		/// <param name="keys">The lines' keys in the FMOD audio tables, named as for <see cref="Speak"/>. A null or
		/// empty list follows the event as <see cref="Follow(EventInstance)"/> does.</param>
		/// <remarks>
		/// <para>
		/// For an event that plays several lines, such as a conversation on one timeline. The character speaks each of
		/// the listed lines the event plays, in the order the event plays them, and leaves every other sound alone. For
		/// two characters in one event, give each character's bridge the keys of its own lines.
		/// </para>
		/// <para>
		/// Each line is followed as one given to <see cref="Follow(EventInstance, string)"/> is: its baked cues, and in
		/// Live Viseme and Live Amplitude how its voice sounds. When the event plays none of the listed lines, the
		/// character does not speak, and the Console names the file the event played instead.
		/// </para>
		/// <para>
		/// Prefer putting the keys in the order the event will play them. Each line is made ready while the one before it
		/// plays, so it is ready the moment its voice starts. A line played out of order is still spoken in full, but it is
		/// made ready the moment its voice starts, which takes a little time in that frame, most on a slower device such as
		/// a phone. In a web build every line is made ready as its voice starts, whatever the order.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// EventInstance scene = RuntimeManager.CreateInstance(conversation);
		/// scene.start();
		/// akari.Follow(scene, new[] { "akari_01", "akari_02" });
		/// bob.Follow(scene, new[] { "bob_01" });
		/// scene.release();
		/// </code>
		/// </example>
		public void Follow(EventInstance instance, IReadOnlyList<string> keys)
		{
			if (!CanStart(null, keyRequired: false)) return;
			FollowEvent(instance, null, keys != null && keys.Count > 0 ? keys : null);
		}


		internal SpeakerContext Speaker => EnsureSpeaker() ? _speaker : null;



		internal void FollowTimelineLine(EventInstance instance, ITimelinePace pace)
		{
			if (!instance.isValid() || !CanStart(null, keyRequired: false)) return;
			Stop();
			BeginLine(instance, null, owned: false, null);
			_pace = pace;
		}


		internal bool IsFollowing(EventInstance instance) =>
			_lineActive && !_owned && _instance.handle == instance.handle;


		internal bool HasHeardVoice => _lineActive && _lineHadVoice;
		internal bool HasSeenSound => _lineActive && _lineSawSound;



		internal void ReportRecordingRanAhead()
		{
			if (_ranAheadReported) return;
			_ranAheadReported = true;
			FaceCueConsole.Error(
				"Recording Ran Ahead of FMOD on Character " + FaceCueConsole.Value(CharacterName) + ".",
				"This recording runs faster than real time, while FMOD plays its sound in real time, so a line on an FMOD Event " +
				"Track reached its voice late and the character missed the start of the line, or all of it. In the Unity Recorder, " +
				"leave Cap FPS on under Constant playback, so the recording never runs faster than real time.",
				this);
		}

		private void FollowEvent(EventInstance instance, string key, IReadOnlyList<string> keys)
		{
			if (!instance.isValid())
			{
				FaceCueConsole.Warning(
					"FMOD Bridge Asked To Follow An Invalid Event on Character " + FaceCueConsole.Value(CharacterName) + ".",
					"Follow was given an event instance that is not valid" +
					(string.IsNullOrEmpty(key) ? string.Empty : ", for the line " + FaceCueConsole.Value(key)) +
					", so there is no voice to follow. Pass the instance the game created and started for this line.",
					this);
				return;
			}

			if (!string.IsNullOrEmpty(key) && !KeyIsInATable(key))
			{
				WarnKeyNotFound(key,
					"No audio table FMOD has loaded holds the key " + FaceCueConsole.Value(key) + ". The character still " +
					"follows the line's voice, but Live Viseme and Live Amplitude can't follow it. Check the key's spelling, " +
					"or call Follow without a key for an event that plays a sound of its own.");
			}

			if (keys != null)
			{
				for (int i = 0; i < keys.Count; i++)
				{
					if (string.IsNullOrEmpty(keys[i]) || KeyIsInATable(keys[i])) continue;
					WarnKeyNotFound(keys[i],
						"No audio table FMOD has loaded holds the key " + FaceCueConsole.Value(keys[i]) + ", so the character " +
						"won't find that line in the event. Check the key's spelling, and load the bank that holds its audio " +
						"table before the event plays.");
				}
			}

			Stop();
			BeginLine(instance, key, owned: false, null, keys);
		}

		private static bool KeyIsInATable(string key)
			=> RuntimeManager.StudioSystem.getSoundInfo(key, out SOUND_INFO _) == FMOD.RESULT.OK;


		private void WarnKeyNotFound(string key, string explanation)
		{
			if (!s_keysWarned.Add(key)) return;
			FaceCueConsole.Warning(
				"FMOD Line Key " + FaceCueConsole.Value(key) + " Not Found on Character " +
				FaceCueConsole.Value(CharacterName) + ".",
				explanation,
				this);
		}


		private void WarnNoLineAsked(string key)
		{
			if (_noLineAskedWarned) return;
			_noLineAskedWarned = true;
			FaceCueConsole.Warning(
				"FMOD Dialogue Event Played No Line on Character " + FaceCueConsole.Value(CharacterName) + ".",
				"The event played for the line " + FaceCueConsole.Value(key) + " ended without asking for its line. An " +
				"event plays a line of an audio table through a programmer instrument, and this one never reached one. " +
				"Add a programmer instrument to the event in FMOD Studio.",
				this);
		}



		private void WarnNoVoiceFound()
		{
			if (_noVoiceWarned || !_lineSawSound) return;
			_noVoiceWarned = true;
			string played = FaceCueConsole.Value(_otherFileSeen ?? "?");
			string explanation;
			if (_voiceFiles.Count == 1)
				explanation = "The event followed for the line " + FaceCueConsole.Value(_voiceKeys[0]) + " ended without playing " +
				              "its audio file " + FaceCueConsole.Value(_voiceFiles[0]) + ", so the character didn't speak. It played " +
				              played + ". Pass the key of the line the event plays, or call Follow without a key for an event " +
				              "that plays a sound of its own.";
			else if (_voiceFiles.Count > 1)
				explanation = "The event ended without playing any of the lines the character was given, so the character " +
				              "didn't speak. It played " + played + ". Check the keys passed to Follow.";
			else if (_linePick == FmodFollowedVoice.PrefixedFiles)
				explanation = "The event ended without playing a sound whose audio file name starts with " +
				              FaceCueConsole.Value(_linePrefix) + ", so the character didn't speak. It played " + played +
				              ". Check Voice Prefix, or set Followed Voice to All Baked Files.";
			else
				explanation = "None of the sounds the event played has baked cues the character can find, so the character " +
				              "didn't speak. It played " + played + ". Bake the voice's audio file, and add its cues to the " +
				              "character's Cue Registry, or to Addressables under the address the character looks for. To follow " +
				              "a line that isn't baked, set Followed Voice to " + FaceCueConsole.Value("Prefixed Files") +
				              " and Voice Prefix to the start of its audio file's name.";
			FaceCueConsole.Warning(
				"FMOD Event Played No Voice for Character " + FaceCueConsole.Value(CharacterName) + ".",
				explanation,
				this);
		}



		private void WarnSharedEvent(FaceCueFmodBridge other)
		{
			if (_sharedEventWarned) return;
			_sharedEventWarned = true;
			FaceCueConsole.Warning(
				"Characters " + FaceCueConsole.Value(CharacterName) + " and " + FaceCueConsole.Value(other.CharacterName) +
				" Follow the Same FMOD Event.",
				"At least one of them finds its voice by " + FaceCueConsole.Value("All Baked Files") + ", which takes any line " +
				"with baked cues, so it can speak the other character's lines as well as its own. Set Followed Voice to " +
				FaceCueConsole.Value("Prefixed Files") + " on both, each with the start of its own lines' file names, or " +
				"give each the keys of its own lines.",
				this);
		}

		/// <summary>
		/// Loads a line's cues ahead of time, so the line starts with them in place.
		/// </summary>
		/// <param name="key">The line's key, named as for <see cref="Speak"/>.</param>
		/// <returns>A request to wait on, as <see cref="SpeakerContext.PreloadCuesAsync(string, string)"/> returns.</returns>
		public CuePreload Preload(string key)
		{
			return EnsureSpeaker() ? _speaker.PreloadCuesAsync(ResolveCueName(key)) : null;
		}



		private string AudioFileNameOf(string key)
		{

			if (_reading != null && string.Equals(_reading.Key, key, StringComparison.Ordinal))
				return _reading.Sound.getName(out string held, 256) == FMOD.RESULT.OK ? held : null;


			if (_lineFromList)
			{
				int listed = _voiceKeys.IndexOf(key);
				if (listed >= 0) return _voiceFiles[listed];
			}

			if (RuntimeManager.StudioSystem.getSoundInfo(key, out SOUND_INFO info) != FMOD.RESULT.OK) return null;


			FMOD.CREATESOUNDEXINFO extra = info.exinfo;
			if (RuntimeManager.CoreSystem.createSound(info.name_or_data, ReadingModeOf(info.mode) | FMOD.MODE.CREATESTREAM, ref extra, out FMOD.Sound file) != FMOD.RESULT.OK)
				return null;

			FMOD.Sound sound = file;
			if (file.getNumSubSounds(out int subSounds) == FMOD.RESULT.OK && subSounds > 0
			    && file.getSubSound(info.subsoundindex, out sound) != FMOD.RESULT.OK)
			{
				file.release();
				return null;
			}

			string name = sound.getName(out string read, 256) == FMOD.RESULT.OK ? read : null;
			file.release();
			return name;
		}

		/// <summary>
		/// Ends the line or the live voice. An event started by <see cref="Speak"/> is stopped, letting its sound fade as
		/// the event is authored to. An event passed to <see cref="Follow"/> is left playing and is no longer followed.
		/// </summary>
		/// <remarks>
		/// A microphone started by <see cref="StartMicrophone"/> stops recording, and one the bridge waits for is no longer
		/// waited for. A recording handed over by <see cref="FollowMicrophone"/> is left recording and is no longer read. A
		/// channel passed to <see cref="Follow(FMOD.Channel)"/> is left playing and is no longer followed.
		/// </remarks>
		public void Stop()
		{
			if (_live != LiveKind.None)
			{
				StopLive();
				return;
			}
			if (!_lineActive) return;
			if (_owned && _instance.isValid())
			{
				if (_startHeld) StartOwnedEvent();
				_instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			}
			EndLine();
		}


		private void StartHeldMicrophone()
		{
			bool paused = _micPaused;
			FmodMicrophoneDevice device = _resumeDevice;
			_startOnResume = false;
			if (StartMicrophone(device) && paused) PauseMicrophone();
		}

		private string CharacterName => _speaker != null ? _speaker.name : name;

		private bool EnsureSpeaker()
		{
			if (_speaker != null) return true;
			FaceCueBrain brain = _character != null ? _character : GetComponentInParent<FaceCueBrain>();
			_speaker = brain != null ? brain.GetComponent<SpeakerContext>() : GetComponentInParent<SpeakerContext>();
			return _speaker != null;
		}

		private bool CanStart(string key, bool keyRequired)
		{
			if (!isActiveAndEnabled) return false;
			if (!EnsureSpeaker())
			{
				FaceCueConsole.Error(
					"FMOD Bridge Has No Character on " + FaceCueConsole.Value(name) + ".",
					"The FaceCue FMOD Bridge found no FaceCue Brain on its object or above it, so there is no character to " +
					"speak the line" + (string.IsNullOrEmpty(key) ? string.Empty : " " + FaceCueConsole.Value(key)) +
					". Add the bridge to the character, or assign its Character.",
					this);
				return false;
			}
			if (keyRequired && string.IsNullOrEmpty(key))
			{
				FaceCueConsole.Error(
					"FMOD Bridge Given No Line Key on Character " + FaceCueConsole.Value(CharacterName) + ".",
					"A line is played by its key, and the call passed none.",
					this);
				return false;
			}
			return true;
		}

		private void BeginLine(EventInstance instance, string key, bool owned, LineState state, IReadOnlyList<string> keys = null)
		{
			_instance = instance;
			_owned = owned;
			_state = state;
			_key = key;
			_lineNumber++;
			_lineActive = true;
			_voiceSounding = false;
			_paused = false;
			_time = 0f;
			_length = 0f;
			_pitch = 1f;
			_startHeld = false;
			_heldFor = null;
			_channel = default;
			_settledFrame = -1;
			_resumeSeenAt = -1f;
			_pace = null;
			_voiceOffset = 0.0;

			if (_timeStep <= 0f) ReadTimeStep();
			_voiceKeys.Clear();
			_voiceFiles.Clear();
			_lineFromList = false;
			OpenSamples(key);

			_resolvedFromAudioFile = false;
			_cueId = ResolveCueName(key);

			_cueIdFollowsVoice = !owned && (string.IsNullOrEmpty(key) || _resolvedFromAudioFile);



			if (!owned)
			{
				if (!string.IsNullOrEmpty(key)) AddVoiceFile(key);
				else if (keys != null)
					for (int i = 0; i < keys.Count; i++)
						if (!string.IsNullOrEmpty(keys[i])) AddVoiceFile(keys[i]);
			}
			_lineFromList = string.IsNullOrEmpty(key) && _voiceFiles.Count > 0;
			if (_lineFromList) BeginListReading();

			_linePick = _followedVoice == FmodFollowedVoice.PrefixedFiles && string.IsNullOrEmpty(_voicePrefix)
				? FmodFollowedVoice.AllBakedFiles
				: _followedVoice;
			_linePrefix = _voicePrefix;
			_lineHadVoice = false;
			_lineSawSound = false;
			_otherFileSeen = null;
			_endedChannels.Clear();
			_followedChannels.Clear();
			_otherChannels.Clear();
			_soundsJudged.Clear();
			_leftAt.Clear();
			_followedKeys.Clear();
			_pendingNames.Clear();
			WarnWithoutListener();

			IVoiceSource assigned = _speaker.VoiceSource;
			if (assigned == null) _speaker.SetVoiceSource(this);
			else if (!ReferenceEquals(assigned, this)) WarnNotTheVoiceSource(assigned, key);

			if (!owned) JoinFollowing();
		}

		private void AddVoiceFile(string key)
		{
			string file = AudioFileNameOf(key);
			if (string.IsNullOrEmpty(file)) return;
			_voiceKeys.Add(key);
			_voiceFiles.Add(file);
		}


		private bool TakesAnyBakedLine => !_owned && _voiceFiles.Count == 0 && _linePick == FmodFollowedVoice.AllBakedFiles;

		private void JoinFollowing()
		{
			for (int i = 0; i < s_following.Count; i++)
			{
				FaceCueFmodBridge other = s_following[i];
				if (ReferenceEquals(other, this) || !other._lineActive || other._instance.handle != _instance.handle) continue;
				if (TakesAnyBakedLine || other.TakesAnyBakedLine) WarnSharedEvent(other);
			}
			if (!s_following.Contains(this)) s_following.Add(this);
		}




		private void NameFromVoice()
		{
			if (_channel.getCurrentSound(out FMOD.Sound sound) != FMOD.RESULT.OK || !sound.hasHandle()) return;
			if (sound.getName(out string fileName, 256) != FMOD.RESULT.OK || string.IsNullOrEmpty(fileName)) return;

			if (_reading != null
			    && (_reading.Sound.getName(out string opened, 256) != FMOD.RESULT.OK
			        || !string.Equals(opened, fileName, StringComparison.Ordinal)))
				LetGo(_reading);

			_cueId = CueNameOfSound(fileName);
		}

		private static readonly string[] s_audioFileExtensions = { ".wav", ".ogg", ".mp3", ".flac" };




		internal static string CueNameOfSound(string soundName)
		{
			if (string.IsNullOrEmpty(soundName)) return soundName;
			int start = Math.Max(soundName.LastIndexOf('/'), soundName.LastIndexOf('\\')) + 1;
			int end = soundName.Length;
			for (int i = 0; i < s_audioFileExtensions.Length; i++)
			{
				string extension = s_audioFileExtensions[i];
				if (end - start <= extension.Length
				    || !soundName.EndsWith(extension, StringComparison.OrdinalIgnoreCase)) continue;
				end -= extension.Length;
				break;
			}
			return start == 0 && end == soundName.Length ? soundName : soundName.Substring(start, end - start);
		}


		private void WarnNotTheVoiceSource(IVoiceSource assigned, string key)
		{
			if (_notTheVoiceSourceWarned) return;
			_notTheVoiceSourceWarned = true;
			string other = assigned is UnityEngine.Object unityObject ? unityObject.name : assigned.GetType().Name;
			FaceCueConsole.Warning(
				"FMOD Bridge Is Not the Voice Source of Character " + FaceCueConsole.Value(CharacterName) + ".",
				"The character's Voice Source is " + FaceCueConsole.Value(other) + ", so the character follows that voice and " +
				"not the line" + (string.IsNullOrEmpty(key) ? string.Empty : " " + FaceCueConsole.Value(key)) +
				" this bridge is playing. Assign the FaceCue FMOD Bridge as the " +
				"character's Voice Source, or leave Voice Source empty and the bridge takes it when the game starts.",
				this);
		}



		private void StartOwnedEvent()
		{
			_startHeld = false;
			_heldFor = null;
			if (!_instance.isValid()) return;
			_instance.start();
			_instance.release();
		}

		private void EndLine()
		{
			s_following.Remove(this);
			_lineActive = false;
			_voiceSounding = false;
			_paused = false;
			_startHeld = false;
			_heldFor = null;
			_state = null;
			_channel = default;
			_tap?.Detach();
			_settledFrame = -1;
			_pace = null;
			CloseSamples();
		}



		private void Settle()
		{
			int frame = UnityEngine.Time.frameCount;
			if (frame == _settledFrame) return;
			_settledFrame = frame;
			if (_live != LiveKind.None)
			{
				SettleLive();
				return;
			}
			if (!_lineActive || _startHeld) return;



			if (_voiceSounding && Paced)
			{
				SettlePaced();
				return;
			}

			if (!_instance.isValid()
			    || _instance.getPlaybackState(out PLAYBACK_STATE state) != FMOD.RESULT.OK
			    || state == PLAYBACK_STATE.STOPPED)
			{
				if (_owned && !_voiceSounding && _state != null && !_state.SoundAsked) WarnNoLineAsked(_key);
				if (!_owned && !_lineHadVoice) WarnNoVoiceFound();
				EndLine();
				return;
			}

			if (!_voiceSounding)
			{


				if (!TakeVoice(newerOnly: false)) return;
			}
			else if (_state != null && _state.VoiceStopped)
			{
				VoiceEnded();
				return;
			}
			else
			{

				TakeVoice(newerOnly: true);
			}


			if (_channel.getPosition(out uint position, FMOD.TIMEUNIT.PCM) != FMOD.RESULT.OK)
			{
				VoiceEnded();
				return;
			}



			if (position < _lastPosition && !_voiceLoops)
			{
				VoiceEnded();
				return;
			}
			_lastPosition = position;

			_time = _channelRate > 0f ? position / _channelRate : 0f;
			SettlePause(position);
			if (_instance.getPitch(out _, out float finalPitch) == FMOD.RESULT.OK) _pitch = finalPitch;
			_tap?.Follow(position, _pitch);
		}



		private void SettlePaced()
		{
			double at = _pace.EventTime - _voiceOffset;
			_time = at > 0.0 ? (float)at : 0f;
			_paused = _pace.Holding;
			_pitch = 1f;
			if (_length > 0f && at >= _length) VoiceEnded();
		}




		private void SettlePause(uint position)
		{
			_instance.getPaused(out bool eventPaused);
			if (eventPaused)
			{
				_paused = true;
				_pausedAt = position;
				_resumeSeenAt = -1f;
				return;
			}

			if (!_paused) return;

			float now = UnityEngine.Time.realtimeSinceStartup;
			if (position != _pausedAt) _paused = false;
			else if (_resumeSeenAt < 0f) _resumeSeenAt = now;
			else if (now - _resumeSeenAt > ResumeWaitSeconds) _paused = false;
		}




		private void VoiceEnded()
		{
			if (_owned)
			{
				EndLine();
				return;
			}
			_endedChannels.Add(_channel.handle);
			_channel = default;
			_tap?.Detach();
			_voiceSounding = false;
			_paused = false;
			_time = 0f;
			_length = 0f;
			_lastPosition = 0;
		}


		private bool TakeVoice(bool newerOnly)
		{
			if (_instance.getChannelGroup(out FMOD.ChannelGroup group) != FMOD.RESULT.OK) return false;
			if (!TryFindChannel(group, 0, newerOnly, out FMOD.Channel found, out int keyIndex)) return false;

			if (_voiceSounding) _leftAt[_channel.handle] = _lastPosition;
			_channel = found;
			_followedChannels.Add(found.handle);
			_voiceSounding = true;
			if (_lineHadVoice) _lineNumber++;
			_lineHadVoice = true;
			_paused = false;
			_resumeSeenAt = -1f;

			_channelRate = 0f;
			_length = 0f;
			if (_channel.getCurrentSound(out FMOD.Sound sound) == FMOD.RESULT.OK && sound.hasHandle())
			{
				sound.getDefaults(out _channelRate, out _);
				if (sound.getLength(out uint milliseconds, FMOD.TIMEUNIT.MS) == FMOD.RESULT.OK) _length = milliseconds / 1000f;
			}
			if (_channelRate <= 0f) _channel.getFrequency(out _channelRate);
			_lastPosition = 0;
			_voiceLoops = _channel.getLoopCount(out int loops) == FMOD.RESULT.OK && loops != 0;

			_voiceOffset = 0.0;
			if (_channelRate > 0f && _instance.getTimelinePosition(out int eventMs) == FMOD.RESULT.OK
			    && _channel.getPosition(out uint voiceAt, FMOD.TIMEUNIT.PCM) == FMOD.RESULT.OK)
				_voiceOffset = eventMs / 1000.0 - voiceAt / (double)_channelRate;
			if (_pace != null && UnityEngine.Time.captureDeltaTime > 0f && _pace.EventTime - _voiceOffset > LateInRecordingSeconds)
				ReportRecordingRanAhead();


			if (_lineFromList)
			{
				_followedKeys[found.handle] = keyIndex;
				LetGoOfPlayedLines(keyIndex);
				ReadListLine(keyIndex);
				_key = _voiceKeys[keyIndex];
				_resolvedFromAudioFile = false;
				_cueId = ResolveCueName(_key);
				_cueIdFollowsVoice = _resolvedFromAudioFile;
			}
			if (_cueIdFollowsVoice) NameFromVoice();
			ListenIfNoCopy();
			return true;
		}




		private void ListenIfNoCopy()
		{
			if (_reading != null || _channel.getCurrentSound(out FMOD.Sound sound) != FMOD.RESULT.OK || !sound.hasHandle())
			{
				_tap?.Detach();
				return;
			}
			float pitch = _instance.getPitch(out _, out float finalPitch) == FMOD.RESULT.OK ? finalPitch : 1f;
			(_tap ??= new FmodVoiceTap()).Prepare(_channel, sound, _channelRate, pitch);
		}




		private bool HearsVoice => _live == LiveKind.None && _reading == null && _tap != null && _tap.Listening && !Paced;



		private bool TryFindChannel(FMOD.ChannelGroup group, int depth, bool newerOnly, out FMOD.Channel found, out int keyIndex)
		{
			found = default;
			keyIndex = 0;
			if (group.getNumChannels(out int channels) == FMOD.RESULT.OK)
			{
				for (int i = 0; i < channels; i++)
				{
					if (group.getChannel(i, out FMOD.Channel channel) != FMOD.RESULT.OK) continue;
					if (channel.getPosition(out _, FMOD.TIMEUNIT.PCM) != FMOD.RESULT.OK) continue;
					_lineSawSound = true;
					IntPtr handle = channel.handle;
					if (_endedChannels.Contains(handle) || _otherChannels.Contains(handle)) continue;
					if (_followedChannels.Contains(handle))
					{
						if (newerOnly) continue;

						if (channel.getPosition(out uint now, FMOD.TIMEUNIT.PCM) != FMOD.RESULT.OK
						    || (_leftAt.TryGetValue(handle, out uint left) && now < left))
						{
							_endedChannels.Add(handle);
							continue;
						}
					}
					if (!IsTheVoice(channel, out keyIndex)) continue;
					found = channel;
					return true;
				}
			}

			if (depth >= MaxGroupDepth || group.getNumGroups(out int groups) != FMOD.RESULT.OK) return false;
			for (int g = 0; g < groups; g++)
			{
				if (group.getGroup(g, out FMOD.ChannelGroup child) != FMOD.RESULT.OK) continue;
				if (TryFindChannel(child, depth + 1, newerOnly, out found, out keyIndex)) return true;
			}
			return false;
		}

		private bool IsTheVoice(FMOD.Channel channel, out int keyIndex)
		{
			keyIndex = 0;
			if (channel.getCurrentSound(out FMOD.Sound sound) != FMOD.RESULT.OK || !sound.hasHandle()) return false;

			if (_owned)
			{

				IntPtr own = _state != null ? _state.Sound : IntPtr.Zero;
				if (own == IntPtr.Zero) return false;
				if (sound.handle == own) return true;
				return sound.getSubSoundParent(out FMOD.Sound parent) == FMOD.RESULT.OK && parent.handle == own;
			}

			if (_soundsJudged.TryGetValue(sound.handle, out keyIndex) && keyIndex != Undecided) return keyIndex >= 0;
			keyIndex = JudgeSound(sound);
			_soundsJudged[sound.handle] = keyIndex;

			if (keyIndex == -1) _otherChannels.Add(channel.handle);
			return keyIndex >= 0;
		}



		private int JudgeSound(FMOD.Sound sound)
		{
			if (!_pendingNames.TryGetValue(sound.handle, out string file))
			{
				if (sound.getName(out file, 256) != FMOD.RESULT.OK || string.IsNullOrEmpty(file)) return -1;
				file = CueNameOfSound(file);
			}

			int index = -1;
			if (_voiceFiles.Count > 0)
			{
				for (int i = 0; i < _voiceFiles.Count; i++)
				{
					if (!string.Equals(file, _voiceFiles[i], StringComparison.Ordinal)) continue;
					index = i;
					break;
				}
			}
			else if (_linePick == FmodFollowedVoice.PrefixedFiles)
			{
				if (!string.IsNullOrEmpty(_linePrefix) && file.StartsWith(_linePrefix, StringComparison.OrdinalIgnoreCase)) index = 0;
			}
			else
			{
				bool baked = _speaker.HasBakedCuesNow(file, out bool decided);
				if (!decided)
				{
					_pendingNames[sound.handle] = file;
					return Undecided;
				}
				_pendingNames.Remove(sound.handle);
				if (baked) index = 0;
			}

			if (index < 0 && _otherFileSeen == null) _otherFileSeen = file;
			return index;
		}

		private const int BlocksAheadInABrowser = 2;

		private void ReadTimeStep()
		{
			FMOD.System core = RuntimeManager.CoreSystem;
			if (core.getDSPBufferSize(out uint blockLength, out int blocks) != FMOD.RESULT.OK) return;
			if (core.getSoftwareFormat(out int rate, out _, out _) != FMOD.RESULT.OK || rate <= 0) return;
			_timeStep = blockLength / (float)rate;



			bool pulledByBrowser = core.getOutput(out FMOD.OUTPUTTYPE output) == FMOD.RESULT.OK
				&& (output == FMOD.OUTPUTTYPE.AUDIOWORKLET || output == FMOD.OUTPUTTYPE.WEBAUDIO);
			int blocksAhead = pulledByBrowser ? BlocksAheadInABrowser : blocks;
			_outputDelay = blocksAhead > 0 ? blockLength * blocksAhead / (float)rate : 0f;
		}


		private void WarnWithoutListener()
		{
			if (s_listenerWarned || StudioListener.ListenerCount > 0) return;
			s_listenerWarned = true;
			FaceCueConsole.Warning(
				"No FMOD Studio Listener in the Scene for Character " + FaceCueConsole.Value(CharacterName) + ".",
				"FMOD plays a positioned event for a Studio Listener, and the scene has none, so this character's voice " +
				"can play silently while the character speaks. Add an FMOD Studio Listener to the camera or the player.",
				this);
		}


		[AOT.MonoPInvokeCallback(typeof(EVENT_CALLBACK))]
		private static FMOD.RESULT OnEvent(EVENT_CALLBACK_TYPE type, IntPtr instancePointer, IntPtr parameterPointer)
		{
			var instance = new EventInstance(instancePointer);
			if (instance.getUserData(out IntPtr userData) != FMOD.RESULT.OK || userData == IntPtr.Zero) return FMOD.RESULT.OK;

			GCHandle handle = GCHandle.FromIntPtr(userData);
			var state = handle.Target as LineState;

			switch (type)
			{
				case EVENT_CALLBACK_TYPE.CREATE_PROGRAMMER_SOUND:
				{
					if (state == null) break;
					state.SoundAsked = true;
					if (RuntimeManager.StudioSystem.getSoundInfo(state.Key, out SOUND_INFO info) != FMOD.RESULT.OK) break;


					FMOD.MODE mode = (info.mode & ~FMOD.MODE.LOOP_NORMAL) | FMOD.MODE.CREATECOMPRESSEDSAMPLE;
					FMOD.RESULT made = FMOD.RESULT.ERR_UNSUPPORTED;
					FMOD.Sound created = default;
					if (s_loadsInBackground)
					{
						made = RuntimeManager.CoreSystem.createSound(info.name_or_data, mode | FMOD.MODE.NONBLOCKING, ref info.exinfo, out created);
						if (made == FMOD.RESULT.ERR_UNSUPPORTED) s_loadsInBackground = false;
					}
					if (made == FMOD.RESULT.ERR_UNSUPPORTED)
						made = RuntimeManager.CoreSystem.createSound(info.name_or_data, mode, ref info.exinfo, out created);
					if (made != FMOD.RESULT.OK) break;
					state.Sound = created.handle;
					Marshal.WriteIntPtr(parameterPointer, s_soundOffset, created.handle);
					Marshal.WriteInt32(parameterPointer, s_subsoundIndexOffset, info.subsoundindex);
					break;
				}
				case EVENT_CALLBACK_TYPE.DESTROY_PROGRAMMER_SOUND:
					new FMOD.Sound(Marshal.ReadIntPtr(parameterPointer, s_soundOffset)).release();
					break;
				case EVENT_CALLBACK_TYPE.SOUND_STOPPED:

					if (state != null && IsOwnSound(state, parameterPointer)) state.VoiceStopped = true;
					break;
				case EVENT_CALLBACK_TYPE.DESTROYED:
					instance.setUserData(IntPtr.Zero);
					handle.Free();
					break;
			}
			return FMOD.RESULT.OK;
		}




		private sealed class ReadLine
		{
			public string Key;
			public FMOD.Sound File;
			public FMOD.Sound Sound;
			public int SubSound;
			public ReadLineState State;
			public bool InBackground;
			public bool Played;
			public FMOD.SOUND_FORMAT Format;
			public int Rate;
			public int Channels;
			public int Frames;
		}

		private enum ReadLineState
		{
			Closed,
			Opening,
			Ready,
			Unreadable
		}



		private const int LinesAhead = 1;

		private const float WaitCapSeconds = 0.02f;

		private readonly ReadLine _single = new ReadLine();
		private readonly List<ReadLine> _listLines = new List<ReadLine>(4);
		private int _listCount;
		private ReadLine _reading;
		private int _decodeAt = -1;



		private readonly List<FMOD.Sound> _letGo = new List<FMOD.Sound>(4);



		private void OpenLine(ReadLine line, bool background)
		{
			line.State = ReadLineState.Unreadable;
			if (RuntimeManager.StudioSystem.getSoundInfo(line.Key, out SOUND_INFO info) != FMOD.RESULT.OK) return;

			FMOD.MODE mode = ReadingModeOf(info.mode);
			line.InBackground = background && s_loadsInBackground && (mode & FMOD.MODE.CREATESTREAM) == 0;
			FMOD.CREATESOUNDEXINFO extra = info.exinfo;
			FMOD.RESULT made = RuntimeManager.CoreSystem.createSound(info.name_or_data,
				line.InBackground ? mode | FMOD.MODE.NONBLOCKING : mode, ref extra, out line.File);
			if (made == FMOD.RESULT.ERR_UNSUPPORTED && line.InBackground)
			{
				s_loadsInBackground = false;
				line.InBackground = false;
				made = RuntimeManager.CoreSystem.createSound(info.name_or_data, mode, ref extra, out line.File);
			}
			if (made != FMOD.RESULT.OK)
			{
				line.File = default;
				return;
			}

			line.SubSound = info.subsoundindex;
			line.State = ReadLineState.Opening;

			Settled(line);
		}


		private bool Settled(ReadLine line)
		{
			if (line.State != ReadLineState.Opening) return true;
			if (line.File.getOpenState(out FMOD.OPENSTATE state, out _, out _, out _) != FMOD.RESULT.OK
			    || state == FMOD.OPENSTATE.ERROR)
			{
				Unreadable(line);
				return true;
			}
			if (state != FMOD.OPENSTATE.READY) return false;

			line.Sound = line.File;
			if (line.File.getNumSubSounds(out int subSounds) == FMOD.RESULT.OK && subSounds > 0
			    && line.File.getSubSound(line.SubSound, out line.Sound) != FMOD.RESULT.OK)
			{
				Unreadable(line);
				return true;
			}

			line.Sound.getFormat(out _, out line.Format, out line.Channels, out _);
			line.Sound.getDefaults(out float rate, out _);
			line.Sound.getLength(out uint frames, FMOD.TIMEUNIT.PCM);


			if ((line.Format != FMOD.SOUND_FORMAT.PCM16 && line.Format != FMOD.SOUND_FORMAT.PCMFLOAT)
			    || line.Channels <= 0 || rate <= 0f || frames == 0)
			{
				Unreadable(line);
				return true;
			}

			line.Rate = Mathf.RoundToInt(rate);
			line.Frames = (int)frames;
			line.State = ReadLineState.Ready;
			return true;
		}

		private void Unreadable(ReadLine line)
		{
			if (line.File.hasHandle()) Release(line.File);
			line.File = default;
			line.Sound = default;
			line.Frames = 0;
			line.State = ReadLineState.Unreadable;
		}

		private static void Release(FMOD.Sound sound) => sound.release();


		private void LetGo(ReadLine line)
		{
			if (line.State == ReadLineState.Opening && !Settled(line)) _letGo.Add(line.File);
			else if (line.File.hasHandle()) Release(line.File);
			line.File = default;
			line.Sound = default;
			line.Frames = 0;
			line.State = ReadLineState.Closed;
			if (ReferenceEquals(_reading, line)) _reading = null;
		}

		private void ReleaseLetGo()
		{
			for (int i = _letGo.Count - 1; i >= 0; i--)
			{
				FMOD.Sound sound = _letGo[i];
				if (sound.getOpenState(out FMOD.OPENSTATE state, out _, out _, out _) == FMOD.RESULT.OK
				    && state != FMOD.OPENSTATE.READY && state != FMOD.OPENSTATE.ERROR)
					continue;
				Release(sound);
				_letGo.RemoveAt(i);
			}
		}



		private void BeginListReading()
		{
			_listCount = _voiceKeys.Count;
			while (_listLines.Count < _listCount) _listLines.Add(new ReadLine());
			for (int i = 0; i < _listCount; i++)
			{
				ReadLine line = _listLines[i];
				line.Key = _voiceKeys[i];
				line.Played = false;
				line.State = ReadLineState.Closed;
			}
			OpenAhead(-1);
		}


		private void OpenAhead(int playing)
		{
			if (!s_loadsInBackground) return;
			int last = Mathf.Min(_listCount - 1, playing + LinesAhead);
			for (int i = playing + 1; i <= last; i++)
			{
				ReadLine line = _listLines[i];
				if (line.Played || line.State != ReadLineState.Closed) continue;
				OpenLine(line, background: true);
			}
		}



		private void ReadListLine(int index)
		{
			ReadLine line = _listLines[index];
			if (line.State == ReadLineState.Closed)
			{
				OpenLine(line, background: false);
			}
			else if (line.State == ReadLineState.Opening && !Settled(line))
			{
				WaitFor(line);
				if (line.State == ReadLineState.Opening)
				{

					_letGo.Add(line.File);
					line.File = default;
					OpenLine(line, background: false);
				}
			}

			line.Played = true;
			_reading = line.State == ReadLineState.Ready ? line : null;
			_decodeAt = -1;
			OpenAhead(index);
		}


		private void WaitFor(ReadLine line)
		{
			long began = System.Diagnostics.Stopwatch.GetTimestamp();
			long cap = (long)(WaitCapSeconds * System.Diagnostics.Stopwatch.Frequency);
			while (!Settled(line) && System.Diagnostics.Stopwatch.GetTimestamp() - began < cap)
				System.Threading.Thread.Yield();
		}



		private void LetGoOfPlayedLines(int keep)
		{
			for (int i = 0; i < _listCount; i++)
			{
				ReadLine line = _listLines[i];
				if (i == keep || !line.Played || line.State == ReadLineState.Closed || StillSounding(i)) continue;
				LetGo(line);
			}
		}

		private bool StillSounding(int index)
		{
			foreach (KeyValuePair<IntPtr, int> followed in _followedKeys)
			{
				if (followed.Value != index || _endedChannels.Contains(followed.Key)) continue;
				if (new FMOD.Channel(followed.Key).getPosition(out _, FMOD.TIMEUNIT.PCM) == FMOD.RESULT.OK) return true;
			}
			return false;
		}


		private const int MaxReadSizes = 8;
		private readonly Dictionary<int, byte[]> _readBuffers = new Dictionary<int, byte[]>(4);





		private FMOD.MODE ReadingModeOf(FMOD.MODE tableMode)
		{
			bool bankInMemory = (tableMode & (FMOD.MODE.OPENMEMORY_POINT | FMOD.MODE.OPENMEMORY)) != 0;
			FMOD.MODE mode = (tableMode & ~(FMOD.MODE.NONBLOCKING | FMOD.MODE.CREATECOMPRESSEDSAMPLE | FMOD.MODE.CREATESTREAM
			                                | FMOD.MODE.LOOP_NORMAL)) | FMOD.MODE.OPENONLY;
			if ((mode & FMOD.MODE.OPENMEMORY_POINT) != 0) mode = (mode & ~FMOD.MODE.OPENMEMORY_POINT) | FMOD.MODE.OPENMEMORY;
			if (_voiceMemory == FmodVoiceMemory.Streamed || (_voiceMemory == FmodVoiceMemory.Auto && bankInMemory))
				mode |= FMOD.MODE.CREATESTREAM;
			return mode;
		}


		private void OpenSamples(string key)
		{
			CloseSamples();
			if (string.IsNullOrEmpty(key)) return;
			_single.Key = key;
			OpenLine(_single, background: false);
			if (_single.State == ReadLineState.Ready) _reading = _single;
		}

		private void CloseSamples()
		{
			LetGo(_single);
			for (int i = 0; i < _listCount; i++) LetGo(_listLines[i]);
			_listCount = 0;
			_reading = null;
			_decodeAt = -1;
		}

		/// <summary>
		/// True while the line playing is one the bridge can only follow as it plays, a line followed without its key, rather
		/// than one whose whole audio it holds. Live Viseme and Live Amplitude then move the mouth with each sound rather than
		/// just ahead of it.
		/// </summary>
		/// <remarks>False for a microphone or another player's voice, which <see cref="IsLiveVoice"/> reports.</remarks>
		public bool HearsLineAsItPlays => HearsVoice;

		private const string WholeLineFixText =
			"To give FaceCue the whole line's audio, put the line in an FMOD audio table and follow it with its key.";

		private byte[] ReadBufferOfLength(int length)
		{
			if (_readBuffers.TryGetValue(length, out byte[] buffer)) return buffer;
			if (_readBuffers.Count >= MaxReadSizes) _readBuffers.Clear();
			buffer = new byte[length];
			_readBuffers[length] = buffer;
			return buffer;
		}



		private enum LiveKind
		{
			None,
			Microphone,
			GameMicrophone,
			Channel,
		}

		private LiveKind _live;
		private bool LiveLine => _live != LiveKind.None;
		private bool LiveMicrophone => _live == LiveKind.Microphone || _live == LiveKind.GameMicrophone;


		private const int RecordSeconds = 4;


		private const int UnofferedPart = 4;
		private const float LookEverySeconds = 1f;
		private const int NameLength = 256;

		private MicrophoneProblem _micProblem;
		private int _micProblemsSaid;
		private FmodMicrophoneDevice _micDevice;
		private bool _micFollowsDefault;
		private bool _micPaused;
		private bool _micWaiting;
		private float _micNextLook;


		private bool _appPaused;
		private bool _startOnResume;
		private FmodMicrophoneDevice _resumeDevice;


		private FMOD.System _micSystem;
		private FMOD.Sound _micSound;
		private int _micDriver = -1;
		private Guid _micGuid;
		private int _micRate;
		private int _micChannels;
		private int _micBytesPerSample;
		private bool _micShortSamples;
		private uint _micLength;
		private bool _micSoundGone;
		private short[] _micShorts;



		private uint _micLastPosition;
		private long _micHeard;
		private long _micLineStart;
		private long _micHeld;
		private uint _micStep;

		private double _micLastLookAt;

		private FMOD.Channel _liveChannel;



		private static readonly Dictionary<Guid, bool> s_systemAudio = new Dictionary<Guid, bool>();

		/// <summary>
		/// What the bridge is doing with a microphone: recording one, following the game's, paused, or waiting for one.
		/// <see cref="MicrophoneState.Stopped"/> while no microphone is in use, another player's voice included.
		/// </summary>
		public MicrophoneState MicrophoneState
		{
			get
			{
				switch (_live)
				{
					case LiveKind.Microphone:
						return _micWaiting ? MicrophoneState.WaitingForDevice
							: _micPaused ? MicrophoneState.Paused : MicrophoneState.Recording;
					case LiveKind.GameMicrophone:
						return _micPaused ? MicrophoneState.Paused : MicrophoneState.Following;
					default:
						return MicrophoneState.Stopped;
				}
			}
		}

		/// <summary>
		/// What last kept the microphone from giving the character a voice, <see cref="MicrophoneProblem.None"/> when
		/// nothing has. Cleared as a microphone starts, and as one that was disconnected records again.
		/// </summary>
		/// <remarks>It stays after <see cref="Stop"/>, so a game can show why the microphone ended.</remarks>
		public MicrophoneProblem MicrophoneProblem => _micProblem;

		/// <summary>
		/// The microphone the bridge records or follows, or waits for. <see cref="FmodMicrophoneDevice.Default"/> while no
		/// microphone is in use.
		/// </summary>
		/// <remarks>For a microphone started with <see cref="FmodMicrophoneDevice.Default"/>, the input that is the system's
		/// default, which changes when the system's default does.</remarks>
		public FmodMicrophoneDevice MicrophoneDevice => _micDevice;

		/// <summary>
		/// Lists the microphones connected now that the bridge can record, for a menu where the player picks one.
		/// </summary>
		/// <param name="results">The list to fill. It is cleared first.</param>
		/// <param name="includeSystemAudio">True to list too the inputs that capture what the system plays, which FMOD offers
		/// on some platforms. They come after the microphones.</param>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="results"/> is null.</exception>
		/// <remarks>
		/// Call it while the game runs. In the editor outside Play mode, pass FMOD for Unity's editor system to
		/// <see cref="GetMicrophones(FMOD.System, List{FmodMicrophoneDevice}, bool)"/> instead. Each call reads every device's
		/// name, so call it when the list is wanted rather than every frame.
		/// </remarks>
		/// <example>
		/// <code>
		/// var microphones = new List&lt;FmodMicrophoneDevice&gt;();
		/// FaceCueFmodBridge.GetMicrophones(microphones, includeSystemAudio: false);
		/// foreach (FmodMicrophoneDevice microphone in microphones)
		///     dropdown.options.Add(new Dropdown.OptionData(microphone.Name));
		/// </code>
		/// </example>
		public static void GetMicrophones(List<FmodMicrophoneDevice> results, bool includeSystemAudio) =>
			GetMicrophones(RuntimeManager.CoreSystem, results, includeSystemAudio);

		/// <summary>
		/// Lists the microphones connected now that a given FMOD system can record, such as FMOD for Unity's editor system
		/// for a tool that runs outside Play mode.
		/// </summary>
		/// <param name="system">The FMOD core system to ask. Nothing is listed for one with no handle.</param>
		/// <param name="results">The list to fill. It is cleared first.</param>
		/// <param name="includeSystemAudio">True to list too the inputs that capture what the system plays, which FMOD offers
		/// on some platforms. They come after the microphones.</param>
		/// <exception cref="ArgumentNullException">Thrown when <paramref name="results"/> is null.</exception>
		/// <remarks>
		/// The devices are the same as the game's own FMOD system lists, so one picked here can be saved and passed to
		/// <see cref="StartMicrophone"/> while the game runs.
		/// </remarks>
		public static void GetMicrophones(FMOD.System system, List<FmodMicrophoneDevice> results, bool includeSystemAudio)
		{
			if (results == null) throw new ArgumentNullException(nameof(results));
			results.Clear();
			if (!system.hasHandle() || system.getRecordNumDrivers(out int count, out _) != FMOD.RESULT.OK) return;

			int inputs = 0;
			for (int i = 0; i < count; i++)
			{
				if (!ReadDriver(system, i, out FmodMicrophoneDevice device, out _, out _, out bool connected) || !connected)
					continue;
				if (!device.IsSystemAudio) results.Insert(inputs++, device);
				else if (includeSystemAudio) results.Add(device);
			}
		}

		/// <summary>
		/// Records a microphone through FMOD and has the character speak whatever it hears, for the player's own voice.
		/// </summary>
		/// <param name="device">The microphone to record: one <see cref="GetMicrophones(List{FmodMicrophoneDevice}, bool)"/>
		/// lists, one made again from a saved choice, or <see cref="FmodMicrophoneDevice.Default"/> for the system's default
		/// input.</param>
		/// <returns>True when recording started, or will start once the app is back from a pause. False when it could not,
		/// with the reason in <see cref="MicrophoneProblem"/> and in the Console.</returns>
		/// <remarks>
		/// <para>
		/// The microphone takes the place of a line. Any line playing through the bridge ends first, and the character
		/// follows the microphone through Live Viseme or Live Amplitude until <see cref="Stop"/>, or until the microphone
		/// itself stops. Nothing is played back, so players do not hear themselves through the bridge. To let them, the
		/// game records the microphone, plays it back its own way, and hands the recording to
		/// <see cref="FollowMicrophone"/>.
		/// </para>
		/// <para>
		/// A microphone that is disconnected ends the line, and the bridge records it again by itself as soon as it is
		/// connected, with a new line. It never moves to another microphone by itself. With
		/// <see cref="FmodMicrophoneDevice.Default"/> it follows the system's default instead, moving whenever the
		/// system's default input changes.
		/// </para>
		/// <para>
		/// FMOD runs one recording of a microphone at a time, and starting a second stops the first. When the game already
		/// records this microphone through FMOD, the bridge leaves it alone and returns false. When the game starts
		/// recording it while the bridge does, the bridge's recording stops and the line ends. Either way, hand the game's
		/// recording to <see cref="FollowMicrophone"/> instead.
		/// </para>
		/// <para>
		/// A recording stopped from other code, with FMOD's <c>recordStop</c>, ends the line too, and the bridge does not
		/// start it again by itself. To end the microphone from the game's own code, call <see cref="Stop"/>.
		/// </para>
		/// <para>
		/// On Android the app needs the microphone permission first. The bridge never asks for it, so ask for it with
		/// Unity's <c>Permission.RequestUserPermission</c> and call this once it is granted. Called while the app is paused,
		/// as it is from the answer to that request, it starts recording once the app is back, and
		/// <see cref="MicrophoneState"/> reads <see cref="MicrophoneState.WaitingForDevice"/> until then. A browser build can't
		/// record a microphone through FMOD, so this returns false there.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // push-to-talk: the microphone records throughout, and the character speaks only while the key is held
		/// void Start()
		/// {
		///     bridge.StartMicrophone(FmodMicrophoneDevice.Default);
		///     bridge.PauseMicrophone();
		/// }
		///
		/// void Update()
		/// {
		///     if (Input.GetKeyDown(KeyCode.V)) bridge.ResumeMicrophone();
		///     if (Input.GetKeyUp(KeyCode.V)) bridge.PauseMicrophone();
		/// }
		/// </code>
		/// </example>
		public bool StartMicrophone(FmodMicrophoneDevice device)
		{
			if (!CanStart(null, keyRequired: false)) return false;
			Stop();
			_micProblem = MicrophoneProblem.None;
#if UNITY_WEBGL && !UNITY_EDITOR
			if (NoteMicrophoneProblem(MicrophoneProblem.DidNotStart))
			{
				FaceCueConsole.Warning(
					"FMOD Microphone Did Not Start on Character " + FaceCueConsole.Value(CharacterName) + ".",
					"A browser build can't record a microphone through FMOD, so the character has no microphone to follow. " +
					"Start the microphone in builds for other platforms only.",
					this);
			}
			return false;
#else
#if UNITY_ANDROID && !UNITY_EDITOR
			if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone))
			{
				if (NoteMicrophoneProblem(MicrophoneProblem.NoPermission))
				{
					FaceCueConsole.Warning(
						"FMOD Microphone Has No Permission on Character " + FaceCueConsole.Value(CharacterName) + ".",
						"The app has not been given permission to use the microphone, so the bridge did not start recording. " +
						"The bridge never asks for it itself. Ask for it with Unity's Permission.RequestUserPermission and " +
						"Permission.Microphone, and call StartMicrophone once it is granted.",
						this);
				}
				return false;
			}
#endif


			if (_appPaused)
			{
				_startOnResume = true;
				_resumeDevice = device;
				_micDevice = device;
				_micFollowsDefault = device.IsDefault;
				_micPaused = false;
				_micWaiting = true;
				_live = LiveKind.Microphone;
				return true;
			}

			FMOD.System core = RuntimeManager.CoreSystem;
			int driver = FindDriver(core, device);
			if (driver < 0 || !ReadDriver(core, driver, out FmodMicrophoneDevice found, out int rate, out int channels, out _))
			{
				if (NoteMicrophoneProblem(MicrophoneProblem.NotFound)) WarnMicrophoneNotFound(core, device);
				return false;
			}

			if (core.isRecording(driver, out bool busy) == FMOD.RESULT.OK && busy)
			{
				if (NoteMicrophoneProblem(MicrophoneProblem.InUseByGame)) WarnMicrophoneInUse(found);
				return false;
			}

			FMOD.RESULT result = RecordOn(core, driver, found.Guid, rate, channels);
			if (result != FMOD.RESULT.OK)
			{
				if (NoteMicrophoneProblem(MicrophoneProblem.DidNotStart)) WarnMicrophoneDidNotStart(found, result);
				return false;
			}

			_micDevice = found;
			_micFollowsDefault = device.IsDefault;
			_micPaused = false;
			_micWaiting = false;
			_micNextLook = UnityEngine.Time.realtimeSinceStartup + LookEverySeconds;
			BeginLiveLine(LiveKind.Microphone);
			return true;
#endif
		}

		/// <summary>
		/// Has the character speak what a microphone the game records through FMOD hears, for a game that records the
		/// player's voice itself, such as for voice chat.
		/// </summary>
		/// <param name="driver">The record driver the game records, the index it passed to FMOD's <c>recordStart</c>.</param>
		/// <param name="sound">The sound the game records into. Its samples must be 16-bit or floating point, in one or two
		/// channels.</param>
		/// <returns>True when the character follows the recording. False when it can't be followed, with the reason in
		/// <see cref="MicrophoneProblem"/> and in the Console.</returns>
		/// <remarks>
		/// <para>
		/// The recording stays the game's. The bridge reads it and never starts, stops or releases it. Call this once the
		/// game has started recording. Any line playing through the bridge ends first.
		/// </para>
		/// <para>
		/// The character's line ends when the game's recording stops, when its microphone is disconnected, or when the game
		/// starts a new recording of that microphone, since the sound followed then gets no more audio. The bridge does not
		/// follow it again by itself. Call FollowMicrophone again with the recording the game makes now. To have the
		/// character stop following while the player isn't talking, as for push-to-talk, call
		/// <see cref="PauseMicrophone"/> and <see cref="ResumeMicrophone"/> and keep the recording going.
		/// </para>
		/// <para>
		/// The game's recording must loop: FMOD then writes over its oldest audio as new audio arrives, as a ring buffer
		/// does. One that does not loop stops when it is full, and the character's line ends with it. Make it at least
		/// three seconds long, as the example does with four. That is a little more than the two seconds FaceCue keeps,
		/// since the bridge never reads the stretch FMOD is about to write over. A shorter one can lose part of the voice
		/// when a frame runs long.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// FMOD.System core = RuntimeManager.CoreSystem;
		/// core.getRecordDriverInfo(0, out _, out int rate, out _, out int channels, out _);
		/// var info = new FMOD.CREATESOUNDEXINFO
		/// {
		///     cbsize = Marshal.SizeOf&lt;FMOD.CREATESOUNDEXINFO&gt;(),
		///     numchannels = channels,
		///     defaultfrequency = rate,
		///     format = FMOD.SOUND_FORMAT.PCM16,
		///     length = (uint)(rate * channels * sizeof(short) * 4),
		/// };
		/// core.createSound(IntPtr.Zero, FMOD.MODE.OPENUSER | FMOD.MODE.LOOP_NORMAL, ref info, out FMOD.Sound recording);
		/// core.recordStart(0, recording, true);
		/// bridge.FollowMicrophone(0, recording);
		/// </code>
		/// </example>
		public bool FollowMicrophone(int driver, FMOD.Sound sound)
		{
			if (!CanStart(null, keyRequired: false)) return false;
			Stop();
			_micProblem = MicrophoneProblem.None;
			FMOD.System core = RuntimeManager.CoreSystem;
			ReadDriver(core, driver, out FmodMicrophoneDevice device, out _, out _, out _);

			FMOD.SOUND_FORMAT format = FMOD.SOUND_FORMAT.NONE;
			int channels = 0;
			float rate = 0f;
			uint length = 0;
			FMOD.RESULT result = FMOD.RESULT.ERR_INVALID_HANDLE;
			if (sound.hasHandle())
			{
				result = sound.getFormat(out _, out format, out channels, out _);
				if (result == FMOD.RESULT.OK) result = sound.getDefaults(out rate, out _);
				if (result == FMOD.RESULT.OK) result = sound.getLength(out length, FMOD.TIMEUNIT.PCM);
			}
			if (result != FMOD.RESULT.OK)
			{
				if (NoteMicrophoneProblem(MicrophoneProblem.DidNotStart))
					WarnFollowRefused(
						"FollowMicrophone was given a sound FMOD can't read, reporting " + FaceCueConsole.Value(result.ToString()) +
						", so there is no recording to follow. Pass the sound the game passed to FMOD's recordStart.");
				return false;
			}

			if ((format != FMOD.SOUND_FORMAT.PCM16 && format != FMOD.SOUND_FORMAT.PCMFLOAT) || channels < 1 || channels > 2
			    || rate <= 0f || length == 0)
			{
				if (NoteMicrophoneProblem(MicrophoneProblem.DidNotStart))
					WarnFollowRefused(
						"FollowMicrophone was given a recording of " + FaceCueConsole.Value(format.ToString()) + " samples in " +
						FaceCueConsole.Value(channels) + " channels, and the bridge reads recordings of 16-bit or floating-point " +
						"samples in one or two channels. Have the game record into a sound of one of those.");
				return false;
			}

			uint position = 0;
			result = core.getRecordPosition(driver, out position);
			bool recording = false;
			if (result == FMOD.RESULT.OK) core.isRecording(driver, out recording);
			if (!recording)
			{
				if (NoteMicrophoneProblem(MicrophoneProblem.DidNotStart))
					WarnFollowRefused(
						"FMOD is not recording on record driver " + FaceCueConsole.Value(driver) + ", reporting " +
						FaceCueConsole.Value(result.ToString()) + ", so there is nothing to follow. Call FollowMicrophone once " +
						"the game has started recording, with the driver and the sound it passed to FMOD's recordStart.");
				return false;
			}

			TakeRecording(core, sound, driver, device.Guid, Mathf.RoundToInt(rate), channels,
				format == FMOD.SOUND_FORMAT.PCM16, length, position);
			_micDevice = device;
			_micFollowsDefault = false;
			_micPaused = false;
			_micWaiting = false;
			BeginLiveLine(LiveKind.GameMicrophone);
			return true;
		}

		/// <summary>
		/// Has the character stop following the microphone while it keeps recording, for push-to-talk while the player is
		/// not talking.
		/// </summary>
		/// <remarks>
		/// The recording stays open, so <see cref="ResumeMicrophone"/> carries on at once. While paused, <see cref="IsPaused"/>
		/// is true and the character holds still. A long pause ends the character's line, as a long pause of an Audio Source
		/// does, and resuming begins a new one. For a microphone started by <see cref="StartMicrophone"/> or followed by
		/// <see cref="FollowMicrophone"/>. It does nothing otherwise.
		/// </remarks>
		public void PauseMicrophone()
		{
			if (_live == LiveKind.Microphone || _live == LiveKind.GameMicrophone) _micPaused = true;
		}

		/// <summary>
		/// Has the character follow the microphone again after <see cref="PauseMicrophone"/>.
		/// </summary>
		/// <remarks>Does nothing when the microphone is not paused.</remarks>
		public void ResumeMicrophone()
		{
			if (_live == LiveKind.Microphone || _live == LiveKind.GameMicrophone) _micPaused = false;
		}

		/// <summary>
		/// Has the character speak a voice playing on an FMOD channel the game plays itself, such as another player's voice
		/// in voice chat.
		/// </summary>
		/// <param name="channel">The channel the voice plays on. It stays the game's: the bridge never stops, pauses or
		/// releases it.</param>
		/// <remarks>
		/// <para>
		/// For a voice that plays as it arrives, with no set end, such as a voice chat plugin plays each remote player on a
		/// looping stream. The character follows it through Live Viseme or Live Amplitude for as long as the channel plays,
		/// holds while it is paused, and stops when the channel stops. Any line playing through the bridge ends first.
		/// Give each remote player's character a bridge of its own.
		/// </para>
		/// <para>
		/// The character follows the voice as it arrives, before the channel's volume and distance, so a quiet or distant
		/// player does not read as a quiet voice.
		/// </para>
		/// </remarks>
		public void Follow(FMOD.Channel channel)
		{
			if (!CanStart(null, keyRequired: false)) return;
			if (!channel.hasHandle() || channel.isPlaying(out bool playing) != FMOD.RESULT.OK || !playing)
			{
				FaceCueConsole.Warning(
					"FMOD Channel Not Playing on Character " + FaceCueConsole.Value(CharacterName) + ".",
					"Follow was given an FMOD channel that isn't playing, so there is no voice to follow. Pass the channel the " +
					"voice plays on, once it has started.",
					this);
				return;
			}

			Stop();
			if (_timeStep <= 0f) ReadTimeStep();
			_liveChannel = channel;
			if (channel.getCurrentSound(out FMOD.Sound sound) == FMOD.RESULT.OK && sound.hasHandle())
			{
				float rate = sound.getDefaults(out float frequency, out _) == FMOD.RESULT.OK ? frequency : 0f;
				if (rate <= 0f) channel.getFrequency(out rate);
				float pitch = channel.getPitch(out float channelPitch) == FMOD.RESULT.OK ? channelPitch : 1f;
				(_tap ??= new FmodVoiceTap()).Prepare(channel, sound, rate, pitch, liveStream: true);
			}
			BeginLiveLine(LiveKind.Channel);
		}


		private void BeginLiveLine(LiveKind kind)
		{
			_live = kind;
			_lineNumber++;
			_voiceSounding = true;
			_paused = false;
			_time = 0f;
			_length = 0f;
			_pitch = 1f;
			_cueId = null;
			_key = null;
			_micLineStart = _micHeard;
			_micHeld = 0;
			_settledFrame = -1;

			IVoiceSource assigned = _speaker.VoiceSource;
			if (assigned == null) _speaker.SetVoiceSource(this);
			else if (!ReferenceEquals(assigned, this)) WarnNotTheVoiceSource(assigned, null);
		}




		private void StopLive(bool stopRecording = true)
		{
			if (_live == LiveKind.Microphone && stopRecording) EndOwnRecording();
			else if (_live == LiveKind.Microphone) ReleaseOwnSound();
			else if (_live == LiveKind.Channel) _tap?.Detach();
			_live = LiveKind.None;
			_micSound = default;
			_micDriver = -1;
			_micDevice = default;
			_micWaiting = false;
			_micPaused = false;
			_startOnResume = false;
			_liveChannel = default;
			_voiceSounding = false;
			_paused = false;
			_time = 0f;
			_settledFrame = -1;
		}



		private void WatchLive()
		{
			if (_live == LiveKind.Channel) return;
			TrackRecording();
			if (_live != LiveKind.Microphone) return;
			float now = UnityEngine.Time.realtimeSinceStartup;
			if (now < _micNextLook) return;
			_micNextLook = now + LookEverySeconds;
			LookAgain();
		}

		private void SettleLive()
		{
			if (_live == LiveKind.Channel)
			{
				SettleChannel();
				return;
			}
			TrackRecording();
			if (!_voiceSounding) return;
			_paused = _micPaused;
			_time = _micRate > 0 ? MicLinePosition / (float)_micRate : 0f;
		}



		private void SettleChannel()
		{
			if (_liveChannel.isPlaying(out bool playing) != FMOD.RESULT.OK || !playing)
			{
				StopLive();
				return;
			}
			_paused = _liveChannel.getPaused(out bool paused) == FMOD.RESULT.OK && paused;
			if (_tap == null) return;
			_tap.FollowLiveStream();
			int heard = _tap.LastReadable + 1;
			int rate = _tap.Rate;
			_time = heard > 0 && rate > 0 ? heard / (float)rate : 0f;
		}


		private long MicLinePosition => _micHeard - _micLineStart - _micHeld;

		private long MicOfferedLength => _micLength - _micLength / UnofferedPart;



		private void TrackRecording()
		{
			if (!_voiceSounding) return;

			uint position = 0;
			FMOD.RESULT result = _micSoundGone ? FMOD.RESULT.ERR_INVALID_HANDLE : _micSystem.getRecordPosition(_micDriver, out position);
			if (result != FMOD.RESULT.OK)
			{
				RecordingGone(result);
				return;
			}
			FMOD.RESULT state = _micSystem.isRecording(_micDriver, out bool recording);
			if (state != FMOD.RESULT.OK)
			{
				RecordingGone(state);
				return;
			}
			if (!recording)
			{
				if (_live == LiveKind.GameMicrophone) RecordingGone(FMOD.RESULT.OK);
				else RecordingStoppedElsewhere();
				return;
			}



			double now = UnityEngine.Time.realtimeSinceStartupAsDouble;
			if (position >= _micLength || ComesBackTooSoon(position, now))
			{
				RecordingTaken();
				return;
			}
			_micLastLookAt = now;

			uint advance = position >= _micLastPosition ? position - _micLastPosition : position + _micLength - _micLastPosition;
			_micLastPosition = position;
			if (advance == 0) return;
			_micHeard += advance;
			if (_micPaused) _micHeld += advance;

			if (_micStep == 0 || advance < _micStep) _micStep = advance;
		}




		private bool ComesBackTooSoon(uint position, double now)
		{
			if (position >= _micLastPosition || _micRate <= 0) return false;
			double covered = (now - _micLastLookAt) * _micRate;
			if (covered >= _micLength) return false;
			double slack = 2.0 * Math.Max(_micStep, MinRecorderStep);
			return _micLastPosition + covered + slack < _micLength;
		}


		private const uint MinRecorderStep = 512;


		private void RecordingTaken()
		{
			FmodMicrophoneDevice device = _micDevice;
			int driver = _micDriver;
			if (_live == LiveKind.GameMicrophone)
			{
				StopLive();
				if (NoteMicrophoneProblem(MicrophoneProblem.NoLongerGivingAudio)) WarnFollowedRecordingReplaced(device, driver);
				return;
			}
			StopLive(stopRecording: false);
			if (NoteMicrophoneProblem(MicrophoneProblem.InUseByGame)) WarnRecordingTakenByGame(device);
		}



		private void RecordingStoppedElsewhere()
		{
			FmodMicrophoneDevice device = _micDevice;
			StopLive(stopRecording: false);
			if (NoteMicrophoneProblem(MicrophoneProblem.NoLongerGivingAudio)) WarnOwnRecordingStopped(device);
		}


		private void RecordingGone(FMOD.RESULT result)
		{
			if (_live == LiveKind.GameMicrophone)
			{
				FmodMicrophoneDevice device = _micDevice;
				int driver = _micDriver;
				StopLive();
				if (NoteMicrophoneProblem(MicrophoneProblem.NoLongerGivingAudio)) WarnNoLongerGivingAudio(device, driver, result);
				return;
			}
			LoseRecording();
			if (NoteMicrophoneProblem(MicrophoneProblem.Lost)) WarnMicrophoneLost();
		}


		private void LoseRecording()
		{
			EndOwnRecording();
			_micWaiting = true;
			_voiceSounding = false;
			_paused = false;
			_time = 0f;
			_settledFrame = -1;
			_micNextLook = UnityEngine.Time.realtimeSinceStartup + LookEverySeconds;
		}


		private void LookAgain()
		{
			FMOD.System core = _micSystem;
			if (_micWaiting)
			{
				int back = _micFollowsDefault ? FindSystemDefault(core, out _) : FindConnected(core, _micDevice);
				if (back >= 0) RecordAgainOn(back);
				return;
			}

			int driver = RecordingDriver();
			if (driver < 0)
			{
				RecordingGone(FMOD.RESULT.ERR_RECORD_DISCONNECTED);
				return;
			}
			_micDriver = driver;


			if (!_micFollowsDefault) return;
			int now = FindSystemDefault(core, out Guid guid);
			if (now >= 0 && (guid != Guid.Empty ? guid != _micGuid : now != _micDriver)) RecordAgainOn(now);
		}




		private void RecordAgainOn(int driver)
		{
			FMOD.System core = _micSystem;
			if (core.getRecordDriverInfo(driver, out Guid guid, out int rate, out _, out int channels,
				    out FMOD.DRIVER_STATE state) != FMOD.RESULT.OK
			    || (state & FMOD.DRIVER_STATE.CONNECTED) == 0) return;

			bool sameDevice = _micSound.hasHandle() && (guid != Guid.Empty ? guid == _micGuid : driver == _micDriver);
			FmodMicrophoneDevice device = _micDevice;
			if (!(guid != Guid.Empty ? guid == device.Guid : driver == _micDriver))
				ReadDriver(core, driver, out device, out _, out _, out _);

			if (!sameDevice && core.isRecording(driver, out bool busy) == FMOD.RESULT.OK && busy)
			{

				if (_micWaiting && NoteMicrophoneProblem(MicrophoneProblem.InUseByGame)) WarnMicrophoneInUse(device);
				return;
			}

			FMOD.Sound previous = _micSound;
			int previousDriver = _micDriver;
			Guid previousGuid = _micGuid;

			if (sameDevice) EndOwnRecording();

			FMOD.RESULT result = RecordOn(core, driver, guid, rate, channels);
			if (result != FMOD.RESULT.OK)
			{
				if (sameDevice || _micWaiting) LoseRecording();
				if (NoteMicrophoneProblem(MicrophoneProblem.DidNotStart)) WarnMicrophoneDidNotStart(device, result);
				return;
			}
			if (!sameDevice) StopRecording(previous, previousDriver, previousGuid);

			_micDevice = device;
			_micWaiting = false;
			_micProblem = MicrophoneProblem.None;
			BeginLiveLine(LiveKind.Microphone);
		}



		private FMOD.RESULT RecordOn(FMOD.System core, int driver, Guid guid, int rate, int channels)
		{
			if (rate <= 0 && (core.getSoftwareFormat(out rate, out _, out _) != FMOD.RESULT.OK || rate <= 0))
				return FMOD.RESULT.ERR_FORMAT;
			if (channels <= 0) channels = 1;

			uint frames = (uint)(rate * RecordSeconds);
			var info = new FMOD.CREATESOUNDEXINFO
			{
				cbsize = Marshal.SizeOf<FMOD.CREATESOUNDEXINFO>(),
				length = frames * (uint)(channels * sizeof(float)),
				numchannels = channels,
				defaultfrequency = rate,
				format = FMOD.SOUND_FORMAT.PCMFLOAT,
			};
			FMOD.RESULT made = core.createSound(IntPtr.Zero, FMOD.MODE.OPENUSER | FMOD.MODE.LOOP_NORMAL, ref info,
				out FMOD.Sound sound);
			if (made != FMOD.RESULT.OK) return made;

			FMOD.RESULT started = core.recordStart(driver, sound, true);
			if (started != FMOD.RESULT.OK)
			{
				sound.release();
				return started;
			}

			core.getRecordPosition(driver, out uint position);
			TakeRecording(core, sound, driver, guid, rate, channels, false, frames, position);
			return FMOD.RESULT.OK;
		}

		private void TakeRecording(FMOD.System core, FMOD.Sound sound, int driver, Guid guid, int rate, int channels,
			bool shortSamples, uint length, uint position)
		{
			_micSystem = core;
			_micSound = sound;
			_micDriver = driver;
			_micGuid = guid;
			_micRate = rate;
			_micChannels = channels;
			_micShortSamples = shortSamples;
			_micBytesPerSample = shortSamples ? sizeof(short) : sizeof(float);
			_micLength = length;
			_micSoundGone = false;
			_micStep = 0;
			_micLastLookAt = UnityEngine.Time.realtimeSinceStartupAsDouble;
			_micLastPosition = position < length ? position : 0;
			_micHeard = _micLastPosition;
		}

		private void EndOwnRecording()
		{
			StopRecording(_micSound, _micDriver, _micGuid);
			_micSound = default;
		}

		private void ReleaseOwnSound()
		{
			if (_micSound.hasHandle()) _micSound.release();
			_micSound = default;
		}



		private void StopRecording(FMOD.Sound sound, int driver, Guid guid)
		{
			if (!sound.hasHandle()) return;
			int at = driver >= 0 && DriverIs(_micSystem, driver, guid) ? driver : FindByGuid(_micSystem, guid);
			if (at >= 0) _micSystem.recordStop(at);
			sound.release();
		}


		private int RecordingDriver() =>
			DriverIs(_micSystem, _micDriver, _micGuid) ? _micDriver : FindByGuid(_micSystem, _micGuid);


		private static bool DriverIs(FMOD.System core, int driver, Guid guid) =>
			guid == Guid.Empty
			|| (core.getRecordDriverInfo(driver, out Guid now, out _, out _, out _, out _) == FMOD.RESULT.OK && now == guid);

		private static int FindByGuid(FMOD.System core, Guid guid)
		{
			if (guid == Guid.Empty || core.getRecordNumDrivers(out int count, out _) != FMOD.RESULT.OK) return -1;
			for (int i = 0; i < count; i++)
				if (core.getRecordDriverInfo(i, out Guid id, out _, out _, out _, out _) == FMOD.RESULT.OK && id == guid) return i;
			return -1;
		}



		private static int FindConnected(FMOD.System core, FmodMicrophoneDevice device)
		{
			if (core.getRecordNumDrivers(out int count, out _) != FMOD.RESULT.OK) return -1;
			for (int i = 0; i < count; i++)
			{
				if (device.Guid != Guid.Empty)
				{
					if (core.getRecordDriverInfo(i, out Guid id, out _, out _, out _, out FMOD.DRIVER_STATE state) == FMOD.RESULT.OK
					    && (state & FMOD.DRIVER_STATE.CONNECTED) != 0 && id == device.Guid) return i;
				}
				else if (core.getRecordDriverInfo(i, out string name, NameLength, out _, out _, out _, out _,
					         out FMOD.DRIVER_STATE named) == FMOD.RESULT.OK
				         && (named & FMOD.DRIVER_STATE.CONNECTED) != 0 && string.Equals(name, device.Name, StringComparison.Ordinal))
					return i;
			}
			return -1;
		}



		private static int FindSystemDefault(FMOD.System core, out Guid guid)
		{
			guid = Guid.Empty;
			if (core.getRecordNumDrivers(out int count, out _) != FMOD.RESULT.OK) return -1;
			int first = -1;
			Guid firstGuid = Guid.Empty;
			for (int i = 0; i < count; i++)
			{
				if (core.getRecordDriverInfo(i, out Guid id, out _, out _, out _, out FMOD.DRIVER_STATE state) != FMOD.RESULT.OK
				    || (state & FMOD.DRIVER_STATE.CONNECTED) == 0 || IsSystemAudio(core, i, id)) continue;
				if ((state & FMOD.DRIVER_STATE.DEFAULT) != 0)
				{
					guid = id;
					return i;
				}
				if (first >= 0) continue;
				first = i;
				firstGuid = id;
			}
			guid = firstGuid;
			return first;
		}



		private static bool IsSystemAudio(FMOD.System core, int driver, Guid guid)
		{
			if (guid == Guid.Empty) return false;
			if (s_systemAudio.TryGetValue(guid, out bool systemAudio)) return systemAudio;
			return ReadDriver(core, driver, out FmodMicrophoneDevice device, out _, out _, out _) && device.IsSystemAudio;
		}



		private static int FindDriver(FMOD.System core, FmodMicrophoneDevice device)
		{
			if (core.getRecordNumDrivers(out int count, out _) != FMOD.RESULT.OK) return -1;
			int byName = -1;
			int firstInput = -1;
			for (int i = 0; i < count; i++)
			{
				if (!ReadDriver(core, i, out FmodMicrophoneDevice candidate, out _, out _, out bool connected) || !connected)
					continue;
				if (device.IsDefault)
				{
					if (candidate.IsSystemAudio) continue;
					if (candidate.IsSystemDefault) return i;
					if (firstInput < 0) firstInput = i;
				}
				else
				{
					if (device.Guid != Guid.Empty && candidate.Guid == device.Guid) return i;
					if (byName < 0 && !string.IsNullOrEmpty(device.Name)
					    && string.Equals(candidate.Name, device.Name, StringComparison.Ordinal)) byName = i;
				}
			}
			return device.IsDefault ? firstInput : byName;
		}


		private static bool ReadDriver(FMOD.System core, int driver, out FmodMicrophoneDevice device, out int rate,
			out int channels, out bool connected)
		{
			FMOD.RESULT result = core.getRecordDriverInfo(driver, out string name, NameLength, out Guid guid, out rate, out _,
				out channels, out FMOD.DRIVER_STATE state);
			if (result != FMOD.RESULT.OK)
			{
				device = default;
				connected = false;
				return false;
			}
			bool systemAudio = FmodMicrophoneDevice.IsSystemAudioName(name);
			if (guid != Guid.Empty) s_systemAudio[guid] = systemAudio;
			device = new FmodMicrophoneDevice(name, guid, (state & FMOD.DRIVER_STATE.DEFAULT) != 0, systemAudio);
			connected = (state & FMOD.DRIVER_STATE.CONNECTED) != 0;
			return true;
		}



		private VoiceSamplesState LiveSamplesState
		{
			get
			{
				Settle();
				if (!_voiceSounding) return VoiceSamplesState.Unavailable;
				if (_live != LiveKind.Channel)
					return MicLinePosition > 0 ? VoiceSamplesState.Ready : VoiceSamplesState.Preparing;
				if (_tap == null || !_tap.Listening) return VoiceSamplesState.Unavailable;

				_tap.ListenNow();
				return _tap.LastReadable >= 0 ? VoiceSamplesState.Ready : VoiceSamplesState.Preparing;
			}
		}

		private int LiveSampleRate => _live == LiveKind.Channel ? (_tap != null ? _tap.Rate : 0) : _micRate;

		private int LiveChannels => _live == LiveKind.Channel ? (_tap != null ? _tap.Channels : 0) : _micChannels;

		private float LiveStepSeconds =>
			_live == LiveKind.Channel ? _timeStep : _micStep > 0 && _micRate > 0 ? _micStep / (float)_micRate : 0f;

		private int LiveFirstReadable
		{
			get
			{
				Settle();
				if (_live == LiveKind.Channel) return _tap != null ? Math.Max(0, _tap.FirstReadable) : 0;
				long first = MicLinePosition - MicOfferedLength;
				return first <= 0 ? 0 : first >= int.MaxValue ? int.MaxValue : (int)first;
			}
		}

		private int LiveLastReadable
		{
			get
			{
				Settle();
				if (!_voiceSounding) return -1;
				if (_live == LiveKind.Channel)
				{
					if (_tap == null) return -1;
					_tap.ListenNow();
					return _tap.LastReadable;
				}
				long last = MicLinePosition - 1;
				return last >= int.MaxValue ? int.MaxValue : (int)last;
			}
		}

		private bool ReadLive(float[] destination, int startSample)
		{
			Settle();
			if (!_voiceSounding || destination == null) return false;
			if (_live != LiveKind.Channel) return ReadRecording(destination, startSample);
			if (_tap == null) return false;
			_tap.ListenNow();
			return _tap.Read(destination, startSample);
		}



		private bool ReadRecording(float[] destination, int startSample)
		{
			int channels = _micChannels;
			int frames = channels > 0 ? destination.Length / channels : 0;
			if (frames <= 0 || startSample < LiveFirstReadable || startSample + (long)frames - 1 > LiveLastReadable) return false;

			long at = startSample + _micLineStart + _micHeld;
			uint slot = (uint)(at % _micLength);
			int firstPart = (int)Math.Min((long)frames, _micLength - slot);
			if (!CopyRecording(slot, firstPart, destination, 0)) return false;
			if (firstPart < frames && !CopyRecording(0, frames - firstPart, destination, firstPart * channels)) return false;
			int filled = frames * channels;
			if (filled < destination.Length) Array.Clear(destination, filled, destination.Length - filled);


			if (_micSystem.getRecordPosition(_micDriver, out uint position) != FMOD.RESULT.OK || position >= _micLength) return true;
			uint advance = position >= _micLastPosition ? position - _micLastPosition : position + _micLength - _micLastPosition;
			return at >= _micHeard + advance - _micLength;
		}

		private bool CopyRecording(uint fromFrame, int frames, float[] destination, int index)
		{
			int channels = _micChannels;
			uint bytesPerFrame = (uint)(_micBytesPerSample * channels);
			FMOD.RESULT locked = _micSound.@lock(fromFrame * bytesPerFrame, (uint)frames * bytesPerFrame, out IntPtr first,
				out IntPtr second, out uint firstLength, out uint secondLength);
			if (locked != FMOD.RESULT.OK)
			{

				if (locked == FMOD.RESULT.ERR_INVALID_HANDLE) _micSoundGone = true;
				return false;
			}

			int samples = frames * channels;
			int fromFirst = Math.Min(samples, (int)(firstLength / (uint)_micBytesPerSample));
			CopySamples(first, fromFirst, destination, index);
			int fromSecond = second != IntPtr.Zero ? Math.Min(samples - fromFirst, (int)(secondLength / (uint)_micBytesPerSample)) : 0;
			CopySamples(second, fromSecond, destination, index + fromFirst);
			_micSound.unlock(first, second, firstLength, secondLength);
			return fromFirst + fromSecond == samples;
		}

		private void CopySamples(IntPtr source, int count, float[] destination, int index)
		{
			if (count <= 0) return;
			if (!_micShortSamples)
			{
				Marshal.Copy(source, destination, index, count);
				return;
			}
			if (_micShorts == null || _micShorts.Length < count) _micShorts = new short[count];
			Marshal.Copy(source, _micShorts, 0, count);
			for (int i = 0; i < count; i++) destination[index + i] = _micShorts[i] / 32768f;
		}



		private bool NoteMicrophoneProblem(MicrophoneProblem problem)
		{
			_micProblem = problem;
			int flag = 1 << (int)problem;
			if ((_micProblemsSaid & flag) != 0) return false;
			_micProblemsSaid |= flag;
			return true;
		}

		private static string MicrophoneName(FmodMicrophoneDevice device) =>
			device.IsDefault ? "the system's default input" : FaceCueConsole.Value(device.Name);

		private void WarnMicrophoneNotFound(FMOD.System core, FmodMicrophoneDevice device)
		{
			var connected = new List<FmodMicrophoneDevice>();
			GetMicrophones(core, connected, includeSystemAudio: !device.IsDefault);
			string listed = string.Empty;
			for (int i = 0; i < connected.Count; i++)
				listed += (i == 0 ? string.Empty : i == connected.Count - 1 ? " and " : ", ") + FaceCueConsole.Value(connected[i].Name);

			string asked = device.IsDefault
				? "StartMicrophone was asked for the system's default input, and FMOD finds none to record"
				: "StartMicrophone was given the microphone " + FaceCueConsole.Value(device.Name) + ", and no connected input " +
				  "FMOD can record matches it";
			FaceCueConsole.Warning(
				"FMOD Microphone Not Found on Character " + FaceCueConsole.Value(CharacterName) + ".",
				asked + ", so the character has no microphone to follow. " +
				(connected.Count == 0
					? "No microphone is connected. Connect one, or check the system's sound input settings."
					: "The connected ones are " + listed + ". Pass one of the devices GetMicrophones lists, or " +
					  "FmodMicrophoneDevice.Default for the system's default input."),
				this);
		}

		private void WarnMicrophoneLost()
		{
			string device = FaceCueConsole.Value(_micDevice.Name);
			FaceCueConsole.Warning(
				"FMOD Microphone Lost on Character " + FaceCueConsole.Value(CharacterName) + ".",
				_micFollowsDefault
					? "The system's default input " + device + " was disconnected, so the character's microphone line has " +
					  "ended. The bridge records the system's default input again by itself as soon as there is one."
					: "The microphone " + device + " was disconnected, so the character's microphone line has ended. The bridge " +
					  "is waiting for it to come back, and records it again by itself as soon as it is connected. It never " +
					  "moves to another microphone by itself, so to use another one, call StartMicrophone with it.",
				this);
		}

		private void WarnMicrophoneInUse(FmodMicrophoneDevice device)
		{
			FaceCueConsole.Warning(
				"FMOD Microphone In Use by the Game on Character " + FaceCueConsole.Value(CharacterName) + ".",
				"The game already records " + MicrophoneName(device) + " through FMOD, so the bridge left it alone. FMOD runs " +
				"one recording of a microphone at a time, and starting the bridge's own would have stopped the game's. Hand " +
				"the game's recording to the bridge with FollowMicrophone instead.",
				this);
		}

		private void WarnMicrophoneDidNotStart(FmodMicrophoneDevice device, FMOD.RESULT result)
		{
			FaceCueConsole.Warning(
				"FMOD Microphone Did Not Start on Character " + FaceCueConsole.Value(CharacterName) + ".",
				"FMOD could not start recording " + MicrophoneName(device) + " and reported " +
				FaceCueConsole.Value(result.ToString()) + ", so the character has no microphone to follow. Check that the " +
				"microphone works in the system's sound settings, and that no other app keeps it to itself." +
				(Application.platform == RuntimePlatform.Android
					? " On Android, check too that the app has the microphone permission."
					: string.Empty),
				this);
		}

		private void WarnFollowRefused(string explanation)
		{
			FaceCueConsole.Warning(
				"FMOD Microphone Did Not Start on Character " + FaceCueConsole.Value(CharacterName) + ".",
				explanation,
				this);
		}

		private void WarnNoLongerGivingAudio(FmodMicrophoneDevice device, int driver, FMOD.RESULT result)
		{
			string recorded = string.IsNullOrEmpty(device.Name)
				? "record driver " + FaceCueConsole.Value(driver)
				: FaceCueConsole.Value(device.Name);
			FaceCueConsole.Warning(
				"FMOD Microphone No Longer Giving Audio on Character " + FaceCueConsole.Value(CharacterName) + ".",
				(result == FMOD.RESULT.OK
					? "The game's recording of " + recorded + " stopped"
					: "The game's recording of " + recorded + " was disconnected or stopped, FMOD reporting " +
					  FaceCueConsole.Value(result.ToString())) +
				", so the character's microphone line has ended. Once the game records again, call FollowMicrophone again " +
				"with its recording. To have the character stop following while the player isn't talking, as for push-to-talk, " +
				"call PauseMicrophone and ResumeMicrophone and keep the recording going.",
				this);
		}

		private void WarnFollowedRecordingReplaced(FmodMicrophoneDevice device, int driver)
		{
			string recorded = string.IsNullOrEmpty(device.Name)
				? "record driver " + FaceCueConsole.Value(driver)
				: FaceCueConsole.Value(device.Name);
			FaceCueConsole.Warning(
				"FMOD Microphone No Longer Giving Audio on Character " + FaceCueConsole.Value(CharacterName) + ".",
				"The game started a new recording of " + recorded + ", so the recording the bridge was following gets no more " +
				"audio, and the character's microphone line has ended. Call FollowMicrophone again with the new recording.",
				this);
		}

		private void WarnRecordingTakenByGame(FmodMicrophoneDevice device)
		{
			FaceCueConsole.Warning(
				"FMOD Microphone In Use by the Game on Character " + FaceCueConsole.Value(CharacterName) + ".",
				"The game started recording " + MicrophoneName(device) + " through FMOD, which stopped the bridge's own " +
				"recording of it, so the character's microphone line has ended. The bridge leaves the game's recording alone. " +
				"Hand it to the bridge with FollowMicrophone to have the character follow it.",
				this);
		}

		private void WarnOwnRecordingStopped(FmodMicrophoneDevice device)
		{
			FaceCueConsole.Warning(
				"FMOD Microphone No Longer Giving Audio on Character " + FaceCueConsole.Value(CharacterName) + ".",
				"The bridge's recording of " + MicrophoneName(device) + " was stopped outside the bridge, so the character's " +
				"microphone line has ended, and the bridge does not start it again by itself. To end the microphone from " +
				"your own code, call Stop on the bridge. To record again, call StartMicrophone.",
				this);
		}
#endif
	}
}
