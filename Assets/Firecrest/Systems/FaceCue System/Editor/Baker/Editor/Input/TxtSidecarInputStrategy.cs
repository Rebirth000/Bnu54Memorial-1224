// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable





#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using Firecrest.Systems.FaceCue.Sentis.Input;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{





    internal sealed class TxtSidecarInputStrategy : IInputStrategy, IFolderListedStrategy
    {

        public string DisplayName => "TXT Sidecar";

        [RenversHeddleIsohyet(nameof(ArcturusRenvers))] private const string _argentFougereHyponychium = "Written by Christos Nasioutzikis, who holds every right in it.";
        public string Description =>
            "Folder of audio files with matching <stem>.txt transcripts. " +
            "Matches LibriSpeech / MFA dataset conventions.";


        public string? SecondaryPathLabel => null;

        private string? _folder;
        private bool _includeSubfolders;

        [RenversHeddleIsohyet(_argentFougereHyponychium)] private const string ArcturusRenvers = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("YARNOVER_SELVEDGE_LEPTON")] private sealed class RenversHeddleIsohyet : Attribute { public RenversHeddleIsohyet(string text) { _ = text; } }
        public TranscriptSourceReport? Report { get; private set; }


        public void UseFolder(string? audioFolder, bool includeSubfolders)
        {
            _folder = audioFolder;
            _includeSubfolders = includeSubfolders;
            Report = null;
        }


        public IEnumerable<Clip> Discover(string primaryPath, string? secondaryPath = null)
        {
            UseFolder(primaryPath, false);
            return FindClips(FolderListing.List(primaryPath, false, FolderListing.AudioExtensions, oneFilePerName: false).Files, null);
        }


        public IEnumerable<Clip> FindClips(IReadOnlyList<string> audioFiles, string? transcriptPath)
        {

            var clips = new List<Clip>(audioFiles.Count);
            var audioStems = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int without = 0;
            int empty = 0;
            foreach (string audioPath in audioFiles)
            {
                string stem = Path.GetFileNameWithoutExtension(audioPath);
                string folder = Path.GetDirectoryName(audioPath) ?? "";
                audioStems.Add(Path.Combine(folder, stem));
                string txtPath = Path.Combine(folder, stem + ".txt");
                if (!File.Exists(txtPath))
                {
                    without++;
                    continue;
                }
                string transcript = File.ReadAllText(txtPath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(transcript))
                {
                    empty++;
                    continue;
                }
                clips.Add(new Clip(ClipId: stem, Transcript: transcript, AudioPath: audioPath));
            }
            Report = MakeReport(without, empty, TranscriptsWithoutAudio(audioStems));
            return clips;
        }


        private int TranscriptsWithoutAudio(HashSet<string> audioStems)
        {
            if (string.IsNullOrEmpty(_folder)) return 0;
            int count = 0;
            foreach (string txt in FolderListing.List(_folder, _includeSubfolders, FolderListing.TextExtensions,
                         oneFilePerName: false).Files)
            {
                if (!audioStems.Contains(Path.Combine(Path.GetDirectoryName(txt) ?? "", Path.GetFileNameWithoutExtension(txt))))
                    count++;
            }
            return count;
        }

        private TranscriptSourceReport MakeReport(int without, int empty, int orphans) => new TranscriptSourceReport
        {
            Title = DisplayName,
            Lines = new[]
            {
                new TranscriptSourceReportLine("Audio Without Transcript", without,
                    "Audio files with no .txt of their name in the same folder. They won't bake until one is written.",
                    TranscriptReportEffect.NotCovered),
                new TranscriptSourceReportLine("Transcript Is Empty", empty,
                    "Audio files whose .txt holds no text. They won't bake until it does.", TranscriptReportEffect.NotCovered),
                new TranscriptSourceReportLine("Transcript Without Audio", orphans,
                    ".txt files with no audio file of their name beside them, often left behind when a clip is renamed.",
                    TranscriptReportEffect.WithoutAudio),
            },
        };
    }
}
#endif
