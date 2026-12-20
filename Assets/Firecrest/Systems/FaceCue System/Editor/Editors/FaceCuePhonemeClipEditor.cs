// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




    [CustomEditor(typeof(FaceCuePhonemeClip))]
    [CanEditMultipleObjects]
    internal class FaceCuePhonemeClipEditor : UnityEditor.Editor
    {
        SerializedProperty _cueJson;
        SerializedProperty _registryClipId;

        string _validationMessage;
        MessageType _validationSeverity;

        void OnEnable()
        {
            _cueJson        = serializedObject.FindProperty(nameof(FaceCuePhonemeClip.CueJson));
            _registryClipId = serializedObject.FindProperty(nameof(FaceCuePhonemeClip.RegistryClipId));
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            FaceCueEditorDrawers.BeginThemedInspector(target.GetInstanceKey());
            try
            {
                FaceCueEditorDrawers.WindowHeader("Phoneme Clip",
                    "Baked mouth cues this character plays while the playhead is inside the clip");

                FaceCueEditorDrawers.BodyOrPlaceholder(() =>
                {
                    FaceCueEditorDrawers.Field(_cueJson, "Cue File", FieldTier.Basic);
                    FaceCueEditorDrawers.Field(_registryClipId, "Registry Clip Id", FieldTier.Basic);

                    if (_cueJson.objectReferenceValue == null &&
                        string.IsNullOrEmpty(_registryClipId.stringValue))
                    {
                        FaceCueEditorDrawers.InfoBox(
                            "Assign a baked cue file, or a clip name to resolve through the cue registry.",
                            MessageType.Info, FieldTier.Basic);
                    }

                    FaceCueEditorDrawers.Button("Validate Cue Source", ValidateCueSource);
                    if (!string.IsNullOrEmpty(_validationMessage))
                        FaceCueEditorDrawers.InfoBox(_validationMessage, _validationSeverity, FieldTier.Basic);
                });
            }
            finally
            {
                FaceCueEditorDrawers.EndThemedInspector();
            }
            serializedObject.ApplyModifiedProperties();
        }

        void ValidateCueSource()
        {
            var asset = _cueJson.objectReferenceValue as TextAsset;
            if (asset != null)
            {
                ValidateJson(asset);
                return;
            }

            string clipId = _registryClipId.stringValue;
            if (string.IsNullOrEmpty(clipId))
            {
                Report("Nothing to validate: assign a cue file or a registry clip id.", MessageType.Warning);
                return;
            }

            var resolved = SpeakerContext.TryResolveProjectCueAsset(
                clipId, emotion: false);
            if (resolved == null)
            {
                Report("No cue registry in the project has a phoneme entry for '" + clipId + "'. " +
                       "A character with its own registry assigned can still resolve it at play time.",
                       MessageType.Error);
                return;
            }

            ValidateJson(resolved);
        }

        void ValidateJson(TextAsset asset)
        {
            try
            {


                string[] visemeNames = FindSceneVisemeNames();
                if (visemeNames != null)
                {
                    var data = PhonemeCueData.Load(asset.text, visemeNames, false);
                    if (data == null || data.Cues == null || data.Cues.Length == 0)
                    {
                        Report("'" + asset.name + "' did not parse as phoneme cue data. Expected the " +
                               "mouth-cue .json the baker writes for a line.", MessageType.Error);
                        return;
                    }

                    var cues = data.Cues;
                    Report("Valid: " + cues.Length + " cue(s), " + cues[0].Start.ToString("F2", CultureInfo.InvariantCulture) + "s – " +
                           cues[cues.Length - 1].End.ToString("F2", CultureInfo.InvariantCulture) + "s.", MessageType.Info);
                    return;
                }

                var raw = JsonUtility.FromJson<PhonemeCueDataRaw>(asset.text);
                if (raw == null || raw.cues == null || raw.cues.Length == 0)
                {
                    Report("'" + asset.name + "' did not parse as phoneme cue data. Expected the " +
                           "mouth-cue .json the baker writes for a line.", MessageType.Error);
                    return;
                }

                Report("Structurally valid: " + raw.cues.Length + " cue(s). Open a scene with a FaceCue " +
                       "character for the full viseme-name check.", MessageType.Info);
            }
            catch (System.Exception ex)
            {
                Report("'" + asset.name + "' failed to parse: " + ex.Message, MessageType.Error);
            }
        }



        static string[] FindSceneVisemeNames()
        {

#if UNITY_6000_6_OR_NEWER
            var drivers = Object.FindObjectsByType<SpeechDriver>(FindObjectsInactive.Include);
#elif UNITY_2022_2_OR_NEWER
            var drivers = Object.FindObjectsByType<SpeechDriver>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
            var drivers = Object.FindObjectsOfType<SpeechDriver>(true);
#endif
            foreach (var driver in drivers)
            {
                if (driver.resolvedMap != null)
                    return driver.resolvedMap.GetVisemeNames();
            }
            return null;
        }

        void Report(string message, MessageType severity)
        {
            _validationMessage = message;
            _validationSeverity = severity;
            Repaint();
        }
    }
}
#endif
