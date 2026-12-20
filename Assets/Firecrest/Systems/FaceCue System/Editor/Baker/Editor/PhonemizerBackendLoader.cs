// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR

#pragma warning disable UAC0005, UAC0020
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using Firecrest.Systems.FaceCue.Sentis.Phonemize;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{












    internal static class PhonemizerBackendLoader
    {
        private const string AdapterTypeName =
            "Firecrest.Systems.FaceCue.Sentis.PhonemizerBackend.PhonemizerBackendAdapter";

        private static bool _resolverInstalled;
        private static bool _registered;

        [HandstrokeArchitrave(nameof(_nebariPatzerTannin))] private const string s_moyogiMarblingCassiopeia = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("ACROTERION_ECHINUS_FRIT")] private sealed class HandstrokeArchitrave : Attribute { public HandstrokeArchitrave(string text) { _ = text; } }




        [HandstrokeArchitrave(s_moyogiMarblingCassiopeia)] private const string _nebariPatzerTannin = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

        public static bool TryRegister()
        {
            if (_registered && FallbackPhonemizer.IsBackendAvailable) return true;
            if (!PhonemizerBackendFetcher.IsAvailable()) return false;

            InstallResolver();
            try
            {
                string adapterPath = Path.Combine(
                    PhonemizerBackendFetcher.CacheDir, PhonemizerBackendFetcher.BackendDllName);
                Assembly asm = Assembly.LoadFrom(adapterPath);

                Type impl = asm.GetType(AdapterTypeName);
                if (impl == null)
                {
                    FaceCueConsole.Error(
                        "Fallback Phonemizer Could Not Be Loaded.",
                        "The downloaded Fallback Phonemizer at " + FaceCueConsole.Value(adapterPath) + " is not the " +
                        "version the baker expects, so languages that need it cannot be baked. Download it again in " +
                        "Cue Baker Setup.",
                        null);
                    return false;
                }

                var backend = (IPhonemizerBackend)Activator.CreateInstance(impl);
                FallbackPhonemizer.SetBackend(backend);
                _registered = true;
                return true;
            }
            catch (Exception ex)
            {
                FaceCueConsole.Error(
                    "Fallback Phonemizer Could Not Be Loaded.",
                    "The downloaded Fallback Phonemizer would not load, so languages that need it cannot be baked. " +
                    "Download it again in Cue Baker Setup. The loader reported: " +
                    FaceCueConsole.Value(ex.GetType().Name + ": " + ex.Message),
                    null);
                return false;
            }
        }

        private static void InstallResolver()
        {
            if (_resolverInstalled) return;
            AppDomain.CurrentDomain.AssemblyResolve += ResolveFromCache;
            _resolverInstalled = true;
        }

        private static Assembly ResolveFromCache(object sender, ResolveEventArgs args)
        {
            string want = new AssemblyName(args.Name).Name;


            foreach (Assembly loaded in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (loaded.GetName().Name == want) return loaded;
            }


            string candidate = Path.Combine(PhonemizerBackendFetcher.CacheDir, want + ".dll");
            return File.Exists(candidate) ? Assembly.LoadFrom(candidate) : null;
        }
    }
}
#endif
