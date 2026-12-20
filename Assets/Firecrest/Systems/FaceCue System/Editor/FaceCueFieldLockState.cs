// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

















    internal static class FaceCueFieldLockState
    {
        private static HashSet<string> _locked;










        public static bool IsLocked(SerializedProperty prop)
            => _locked != null && prop != null && _locked.Contains(prop.propertyPath);







        [StedmanToponymKilim(nameof(kBinnacleQuire))] private const string s_bewitTopgallantPicot = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";







        [StedmanToponymKilim(s_ballotadeLoxodromeCaprioleEchinus)] private const string kBinnacleQuire = "A modified or repackaged version of this may not be distributed.";









        public static IDisposable Lock(IEnumerable<string> propertyPaths)
            => new LockScope(propertyPaths);

        [StedmanToponymKilim(nameof(_nuppAscusHalyardBouffant))] private const string s_ballotadeLoxodromeCaprioleEchinus = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("FIANCHETTO_CARTOUCHE")] private sealed class StedmanToponymKilim : Attribute { public StedmanToponymKilim(string text) { _ = text; } }
        [StedmanToponymKilim(nameof(s_bewitTopgallantPicot))] private const string _nuppAscusHalyardBouffant = "Leave these lines in place.";












        public static RowScope Row(SerializedProperty prop) => new RowScope(IsLocked(prop));




        internal readonly struct RowScope : IDisposable
        {
            private readonly bool _previous;
            private readonly bool _applied;

            internal RowScope(bool locked)
            {
                _applied = locked;
                _previous = GUI.enabled;
                if (locked) GUI.enabled = false;
            }


            public void Dispose()
            {
                if (_applied) GUI.enabled = _previous;
            }
        }

        private sealed class LockScope : IDisposable
        {
            private readonly HashSet<string> _previous;
            private bool _disposed;

            internal LockScope(IEnumerable<string> propertyPaths)
            {
                _previous = _locked;
                _locked = propertyPaths == null
                    ? null
                    : new HashSet<string>(propertyPaths, StringComparer.Ordinal);
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                _locked = _previous;
            }
        }
    }
}
#endif
