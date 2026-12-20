// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable















#if UNITY_EDITOR && FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

using global::Naninovel;
using global::Naninovel.Commands;
using global::Naninovel.ManagedText;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{

    internal sealed class NaninovelLineMap
    {

        internal enum Match
        {

            Found,


            NotAVoice,


            OtherLocale,


            OutsideProject,


            Duplicate,


            NoScript,


            NoLine,


            NoLocaleText,


            Empty,
        }


        internal readonly struct Line
        {
            internal readonly string ClipName;
            internal readonly string Text;
            internal readonly bool FilledIn;
            internal readonly bool LeftOut;

            internal Line(string clipName, string text, bool filledIn, bool leftOut)
            {
                ClipName = clipName;
                Text = text;
                FilledIn = filledIn;
                LeftOut = leftOut;
            }
        }


        private readonly struct VoicePath
        {
            internal readonly string Locale;
            internal readonly string ScriptPath;
            internal readonly string TextId;
            internal readonly bool InFolder;

            internal VoicePath(string locale, string scriptPath, string textId, bool inFolder)
            {
                Locale = locale;
                ScriptPath = scriptPath;
                TextId = textId;
                InFolder = inFolder;
            }
        }

        private const string ResourcesFolder = "/Resources/Naninovel/";

        private readonly INaninovelProject _project;
        private readonly string _locale;
        private readonly NaninovelDocuments _documents;
        private readonly NaninovelExpressions _expressions;
        private readonly string _projectRoot;


        private readonly Dictionary<string, Dictionary<string, PrintText>?> _prints =
            new Dictionary<string, Dictionary<string, PrintText>?>(StringComparer.Ordinal);

        private readonly Dictionary<string, Script?> _scripts = new Dictionary<string, Script?>(StringComparer.Ordinal);
        private readonly List<string> _registered = new List<string>();
        private readonly List<VoicePath> _voices = new List<VoicePath>();




        internal NaninovelLineMap(INaninovelProject project, string locale)
        {
            _project = project;
            _locale = locale;
            _documents = new NaninovelDocuments(project);
            _expressions = new NaninovelExpressions(project, _documents, locale);
            _projectRoot = Normalize(Path.GetFullPath(Path.Combine(Application.dataPath, "..")));
        }





        internal Match TryGet(string audioFile, out Line line)
        {
            line = default;
            string? assetPath = AssetPathOf(audioFile);
            if (assetPath == null) return Match.OutsideProject;
            return TryGet(assetPath, AssetDatabase.AssetPathToGUID(assetPath), out line);
        }


        internal Match TryGet(string assetPath, string guid, out Line line)
        {
            line = default;
            _voices.Clear();
            bool anyVoice = CollectVoices(assetPath, guid);
            if (_voices.Count == 0) return anyVoice ? Match.OtherLocale : Match.NotAVoice;

            bool inFolder = _voices[0].InFolder;
            string? text = null;
            bool filledIn = false, leftOut = false;
            for (int i = 0; i < _voices.Count; i++)
            {
                VoicePath voice = _voices[i];
                if (voice.InFolder != inFolder) return Match.Duplicate;

                Match read = ReadLine(voice, out string lineText, out NaninovelText.Findings findings);
                if (read != Match.Found) return read;
                if (text != null && !string.Equals(text, lineText, StringComparison.Ordinal)) return Match.Duplicate;
                text = lineText;
                filledIn |= findings.FilledIn;
                leftOut |= findings.LeftOut;
            }

            if (string.IsNullOrEmpty(text)) return Match.Empty;
            string clipName = inFolder ? FolderClipName(_voices[0].ScriptPath, _voices[0].TextId) : Path.GetFileNameWithoutExtension(assetPath);
            line = new Line(clipName, text!, filledIn, leftOut);
            return Match.Found;
        }





        internal static string FolderClipName(string scriptPath, string textId) =>
            FaceCueNaninovelVoiceNames.FolderName(scriptPath, textId);


        private bool CollectVoices(string assetPath, string guid)
        {
            bool anyVoice = false;
            _registered.Clear();
            _project.CollectRegisteredPaths(guid, _registered);
            foreach (string fullPath in _registered)
                anyVoice |= AddVoice(fullPath, false);

            int folder = assetPath.IndexOf(ResourcesFolder, StringComparison.Ordinal);
            if (folder >= 0)
            {
                string resourcePath = assetPath.Substring(folder + ResourcesFolder.Length);
                int dot = resourcePath.LastIndexOf('.');
                if (dot > resourcePath.LastIndexOf('/')) resourcePath = resourcePath.Substring(0, dot);
                anyVoice |= AddVoice(resourcePath, true);
            }
            return anyVoice;
        }

        private bool AddVoice(string fullPath, bool inFolder)
        {
            string voicePrefix = _project.VoicePrefix + "/";
            string localizationPrefix = _project.LocalizationPrefix + "/";
            string locale;
            string rest;
            if (fullPath.StartsWith(voicePrefix, StringComparison.Ordinal))
            {
                locale = _project.SourceLocale;
                rest = fullPath.Substring(voicePrefix.Length);
            }
            else if (fullPath.StartsWith(localizationPrefix, StringComparison.Ordinal))
            {
                int localeEnd = fullPath.IndexOf('/', localizationPrefix.Length);
                if (localeEnd < 0) return false;
                string after = fullPath.Substring(localeEnd + 1);
                if (!after.StartsWith(voicePrefix, StringComparison.Ordinal)) return false;
                locale = fullPath.Substring(localizationPrefix.Length, localeEnd - localizationPrefix.Length);
                rest = after.Substring(voicePrefix.Length);
            }
            else
            {
                return false;
            }

            int idStart = rest.LastIndexOf('/');
            if (idStart <= 0 || idStart == rest.Length - 1) return false;
            if (locale == _locale)
                _voices.Add(new VoicePath(locale, rest.Substring(0, idStart), rest.Substring(idStart + 1), inFolder));
            return true;
        }

        private Match ReadLine(VoicePath voice, out string text, out NaninovelText.Findings findings)
        {
            text = "";
            findings = default;
            Dictionary<string, PrintText>? prints = PrintsOf(voice.ScriptPath);
            if (prints == null) return Match.NoScript;
            if (!prints.TryGetValue(voice.TextId, out PrintText print)) return Match.NoLine;

            Script script = _scripts[voice.ScriptPath]!;
            ManagedTextDocument? localized = null;
            if (voice.Locale != _project.SourceLocale)
            {
                localized = _documents.ScriptLocalization(voice.Locale, voice.ScriptPath);
                if (localized == null) return Match.NoLocaleText;
            }

            var builder = new StringBuilder();
            if (!AppendParts(print, script, localized, builder, ref findings)) return Match.NoLocaleText;
            text = NaninovelText.CleanForBake(builder.ToString(), _expressions.TryEvaluate, ref findings);
            return Match.Found;
        }


        private bool AppendParts(PrintText print, Script script, ManagedTextDocument? localized, StringBuilder into,
            ref NaninovelText.Findings findings)
        {
            RawValue? raw = print.Text.RawValue;
            if (raw.HasValue)
            {
                foreach (RawValuePart part in raw.Value.Parts)
                {
                    switch (part.Kind)
                    {
                        case ParameterValuePartKind.PlainText:
                            into.Append(part.Text);
                            break;
                        case ParameterValuePartKind.IdentifiedText:
                            string? words = TextOf(part.Id, script, localized);
                            if (words == null) return false;
                            into.Append(words);
                            break;
                        default:
                            if (_expressions.TryEvaluate(part.Expression, out string value))
                            {
                                into.Append(value);
                                findings.FilledIn = true;
                            }
                            else
                            {
                                findings.LeftOut = true;
                            }
                            break;
                    }
                }
                return true;
            }

            LocalizableText resolved = print.Text.Value;
            foreach (LocalizableTextPart part in resolved.Parts)
            {
                if (part.PlainText)
                {
                    into.Append(part.Text);
                    continue;
                }
                string? words = TextOf(part.Id, script, localized);
                if (words == null) return false;
                into.Append(words);
            }
            return true;
        }

        private static string? TextOf(string id, Script script, ManagedTextDocument? localized)
        {
            if (localized == null) return script.TextMap.GetTextOrNull(id);
            return localized.TryGet(id, out ManagedTextRecord record) ? record.Value : null;
        }


        private Dictionary<string, PrintText>? PrintsOf(string scriptPath)
        {
            if (_prints.TryGetValue(scriptPath, out Dictionary<string, PrintText>? kept)) return kept;

            Script? script = _project.LoadScript(scriptPath);
            _scripts[scriptPath] = script;
            Dictionary<string, PrintText>? prints = null;
            if (script != null)
            {
                prints = new Dictionary<string, PrintText>(StringComparer.Ordinal);
                foreach (Command command in script.Playlist)
                {
                    if (!(command is PrintText print) || !Command.Assigned(print.Text)) continue;
                    string? id = FirstTextId(print);
                    if (id != null && !prints.ContainsKey(id)) prints.Add(id, print);
                }
            }
            _prints.Add(scriptPath, prints);
            return prints;
        }

        private static string? FirstTextId(PrintText print)
        {
            RawValue? raw = print.Text.RawValue;
            if (raw.HasValue)
            {
                foreach (RawValuePart part in raw.Value.Parts)
                    if (part.Kind == ParameterValuePartKind.IdentifiedText) return part.Id;
                return null;
            }
            foreach (LocalizableTextPart part in print.Text.Value.Parts)
                if (!part.PlainText) return part.Id;
            return null;
        }


        private string? AssetPathOf(string audioFile)
        {
            if (string.IsNullOrEmpty(audioFile)) return null;
            string full = Normalize(Path.GetFullPath(audioFile));
            if (!full.StartsWith(_projectRoot + "/", StringComparison.OrdinalIgnoreCase)) return null;
            return full.Substring(_projectRoot.Length + 1);
        }

        private static string Normalize(string path) => path.Replace('\\', '/').TrimEnd('/');
    }
}
#endif
