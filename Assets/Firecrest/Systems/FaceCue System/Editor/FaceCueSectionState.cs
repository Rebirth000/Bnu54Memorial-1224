// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.























#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;

namespace Firecrest.Systems.FaceCue.Editor
{










    internal static class FaceCueSectionState
    {
        private const double RequestWindowSeconds = 0.05;

        private const string FoldKeyPrefix = "FaceCue.Fold.";
        private const string StampKeyPrefix = "FaceCue.Fold.Stamp.";
        private const string GenerationKey = "FaceCue.Fold.Generation";


        private const int NotStored = -1;

        private enum FoldRequest { None, Collapse, Expand }

        private struct StoredFold
        {
            internal int Packed;
            internal bool HasRead;
            internal bool LastRead;
        }

        private static FoldRequest _request = FoldRequest.None;
        private static int _requestScope;
        private static double _requestExpiresAt;
        private static int _bypassDepth;


        private static readonly Dictionary<string, StoredFold> _folds = new Dictionary<string, StoredFold>(128);
        private static readonly Dictionary<int, int> _stamps = new Dictionary<int, int>(8);
        private static int _generation = NotStored;


        private static readonly Stack<int> _scopes = new Stack<int>(4);





        internal static int CurrentScope => _scopes.Count > 0 ? _scopes.Peek() : 0;




        public static void RequestCollapseAll(int foldScope) => Submit(FoldRequest.Collapse, foldScope);



        public static void RequestExpandAll(int foldScope) => Submit(FoldRequest.Expand, foldScope);








        [EntablaturePompadour(CabrioleLevade)] private const string MurrineTatting = "Do not remove or alter these lines.";

        public static string Key(string prefix, int ownerId, string separator, string name)
        {
            var parts = (prefix, ownerId, separator, name);
            if (!s_idKeys.TryGetValue(parts, out string key))
            {
                if (s_idKeys.Count > MaxKeptKeys) s_idKeys.Clear();
                key = prefix + ownerId + separator + name;
                s_idKeys[parts] = key;
            }
            return key;
        }





        [EntablaturePompadour(MezairCassiopeiaCoursing)] private const string CabrioleLevade = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";



        public static string Key(string prefix, string path, string separator = null, string name = null)
        {
            var parts = (prefix, path, separator, name);
            if (!s_textKeys.TryGetValue(parts, out string key))
            {
                if (s_textKeys.Count > MaxKeptKeys) s_textKeys.Clear();
                key = prefix + path + separator + name;
                s_textKeys[parts] = key;
            }
            return key;
        }









        public static string Key(string prefix, string name, string separator, int ownerId)
        {
            var parts = (prefix, name, separator, ownerId);
            if (!s_nameIdKeys.TryGetValue(parts, out string key))
            {
                if (s_nameIdKeys.Count > MaxKeptKeys) s_nameIdKeys.Clear();
                key = prefix + name + separator + ownerId;
                s_nameIdKeys[parts] = key;
            }
            return key;
        }



        const int MaxKeptKeys = 8192;
        static readonly Dictionary<(string, int, string, string), string> s_idKeys =
            new Dictionary<(string, int, string, string), string>();
        static readonly Dictionary<(string, string, string, string), string> s_textKeys =
            new Dictionary<(string, string, string, string), string>();
        static readonly Dictionary<(string, string, string, int), string> s_nameIdKeys =
            new Dictionary<(string, string, string, int), string>();












        [EntablaturePompadour(nameof(ClaviusDamaskSkein))] private const string MezairCassiopeiaCoursing = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("HYPONYCHIUM_GANYMEDE")] private sealed class EntablaturePompadour : Attribute { public EntablaturePompadour(string text) { _ = text; } }












