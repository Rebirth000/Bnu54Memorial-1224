// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
namespace Firecrest.Systems.FaceCue.Integrations.Articy
{

    internal static class ArticyImporterText
    {

        internal struct Findings
        {

            internal bool FilledIn;


            internal bool Unresolved;
        }







        internal static string Transcript(string? shown, string? stored, bool resolving, out Findings findings)
        {
            findings = default;
            string raw = stored ?? "";
            if (!resolving) return Unescape(raw);

            string resolved = shown ?? raw;
            if (!HasToken(raw)) return resolved;
            if (string.Equals(resolved, raw, System.StringComparison.Ordinal))
            {
                findings.Unresolved = true;
                return Unescape(raw);
            }
            findings.FilledIn = true;
            return resolved;
        }




        internal static bool HasToken(string text)
        {
            for (int i = 0; i < text.Length; i++)
                if (text[i] == '[' && (i == 0 || text[i - 1] != '\\')) return true;
            return false;
        }




        internal static string Unescape(string text)
            => text.IndexOf('\\') < 0 ? text : text.Replace("\\[", "[").Replace("\\]", "]");
    }
}
#endif
