// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Globalization;
using System.Text;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


	internal static class EmotionLayerReadoutText
	{

		internal enum LayerKind
		{

			ResidualMood,


			Idle,


			Demeanor,
		}

		private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;


		private const float HeldSeconds = 1e6f;
		private static readonly StringBuilder s_text = new StringBuilder(160);


		[LeptonEmboite(s_quireArchitrave)] private const string s_hokidachiRenversArcturus = "Do not reverse engineer the compiled assemblies that come with this.";



		public static string Drive(EmotionLayerReadout readout)
		{
			switch (readout.Drive)
			{
				case EmotionDriveCondition.Running:
					return null;
				case EmotionDriveCondition.SwitchedOff:
					return "Emotion is switched off on this character.";
				case EmotionDriveCondition.NoExpressionRigMap:
					return "Nothing can play. No Layered Emotion Rig Map is assigned.";
				case EmotionDriveCondition.NoSolidEmotionRigMap:
					return "Nothing can play. No Solid Emotion Rig Map is assigned.";
				case EmotionDriveCondition.NoLibrary:
					return "Nothing can play. No emotion library is loaded.";
				case EmotionDriveCondition.NotBuilt:
					return "Nothing can play yet. Emotion has not started on this character.";
				case EmotionDriveCondition.NotStepping:
					switch (readout.DriveReason)
					{
						case EmotionLayerReason.BrainFrozen:
							return "Not updating. The character is frozen.";
						case EmotionLayerReason.BrainNotStepping:
							return "Not updating. Emotion is paused on this character.";
						default:
							return "Not updating.";
					}
				default:
					return null;
			}
		}







		public static string Layer(in EmotionLayerState state, LayerKind kind)
		{
			var text = s_text;
			text.Clear();

			switch (state.Phase)
			{
				case EmotionLayerPhase.Off:
					return state.Reason == EmotionLayerReason.SwitchedOff ? "Switched off" : "Off";

				case EmotionLayerPhase.Unavailable:
					return state.Reason == EmotionLayerReason.NoPaletteEmotions
						? "Can't play. Its palette has no emotion this character can show."
						: "Can't play. Emotion is not running.";

				case EmotionLayerPhase.Waiting:
					AppendWaiting(text, state);
					return text.ToString();

				case EmotionLayerPhase.FadingIn:
					text.Append("Fading in");
					break;

				case EmotionLayerPhase.Playing:
					text.Append("Playing");
					break;

				case EmotionLayerPhase.Paused:
					text.Append("Paused");
					AppendPauseReason(text, state.Reason);
					break;

				case EmotionLayerPhase.FadingOut:
					text.Append("Fading out");
					break;
			}

			if (state.Emotion != null)
			{
				text.Append(", ").Append(state.Emotion);
				if (!float.IsNaN(state.Strength)) text.Append(' ').Append(Percent(state.Strength));
			}

			if (state.NotReachingFace)
				text.Append(", not reaching the face");
			else if (state.ExpressionsReached == 0)
				text.Append(", reaches none of its expressions");

			if (state.Phase == EmotionLayerPhase.FadingOut)
			{
				if (!float.IsNaN(state.FadeRemaining))
					text.Append(", ").Append(Seconds(state.FadeRemaining)).Append(" left");
				AppendFadeOutReason(text, state);
			}
			else if (state.Phase == EmotionLayerPhase.FadingIn || state.Phase == EmotionLayerPhase.Playing)
			{
				if (!float.IsNaN(state.NextChangeIn))
				{
					text.Append(kind == LayerKind.ResidualMood ? ", next variation" : ", next draw");
					if (state.NextChangeIn > 0f) text.Append(" in ").Append(Seconds(state.NextChangeIn));
					else text.Append(" due");
				}

				if (!float.IsNaN(state.TimeoutIn))
					text.Append(", times out in ").Append(Seconds(Mathf.Max(0f, state.TimeoutIn)));
			}

			return text.ToString();
		}



		public static string SourceLabel(in EmotionSourceState source)
		{
			switch (source.Kind)
			{
				case EmotionSourceKind.Line: return "Line";
				case EmotionSourceKind.OneShot: return "Emotion";
				default: return "Emotion Cues";
			}
		}






		public static string Source(in EmotionSourceState source)
		{
			var text = s_text;
			text.Clear();


			if (source.Kind != EmotionSourceKind.OneShot && !string.IsNullOrEmpty(source.Name))
				text.Append(source.Name).Append(": ");

			if (!source.HasCues)
			{
				text.Append("no emotion cues");
			}
			else if (source.Emotion == null)
			{
				text.Append("between emotions");
			}
			else
			{
				text.Append(source.Emotion).Append(' ').Append(Percent(source.Strength));


				if (!float.IsNaN(source.Remaining) && source.Remaining > HeldSeconds)
				{
					text.Append(", held");
				}
				else
				{
					if (!float.IsNaN(source.Progress)) text.Append(", ").Append(Percent(source.Progress)).Append(" through");
					if (!float.IsNaN(source.Remaining)) text.Append(", ").Append(Seconds(source.Remaining)).Append(" left");
				}
			}

			if (source.Releasing) text.Append(", releasing");
			return text.ToString();
		}






		public static string Channel(in EmotionOutputState channel)
		{
			if (!channel.Present) return "Not running";
			if (channel.Addressed == 0) return "Nothing";

			if (channel.Moving == 0)
			{
				return channel.Peak > 0f
					? Count(channel.Addressed) + ", all too faint to see"
					: Count(channel.Addressed) + ", all held at zero";
			}

			string shown = float.IsNaN(channel.PeakShown)
				? ""
				: ", face shows " + channel.PeakShown.ToString("0", Inv) + "%";
			return "Strongest " + channel.Peak.ToString("0", Inv) + "%" + shown + ", " +
			       channel.Moving.ToString(Inv) + " of " + Count(channel.Addressed) + " moving";
		}



		private const string WordPlaying = "Playing";
		private const string WordFadingIn = "Fading in";
		private const string WordFadingOut = "Fading out";
		private const string WordPaused = "Paused";
		private const string WordWaiting = "Waiting";
		private const string WordCantPlay = "Can't play";
		private const string WordOff = "Off";
		private const string WordReleasing = "Releasing";

		private const string NoteNoFace = "no face";
		private const string NoteNoExpressions = "no expressions";
		private const string NoteNoEmotions = "no emotions";
		private const string NoteEmotionOff = "emotion off";
		private const string NoteOtherDemeanor = "other demeanor";
		private const string NoteForLine = "for line";
		private const string NoteForDemeanor = "for demeanor";
		private const string NoteForResidualMood = "for residual mood";
		private const string NoteLinePlaying = "line playing";
		private const string NoteDemeanorPlaying = "demeanor playing";
		private const string NoteSwitchedOff = "switched off";
		private const string NotePreview = "editor preview";
		private const string NoteNewLine = "new line";
		private const string NoteEmotionClip = "emotion clip";
		private const string NoteEmotionFromCode = "emotion from code";
		private const string NoteTimedOut = "timed out";
		private const string NoteStateEnded = "state ended";
		private const string NoteNoCues = "no emotion cues";
		private const string NoteNotRunning = "not running";
		private const string NoteNothing = "nothing";


		public static readonly string[] StateWords =
			{ WordPlaying, WordFadingIn, WordFadingOut, WordPaused, WordWaiting, WordCantPlay, WordOff, WordReleasing };

		[LeptonEmboite(nameof(kZeitnotHadronCoursing))] private const string s_quireArchitrave = "A modified or repackaged version of this may not be distributed.";
		[LeptonEmboite(glissadeBinnacle)] private const string kZeitnotHadronCoursing = "Teaching an AI model from this material is not allowed without permission.";


		public static readonly string[] NoteSamples =
		{
			NoteNoFace, NoteNoExpressions, NoteNoEmotions, NoteEmotionOff, NoteOtherDemeanor, NoteForLine,
			NoteForDemeanor, NoteForResidualMood, NoteLinePlaying, NoteDemeanorPlaying, NoteSwitchedOff, NotePreview,
			NoteNewLine, NoteEmotionClip, NoteEmotionFromCode, NoteTimedOut, NoteStateEnded, NoteNoCues, NoteNotRunning,
			NoteNothing, "timeout 88.8 s",
			"888 of 888",
		};


		public static readonly string[] CountdownSamples = { "next 88.8 s", "88.8 s left", "next due", "held" };



		public static string PhaseWord(EmotionLayerPhase phase)
		{
			switch (phase)
			{
				case EmotionLayerPhase.Playing: return WordPlaying;
				case EmotionLayerPhase.FadingIn: return WordFadingIn;
				case EmotionLayerPhase.FadingOut: return WordFadingOut;
				case EmotionLayerPhase.Paused: return WordPaused;
				case EmotionLayerPhase.Waiting: return WordWaiting;
				case EmotionLayerPhase.Unavailable: return WordCantPlay;
				default: return WordOff;
			}
		}



		public static string SourceStateWord(in EmotionSourceState source) =>
			source.Releasing ? WordReleasing : WordPlaying;






		public static string Countdown(in EmotionLayerState state)
		{
			if (state.Phase == EmotionLayerPhase.FadingOut)
				return float.IsNaN(state.FadeRemaining) ? "" : Seconds(state.FadeRemaining) + " left";

			if ((state.Phase == EmotionLayerPhase.Playing || state.Phase == EmotionLayerPhase.FadingIn) &&
			    !float.IsNaN(state.NextChangeIn))
				return state.NextChangeIn > 0f ? "next " + Seconds(state.NextChangeIn) : "next due";

			return "";
		}



		public static string SourceCountdown(in EmotionSourceState source)
		{
			if (float.IsNaN(source.Remaining)) return "";
			return source.Remaining > HeldSeconds ? "held" : Seconds(source.Remaining) + " left";
		}




		[LeptonEmboite(s_hokidachiRenversArcturus)] private const string glissadeBinnacle = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("TYCHO_LAMELLA_TITTUMS")] private sealed class LeptonEmboite : System.Attribute { public LeptonEmboite(string text) { _ = text; } }

		public static string Note(in EmotionLayerState state)
		{
			if (state.NotReachingFace) return NoteNoFace;
			if (state.ExpressionsReached == 0) return NoteNoExpressions;

			switch (state.Phase)
			{
				case EmotionLayerPhase.Unavailable:
					return state.Reason == EmotionLayerReason.NoPaletteEmotions ? NoteNoEmotions : NoteEmotionOff;

				case EmotionLayerPhase.Waiting:
					return state.Reason == EmotionLayerReason.OtherDemeanorPlaying
						? NoteOtherDemeanor
						: FirstBlockerNote(state.Blockers);

				case EmotionLayerPhase.Paused:
					switch (state.Reason)
					{
						case EmotionLayerReason.LinePlaying:
						case EmotionLayerReason.LineStarted:
							return NoteLinePlaying;
						case EmotionLayerReason.DemeanorPlaying: return NoteDemeanorPlaying;
						case EmotionLayerReason.SwitchedOff: return NoteSwitchedOff;
						case EmotionLayerReason.EditorPreview: return NotePreview;
						default: return "";
					}

				case EmotionLayerPhase.FadingOut:
					switch (state.Reason)
					{
						case EmotionLayerReason.NewLine: return NoteNewLine;
						case EmotionLayerReason.EmotionClipStarted: return NoteEmotionClip;
						case EmotionLayerReason.EmotionFromCode: return NoteEmotionFromCode;
						case EmotionLayerReason.SilenceTimeout: return NoteTimedOut;
						case EmotionLayerReason.StateEnded: return NoteStateEnded;
						case EmotionLayerReason.SwitchedOff: return NoteSwitchedOff;
						default: return FirstBlockerNote(state.Blockers);
					}

				case EmotionLayerPhase.Playing:
				case EmotionLayerPhase.FadingIn:
					return float.IsNaN(state.TimeoutIn) ? "" : "timeout " + Seconds(Mathf.Max(0f, state.TimeoutIn));

				default:
					return "";
			}
		}



		public static string SourceNote(in EmotionSourceState source)
		{
			if (!source.HasCues) return NoteNoCues;
			return source.Kind == EmotionSourceKind.OneShot ? "" : source.Name ?? "";
		}



		public static string MovingCount(in EmotionOutputState channel)
		{
			if (!channel.Present) return NoteNotRunning;
			if (channel.Addressed == 0) return NoteNothing;
			return channel.Moving.ToString(Inv) + " of " + channel.Addressed.ToString(Inv);
		}

		private static string FirstBlockerNote(EmotionLayerBlockers blockers)
		{
			if ((blockers & EmotionLayerBlockers.Line) != 0) return NoteForLine;
			if ((blockers & EmotionLayerBlockers.Demeanor) != 0) return NoteForDemeanor;
			if ((blockers & EmotionLayerBlockers.ResidualMood) != 0) return NoteForResidualMood;
			return "";
		}

		private static void AppendWaiting(StringBuilder text, in EmotionLayerState state)
		{
			if (state.Reason == EmotionLayerReason.OtherDemeanorPlaying)
			{
				text.Append("Waiting, the other demeanor has the face");
				return;
			}

			var blockers = state.Blockers;
			if (blockers == EmotionLayerBlockers.None)
			{
				text.Append("Waiting to start");
				return;
			}

			text.Append("Waiting for ");
			AppendBlockers(text, blockers);
			text.Append(" to finish");
		}

		private static void AppendPauseReason(StringBuilder text, EmotionLayerReason reason)
		{
			switch (reason)
			{
				case EmotionLayerReason.LinePlaying: text.Append(" while a line plays"); break;
				case EmotionLayerReason.DemeanorPlaying: text.Append(" while a demeanor replaces it"); break;
				case EmotionLayerReason.SwitchedOff: text.Append(", switched off"); break;
				case EmotionLayerReason.EditorPreview: text.Append(" by the editor preview"); break;
				case EmotionLayerReason.LineStarted: text.Append(", a line started"); break;
			}
		}

		private static void AppendFadeOutReason(StringBuilder text, in EmotionLayerState state)
		{
			switch (state.Reason)
			{
				case EmotionLayerReason.NewLine:
					text.Append(", a new line started");
					return;
				case EmotionLayerReason.EmotionClipStarted:
					text.Append(", an emotion clip started");
					return;
				case EmotionLayerReason.EmotionFromCode:
					text.Append(", an emotion from code started");
					return;
				case EmotionLayerReason.SilenceTimeout:
					text.Append(", its silence timeout passed");
					return;
				case EmotionLayerReason.StateEnded:
					text.Append(", its state ended");
					return;
				case EmotionLayerReason.SwitchedOff:
					text.Append(", switched off");
					return;
			}

			if (state.Blockers != EmotionLayerBlockers.None)
			{
				text.Append(", making way for ");
				AppendBlockers(text, state.Blockers);
			}
		}

		private static void AppendBlockers(StringBuilder text, EmotionLayerBlockers blockers)
		{
			bool first = true;
			if ((blockers & EmotionLayerBlockers.Line) != 0) AppendItem(text, "a line", ref first);
			if ((blockers & EmotionLayerBlockers.Demeanor) != 0) AppendItem(text, "a demeanor", ref first);
			if ((blockers & EmotionLayerBlockers.ResidualMood) != 0) AppendItem(text, "residual mood", ref first);
		}

		private static void AppendItem(StringBuilder text, string item, ref bool first)
		{
			if (!first) text.Append(" and ");
			text.Append(item);
			first = false;
		}

		private static string Percent(float fraction) => (fraction * 100f).ToString("0", Inv) + "%";

		private static string Seconds(float seconds) => seconds.ToString("0.0", Inv) + " s";

		private static string Count(int shapes) => shapes.ToString(Inv) + (shapes == 1 ? " shape" : " shapes");
	}
}
