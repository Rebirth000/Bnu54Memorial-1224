// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Globalization;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




	internal static class FaceCueEmotionClipRecording
	{
		private const string CueListHeader = "Emotion cues in this file:";
		private const string EmptyFileTooltip = "This file holds no emotion cues, so the clip plays nothing.";
		private const string UnreadableError =
			"This file can't be read as emotion cues, so the clip plays nothing. Use the emotion .json the " +
			"baker writes beside a line.";
		private const string NothingKnownError =
			"None of the emotions in this file are in the character's emotion library, so the clip plays " +
			"nothing. Check the file's emotion names against the library.";
		private const string OneDropped =
			"One entry names an emotion the character's emotion library doesn't have, so it is left out.";
		private const string ManyDropped =
			" entries name emotions the character's emotion library doesn't have, so they are left out.";

		private static readonly string[] CountWords =
			{ "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };


		internal enum State
		{

			NoFile,


			Unreadable,


			Empty,


			NothingKnown,


			Ready,
		}




		internal readonly struct Cue
		{

			internal readonly string Emotion;


			internal readonly float Start;


			internal readonly float End;


			internal readonly float RampUp;


			internal readonly float RampDown;


			internal readonly float Intensity;


			internal readonly Color Color;


			internal readonly FaceCueEmotionClipShape.Part[] Parts;

			internal Cue(string emotion, float start, float end, float rampUp, float rampDown,
				float intensity, Color color, FaceCueEmotionClipShape.Part[] parts)
			{
				Emotion = emotion;
				Start = start;
				End = end;
				RampUp = rampUp;
				RampDown = rampDown;
				Intensity = intensity;
				Color = color;
				Parts = parts ?? System.Array.Empty<FaceCueEmotionClipShape.Part>();
			}


			internal float FootStart => Start - RampUp;


			internal float FootEnd => End + RampDown;
		}


		internal sealed class Recording
		{

			internal State State;


			internal Cue[] Cues = System.Array.Empty<Cue>();


			internal int Dropped;


			internal bool IsStandIn;


			internal bool Overshoots;


			internal string Tooltip = string.Empty;


			internal string ErrorText;
		}














		internal static Recording Resolve(FaceCueEmotionClip asset, EmotionDriver driver,
			EmotionLibrary library = null)
		{
			var recording = new Recording { IsStandIn = driver == null };

			TextAsset file = asset.EmotionJson;
			if (file == null)
			{
				recording.State = State.NoFile;
				return recording;
			}

			library ??= FaceCueEmotionClipShape.ResolveLibrary(driver);

			string json = file.text;
			EmotionCueData data = EmotionCueData.Load(json, library, false, out _, out bool[] dropped);

			for (int i = 0; i < dropped.Length; i++)
				if (dropped[i]) recording.Dropped++;

			if (data == null || data.Cues == null || data.Cues.Length == 0)
			{
				recording.State = ClassifyUnplayable(json, dropped);
				FillText(recording);
				return recording;
			}

			float defaultUp = driver != null ? driver.DefaultRampUp : 0f;
			float defaultDown = driver != null ? driver.DefaultRampDown : 0f;
			Color fallback = FaceCueEditorDrawers.Themer.EmotionFallbackColor;

			var cues = new Cue[data.Cues.Length];
			for (int i = 0; i < cues.Length; i++)
			{
				ParsedEmotionCue parsed = data.Cues[i];
				EnvelopeComputer.ResolveCueRamps(parsed, library, defaultUp, defaultDown,
					out float rampUp, out float rampDown);


				rampUp = Mathf.Min(rampUp, Mathf.Max(0f, parsed.Start));


				var parts = FaceCueEmotionClipShape.ResolveParts(parsed, library, driver, false, false);
				for (int p = 0; p < parts.Length && !recording.Overshoots; p++)
				{
					recording.Overshoots = ExpressionEasing.LeavesUnitRange(parts[p].EasingUpName)
						|| ExpressionEasing.LeavesUnitRange(parts[p].EasingDownName);
				}

				cues[i] = new Cue(parsed.Emotion, parsed.Start, parsed.End, rampUp, rampDown,
					parsed.Intensity, library.TryGetColor(parsed.Emotion, out Color c) ? c : fallback, parts);
			}

			recording.State = State.Ready;
			recording.Cues = cues;
			FillText(recording);
			return recording;
		}



		private static State ClassifyUnplayable(string json, bool[] dropped)
		{
			if (dropped.Length > 0) return State.NothingKnown;

			try
			{
				var raw = JsonUtility.FromJson<EmotionCueDataRaw>(json);
				return raw != null && raw.cues != null ? State.Empty : State.Unreadable;
			}
			catch (System.Exception)
			{
				return State.Unreadable;
			}
		}

		private static void FillText(Recording recording)
		{
			switch (recording.State)
			{
				case State.Unreadable:
					recording.ErrorText = UnreadableError;
					return;
				case State.NothingKnown:
					recording.ErrorText = NothingKnownError;
					return;
				case State.Empty:
					recording.Tooltip = WithStandIn(EmptyFileTooltip, recording.IsStandIn);
					return;
				case State.Ready:
					recording.Tooltip = BuildCueList(recording);
					return;
			}
		}

		private static string BuildCueList(Recording recording)
		{
			var sb = new StringBuilder(CueListHeader);
			for (int i = 0; i < recording.Cues.Length; i++)
			{
				Cue cue = recording.Cues[i];
				sb.Append('\n').Append(cue.Emotion).Append(", ")
					.Append(Seconds(cue.Start)).Append(" to ").Append(Seconds(cue.End)).Append(" s");
			}

			if (recording.Dropped == 1)
				sb.Append("\n\n").Append(OneDropped);
			else if (recording.Dropped > 1)
				sb.Append("\n\n").Append(CountWord(recording.Dropped)).Append(ManyDropped);

			return WithStandIn(sb.ToString(), recording.IsStandIn);
		}

		private static string WithStandIn(string text, bool isStandIn) =>
			isStandIn ? text + "\n\n" + FaceCueEmotionClipTimelineEditor.StandInTooltip : text;


		private static string CountWord(int count) =>
			count < CountWords.Length ? CountWords[count] : count.ToString(CultureInfo.InvariantCulture);

		private static string Seconds(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}









	internal sealed class FaceCueEmotionClipRecordingImports : AssetPostprocessor
	{
		private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets,
			string[] movedAssets, string[] movedFromAssetPaths)
		{
			for (int i = 0; i < importedAssets.Length; i++)
			{
				if (!importedAssets[i].EndsWith(".json", System.StringComparison.OrdinalIgnoreCase)) continue;

				FaceCueEmotionClipShapeDrawer.InvalidateAll();
				KeptCueFiles.NoteImport();
				return;
			}
		}
	}
}
#endif
