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






	/// <summary>
	/// One emotion in an emotion cue file: when it starts and ends, which emotion, and how
	/// strongly. The entry the baker writes, and <see cref="EmotionCueData.Load(string, bool)"/>
	/// reads.
	/// </summary>
	[Serializable]
	public struct EmotionCue
	{
		/// <summary>When the emotion begins, in seconds from the start of the clip.</summary>
		public float start;

		/// <summary>
		/// When the emotion ends, in seconds from the start of the clip. An end before the start
		/// is read as the start.
		/// </summary>
		public float end;

		/// <summary>
		/// The emotion's name: a main name or an alias the emotion library declares, matched without
		/// regard to case.
		/// </summary>
		public string emotion;

		/// <summary>How strongly the emotion is asked for, from 0 to 1.</summary>
		public float intensity;

		/// <summary>
		/// How long it takes to rise, in seconds. Leave it out, or set it to 0, for the emotion's
		/// own rise.
		/// </summary>
		public float rampUp;

		/// <summary>
		/// How long it takes to fall, in seconds. Leave it out, or set it to 0, for the emotion's
		/// own fall.
		/// </summary>
		public float rampDown;
	}

	/// <summary>
	/// An emotion cue file as written, before its cues are checked and sorted. Read a file with
	/// <see cref="EmotionCueData.Load(string, bool)"/> instead, which does both.
	/// </summary>
	[Serializable]
	public class EmotionCueDataRaw
	{
		/// <summary>The cues as the file lists them.</summary>
		public EmotionCue[] cues;
	}

	/// <summary>
	/// A line's emotion cues, read from an emotion cue file and ready to play, through
	/// <see cref="EmotionDriver.PlayEmotions"/> for example. The cues are sorted by start time,
	/// and may overlap.
	/// </summary>
	public class EmotionCueData
	{
		/// <summary>The cues, sorted by start time.</summary>
		public ParsedEmotionCue[] Cues { get; private set; }

		/// <summary>
		/// Reads the text of an emotion cue file into cue data you can play. For cues your game
		/// loads itself, from a file it fetches while it runs for example.
		/// </summary>
		/// <param name="json">The text of an emotion cue file.</param>
		/// <param name="verbose">True to report, in the Console, a file that cannot be read and how
		/// many cues were dropped for an empty name.</param>
		/// <returns>The cue data, or null when the text cannot be read or holds no cues.</returns>
		/// <remarks>
		/// Every emotion name is kept as written, and the character's Emotion driver matches the
		/// names against its library when it plays them, so a name the library does not declare
		/// plays nothing. To check the names as the file is read, pass the library to
		/// <see cref="Load(string, EmotionLibrary, bool)"/>.
		/// </remarks>
		public static EmotionCueData Load(string json, bool verbose = false)
		{
			return Load(json, null, verbose, out _, out _);
		}

		/// <summary>
		/// Reads the text of an emotion cue file into cue data, matching every emotion name against
		/// <paramref name="library"/> as it goes. A cue naming an emotion the library does not
		/// declare is dropped.
		/// </summary>
		/// <param name="json">The text of an emotion cue file.</param>
		/// <param name="library">The emotion library to match the names against. Each name comes
		/// back in the library's own spelling.</param>
		/// <param name="verbose">True to report, in the Console, a file that cannot be read and how
		/// many cues were dropped.</param>
		/// <returns>The cue data, or null when the text cannot be read or no cue is left.</returns>
		public static EmotionCueData Load(string json, EmotionLibrary library, bool verbose = false)
		{
			return Load(json, library, verbose, out _, out _);
		}

		/// <inheritdoc cref="Load(string, EmotionLibrary, bool, out int[], out bool[])"/>
		/// <remarks>
		/// Without a library, every name is kept as written, so nothing is dropped for being
		/// unknown, and the character's Emotion driver matches the names when it plays them. Pass
		/// the library wherever one is at hand, so an unknown name shows up as a dropped cue rather
		/// than as a cue that plays nothing.
		/// </remarks>
		public static EmotionCueData Load(string json, bool verbose,
			out int[] sourceIndices, out bool[] droppedAtLoad)
		{
			return Load(json, null, verbose, out sourceIndices, out droppedAtLoad);
		}

		/// <summary>
		/// Reads the text of an emotion cue file into cue data, and reports which entry in the file
		/// each cue came from and which entries were dropped. For an authoring tool that writes an
		/// edited cue back to the entry it came from.
		/// </summary>
		/// <param name="json">The text of an emotion cue file.</param>
		/// <param name="library">The emotion library to match the names against. Each name comes
		/// back in the library's own spelling, and a cue naming an emotion the library does not
		/// declare is dropped. Null keeps every name as written.</param>
		/// <param name="verbose">True to report, in the Console, a file that cannot be read and how
		/// many cues were dropped. The drops are reported through
		/// <paramref name="droppedAtLoad"/> either way.</param>
		/// <param name="sourceIndices">
		/// Receives, for each cue in <see cref="Cues"/> order, its index in the file's cue list, so
		/// <c>sourceIndices[i]</c> is the entry <c>Cues[i]</c> was read from. Empty when this
		/// returns null.
		/// </param>
		/// <param name="droppedAtLoad">
		/// Receives one entry per cue in the file, true where the cue was dropped because its
		/// emotion name was empty or not one <paramref name="library"/> declares. Reported even
		/// when every cue was dropped. Empty only when the file has no cue list.
		/// </param>
		/// <returns>The cue data sorted by start time, or null when the text cannot be read or no
		/// cue is left.</returns>
		/// <remarks>
		/// Both outputs are always set, a null return included, so they can be read without a
		/// check. A caller that only plays the cues uses one of the shorter overloads.
		/// </remarks>
		public static EmotionCueData Load(string json, EmotionLibrary library, bool verbose,
			out int[] sourceIndices, out bool[] droppedAtLoad)
		{

			sourceIndices = Array.Empty<int>();
			droppedAtLoad = Array.Empty<bool>();

			if (string.IsNullOrEmpty(json))
				return null;

			EmotionCueDataRaw raw;
			try
			{
				raw = JsonUtility.FromJson<EmotionCueDataRaw>(json);
			}
			catch (Exception e)
			{



				if (verbose)
					FaceCueConsole.Warning(
						"Emotion Cue File Could Not Be Read.",
						"The text is not a valid emotion cue file, so nothing in it plays. The reader reported " +
						FaceCueConsole.Value(e.Message) + ".",
						null);
				return null;
			}

			if (raw == null || raw.cues == null || raw.cues.Length == 0)
				return null;

			var parsed = new List<ParsedEmotionCue>(raw.cues.Length);
			var parsedSource = new List<int>(raw.cues.Length);
			bool[] dropped = new bool[raw.cues.Length];

			for (int i = 0; i < raw.cues.Length; i++)
			{
				var cue = raw.cues[i];




				string emotionName = EmotionVocabulary.Normalize(cue.emotion);
				if (emotionName != null && library != null)
					emotionName = library.TryResolveName(emotionName, out string resolved) ? resolved : null;
				if (emotionName == null)
				{
					dropped[i] = true;
					continue;
				}

				float end = Mathf.Max(cue.end, cue.start);



				float rampUp = cue.rampUp > 0f ? cue.rampUp : RampUnspecified;
				float rampDown = cue.rampDown > 0f ? cue.rampDown : RampUnspecified;

				parsed.Add(new ParsedEmotionCue
				{
					Start = cue.start,
					End = end,
					Emotion = emotionName,
					Intensity = Mathf.Clamp01(cue.intensity),
					RampUp = rampUp,
					RampDown = rampDown
				});
				parsedSource.Add(i);
			}






			droppedAtLoad = dropped;

			if (verbose && parsed.Count < raw.cues.Length)
				FaceCueConsole.Warning(
					"Emotion Cues Dropped: " + FaceCueConsole.Value(raw.cues.Length - parsed.Count) + " of " +
					FaceCueConsole.Value(raw.cues.Length) + ".",
					"These cues name no emotion, or an emotion the library does not declare, so they were left out " +
					"and play nothing. Check their names against the emotion library's main names and aliases.",
					null);

			if (parsed.Count == 0)
				return null;





			float[] starts = new float[parsed.Count];
			int[] order = new int[parsed.Count];
			for (int i = 0; i < order.Length; i++)
			{
				starts[i] = parsed[i].Start;
				order[i] = i;
			}

			Array.Sort(order, (a, b) =>
			{
				int byStart = starts[a].CompareTo(starts[b]);
				return byStart != 0 ? byStart : a.CompareTo(b);
			});

			var sorted = new ParsedEmotionCue[order.Length];
			int[] mapped = new int[order.Length];
			for (int i = 0; i < order.Length; i++)
			{
				sorted[i] = parsed[order[i]];
				mapped[i] = parsedSource[order[i]];
			}

			sourceIndices = mapped;

			return new EmotionCueData { Cues = sorted };
		}

		/// <summary>
		/// Sentinel value indicating that a ramp field was not specified in the cue JSON.
		/// The driver resolves unspecified values through the map default / global fallback chain.
		/// </summary>
		public const float RampUnspecified = -1f;



		[GunwaleColophonBunjin(nameof(s_zeitnotTenneHandstroke))] private const string s_yarnoverAcroterion = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";


		[GunwaleColophonBunjin(s_yarnoverAcroterion)] private const string s_zeitnotTenneHandstroke = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("SCUPPER_MIZZEN")] private sealed class GunwaleColophonBunjin : Attribute { public GunwaleColophonBunjin(string text) { _ = text; } }
		internal void ReplaceCues(ParsedEmotionCue[] cues)
		{
			Cues = cues ?? System.Array.Empty<ParsedEmotionCue>();
		}

		/// <summary>
		/// Resolves every cue's emotion name against <paramref name="library"/> in place, so the
		/// cues carry the library's spelling and the per-frame lookups hit.
		/// </summary>
		/// <param name="library">The library to resolve against. Null leaves the cues untouched.</param>
		/// <returns>How many cues name an emotion the library does not declare. Those keep their name and play nothing.</returns>
		/// <remarks>
		/// Idempotent, so cue data shared between characters or bound again after a reload can be
		/// resolved as often as needed. Data parsed with a library is already resolved, this is
		/// for data that arrived without one, such as a cue file the speaker loaded on its own.
		/// </remarks>
		public int ResolveNames(EmotionLibrary library)
		{
			if (library == null || Cues == null) return 0;

			int unresolved = 0;
			for (int i = 0; i < Cues.Length; i++)
			{
				if (library.TryResolveName(Cues[i].Emotion, out string resolved))
					Cues[i].Emotion = resolved;
				else
					unresolved++;
			}
			return unresolved;
		}
	}

	/// <summary>
	/// A cue entry with its emotion name normalized, and in the library's spelling once a
	/// library has resolved it.
	/// </summary>
	[Serializable]
	public struct ParsedEmotionCue
	{
		/// <summary>Start time in seconds from the beginning of the audio clip.</summary>
		public float Start;

		/// <summary>End time in seconds. Duration for the expression = End - Start.</summary>
		public float End;

		/// <summary>
		/// The emotion's name. A library main name once resolved, otherwise the name as authored
		/// and trimmed.
		/// </summary>
		public string Emotion;

		/// <summary>Intensity [0, 1].</summary>
		public float Intensity;

		/// <summary>
		/// Ramp-up time in seconds, or <see cref="EmotionCueData.RampUnspecified"/> if not set in the cue JSON.
		/// When unspecified, the driver resolves from map defaults or global fallback.
		/// </summary>
		public float RampUp;

		/// <summary>
		/// Ramp-down time in seconds, or <see cref="EmotionCueData.RampUnspecified"/> if not set in the cue JSON.
		/// When unspecified, the driver resolves from map defaults or global fallback.
		/// </summary>
		public float RampDown;

		/// <summary>Duration of this emotion range in seconds.</summary>
		public float Duration => End - Start;

		[MarblingBrocadeTressure(nameof(ChignonBallotadeVellum))] private const string kEscutcheonQuiff = "What you may do with this is set by the Unity Asset Store agreement.";



		[MarblingBrocadeTressure(nameof(basidiumArabesquePirouette))] private const string ChignonBallotadeVellum = "Leave these lines in place.";





		internal float AskedIntensity;

		[MarblingBrocadeTressure(kEscutcheonQuiff)] private const string basidiumArabesquePirouette = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("INTARSIA_GRATICULE")] private sealed class MarblingBrocadeTressure : Attribute { public MarblingBrocadeTressure(string text) { _ = text; } }



		internal float FeltIntensity => AskedIntensity > 0f ? AskedIntensity : Intensity;
	}
}
