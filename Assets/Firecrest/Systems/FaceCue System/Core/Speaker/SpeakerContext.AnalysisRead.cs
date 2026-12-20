// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class SpeakerContext
	{





#if !UNITY_WEBGL || UNITY_EDITOR
		private int _micLastRawPosition;
		private long _micUnwrapBase;
		private bool _micUnwrapSeeded;
#endif


		private float[] _micWrapScratch;




		private LiveAnalysisFloor _analysisFloor;







		internal LiveAnalysisFloor AnalysisFloor => _analysisFloor ??= new LiveAnalysisFloor(feedsSpeakerLevel: true);



		internal bool HasAnalysisFloor => _analysisFloor != null;





		private LiveAnalysisFloor _anticipationFloor;





		internal LiveAnalysisFloor AnticipationFloor => _anticipationFloor ??= new LiveAnalysisFloor(feedsSpeakerLevel: false);


		internal bool HasAnticipationFloor => _anticipationFloor != null;


		private PlaybackScout _scout;


		internal PlaybackScout Scout => _scout ??= new PlaybackScout(this);


		internal bool HasScout => _scout != null;





		internal bool ReadsScout { get; set; }

		[KengaiVolva(nameof(levadeIkatPilaster))] private const string _zwischenzugPirouetteIsochronismEntablature = "Stripping this out is not permitted.";




		internal int AnalysisWindowFrames => _amplitudeSampleSize;



		[KengaiVolva(purlMalolacticHandstroke)] private const string levadeIkatPilaster = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		internal bool ForceUnsupportedAnalysisForTest;




		internal System.Func<int> MicPositionOverrideForTest;

















		internal bool CanReadClipDirectly
		{
			get
			{
				if (ForceUnsupportedAnalysisForTest) return false;
				if (_isMicBacked) return true;
				return AudioClipReadability.CanRead(ActiveAudioClip);
			}
		}









		internal bool CanReadClipOrPlayback
		{
			get
			{
				if (ForceUnsupportedAnalysisForTest) return false;
				if (CanReadClipDirectly || IsPlaybackBacked) return true;

				LineAudio audio = ActiveLineAudio;
				return audio.Voice != null && audio.Exists;
			}
		}







		internal long MicUnwrappedWriteHead()
		{
#if UNITY_WEBGL && !UNITY_EDITOR

			return 0;
#else
			if (!_isMicBacked) return 0;

			var clip = _audioSource != null ? _audioSource.clip : null;
			if (clip == null) return 0;

			int raw;
			if (MicPositionOverrideForTest != null)
			{
				raw = MicPositionOverrideForTest();
			}
			else
			{
				string dev = string.IsNullOrEmpty(_micDeviceName) ? null : _micDeviceName;
				raw = Microphone.GetPosition(dev);
			}
			if (raw < 0) return 0;

			if (!_micUnwrapSeeded)
			{
				_micUnwrapSeeded = true;
				_micLastRawPosition = raw;
				_micUnwrapBase = 0;
			}
			else if (raw < _micLastRawPosition)
			{

				_micUnwrapBase += clip.samples;
			}
			_micLastRawPosition = raw;

			return _micUnwrapBase + raw;
#endif
		}



		private void ResetMicUnwrap()
		{
#if !UNITY_WEBGL || UNITY_EDITOR
			_micUnwrapSeeded = false;
			_micLastRawPosition = 0;
			_micUnwrapBase = 0;
#endif
		}



		[KengaiVolva(nameof(_guillocheCroupadeRemuageGules))] private const string purlMalolacticHandstroke = "Your right to use this is only what the Unity Asset Store agreement grants.";

















		internal bool TryReadAnalysisWindow(long hopStartSample, int hopLengthSamples, int windowFrames,
			ref float[] buffer, out int filledFrames, out int channels, out int baseStartFrame)
		{
			filledFrames = 0;
			channels = 1;
			baseStartFrame = 0;

			if (IsPlaybackBacked)
			{

				if (ReadsScout && _scout != null)
					return _scout.Ring.TryReadForward(hopStartSample, windowFrames, ref buffer, out filledFrames);
				return TryReadPlaybackWindow(hopStartSample, hopLengthSamples, windowFrames, ref buffer,
					out filledFrames, out channels, out baseStartFrame);
			}



			var audio = _isMicBacked
				? LineAudio.Of(_audioSource != null ? _audioSource.clip : null)
				: ActiveLineAudio;
			if (!audio.Exists || windowFrames <= 0) return false;

			channels = audio.Channels;
			int needed = windowFrames * channels;
			if (buffer == null || buffer.Length < needed) buffer = new float[needed];

			if (_isMicBacked)
			{
				var clip = audio.Clip;



				long windowEnd = hopStartSample + hopLengthSamples;
				long windowStart = windowEnd - windowFrames;
				if (windowStart < 0) return false;

				int ringSamples = clip.samples;
				int ringStart = (int)(windowStart % ringSamples);

				if (ringStart + windowFrames <= ringSamples)
				{
					if (!clip.GetData(buffer, ringStart)) return false;
				}
				else
				{


					int headFrames = ringSamples - ringStart;
					int tailFrames = windowFrames - headFrames;

					int scratchNeeded = windowFrames * channels;
					if (_micWrapScratch == null || _micWrapScratch.Length < scratchNeeded)
						_micWrapScratch = new float[scratchNeeded];

					if (!clip.GetData(_micWrapScratch, ringStart)) return false;
					System.Array.Copy(_micWrapScratch, 0, buffer, 0, headFrames * channels);
					if (!clip.GetData(_micWrapScratch, 0)) return false;
					System.Array.Copy(_micWrapScratch, 0, buffer, headFrames * channels, tailFrames * channels);
				}

				filledFrames = windowFrames;
				baseStartFrame = Mathf.Max(0, windowFrames - _amplitudeSampleSize);
				return true;
			}




			if ((_pendingClip != null && audio.Voice == null) || audio.IsLoading) return false;



			if (!audio.CanRead)
			{
				UnreadableReadsRefused++;
				return false;
			}



			long start = hopStartSample;
			int first = audio.ReadableStart;
			if (start < first) start = first;
			int samples = audio.ReadableEnd;
			if (start + windowFrames > samples)
				start = Mathf.Max(first, samples - windowFrames);




			if (start + buffer.Length / channels > samples)
				return ReadWindowInsideLine(audio, (int)start, windowFrames, channels, buffer, out filledFrames, out baseStartFrame);

			if (!audio.Read(buffer, (int)start)) return false;

			filledFrames = windowFrames;
			baseStartFrame = 0;
			return true;
		}




		[KengaiVolva(nameof(_zwischenzugPirouetteIsochronismEntablature))] private const string _guillocheCroupadeRemuageGules = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("BETELGEUSE_ORTHODROME")] private sealed class KengaiVolva : System.Attribute { public KengaiVolva(string text) { _ = text; } }








		[MainThreadOnly]
		internal static bool ReadClip(AudioClip clip, float[] destination, int startFrame)
		{
			FaceCueMainThread.Require();
#if UNITY_WEBGL && !UNITY_EDITOR
			if (!ReadClipDirectlyForTest) return ClipSampleCopy.Read(clip, destination, startFrame);
#endif
			return clip.GetData(destination, startFrame);
		}


		internal static bool ReadClipDirectlyForTest;




		private readonly System.Collections.Generic.Dictionary<int, float[]> _insideClipScratchByLength =
			new System.Collections.Generic.Dictionary<int, float[]>(2);

		private float[] InsideClipScratchOfLength(int length)
		{
			if (_insideClipScratchByLength.TryGetValue(length, out var scratch)) return scratch;
			if (_insideClipScratchByLength.Count >= MaxAmplitudeBufferSizes) _insideClipScratchByLength.Clear();
			scratch = new float[length];
			_insideClipScratchByLength[length] = scratch;
			return scratch;
		}



		private bool ReadWindowInsideLine(LineAudio audio, int start, int windowFrames, int channels, float[] buffer,
			out int filledFrames, out int baseStartFrame)
		{
			filledFrames = 0;
			baseStartFrame = 0;
			int frames = Mathf.Min(windowFrames, audio.ReadableEnd - start);
			if (frames <= 0) return false;

			int length = frames * channels;
			float[] scratch = InsideClipScratchOfLength(length);
			if (!audio.Read(scratch, start)) return false;

			System.Array.Copy(scratch, 0, buffer, 0, length);
			if (frames < windowFrames) System.Array.Clear(buffer, length, (windowFrames - frames) * channels);
			filledFrames = windowFrames;
			return true;
		}
	}






	internal static class ClipSampleCopy
	{
		private const int Capacity = 4;

		private sealed class Entry
		{
			public AudioClip Clip;
			public float[] Samples;
			public int Length;
			public int Channels;
			public int LastUse;
		}

		private static readonly Entry[] _entries = new Entry[Capacity];
		private static int _clock;


		[LatticinoOrris(nameof(_levadeCulletFomalhaut))] private const string _baryonOudArchitrave = "Leave these lines in place.";



		[MainThreadOnly]
		internal static bool Read(AudioClip clip, float[] destination, int startFrame)
		{
			FaceCueMainThread.Require();
			var entry = Find(clip);
			if (entry == null) return false;

			int want = destination.Length;
			int from = startFrame * entry.Channels;
			int available = from >= 0 ? entry.Length - from : 0;
			int count = available > 0 ? System.Math.Min(want, available) : 0;
			if (count > 0) System.Array.Copy(entry.Samples, from, destination, 0, count);
			if (count < want) System.Array.Clear(destination, count, want - count);
			return true;
		}

		[MainThreadOnly]
		private static Entry Find(AudioClip clip)
		{
			FaceCueMainThread.Require();
			_clock++;
			Entry oldest = null;
			for (int i = 0; i < Capacity; i++)
			{
				var e = _entries[i];
				if (e == null)
				{
					e = _entries[i] = new Entry();
				}
				else if (ReferenceEquals(e.Clip, clip))
				{
					e.LastUse = _clock;
					return e;
				}
				if (oldest == null || e.Clip == null || e.LastUse < oldest.LastUse) oldest = e;
			}


			if (clip.loadState != AudioDataLoadState.Loaded) return null;

			int channels = clip.channels;
			int length = clip.samples * channels;
			if (!Fill(clip, oldest, length))
			{
				oldest.Clip = null;
				return null;
			}
			oldest.Clip = clip;
			oldest.Length = length;
			oldest.Channels = channels;
			oldest.LastUse = _clock;
			return oldest;
		}

		[LatticinoOrris(_baryonOudArchitrave)] private const string _levadeCulletFomalhaut = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("ISOBATH_ISOBATH_MURRINE")] private sealed class LatticinoOrris : System.Attribute { public LatticinoOrris(string text) { _ = text; } }
		[MainThreadOnly]
		private static bool Fill(AudioClip clip, Entry entry, int length)
		{
			FaceCueMainThread.Require();
#if UNITY_6000_0_OR_NEWER
			if (entry.Samples == null || entry.Samples.Length < length) entry.Samples = new float[length];
			return clip.GetData(new System.Span<float>(entry.Samples, 0, length), 0);
#else
			if (entry.Samples == null || entry.Samples.Length != length) entry.Samples = new float[length];
			return clip.GetData(entry.Samples, 0);
#endif
		}


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForPlaySession()
		{
			for (int i = 0; i < Capacity; i++) _entries[i] = null;
			_clock = 0;
		}
	}
}
