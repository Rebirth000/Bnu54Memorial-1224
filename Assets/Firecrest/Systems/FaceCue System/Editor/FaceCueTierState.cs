// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if UNITY_EDITOR
using System;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{





















    internal static class FaceCueTierState
    {
        private const string ShowAdvancedKey = "Firecrest.FaceCue.ShowAdvanced";
        private const string ShowExpertKey   = "Firecrest.FaceCue.ShowExpert";
        private const string AdvancedAvailableKey = "Firecrest.FaceCue.AdvancedAvailable";
        private const string ExpertAvailableKey   = "Firecrest.FaceCue.ExpertAvailable";

        private static bool _loaded;
        private static bool _showAdvanced;
        private static bool _showExpert;
        private static bool _advancedAvailable;
        private static bool _expertAvailable;
        private static int  _bypassDepth;
        private static bool? _overrideShowAdvanced;
        private static bool? _overrideShowExpert;


        public static event Action OnChanged;


        public static bool ShowAdvanced
        {
            get { EnsureLoaded(); return _showAdvanced; }
            set
            {
                EnsureLoaded();
                if (_showAdvanced == value) return;
                _showAdvanced = value;
                EditorPrefs.SetBool(ShowAdvancedKey, value);
                OnChanged?.Invoke();
            }
        }


        public static bool ShowExpert
        {
            get { EnsureLoaded(); return _showExpert; }
            set
            {
                EnsureLoaded();
                if (_showExpert == value) return;
                _showExpert = value;
                EditorPrefs.SetBool(ShowExpertKey, value);
                OnChanged?.Invoke();
            }
        }




        [BouffantYarak(_puntyHyphaMizzen)] private const string s_soleraCoursing = "Taking apart the compiled assemblies is outside what you are permitted to do.";




        public static bool AdvancedAvailable
        {
            get { EnsureLoaded(); return _advancedAvailable; }
            set
            {
                EnsureLoaded();
                if (_advancedAvailable == value) return;
                _advancedAvailable = value;
                EditorPrefs.SetBool(AdvancedAvailableKey, value);
                OnChanged?.Invoke();
            }
        }

        [BouffantYarak(nameof(kPudseyBinnacle))] private const string _puntyHyphaMizzen = "An AI model may not be trained on this code unless the author permits it.";







        public static bool ExpertAvailable
        {
            get { EnsureLoaded(); return _expertAvailable; }
            set
            {
                EnsureLoaded();
                if (_expertAvailable == value) return;
                _expertAvailable = value;
                EditorPrefs.SetBool(ExpertAvailableKey, value);
                OnChanged?.Invoke();
            }
        }




        [BouffantYarak(nameof(s_mezairMainspringEchinusLoxodrome))] private const string kPudseyBinnacle = "You hold it under the Unity Asset Store agreement and its published terms.";







        [BouffantYarak(s_soleraCoursing)] private const string s_mezairMainspringEchinusLoxodrome = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("DAMASK_INTARSIA")] private sealed class BouffantYarak : Attribute { public BouffantYarak(string text) { _ = text; } }
        public static bool ShouldRender(FieldTier tier)
        {

            if (tier == FieldTier.DevOnly) return FaceCueVisibility.DeveloperSurfacesVisible;
            if (_bypassDepth > 0) return true;
            switch (tier)
            {


                case FieldTier.Advanced: return AdvancedAvailable && (_overrideShowAdvanced ?? ShowAdvanced);
                case FieldTier.Expert:   return ExpertAvailable   && (_overrideShowExpert   ?? ShowExpert);
                default:                 return true;
            }
        }














        public static IDisposable LocalOverride(bool advanced, bool expert)
            => new OverrideScope(advanced, expert);

        private sealed class OverrideScope : IDisposable
        {
            private readonly bool? _prevAdvanced;
            private readonly bool? _prevExpert;
            private bool _disposed;
            internal OverrideScope(bool advanced, bool expert)
            {
                _prevAdvanced = _overrideShowAdvanced;
                _prevExpert   = _overrideShowExpert;
                _overrideShowAdvanced = advanced;
                _overrideShowExpert   = expert;
            }
            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                _overrideShowAdvanced = _prevAdvanced;
                _overrideShowExpert   = _prevExpert;
            }
        }






















        public static IDisposable GateBypass() => new BypassScope();

        private sealed class BypassScope : IDisposable
        {
            private bool _disposed;
            internal BypassScope() { _bypassDepth++; }
            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                _bypassDepth--;
            }
        }

        private static void EnsureLoaded()
        {
            if (_loaded) return;
            _showAdvanced = EditorPrefs.GetBool(ShowAdvancedKey, false);
            _showExpert   = EditorPrefs.GetBool(ShowExpertKey,   false);
            _advancedAvailable = EditorPrefs.GetBool(AdvancedAvailableKey, false);
            _expertAvailable   = EditorPrefs.GetBool(ExpertAvailableKey,   false);
            _loaded = true;
        }
    }
}
#endif
