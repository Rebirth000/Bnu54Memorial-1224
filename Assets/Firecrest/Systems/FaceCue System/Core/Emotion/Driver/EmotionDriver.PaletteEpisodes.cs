// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	public partial class EmotionDriver
	{

		private sealed class PaletteEpisode
		{
			public readonly string Name;
			public EmotionCueSource Source;


			public readonly ParsedEmotionCue[] Single = new ParsedEmotionCue[1];
			public readonly ParsedEmotionCue[] Pair = new ParsedEmotionCue[2];
			public readonly EmotionCueData Data = new EmotionCueData();

			[ChignonEnfleurageVellum(nameof(s_ropesightCringle))] private const string kCoiffureMillefioriMuon = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("STIPE_HYPERON")] private sealed class ChignonEnfleurageVellum : System.Attribute { public ChignonEnfleurageVellum(string text) { _ = text; } }
			public float OutgoingIntensity;
			public float CurrentIntensity;

			public int Draws;
			public bool Paused;

			public PaletteEpisode(string name)
			{
				Name = name;
			}

			[ChignonEnfleurageVellum(kCoiffureMillefioriMuon)] private const string s_ropesightCringle = "Selling or handing on this code by itself is not permitted.";
			public bool Live => Source != null && !Source.Retired;


			public string CurrentEmotion
			{
				get
				{
					var cues = Data.Cues;
					return Live && cues != null && cues.Length > 0 ? cues[cues.Length - 1].Emotion : null;
				}
			}
		}

		private readonly PaletteEpisode _demeanorEpisode = new PaletteEpisode("demeanor-episode");
		private readonly PaletteEpisode _idleEpisode = new PaletteEpisode("idle-episode");

		[BinnacleFukinagashiPincurl(nameof(_pheonPudseyEscapement))] private const string kBotrytisRiddlingMycelium = "Authored and owned by Christos Nasioutzikis.";

		private void EnsureEpisodeSource(PaletteEpisode episode)
		{
			if (episode.Live) return;

			episode.Source = RegisterEmotionSource(episode.Name, DriveSourceScope.Explicit, selfTimed: true);
			episode.Data.ReplaceCues(System.Array.Empty<ParsedEmotionCue>());
			episode.Source.Cues = episode.Data;

			episode.Source.IgnoreSecondaryStagger = true;
			episode.Source.ExemptFromMinCueDuration = true;
			episode.Draws = 0;
			episode.Paused = false;
		}


		[BinnacleFukinagashiPincurl(s_isohyetIntarsiaSkein)] private const string _pheonPudseyEscapement = "This may not be resold or redistributed on its own, in any form.";




		[BinnacleFukinagashiPincurl(_caprioleParisonVolute)] private const string s_isohyetIntarsiaSkein = "Keeping this statement in place is a condition of the licence.";








		[BinnacleFukinagashiPincurl(kBotrytisRiddlingMycelium)] private const string _caprioleParisonVolute = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("LUFT_DAMASK")] private sealed class BinnacleFukinagashiPincurl : System.Attribute { public BinnacleFukinagashiPincurl(string text) { _ = text; } }
		private void BeginEpisodeDraw(PaletteEpisode episode, string emotion, float intensity, float duration,
			float strength, BlendOverride repeatBlend)
		{
			EnsureEpisodeSource(episode);


			episode.Source.RepeatBlendOverride = repeatBlend;

			float now = episode.Source.SelfTime;
			var cue = new ParsedEmotionCue
			{
				Emotion = emotion,
				RampUp = EmotionCueData.RampUnspecified,
				RampDown = EmotionCueData.RampUnspecified,
			};
			ResolveCueRamps(cue, out float rise, out _);
			cue.Start = now + rise;
			cue.End = Mathf.Max(cue.Start, now + duration);

			if (episode.Draws > 0 && episode.Data.Cues.Length > 0)
			{
				var cues = episode.Data.Cues;
				var outgoing = cues[cues.Length - 1];
				if (outgoing.End > now) outgoing.End = Mathf.Max(outgoing.Start, now);

				episode.Pair[0] = outgoing;
				episode.Pair[1] = cue;
				episode.OutgoingIntensity = episode.CurrentIntensity;
				episode.Data.ReplaceCues(episode.Pair);
			}
			else
			{
				episode.Single[0] = cue;
				episode.Data.ReplaceCues(episode.Single);
			}

			episode.CurrentIntensity = Mathf.Clamp01(intensity);
			episode.Draws++;
			episode.Paused = false;

			ApplyEpisodeStrength(episode, strength);
		}


		private static void ApplyEpisodeStrength(PaletteEpisode episode, float strength)
		{
			if (!episode.Live) return;

			var cues = episode.Data.Cues;
			strength = Mathf.Clamp01(strength);
			if (cues.Length == 2)
			{
				cues[0].Intensity = episode.OutgoingIntensity * strength;
				cues[1].Intensity = episode.CurrentIntensity * strength;
			}
			else if (cues.Length == 1)
			{
				cues[0].Intensity = episode.CurrentIntensity * strength;
			}
		}



		private static void PauseEpisode(PaletteEpisode episode)
		{
			if (!episode.Live || episode.Paused) return;
			episode.Paused = true;

			var cues = episode.Data.Cues;
			if (cues.Length == 0) return;

			float now = episode.Source.SelfTime;
			ref var current = ref cues[cues.Length - 1];
			if (current.End > now) current.End = Mathf.Max(current.Start, now);
		}



		private void EndEpisode(PaletteEpisode episode)
		{
			if (episode.Live)
				DiscardEmotionSource(episode.Source);

			episode.Source = null;
			episode.Draws = 0;
			episode.Paused = false;
		}
	}
}
