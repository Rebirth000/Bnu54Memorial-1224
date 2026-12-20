// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_OVRLIPSYNC
using System;
using System.Collections.Concurrent;
using System.Threading;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	internal enum LabelWorkerFault
	{

		None,


		ThreadEnded,


		ThreadNotStarted,


		Stalled,


		RecognizerNotCreated,


		RecognitionFailing,
	}










	internal sealed class OvrLabelWorker
	{
		private struct Item
		{
			public float[] Samples;
			public int Channels;
			public float HopEndSeconds;
			public int Generation;
			public bool BeginsTimeline;

			public int SampleRate;
		}



		private const float StallLimitSeconds = 0.5f;



		private const float MaxStallStepSeconds = 0.1f;


		private const int FailuresInARowLimit = 10;

		private const int StopWaitMs = 100;



		private const float StartWaitLimitSeconds = 2f;

		private const int StartQueued = 0;
		private const int StartRunning = 1;
		private const int Started = 2;
		private const int StartCancelled = 3;
		private const int StartFailed = 4;

		private static readonly WaitCallback s_StartFromPool = StartFromPool;

		private readonly OvrLabelFeed _feed;
		private readonly OVRLipSyncContext _owner;
		private readonly OVRLipSync.ContextProviders _provider;
		private readonly bool _acceleration;
		private readonly ConcurrentQueue<Item> _queue = new ConcurrentQueue<Item>();


		private readonly ConcurrentDictionary<int, ConcurrentBag<float[]>> _pools = new ConcurrentDictionary<int, ConcurrentBag<float[]>>();
		private readonly Func<int, ConcurrentBag<float[]>> _newPool = length => new ConcurrentBag<float[]>();
		private readonly AutoResetEvent _wake = new AutoResetEvent(false);
		private Thread _thread;
		private int _startState;
		private volatile bool _stop;
		private int _generation;
		private int _pending;


		private int _progress;
		private volatile bool _createFailed;
		private int _failuresInARow;
		private volatile string _lastError;


		private uint _context;
		private readonly OVRLipSync.Frame _frame = new OVRLipSync.Frame();


		private int _progressSeen = -1;
		private float _stalledFor;
		private float _startWaitedFor;

		internal OvrLabelWorker(OvrLabelFeed feed, OVRLipSyncContext owner)
		{
			_feed = feed;
			_owner = owner;
			_provider = owner.provider;
			_acceleration = owner.enableAcceleration;
		}


		internal int Generation => Volatile.Read(ref _generation);


		internal bool HasPending => Volatile.Read(ref _pending) > 0;


		internal string LastError => _lastError;






		internal void Start()
		{
			if (_thread != null) return;
			_stop = false;
			_thread = new Thread(Loop) { IsBackground = true, Name = "FaceCue Viseme Recognition" };
			Volatile.Write(ref _startState, StartQueued);
			ThreadPool.QueueUserWorkItem(s_StartFromPool, this);
		}


		private static void StartFromPool(object state)
		{
			var worker = (OvrLabelWorker)state;
			if (Interlocked.CompareExchange(ref worker._startState, StartRunning, StartQueued) != StartQueued) return;
			try
			{
				worker._thread.Start();
				Volatile.Write(ref worker._startState, Started);
			}
			catch (Exception e)
			{
				worker._lastError = e.Message;
				Volatile.Write(ref worker._startState, StartFailed);
			}
		}









		internal void Stop(bool waitForThread)
		{
			Interlocked.Increment(ref _generation);
			_stop = true;
			_wake.Set();
			Interlocked.CompareExchange(ref _startState, StartCancelled, StartQueued);
			if (waitForThread && Volatile.Read(ref _startState) == Started) _thread.Join(StopWaitMs);
			while (_queue.TryDequeue(out var item))
			{
				if (item.Samples != null) PoolOf(item.Samples.Length).Add(item.Samples);
				Interlocked.Decrement(ref _pending);
			}
		}






		internal void BeginTimeline(int sampleRate)
		{
			int generation = Interlocked.Increment(ref _generation);
			Interlocked.Increment(ref _pending);
			_queue.Enqueue(new Item { Generation = generation, BeginsTimeline = true, SampleRate = sampleRate });
			_wake.Set();
		}


		internal void Invalidate() => Interlocked.Increment(ref _generation);

		private ConcurrentBag<float[]> PoolOf(int length) => _pools.GetOrAdd(length, _newPool);


		internal void Enqueue(float[] samples, int channels, float hopEndSeconds)
		{
			if (!PoolOf(samples.Length).TryTake(out var copy)) copy = new float[samples.Length];
			Array.Copy(samples, copy, samples.Length);
			Interlocked.Increment(ref _pending);
			_queue.Enqueue(new Item
			{
				Samples = copy, Channels = channels, HopEndSeconds = hopEndSeconds, Generation = Generation,
			});
			_wake.Set();
		}







		internal LabelWorkerFault CheckHealth(float deltaTime)
		{
			if (_stop) return LabelWorkerFault.None;
			if (_thread == null) return LabelWorkerFault.ThreadEnded;


			int start = Volatile.Read(ref _startState);
			if (start == StartQueued || start == StartRunning)
			{
				_progressSeen = Volatile.Read(ref _progress);
				_stalledFor = 0f;
				_startWaitedFor += Mathf.Min(deltaTime, MaxStallStepSeconds);
				return _startWaitedFor >= StartWaitLimitSeconds ? LabelWorkerFault.ThreadNotStarted : LabelWorkerFault.None;
			}
			if (start == StartFailed) return LabelWorkerFault.ThreadNotStarted;
			if (!_thread.IsAlive) return LabelWorkerFault.ThreadEnded;
			if (_createFailed) return LabelWorkerFault.RecognizerNotCreated;
			if (Volatile.Read(ref _failuresInARow) >= FailuresInARowLimit) return LabelWorkerFault.RecognitionFailing;

			int progress = Volatile.Read(ref _progress);
			if (progress != _progressSeen || !HasPending)
			{
				_progressSeen = progress;
				_stalledFor = 0f;
				return LabelWorkerFault.None;
			}

			_stalledFor += Mathf.Min(deltaTime, MaxStallStepSeconds);
			return _stalledFor >= StallLimitSeconds ? LabelWorkerFault.Stalled : LabelWorkerFault.None;
		}

		private void Loop()
		{
			try
			{
				while (!_stop)
				{
					_wake.WaitOne(100);
					while (!_stop && _queue.TryDequeue(out var item))
					{
						try
						{
							if (item.Generation == Generation)
							{
								if (item.BeginsTimeline) BeginCleanContext(item.SampleRate);
								else Recognize(item);
							}
						}
						catch (Exception e)
						{
							_lastError = e.Message;
							Interlocked.Increment(ref _failuresInARow);
						}
						finally
						{
							if (item.Samples != null) PoolOf(item.Samples.Length).Add(item.Samples);
							Interlocked.Decrement(ref _pending);
							Interlocked.Increment(ref _progress);
							_feed.NotifyWorkerProgress();
						}
					}
				}
			}
			finally
			{

				FreeContext();
			}
		}


		private void BeginCleanContext(int sampleRate)
		{
			FreeContext();
			uint created = 0;
			if (OVRLipSync.CreateContext(ref created, _provider, OVRLipSync.ContextRateFor(sampleRate), _acceleration) != OVRLipSync.Result.Success
			    || created == 0)
			{
				_lastError = "the recognizer returned no context";
				_createFailed = true;
				return;
			}

			_createFailed = false;
			_context = created;
			_frame.Reset();
		}


		private void Recognize(Item item)
		{
			if (_context == 0) return;

			float gain = _owner.gain;
			var samples = item.Samples;
			for (int i = 0; i < samples.Length; i++) samples[i] *= gain;

			var result = OVRLipSync.ProcessFrame(_context, samples, _frame, item.Channels == 2);
			if (result != OVRLipSync.Result.Success)
			{
				_lastError = "the recognizer returned " + result;
				Interlocked.Increment(ref _failuresInARow);
				return;
			}

			Interlocked.Exchange(ref _failuresInARow, 0);
			if (_stop) return;
			_feed.RecordFromWorker(this, item.HopEndSeconds, item.Generation, _frame.Visemes);
		}

		private void FreeContext()
		{
			if (_context == 0) return;
			OVRLipSync.DestroyContext(_context);
			_context = 0;
		}
	}
}
#endif
