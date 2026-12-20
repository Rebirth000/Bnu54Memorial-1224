// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#if FACECUE_DIALOGUE_SYSTEM
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
    /// <summary>
    /// Example component that names each Dialogue System line's audio file from a field on the
    /// dialogue entry (such as <c>Articy Id</c>) when Entrytag Format is set to Custom.
    /// </summary>
    /// <remarks>
    /// Runs in both Edit Mode and Play Mode so the Cue Baker picks up the hook while the scene is
    /// open. To bake in Database mode with the scene closed, move the lookup to a <c>public static</c>
    /// method marked with <see cref="FaceCueCustomEntrytagAttribute"/>.
    /// </remarks>
    [ExecuteAlways]
    [DefaultExecutionOrder(-100000)]
    [DisallowMultipleComponent]
    [AddComponentMenu("FaceCue/Integrations/Dialogue System Custom Entrytag (Example)")]
    public class FaceCueDialogueSystemCustomEntrytagExample : MonoBehaviour
    {
        [Tooltip("The dialogue entry field whose value names the line's voice-over file. " +
                 "\"Articy Id\" is filled in by Pixel Crushers' articy:draft importer.")]
        [SerializeField] private string _entrytagFieldName = "Articy Id";

        /// <summary>The dialogue entry field whose value becomes the line's entrytag.</summary>
        public string EntrytagFieldName
        {
            get => _entrytagFieldName;
            set => _entrytagFieldName = value;
        }

        private void OnEnable()
        {
            DialogueDatabase.getCustomEntrytag -= OnGetEntrytag;
            DialogueDatabase.getCustomEntrytag += OnGetEntrytag;
        }

        private void OnDisable()
        {
            DialogueDatabase.getCustomEntrytag -= OnGetEntrytag;
        }

        private string OnGetEntrytag(Conversation conversation, DialogueEntry entry)
        {
            return entry != null ? Field.LookupValue(entry.fields, _entrytagFieldName) : string.Empty;
        }
    }
}
#endif
