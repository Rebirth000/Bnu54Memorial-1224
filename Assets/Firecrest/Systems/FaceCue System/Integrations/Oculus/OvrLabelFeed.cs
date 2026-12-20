// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_OVRLIPSYNC
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{









	internal interface ILabelRecognizer
	{




		bool ProcessHop(float[] interleaved, int channels);



		void CopyVisemes(float[] into);


		int VisemeCount { get; }








		void ResetState(int sampleRate);










		bool ReadyForHops { get; }
	}

















	internal sealed class OvrLabelFeed
	{
		private const float HopSeconds = 0.010f;

		private const int HistoryCapacity = 64;


		private int _missedAudioLimitHops =
			Mathf.RoundToInt(LiveRecognizerSettings.DefaultMissedAudioLimitSeconds / HopSeconds);

		private readonly HopCatchUpPace _pace = new HopCatchUpPace();

		private readonly ILabelRecognizer _recognizer;

		private readonly float[] _historyTimes = new float[HistoryCapacity];
		private readonly float[][] _historyFrames = new float[HistoryCapacity][];
		private long _historyCount;


		private readonly IReadOnlyList<float>[] _historyViews = new IReadOnlyList<float>[HistoryCapacity];

		private long _nextHopStart;
		private int _hopSamples;
		private int _sourceRate;
		private int _channels;
		private bool _anchored;

		private long _lastTargetSample = -1;

		private bool _resumingFromHold;

		private float[] _chunk;



		private readonly object _historyLock = new object();
		private OvrLabelWorker _worker;
		private float[] _readScratch;
		private IReadOnlyList<float> _readView;


		private float[] _silence;
		private IReadOnlyList<float> _silenceView;
		private const int BehindWaitLimitMs = 50;

		public OvrLabelFeed(ILabelRecognizer recognizer)
		{
			_recognizer = recognizer;
		}


		public bool RecognizesInBackground => _worker != null;






		public bool WaitWhenBehind { get; set; }






		public void StartBackground(OVRLipSyncContext owner)
		{
			if (_worker != null || owner == null) return;
			var worker = new OvrLabelWorker(this, owner);
			lock (_historyLock) _worker = worker;
			worker.Start();
			Reset();
		}







		public void StopBackground(bool waitForThread = true)
		{
			var worker = _worker;
			if (worker == null) return;
			lock (_historyLock) _worker = null;
			worker.Stop(waitForThread);
			Reset();
		}







		internal LabelWorkerFault CheckBackground(float deltaTime) =>
			_worker != null ? _worker.CheckHealth(deltaTime) : LabelWorkerFault.None;


		internal string BackgroundError => _worker?.LastError;



		public long FramesProduced => _historyCount;





		public float LastHopPeak { get; private set; } = -1f;



		public LabelFeedStop LastStop { get; private set; } = LabelFeedStop.NotEngaged;


		public int HopsLastAdvance { get; private set; }



		public long HopsTotal { get; private set; }


		private long _framesDelivered;


		internal long FramesDelivered => Interlocked.Read(ref _framesDelivered);








		public bool CatchUpEverything { get; set; }










		public float MissedAudioLimitSeconds
		{
			get => _missedAudioLimitHops * HopSeconds;
			set => _missedAudioLimitHops = Mathf.RoundToInt(Mathf.Clamp(value,
				LiveRecognizerSettings.MinMissedAudioLimitSeconds, LiveRecognizerSettings.MaxMissedAudioLimitSeconds) / HopSeconds);
		}









		internal void ResumeAfterHold()
		{
			_resumingFromHold = true;
		}



		public void Reset()
		{
			lock (_historyLock) _historyCount = 0;
			_worker?.Invalidate();
			_anchored = false;
			_lastTargetSample = -1;
		}








		public void AdvanceTo(LineAudio audio, float audioSeconds)
		{
			HopsLastAdvance = 0;

			if (!audio.Exists || _recognizer == null)
			{
				LastStop = LabelFeedStop.NoClip;
				return;
			}




			if (!audio.IsLoaded)
			{
				LastStop = LabelFeedStop.ClipLoading;
				return;
			}

			int rate = audio.Frequency;
			int channels = audio.Channels;
			if (rate <= 0 || channels <= 0 || channels > 2)
			{
				LastStop = LabelFeedStop.UnsupportedFormat;
				return;
			}

			long targetSample = (long)(audioSeconds * rate);
			if (targetSample < 0) targetSample = 0;



			int readableStart = audio.ReadableStart;
			if (audio.HeardAsItPlays && targetSample > audio.ReadableEnd) targetSample = audio.ReadableEnd;

			bool reanchored = true;
			if (!_anchored || rate != _sourceRate || channels != _channels)
			{




				bool opening = !_anchored && targetSample <= (long)(MissedAudioLimitSeconds * rate);
				AnchorAt(Math.Max(opening ? 0 : targetSample, readableStart), rate, channels);
			}
			else if (targetSample < _nextHopStart - _hopSamples)
			{


				AnchorAt(Math.Max(targetSample, readableStart), rate, channels);
			}
			else if (_lastTargetSample >= 0 && targetSample - _lastTargetSample > _missedAudioLimitHops * _hopSamples)
			{



				AnchorAt(Math.Max(targetSample, readableStart), rate, channels);
			}
			else reanchored = false;



			if (_nextHopStart < readableStart)
			{

				if (!reanchored && (CatchUpEverything || readableStart > targetSample - (long)_missedAudioLimitHops * _hopSamples))
					audio.NoteLetGo();
				_nextHopStart = (readableStart + _hopSamples - 1) / _hopSamples * _hopSamples;
			}



			if (_worker == null && !_recognizer.ReadyForHops)
			{
				_lastTargetSample = targetSample;
				LastStop = LabelFeedStop.NoContext;
				return;
			}

			long backlogHops = (targetSample - _nextHopStart) / _hopSamples;
			if (!CatchUpEverything && backlogHops > _missedAudioLimitHops)
			{
				long skipped = backlogHops - _missedAudioLimitHops;
				_nextHopStart += skipped * _hopSamples;
			}



			bool ownAudio = _lastTargetSample >= 0 && !_resumingFromHold;
			int allowedHops = _pace.HopsAllowed(targetSample - _lastTargetSample, _hopSamples, _sourceRate, ownAudio);
			_resumingFromHold = false;
			_lastTargetSample = targetSample;


			long totalSamples = audio.Samples > 0 ? audio.Samples : long.MaxValue;
			int hops = 0;
			bool pastEnd = false;
			while (_nextHopStart + _hopSamples <= targetSample)
			{

				if (_worker == null && hops >= allowedHops) break;
				if (_nextHopStart >= totalSamples)
				{
					pastEnd = true;
					break;
				}

				ReadChunk(audio, totalSamples);

				float peak = 0f;
				for (int i = 0; i < _chunk.Length; i++)
				{
					float a = _chunk[i] < 0f ? -_chunk[i] : _chunk[i];
					if (a > peak) peak = a;
				}
				LastHopPeak = peak;

				if (_worker != null)
				{
					_worker.Enqueue(_chunk, _channels, (_nextHopStart + _hopSamples) / (float)_sourceRate);
					_nextHopStart += _hopSamples;
					hops++;
					continue;
				}

				bool recognized = _recognizer.ProcessHop(_chunk, _channels);
				RecordFrame((_nextHopStart + _hopSamples) / (float)_sourceRate, recognized);
				_nextHopStart += _hopSamples;
				hops++;
			}

			HopsLastAdvance = hops;
			HopsTotal += hops;



			LastStop = hops > 0 ? LabelFeedStop.Producing
				: pastEnd ? LabelFeedStop.PastClipEnd
				: LabelFeedStop.NoCompleteHop;
		}










		public bool TryWeightsAt(float audioSeconds, out IReadOnlyList<float> weights)
		{
			weights = null;
			lock (_historyLock)
			{
				if (_worker != null && WaitWhenBehind) WaitForWorker(audioSeconds);

				long n = _historyCount;
				if (n == 0)
				{
					if (_worker == null) return false;
					weights = SilenceView();
					return true;
				}

				long resident = n < HistoryCapacity ? n : HistoryCapacity;
				long oldest = n - resident;
				for (long i = n - 1; i >= oldest; i--)
				{
					int slot = (int)(i % HistoryCapacity);
					if (_historyTimes[slot] <= audioSeconds)
					{
						weights = ReadSlot(slot);
						return true;
					}
				}




				if (n <= HistoryCapacity)
				{
					if (_worker == null) return false;
					weights = SilenceView();
					return true;
				}
				weights = ReadSlot((int)(oldest % HistoryCapacity));
				return true;
			}
		}




		internal bool TryNewestFrameSeconds(out float seconds)
		{
			seconds = 0f;
			lock (_historyLock)
			{
				long n = _historyCount;
				if (n == 0) return false;
				seconds = _historyTimes[(int)((n - 1) % HistoryCapacity)];
				return true;
			}
		}




		internal bool TryNewestWeights(out IReadOnlyList<float> weights)
		{
			weights = null;
			lock (_historyLock)
			{
				long n = _historyCount;
				if (n == 0) return false;
				weights = ReadSlot((int)((n - 1) % HistoryCapacity));
				return true;
			}
		}


		private IReadOnlyList<float> ReadSlot(int slot)
		{
			if (_worker == null) return _historyViews[slot];
			var frame = _historyFrames[slot];
			if (_readScratch == null || _readScratch.Length != frame.Length)
			{
				_readScratch = new float[frame.Length];
				_readView = _readScratch;
			}
			Array.Copy(frame, _readScratch, frame.Length);
			return _readView;
		}

		private IReadOnlyList<float> SilenceView()
		{
			int count = _recognizer.VisemeCount;
			if (_silence == null || _silence.Length != count)
			{
				_silence = new float[count];
				if (count > 0) _silence[0] = 1f;
				_silenceView = _silence;
			}
			return _silenceView;
		}



		private void WaitForWorker(float audioSeconds)
		{
			var clock = System.Diagnostics.Stopwatch.StartNew();
			while (_worker.HasPending)
			{
				long n = _historyCount;
				if (n > 0 && _historyTimes[(int)((n - 1) % HistoryCapacity)] >= audioSeconds) return;
				int left = BehindWaitLimitMs - (int)clock.ElapsedMilliseconds;
				if (left <= 0) return;
				Monitor.Wait(_historyLock, left);
			}
		}










		internal void RecordFromWorker(OvrLabelWorker worker, float hopEndSeconds, int generation, float[] visemes)
		{
			lock (_historyLock)
			{
				if (!ReferenceEquals(worker, _worker) || generation != worker.Generation) return;

				int slot = (int)(_historyCount % HistoryCapacity);
				if (_historyFrames[slot] == null || _historyFrames[slot].Length != visemes.Length)
				{
					_historyFrames[slot] = new float[visemes.Length];
					_historyViews[slot] = _historyFrames[slot];
				}

				Array.Copy(visemes, _historyFrames[slot], visemes.Length);
				_historyTimes[slot] = hopEndSeconds;
				_historyCount++;
				Interlocked.Increment(ref _framesDelivered);
			}
		}


		internal void NotifyWorkerProgress()
		{
			lock (_historyLock) Monitor.PulseAll(_historyLock);
		}

		private void AnchorAt(long positionSample, int rate, int channels)
		{
			_sourceRate = rate;
			_channels = channels;
			_hopSamples = Mathf.Max(1, Mathf.RoundToInt(rate * HopSeconds));
			_nextHopStart = (positionSample / _hopSamples) * _hopSamples;
			if (_nextHopStart < 0) _nextHopStart = 0;
			_anchored = true;
			lock (_historyLock) _historyCount = 0;

			_lastTargetSample = -1;


			if (_worker != null)
			{
				_worker.BeginTimeline(rate);
				return;
			}




			_recognizer.ResetState(rate);
		}



		private const int MaxChunkLengths = 8;
		private readonly Dictionary<int, float[]> _chunkByLength = new Dictionary<int, float[]>(2);

		private float[] ChunkOfLength(int length)
		{
			if (_chunkByLength.TryGetValue(length, out var chunk)) return chunk;
			if (_chunkByLength.Count >= MaxChunkLengths) _chunkByLength.Clear();
			chunk = new float[length];
			_chunkByLength[length] = chunk;
			return chunk;
		}

		private void ReadChunk(LineAudio audio, long totalSamples)
		{
			int needed = _hopSamples * _channels;
			if (_chunk == null || _chunk.Length != needed) _chunk = ChunkOfLength(needed);

			long remaining = totalSamples - _nextHopStart;
			if (remaining >= _hopSamples)
			{



				if (!audio.Read(_chunk, (int)_nextHopStart))
					Array.Clear(_chunk, 0, _chunk.Length);
			}
			else
			{

				Array.Clear(_chunk, 0, _chunk.Length);
				if (remaining > 0) ReadTail(audio, totalSamples, (int)remaining);
			}
		}




		private void ReadTail(LineAudio audio, long totalSamples, int remainingFrames)
		{
			int tail = remainingFrames * _channels;
			if (totalSamples < _hopSamples)
			{
				var partial = new float[tail];
				if (audio.Read(partial, (int)_nextHopStart))
					Array.Copy(partial, _chunk, tail);
				return;
			}

			if (!audio.Read(_chunk, (int)(totalSamples - _hopSamples)))
			{
				Array.Clear(_chunk, 0, _chunk.Length);
				return;
			}
			Array.Copy(_chunk, _chunk.Length - tail, _chunk, 0, tail);
			Array.Clear(_chunk, tail, _chunk.Length - tail);
		}



		private void RecordFrame(float hopEndSeconds, bool recognized)
		{
			int slot = (int)(_historyCount % HistoryCapacity);
			int count = _recognizer.VisemeCount;
			if (_historyFrames[slot] == null || _historyFrames[slot].Length != count)
			{
				_historyFrames[slot] = new float[count];
				_historyViews[slot] = _historyFrames[slot];
			}

			_recognizer.CopyVisemes(_historyFrames[slot]);
			_historyTimes[slot] = hopEndSeconds;
			_historyCount++;
			if (recognized) Interlocked.Increment(ref _framesDelivered);
		}
	}
}
#endif
