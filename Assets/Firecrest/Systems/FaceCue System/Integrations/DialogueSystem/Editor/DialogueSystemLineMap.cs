// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable









#if UNITY_EDITOR && FACECUE_DIALOGUE_SYSTEM
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using PixelCrushers.DialogueSystem;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.DialogueSystem
{
    internal sealed class DialogueSystemLineMap
    {
        internal enum Match
        {
            None,
            Found,
            Duplicate,
        }

        internal readonly struct Line
        {
            internal readonly string Text;
            internal readonly bool HadVariables;
            internal readonly bool HadLua;
            internal readonly bool HadInputPrompt;

            internal Line(string text, bool hadVariables, bool hadLua, bool hadInputPrompt)
            {
                Text = text;
                HadVariables = hadVariables;
                HadLua = hadLua;
                HadInputPrompt = hadInputPrompt;
            }
        }

        internal sealed class Counts
        {
            internal int InvalidNames;
            internal int CustomMarkedMethods;
            internal bool CustomMissing;
            internal int ClipsWithVariables;
            internal int ClipsWithLua;
            internal int ClipsWithInputPrompts;

            internal int ClipsWithRuntimeParts;

            internal int ClipsThatMayDiffer;

            internal void CountClip(Line line)
            {
                if (line.HadVariables) ClipsWithVariables++;
                if (line.HadLua) ClipsWithLua++;
                if (line.HadInputPrompt) ClipsWithInputPrompts++;
                if (line.HadLua || line.HadInputPrompt) ClipsWithRuntimeParts++;
                if (line.HadVariables || line.HadLua || line.HadInputPrompt) ClipsThatMayDiffer++;
            }
        }

        private readonly Dictionary<string, Line> _lines = new Dictionary<string, Line>(StringComparer.Ordinal);
        private readonly HashSet<string> _duplicates = new HashSet<string>(StringComparer.Ordinal);

        internal int Count => _lines.Count;

        internal Match TryGet(string name, out Line line)
        {
            if (_duplicates.Contains(name))
            {
                line = default;
                return Match.Duplicate;
            }
            return _lines.TryGetValue(name, out line) ? Match.Found : Match.None;
        }

        private void Add(string name, Line line)
        {
            if (_duplicates.Contains(name)) return;
            if (_lines.Remove(name))
            {
                _duplicates.Add(name);
                return;
            }
            _lines.Add(name, line);
        }








        internal static DialogueSystemLineMap Build(IReadOnlyList<DialogueDatabase> databases, EntrytagFormat format,
            Func<Conversation, DialogueEntry, string>? custom, string language, string code, Counts counts)
        {
            var map = new DialogueSystemLineMap();
            if (databases.Count == 0) return map;


            DialogueDatabase? merged = null;
            DialogueDatabase database = databases[0];
            if (databases.Count > 1)
            {
                merged = ScriptableObject.CreateInstance<DialogueDatabase>();
                merged.hideFlags = HideFlags.HideAndDontSave;
                foreach (DialogueDatabase db in databases) merged.Add(db);
                database = merged;
            }

            try
            {
                foreach (Conversation conversation in database.conversations)
                {
                    foreach (DialogueEntry entry in conversation.dialogueEntries)
                    {

                        if (entry.id == 0 || entry.isGroup) continue;

                        string tag = format == EntrytagFormat.Custom
                            ? custom != null ? custom(conversation, entry) : DialogueDatabase.InvalidEntrytag
                            : database.GetEntrytag(conversation, entry, format);
                        if (string.IsNullOrEmpty(tag) || tag == DialogueDatabase.InvalidEntrytag)
                        {
                            counts.InvalidNames++;
                            continue;
                        }

                        string raw = string.IsNullOrEmpty(language)
                            ? !string.IsNullOrEmpty(entry.DialogueText) ? entry.DialogueText : entry.MenuText
                            : Field.LookupValue(entry.fields, language);
                        string name = string.IsNullOrEmpty(code) ? tag : tag + "_" + code;
                        map.Add(name, DialogueSystemTextCleaner.Clean(raw, database));
                    }
                }
            }
            finally
            {
                if (merged != null) UnityEngine.Object.DestroyImmediate(merged);
            }
            return map;
        }








        internal static void AddLocalizations(DialogueDatabase database, List<string> codes)
        {
            var seen = new HashSet<string>(codes, StringComparer.Ordinal);
            foreach (Conversation conversation in database.conversations)
            {
                foreach (DialogueEntry entry in conversation.dialogueEntries)
                {
                    if (entry.id == 0 || entry.isGroup || entry.fields == null) continue;
                    foreach (Field field in entry.fields)
                    {
                        if (field.type != FieldType.Localization || string.IsNullOrEmpty(field.title)) continue;
                        if (field.title.Contains(" ") || string.IsNullOrEmpty(field.value)) continue;
                        if (seen.Add(field.title)) codes.Add(field.title);
                    }
                }
            }
        }
    }

    internal static class DialogueSystemTextCleaner
    {
        private static readonly Regex LuaTag = new Regex(@"\[lua\(.*?\)\]");
        private static readonly Regex VarInputTag = new Regex(@"\[var=\?[^\]]*\]");
        private static readonly Regex VarTag = new Regex(@"\[(var|autocase)=([^\]]*)\]");
        private static readonly Regex DisplayTag = new Regex(
            @"\[(pic|pica|picc)=[0-9a-zA-Z_]+\]|\[(a|f|auto|nosubtitle)\]|\[position\s+[0-9]+\]|\[position=[0-9]+\]|\[panel=[0-9]+\]|\[/?em[0-9]+\]");

        private static readonly Regex TypewriterCode = new Regex(@"\\[\.,\^<>]");
        private static readonly Regex Spaces = new Regex(@"[ \t]{2,}");




        internal static DialogueSystemLineMap.Line Clean(string? raw, DialogueDatabase database)
        {
            if (string.IsNullOrEmpty(raw)) return new DialogueSystemLineMap.Line("", false, false, false);
            string text = raw!;

            bool hadLua = LuaTag.IsMatch(text);
            if (hadLua) text = LuaTag.Replace(text, "");

            bool hadInputPrompt = VarInputTag.IsMatch(text);
            if (hadInputPrompt) text = VarInputTag.Replace(text, "");

            bool hadVariables = false;
            text = VarTag.Replace(text, m =>
            {
                hadVariables = true;
                return InitialValue(database, m.Groups[2].Value.Trim());
            });

            text = text.Replace('|', ' ').Replace('\n', ' ').Replace('\r', ' ');
            text = DisplayTag.Replace(text, "");
            text = TypewriterCode.Replace(text, "");
            text = Spaces.Replace(text, " ").Trim();
            return new DialogueSystemLineMap.Line(text, hadVariables, hadLua, hadInputPrompt);
        }


        private static string InitialValue(DialogueDatabase database, string name)
        {
            string key = LuaKey(name);
            foreach (Variable variable in database.variables)
            {
                if (variable == null) continue;
                if (variable.Name == name || LuaKey(variable.Name) == key) return variable.InitialValue ?? "";
            }
            return "";
        }

        private static string LuaKey(string? name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            var sb = new StringBuilder(name!.Length);
            foreach (char c in name) sb.Append(char.IsLetterOrDigit(c) ? c : '_');
            return sb.ToString();
        }
    }

    internal static class DialogueSystemCustomEntrytag
    {
        private static string _lastProblem = "";

        internal readonly struct Resolution
        {
            internal readonly Func<Conversation, DialogueEntry, string>? Method;
            internal readonly int MarkedCount;
            internal readonly string DisplayName;
            internal readonly bool FromAttribute;

            internal Resolution(Func<Conversation, DialogueEntry, string>? method, int markedCount,
                string displayName, bool fromAttribute)
            {
                Method = method;
                MarkedCount = markedCount;
                DisplayName = displayName;
                FromAttribute = fromAttribute;
            }
        }







        internal static Func<Conversation, DialogueEntry, string>? Find(out int marked)
        {
            Resolution resolved = Resolve();
            marked = resolved.MarkedCount;
            return resolved.Method;
        }


        internal static Resolution Resolve()
            => Resolve(FilterProjectCandidates(TypeCache.GetMethodsWithAttribute<FaceCueCustomEntrytagAttribute>()),
                DialogueDatabase.getCustomEntrytag);


        internal static Resolution Resolve(IEnumerable<MethodInfo> candidates,
            DialogueDatabase.GetCustomEntrytagDelegate? assigned)
        {
            var found = new List<MethodInfo>();
            foreach (MethodInfo method in candidates)
            {
                if (HasShape(method)) found.Add(method);
                else WarnShape(method);
            }

            if (found.Count == 1)
            {
                var del = (Func<Conversation, DialogueEntry, string>)Delegate.CreateDelegate(
                    typeof(Func<Conversation, DialogueEntry, string>), found[0]);
                return new Resolution(del, 1, FormatMethodName(found[0]), fromAttribute: true);
            }
            if (found.Count > 1) return new Resolution(null, found.Count, "", fromAttribute: false);

            if (assigned != null)
            {
                string name = assigned.Method != null ? FormatMethodName(assigned.Method) : "DialogueDatabase.getCustomEntrytag";
                return new Resolution((c, e) => assigned(c, e), 0, name, fromAttribute: false);
            }
            return new Resolution(null, 0, "", fromAttribute: false);
        }

        private static IEnumerable<MethodInfo> FilterProjectCandidates(IEnumerable<MethodInfo> methods)
        {
            foreach (MethodInfo method in methods)
                if (!IsTestMethod(method)) yield return method;
        }

        internal static bool IsTestMethod(MethodInfo method)
        {
            Type? declaring = method.DeclaringType;
            if (declaring == null) return false;
            string? ns = declaring.Namespace;
            if (ns != null && ns.StartsWith("Firecrest.Systems.FaceCue.Tests.", StringComparison.Ordinal))
                return true;

            string? asmName = declaring.Assembly.GetName().Name;
            if (string.IsNullOrEmpty(asmName)) return false;

            if (asmName == "Assembly-CSharp" || asmName == "Assembly-CSharp-Editor"
                || asmName == "Assembly-CSharp-firstpass" || asmName == "Assembly-CSharp-Editor-firstpass")
                return false;

            foreach (AssemblyName referenced in declaring.Assembly.GetReferencedAssemblies())
                if (string.Equals(referenced.Name, "nunit.framework", StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        private static string FormatMethodName(MethodInfo method)
            => method.DeclaringType != null ? method.DeclaringType.Name + "." + method.Name : method.Name;

        private static bool HasShape(MethodInfo method)
        {
            if (!method.IsStatic || !method.IsPublic || method.ReturnType != typeof(string)) return false;
            ParameterInfo[] p = method.GetParameters();
            return p.Length == 2 && p[0].ParameterType == typeof(Conversation) && p[1].ParameterType == typeof(DialogueEntry);
        }

        private static void WarnShape(MethodInfo method)
        {
            string where = method.DeclaringType != null ? method.DeclaringType.FullName + "." + method.Name : method.Name;
            if (where == _lastProblem) return;
            _lastProblem = where;
            Debug.LogWarning("[FaceCue] Custom Entrytag Method {" + where + "} Not Used.\n\n" +
                "It carries [FaceCueCustomEntrytag], but the Cue Baker can only call a public static method that " +
                "returns a string and takes a Conversation and a DialogueEntry, so the lines it names have no " +
                "name for now. Give the method that shape.");
        }
    }
}
#endif
