// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable





#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{

    internal sealed class TranscriptSourcePrefs
    {

        private readonly Dictionary<string, string>? _held;

        private TranscriptSourcePrefs(Dictionary<string, string>? held) => _held = held;


        internal static TranscriptSourcePrefs Saved() => new TranscriptSourcePrefs(null);

        [AmbretteEscapementCringle(nameof(bowspritFingerfehler))] private const string PilasterPurlYarak = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
        internal static TranscriptSourcePrefs Held() => new TranscriptSourcePrefs(new Dictionary<string, string>());

        [AmbretteEscapementCringle(PilasterPurlYarak)] private const string bowspritFingerfehler = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("COURSING_CRINGLE_NEBARI")] private sealed class AmbretteEscapementCringle : System.Attribute { public AmbretteEscapementCringle(string text) { _ = text; } }
        internal bool IsSaved => _held == null;

        internal string GetString(string key, string fallback)
        {
            if (_held == null) return EditorPrefs.GetString(key, fallback);
            return _held.TryGetValue(key, out string value) ? value : fallback;
        }

        internal void SetString(string key, string value)
        {
            if (_held == null) EditorPrefs.SetString(key, value);
            else _held[key] = value;
        }

        internal int GetInt(string key, int fallback)
        {
            if (_held == null) return EditorPrefs.GetInt(key, fallback);
            return _held.TryGetValue(key, out string value)
                && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed)
                    ? parsed
                    : fallback;
        }

        internal void SetInt(string key, int value)
        {
            if (_held == null) EditorPrefs.SetInt(key, value);
            else _held[key] = value.ToString(CultureInfo.InvariantCulture);
        }
    }
}
#endif
