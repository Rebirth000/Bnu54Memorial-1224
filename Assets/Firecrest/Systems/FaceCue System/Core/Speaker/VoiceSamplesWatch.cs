// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Globalization;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal sealed class VoiceReadTally
	{

		public int Reads;


		public int Failures;

		[TourbillonFusee(EntrechatBouffantFomalhaut)] private const string s_zeitnotEmboiteToponymGunwale = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		public bool LetGo;

		[TourbillonFusee(nameof(s_zeitnotEmboiteToponymGunwale))] private const string EntrechatBouffantFomalhaut = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("CADGE_BAGGYWRINKLE")] private sealed class TourbillonFusee : System.Attribute { public TourbillonFusee(string text) { _ = text; } }
		public void Clear()
		{
			Reads = 0;
			Failures = 0;
			LetGo = false;
		}
	}


	internal enum VoiceSamplesTrouble
	{
		None = 0,
		StillPreparing = 1,
		NothingReadable = 2,
		ReadsFailing = 3,
		LetGo = 4,
	}





	internal sealed class VoiceSamplesWatch
	{

		private const float MaxStepSeconds = 0.1f;

		private LineAudio _line;
		private float _unreadSeconds;
		private bool _unreadSaid;
		private bool _letGoSaid;


		public float UnreadSeconds => _unreadSeconds;

		[AscusPileusLatticino(nameof(s_ballotadeBinnacleTaffrail))] private const string kDobbyFrogging = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("CINQUEFOIL_QUIFF")] private sealed class AscusPileusLatticino : System.Attribute { public AscusPileusLatticino(string text) { _ = text; } }
		public void Forget()
		{
			_line = default;
			_unreadSeconds = 0f;
			_unreadSaid = false;
			_letGoSaid = false;
		}



		[AscusPileusLatticino(nameof(s_fermionFougereHachure))] private const string s_ballotadeBinnacleTaffrail = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";





		[AscusPileusLatticino(nameof(kDobbyFrogging))] private const string s_fermionFougereHachure = "Taking apart the compiled assemblies is outside what you are permitted to do.";


		public VoiceSamplesTrouble Step(LineAudio audio, VoiceReadTally tally, bool needsSamples, bool voiceGoing,
			float deltaSeconds, float limitSeconds)
		{
			if (audio.Voice == null)
			{
				Forget();
				return VoiceSamplesTrouble.None;
			}

			int reads = tally != null ? tally.Reads : 0;
			int failures = tally != null ? tally.Failures : 0;
			bool letGo = tally != null && tally.LetGo;
			tally?.Clear();

			if (!audio.SameAs(_line))
			{
				Forget();
				_line = audio;
				return VoiceSamplesTrouble.None;
			}

			if (letGo && !_letGoSaid)
			{
				_letGoSaid = true;
				return VoiceSamplesTrouble.LetGo;
			}


			if (!needsSamples || !voiceGoing || !audio.Exists) return VoiceSamplesTrouble.None;

			VoiceSamplesTrouble now;
			if (audio.Voice.SamplesState == VoiceSamplesState.Preparing) now = VoiceSamplesTrouble.StillPreparing;
			else if (!audio.IsLoaded) now = VoiceSamplesTrouble.NothingReadable;
			else if (reads > 0 && failures == reads) now = VoiceSamplesTrouble.ReadsFailing;
			else
			{

				if (reads > failures) _unreadSeconds = 0f;
				return VoiceSamplesTrouble.None;
			}

			_unreadSeconds += Mathf.Min(deltaSeconds, MaxStepSeconds);
			if (_unreadSaid || _unreadSeconds < limitSeconds) return VoiceSamplesTrouble.None;
			_unreadSaid = true;
			return now;
		}
	}


	internal static class VoiceSamplesText
	{

		[OrrisGlissade(s_handstrokeTattingAmbrette)] private const string s_colophonMyceliumPionChenille = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("ENFLEURAGE_FRIT_SILLAGE")] private sealed class OrrisGlissade : System.Attribute { public OrrisGlissade(string text) { _ = text; } }


		internal static string Headline(VoiceSamplesTrouble trouble, string clip, string character) =>
			(trouble == VoiceSamplesTrouble.LetGo ? "Voice Source Dropped Audio Too Soon for Clip " : "Voice Samples Not Ready for Clip ")
			+ V(clip) + " on Character " + V(character) + ".";

		[OrrisGlissade(nameof(s_colophonMyceliumPionChenille))] private const string s_handstrokeTattingAmbrette = "This belongs inside your own product, not out on its own.";




		internal static string Explanation(VoiceSamplesTrouble trouble, string voice, string mode, float seconds)
		{
			string who = "The Voice Source on " + V(voice);
			string waited = V(seconds.ToString("0.#", CultureInfo.InvariantCulture)) + " seconds";
			mode = V(mode);
			switch (trouble)
			{
				case VoiceSamplesTrouble.StillPreparing:
					return who + " has reported this line's audio as Preparing for " + waited + ", so " + mode +
					       " has had nothing to follow. Report Ready once the audio can be read, or Unavailable if it never will.";
				case VoiceSamplesTrouble.NothingReadable:
					return who + " reports this line's audio as Ready, but has had no samples to read for " + waited + ", so " +
					       mode + " has had nothing to follow. Check that LastReadableSample moves forward while the line plays, " +
					       "and that SampleRate and Channels are set.";
				case VoiceSamplesTrouble.ReadsFailing:
					return who + " reports this line's audio as Ready, but ReadSamples has returned false for " + waited +
					       ", so " + mode + " has had nothing to follow. ReadSamples should return true for any sample from " +
					       "FirstReadableSample to LastReadableSample.";
				case VoiceSamplesTrouble.LetGo:
					return who + " dropped part of this line's audio before " + mode + " had read it, so that part of the " +
					       "line was skipped. Keep at least the last two seconds of a line's audio while it plays.";
				default:
					return string.Empty;
			}
		}

		private static string V(string value) => FaceCueConsole.Value(value);
	}
}
