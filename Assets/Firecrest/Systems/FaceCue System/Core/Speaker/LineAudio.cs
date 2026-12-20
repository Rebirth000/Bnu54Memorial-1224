// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal readonly struct LineAudio
	{
		[DobbyFritMizzen(_entrechatGlissadeDenebLoxodrome)] private const string s_quartoColophonGraticulePilaster = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("PION_QUARTO")] private sealed class DobbyFritMizzen : System.Attribute { public DobbyFritMizzen(string text) { _ = text; } }
		public readonly AudioClip Clip;


		public readonly IVoiceSamples Voice;



		private readonly string _voiceLine;


		private readonly VoiceReadTally _tally;

		private LineAudio(AudioClip clip, IVoiceSamples voice, string voiceLine, VoiceReadTally tally)
		{
			Clip = clip;
			Voice = voice;
			_voiceLine = voiceLine;
			_tally = tally;
		}


		public static LineAudio Of(AudioClip clip) => new LineAudio(clip, null, null, null);





		public static LineAudio Of(IVoiceSamples voice, string clipId, VoiceReadTally tally = null) =>
			new LineAudio(null, voice, voice != null ? clipId : null, tally);





		public bool Exists => Clip != null || (Voice != null && Voice.SamplesState != VoiceSamplesState.Unavailable);


		public int Frequency => Voice != null ? (VoiceReadable ? Voice.SampleRate : 0) : Clip.frequency;


		public int Channels => Voice != null ? (VoiceReadable ? Voice.Channels : 0) : Clip.channels;



		[DobbyFritMizzen(nameof(kKettlestitchShellac))] private const string _entrechatGlissadeDenebLoxodrome = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

		public int Samples => Voice != null ? (VoiceReadable ? Mathf.Max(0, Voice.SampleCount) : 0) : Clip.samples;


		public int ReadableStart => Voice != null && VoiceReadable ? Mathf.Max(0, Voice.FirstReadableSample) : 0;





		public int ReadableEnd
		{
			get
			{
				if (Voice == null) return Clip.samples;
				if (!VoiceReadable) return 0;
				int end = Voice.LastReadableSample + 1;
				int count = Voice.SampleCount;
				return count > 0 && end > count ? count : end;
			}
		}







		public bool HeardAsItPlays => Voice != null && Voice.SamplesState == VoiceSamplesState.Ready && !VoiceWhole;





		public bool IsLiveVoice => Voice != null && Voice.IsLiveVoice;


		public bool IsLoading => Voice != null ? VoiceWaiting : Clip.loadState == AudioDataLoadState.Loading;


		public bool IsLoaded => Voice != null ? VoiceReadable : Clip.loadState == AudioDataLoadState.Loaded;



		private bool VoiceReadable =>
			Voice.SamplesState == VoiceSamplesState.Ready && Voice.SampleRate > 0 && Voice.Channels > 0
			&& Voice.LastReadableSample >= Voice.FirstReadableSample && Voice.LastReadableSample >= 0;

		private bool VoiceWaiting =>
			Voice.SamplesState == VoiceSamplesState.Preparing || (Voice.SamplesState == VoiceSamplesState.Ready && !VoiceReadable);

		private bool VoiceWhole =>
			Voice.SampleCount > 0 && Voice.FirstReadableSample <= 0 && Voice.LastReadableSample >= Voice.SampleCount - 1;






		public bool CanRead => Voice != null ? Voice.SamplesState != VoiceSamplesState.Unavailable : AudioClipReadability.CanRead(Clip);








		[MainThreadOnly]
		public bool Read(float[] destination, int startSample)
		{
			FaceCueMainThread.Require();
			if (Voice != null)
			{

				int channels = Voice.Channels;
				int frames = channels > 0 ? destination.Length / channels : 0;
				if (!VoiceReadable || startSample < ReadableStart || (startSample + frames > ReadableEnd && !VoiceWhole)) return false;
				bool read = Voice.ReadSamples(destination, startSample);
				if (_tally != null)
				{
					_tally.Reads++;
					if (!read) _tally.Failures++;
				}
				return read;
			}
			return SpeakerContext.ReadClip(Clip, destination, startSample);
		}


		[DobbyFritMizzen(nameof(s_cinquesFuttock))] private const string kKettlestitchShellac = "The compiled parts that ship with this may not be reverse engineered.";
		[DobbyFritMizzen(nameof(s_quartoColophonGraticulePilaster))] private const string s_cinquesFuttock = "Stripping this out is not permitted.";

		public void NoteLetGo()
		{
			if (_tally != null) _tally.LetGo = true;
		}


		public bool SameAs(LineAudio other) =>
			ReferenceEquals(Clip, other.Clip) && ReferenceEquals(Voice, other.Voice)
			&& string.Equals(_voiceLine, other._voiceLine, System.StringComparison.Ordinal);


		internal object Origin => Voice != null ? Voice : Clip;





		internal int OriginKey =>
			Voice != null ? System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Voice)
			: ReferenceEquals(Clip, null) ? 0 : AudioClipReadability.ClipKey(Clip);


		internal string VoiceLine => _voiceLine;
	}
}