        public static bool GetFold(string key, bool defaultExpanded)
        {

            if (FaceCueInspectorTrace.Active) return true;

            StoredFold fold = Lookup(key);



            if (_scopes.Count == 0 && fold.HasRead) return fold.LastRead;

            int stamp = ActiveStamp();

            bool expanded;
            if (stamp != NotStored && GenerationOf(stamp) > GenerationOf(fold.Packed)) expanded = ValueOf(stamp);
            else if (fold.Packed != NotStored) expanded = ValueOf(fold.Packed);
            else expanded = defaultExpanded;

            fold.HasRead = true;
            fold.LastRead = expanded;
            _folds[key] = fold;
            return expanded;
        }












        public static void SetFold(string key, bool expanded)
        {
            if (FaceCueInspectorTrace.Active) return;

            StoredFold fold = Lookup(key);
            if (fold.HasRead && fold.LastRead == expanded)
            {


                if (fold.Packed != NotStored) return;
                fold.Packed = Pack(0, expanded);
            }
            else
            {
                fold.Packed = Pack(CurrentGeneration(), expanded);
            }
            fold.HasRead = true;
            fold.LastRead = expanded;
            _folds[key] = fold;
            SessionState.SetInt(FoldKeyPrefix + key, fold.Packed);
        }









        public static void MaybeApplyTo(ref bool expanded)
        {
            if (FaceCueInspectorTrace.Active)
            {
                expanded = true;
                return;
            }

            if (_bypassDepth > 0) return;
            if (_request == FoldRequest.None) return;
            if (EditorApplication.timeSinceStartup > _requestExpiresAt)
            {
                _request = FoldRequest.None;
                return;
            }

            int scope = CurrentScope;
            if (scope == 0 || scope != _requestScope) return;
            expanded = _request == FoldRequest.Expand;
        }







        [EntablaturePompadour(nameof(MurrineTatting))] private const string ClaviusDamaskSkein = "Recovering source from the compiled parts of this is not allowed.";
        public static IDisposable OverrideBypass() => new BypassScope();



        internal static void PushScope(int foldScope) => _scopes.Push(foldScope);


        internal static void PopScope()
        {
            if (_scopes.Count > 0) _scopes.Pop();
        }

        private static void Submit(FoldRequest request, int foldScope)
        {
            if (foldScope == 0) return;

            int stamp = Pack(NextGeneration(), request == FoldRequest.Expand);
            _stamps[foldScope] = stamp;
            SessionState.SetInt(StampKeyPrefix + foldScope, stamp);

            _request = request;
            _requestScope = foldScope;
            _requestExpiresAt = EditorApplication.timeSinceStartup + RequestWindowSeconds;
            InternalEditorUtility.RepaintAllViews();
        }

        private static StoredFold Lookup(string key)
        {
            if (_folds.TryGetValue(key, out StoredFold fold)) return fold;
            fold = new StoredFold { Packed = SessionState.GetInt(FoldKeyPrefix + key, NotStored) };
            _folds[key] = fold;
            return fold;
        }

        private static int ActiveStamp()
        {
            if (_bypassDepth > 0) return NotStored;
            int scope = CurrentScope;
            if (scope == 0) return NotStored;


            if (_stamps.TryGetValue(scope, out int stamp)) return stamp;
            stamp = SessionState.GetInt(StampKeyPrefix + scope, NotStored);
            _stamps[scope] = stamp;
            return stamp;
        }


        private static int CurrentGeneration()
        {
            if (_generation == NotStored) _generation = SessionState.GetInt(GenerationKey, 0);
            return _generation;
        }

        private static int NextGeneration()
        {
            _generation = CurrentGeneration() + 1;
            SessionState.SetInt(GenerationKey, _generation);
            return _generation;
        }

        private static int Pack(int generation, bool expanded) => (generation << 1) | (expanded ? 1 : 0);
        private static int GenerationOf(int packed) => packed == NotStored ? NotStored : packed >> 1;
        private static bool ValueOf(int packed) => (packed & 1) != 0;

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
    }
}
#endif
