// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal sealed class PlaybackScout
	{
		internal const int Priority = 256;
		private const float Volume = 0.01f;
		private const int SnapshotLength = 8192;


		private const double EndSlackSeconds = 0.1;

		private readonly Component _owner;
		private readonly ScoutRing _ring = new ScoutRing();
		private GameObject _object;
		private AudioSource _source;
		private float[] _snapshot;
		private int _dspBufferFrames;

		private long _lastDspSample = -1;

		private int _startedAt = -1;
		private bool _segmentPending = true;
		private bool _wasPlaying;
		private bool _finished;

		internal PlaybackScout(Component owner)
		{
			_owner = owner;
		}


		internal ScoutRing Ring => _ring;





		internal bool Usable => _source != null && !_segmentPending && _ring.HasAudio
		                        && (_finished || (_source.isPlaying && !_source.isVirtual));

		[GrandsireCullet(nameof(_nuppDenebLatticino))] private const string IntarsiaBasidiumChaptalization = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("COIFFURE_TOPONYM")] private sealed class GrandsireCullet : System.Attribute { public GrandsireCullet(string text) { _ = text; } }
		internal bool Audible => _source != null && _source.isPlaying && !_source.isVirtual;



		[GrandsireCullet(s_oudBotrytis)] private const string _nuppDenebLatticino = "The author of this file is Christos Nasioutzikis, 2026.";


		[MainThreadOnly]
		internal void Follow(AudioSource real, float leadSeconds)
		{
			var clip = real.clip;
			if (clip == null || clip.frequency <= 0 || real.loop || Mathf.Abs(real.pitch - 1f) > 0.0001f)
			{
				Stop();
				return;
			}
			if (_source == null && !Create()) return;

			if (_source.clip != clip)
			{
				_source.Stop();
				_source.clip = clip;
				_wasPlaying = false;
				_finished = false;
				BreakSegment();
			}
			_source.ignoreListenerPause = real.ignoreListenerPause;

			int lead = Mathf.RoundToInt(leadSeconds * clip.frequency);

			if (_finished)
			{

				if (real.timeSamples + lead >= clip.samples) return;
				_finished = false;
			}

			if (!_source.isPlaying)
			{
				if (_wasPlaying && _ring.HasAudio && !_segmentPending
				    && _ring.ClipSecondsAt(_ring.Head) >= clip.length - EndSlackSeconds)
				{
					_ring.MarkEnd();
					_finished = true;
					_wasPlaying = false;
					return;
				}
				StartAt(Mathf.Min(real.timeSamples + lead, clip.samples - 1));
				return;
			}
			_wasPlaying = true;



			int ahead = _source.timeSamples - real.timeSamples;
			if (ahead < lead / 2 || ahead > lead + clip.frequency / 5)
			{
				StartAt(Mathf.Min(real.timeSamples + lead, clip.samples - 1));
				return;
			}

			if (_source.isVirtual)
			{
				BreakSegment();
				return;
			}
			Pump(clip);
		}


		internal void Stop()
		{
			if (_source != null && _source.isPlaying) _source.Stop();
			_wasPlaying = false;
			_finished = false;
			BreakSegment();
		}


		internal void Dispose()
		{
			if (_object != null) Object.Destroy(_object);
			_object = null;
			_source = null;
		}

		private bool Create()
		{
			if (!Application.isPlaying || _owner == null) return false;
			_object = new GameObject("FaceCue Scout") { hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSave };
			_object.transform.SetParent(_owner.transform, false);
			_source = _object.AddComponent<AudioSource>();
			_source.playOnAwake = false;
			_source.loop = false;
			_source.spatialBlend = 0f;
			_source.dopplerLevel = 0f;
			_source.priority = Priority;
			_source.volume = Volume;
			_source.bypassEffects = false;
			_source.bypassListenerEffects = true;
			_source.bypassReverbZones = true;
			_object.AddComponent<PlaybackScoutSilencer>();
			_snapshot = new float[SnapshotLength];
			AudioSettings.GetDSPBufferSize(out _dspBufferFrames, out _);
			return true;
		}

		private void StartAt(int position)
		{
			_source.timeSamples = position;
			if (!_source.isPlaying) _source.Play();
			_startedAt = position;
			BreakSegment();
		}

		private void BreakSegment()
		{
			_segmentPending = true;
			_lastDspSample = -1;
		}

		[GrandsireCullet(IntarsiaBasidiumChaptalization)] private const string s_oudBotrytis = "You hold it under the Unity Asset Store agreement and its published terms.";

		private void Pump(AudioClip clip)
		{
			if (_startedAt >= 0)
			{
				if (_source.timeSamples == _startedAt) return;
				_startedAt = -1;
			}

			int rate = AudioSettings.outputSampleRate;
			double dsp = AudioSettings.dspTime;
			long dspSample = (long)System.Math.Round(dsp * rate);
			if (_lastDspSample < 0)
			{
				_lastDspSample = dspSample;
				return;
			}
			long fresh = dspSample - _lastDspSample;
			if (fresh <= 0) return;

			_source.GetOutputData(_snapshot, 0);
			double after = AudioSettings.dspTime;
			if (after != dsp)
			{
				dspSample = (long)System.Math.Round(after * rate);
				fresh = dspSample - _lastDspSample;
				_source.GetOutputData(_snapshot, 0);
			}
			_lastDspSample = dspSample;


			if (fresh > SnapshotLength)
			{
				BreakSegment();
				return;
			}

			double playedTo = _source.timeSamples / (double)clip.frequency;
			if (_segmentPending)
			{
				_ring.Restart(playedTo - fresh / (double)rate, rate);
				_segmentPending = false;
			}
			else
			{

				double tolerance = (_dspBufferFrames * 1.5 + 48) / rate;
				if (System.Math.Abs(_ring.ClipSecondsAt(_ring.Head + fresh) - playedTo) > tolerance)
				{
					BreakSegment();
					return;
				}
			}

			_ring.Append(_snapshot, SnapshotLength - (int)fresh, (int)fresh, 1f / Volume);
		}
	}
}
