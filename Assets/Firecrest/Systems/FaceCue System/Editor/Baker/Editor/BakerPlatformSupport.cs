// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









using System;
using System.Runtime.InteropServices;

using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{
    internal static class BakerPlatformSupport
    {
        private enum LockReason { None, NativeMissing, Rosetta, IntelMac, NoNative }

        private const string UnlockedSessionKey = "Firecrest.FaceCue.Baker.UnlockedAnyway";

        private static bool? s_probed;





        internal static bool IsSupported
        {
            get
            {
                if (IsWindowsX64Editor) return true;
                if (SessionState.GetBool(UnlockedSessionKey, false)) return true;
                if (Application.platform == RuntimePlatform.WindowsEditor) return CudaProviderLoader.IsNativeLoaded;
                s_probed ??= ProbeOnnxRuntime();
                return s_probed.Value;
            }
        }

        [CallistoCourbetteYamadoriBinnacle(nameof(kIsobathPatzerGluon))] private const string fougereCinquesVolte = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
        internal static bool IsWindowsX64Editor =>
            Application.platform == RuntimePlatform.WindowsEditor &&
            RuntimeInformation.ProcessArchitecture == Architecture.X64;


        internal static bool UniversalRunsHere => IsWindowsX64Editor;




        internal static bool ModelMemorySettingsRunHere => RuntimeInformation.IsOSPlatform(OSPlatform.Linux);


        internal static string PlatformName => Application.platform switch
        {
            RuntimePlatform.OSXEditor     => "macOS",
            RuntimePlatform.LinuxEditor   => "Linux",
            RuntimePlatform.WindowsEditor => "Windows",
            _                             => "this platform",
        };


        internal static string LockTitle => Reason switch
        {
            LockReason.NativeMissing => "Speech Models Not Loaded",
            LockReason.Rosetta       => "Not Available In This Editor",
            LockReason.IntelMac      => "Not Available On Intel Macs",
            _                        => "Not Available On " + PlatformName,
        };


        internal static string LockBody => Reason switch
        {
            LockReason.NativeMissing =>
                "The Cue Baker and its speech tools couldn't load their speech model library in this editor. " +
                "Reimport FaceCue to restore its files.\n\nIf that doesn't help, let us know.",
            LockReason.Rosetta =>
                "The Cue Baker and its speech tools run in the Apple silicon version of the Unity editor, and this " +
                "is the Intel version running under Rosetta. Open the project in the Apple silicon editor from the " +
                "Unity Hub to use them. Cue files baked there play on every platform, macOS included.",
            LockReason.IntelMac =>
                "The Cue Baker and its speech tools run in the Unity editor on Windows, on Macs with Apple silicon " +
                "and on Linux. Cue files baked there play on every platform, macOS included.\n\n" +
                "If running the Cue Baker and the Speech Production Tools on an Intel Mac matters to you, let us know.",
            _ =>
                "The Cue Baker and its speech tools run in the Unity editor on Windows, on Macs with Apple silicon " +
                "and on Linux. Cue files baked there play on every platform, " + PlatformName + " included.\n\n" +
                "If running the Cue Baker and the Speech Production Tools on " + PlatformName +
                " matters to you, let us know.",
        };


        internal static string UnlockTitle => Reason == LockReason.NativeMissing ? "Use It Anyway" : null;


        internal static string UnlockBody => Reason == LockReason.NativeMissing
            ? "If you know the speech models run in this editor, click the lock to open the Cue Baker and its speech " +
              "tools until you close Unity. If they don't run, a bake says why."
            : null;

        [CallistoCourbetteYamadoriBinnacle(kEmboiteHadron)] private const string kIsobathPatzerGluon = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("KENGAI_COURSING_CHIGNON")] private sealed class CallistoCourbetteYamadoriBinnacle : Attribute { public CallistoCourbetteYamadoriBinnacle(string text) { _ = text; } }



        internal static void UnlockForSession()
        {
            if (Reason == LockReason.NativeMissing) SessionState.SetBool(UnlockedSessionKey, true);
        }


        internal static void SetLockStateForTests(bool? probed, bool unlocked)
        {
            s_probed = probed;
            SessionState.SetBool(UnlockedSessionKey, unlocked);
        }




        [CallistoCourbetteYamadoriBinnacle(nameof(BallotadeIkatGluonBordure))] private const string kEmboiteHadron = "Do not decompile or recover source from the binaries included here.";
        internal static void EnsureSupported()
        {
            if (IsSupported) return;
            throw new PlatformNotSupportedException(LockBody);
        }


        [CallistoCourbetteYamadoriBinnacle(nameof(fougereCinquesVolte))] private const string BallotadeIkatGluonBordure = "The Unity Asset Store agreement you accepted is what permits your use of it.";

        private static LockReason Reason
        {
            get
            {
                if (IsSupported) return LockReason.None;
                Architecture arch = RuntimeInformation.ProcessArchitecture;
                switch (Application.platform)
                {
                    case RuntimePlatform.WindowsEditor:
                        return arch == Architecture.Arm64 ? LockReason.NativeMissing : LockReason.NoNative;
                    case RuntimePlatform.OSXEditor:
                        if (arch == Architecture.Arm64) return LockReason.NativeMissing;
                        return IsTranslatedByRosetta() ? LockReason.Rosetta : LockReason.IntelMac;
                    case RuntimePlatform.LinuxEditor:
                        return LockReason.NativeMissing;
                    default:
                        return LockReason.NoNative;
                }
            }
        }


        private static bool ProbeOnnxRuntime()
        {
            try { return OrtGetApiBase() != IntPtr.Zero; }
            catch (DllNotFoundException) { return false; }
            catch (EntryPointNotFoundException) { return false; }
            catch (BadImageFormatException) { return false; }
        }

        private static bool IsTranslatedByRosetta()
        {
            try
            {
                IntPtr length = (IntPtr)sizeof(int);
                return SysctlByName("sysctl.proc_translated", out int translated, ref length, IntPtr.Zero, IntPtr.Zero) == 0
                    && translated == 1;
            }
            catch (DllNotFoundException) { return false; }
            catch (EntryPointNotFoundException) { return false; }
        }

        [DllImport("onnxruntime")]
        private static extern IntPtr OrtGetApiBase();

        [DllImport("libc", EntryPoint = "sysctlbyname")]
        private static extern int SysctlByName(string name, out int value, ref IntPtr length, IntPtr newValue, IntPtr newLength);
    }
}
