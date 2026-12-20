// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	/// <summary>
	/// The heart of a FaceCue character, and where your game talks to it: what it looks at,
	/// whether someone is speaking to it, how strained it is and how bright its surroundings are,
	/// and lines played without audio. It also holds what every part of the face shares, the
	/// character root and the head bone.
	/// </summary>
	/// <remarks>
	/// Every FaceCue character has one, with a <see cref="SpeakerContext"/> and a
	/// <see cref="ListenerContext"/> beside it. The drivers are each optional: add the ones the
	/// character needs, and reach each through its property here, <see cref="Eyes"/> for example,
	/// which is null when the character has none.
	/// <para>
	/// The brain is the character's <see cref="FaceCueCharacter"/>, so pass it wherever a call
	/// names another character.
	/// </para>
	/// </remarks>
	[DefaultExecutionOrder(-150)]
	[HelpURL("https://facecue.net/help/brain")]
	public partial class FaceCueBrain : FaceCueCharacter
	{
		[SerializeField] private SpeakerContext _speakerContext;
		[SerializeField] private ListenerContext _listenerContext;

		[Tooltip("The character this NPC drives. FaceCue searches it for the face and body meshes it " +
		         "animates.\n\n" +
		         "Leave it empty to use the object this component sits on. Set it when the meshes live " +
		         "on a child or a separate object.")]
		[SerializeField] private GameObject _characterRoot;

		[Tooltip("Optional. The transform whose up axis counts as this character's vertical.\n\n" +
		         "Leave it empty and the character's own up is used. Set it when the character's " +
		         "vertical should come from somewhere steadier than the body, such as a moving " +
		         "platform or a rig whose root tips.")]
		[SerializeField] private Transform _characterUpReference;

		[Tooltip("The character's head bone. Head movement from speech and the gaze tracking chain are " +
		         "applied here.\n\n" +
		         "Auto Setup can find it from the rig, or you can assign it by hand.")]
		[SerializeField] private Transform _headBone;






		[HideInInspector]
		[SerializeField] private string _oneClickCharacterId;



		[HideInInspector]
		[SerializeField] private string _keptJawMappingAvatar;



		[HideInInspector]
		[SerializeField] private string _keptNonHumanoidModel;

		/// <summary>The character's Speaker Context, which every FaceCue character has. Safe to read in
		/// the editor as well as while the game runs.</summary>
		public override SpeakerContext Speaker
		{
			get
			{


				if (_speakerContext == null && _siblingsHeld) WaitForSolve();
				return _speakerContext != null || _siblingsHeld ? _speakerContext : LookUp<SpeakerContext>();
			}
		}

		/// <summary>The character's Listener Context, which every FaceCue character has. Safe to read in
		/// the editor as well as while the game runs.</summary>
		public override ListenerContext Listener => _listenerContext != null || _siblingsHeld ? _listenerContext : LookUp<ListenerContext>();

		[EmboiteVolteCinques(kMainspringFuseeGuilloche)] private const string _isohyetIsochronismMeson = "This may not be resold or redistributed on its own, in any form.";
		[MainThreadOnly]
		private T LookUp<T>() where T : Component
		{
			FaceCueMainThread.Require();
			return GetComponent<T>();
		}

		/// <summary>
		/// Root GameObject the drivers walk for SkinnedMeshRenderer discovery.
		/// Falls back to this GameObject when the inspector field is unassigned.
		/// </summary>
		public GameObject CharacterRoot => _siblingsHeld ? _characterRootHeld : ResolveCharacterRootNow();

		[MainThreadOnly]
		private GameObject ResolveCharacterRootNow()
		{
			FaceCueMainThread.Require();
			return _characterRoot != null ? _characterRoot : gameObject;
		}

		[System.NonSerialized] private Transform _characterFrameCached;
		[System.NonSerialized] private bool _characterFrameResolved;

		/// <summary>
		/// The transform whose axes define which way this character faces and which way is up.
		/// Every driver resolves its character forward, up and right through this, so the whole
		/// system agrees on one answer.
		/// </summary>
		/// <remarks>
		/// <para>Three rungs, in order:</para>
		/// <list type="number">
		/// <item><description>The assigned <see cref="CharacterRoot"/>, when an author has set one.
		/// A wired root is a deliberate statement about the character and outranks anything
		/// derived.</description></item>
		/// <item><description>The rig's humanoid Animator. Unity's authored character forward, and
		/// it is the rung that survives root motion, which moves the root out from under a frame
		/// read off it. Found under the root, then across the whole NPC, since a rig split from the
		/// FaceCue object puts the Animator on a sibling.</description></item>
		/// <item><description>This brain's own transform.</description></item>
		/// </list>
		/// <para>This answers a different question from <see cref="CharacterRoot"/>, which is where
		/// the drivers walk to find meshes. The two agree whenever a root is wired and diverge only
		/// on the Animator rung, where "which object holds the meshes" and "which way is forward"
		/// genuinely have different answers.</para>
		/// <para>A rig whose wired root is turned relative to the character, which imported rigs
		/// often are, resolves its facing from that root and reads turned. That is the wired root
		/// being wrong rather than this ladder: fix the root, or leave it unassigned and let the
		/// Animator rung answer.</para>
		/// </remarks>
		public Transform CharacterFrame
		{
			get
			{
				CatchUpIfSetAside();
				return _siblingsHeld ? _characterFrameHeld : ResolveCharacterFrame();
			}
		}

		[MainThreadOnly]
		private Transform ResolveCharacterFrame()
		{
			FaceCueMainThread.Require();
			if (_characterFrameResolved && _characterFrameCached != null) return _characterFrameCached;

			_characterFrameCached = _characterRoot != null
				? _characterRoot.transform
				: (ResolveHumanoidAnimator() is Animator a ? a.transform : transform);
			_characterFrameResolved = true;
			return _characterFrameCached;
		}

		/// <summary>
		/// Which way is up for this character, in world space. Every driver's up resolves through
		/// here, so a character has one answer rather than one per component.
		/// </summary>
		/// <remarks>
		/// The assigned reference when there is one, otherwise the <see cref="CharacterFrame"/>'s
		/// own up. The separate reference exists because up and forward do not have to come from
		/// the same transform: a character carried by a moving platform, or one whose root tips,
		/// may want its vertical from a stable proxy while its facing still follows the body.
		/// </remarks>
		public Vector3 CharacterUp
		{
			get
			{
				WaitForSolve();

				FaceCueResolver resolver = Resolver;

				if (_siblingsHeld && _characterUpBoneHeld >= 0 && resolver.WorkingRig.IsOpen)
					return resolver.WorkingRig.ReadWorldRotation(_characterUpBoneHeld) * Vector3.up;

				return ReadCharacterUpLive(resolver);
			}
		}


		[MainThreadOnly]
		private Vector3 ReadCharacterUpLive(FaceCueResolver resolver)
		{
			FaceCueMainThread.Require();
			Transform reference = _characterUpReference != null ? _characterUpReference : CharacterFrame;
			return resolver != null && resolver.WorkingRig.IsOpen
				? resolver.ReadBoneWorldRotation(reference) * Vector3.up
				: reference.up;
		}


		internal void InvalidateCharacterFrame()
		{
			_characterFrameCached = null;
			_characterFrameResolved = false;
		}

		private Animator ResolveHumanoidAnimator() => FindHumanoidAnimator(CharacterRoot);






		[EmboiteVolteCinques(skeinBowspritPunty)] private const string kMainspringFuseeGuilloche = "No attempt may be made to derive the source of the compiled parts.";
		internal Animator FindHumanoidAnimator(GameObject root)
		{
			Transform start = root != null ? root.transform : transform;

			Animator found = FirstHumanoidUnder(start);
			if (found != null) return found;

			for (Transform up = start.parent; up != null; up = up.parent)
			{
				Animator above = up.GetComponent<Animator>();
				if (IsHumanoidAnimator(above) && MapsOwnHead(above)) return above;
			}


			return transform.IsChildOf(start) ? null : FirstHumanoidUnder(transform);
		}


		private static Animator FirstHumanoidUnder(Transform under)
		{
			under.GetComponentsInChildren(true, s_animatorScratch);
			Animator found = null;
			for (int i = 0; i < s_animatorScratch.Count && found == null; i++)
				if (IsHumanoidAnimator(s_animatorScratch[i])) found = s_animatorScratch[i];
			s_animatorScratch.Clear();
			return found;
		}


		private bool MapsOwnHead(Animator animator)
		{
			if (_headBone == null) return false;
			Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
			return head != null && (head == _headBone || _headBone.IsChildOf(head));
		}

		private static readonly List<Animator> s_animatorScratch = new List<Animator>();

		private static bool IsHumanoidAnimator(Animator a)
			=> a != null && a.avatar != null && a.avatar.isHuman;

		/// <summary>
		/// Head bone consumed by Prosody (pitch + yaw writes) and Eyes (tracking
		/// chain anchor). Returns null when unassigned, consumers should null-guard.
		/// </summary>
		public Transform HeadBone => _headBone;








		internal string OneClickCharacterId => _oneClickCharacterId;





		internal string KeptJawMappingAvatar
		{
			get => _keptJawMappingAvatar;
			set => _keptJawMappingAvatar = value;
		}






		internal string KeptNonHumanoidModel
		{
			get => _keptNonHumanoidModel;
			set => _keptNonHumanoidModel = value;
		}








		[SerializeField] private StateAxisResolver _stateAxes = new StateAxisResolver();





		[EmboiteVolteCinques(nameof(kYarnoverLoxodromeFuttock))] private const string skeinBowspritPunty = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("BASIDIUM_LUNULA")] private sealed class EmboiteVolteCinques : System.Attribute { public EmboiteVolteCinques(string text) { _ = text; } }

		internal StateAxisResolver StateAxes
		{
			get
			{
				WaitForSolve();


				_stateAxes.Bind(this);
				return _stateAxes;
			}
		}





		private SpeechDriver _speechDriver;
		private EmotionDriver _emotionDriver;
		private EyesDriver _eyesDriver;
		private ProsodyDriver _prosodyDriver;
		private BreathDriver _breathDriver;

		/// <summary>The character's Speech driver, or null when it has none.</summary>
		public SpeechDriver Speech
		{
			get
			{
				if (_speechDriver == null && _siblingsHeld) WaitForSolve();
				if (_speechDriver == null && !_siblingsHeld) _speechDriver = LookUp<SpeechDriver>();
				return _speechDriver;
			}
		}










		/// <summary>
		/// Plays a baked cue file on this character with no audio, at the pace the
		/// cues were baked. The face evaluates them exactly as it would a playing
		/// clip, and the mouth hands back by itself when the last cue ends.
		/// </summary>
		/// <param name="cueFile">The phoneme cue file the baker wrote for the line.</param>
		/// <param name="emotionFile">The line's emotion cue file, or null to play the mouth alone.</param>
		/// <param name="interruption">What happens to a line this call cuts short, for this call only. Null leaves it to
		/// the character's Interruption setting and any choice made through <see cref="SpeechDriver.SetNextInterruption"/>.</param>
		/// <returns>The utterance's lifetime handle, or null when the file could not be read for this character.</returns>
		/// <remarks>
		/// Ownership follows last-wins, the same as a line played through the Audio
		/// Source: playing over an active line displaces it, and releasing the handle
		/// early hands the mouth back with the same settle a finished line gets.
		/// </remarks>
		/// <example>
		/// <code>
		/// // a skip: the new line takes over from whatever is being said, as a clean break
		/// brain.PlayPhonemes(nextLineCues, interruption: InterruptedLineMode.Clear);
		/// </code>
		/// </example>
		/// <seealso cref="SpeakerContext.PlayPhonemes"/>
		public IDriveHandle PlayPhonemes(TextAsset cueFile, TextAsset emotionFile = null,
			InterruptedLineMode? interruption = null)

		{
			return PlayPhonemesAtSpeed(cueFile, 1f, emotionFile, interruption);
		}

		/// <summary>
		/// Plays a baked cue file on this character with no audio, faster or slower
		/// than it was baked.
		/// </summary>
		/// <param name="cueFile">The phoneme cue file the baker wrote for the line.</param>
		/// <param name="speed">A multiple of the baked pace: 1 as baked, 2 twice as fast, 0.5 half.</param>
		/// <param name="emotionFile">The line's emotion cue file, or null to play the mouth alone.</param>
		/// <param name="interruption">What happens to a line this call cuts short, for this call only. Null leaves it to
		/// the character's Interruption setting and any choice made through <see cref="SpeechDriver.SetNextInterruption"/>.</param>
		/// <returns>The utterance's lifetime handle, or null when the file could not be read for this character.</returns>
		public IDriveHandle PlayPhonemesAtSpeed(TextAsset cueFile, float speed, TextAsset emotionFile = null,
			InterruptedLineMode? interruption = null)
		{
			PhonemeCueData cues = LoadPhonemeCues(cueFile);
			if (cues == null) return null;

			EmotionCueData emotions = emotionFile != null ? EmotionCueData.Load(emotionFile.text) : null;
			return Speaker.PlayPhonemes(cues, emotions, null, speed, interruption);
		}

		/// <summary>
		/// Plays a baked cue file on this character with no audio, fitted to a
		/// duration: the cues are sped up or slowed down so the last one ends after
		/// <paramref name="seconds"/>. For a mouth that has to keep time with
		/// something else, a text reveal or a bar of music.
		/// </summary>
		/// <param name="cueFile">The phoneme cue file the baker wrote for the line.</param>
		/// <param name="seconds">How long the line should take, in seconds.</param>
		/// <param name="emotionFile">The line's emotion cue file, or null to play the mouth alone.</param>
		/// <param name="interruption">What happens to a line this call cuts short, for this call only. Null leaves it to
		/// the character's Interruption setting and any choice made through <see cref="SpeechDriver.SetNextInterruption"/>.</param>
		/// <returns>The utterance's lifetime handle, or null when the file could not be read for this character.</returns>
		public IDriveHandle PlayPhonemesOver(TextAsset cueFile, float seconds, TextAsset emotionFile = null,
			InterruptedLineMode? interruption = null)
		{
			PhonemeCueData cues = LoadPhonemeCues(cueFile);
			if (cues == null) return null;

			var list = cues.Cues;
			float baked = list != null && list.Length > 0 ? list[list.Length - 1].End : 0f;
			float speed = baked > 0f && seconds > 0f ? baked / seconds : 1f;

			EmotionCueData emotions = emotionFile != null ? EmotionCueData.Load(emotionFile.text) : null;
			return Speaker.PlayPhonemes(cues, emotions, null, speed, interruption);
		}

		/// <summary>
		/// Reads a baked cue file for this character, ready to play. For when you want the cues
		/// themselves, to look at them or to play them through
		/// <see cref="SpeakerContext.PlayPhonemes"/> your own way.
		/// </summary>
		/// <param name="cueFile">The phoneme cue file the baker wrote for the line.</param>
		/// <returns>The cues, or null when there is no file, or the character has no Speech driver
		/// or no Viseme Map. Each of those is also reported in the Console.</returns>
		/// <remarks>
		/// A character whose face is still being built, such as a UMA character whose race is still loading, still has
		/// its cues read. A line played with them starts at once on a still face, and the face joins the line once it is
		/// built, at the point the line has reached.
		/// </remarks>
		public PhonemeCueData LoadPhonemeCues(TextAsset cueFile)
		{


			if (cueFile == null)
			{
				FaceCueConsole.Error(
					"No Cue File Given on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"Playing or loading a line's cues needs the phoneme cue file the baker wrote for it, and none was " +
					"given, so nothing plays. Pass the line's cue file.",
					this);
				return null;
			}

			SpeechDriver speech = Speech;
			if (speech == null)
			{
				FaceCueConsole.Error(
					"Speech Driver Missing on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"Phoneme cues are matched to the visemes of the Speech driver's viseme map, and this character has " +
					"no Speech driver, so the cue file was not read. Add a Speech driver, or set the character up with " +
					"the OneClick Wizard.",
					this);
				return null;
			}


			speech.EnsureInitialized();
			SpeechCueRigMap map = speech.resolvedMap;

			string[] names = speech.VisemeNamesOfMap();
			if (map == null && names != null && FaceComing)
				return PhonemeCueData.Load(cueFile.text, names, false);
			if (map == null)
			{
				string character = FaceCueConsole.Value(FaceCueConsole.CharacterName(this));
				if (speech.HasVisemeMapAssigned)
				{
					FaceCueConsole.Error(
						"Viseme Map Has Nothing to Play On for Character " + character + ".",
						"The Speech driver's Viseme Map is assigned, but it could not be matched to this character, so the " +
						"cue file was not read and the line was not started. The warning given for this character before " +
						"this one says why.",
						this);
				}
				else
				{
					FaceCueConsole.Error(
						"Viseme Map Missing on Character " + character + ".",
						"Phoneme cues are matched to the visemes of the Speech driver's viseme map, and none is assigned, so " +
						"the cue file was not read. Assign a Viseme Map on the Speech driver, or set the character up with " +
						"the OneClick Wizard.",
						this);
				}
				return null;
			}

			return PhonemeCueData.Load(cueFile.text, names ?? map.GetVisemeNames(), false);
		}

		/// <summary>
		/// Makes this character find a clip's cues under <paramref name="clipId"/> instead of the clip's own name. The
		/// same call as <see cref="SpeakerContext.SetClipIdOverride"/> on the character's Speaker Context.
		/// </summary>
		/// <param name="clip">The clip to give the clip ID to. Null, or a destroyed clip, is ignored.</param>
		/// <param name="clipId">The clip ID to find the clip's cues under, the name its cue files were baked under. Null
		/// or empty releases the override, the same as <see cref="ReleaseClipIdOverride"/>.</param>
		/// <remarks>
		/// For an integration whose voice clips reach the game under other names than the ones their cues were baked
		/// under. It wins over an override set for every character with <see cref="FaceCueAudio.SetClipIdOverride"/>. Set
		/// it before the clip plays or is preloaded: a line already playing keeps the cues it started with. Calling it
		/// again replaces the clip ID. Call it from the main thread.
		/// </remarks>
		/// <seealso cref="ReleaseClipIdOverride"/>
		public void SetClipIdOverride(AudioClip clip, string clipId) => Speaker.SetClipIdOverride(clip, clipId);

		/// <summary>
		/// Gives a clip back its ordinary lookup on this character, ending an override set with
		/// <see cref="SetClipIdOverride"/>. The same call as <see cref="SpeakerContext.ReleaseClipIdOverride"/>.
		/// </summary>
		/// <param name="clip">The clip whose override ends. Null, a destroyed clip, or a clip with no override on this
		/// character is ignored.</param>
		/// <remarks>
		/// The character then finds the clip's cues under the override set for every character with
		/// <see cref="FaceCueAudio.SetClipIdOverride"/> when there is one, and under the clip's own name otherwise. Call
		/// it from the main thread.
		/// </remarks>
		public void ReleaseClipIdOverride(AudioClip clip) => Speaker.ReleaseClipIdOverride(clip);

		/// <summary>
		/// Loads a line's cues for this character now, so the line does not load them when it starts. The same
		/// call as <see cref="SpeakerContext.PreloadCues(AudioClip, string)"/> on the character's Speaker Context.
		/// </summary>
		/// <param name="clip">The line's audio clip. Its cues are found under the clip ID an override gives the clip
		/// (<see cref="SetClipIdOverride"/>), or else by the clip's name.</param>
		/// <param name="language">The language to load the line's cues in, such as <c>"fr"</c>, when its registry holds it
		/// in several. Null loads them in the current <see cref="FaceCueProjectSettings.VoiceLanguage"/>.</param>
		/// <returns>True when the clip has cues of any kind for this character.</returns>
		/// <remarks>
		/// The whole load happens in this call, so it suits a loading screen. During play,
		/// <see cref="PreloadCuesAsync(AudioClip, string)"/> loads the same cues without holding up the frame.
		/// </remarks>
		public bool PreloadCues(AudioClip clip, string language = null) => Speaker.PreloadCues(clip, language);

		/// <summary>
		/// Loads a line's cues for this character now, by clip ID. The same call as
		/// <see cref="SpeakerContext.PreloadCues(string, string)"/>.
		/// </summary>
		/// <param name="clipId">The clip ID, the name the line's cue files were baked under.</param>
		/// <param name="language">The language to load the line's cues in, such as <c>"fr"</c>, when its registry holds it
		/// in several. Null loads them in the current <see cref="FaceCueProjectSettings.VoiceLanguage"/>.</param>
		/// <returns>True when the clip has cues of any kind for this character.</returns>
		public bool PreloadCues(string clipId, string language = null) => Speaker.PreloadCues(clipId, language);

		/// <summary>
		/// Finds a line's cues for this character by clip ID, ready to play on a clock of your own. The same call as
		/// <see cref="SpeakerContext.TryGetCues"/> on the character's Speaker Context.
		/// </summary>
		/// <param name="clipId">The clip ID, the name the line's cue files were baked under.</param>
		/// <param name="phonemes">The line's phoneme cues, or null when it has none.</param>
		/// <param name="emotions">The line's emotion cues, or null when it has none.</param>
		/// <param name="language">The language to find the line's cues in, such as <c>"fr"</c>, when its registry holds
		/// it in several. Null finds them in the current <see cref="FaceCueProjectSettings.VoiceLanguage"/>.</param>
		/// <returns>True when the line has phoneme cues, emotion cues or both. One of the two can still be null when
		/// this returns true.</returns>
		/// <remarks>
		/// For a voice that plays without an audio clip FaceCue can watch, such as one played through FMOD. Play
		/// what it finds with <see cref="SpeakerContext.PlayPhonemes"/> on <see cref="Speaker"/>.
		/// </remarks>
		public bool TryGetCues(string clipId, out PhonemeCueData phonemes, out EmotionCueData emotions,
			string language = null) =>
			Speaker.TryGetCues(clipId, out phonemes, out emotions, language);

		/// <summary>
		/// Starts loading a line's cues for this character in the background, so neither the line nor this call
		/// holds up a frame. The same call as <see cref="SpeakerContext.PreloadCuesAsync(AudioClip, string)"/>.
		/// </summary>
		/// <param name="clip">The line's audio clip. Its cues are found under the clip ID an override gives the clip
		/// (<see cref="SetClipIdOverride"/>), or else by the clip's name.</param>
		/// <param name="language">The language to load the line's cues in, such as <c>"fr"</c>, when its registry holds it
		/// in several. Null loads them in the current <see cref="FaceCueProjectSettings.VoiceLanguage"/>.</param>
		/// <returns>A request to wait on, never null: yield it, check its <see cref="CuePreload.IsDone"/>, or, on
		/// Unity 2023.1 and later, <c>await</c> it.</returns>
		/// <remarks>
		/// A line that starts before the request has finished carries on from where it got to, then follows the
		/// character's On First Load setting, so starting the line early is never worse than not preloading. The
		/// character has to be set up first, so call it from its <c>Start</c> onward, not from <c>Awake</c>.
		/// </remarks>
		/// <example>
		/// <code>
		/// IEnumerator SayLine(FaceCueBrain brain, AudioSource source, AudioClip line)
		/// {
		///     yield return brain.PreloadCuesAsync(line);
		///     source.clip = line;
		///     source.Play();
		/// }
		/// </code>
		/// </example>
		public CuePreload PreloadCuesAsync(AudioClip clip, string language = null) => Speaker.PreloadCuesAsync(clip, language);

		/// <summary>
		/// Starts loading a line's cues for this character in the background, by clip ID. The same call as
		/// <see cref="SpeakerContext.PreloadCuesAsync(string, string)"/>.
		/// </summary>
		/// <param name="clipId">The clip ID, the name the line's cue files were baked under.</param>
		/// <param name="language">The language to load the line's cues in, such as <c>"fr"</c>, when its registry holds it
		/// in several. Null loads them in the current <see cref="FaceCueProjectSettings.VoiceLanguage"/>.</param>
		/// <returns>A request to wait on, never null.</returns>
		public CuePreload PreloadCuesAsync(string clipId, string language = null) => Speaker.PreloadCuesAsync(clipId, language);

		/// <summary>
		/// Applies one of the shipped delivery styles to this character.
		/// </summary>
		/// <param name="style">Which shipped style to apply.</param>
		/// <param name="immediately">True to bring the style into the line playing now, as <see cref="RefreshSpeechSettings"/> does. False lets the settings that wait for a line take effect at the next line.</param>
		/// <returns>True when the character has a Speech driver to apply it to.</returns>
		/// <remarks>
		/// The overload to reach for. The compiler checks the choice and your editor offers the set,
		/// where the string overload accepts any text and only fails when it runs.
		/// </remarks>
		/// <example>
		/// <code>
		/// brain.ApplyDeliveryProfile(DeliveryProfileKey.Projected);
		/// </code>
		/// </example>
		public bool ApplyDeliveryProfile(DeliveryProfileKey style, bool immediately = false)
		{
			var speech = Speech;
			if (speech == null) return false;

			speech.ApplyDeliveryProfile(style, immediately);
			return true;
		}

		/// <summary>
		/// Removes this character's delivery style.
		/// </summary>
		/// <param name="immediately">True to bring the change into the line playing now, as <see cref="RefreshSpeechSettings"/> does. False lets the settings that wait for a line take effect at the next line.</param>
		/// <returns>True when the character has a Speech driver to revert.</returns>
		/// <remarks>
		/// Applies <see cref="DeliveryProfileKey.Neutral"/>, which returns the settings the current style set
		/// to their shipped values and leaves the rest alone. This is not what the inspector's Reset button
		/// does: that one brings the settings back in line with whichever style the character already has.
		/// </remarks>
		/// <seealso cref="SpeechDriver.RevertDeliveryProfile"/>
		public bool RevertDeliveryProfile(bool immediately = false)
		{
			var speech = Speech;
			if (speech == null) return false;

			speech.RevertDeliveryProfile(immediately);
			return true;
		}

		/// <summary>
		/// Applies a named delivery style to this character.
		/// </summary>
		/// <param name="styleKey">A <see cref="DeliveryProfile.Key"/> from <see cref="DeliveryProfileLibrary"/>. Case-sensitive.</param>
		/// <param name="immediately">True to bring the style into the line playing now, as <see cref="RefreshSpeechSettings"/> does. False lets the settings that wait for a line take effect at the next line.</param>
		/// <returns>True when the style was applied. False when no style has that key, or the character
		/// has no Speech driver.</returns>
		/// <remarks>
		/// Prefer <see cref="ApplyDeliveryProfile(DeliveryProfileKey, bool)"/> for the shipped styles, which
		/// the compiler checks. Safe to call while a line plays: most of the style reaches the face on the
		/// next frame, and the few settings a line takes up when it starts wait for the next line unless
		/// <paramref name="immediately"/> is true.
		/// </remarks>
		/// <example>
		/// <code>
		/// brain.ApplyDeliveryProfile("Projected");
		/// </code>
		/// </example>
		public bool ApplyDeliveryProfile(string styleKey, bool immediately = false)
		{
			var speech = Speech;
			return speech != null && speech.ApplyDeliveryProfile(styleKey, immediately);
		}

		/// <summary>
		/// Applies a delivery style to this character.
		/// </summary>
		/// <param name="profile">The style to apply. Null is ignored.</param>
		/// <param name="immediately">True to bring the style into the line playing now, as <see cref="RefreshSpeechSettings"/> does. False lets the settings that wait for a line take effect at the next line.</param>
		/// <returns>True when the character has a Speech driver to apply it to.</returns>
		/// <seealso cref="SpeechDriver.ApplyDeliveryProfile(DeliveryProfile, bool)"/>
		public bool ApplyDeliveryProfile(DeliveryProfile profile, bool immediately = false)
		{
			var speech = Speech;
			if (speech == null) return false;

			speech.ApplyDeliveryProfile(profile, immediately);
			return true;
		}

		/// <summary>
		/// Brings the speech settings that otherwise wait for the next line into the line playing now.
		/// </summary>
		/// <returns>True when the character has a Speech driver to refresh.</returns>
		/// <remarks>
		/// For a style or setting changed mid-line that should show before the line ends.
		/// <see cref="SpeechDriver.RefreshSettings"/> lists which settings it covers. The pauses between lines
		/// are not refreshed, and every new line starts from the current settings anyway.
		/// </remarks>
		/// <example>
		/// <code>
		/// brain.ApplyDeliveryProfile(DeliveryProfileKey.Casual);
		/// brain.RefreshSpeechSettings();
		/// </code>
		/// </example>
		/// <seealso cref="SpeechDriver.RefreshSettings"/>
		public bool RefreshSpeechSettings()
		{
			var speech = Speech;
			if (speech == null) return false;

			speech.RefreshSettings();
			return true;
		}



		private bool _siblingsHeld;



		[System.NonSerialized] private Transform _characterFrameHeld;
		[System.NonSerialized] private int _characterUpBoneHeld = -1;


		[System.NonSerialized] private GameObject _characterRootHeld;
		[System.NonSerialized] private bool _applicationPlayingHeld;
		[System.NonSerialized] private float _panelHzHeld;

		/// <summary>The character's Emotion driver, or null when it has none.</summary>
		public EmotionDriver Emotion
		{
			get
			{
				if (_emotionDriver == null && _siblingsHeld) WaitForSolve();
				if (_emotionDriver == null && !_siblingsHeld) _emotionDriver = LookUp<EmotionDriver>();
				return _emotionDriver;
			}
		}

		/// <summary>The character's Eyes driver, or null when it has none.</summary>
		public EyesDriver Eyes
		{
			get
			{
				if (_eyesDriver == null && _siblingsHeld) WaitForSolve();
				if (_eyesDriver == null && !_siblingsHeld) _eyesDriver = LookUp<EyesDriver>();
				return _eyesDriver;
			}
		}

		/// <summary>The character's Prosody driver, or null when it has none.</summary>
		public ProsodyDriver Prosody
		{
			get
			{
				if (_prosodyDriver == null && _siblingsHeld) WaitForSolve();
				if (_prosodyDriver == null && !_siblingsHeld) _prosodyDriver = LookUp<ProsodyDriver>();
				return _prosodyDriver;
			}
		}

		/// <summary>The character's Breath driver, or null when it has none.</summary>
		public BreathDriver Breath
		{
			get
			{
				if (_breathDriver == null && _siblingsHeld) WaitForSolve();
				if (_breathDriver == null && !_siblingsHeld) _breathDriver = LookUp<BreathDriver>();
				return _breathDriver;
			}
		}










		[Tooltip("Where the character gets the thing it should look at. Drag in an " +
		         "object that supplies a look target, such as the example look-target " +
		         "source shipped with FaceCue.\n\n" +
		         "This is the starting source. Your own code can hand the character a " +
		         "different target while it runs, which takes over until you change it " +
		         "again.")]
		[SerializeField] private InterfaceReference<ILookTargetSource> _lookTargetSource;

		[Tooltip("Where this character learns its conversation state from, so it knows when it is " +
		         "listening or being asked to respond.\n\n" +
		         "Drag in the object that reports that state, or one of the ready-made source components " +
		         "that ship with FaceCue. Leave it empty if your game pushes the state in from code instead.")]
		[SerializeField] private InterfaceReference<IDialogueStateSource> _dialogueStateSource;

		[Tooltip("Logs detailed activity to the Console for debugging. Leave it off in normal use.\n\nErrors " +
		         "and setup warnings are always reported either way.")]
		[SerializeField] private bool _verbose;

		private readonly LookTargetOverrideSource _lookTargetOverrideSource = new LookTargetOverrideSource();
		private readonly DialogueStateOverrideSource _dialogueStateOverrideSource = new DialogueStateOverrideSource();
		private readonly SpeechActivityOverrideSource _speechActivityOverrideSource = new SpeechActivityOverrideSource();



		[System.NonSerialized] private bool _inputSourcesLoaded;

		/// <summary>
		/// The source the character asks for its look target, whenever it needs one. Assigning a
		/// new one while the game runs takes effect at once.
		/// </summary>
		/// <remarks>
		/// Null when none is assigned, or when the assigned one has been destroyed. An override set
		/// with <see cref="SetLookTarget(Transform)"/> sits on top of whatever source is assigned here.
		/// </remarks>
		public ILookTargetSource LookTargetSource
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _lookTargetOverrideSource.ExternalSource;
			}
			set
			{
				EnsureInputSourcesLoaded();
				AssignExternalSource(
					ref _lookTargetSource,
					value,
					source => _lookTargetOverrideSource.ExternalSource = source);
			}
		}

		/// <summary>
		/// The source the character asks whether someone is speaking to it and whether it is
		/// waiting on the player. Assigning a new one while the game runs takes effect at once.
		/// </summary>
		/// <remarks>
		/// Null when none is assigned, or when the assigned one has been destroyed. Overrides set
		/// with <see cref="SetListeningToSpeaker(bool)"/> and
		/// <see cref="SetWaitingForPlayerResponse(bool)"/> sit on top of whatever source is
		/// assigned here.
		/// </remarks>
		public IDialogueStateSource DialogueStateSource
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _dialogueStateOverrideSource.ExternalSource;
			}
			set
			{
				EnsureInputSourcesLoaded();
				AssignExternalSource(
					ref _dialogueStateSource,
					value,
					source => _dialogueStateOverrideSource.ExternalSource = source);
			}
		}

		/// <summary>
		/// What the character should look at right now: the override's target when one is set,
		/// otherwise what the source offers. Null when there is nothing to look at.
		/// </summary>
		/// <remarks>
		/// Read it when you need it rather than keeping it, since it can change from one moment
		/// to the next. While the character looks at another character
		/// (<see cref="LookTargetCharacter"/>), this is the point that character keeps on the chosen
		/// part, the transform its <see cref="FaceCueCharacter.GetLookAtPartTransform(LookAtPart)"/>
		/// returns, not one of its own bones.
		/// </remarks>
		public Transform CurrentLookTarget
		{
			get
			{
				WaitForSolve();
				EnsureInputSourcesLoaded();
				return _lookTargetOverrideSource.CurrentTarget;
			}
		}

		/// <summary>
		/// Whether the character can currently see its look target, as the source reports through
		/// <see cref="ILookTargetSource.CurrentTargetVisible"/>. True when no source says otherwise,
		/// and always true for an override's target.
		/// </summary>
		/// <remarks>
		/// Only the Biomechanical gaze engine reads it. While the target is out of sight, the
		/// character keeps following where it expects the target to be instead of freezing, and
		/// catches up when it is seen again. It never starts or stops the look: removing the target
		/// does that.
		/// </remarks>
		public bool CurrentLookTargetVisible
		{
			get
			{
				WaitForSolve();
				EnsureInputSourcesLoaded();
				return _lookTargetOverrideSource.CurrentTargetVisible;
			}
		}



		internal LookStyle CurrentLookStyle
		{
			get
			{
				WaitForSolve();
				EnsureInputSourcesLoaded();
				return _lookTargetOverrideSource.CurrentStyle;
			}
		}














		internal void EnsureInputSourcesLoaded()
		{
			if (_inputSourcesLoaded) return;
			_inputSourcesLoaded = true;
			LoadInputSources();
		}


		[MainThreadOnly]
		private void LoadInputSources()
		{
			FaceCueMainThread.Require();
			_lookTargetOverrideSource.Self = this;
			ILookTargetSource look = ResolveSerialized(_lookTargetSource);
			if (look != null) _lookTargetOverrideSource.ExternalSource = look;

			IDialogueStateSource dialogue = ResolveSerialized(_dialogueStateSource);
			if (dialogue != null) _dialogueStateOverrideSource.ExternalSource = dialogue;

			IStrainSource strain = ResolveSerialized(_strainSource);
			if (strain != null) _strainOverrideSource.ExternalSource = strain;

			ILightSource light = ResolveSerialized(_lightSource);
			if (light != null) _lightOverrideSource.ExternalSource = light;



			_speechActivityOverrideSource.ExternalSource = new SpeakerSpeechActivity(this);
		}



		[MainThreadOnly]
		private static T ResolveSerialized<T>(InterfaceReference<T> reference) where T : class
		{
			FaceCueMainThread.Require();
			T value = reference?.Value;
			if (value == null) return null;
			return !(value is UnityEngine.Object unityObject) || unityObject != null ? value : null;
		}







		private void AssignExternalSource<T>(
			ref InterfaceReference<T> container,
			T value,
			System.Action<T> applyToLane) where T : class
		{


			if (container == null) container = new InterfaceReference<T>();


			T resolved = value;
			if (resolved is UnityEngine.Object unityValue && unityValue == null) resolved = null;

			bool storable = resolved is UnityEngine.Object;
			bool storeChanges = storable
				? !ReferenceEquals(container.UnderlyingObject, resolved)
				: container.UnderlyingObject != null;

#if UNITY_EDITOR



			if (!Application.isPlaying && storeChanges)
			{
				UnityEditor.Undo.RecordObject(this, "Assign FaceCue input source");




				if (_verbose && !storable && resolved != null)
				{
					Debug.LogWarning(
						"FaceCueBrain on " + gameObject.name + " cleared its serialized " +
						typeof(T).Name + " reference because a runtime-only source was " +
						"assigned. Unity cannot serialize that source, so the field is now " +
						"empty and the character will have no source after a domain reload " +
						"until the caller re-registers it.",
						this);
				}
			}
#endif


			container.Value = resolved;
			applyToLane(resolved);
		}





		[Tooltip("Where this character reads its strain from: how hard it is breathing, and how strained its " +
		         "eyes are. Drag in the object that reports them. Leave it empty when strain is set only from " +
		         "code.\n\nBreathing strain is what makes the Breath driver breathe harder and slump, and eye " +
		         "strain narrows the eyes into a squint.")]
		[SerializeField] private InterfaceReference<IStrainSource> _strainSource;



		private readonly StrainOverrideSource _strainOverrideSource = new StrainOverrideSource();

		/// <summary>
		/// The source the character asks how hard it is breathing and how much its eyes are
		/// straining. Assigning a new one while the game runs takes effect at once.
		/// </summary>
		/// <remarks>
		/// Null when none is assigned, or when the assigned one has been destroyed. Overrides set
		/// with <see cref="SetRespiratoryStrain(float)"/> and <see cref="SetOcularStrain(float)"/>
		/// sit on top of whatever source is assigned here, and changing the source leaves them in
		/// place.
		/// </remarks>
		public IStrainSource StrainSource
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _strainOverrideSource.ExternalSource;
			}
			set
			{
				EnsureInputSourcesLoaded();
				AssignExternalSource(
					ref _strainSource,
					value,
					source => _strainOverrideSource.ExternalSource = source);
			}
		}

		/// <summary>
		/// How hard the character is breathing, from 0, quiet rest, to 1, out of breath: the
		/// override when one is set, otherwise what <see cref="StrainSource"/> says. The Breath
		/// driver breathes harder as it rises.
		/// </summary>
		public float RespiratoryStrain
		{
			get
			{
				WaitForSolve();
				return _strainOverrideSource.RespiratoryStrain;
			}
		}

		/// <summary>
		/// How much the character's eyes are straining, from 0, relaxed, to 1, a hard wince: the
		/// override when one is set, otherwise what <see cref="StrainSource"/> says. The eyes
		/// narrow into a squint as it rises.
		/// </summary>
		public float OcularStrain
		{
			get
			{
				WaitForSolve();
				return _strainOverrideSource.OcularStrain;
			}
		}






























		internal bool AccumulatingIdleSuppressed { get; set; }

		/// <summary>
		/// True while a breathing strain override is set, so <see cref="RespiratoryStrain"/> reports
		/// the override instead of the source.
		/// </summary>
		public bool IsRespiratoryStrainOverridePresent
		{
			get
			{
				return _strainOverrideSource.HasRespiratoryOverride;
			}
		}

		/// <summary>
		/// True while an eye strain override is set, so <see cref="OcularStrain"/> reports the
		/// override instead of the source.
		/// </summary>
		public bool IsOcularStrainOverridePresent
		{
			get
			{
				return _strainOverrideSource.HasOcularOverride;
			}
		}

		/// <summary>
		/// Who holds the breathing strain override: no one, the short form with no owner, or an
		/// explicit owner.
		/// </summary>
		public InputOverrideOwnerKind RespiratoryStrainOverrideOwnerKind
		{
			get
			{
				return _strainOverrideSource.RespiratoryOwnerKind;
			}
		}

		/// <summary>
		/// Who holds the eye strain override: no one, the short form with no owner, or an explicit
		/// owner.
		/// </summary>
		public InputOverrideOwnerKind OcularStrainOverrideOwnerKind
		{
			get
			{
				return _strainOverrideSource.OcularOwnerKind;
			}
		}

		/// <summary>
		/// The owner holding the breathing strain override, or null when it was set without an
		/// owner or there is none.
		/// </summary>
		public object RespiratoryStrainOverrideOwner
		{
			get
			{
				return _strainOverrideSource.RespiratoryOwner;
			}
		}

		/// <summary>
		/// The owner holding the eye strain override, or null when it was set without an owner or
		/// there is none.
		/// </summary>
		public object OcularStrainOverrideOwner
		{
			get
			{
				return _strainOverrideSource.OcularOwner;
			}
		}

		/// <summary>
		/// Raised whenever either strain override, breathing or eyes, is set, changed, taken over
		/// by another owner or given back, with the details in <see cref="StrainOverrideChange"/>.
		/// </summary>
		/// <remarks>
		/// It is raised once the change is complete, so a handler sees the character as it now is.
		/// Setting the same value again under the same owner raises nothing.
		/// </remarks>
		public event System.Action<StrainOverrideChange> StrainOverrideChanged;

		/// <summary>
		/// Sets how hard the character is breathing, over what the strain source says, until it is
		/// released. For a moment your game decides, such as the end of a sprint or a climb.
		/// </summary>
		/// <param name="value">From 0, quiet rest, to 1, out of breath. Clamped. NaN becomes 0. Zero
		/// holds the value at rest rather than giving it back to the source.</param>
		/// <remarks>
		/// This is the short form, with no owner, and it takes the value over from whoever held it.
		/// When more than one system sets it on the same character, use
		/// <see cref="SetRespiratoryStrain(object, float)"/>, so each can give it back only while it
		/// still holds it.
		/// </remarks>
		public void SetRespiratoryStrain(float value)
		{
			if (_strainOverrideSource.SetRespiratoryOverride(value, out var transition))
				EnqueueStrainChange(StrainAxis.Respiratory, transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Sets how hard the character is breathing, held by <paramref name="owner"/>. For a system
		/// that shares the character with others and needs to know whether the value is still its
		/// own.
		/// </summary>
		/// <param name="owner">Whoever is responsible for the value, usually the calling component.
		/// Pass the same reference to <see cref="TryReleaseRespiratoryStrainOverride(object)"/> to
		/// give it back.</param>
		/// <param name="value">From 0, quiet rest, to 1, out of breath. Clamped. NaN becomes 0.</param>
		/// <remarks>
		/// Works like <see cref="SetRespiratoryStrain(float)"/>, and remembers who set the value. Any
		/// later call can still take it over, but only the owner holding it can give it back. If the
		/// owner is destroyed, the value goes back to the source on the next frame.
		/// </remarks>
		/// <exception cref="System.ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public void SetRespiratoryStrain(object owner, float value)
		{
			if (_strainOverrideSource.SetRespiratoryOverride(owner, value, out var transition))
				EnqueueStrainChange(StrainAxis.Respiratory, transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Sets how much the character's eyes are straining, over what the strain source says,
		/// until it is released. For a moment your game decides, such as stepping into bright
		/// sunlight or reading something small.
		/// </summary>
		/// <param name="value">From 0, relaxed, to 1, a hard wince. Clamped. NaN becomes 0. Zero holds
		/// the value relaxed rather than giving it back to the source.</param>
		/// <remarks>
		/// This is the short form, with no owner, and it takes the value over from whoever held it.
		/// When more than one system sets it on the same character, use
		/// <see cref="SetOcularStrain(object, float)"/>, so each can give it back only while it still
		/// holds it.
		/// </remarks>
		public void SetOcularStrain(float value)
		{
			if (_strainOverrideSource.SetOcularOverride(value, out var transition))
				EnqueueStrainChange(StrainAxis.Ocular, transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Sets how much the character's eyes are straining, held by <paramref name="owner"/>. For a
		/// system that shares the character with others and needs to know whether the value is
		/// still its own.
		/// </summary>
		/// <param name="owner">Whoever is responsible for the value, usually the calling component.
		/// Pass the same reference to <see cref="TryReleaseOcularStrainOverride(object)"/> to give it
		/// back.</param>
		/// <param name="value">From 0, relaxed, to 1, a hard wince. Clamped. NaN becomes 0.</param>
		/// <remarks>
		/// Works like <see cref="SetOcularStrain(float)"/>, and remembers who set the value. Any later
		/// call can still take it over, but only the owner holding it can give it back. If the owner
		/// is destroyed, the value goes back to the source on the next frame.
		/// </remarks>
		/// <exception cref="System.ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public void SetOcularStrain(object owner, float value)
		{
			if (_strainOverrideSource.SetOcularOverride(owner, value, out var transition))
				EnqueueStrainChange(StrainAxis.Ocular, transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Gives breathing strain back to the source, when it was set with the short form,
		/// <see cref="SetRespiratoryStrain(float)"/>.
		/// </summary>
		/// <returns>True when there was a value set without an owner to give back.</returns>
		/// <remarks>
		/// A value held by an owner is left in place. That owner gives it back with
		/// <see cref="TryReleaseRespiratoryStrainOverride(object)"/>.
		/// </remarks>
		public bool ReleaseRespiratoryStrainOverride()
		{
			if (!_strainOverrideSource.ReleaseRespiratoryOverride(out var transition))
				return false;

			EnqueueStrainChange(StrainAxis.Respiratory, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives breathing strain back to the source, but only if <paramref name="owner"/> still
		/// holds it.
		/// </summary>
		/// <param name="owner">The owner that set the value with
		/// <see cref="SetRespiratoryStrain(object, float)"/>.</param>
		/// <returns>True when the owner held the value and gave it back. False when someone else has
		/// taken it over since, which leaves their value in place.</returns>
		/// <remarks>
		/// A destroyed owner is accepted here, unlike when setting, so a component can give its
		/// value back from <c>OnDestroy</c>.
		/// </remarks>
		/// <exception cref="System.ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null.
		/// </exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool TryReleaseRespiratoryStrainOverride(object owner)
		{
			if (!_strainOverrideSource.ReleaseRespiratoryOverride(owner, out var transition))
				return false;

			EnqueueStrainChange(StrainAxis.Respiratory, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives eye strain back to the source, when it was set with the short form,
		/// <see cref="SetOcularStrain(float)"/>.
		/// </summary>
		/// <returns>True when there was a value set without an owner to give back.</returns>
		/// <remarks>
		/// A value held by an owner is left in place. That owner gives it back with
		/// <see cref="TryReleaseOcularStrainOverride(object)"/>.
		/// </remarks>
		public bool ReleaseOcularStrainOverride()
		{
			if (!_strainOverrideSource.ReleaseOcularOverride(out var transition))
				return false;

			EnqueueStrainChange(StrainAxis.Ocular, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives eye strain back to the source, but only if <paramref name="owner"/> still holds it.
		/// </summary>
		/// <param name="owner">The owner that set the value with
		/// <see cref="SetOcularStrain(object, float)"/>.</param>
		/// <returns>True when the owner held the value and gave it back. False when someone else has
		/// taken it over since, which leaves their value in place.</returns>
		/// <remarks>
		/// A destroyed owner is accepted here, unlike when setting, so a component can give its
		/// value back from <c>OnDestroy</c>.
		/// </remarks>
		/// <exception cref="System.ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null.
		/// </exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool TryReleaseOcularStrainOverride(object owner)
		{
			if (!_strainOverrideSource.ReleaseOcularOverride(owner, out var transition))
				return false;

			EnqueueStrainChange(StrainAxis.Ocular, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives breathing strain back to the source, whoever set the override. For tearing down a
		/// scene, or for recovering from a state your game no longer trusts.
		/// </summary>
		/// <returns>True when there was an override to clear.</returns>
		/// <remarks>
		/// A system that set the value itself should give it back with
		/// <see cref="ReleaseRespiratoryStrainOverride"/> or
		/// <see cref="TryReleaseRespiratoryStrainOverride(object)"/> instead.
		/// </remarks>
		public bool ForceClearRespiratoryStrainOverride()
		{
			if (!_strainOverrideSource.ForceClearRespiratoryOverride(out var transition))
				return false;

			EnqueueStrainChange(StrainAxis.Respiratory, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives eye strain back to the source, whoever set the override. For tearing down a scene,
		/// or for recovering from a state your game no longer trusts.
		/// </summary>
		/// <returns>True when there was an override to clear.</returns>
		/// <remarks>
		/// A system that set the value itself should give it back with
		/// <see cref="ReleaseOcularStrainOverride"/> or
		/// <see cref="TryReleaseOcularStrainOverride(object)"/> instead.
		/// </remarks>
		public bool ForceClearOcularStrainOverride()
		{
			if (!_strainOverrideSource.ForceClearOcularOverride(out var transition))
				return false;

			EnqueueStrainChange(StrainAxis.Ocular, transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives both breathing and eye strain back to the source, whoever set their overrides.
		/// For tearing down a scene, or for recovering from a state your game no longer trusts.
		/// </summary>
		/// <returns>True when at least one override was cleared.</returns>
		/// <remarks>
		/// Both are cleared before either event is raised, so a handler sees both gone. The
		/// breathing event is raised first.
		/// </remarks>
		public bool ForceClearStrainOverrides()
		{
			bool respiratoryChanged =
				_strainOverrideSource.ForceClearRespiratoryOverride(out var respiratory);
			bool ocularChanged =
				_strainOverrideSource.ForceClearOcularOverride(out var ocular);




			if (respiratoryChanged)
				EnqueueStrainChange(StrainAxis.Respiratory, respiratory);
			if (ocularChanged)
				EnqueueStrainChange(StrainAxis.Ocular, ocular);

			FlushInputOverrideEvents();
			return respiratoryChanged || ocularChanged;
		}

		/// <summary>
		/// True when <paramref name="owner"/> holds the breathing strain override. For asking whether
		/// a value your system set is still its own.
		/// </summary>
		/// <param name="owner">The owner to ask about. Compared by reference.</param>
		/// <returns>True when this exact owner holds the override.</returns>
		/// <remarks>
		/// A destroyed owner gets an answer rather than an exception, so a component cleaning up
		/// in <c>OnDestroy</c> can still ask before it gives the value back.
		/// </remarks>
		/// <exception cref="System.ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null.
		/// </exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool IsRespiratoryStrainOverrideOwner(object owner)
		{
			return _strainOverrideSource.IsRespiratoryOverrideOwner(owner);
		}

		/// <summary>
		/// True when <paramref name="owner"/> holds the eye strain override. For asking whether a
		/// value your system set is still its own.
		/// </summary>
		/// <param name="owner">The owner to ask about. Compared by reference.</param>
		/// <returns>True when this exact owner holds the override.</returns>
		/// <remarks>
		/// A destroyed owner gets an answer rather than an exception, so a component cleaning up
		/// in <c>OnDestroy</c> can still ask before it gives the value back.
		/// </remarks>
		/// <exception cref="System.ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null.
		/// </exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool IsOcularStrainOverrideOwner(object owner)
		{
			return _strainOverrideSource.IsOcularOverrideOwner(owner);
		}





		[Tooltip("Where this character reads the light reaching its eyes from, so its pupils can narrow in " +
		         "bright light and widen in the dark. Leave it empty when light is set only from code, or when " +
		         "the character should not respond to light at all.")]
		[SerializeField] private InterfaceReference<ILightSource> _lightSource;



		private readonly LightOverrideSource _lightOverrideSource = new LightOverrideSource();

		/// <summary>
		/// The source the character asks how bright the scene is where it stands. Assigning a new
		/// one while the game runs takes effect at once.
		/// </summary>
		/// <remarks>
		/// Null when none is assigned, or when the assigned one has been destroyed. An override set
		/// with <see cref="SetSceneLuminance(float)"/> sits on top of whatever source is assigned
		/// here, and changing the source leaves it in place.
		/// </remarks>
		public ILightSource LightSource
		{
			get
			{
				EnsureInputSourcesLoaded();
				return _lightOverrideSource.ExternalSource;
			}
			set
			{
				EnsureInputSourcesLoaded();
				AssignExternalSource(
					ref _lightSource,
					value,
					source => _lightOverrideSource.ExternalSource = source);
			}
		}

		/// <summary>
		/// Whether anyone is reporting how bright the scene is for this character, through an
		/// override or the source.
		/// </summary>
		/// <value>
		/// True while there is a reading. False while there is none, and the pupils stay where
		/// they are.
		/// </value>
		/// <remarks>
		/// It is separate from <see cref="SceneLuminance"/> because no brightness can stand for
		/// "no reading": zero is total darkness, a real reading that opens the pupils wide. This is
		/// what tells a character nobody reports light for apart from one standing in an unlit room.
		/// </remarks>
		public bool HasSceneLuminance
		{
			get
			{
				WaitForSolve();
				return _lightOverrideSource.HasSceneLuminance;
			}
		}

		/// <summary>
		/// How bright the scene is at the character's eyes, in candela per square metre, the
		/// standard unit of luminance: the override when one is set, otherwise what
		/// <see cref="LightSource"/> says. The pupils widen in the dark and narrow in the light.
		/// </summary>
		/// <value>
		/// Zero or more, with no upper limit. Meaningful only while
		/// <see cref="HasSceneLuminance"/> is true. It reads 0 when there is no reading, so check
		/// that first.
		/// </value>
		public float SceneLuminance
		{
			get
			{
				WaitForSolve();
				return _lightOverrideSource.SceneLuminance;
			}
		}



		internal object SceneLuminanceSupplier => _lightOverrideSource.Supplier;

		/// <summary>
		/// True while a brightness override is set, so <see cref="SceneLuminance"/> reports the
		/// override instead of the source.
		/// </summary>
		public bool IsSceneLuminanceOverridePresent
		{
			get
			{
				return _lightOverrideSource.HasLuminanceOverride;
			}
		}

		/// <summary>
		/// Who holds the brightness override: no one, the short form with no owner, or an explicit
		/// owner.
		/// </summary>
		public InputOverrideOwnerKind SceneLuminanceOverrideOwnerKind
		{
			get
			{
				return _lightOverrideSource.LuminanceOwnerKind;
			}
		}

		/// <summary>
		/// The owner holding the brightness override, or null when it was set without an owner or
		/// there is none.
		/// </summary>
		public object SceneLuminanceOverrideOwner
		{
			get
			{
				return _lightOverrideSource.LuminanceOwner;
			}
		}

		/// <summary>
		/// Raised whenever the brightness override is set, changed, taken over by another owner or
		/// given back, with the details in <see cref="LightOverrideChange"/>.
		/// </summary>
		/// <remarks>
		/// It is raised once the change is complete, so a handler sees the character as it now is.
		/// Setting the same value again under the same owner raises nothing.
		/// </remarks>
		public event System.Action<LightOverrideChange> LightOverrideChanged;

		/// <summary>
		/// Sets how bright the scene is for this character, over what the light source says, until
		/// it is released. For a moment your game decides, such as walking into a dark room.
		/// </summary>
		/// <param name="value">
		/// Brightness in candela per square metre, with no upper limit. Negative values, NaN and
		/// infinity become 0. Zero is total darkness, a real reading, not "no reading".
		/// </param>
		/// <remarks>
		/// This is the short form, with no owner, and it takes the value over from whoever held it.
		/// When more than one system sets it on the same character, use
		/// <see cref="SetSceneLuminance(object, float)"/>, so each can give it back only while it
		/// still holds it.
		/// </remarks>
		public void SetSceneLuminance(float value)
		{
			if (_lightOverrideSource.SetLuminanceOverride(value, out var transition))
				EnqueueLightChange(transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Sets how bright the scene is for this character, held by <paramref name="owner"/>. For a
		/// system that shares the character with others and needs to know whether the value is
		/// still its own.
		/// </summary>
		/// <param name="owner">Whoever is responsible for the value, usually the calling component.
		/// Pass the same reference to <see cref="TryReleaseSceneLuminanceOverride(object)"/> to give
		/// it back.</param>
		/// <param name="value">
		/// Brightness in candela per square metre, with no upper limit. Negative values, NaN and
		/// infinity become 0.
		/// </param>
		/// <remarks>
		/// Works like <see cref="SetSceneLuminance(float)"/>, and remembers who set the value. Any
		/// later call can still take it over, but only the owner holding it can give it back. If the
		/// owner is destroyed, the value goes back to the source on the next frame.
		/// </remarks>
		/// <exception cref="System.ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null or a destroyed Unity object.
		/// </exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public void SetSceneLuminance(object owner, float value)
		{
			if (_lightOverrideSource.SetLuminanceOverride(owner, value, out var transition))
				EnqueueLightChange(transition);
			FlushInputOverrideEvents();
		}

		/// <summary>
		/// Gives scene brightness back to the source, when it was set with the short form,
		/// <see cref="SetSceneLuminance(float)"/>.
		/// </summary>
		/// <returns>True when there was a value set without an owner to give back.</returns>
		/// <remarks>
		/// A value held by an owner is left in place. That owner gives it back with
		/// <see cref="TryReleaseSceneLuminanceOverride(object)"/>.
		/// </remarks>
		public bool ReleaseSceneLuminanceOverride()
		{
			if (!_lightOverrideSource.ReleaseLuminanceOverride(out var transition))
				return false;

			EnqueueLightChange(transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives scene brightness back to the source, but only if <paramref name="owner"/> still
		/// holds it.
		/// </summary>
		/// <param name="owner">The owner that set the value with
		/// <see cref="SetSceneLuminance(object, float)"/>.</param>
		/// <returns>True when the owner held the value and gave it back. False when someone else has
		/// taken it over since, which leaves their value in place.</returns>
		/// <remarks>
		/// A destroyed owner is accepted here, unlike when setting, so a component can give its
		/// value back from <c>OnDestroy</c>.
		/// </remarks>
		/// <exception cref="System.ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null.
		/// </exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool TryReleaseSceneLuminanceOverride(object owner)
		{
			if (!_lightOverrideSource.ReleaseLuminanceOverride(owner, out var transition))
				return false;

			EnqueueLightChange(transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// Gives scene brightness back to the source, whoever set the override. For tearing down a
		/// scene, or for recovering from a state your game no longer trusts.
		/// </summary>
		/// <returns>True when there was an override to clear.</returns>
		/// <remarks>
		/// A system that set the value itself should give it back with
		/// <see cref="ReleaseSceneLuminanceOverride"/> or
		/// <see cref="TryReleaseSceneLuminanceOverride(object)"/> instead.
		/// </remarks>
		public bool ForceClearSceneLuminanceOverride()
		{
			if (!_lightOverrideSource.ForceClearLuminanceOverride(out var transition))
				return false;

			EnqueueLightChange(transition);
			FlushInputOverrideEvents();
			return true;
		}

		/// <summary>
		/// True when <paramref name="owner"/> holds the brightness override. For asking whether a
		/// value your system set is still its own.
		/// </summary>
		/// <param name="owner">The owner to ask about. Compared by reference.</param>
		/// <returns>True when this exact owner holds the override.</returns>
		/// <remarks>
		/// A destroyed owner gets an answer rather than an exception, so a component cleaning up in
		/// <c>OnDestroy</c> can still ask before it gives the value back.
		/// </remarks>
		/// <exception cref="System.ArgumentNullException">
		/// Thrown when <paramref name="owner"/> is null.
		/// </exception>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <paramref name="owner"/> is a value type, such as a struct or a number.
		/// </exception>
		public bool IsSceneLuminanceOverrideOwner(object owner)
		{
			return _lightOverrideSource.IsLuminanceOverrideOwner(owner);
		}








		private FaceCueResolver _resolver;
		private FaceCueResolver Resolver
		{
			get
			{
				if (_resolver == null && !_siblingsHeld) _resolver = LookUp<FaceCueResolver>();
				return _resolver;
			}
		}

		/// <summary>
		/// Declares something that should stay where the animation put it while FaceCue turns the
		/// body, a hand on a table for example, and fills in the bones above it that may bend to
		/// keep it there. The same as <see cref="FaceCueResolver.AddEffector"/>, called from the
		/// brain.
		/// </summary>
		/// <param name="hand">The transform to hold in place. Null does nothing and warns in the
		/// Console.</param>
		/// <param name="weight">How firmly it holds, from 0 to 1. Leave it out to start with it
		/// off.</param>
		/// <remarks>
		/// Calling it again for one already declared only changes its weight. Warns and does nothing
		/// when the character has no FaceCue Resolver.
		/// </remarks>
		public void AddEffector(Transform hand, float weight = 0f)
		{
			if (SetAsideAddEffector(hand, weight)) return;
			var r = Resolver;
			if (r == null) { WarnNoResolver(nameof(AddEffector)); return; }
			r.AddEffector(hand, weight);
		}

		/// <summary>
		/// Sets how firmly the left or right hand holds where the animation put it. For a hand that
		/// only needs holding for part of a scene, while it rests on a table but not while it
		/// reaches for the cup. The same as <see cref="FaceCueResolver.SetEffectorWeight(HandSide, float)"/>,
		/// called from the brain.
		/// </summary>
		/// <param name="side">Which hand.</param>
		/// <param name="weight">From 0, free, to 1, held. Clamped. Ramp it rather than jumping, so
		/// the hand lets go smoothly instead of popping.</param>
		/// <remarks>Warns and does nothing when the character has no FaceCue Resolver.</remarks>
		public void SetEffectorWeight(HandSide side, float weight)
		{
			if (SetAsideSetEffectorWeight(side, weight)) return;
			var r = Resolver;
			if (r == null) { WarnNoResolver(nameof(SetEffectorWeight)); return; }
			r.SetEffectorWeight(side, weight);
		}






		internal void CollectEndEffectorBones(List<Transform> results)
		{
			var r = Resolver;
			if (r != null) r.CollectEndEffectorBones(results);
		}

		/// <summary>
		/// Sets how firmly an effector you declared, under Additional Effectors or with
		/// <see cref="AddEffector"/>, holds where the animation put it. The same as
		/// <see cref="FaceCueResolver.SetEffectorWeight(Transform, float)"/>, called from the brain.
		/// </summary>
		/// <param name="effector">The effector's transform.</param>
		/// <param name="weight">From 0, free, to 1, held. Clamped.</param>
		/// <returns>True when the effector was found and set. False when that transform is not a
		/// declared effector, or the character has no FaceCue Resolver.</returns>
		public bool SetEffectorWeight(Transform effector, float weight)
		{
			var r = Resolver;
			if (r == null) { WarnNoResolver(nameof(SetEffectorWeight)); return false; }
			return r.SetEffectorWeight(effector, weight);
		}

		private void WarnNoResolver(string method)
			=> FaceCueConsole.Warning(
				"FaceCue Resolver Missing on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				FaceCueConsole.Value(method) + " is carried out by the FaceCue Resolver, which keeps hands and other " +
				"effectors where the animation put them, and this character has none, so the call does nothing. Add a " +
				"FaceCue Resolver, or set the character up with the OneClick Wizard.",
				this);








		private readonly SwappableFacialTimeProvider _detectionClock = new SwappableFacialTimeProvider();





		private bool DetectionClockInstalled => !(_detectionClock.Inner is UnityFacialTimeProvider);

		private float DetectionNow => _detectionClock.Now;








		private bool TalkingHoldClockRuns =>
			DetectionClockInstalled || (_siblingsHeld ? _applicationPlayingHeld : ApplicationPlayingNow());

		[MainThreadOnly]
		private static bool ApplicationPlayingNow()
		{
			FaceCueMainThread.Require();
			return Application.isPlaying;
		}










		internal IFacialTimeProvider DetectionTimeProvider
		{
			get => _detectionClock.Inner;
			set
			{




				float previousNow = _detectionClock.Now;
				_detectionClock.Inner = value;

				SpeakerContext speaker = _speakerContext;
				if ((object)speaker != null) speaker.RebaseTalkingHoldAnchor(_detectionClock.Now - previousNow);
			}
		}


		private bool _talkingDetectionAttached;

		private SpeechMode _cachedSpeechMode = SpeechMode.Idle;
		private int _speechModeFrameStamp = -1;

		/// <summary>
		/// The character's Conversant State this frame: Talking while it speaks, Listening while it attends
		/// to someone else speaking (<see cref="IsListeningToSpeaker"/>), and Idle otherwise.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The drivers follow this value. The Eyes driver has a Conversant State of its own: on Auto it
		/// follows this too, and set to Talking, Listening or Idle it keeps that state whatever this reads,
		/// which pins the eyes to one state while the rest of the character follows the conversation.
		/// </para>
		/// <para>
		/// Whether the character is speaking is decided by its <see cref="Speaker"/>, under Talking Detection
		/// (<see cref="SpeakerContext.TalkingDetection"/>).
		/// </para>
		/// </remarks>
		public SpeechMode CurrentSpeechMode
		{
			get
			{
				WaitForSolve();



				if (_coordinatedActive
					? _speechModePassStamp != _passCounter
					: _speechModeFrameStamp != FrameCountNow())
				{
					_cachedSpeechMode = ResolveSpeechMode();

					if (!_coordinatedActive) _speechModeFrameStamp = FrameCountNow();
					_speechModePassStamp = _passCounter;
				}
				return _cachedSpeechMode;
			}
		}

		/// <summary>
		/// The same as <see cref="SpeakerContext.TalkingAmplitudeThreshold"/> on this character's
		/// <see cref="Speaker"/>.
		/// </summary>
		/// <remarks>
		/// With no Speaker Context assigned, reads return the default and writes do nothing.
		/// </remarks>
		[System.Obsolete("Talking detection is set on the Speaker Context. Use SpeakerContext.TalkingAmplitudeThreshold.")]
		public float TalkingAmplitudeThreshold
		{
			get
			{
				SpeakerContext speaker = _speakerContext;
				return speaker != null ? speaker.TalkingAmplitudeThreshold : SpeakerContext.DefaultTalkingAmplitudeThreshold;
			}
			set
			{
				SpeakerContext speaker = _speakerContext;
				if (speaker != null) speaker.TalkingAmplitudeThreshold = value;
			}
		}

		/// <summary>
		/// The same as <see cref="SpeakerContext.TalkingHoldSeconds"/> on this character's
		/// <see cref="Speaker"/>.
		/// </summary>
		/// <remarks>
		/// With no Speaker Context assigned, reads return the default and writes do nothing.
		/// </remarks>
		[System.Obsolete("Talking detection is set on the Speaker Context. Use SpeakerContext.TalkingHoldSeconds.")]
		public float TalkingHoldSeconds
		{
			get
			{
				SpeakerContext speaker = _speakerContext;
				return speaker != null ? speaker.TalkingHoldSeconds : SpeakerContext.DefaultTalkingHoldSeconds;
			}
			set
			{
				SpeakerContext speaker = _speakerContext;
				if (speaker != null) speaker.TalkingHoldSeconds = value;
			}
		}

		/// <summary>
		/// The same as <see cref="SpeakerContext.TalkingDetection"/> on this character's
		/// <see cref="Speaker"/>.
		/// </summary>
		/// <remarks>
		/// With no Speaker Context assigned, reads return the default and writes do nothing.
		/// </remarks>
		[System.Obsolete("Talking detection is set on the Speaker Context. Use SpeakerContext.TalkingDetection.")]
		public TalkingDetectionMode TalkingDetection
		{
			get
			{
				SpeakerContext speaker = _speakerContext;
				return speaker != null ? speaker.TalkingDetection : SpeakerContext.DefaultTalkingDetection;
			}
			set
			{
				SpeakerContext speaker = _speakerContext;
				if (speaker != null) speaker.TalkingDetection = value;
			}
		}






		internal SpeechMode ResolveSpeechModeUncached() => ResolveSpeechMode();


		[EmboiteVolteCinques(nameof(_isohyetIsochronismMeson))] private const string kYarnoverLoxodromeFuttock = "The Unity Asset Store agreement you accepted is what permits your use of it.";

		[MainThreadOnly]
		private static int FrameCountNow()
		{
			FaceCueMainThread.Require();
			return Time.frameCount;
		}

		private SpeechMode ResolveSpeechMode()
		{
			EnsureInputSourcesLoaded();

			if (_speechActivityOverrideSource.IsProducingSpeech)
				return SpeechMode.Talking;

			if (ResolveListening(ListeningPolicy, out _, out _))
				return SpeechMode.Listening;

			return SpeechMode.Idle;
		}




		private void InvalidateSpeechModeMemo()
		{

			if (SetAsideInvalidateSpeechModeMemo()) return;
			_speechModeFrameStamp = -1;
			_speechModePassStamp = -1;
		}











		internal void InvalidateSpeechModeMemoForHarness() => InvalidateSpeechModeMemo();




		internal sealed class SpeakerSpeechActivity : ISpeechActivitySource, ITalkingHoldClock
		{
			private readonly FaceCueBrain _brain;

			internal SpeakerSpeechActivity(FaceCueBrain brain)
			{
				_brain = brain;
			}

			public bool IsProducingSpeech
			{
				get
				{
					SpeakerContext speaker = _brain._speakerContext;
					if (speaker == null) return false;
					return speaker.IsProducingSpeech(this);
				}
			}

			float ITalkingHoldClock.Now => _brain.DetectionNow;

			bool ITalkingHoldClock.HoldRuns => _brain.TalkingHoldClockRuns;
		}





		private void Awake()
		{
#if UNITY_EDITOR

			RigRestSnapshot.PutBackLeftBehind(this);
#endif
			if (_speakerContext == null) _speakerContext = GetComponent<SpeakerContext>();
			if (_listenerContext == null) _listenerContext = GetComponent<ListenerContext>();

			_stateAxes.Bind(this);



			EnsureInputSourcesLoaded();

			AttachTalkingDetection();
		}


		private void OnValidate()
		{
			ClampRateConfig();

			_baseSeedResolved = false;
			_seedVersion++;

			InvalidateCharacterFrame();
			if (Application.isPlaying)
			{

				AttachTalkingDetection();
				SyncCoordinatedPosture();
			}
		}

		private void OnDestroy()
		{
			DestroyPartStandIns();
			if (!_talkingDetectionAttached) return;
			_talkingDetectionAttached = false;

			if (_speakerContext != null) _speakerContext.DetachTalkingDetection();
		}


		private void AttachTalkingDetection()
		{
			if (_talkingDetectionAttached || _speakerContext == null) return;
			_talkingDetectionAttached = true;
			_speakerContext.AttachTalkingDetection();
		}











		internal List<BoneRoleResolver.Candidate> RankHeadBones()
		{
			var root = CharacterRoot;
			Transform avatarBone = null;
			var animator = root.GetComponentInChildren<Animator>(true);
			if (animator != null && animator.avatar != null && animator.avatar.isHuman)
				avatarBone = animator.GetBoneTransform(HumanBodyBones.Head);

			return BoneRoleResolver.Resolve(
				root.GetComponentsInChildren<Transform>(true),
				BoneRoleResolver.HeadCore, BoneRoleResolver.BoneSide.None, avatarBone);
		}








		internal void FindHeadBoneButton()
		{
			var ranked = RankHeadBones();
			Transform found = ranked.Count > 0 ? ranked[0].Bone : null;

			if (found != null)
			{
				_headBone = found;
				Debug.Log("[FaceCueBrain] Head bone found and assigned: " + found.name, this);
#if UNITY_EDITOR
				UnityEditor.EditorUtility.SetDirty(this);
#endif
			}
			else
			{
				FaceCueConsole.Warning(
					"Head Bone Not Found on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
					"FaceCue looked under the Character Root for a bone that reads as the head and found none, so the " +
					"Head Bone is left as it was. Assign it by hand in the brain's Head Bone field.",
					this);
			}
		}
	}
}
