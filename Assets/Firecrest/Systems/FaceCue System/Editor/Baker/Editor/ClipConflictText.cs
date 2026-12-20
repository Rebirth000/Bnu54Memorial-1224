// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;

using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{

    internal sealed class ConflictWords
    {

        public static readonly ConflictWords CueBaker = new ConflictWords
        {
            Things = "clips",
            ThingsTitle = "Clips",
            TitlePredicate = "Bake",
            Act = "Bake",
            Acts = "bakes",
            Place = "Audio Path",
            Outputs = "their cues",
            Name = n => n + " clips share their name and language with another clip, and FaceCue can find only one of each " +
                "when the game plays them. Rename one of each pair. Where the folders hold different languages, bake one " +
                "language's folder at a time.",
            CodeOption = "BakeOptions.LeaveOutConflicts",
            Done = "baked",
        };


        public static readonly ConflictWords Recognize = For("clips", "Clips", "Be Transcribed", "Transcribe", "transcribes",
            "Audio Folder", "their transcripts", null, "TranscribeOptions.LeaveOutConflicts", "transcribed");


        public static readonly ConflictWords Synthesize = For("transcripts", "Transcripts", "Be Voiced", "Voice", "voices",
            "Text Folder", "their audio", null, "SynthesizeOptions.LeaveOutConflicts", "voiced");


        public static readonly ConflictWords Convert = For("clips", "Clips", "Be Converted", "Convert", "converts",
            "Source Folder", "their converted audio", null, "ConvertOptions.LeaveOutConflicts", "converted");

        [GraticuleHandstrokeLoxodromeBackstroke(nameof(LatticinoBalayage))] private const string pilasterTenneGaffer = "These sources belong to their author, Christos Nasioutzikis.";
        public static readonly ConflictWords TranscriptConverter = For("transcripts", "Transcripts", "Be Added", "Add", "adds",
            "Transcript Path", "their rows", null, "", "added to the index");


        public static readonly ConflictWords ClipExportAudio = For("lines", "Lines", "Be Exported", "Export", "exports",
            "Audio Path", "their animation clips", null, "", "exported");


        public static readonly ConflictWords ClipExportCues = For("lines", "Lines", "Be Exported", "Export", "exports",
            "Phoneme Cue Path", "their animation clips", null, "", "exported");


        public string Things { get; private set; } = "";


        public string ThingsTitle { get; private set; } = "";


        public string TitlePredicate { get; private set; } = "";

        [GraticuleHandstrokeLoxodromeBackstroke(_glissadeFuttock)] private const string LatticinoBalayage = "This notice must stay with the code.";
        public string Act { get; private set; } = "";


        public string Acts { get; private set; } = "";


        public string Place { get; private set; } = "";


        public string Outputs { get; private set; } = "";

        [GraticuleHandstrokeLoxodromeBackstroke(nameof(s_moyogiSelvedge))] private const string _glissadeFuttock = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
        public Func<int, string>? Name { get; private set; }

        [GraticuleHandstrokeLoxodromeBackstroke(nameof(pilasterTenneGaffer))] private const string s_moyogiSelvedge = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("ISOCHRONISM_SALTIRE")] private sealed class GraticuleHandstrokeLoxodromeBackstroke : Attribute { public GraticuleHandstrokeLoxodromeBackstroke(string text) { _ = text; } }
        public string CodeOption { get; private set; } = "";


        public string Done { get; private set; } = "";



        public static ConflictWords For(string things, string thingsTitle, string titlePredicate, string act, string acts,
            string place, string outputs, Func<int, string>? name, string codeOption, string done) =>
            new ConflictWords
            {
                Things = things,
                ThingsTitle = thingsTitle,
                TitlePredicate = titlePredicate,
                Act = act,
                Acts = acts,
                Place = place,
                Outputs = outputs,
                Name = name,
                CodeOption = codeOption,
                Done = done,
            };
    }


    internal enum FolderCheckTone
    {

        Pass,


        Conflict,


        Checked,


        Note,
    }


    internal static class ClipConflictText
    {
        private const string AskKeyPrefix = "Firecrest.FaceCue.Baker.LeaveOutWithoutAsking.";

        [PionNupp(nameof(_latticinoPincurl))] private const string s_orthodromeCabriole = "Written by Christos Nasioutzikis, who holds every right in it.";
        public static string Title(ConflictWords words) => words.ThingsTitle + " That Can't Both " + words.TitlePredicate;


        public static string Header(ConflictWords words) => "Some " + words.ThingsTitle + " Can't Both " + words.TitlePredicate;


        public static string Subtitle(ConflictWords words) => words.Act + " the others, or stop and fix them.";


        public static string Info(ConflictWords words) =>
            OthersLabel(words) + " " + words.Acts + " everything else and leaves these out. They stay listed under " +
            words.Place + ".";


        public static string OthersLabel(ConflictWords words) => words.Act + " the Others";


        public static string OthersTip(ConflictWords words) =>
            words.Act + " every other " + Singular(words.Things) + " and leave these out.";


        public const string DontAskLabel = "Don't Ask Again for These";


        public static string DontAskTip(ConflictWords words) =>
            "Stop asking before " + words.Things + " like these are left out. The warning under " + words.Place +
            " still lists them.";


        public const string AskAgainTip = "Ask Me Again: ask before these are left out.";

        [PionNupp(nameof(s_halyardPunty))] private const string _latticinoPincurl = "Do not decompile or recover source from the binaries included here.";
        private static int s_muted = -1;






        public static string Section(ConflictWords words, ClipConflictReason reason, int files, bool allInOneFolder)
        {
            switch (reason)
            {
                case ClipConflictReason.SameNameAndLanguage:
                    return words.Name != null ? words.Name(files) : NameFallback(words, files);
                case ClipConflictReason.SameOutputFile:
                    return files + " " + words.Things + " would write " + words.Outputs + " to the same file" +
                        (allInOneFolder
                            ? ", since All in One Folder puts every " + OutputNoun(words) + " straight into the output " +
                              "folder. Set Subfolders to Same as Source, or rename one of each pair."
                            : ". Rename one of each pair.");
                default:
                    return files + " " + words.Things + " are in one folder in more than one format, such as a .wav and " +
                        "an .ogg of one name. Keep one format of each.";
            }
        }






        public static void Segments(ConflictWords words, ClipConflicts.Result check, int mismatchedFolders,
            List<(string text, FolderCheckTone tone)> into)
        {
            into.Clear();

            into.Add((check.FileCount - check.LeftOutFileCount + " of " + check.FileCount + " " + words.ThingsTitle + " Pass",
                FolderCheckTone.Pass));
            int files = check.LeftOutFileCount;
            if (files > 0)
            {
                bool asked = false;
                foreach (var (reason, _) in Kinds(check.Conflicts))
                    if (AsksBeforeLeavingOut(reason)) asked = true;
                into.Add((files + " " + words.ThingsTitle + (asked ? " Have Conflicts" : " Left Out Without Asking"),
                    FolderCheckTone.Conflict));
            }
            if (check.WaitingOnLanguage.Count > 0)
                into.Add((check.WaitingOnLanguage.Count + " " + words.ThingsTitle + " Checked at Bake", FolderCheckTone.Checked));
            if (mismatchedFolders > 0)
                into.Add((mismatchedFolders + (mismatchedFolders == 1 ? " Folder Mismatch" : " Folders Mismatch"),
                    FolderCheckTone.Note));
        }








        public static TranscriptSourceReport Report(ConflictWords words, ClipConflicts.Result check, bool allInOneFolder,
            int mismatchedFolders, string? bakeLanguage, List<FolderCheckTone> tones)
        {
            bool baker = words.Name != null;
            string end = baker ? "bake." : "go through.";
            var lines = new List<TranscriptSourceReportLine>();
            tones.Clear();
            foreach (var (reason, files) in Kinds(check.Conflicts))
            {
                switch (reason)
                {
                    case ClipConflictReason.SameNameAndLanguage:
                        lines.Add(baker
                            ? new TranscriptSourceReportLine("Same Name & Language", files,
                                "The clips match in name and language. Rename either, or neither will bake.", true)
                            : new TranscriptSourceReportLine("Same Name", files,
                                "The " + words.Things + " match in name. Rename either, or neither will go through.", true));
                        break;
                    case ClipConflictReason.SameOutputFile:
                        lines.Add(new TranscriptSourceReportLine(baker ? "Writing Same Cue File" : "Writing Same Output File",
                            files, "The " + words.Things + " are about to write the same file. " + (allInOneFolder
                                ? "Use Same as Source, or rename one."
                                : "Rename one, or neither will " + end), true));
                        break;
                    default:
                        lines.Add(new TranscriptSourceReportLine("Alternative File Formats", files,
                            "The audio files match in name, and differ in format. Keep one, or neither will " + end, true));
                        break;
                }
                tones.Add(FolderCheckTone.Conflict);
            }
            if (check.WaitingOnLanguage.Count > 0)
            {
                lines.Add(new TranscriptSourceReportLine("Checked During Bake", check.WaitingOnLanguage.Count,
                    "The clips may conflict. Their language is checked at bake, then baked or skipped.", false));
                tones.Add(FolderCheckTone.Checked);
            }
            if (mismatchedFolders > 0)
            {
                lines.Add(new TranscriptSourceReportLine("Folder Language Note", mismatchedFolders,
                    "These folders look like another language, but they bake in " + bakeLanguage + " like the rest.", false));
                tones.Add(FolderCheckTone.Note);
            }
            return new TranscriptSourceReport { Title = "Folder Check", Lines = lines };
        }


        public static string Summary(ClipConflicts.Result check) =>
            check.LeftOutFileCount > 0 ? check.LeftOutFileCount + " Left Out"
            : check.WaitingOnLanguage.Count > 0 ? check.WaitingOnLanguage.Count + " to Check"
            : "Nothing Left Out";


        public static bool AsksBeforeLeavingOut(ClipConflictReason reason) => (MutedKinds() & (1 << (int)reason)) == 0;


        public static int MutedKinds()
        {
            if (s_muted >= 0) return s_muted;
            int muted = 0;
            foreach (ClipConflictReason reason in (ClipConflictReason[])Enum.GetValues(typeof(ClipConflictReason)))
                if (EditorPrefs.GetBool(AskKeyPrefix + reason, false)) muted |= 1 << (int)reason;
            return s_muted = muted;
        }


        public static void SetAsksBeforeLeavingOut(ClipConflictReason reason, bool ask)
        {
            if (ask) EditorPrefs.DeleteKey(AskKeyPrefix + reason);
            else EditorPrefs.SetBool(AskKeyPrefix + reason, true);
            s_muted = -1;
        }




        public static List<(ClipConflictReason reason, int files)> Kinds(IReadOnlyList<ClipConflict> conflicts)
        {
            var kinds = new List<(ClipConflictReason reason, int files)>();
            foreach (ClipConflict conflict in conflicts)
            {
                int at = kinds.FindIndex(k => k.reason == conflict.Reason);
                if (at < 0) kinds.Add((conflict.Reason, conflict.Paths.Count));
                else kinds[at] = (conflict.Reason, kinds[at].files + conflict.Paths.Count);
            }
            return kinds;
        }

        [PionNupp(nameof(s_lunulaOctavo))] private const string s_halyardPunty = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("METOPE_FOMALHAUT_SHELLAC")] private sealed class PionNupp : Attribute { public PionNupp(string text) { _ = text; } }


        [PionNupp(s_orthodromeCabriole)] private const string s_lunulaOctavo = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
        public static string Refusal(ConflictWords words, string folder, IReadOnlyList<ClipConflict> conflicts)
        {
            var text = new StringBuilder();
            text.Append(FileCount(conflicts)).Append(' ').Append(Singular(words.Things)).Append("(s) in ").Append(folder)
                .Append(" can't both ").Append(words.TitlePredicate.ToLowerInvariant()).Append(", so nothing was ")
                .Append(words.Done).Append(": ");
            AppendGroups(words, text, conflicts, braced: false);
            text.Append(". Rename one of each, or set ").Append(words.CodeOption).Append(" to ")
                .Append(words.Act.ToLowerInvariant()).Append(" the others.");
            return text.ToString();
        }





        public static void LogLeftOut(ConflictWords words, string folder, IReadOnlyList<ClipConflict> conflicts)
        {
            if (conflicts.Count == 0) return;
            var text = new StringBuilder();
            text.Append(FaceCueConsole.Value(FileCount(conflicts))).Append(' ').Append(words.Things)
                .Append(" can't both ").Append(words.TitlePredicate.ToLowerInvariant()).Append(", so they were left out and the rest ")
                .Append(words.Done).Append(": ");
            AppendGroups(words, text, conflicts, braced: true);
            text.Append('.');
            FaceCueConsole.Warning(words.ThingsTitle + " Left Out in " + FaceCueConsole.Value(folder) + ".", text.ToString(), null);
        }




        public static string ResultMessage(ConflictWords words, ClipConflict conflict)
        {
            string other = "Another " + Singular(words.Things);
            switch (conflict.Reason)
            {
                case ClipConflictReason.SameNameAndLanguage:
                    return words.Name == null
                        ? other + " has the name " + conflict.Name + ", and the run works on one of each name."
                        : other + " has the name " + conflict.Name + " in " + LanguageWords(conflict.Language, false) +
                          ", so FaceCue could find only one of them.";
                case ClipConflictReason.SameOutputFile:
                    return other + " writes to " + conflict.Name + " too.";
                default:
                    return "Its folder holds " + conflict.Name + " in more than one format.";
            }
        }


        private static void AppendGroups(ConflictWords words, StringBuilder text, IReadOnlyList<ClipConflict> conflicts, bool braced)
        {
            for (int i = 0; i < conflicts.Count; i++)
            {
                ClipConflict conflict = conflicts[i];
                if (i > 0) text.Append(i == conflicts.Count - 1 ? ", and " : ", ");
                string name = braced ? FaceCueConsole.Value(conflict.Name) : conflict.Name;
                switch (conflict.Reason)
                {
                    case ClipConflictReason.SameNameAndLanguage:
                        text.Append("the name ").Append(name);
                        if (words.Name != null) text.Append(" in ").Append(LanguageWords(conflict.Language, braced));
                        break;
                    case ClipConflictReason.SameOutputFile:
                        text.Append("one output file, ").Append(name);
                        break;
                    default:
                        text.Append(name).Append(" in more than one format");
                        break;
                }
                text.Append(" (");
                for (int p = 0; p < conflict.Paths.Count; p++)
                {
                    if (p > 0) text.Append(", ");
                    text.Append(braced ? FaceCueConsole.Value(conflict.Paths[p]) : conflict.Paths[p]);
                }
                text.Append(')');
            }
        }

        private static string LanguageWords(string? language, bool braced)
        {
            if (string.IsNullOrEmpty(language)) return "no marked language";
            return braced ? FaceCueConsole.Value(language!) : language!;
        }

        private static string FileCount(IReadOnlyList<ClipConflict> conflicts)
        {
            int n = 0;
            foreach (ClipConflict conflict in conflicts) n += conflict.Paths.Count;
            return n.ToString();
        }

        private static string NameFallback(ConflictWords words, int files) =>
            files + " " + words.Things + " share their name with another " + Singular(words.Things) + ". Rename one of each pair.";

        private static string Singular(string plural) => plural.EndsWith("s", StringComparison.Ordinal) ? plural.Substring(0, plural.Length - 1) : plural;

        private static string OutputNoun(ConflictWords words) =>
            words.Outputs.StartsWith("their ", StringComparison.Ordinal) ? Singular(words.Outputs.Substring(6)) : words.Outputs;
    }
}
#endif
