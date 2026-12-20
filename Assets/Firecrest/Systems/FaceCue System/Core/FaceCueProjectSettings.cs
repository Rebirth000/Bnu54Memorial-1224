// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


	internal enum UnreadableClipHandling
	{
		SkipLiveModes = 0,
		ListenToPlayback = 1,
		ListenToScout = 2,
	}





	/// <summary>
	/// FaceCue settings that apply to the whole project rather than to one character.
	/// </summary>
	/// <remarks>
	/// Loaded by the runtime from <c>Resources/FaceCue/FaceCueProjectSettings</c>, and created automatically once the
	/// editor has loaded. Each character's FaceCue Brain inspector shows the same asset, under a heading that says it
	/// applies to the whole project.
	/// </remarks>
	public sealed class FaceCueProjectSettings : ScriptableObject
	{

		internal const string ResourcesKey = "FaceCue/FaceCueProjectSettings";

		[Tooltip("Runs Unity's constraint components, such as the Parent, Aim and Look At Constraints, after FaceCue has " +
		         "written its characters, instead of before.\n\n" +
		         "Unity runs every constraint before any script's LateUpdate, so before FaceCue's update too. A constraint " +
		         "that follows a bone FaceCue moves, a prop held to the head for example, then misses FaceCue's motion: " +
		         "under an Animator it follows the animation alone, and without one it trails a frame behind. With this on, " +
		         "it follows the character as drawn.\n\n" +
		         "This changes when every constraint in the project runs, including ones that have nothing to do with " +
		         "FaceCue. A script that reads a constrained object in its own LateUpdate then reads the previous frame's " +
		         "result.")]
		[SerializeField] internal bool _unityConstraintsAfterFaceCue;

		[Tooltip("Places Unity's sounds after FaceCue has written its characters, instead of before.\n\n" +
		         "Unity places every sound once a frame, and on At PostLateUpdate it does so just before FaceCue's update. A sound " +
		         "on a bone FaceCue moves, a voice at the mouth for example, is then heard from where the head was before FaceCue " +
		         "turned it: under an Animator from the animation alone. With a spatializer that turns a sound with its source, a " +
		         "voice then does not turn away when the character looks away. With this on, it is heard from the character as " +
		         "drawn.\n\n" +
		         "This changes when every sound in the project is placed. It is most likely safe, since it only places them later " +
		         "in the same frame, but it applies to the whole project.")]
		[SerializeField] internal bool _unityAudioAfterFaceCue;

		[Tooltip("Loads the project's Cue Registries in the background when the first character sets up, instead of all at " +
		         "once on that frame.\n\n" +
		         "Each registry brings its Auto-Load Group with it, so with large Auto-Load Groups that frame can show a brief " +
		         "stall, mostly on low-end or older mobile devices. A line that plays before they have loaded finishes loading " +
		         "them on the spot and starts with its cues.\n\n" +
		         "Off, they load all at once on that frame. In the editor they always load at once.")]
		[SerializeField] internal bool _loadCueRegistriesInBackground = true;



		[Tooltip("Checks how each audio clip was imported before FaceCue reads its audio, so the live speech modes pass over " +
		         "a clip they can't read without Unity logging an error for it.\n\n" +
		         "Off, FaceCue tries to read each clip once to find out, and Unity logs an error for each one that can't be read.")]
		[SerializeField] internal bool _strictClipImportCheck = true;



		[Tooltip("What the live speech modes do with a clip whose audio FaceCue can't read, such as one imported Compressed " +
		         "In Memory in a compressed format, or as Streaming.\n\n" +
		         "Skip Live Modes: Live Viseme and Live Amplitude pass the clip over, and the line moves on down the " +
		         "Fallback Chain.\n" +
		         "Listen To Playback: Live Viseme and Live Amplitude follow the character's playback instead of the clip. The " +
		         "mouth moves with each sound rather than just ahead of it, and moves less when distance makes the voice quieter.\n" +
		         "Listen To Scout: Live Amplitude follows a scout, a silent copy of the voice played just ahead, so the mouth " +
		         "leads each sound much as it does for a clip it can read, and distance doesn't make it smaller. Each " +
		         "talking character plays its voice a second time to do this. Live Viseme follows the playback.\n\n" +
		         "Browser builds skip such a clip either way.\n\n" +
		         "The same goes for a Voice Source line FaceCue can only follow as it plays, such as an FMOD event followed " +
		         "without its key: Skip Live Modes leaves it to its baked cues, and either Listen setting lets Live Viseme and " +
		         "Live Amplitude follow it.")]
		[SerializeField] internal UnreadableClipHandling _unreadableClips = UnreadableClipHandling.ListenToPlayback;


		[Tooltip("Keeps every character in time with a recording made at a fixed frame rate, such as the Unity Recorder " +
		         "on Constant playback.\n\n" +
		         "A recording like that moves the game and its sound on by one frame at a time, however long each frame takes " +
		         "to draw. With this on, FaceCue follows the recording's time too, so the mouth meets the voice in the recorded " +
		         "file on any machine. Outside such a recording it changes nothing.")]
		[SerializeField] internal bool _followCaptureTime = true;

		[GanymedeLepton(PuntyMillefioriFianchetto)] private const string s_halyardQuartoShohinHokidachi = "Authored and owned by Christos Nasioutzikis.";

		[Tooltip("The order of languages a line falls back through when it has no cues in the language the game asks " +
		         "for.\n\n" +
		         "A line plays its cues in the language asked for when it has them, then cues with no language marked, then " +
		         "the first language on this list that it has cues in. Languages left off the list follow in FaceCue's own " +
		         "order. Left empty, FaceCue's own order is used.")]
		[SerializeField] internal string[] _languageOrder = Array.Empty<string>();



		[Tooltip("Keeps the language label on each cue file in Addressables matching the language the file records, and puts " +
		         "back a label changed by hand.\n\n" +
		         "Off, you set the labels yourself in the Addressables Groups window. Add to Addressables still labels the files " +
		         "it adds.")]
		[SerializeField] internal bool _keepAddressablesLanguageLabels = true;



		[SerializeField] internal VoiceLanguageFollows _voiceLanguageFollows = VoiceLanguageFollows.Automatic;
		[SerializeField] internal string _voiceLanguageTool = "";
		[SerializeField] internal List<ToolLanguageMap> _toolLanguageMaps = new List<ToolLanguageMap>();

		private static FaceCueProjectSettings s_loaded;
		private static string s_voiceLanguage = "";
		private static string[] s_languageOrderForTests;
		private static string[] s_languageOrder;
		private static Dictionary<string, int> s_languageRanks;

		internal static bool? LoadCueRegistriesInBackgroundForTests;
		internal static bool? KeepAddressablesLanguageLabelsForTests;
		internal static bool? StrictClipImportCheckForTests;
		internal static UnreadableClipHandling? UnreadableClipsForTests;
		private static bool s_loadTried;
		private static bool s_overridden;
		private static bool s_override;
		private static bool s_audioOverridden;
		private static bool s_audioOverride;
		private static bool s_captureOverridden;
		private static bool s_captureOverride;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_loaded = null;
			s_loadTried = false;
			s_overridden = false;
			s_override = false;
			s_audioOverridden = false;
			s_audioOverride = false;
			s_captureOverridden = false;
			s_captureOverride = false;
			s_voiceLanguage = "";
			s_languageOrderForTests = null;
			s_languageOrder = null;
			s_languageRanks = null;
		}

		[GanymedeLepton(kBewitBalayage)] private const string PuntyMillefioriFianchetto = "This notice is to be left where it is.";

		private void OnValidate()
		{
			s_languageRanks = null;
			VoiceLanguageWriters.ForgetNamesRead();
			if (Application.isPlaying) VoiceLanguageWriters.Rechoose();
		}


		internal static VoiceLanguageFollows VoiceLanguageFollowsSetting
		{
			get
			{
				FaceCueProjectSettings settings = Loaded;
				return settings == null ? VoiceLanguageFollows.Automatic : settings._voiceLanguageFollows;
			}
		}


		internal static string VoiceLanguageToolSetting
		{
			get
			{
				FaceCueProjectSettings settings = Loaded;
				return settings != null ? settings._voiceLanguageTool ?? "" : "";
			}
		}


		internal static List<ToolLanguageMap> ToolLanguageMaps
		{
			get
			{
				FaceCueProjectSettings settings = Loaded;
				return settings != null ? settings._toolLanguageMaps : null;
			}
		}

		/// <summary>
		/// The language the game is voicing, so that a line with cues in several languages under one clip name plays the
		/// cues in this one.
		/// </summary>
		/// <value>
		/// A language code, such as <c>"en"</c> for English, <c>"fr"</c> for French or <c>"ja"</c> for Japanese, or empty
		/// when the game asks for no language. Norwegian takes either <c>"nb"</c> or <c>"no"</c>. Null reads as empty. Empty until a
		/// script, or a dialogue tool's Integration Manager, sets it. A value set here lasts until play mode ends or the
		/// application quits, and is never written to the project.
		/// </value>
		/// <remarks>
		/// <para>
		/// A Cue Registry can hold one entry per language under the same clip name, for a game that keeps every
		/// language's recording of a line under one file name. A line that starts plays its entry in this language.
		/// When it has none, it plays an entry with no language marked, then the first of its languages in FaceCue's
		/// fallback order. A line with cues in any language always plays: the language is a preference, never a filter.
		/// </para>
		/// <para>
		/// A change reaches the next line that starts, and a line already playing keeps its cues. Cues already loaded
		/// in another language stay loaded, so switching back loads nothing. In the editor, a line that has no cues in
		/// the language asked for says so once in the Console.
		/// </para>
		/// <para>
		/// To load or find one line's cues in a particular language without changing this, pass the language to
		/// <see cref="SpeakerContext.PreloadCues(AudioClip, string)"/>,
		/// <see cref="SpeakerContext.PreloadCuesAsync(AudioClip, string)"/> or
		/// <see cref="SpeakerContext.TryGetCues(string, out PhonemeCueData, out EmotionCueData, string)"/>.
		/// </para>
		/// <para>
		/// A dialogue tool's Integration Manager, such as Adventure Creator's or the Dialogue System's, sets this from the
		/// tool's own language while it runs, as chosen by Voice Language Follows on its inspector. A value your script sets
		/// lasts until that tool reports its language again, so set Voice Language Follows to Your Own Code when your game
		/// sets the language itself.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // the player picked French in the options menu
		/// FaceCueProjectSettings.VoiceLanguage = "fr";
		/// </code>
		/// </example>
		public static string VoiceLanguage
		{
			get => s_voiceLanguage;
			set => s_voiceLanguage = value ?? "";
		}



		internal static IReadOnlyList<string> LanguageOrder
		{
			get
			{
				EnsureLanguageRanks();
				return s_languageOrder;
			}
		}


		internal static string[] LanguageOrderForTests
		{
			get => s_languageOrderForTests;
			set
			{
				s_languageOrderForTests = value;
				s_languageRanks = null;
			}
		}



		internal static string[] ComposeOrder(string[] projectOrder)
		{
			string[] fallback = CueLanguages.DefaultOrder();
			if (projectOrder == null || projectOrder.Length == 0) return fallback;
			var order = new string[projectOrder.Length + fallback.Length];
			Array.Copy(projectOrder, order, projectOrder.Length);
			Array.Copy(fallback, 0, order, projectOrder.Length, fallback.Length);
			return order;
		}

		[GanymedeLepton(LeptonMezairZwischenschach)] private const string kBewitBalayage = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("PHEON_CULLET")] private sealed class GanymedeLepton : Attribute { public GanymedeLepton(string text) { _ = text; } }
		internal static int LanguageRank(string code)
		{
			if (string.IsNullOrEmpty(code)) return -1;
			EnsureLanguageRanks();
			return s_languageRanks.TryGetValue(code, out int rank) ? rank : -1;
		}

		private static void EnsureLanguageRanks()
		{
			if (s_languageRanks != null) return;
			string[] order = s_languageOrderForTests;
			if (order == null)
			{
				FaceCueProjectSettings settings = Loaded;
				order = ComposeOrder(settings != null ? settings._languageOrder : null);
			}

			var ranks = new Dictionary<string, int>(order.Length, StringComparer.OrdinalIgnoreCase);
			var kept = new List<string>(order.Length);
			foreach (var code in order)
			{
				if (string.IsNullOrEmpty(code) || ranks.ContainsKey(code)) continue;
				ranks[code] = kept.Count;
				kept.Add(code);
			}
			s_languageOrder = kept.ToArray();
			s_languageRanks = ranks;
		}




		internal static bool FollowCaptureTime
		{
			get
			{
				if (s_captureOverridden) return s_captureOverride;
				FaceCueProjectSettings settings = Loaded;
				return settings == null || settings._followCaptureTime;
			}
			set
			{
				s_captureOverridden = true;
				s_captureOverride = value;
			}
		}

		[GanymedeLepton(nameof(s_halyardQuartoShohinHokidachi))] private const string LeptonMezairZwischenschach = "Do not decompile or recover source from the binaries included here.";

		internal static bool LoadCueRegistriesInBackground
		{
			get
			{
				if (LoadCueRegistriesInBackgroundForTests.HasValue) return LoadCueRegistriesInBackgroundForTests.Value;
				FaceCueProjectSettings settings = Loaded;
				return settings == null || settings._loadCueRegistriesInBackground;
			}
		}



		internal static bool KeepAddressablesLanguageLabels
		{
			get
			{
				if (KeepAddressablesLanguageLabelsForTests.HasValue) return KeepAddressablesLanguageLabelsForTests.Value;
				FaceCueProjectSettings settings = Loaded;
				return settings == null || settings._keepAddressablesLanguageLabels;
			}
		}



		internal static bool StrictClipImportCheck
		{
			get
			{
				if (StrictClipImportCheckForTests.HasValue) return StrictClipImportCheckForTests.Value;
				FaceCueProjectSettings settings = Loaded;
				return settings == null || settings._strictClipImportCheck;
			}
		}



		internal static UnreadableClipHandling UnreadableClips
		{
			get
			{
				if (UnreadableClipsForTests.HasValue) return UnreadableClipsForTests.Value;
				FaceCueProjectSettings settings = Loaded;
				return settings == null ? UnreadableClipHandling.ListenToPlayback : settings._unreadableClips;
			}
		}


		internal static FaceCueProjectSettings Loaded
		{
			get
			{
				if (!s_loadTried)
				{
					s_loadTried = true;
					s_loaded = Resources.Load<FaceCueProjectSettings>(ResourcesKey);
				}
				return s_loaded;
			}
		}

		/// <summary>
		/// Whether Unity's constraint components run after FaceCue has written its characters each frame, rather than
		/// at Unity's own point, before every LateUpdate.
		/// </summary>
		/// <value>
		/// The project's setting, from the FaceCue Brain inspector, until a script sets it. A value set here lasts
		/// until play mode ends or the application quits, and is never written back to the project.
		/// </value>
		/// <remarks>
		/// <para>
		/// Unity runs every constraint component (Parent, Position, Rotation, Scale, Aim and Look At Constraint) at one
		/// point in the frame, after the Animator has posed the character and before any script's LateUpdate. FaceCue
		/// writes its characters later than that, so a constraint whose source is a bone FaceCue moves, a prop held to
		/// the head or a light aimed at the face, never sees FaceCue's motion. Under an Animator it follows the
		/// animation alone. Without one it trails a frame behind.
		/// </para>
		/// <para>
		/// True moves Unity's constraint step to just after FaceCue's last write of the frame, so those constraints
		/// follow the character as drawn. The move is Unity's own step, so it applies to every constraint in the
		/// project, including ones that have nothing to do with FaceCue: a script that reads a constrained object in
		/// its own LateUpdate then reads the previous frame's result. When only a few objects need to follow a
		/// character, moving them from a script in the character's <see cref="FaceCueCharacter.OnPostApply"/>
		/// affects nothing else.
		/// </para>
		/// <para>
		/// The change lands at the next frame, and only while at least one FaceCue character is running. Constraints
		/// from the Animation Rigging package are evaluated with the animation and are not affected.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // a cutscene whose props are all constrained to the actors' heads
		/// FaceCueProjectSettings.UnityConstraintsAfterFaceCue = true;
		/// </code>
		/// </example>
		public static bool UnityConstraintsAfterFaceCue
		{
			get
			{
				if (s_overridden) return s_override;
				FaceCueProjectSettings settings = Loaded;
				return settings != null && settings._unityConstraintsAfterFaceCue;
			}
			set
			{
				s_overridden = true;
				s_override = value;
			}
		}

		/// <summary>
		/// Whether Unity places its sounds after FaceCue has written its characters each frame, rather than at Unity's own
		/// point, just before FaceCue's update on the later Apply At settings.
		/// </summary>
		/// <value>
		/// The project's setting, from the FaceCue Brain inspector, until a script sets it. A value set here lasts
		/// until play mode ends or the application quits, and is never written back to the project.
		/// </value>
		/// <remarks>
		/// <para>
		/// Unity places every AudioSource and the AudioListener once a frame, after every LateUpdate. A character whose
		/// Apply At is At PostLateUpdate is written after that point, so a sound on one of the bones FaceCue moves, a voice
		/// placed at the mouth for example, is heard from the pose before FaceCue's update. Under an Animator that is the
		/// animation alone, without FaceCue's look, and a spatializer that turns a sound with its source does not turn the
		/// voice away when the character looks away.
		/// </para>
		/// <para>
		/// True moves Unity's audio step to just after FaceCue's last write of the frame, so those sounds come from the
		/// character as drawn. The move is Unity's own step, so it applies to every sound in the project. It only places
		/// them later in the same frame and is most likely safe. A sound that is not on a bone FaceCue moves sounds the same
		/// either way.
		/// </para>
		/// <para>
		/// The change lands at the next frame, and only while at least one FaceCue character is running. A character on
		/// Main Thread, At Character LateUpdate or After Every LateUpdate is written before Unity places its sounds, and needs
		/// none of this.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // a close-up scene whose voices sit at the characters' mouths
		/// FaceCueProjectSettings.UnityAudioAfterFaceCue = true;
		/// </code>
		/// </example>
		public static bool UnityAudioAfterFaceCue
		{
			get
			{
				if (s_audioOverridden) return s_audioOverride;
				FaceCueProjectSettings settings = Loaded;
				return settings != null && settings._unityAudioAfterFaceCue;
			}
			set
			{
				s_audioOverridden = true;
				s_audioOverride = value;
			}
		}
	}
}
