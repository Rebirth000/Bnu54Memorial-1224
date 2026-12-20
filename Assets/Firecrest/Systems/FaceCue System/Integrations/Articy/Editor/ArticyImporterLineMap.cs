// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable






#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
using System;
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{

    internal readonly struct ArticyImporterLink
    {

        internal readonly string Language;


        internal readonly string Key;


        internal readonly string AudioPath;


        internal readonly string? AudioGuid;


        internal readonly string AudioName;


        internal readonly string Transcript;


        internal readonly ArticyImporterText.Findings Findings;

        internal ArticyImporterLink(string language, string key, string audioPath, string? audioGuid, string transcript,
            ArticyImporterText.Findings findings)
        {
            Language = language;
            Key = key;
            AudioPath = audioPath ?? "";
            AudioGuid = string.IsNullOrEmpty(audioGuid) ? null : audioGuid;
            AudioName = System.IO.Path.GetFileNameWithoutExtension(AudioPath);
            Transcript = transcript;
            Findings = findings;
        }



        internal ArticyImporterLink WithGuid(string? guid) => new ArticyImporterLink(Language, Key, AudioPath, guid, Transcript, Findings);
    }


    internal sealed class ArticyImporterLineMap
    {

        internal enum Match
        {

            Found,


            NotAVoice,


            OtherLanguage,


            OutsideProject,


            Duplicate,


            Empty,
        }


        internal readonly struct Line
        {
            internal readonly string Text;
            internal readonly bool FilledIn;
            internal readonly bool Unresolved;


            internal readonly bool SharesName;

            internal Line(string text, bool filledIn, bool unresolved, bool sharesName)
            {
                Text = text;
                FilledIn = filledIn;
                Unresolved = unresolved;
                SharesName = sharesName;
            }
        }

        private readonly string _language;
        private readonly IReadOnlyList<ArticyImporterLink> _links;


        private readonly Dictionary<string, List<int>> _byAudio = new Dictionary<string, List<int>>(StringComparer.Ordinal);
        private readonly HashSet<string> _elsewhere = new HashSet<string>(StringComparer.Ordinal);
        private readonly HashSet<string> _otherNames = new HashSet<string>(StringComparer.Ordinal);




        internal ArticyImporterLineMap(IReadOnlyList<ArticyImporterLink> links, string language)
        {
            _links = links;
            _language = language;
            for (int i = 0; i < links.Count; i++)
            {
                ArticyImporterLink link = links[i];
                bool mine = string.Equals(link.Language, language, StringComparison.Ordinal);
                if (!mine)
                {
                    if (link.AudioGuid != null) _elsewhere.Add(link.AudioGuid);
                    _otherNames.Add(link.AudioName);
                    continue;
                }
                if (link.AudioGuid == null)
                {
                    LinkedAudioMissing++;
                    continue;
                }
                if (!_byAudio.TryGetValue(link.AudioGuid, out List<int> indices))
                {
                    indices = new List<int>(1);
                    _byAudio.Add(link.AudioGuid, indices);
                }
                indices.Add(i);
            }
        }


        internal int LinkedAudioMissing { get; }





        internal Match TryGet(string? guid, out Line line)
        {
            line = default;
            if (string.IsNullOrEmpty(guid)) return Match.OutsideProject;
            if (!_byAudio.TryGetValue(guid!, out List<int> indices))
                return _elsewhere.Contains(guid!) ? Match.OtherLanguage : Match.NotAVoice;

            ArticyImporterLink first = _links[indices[0]];
            bool filledIn = false, unresolved = false;
            foreach (int index in indices)
            {
                ArticyImporterLink link = _links[index];
                if (!string.Equals(link.Transcript, first.Transcript, StringComparison.Ordinal)) return Match.Duplicate;
                filledIn |= link.Findings.FilledIn;
                unresolved |= link.Findings.Unresolved;
            }

            if (string.IsNullOrWhiteSpace(first.Transcript)) return Match.Empty;
            line = new Line(first.Transcript, filledIn, unresolved, _otherNames.Contains(first.AudioName));
            return Match.Found;
        }



        internal int CountTranscriptsWithoutAudio(HashSet<string> handedGuids)
        {
            int count = 0;
            foreach (KeyValuePair<string, List<int>> pair in _byAudio)
                if (!handedGuids.Contains(pair.Key)) count += pair.Value.Count;
            return count;
        }


        internal string Language => _language;
    }
}
#endif
