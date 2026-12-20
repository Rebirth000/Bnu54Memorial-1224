// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_FMOD
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using FMODUnity;

namespace Firecrest.Systems.FaceCue.Integrations.Fmod
{










	internal sealed class FmodVoiceTap
	{

		private const int MaxBlockFrames = 8192;
		private const int MaxChannels = 2;


		private const float NoBlockSeconds = 0.5f;

		private static readonly FMOD.DSP_READ_CALLBACK s_read = OnRead;



		private static readonly FieldInfo s_functions =
			typeof(FMOD.DSP_STATE).GetField("functions_internal", BindingFlags.Instance | BindingFlags.NonPublic)
			?? typeof(FMOD.DSP_STATE).GetField("functions", BindingFlags.Instance | BindingFlags.Public);

		private FMOD.DSP _dsp;
		private GCHandle _self;
		private FMOD.Channel _channel;
		private bool _pending;
		private bool _attached;
		private bool _failed;
		private float _pitch = 1f;



		private readonly float[] _block = new float[MaxBlockFrames * MaxChannels];
		private FMOD.DSP_GETCLOCK_FUNC _getClock;
		private int _blocksHeard;

		private volatile HeardVoiceRing _ring;
		private int _mixRate;
		private float _fileRate;
		private long _base;
		private long _driftLimit;
		private int _lineSamples;
		private uint _attachedAtPosition;
		private ulong _attachedAtClock;
		private bool _liveStream;


		internal bool Listening => (_attached || _pending) && !_failed;


		internal int Rate => _ring != null ? _ring.Rate : 0;


		internal int Channels => _ring != null ? _ring.Channels : 0;


		internal int LineSamples => _lineSamples;


		internal int FirstReadable => Clamp(_ring != null ? _ring.FirstReadable : -1);


		internal int LastReadable => Clamp(_ring != null ? _ring.LastReadable : -1);


		internal bool Read(float[] destination, int startSample) => _ring != null && _ring.Read(destination, startSample);












		internal bool Prepare(FMOD.Channel channel, FMOD.Sound sound, float fileRate, float pitch, bool liveStream = false)
		{
			Detach();
			if (_failed || fileRate <= 0f) return false;

			FMOD.System core = RuntimeManager.CoreSystem;
			if (!_dsp.hasHandle() && !CreateDsp(core)) return false;
			if (core.getSoftwareFormat(out int mixRate, out _, out _) != FMOD.RESULT.OK || mixRate <= 0) return false;

			int channels = 1;
			if (sound.getFormat(out _, out _, out int soundChannels, out _) == FMOD.RESULT.OK) channels = soundChannels;
			channels = Math.Max(1, Math.Min(MaxChannels, channels));

			int capacity = (int)Math.Ceiling(LiveRecognizerSettings.MaxMissedAudioLimitSeconds * mixRate);
			HeardVoiceRing ring = _ring;
			if (ring == null || ring.Rate != mixRate || ring.Channels != channels)
				ring = new HeardVoiceRing(mixRate, channels, capacity);

			_lineSamples = !liveStream && sound.getLength(out uint length, FMOD.TIMEUNIT.PCM) == FMOD.RESULT.OK
				? (int)Math.Min(int.MaxValue, Math.Round(length * (double)mixRate / fileRate))
				: 0;

			_liveStream = liveStream;
			_mixRate = mixRate;
			_fileRate = fileRate;
			_pitch = pitch > 0f ? pitch : 1f;
			ring.Reset(0, _pitch);
			_ring = ring;
			_channel = channel;
			_pending = true;
			return true;
		}





		internal void ListenNow()
		{
			if (!_pending || _failed) return;
			_pending = false;

			FMOD.System core = RuntimeManager.CoreSystem;
			core.getDSPBufferSize(out uint blockLength, out _);
			uint position = 0;
			if (_channel.getDSPClock(out ulong clock, out _) != FMOD.RESULT.OK
			    || (!_liveStream && _channel.getPosition(out position, FMOD.TIMEUNIT.PCM) != FMOD.RESULT.OK)) return;

			_base = _liveStream ? -(long)clock : MixPosition(position) - (long)clock;
			_driftLimit = Math.Max(2L * blockLength, 1024L);
			_ring.Reset(_base, _pitch);
			Interlocked.Exchange(ref _blocksHeard, 0);
			_attachedAtPosition = position;
			_attachedAtClock = clock;

			FMOD.RESULT added = _channel.addDSP(FMOD.CHANNELCONTROL_DSP_INDEX.TAIL, _dsp);
			if (added != FMOD.RESULT.OK)
			{

				_dsp.disconnectAll(true, true);
				added = _channel.addDSP(FMOD.CHANNELCONTROL_DSP_INDEX.TAIL, _dsp);
			}
			_attached = added == FMOD.RESULT.OK;
		}







