// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	/// <summary>
	/// Entry points for telling FaceCue about the audio clips a game plays.
	/// </summary>
	public static class FaceCueAudio
	{
		private static readonly ClipIdOverrides s_clipIdOverrides = new ClipIdOverrides();

		[AscusIkatCatersMews(s_sclerotiumStyraxTaffrail)] private const string PirouettePion = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		internal static ClipIdOverrides ClipIdOverrides => s_clipIdOverrides;

		[AscusIkatCatersMews(PirouettePion)] private const string s_sclerotiumStyraxTaffrail = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("ZWISCHENSCHACH_REMONTOIRE_VELLUM")] private sealed class AscusIkatCatersMews : System.Attribute { public AscusIkatCatersMews(string text) { _ = text; } }
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForPlaySession() => s_clipIdOverrides.Clear();

		/// <summary>
		/// Makes every character find a clip's cues under <paramref name="clipId"/> instead of the clip's own name. For
		/// an integration that knows which line a clip is before it knows which character will speak it.
		/// </summary>
		/// <param name="clip">The clip to give the clip ID to. Null, or a destroyed clip, is ignored.</param>
		/// <param name="clipId">The clip ID to find the clip's cues under, the name its cue files were baked under. Null
		/// or empty releases the override, the same as <see cref="ReleaseClipIdOverride"/>.</param>
		/// <remarks>
		/// <para>
		/// Works like <see cref="SpeakerContext.SetClipIdOverride"/> for every character at once: a line played on the
		/// clip, a Timeline clip playing it and a preload of it all find the cues under this clip ID. An override set on
		/// one character with <see cref="SpeakerContext.SetClipIdOverride"/> wins over this one for that character.
		/// </para>
		/// <para>
		/// Set it before the clip plays or is preloaded. A line already playing keeps the cues it started with, and the
		/// clip's next line uses the new clip ID. Calling it again replaces the clip ID. The override lasts until it is
		/// released, or until play mode ends in the editor or the player quits, and it never keeps the clip loaded. Call
		/// it from the main thread.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // the voice loader handed back a copy named after the line's number
		/// FaceCueAudio.SetClipIdOverride(loadedClip, "intro_01");
		/// </code>
		/// </example>
		/// <seealso cref="ReleaseClipIdOverride"/>
		/// <seealso cref="SpeakerContext.SetClipIdOverride"/>
		public static void SetClipIdOverride(AudioClip clip, string clipId) => s_clipIdOverrides.Set(clip, clipId);

		/// <summary>
		/// Gives a clip back its ordinary lookup for every character, ending an override set with
		/// <see cref="SetClipIdOverride"/>.
		/// </summary>
		/// <param name="clip">The clip whose override ends. Null, a destroyed clip, or a clip with no override is
		/// ignored.</param>
		/// <remarks>
		/// Characters then find the clip's cues under the clip's own name, except a character holding an override of
		/// its own for the clip, set with <see cref="SpeakerContext.SetClipIdOverride"/>. A line already playing keeps its
		/// cues. Call it from the main thread.
		/// </remarks>
		/// <seealso cref="SetClipIdOverride"/>
		public static void ReleaseClipIdOverride(AudioClip clip) => s_clipIdOverrides.Release(clip);

		/// <summary>
		/// Tells FaceCue that a clip made or downloaded at runtime can't be read from script, so FaceCue never tries
		/// to read it.
		/// </summary>
		/// <param name="clip">The clip to mark. Null is ignored.</param>
		/// <remarks>
		/// <para>Use it for a clip that streams as it plays: one made with <c>AudioClip.Create</c> and <c>stream</c>
		/// set, or one downloaded with <c>streamAudio</c> set. Unity can't hand such a clip's samples to a script, even
		/// though the clip reports itself as Decompress On Load, and FaceCue can only find that out by trying, which
		/// makes Unity log an error for each new clip. Call this before the clip plays and the error never
		/// appears.</para>
		/// <para>A download kept compressed can be read or not depending on its format. FaceCue tries it, and one that
		/// can't be read logs Unity's error once and is then handled as unreadable. A game that knows its compressed
		/// downloads can't be read may mark them too. Never mark a clip that can be read.</para>
		/// <para>From then on the clip is handled as the project's Unreadable Clips setting says for any clip that
		/// can't be read: Live Viseme and Live Amplitude follow the sound as it plays, or the line moves on down the
		/// Fallback Chain. A line on a marked clip in the character's own Speech Mode logs no Speech Follows Playback
		/// warning, since the game asked for it.</para>
		/// <para>A WebGL player can't follow a sound as it plays, so there a marked clip has no live mode left and the
		/// line moves on down the Fallback Chain. In a WebGL build, make or download each clip whole instead, with no
		/// streaming and no compression.</para>
		/// <para>The mark lasts for that clip until play mode ends in the editor, or until the player quits. A clip
		/// FaceCue can read lets the mouth lead the sound slightly, the way speech does, so make or download clips
		/// whole wherever the game allows it, and keep this call for the ones that must stream.</para>
		/// </remarks>
		/// <example>
		/// <code>
		/// var clip = AudioClip.Create("line", sampleCount, 1, 24000, true, OnAudioRead, OnAudioSetPosition);
		/// FaceCueAudio.TreatAsUnreadable(clip);
		/// voice.clip = clip;
		/// voice.Play();
		/// </code>
		/// </example>
		public static void TreatAsUnreadable(AudioClip clip) => AudioClipReadability.MarkUnreadable(clip);
	}
}
