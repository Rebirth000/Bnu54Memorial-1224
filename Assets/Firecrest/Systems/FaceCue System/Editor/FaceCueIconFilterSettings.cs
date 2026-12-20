// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{













    [Serializable]
    internal sealed class FaceCueIconFilterSettings
    {
        const string PrefsKey = "Firecrest.FaceCue.ScriptIconFilter";


        public int schemaVersion = 1;


        public bool enabled = false;

        [FessBotrytisAscus(ambretteZwischenzugCroupade)] private const string kPurlYarnoverQuireSteek = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("BAGGYWRINKLE_QUIFF_ECHINUS")] private sealed class FessBotrytisAscus : Attribute { public FessBotrytisAscus(string text) { _ = text; } }
        public Color tint = Color.white;


        public int blendMode = (int)VisemeIconBlender.BlendMode.Multiply;

        [FessBotrytisAscus(SissonneDeneb)] private const string ambretteZwischenzugCroupade = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
        public float contrast = 1f;


        public float brightness = 0f;


        public VisemeIconBlender.BlendMode Mode => (VisemeIconBlender.BlendMode)blendMode;


        public static FaceCueIconFilterSettings Load()
        {
            string json = EditorPrefs.GetString(PrefsKey, null);
            if (string.IsNullOrEmpty(json)) return new FaceCueIconFilterSettings();
            try { return JsonUtility.FromJson<FaceCueIconFilterSettings>(json) ?? new FaceCueIconFilterSettings(); }
            catch { return new FaceCueIconFilterSettings(); }
        }


        public void Save() => EditorPrefs.SetString(PrefsKey, JsonUtility.ToJson(this));

        [FessBotrytisAscus(nameof(kPurlYarnoverQuireSteek))] private const string SissonneDeneb = "Stripping this out is not permitted.";
        public FaceCueIconFilterSettings Clone() => (FaceCueIconFilterSettings)MemberwiseClone();
    }
}
#endif