		internal void Follow(uint position, float pitch)
		{
			if (_pending && pitch > 0f) _pitch = pitch;
			if (!_attached || _failed) return;

			if (Interlocked.CompareExchange(ref _blocksHeard, 0, 0) == 0)
			{

				if (position > _attachedAtPosition && (position - _attachedAtPosition) / _fileRate > NoBlockSeconds)
				{
					_failed = true;
					Detach();
				}
				return;
			}

			if (_channel.getDSPClock(out ulong clock, out _) != FMOD.RESULT.OK) return;
			long heard = MixPosition(position);
			if (Math.Abs(heard - ((long)clock + _base)) <= _driftLimit) return;
			_base = heard - (long)clock;
			_ring.Restart(_base, pitch > 0f ? pitch : 1f);
		}





		internal void FollowLiveStream()
		{
			if (!_attached || _failed || Interlocked.CompareExchange(ref _blocksHeard, 0, 0) != 0) return;
			if (_channel.getDSPClock(out ulong clock, out _) != FMOD.RESULT.OK) return;
			if (clock > _attachedAtClock && (clock - _attachedAtClock) / (double)_mixRate > NoBlockSeconds)
			{
				_failed = true;
				Detach();
			}
		}


		internal void Detach()
		{
			_pending = false;
			if (!_attached)
			{
				_channel = default;
				return;
			}
			_attached = false;
			if (_channel.hasHandle()) _channel.removeDSP(_dsp);
			_channel = default;
		}


		internal void Release()
		{
			Detach();
			if (_dsp.hasHandle())
			{
				_dsp.release();
				_dsp = default;
			}
			if (_self.IsAllocated) _self.Free();
		}

		private bool CreateDsp(FMOD.System core)
		{
			var description = new FMOD.DSP_DESCRIPTION
			{
				name = new byte[32],
				version = 1,
				numinputbuffers = 1,
				numoutputbuffers = 1,
				read = s_read,
			};
			byte[] name = System.Text.Encoding.ASCII.GetBytes("FaceCue Voice Tap");
			Array.Copy(name, description.name, name.Length);

			if (core.createDSP(ref description, out _dsp) != FMOD.RESULT.OK)
			{
				_dsp = default;
				_failed = true;
				return false;
			}
			_self = GCHandle.Alloc(this);
			_dsp.setUserData(GCHandle.ToIntPtr(_self));
			return true;
		}

		private long MixPosition(uint position) => (long)Math.Round(position * (double)_mixRate / _fileRate);

		private static int Clamp(long position) => position > int.MaxValue ? int.MaxValue : (int)position;

		[AOT.MonoPInvokeCallback(typeof(FMOD.DSP_READ_CALLBACK))]
		private static FMOD.RESULT OnRead(ref FMOD.DSP_STATE state, IntPtr inBuffer, IntPtr outBuffer, uint length,
			int inChannels, ref int outChannels)
		{
			outChannels = inChannels;
			FmodVoiceTap tap = null;
			if (new FMOD.DSP(state.instance).getUserData(out IntPtr user) == FMOD.RESULT.OK && user != IntPtr.Zero)
				tap = GCHandle.FromIntPtr(user).Target as FmodVoiceTap;
			if (tap == null) return FMOD.RESULT.OK;


			float[] block = tap._block;
			int count = (int)length * inChannels;
			for (int at = 0; at < count; at += block.Length)
			{
				int part = Math.Min(block.Length, count - at);
				Marshal.Copy(inBuffer + at * sizeof(float), block, 0, part);
				Marshal.Copy(block, 0, outBuffer + at * sizeof(float), part);
			}
			if (count > block.Length || inChannels <= 0) return FMOD.RESULT.OK;

			tap.Keep(ref state, block, inChannels, (int)length);
			return FMOD.RESULT.OK;
		}



		private void Keep(ref FMOD.DSP_STATE state, float[] block, int channels, int frames)
		{
			HeardVoiceRing ring = _ring;
			if (ring == null) return;
			if (_getClock == null) _getClock = ClockFunction(ref state);
			if (_getClock == null || _getClock(ref state, out ulong clock, out uint offset, out uint voiced) != FMOD.RESULT.OK) return;

			int from = (int)Math.Min(offset, (uint)frames);
			int count = (int)Math.Min(voiced, (uint)(frames - from));
			ring.Write(block, channels, from, count, (long)clock);
			Interlocked.Increment(ref _blocksHeard);
		}



		private static FMOD.DSP_GETCLOCK_FUNC ClockFunction(ref FMOD.DSP_STATE state)
		{
			if (s_functions == null || s_functions.FieldType != typeof(IntPtr)) return null;
			var table = (IntPtr)s_functions.GetValue(state);
			if (table == IntPtr.Zero) return null;
			return Marshal.PtrToStructure<FMOD.DSP_STATE_FUNCTIONS>(table).getclock;
		}
	}
}
#endif
