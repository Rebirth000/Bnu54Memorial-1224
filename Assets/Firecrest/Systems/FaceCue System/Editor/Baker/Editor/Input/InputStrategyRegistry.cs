// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{




    [InitializeOnLoad]
    internal static class InputStrategyRegistry
    {
        private static List<IInputStrategy>? _cached;

        static InputStrategyRegistry()
        {


            AssemblyReloadEvents.afterAssemblyReload += () => _cached = null;
        }






        public static IReadOnlyList<IInputStrategy> Discover()
        {
            if (_cached != null) return _cached;

            var instances = new List<IInputStrategy>();
            foreach (Type t in TypeCache.GetTypesDerivedFrom<IInputStrategy>())
            {
                if (t.IsInterface || t.IsAbstract) continue;

                if (t.IsNestedPrivate) continue;


                if (t.GetConstructor(Type.EmptyTypes) == null) continue;

                try
                {
                    var strat = (IInputStrategy)Activator.CreateInstance(t)!;
                    instances.Add(strat);
                }
                catch (Exception ex)
                {
                    FaceCueConsole.Warning(
                        "Input Source " + FaceCueConsole.Value(t.FullName) + " Not Available.",
                        "The baker could not create this input source, so it is left out of the batch's source " +
                        "list. If it is your own source, check that it has a public constructor that takes no " +
                        "arguments and does not throw. The error said: " + FaceCueConsole.Value(ex.Message),
                        null);
                }
            }




            instances.Sort((a, b) =>
            {
                int ra = DisplayOrderRank(a.DisplayName);
                int rb = DisplayOrderRank(b.DisplayName);
                if (ra != rb) return ra.CompareTo(rb);
                return StringComparer.Ordinal.Compare(a.DisplayName, b.DisplayName);
            });

            _cached = instances;
            return _cached;
        }

        private static int DisplayOrderRank(string displayName)
        {
            switch (displayName)
            {
                case "TXT Sidecar": return 0;
                case "Spreadsheet": return 1;
                case "Articy XML":  return 2;
                case "Articy Importer": return 3;
                case "Dialogue System": return 4;
                case "Adventure Creator": return 5;
                case "Naninovel": return 6;
                default:            return 1000;
            }
        }



        [DenebPicotColophon(nameof(entrechatPiaffeRopesight))] private const string EndpaperMezairStipeColophon = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
        [DenebPicotColophon(nameof(EndpaperMezairStipeColophon))] private const string entrechatPiaffeRopesight = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("MOYOGI_CULLET_BACKSTROKE")] private sealed class DenebPicotColophon : Attribute { public DenebPicotColophon(string text) { _ = text; } }
        public static void Invalidate() => _cached = null;
    }
}
#endif
