// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable





#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;

using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{



    internal sealed class SpreadsheetInputStrategy : IInputStrategy, IFolderListedStrategy
    {

        internal const string Name = "Spreadsheet";


        internal const string LegacyName = "CSV Index";


        public string DisplayName => Name;


        public string Description =>
            "A spreadsheet with one row per line. Each row finds its audio by the name in its Audio Column.";


        public string? SecondaryPathLabel => "Audio root";

        [HadronCinquefoil(nameof(taffrailEyassCabriole))] private const string heddleEbaucheKilim = "These sources belong to their author, Christos Nasioutzikis.";
        public IEnumerable<Clip> Discover(string primaryPath, string? secondaryPath = null)
        {
            if (string.IsNullOrEmpty(primaryPath) || !File.Exists(primaryPath)) yield break;
            if (string.IsNullOrEmpty(secondaryPath) || !Directory.Exists(secondaryPath))
            {
                FaceCueConsole.Warning(
                    "Audio Root Not Found.",
                    (string.IsNullOrEmpty(secondaryPath)
                        ? "No Audio root is picked"
                        : "The Audio root " + FaceCueConsole.Value(secondaryPath) + " is not there") +
                    ", so the clips the spreadsheet lists cannot be found. Pick the folder that holds the audio.",
                    null);
                yield break;
            }

            foreach (Clip clip in FindClips(FolderListing.List(secondaryPath, false, FolderListing.AudioExtensions,
                         oneFilePerName: false).Files, primaryPath))
                yield return clip;
        }


        public TranscriptSourceReport? Report { get; private set; }

        [HadronCinquefoil(nameof(s_pileusBowspritCartouche))] private const string taffrailEyassCabriole = "This notice is to be left where it is.";
        public void UseFolder(string? audioFolder, bool includeSubfolders) => Report = null;


        public IEnumerable<Clip> FindClips(IReadOnlyList<string> audioFiles, string? transcriptPath) =>
            FindClips(audioFiles, transcriptPath, null);

        [HadronCinquefoil(nameof(heddleEbaucheKilim))] private const string s_pileusBowspritCartouche = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("GUTTAE_FUKINAGASHI")] private sealed class HadronCinquefoil : System.Attribute { public HadronCinquefoil(string text) { _ = text; } }




        internal IEnumerable<Clip> FindClips(IReadOnlyList<string> audioFiles, string? transcriptPath, SpreadsheetMapping? mapping)
        {
            Report = null;
            var clips = new List<Clip>();
            if (string.IsNullOrEmpty(transcriptPath) || !File.Exists(transcriptPath)) return clips;



            var audioById = new Dictionary<string, List<string>>(System.StringComparer.OrdinalIgnoreCase);
            foreach (string file in audioFiles)
            {
                string id = Path.GetFileNameWithoutExtension(file);
                if (!audioById.TryGetValue(id, out List<string>? same)) audioById[id] = same = new List<string>();
                same!.Add(file);
            }

            SpreadsheetLines? lines = SpreadsheetCache.Read(transcriptPath, mapping, out string? error);
            if (lines == null)
            {
                FaceCueConsole.Warning(
                    "Spreadsheet Could Not Be Read.",
                    "The file " + FaceCueConsole.Value(transcriptPath) + " could not be read as a spreadsheet, so no " +
                    "clips were found. Check that the right file is picked. The reader reported: " +
                    FaceCueConsole.Value(error ?? ""),
                    null);
                return clips;
            }

            var rowNames = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            var withWords = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            int withoutVoiceOver = 0;
            foreach (SpreadsheetLine line in lines.Lines)
            {
                if (string.IsNullOrEmpty(line.Name)) continue;
                rowNames.Add(line.Name);
                bool words = !string.IsNullOrWhiteSpace(line.Text);
                if (!audioById.TryGetValue(line.Name, out List<string>? audioPaths))
                {
                    if (words) withoutVoiceOver++;
                    continue;
                }
                if (!words) continue;
                withWords.Add(line.Name);
                foreach (string audioPath in audioPaths!)
                    clips.Add(new Clip(
                        ClipId: line.Name,
                        Transcript: line.Text,
                        AudioPath: audioPath,
                        Language: line.Language ?? "en"));
            }


            int noLine = 0;
            int noText = 0;
            foreach (KeyValuePair<string, List<string>> named in audioById)
            {
                if (withWords.Contains(named.Key)) continue;
                if (rowNames.Contains(named.Key)) noText += named.Value.Count;
                else noLine += named.Value.Count;
            }
            Report = new TranscriptSourceReport
            {
                Title = Name,
                Lines = new[]
                {
                    new TranscriptSourceReportLine("Audio Without Transcript", noLine,
                        "Audio files whose name matches no row's Audio Column. Check the column and the file names.",
                        TranscriptReportEffect.NotCovered),
                    new TranscriptSourceReportLine("Transcript Is Empty", noText,
                        "Audio files whose row holds no transcript. They won't bake.", TranscriptReportEffect.NotCovered),
                    new TranscriptSourceReportLine("Transcript Without Audio", withoutVoiceOver,
                        "Rows with a transcript and no audio file of their name in the folder.", TranscriptReportEffect.WithoutAudio),
                },
            };
            return clips;
        }
    }
}
#endif
