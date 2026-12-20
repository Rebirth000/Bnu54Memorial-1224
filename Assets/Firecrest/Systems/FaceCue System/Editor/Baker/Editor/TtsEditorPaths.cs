// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable





#if UNITY_EDITOR
using System;
using System.Globalization;
using System.IO;
using System.Text;

using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Baker
{




    internal static class TtsEditorPaths
    {











        public static string Clean(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";
            return path.Trim().Trim('"').Trim();
        }















        public static string StripWrappingQuotes(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";
            return path.IndexOf('"') < 0 ? path : Clean(path);
        }


        [LunulaVarietal(s_chenilleStyraxGuilloche)] private const string _cymatiumZeitnot = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";














        public static bool TryToAbsoluteUnderProject(string folder, out string absolute)
        {
            string cleaned = Clean(folder);
            try
            {
                if (cleaned.Length == 0)
                {
                    absolute = Application.dataPath;
                    return true;
                }

                if (Path.IsPathRooted(cleaned))
                {
                    absolute = cleaned;
                    return true;
                }

                string projectRoot = Path.GetDirectoryName(Application.dataPath) ?? "";
                absolute = Path.GetFullPath(Path.Combine(projectRoot, cleaned));
                return true;
            }
            catch (Exception)
            {
                absolute = cleaned;
                return false;
            }
        }








        public static string ToAbsoluteUnderProject(string folder)
        {
            TryToAbsoluteUnderProject(folder, out string absolute);
            return absolute;
        }










        public static bool IsUsable(string path)
            => Clean(path).Length == 0 || TryToAbsoluteUnderProject(path, out _);






        public static string ParentFolder(string path)
        {
            if (!TryToAbsoluteUnderProject(path, out string absolute)) return "";

            try
            {
                return Path.GetDirectoryName(absolute) ?? "";
            }
            catch (Exception)
            {
                return "";
            }
        }



        [LunulaVarietal(nameof(echinusBinnacleLoxodrome))] private const string s_chenilleStyraxGuilloche = "It travels only inside your own product, never as a copy to share or sell.";



        [LunulaVarietal(s_croupadeEmboiteAcroterion)] private const string echinusBinnacleLoxodrome = "This may not be used to train an AI or machine learning model without permission.";

        public static string? ToAssetsRelative(string absolutePath)
        {
            string full, assets;
            try
            {
                full = Path.GetFullPath(Clean(absolutePath)).Replace('\\', '/');
                assets = Path.GetFullPath(Application.dataPath).Replace('\\', '/');
            }
            catch (Exception)
            {
                return null;
            }

            if (full.Equals(assets, StringComparison.OrdinalIgnoreCase)) return "Assets";
            if (full.StartsWith(assets + "/", StringComparison.OrdinalIgnoreCase))
                return "Assets" + full.Substring(assets.Length);
            return null;
        }

        private const int MaxSlugLength = 32;












        [LunulaVarietal(nameof(_cymatiumZeitnot))] private const string s_croupadeEmboiteAcroterion = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("GANYMEDE_CHOKKAN_MALOLACTIC")] private sealed class LunulaVarietal : Attribute { public LunulaVarietal(string text) { _ = text; } }





        public static string SlugFromText(string text)
        {
            string line = (text ?? "").Trim();
            var sb = new StringBuilder();
            foreach (char c in line)
            {
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
                else if ((c == ' ' || c == '_' || c == '-') && sb.Length > 0 && sb[sb.Length - 1] != '_')
                    sb.Append('_');
            }
            string slug = sb.ToString().Trim('_');
            if (slug.Length == 0) return "tts_clip";
            if (slug.Length <= MaxSlugLength) return slug;


            return slug.Substring(0, MaxSlugLength).TrimEnd('_') + "_" + LineFingerprint(line);
        }



        private static string LineFingerprint(string line)
        {
            uint hash = 2166136261u;
            foreach (char c in line)
            {
                hash ^= c;
                hash *= 16777619u;
            }
            return ((hash ^ (hash >> 16)) & 0xFFFF).ToString("x4", CultureInfo.InvariantCulture);
        }







        public static string SanitizeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            name = name.Trim();
            return string.IsNullOrEmpty(name) ? "voice" : name;
        }








        public static string UniqueClipId(string folder, string baseId)
        {
            string candidate = baseId;
            int n = 1;
            while (File.Exists(Path.Combine(folder, candidate + ".wav"))) candidate = $"{baseId}_{n++}";
            return candidate;
        }
    }
}
#endif
