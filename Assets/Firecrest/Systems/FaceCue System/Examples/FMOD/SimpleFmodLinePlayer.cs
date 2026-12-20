// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
// =====================================================================
//  EXAMPLE / SAMPLE IMPLEMENTATION
// =====================================================================
//
// This script is a worked example of playing lines through the FaceCue
// FMOD Bridge. Put it on a character that has the bridge, fill in a line,
// and press the buttons in its inspector while the game runs. Each button
// calls one of the public methods below, so this file shows exactly what
// a button does. Your own scripts, or a UI Button's On Click, can call the
// same methods.
//
// An FMOD project holds its lines in one of two ways, and each has its call:
//   - one dialogue event that plays the lines of an audio table: the bridge
//     plays the line itself, with Speak and the line's key
//   - one event per line, each playing its own sound: your game plays the
//     event, and the bridge follows it, with Follow and nothing else
//
// Either way the character finds the line's cues by the name of the audio
// file its voice plays. The first gives the character more to work with:
// it follows how the voice sounds as well as the baked cues.
//
// =====================================================================

// FMOD for Unity's own types only exist once it is in the project
#if FACECUE_FMOD
using FMOD.Studio;
using FMODUnity;
using Firecrest.Systems.FaceCue.Integrations.Fmod;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Examples
{
	/// <summary>
	/// Plays FMOD lines on a FaceCue character through its FaceCue FMOD Bridge, from the inspector, a UI Button or
	/// your own code.
	/// </summary>
	/// <remarks>
	/// Add it to a character that has a FaceCue FMOD Bridge. <see cref="SpeakLine()"/> plays a line of an FMOD audio
	/// table through the bridge's Dialogue Event. <see cref="PlayAndFollow"/> plays an event that carries one line
	/// and has the character follow it.
	/// </remarks>
	[AddComponentMenu("FaceCue/Integrations/Simple FMOD Line Player (Example)")]
	public class SimpleFmodLinePlayer : MonoBehaviour
	{
		[Tooltip("The bridge that plays the lines. Leave it empty to use the one on this character.")]
		public FaceCueFmodBridge bridge;

		// [LineKey] adds a button beside the field that picks the line from the FMOD project
		[Tooltip("The key of a line in an FMOD audio table. Speak Line plays it through the bridge's Dialogue Event.")]
		[LineKey]
		public string lineKey;

		[Tooltip("An event that plays one line with a sound of its own. Play And Follow starts it and has the " +
		         "character follow it, finding the line's cues by the audio file it plays.")]
		public EventReference lineEvent;

		// the event Play And Follow started, kept so Stop Line can stop it too
		private EventInstance _followedEvent;

		private void Start()
		{
			if (bridge == null) bridge = GetComponentInParent<FaceCueFmodBridge>();
			if (bridge == null)
			{
				Debug.LogWarning("[FaceCue] FMOD Line Player Has No Bridge on {" + gameObject.name + "}.\n\n" +
				                 "Its buttons play lines through a FaceCue FMOD Bridge, and none is on this object or " +
				                 "above it. Add the bridge to the character, or assign one.", this);
			}
		}

		/// <summary>
		/// Plays the line in <see cref="lineKey"/> through the bridge.
		/// </summary>
		public void SpeakLine()
		{
			SpeakLine(lineKey);
		}

		/// <summary>
		/// Plays a line of an FMOD audio table through the bridge's Dialogue Event, and has the character speak it.
		/// </summary>
		/// <param name="key">The line's key in the audio table.</param>
		public void SpeakLine(string key)
		{
			if (bridge == null) return;
			StopFollowedEvent();

			// one call: the bridge plays the line, finds its cues and keeps the character on the voice
			bridge.Speak(key);
		}

		/// <summary>
		/// Starts <see cref="lineEvent"/> on this character and has the character follow it.
		/// </summary>
		/// <remarks>
		/// This is what a game does when it plays its own events: it starts the event as usual, then hands it to
		/// the bridge.
		/// </remarks>
		public void PlayAndFollow()
		{
			if (bridge == null) return;
			if (lineEvent.IsNull)
			{
				Debug.LogWarning("[FaceCue] FMOD Line Player Has No Line Event on {" + gameObject.name + "}.\n\n" +
				                 "Play And Follow starts the event in Line Event, and none is assigned. Pick an event " +
				                 "that plays one line.", this);
				return;
			}
			StopFollowedEvent();

			// FMOD's usual way to play an event from the character, so a 3D event is heard from it
			_followedEvent = RuntimeManager.CreateInstance(lineEvent);
			RuntimeManager.AttachInstanceToGameObject(_followedEvent, gameObject);
			_followedEvent.start();

			// no name needed: the bridge finds the line's cues by the audio file the event plays
			bridge.Follow(_followedEvent);

			// FMOD keeps a released event until it has finished playing, and the bridge follows it until then
			_followedEvent.release();
		}

		/// <summary>
		/// Stops the line that is playing, whichever button started it.
		/// </summary>
		public void StopLine()
		{
			if (bridge == null) return;

			// the bridge stops a line it played itself. an event it only follows is left to the game, so stop that here
			bridge.Stop();
			StopFollowedEvent();
		}

		/// <summary>
		/// Loads the cues of the line in <see cref="lineKey"/> ahead of time, so it starts with its cues in place.
		/// </summary>
		public void PreloadLine()
		{
			if (bridge == null) return;
			bridge.Preload(lineKey);
		}

		private void StopFollowedEvent()
		{
			if (!_followedEvent.isValid()) return;
			// FMOD for Unity has a STOP_MODE of its own, so name FMOD's in full
			_followedEvent.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			_followedEvent.clearHandle();
		}
	}
}
#endif
