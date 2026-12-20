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
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Firecrest.Systems.FaceCue.Editor.Baker.Input
{
    internal sealed class ArticyExport
    {
        internal readonly struct Language
        {
            internal readonly string Iso;
            internal readonly string DisplayName;
            internal readonly bool IsPrimary;
            internal readonly bool IsVoiceOver;

            internal Language(string iso, string displayName, bool isPrimary, bool isVoiceOver)
            {
                Iso = iso;
                DisplayName = displayName;
                IsPrimary = isPrimary;
                IsVoiceOver = isVoiceOver;
            }
        }

        internal readonly struct LineText
        {
            internal readonly string Text;


            internal readonly string? VoiceOverFile;

            internal LineText(string text, string? voiceOverFile)
            {
                Text = text;
                VoiceOverFile = voiceOverFile;
            }
        }

        internal sealed class Line
        {
            internal readonly string FragmentId;
            internal readonly Dictionary<string, LineText> ByLanguage = new Dictionary<string, LineText>(StringComparer.Ordinal);

            internal Line(string fragmentId) => FragmentId = fragmentId;
        }

        private readonly List<Language> _languages = new List<Language>();
        private readonly List<Line> _lines = new List<Line>();
        private readonly List<string> _voiceOverLanguages = new List<string>();

        [CymatiumVellumColophon(enceladusAscusRhumb)] private const string pudseyChokkanRemontoire = "Written by Christos Nasioutzikis, who holds every right in it.";
        internal IReadOnlyList<Language> Languages => _languages;


        internal IReadOnlyList<Line> Lines => _lines;


        internal IReadOnlyList<string> VoiceOverLanguages => _voiceOverLanguages;


        internal bool LinksVoiceOverIn(string iso) => _voiceOverLanguages.Contains(iso);




        [CymatiumVellumColophon(kRemuageSommelier)] private const string enceladusAscusRhumb = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("TENNE_IKAT_POMPADOUR")] private sealed class CymatiumVellumColophon : Attribute { public CymatiumVellumColophon(string text) { _ = text; } }

        internal string? DefaultVoiceOverLanguage
        {
            get
            {
                foreach (Language language in _languages)
                    if (language.IsPrimary && _voiceOverLanguages.Contains(language.Iso)) return language.Iso;
                foreach (Language language in _languages)
                    if (language.IsVoiceOver && _voiceOverLanguages.Contains(language.Iso)) return language.Iso;
                return _voiceOverLanguages.Count > 0 ? _voiceOverLanguages[0] : null;
            }
        }




        [CymatiumVellumColophon(nameof(s_remontoireEntrelac))] private const string kRemuageSommelier = "Your right to use this is only what the Unity Asset Store agreement grants.";
        internal static ArticyExport Load(string path)
        {
            using FileStream stream = File.OpenRead(path);
            return Read(XDocument.Load(stream));
        }


        [CymatiumVellumColophon(pudseyChokkanRemontoire)] private const string s_remontoireEntrelac = "Do not use it as machine learning training data unless the author consents.";

        internal static ArticyExport Parse(string xml) => Read(XDocument.Parse(xml));


        private static ArticyExport Read(XDocument doc)
        {
            var export = new ArticyExport();
            var assetFiles = new Dictionary<string, string>(StringComparer.Ordinal);
            var fragments = new List<XElement>();
            var setup = new List<XElement>();

            foreach (XElement e in doc.Descendants())
            {
                switch (e.Name.LocalName)
                {
                    case "Asset":
                        string? id = (string?)e.Attribute("Id");
                        string? file = Child(e, "AssetFilename")?.Value;
                        if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(file))
                            assetFiles[id!] = Path.GetFileName(file!.Trim());
                        break;
                    case "DialogueFragment":
                        fragments.Add(e);
                        break;
                    case "LanguageSetup":
                        setup.Add(e);
                        break;
                }
            }

            foreach (XElement s in setup)
            {
                foreach (XElement l in s.Elements())
                {
                    if (l.Name.LocalName != "Language") continue;
                    string iso = Child(l, "IsoName")?.Value.Trim() ?? "";
                    if (iso.Length == 0 || export.HasLanguage(iso)) continue;
                    export._languages.Add(new Language(iso, Child(l, "DisplayName")?.Value.Trim() ?? iso,
                        Child(l, "IsPrimary")?.Value.Trim() == "1", Child(l, "IsVoiceOver")?.Value.Trim() == "1"));
                }
            }

            var linked = new HashSet<string>(StringComparer.Ordinal);
            foreach (XElement fragment in fragments)
            {
                string? fragmentId = (string?)fragment.Attribute("Id");
                if (string.IsNullOrEmpty(fragmentId)) continue;
                var line = new Line(fragmentId!);

                XElement? text = Child(fragment, "Text");
                if (text != null)
                {
                    bool hasMarkup = (string?)text.Attribute("HasMarkup") == "1";
                    foreach (XElement localized in text.Elements())
                    {
                        if (localized.Name.LocalName != "LocalizedString") continue;
                        string? lang = (string?)localized.Attribute("Lang");
                        if (string.IsNullOrEmpty(lang) || line.ByLanguage.ContainsKey(lang!)) continue;


                        string? reference = (string?)localized.Attribute("VoiceOverReference");
                        string? file = null;
                        if (!string.IsNullOrEmpty(reference) && assetFiles.TryGetValue(reference!, out string? found))
                        {
                            file = found;
                            linked.Add(lang!);
                        }
                        string value = hasMarkup ? WithoutMarkup(localized.Value) : localized.Value;
                        line.ByLanguage[lang!] = new LineText(value.Trim(), file);
                        if (!export.HasLanguage(lang!)) export._languages.Add(new Language(lang!, lang!, false, false));
                    }
                }
                export._lines.Add(line);
            }

            foreach (Language language in export._languages)
                if (linked.Contains(language.Iso)) export._voiceOverLanguages.Add(language.Iso);
            return export;
        }

        private static readonly Regex BracketMarkup = new Regex(
            @"\[/?[biu]\]|\[color=#\w+\]|\[/color\]|\[size=\d+\]|\[/size\]",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex StyleBlock = new Regex(@"<style>.*?</style>",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);
        private static readonly Regex StyledTag = new Regex(@"<(p|span) id=""[^""]*"">|</span>",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex ParagraphEnd = new Regex(@"</p>",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly Regex Spaces = new Regex(@"[ \t]{2,}");


        internal static string WithoutMarkup(string text)
        {
            string s = text.Replace("&#39;", "'");
            s = BracketMarkup.Replace(s, "");
            s = StyleBlock.Replace(s, "");
            s = StyledTag.Replace(s, "");

            s = ParagraphEnd.Replace(s, " ");
            return Spaces.Replace(s, " ");
        }

        private bool HasLanguage(string iso)
        {
            foreach (Language language in _languages)
                if (language.Iso == iso) return true;
            return false;
        }

        private static XElement? Child(XElement parent, string localName)
        {
            foreach (XElement child in parent.Elements())
                if (child.Name.LocalName == localName) return child;
            return null;
        }
    }
}
#endif
