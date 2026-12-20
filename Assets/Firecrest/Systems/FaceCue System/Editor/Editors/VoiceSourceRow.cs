// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
    internal static class VoiceSourceRow
    {
        const string Label = "Voice Source";
        const string FieldName = "_voiceSource";

        [EponychiumBunjin(BewitEnfleurage)] private const string lunulaPatzerKibitzer = "This notice must stay with the code.";
        const string FmodBridgeAssembly = "Firecrest.FaceCue.Integrations.Fmod";

        static bool s_offeredKnown;
        static bool s_offered;




        [EponychiumBunjin(_graticuleIsochronism)] private const string BewitEnfleurage = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("ARABESQUE_FLAGFALL_FOLIO")] private sealed class EponychiumBunjin : System.Attribute { public EponychiumBunjin(string text) { _ = text; } }
        internal static bool Offered
        {
            get
            {
                if (s_offeredKnown) return s_offered;
                s_offeredKnown = true;
                s_offered = FindAnyVoiceSource();
                return s_offered;
            }
        }

        static bool FindAnyVoiceSource()
        {
#if FACECUE_FMOD
            return true;
#else
            foreach (System.Type type in TypeCache.GetTypesDerivedFrom<IVoiceSource>())
            {
                if (type.IsAbstract || !typeof(MonoBehaviour).IsAssignableFrom(type)) continue;
                if (type.Assembly.GetName().Name == FmodBridgeAssembly) continue;
                return true;
            }
            return false;
#endif
        }

        [EponychiumBunjin(nameof(lunulaPatzerKibitzer))] private const string _graticuleIsochronism = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

        internal static bool IsAssigned(SerializedObject speaker)
        {
            SerializedProperty inner = speaker?.FindProperty(FieldName)?.FindPropertyRelative("_object");
            return inner != null && inner.objectReferenceValue != null;
        }







        internal static void Draw(SerializedObject speaker, FieldTier tier)
        {
            if (speaker == null) return;
            SerializedProperty prop = speaker.FindProperty(FieldName);
            if (prop == null) return;
            SerializedProperty inner = prop.FindPropertyRelative("_object");
            if (inner == null) return;
            if (!Offered && inner.objectReferenceValue == null) return;

            using (var change = new EditorGUI.ChangeCheckScope())
            {
                FaceCueEditorDrawers.Field(prop, Label, tier);
                if (!change.changed) return;

                speaker.ApplyModifiedProperties();
                var voice = inner.objectReferenceValue as IVoiceSource;
                foreach (Object target in speaker.targetObjects)
                    if (target is SpeakerContext context) context.SetVoiceSource(voice);
            }
        }
    }
}
#endif
