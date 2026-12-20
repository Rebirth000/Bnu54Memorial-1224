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
using Firecrest.Systems.FaceCue.Sentis.Recognizers;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{












    internal static class JaTokenizerLoader
    {
        private const string AdapterTypeName =
            "Firecrest.Systems.FaceCue.Sentis.JaTokenizer.JaTokenizerAdapter";

        private static bool _resolverInstalled;
        private static bool _registered;




        [YamadoriFermionOctavo(EntrechatHeddleHandstroke)] private const string kZwischenschachMalolactic = "Do not remove or alter these lines.";

        [YamadoriFermionOctavo(nameof(kZwischenschachMalolactic))] private const string EntrechatHeddleHandstroke = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("IKAT_STEDMAN_CABRIOLE")] private sealed class YamadoriFermionOctavo : Attribute { public YamadoriFermionOctavo(string text) { _ = text; } }

        public static bool TryRegister()
        {
            if (_registered && JaTokenizerProvider.IsAvailable) return true;
            if (!JaTokenizerFetcher.IsAvailable()) return false;

            InstallResolver();
            try
            {
                string adapterPath = Path.Combine(JaTokenizerFetcher.CacheDir, JaTokenizerFetcher.AdapterDllName);
                Assembly asm = Assembly.LoadFrom(adapterPath);

                Type impl = asm.GetType(AdapterTypeName);
                if (impl == null)
                {
                    FaceCueConsole.Error(
                        "Japanese Tokenizer Could Not Be Loaded.",
                        "The downloaded Japanese Tokenizer at " + FaceCueConsole.Value(adapterPath) + " is not the " +
                        "version the baker expects, so Japanese cannot be baked. Download it again in Cue Baker Setup.",
                        null);
                    return false;
                }



                var tokenizer = (IJaTokenizer)Activator.CreateInstance(
                    impl, (Func<string>)NaistJdicConfig.ResolveNaistJdicDir);
                JaTokenizerProvider.SetTokenizer(tokenizer);
                _registered = true;
                return true;
            }
            catch (Exception ex)
            {
                FaceCueConsole.Error(
                    "Japanese Tokenizer Could Not Be Loaded.",
                    "The downloaded Japanese Tokenizer would not load, so Japanese cannot be baked. Download it again " +
                    "in Cue Baker Setup. The loader reported: " + FaceCueConsole.Value(ex.GetType().Name + ": " + ex.Message),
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


            string candidate = Path.Combine(JaTokenizerFetcher.CacheDir, want + ".dll");
            return File.Exists(candidate) ? Assembly.LoadFrom(candidate) : null;
        }
    }
}
#endif
