#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace Bnu.GuideAI
{
    // Opening and closing the Quest Link endpoint can each take a second. Keep it
    // prepared on one worker across pauses in continuous monitoring.
    internal sealed class GuideWindowsMicrophone : IDisposable
    {
        internal sealed class Capture
        {
            internal readonly ConcurrentQueue<float[]> Packets = new ConcurrentQueue<float[]>();
            internal volatile bool Stopped;
            internal volatile bool Complete;
            internal volatile bool Overrun;
        }

        readonly Queue<Capture> pending = new Queue<Capture>();
        internal readonly string Device;
        readonly int rate;
        volatile bool closing;
        internal volatile bool Ready;
        internal volatile string Error;

        internal GuideWindowsMicrophone(string device, int rate)
        {
            Device = device;
            this.rate = rate;
            new Thread(Run) { IsBackground = true, Name = "Guide microphone" }.Start();
        }

        internal Capture BeginMonitoring()
        {
            var capture = new Capture();
            lock (pending)
            {
                if (closing || !Ready || Error != null) throw new InvalidOperationException();
                pending.Enqueue(capture);
                Monitor.Pulse(pending);
            }
            return capture;
        }

        public void Dispose()
        {
            lock (pending)
            {
                closing = true;
                Monitor.Pulse(pending);
            }
        }

        // No driver calls under the lock. Unity never waits for a capture or device shutdown.
        Capture Next()
        {
            lock (pending)
            {
                while (!closing && pending.Count == 0) Monitor.Wait(pending);
                return closing ? null : pending.Dequeue();
            }
        }

        void Run()
        {
            IntPtr handle = IntPtr.Zero;
            var packets = new IntPtr[16]; // 320 ms of input, 20 ms per packet.
            var scratch = new short[rate / 50];
            int prepared = 0;
            try
            {
                uint id = FindDevice(Device);
                var format = new WaveFormat
                {
                    tag = 1, channels = 1, rate = (uint)rate, bytesPerSecond = (uint)rate * 2,
                    blockAlign = 2, bits = 16
                };
                Check(waveInOpen(out handle, id, ref format, IntPtr.Zero, IntPtr.Zero, 0));
                for (int i = 0; i < packets.Length; i++)
                {
                    int size = scratch.Length * sizeof(short);
                    var ptr = packets[i] = Marshal.AllocHGlobal(HeaderSize + size);
                    Marshal.StructureToPtr(new WaveHeader { data = ptr + HeaderSize, length = (uint)size }, ptr, false);
                    Check(waveInPrepareHeader(handle, ptr, HeaderSize));
                    prepared++;
                }

                Ready = true;
                Capture capture;
                while ((capture = Next()) != null)
                {
                    if (!capture.Stopped) Record(handle, packets, scratch, capture);
                    // Publish completion only after the last partial packet is queued.
                    capture.Complete = true;
                }
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
            finally
            {
                Ready = false;
                if (handle != IntPtr.Zero)
                {
                    waveInReset(handle);
                    for (int i = 0; i < packets.Length; i++)
                    {
                        // Never free memory still owned by the driver.
                        if (i >= prepared || waveInUnprepareHeader(handle, packets[i], HeaderSize) == 0)
                            Marshal.FreeHGlobal(packets[i]);
                    }
                    waveInClose(handle);
                }
            }
        }

        void Record(IntPtr handle, IntPtr[] packets, short[] scratch, Capture capture)
        {
            foreach (var packet in packets) QueueBuffer(handle, packet);
            if (closing || capture.Stopped)
            {
                Check(waveInReset(handle));
                return;
            }
            int next = 0;
            var clock = Stopwatch.StartNew();
            long lastData = 0;
            Check(waveInStart(handle));
            while (!closing && !capture.Stopped)
            {
                if (CopyPacket(packets[next], scratch, capture))
                {
                    QueueBuffer(handle, packets[next]);
                    next = (next + 1) % packets.Length;
                    lastData = clock.ElapsedMilliseconds;
                    continue;
                }
                if (clock.ElapsedMilliseconds - lastData > 1500)
                    throw new InvalidOperationException("麦克风无响应");
                Thread.Sleep(4);
            }

            // Reset stops input and returns queued buffers, including the short tail.
            Check(waveInReset(handle));
            for (int i = 0; i < packets.Length; i++)
                CopyPacket(packets[(next + i) % packets.Length], scratch, capture);
        }

        static void QueueBuffer(IntPtr handle, IntPtr packet)
        {
            Marshal.WriteInt32(packet, RecordedOffset, 0);
            Check(waveInAddBuffer(handle, packet, HeaderSize));
        }

        static bool CopyPacket(IntPtr packet, short[] scratch, Capture capture)
        {
            const int Done = 1;
            if ((Marshal.ReadInt32(packet, FlagsOffset) & Done) == 0) return false;
            int count = Marshal.ReadInt32(packet, RecordedOffset) / sizeof(short);
            if (count <= 0) return false;
            Marshal.Copy(packet + HeaderSize, scratch, 0, count);
            var mono = new float[count];
            for (int i = 0; i < count; i++) mono[i] = scratch[i] / 32768f;
            if (capture.Packets.Count >= 25)
            {
                capture.Overrun = true;
                while (capture.Packets.TryDequeue(out _)) { }
            }
            capture.Packets.Enqueue(mono);
            return true;
        }

        static uint FindDevice(string selected)
        {
            // WinMM limits names to 31 characters. Never guess between similar inputs.
            uint match = uint.MaxValue;
            uint count = waveInGetNumDevs();
            for (uint i = 0; i < count; i++)
            {
                if (waveInGetDevCapsW((UIntPtr)i, out var caps, Marshal.SizeOf<WaveCaps>()) != 0) continue;
                if (caps.name != selected && !(caps.name.Length == 31 &&
                    selected.StartsWith(caps.name, StringComparison.Ordinal))) continue;
                if (match != uint.MaxValue) throw new InvalidOperationException("麦克风名称重复");
                match = i;
            }
            if (match == uint.MaxValue) throw new InvalidOperationException("未找到所选麦克风");
            return match;
        }

        static void Check(uint result)
        {
            if (result != 0) throw new InvalidOperationException("麦克风设备错误 " + result);
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct WaveCaps
        {
            public ushort manufacturer, product;
            public uint version;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string name;
            public uint formats;
            public ushort channels, reserved;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 2)]
        struct WaveFormat
        {
            public ushort tag, channels;
            public uint rate, bytesPerSecond;
            public ushort blockAlign, bits, extra;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct WaveHeader
        {
            public IntPtr data;
            public uint length, recorded;
            public UIntPtr user;
            public uint flags, loops;
            public IntPtr next, reserved;
        }

        static readonly int HeaderSize = Marshal.SizeOf<WaveHeader>();
        static readonly int FlagsOffset = (int)Marshal.OffsetOf<WaveHeader>(nameof(WaveHeader.flags));
        static readonly int RecordedOffset = (int)Marshal.OffsetOf<WaveHeader>(nameof(WaveHeader.recorded));

        const string WinMM = "winmm.dll";
        [DllImport(WinMM)] static extern uint waveInGetNumDevs();
        [DllImport(WinMM, ExactSpelling = true)] static extern uint waveInGetDevCapsW(UIntPtr id, out WaveCaps caps, int size);
        [DllImport(WinMM)] static extern uint waveInOpen(out IntPtr handle, uint id, ref WaveFormat format, IntPtr callback, IntPtr instance, uint flags);
        [DllImport(WinMM)] static extern uint waveInPrepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport(WinMM)] static extern uint waveInAddBuffer(IntPtr handle, IntPtr header, int size);
        [DllImport(WinMM)] static extern uint waveInStart(IntPtr handle);
        [DllImport(WinMM)] static extern uint waveInReset(IntPtr handle);
        [DllImport(WinMM)] static extern uint waveInUnprepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport(WinMM)] static extern uint waveInClose(IntPtr handle);
    }
}
#endif
