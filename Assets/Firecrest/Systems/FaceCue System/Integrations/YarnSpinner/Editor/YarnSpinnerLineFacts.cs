// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable

















#if UNITY_EDITOR && FACECUE_YARN_SPINNER
using System;
using System.Collections.Generic;
using System.Reflection;

using Yarn.Compiler;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{

    internal sealed class YarnSpinnerLineFacts
    {

        internal readonly struct Line
        {

            internal readonly bool IsImplicit;


            internal readonly string? ShadowOf;





            internal readonly IReadOnlyList<string?> Expressions;

            internal Line(bool isImplicit, string? shadowOf, IReadOnlyList<string?> expressions)
            {
                IsImplicit = isImplicit;
                ShadowOf = shadowOf;
                Expressions = expressions;
            }
        }

        private static readonly IReadOnlyList<string?> NoExpressions = Array.Empty<string?>();


        private const string LineStatement = "Line_statementContext";
        private const string ValueExpression = "ExpValueContext";
        private const string VariableValue = "ValueVarContext";

        private readonly Dictionary<string, Line> _lines = new Dictionary<string, Line>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _startingValues = new Dictionary<string, string>(StringComparer.Ordinal);

        private YarnSpinnerLineFacts(string? problem)
        {
            Problem = problem;
        }


        internal string? Problem { get; }


        internal int Count => _lines.Count;


        internal IEnumerable<string> LineIds => _lines.Keys;







        internal static YarnSpinnerLineFacts FromProjectFile(string projectPath)
        {
            Project project;
            CompilationJob job;
            try
            {
                project = Project.LoadFromFile(projectPath);
                job = CompilationJob.CreateFromFiles(project.SourceFiles);
            }
            catch (Exception e)
            {
                return new YarnSpinnerLineFacts("The Yarn Project or one of its scripts can't be read: " + e.Message);
            }
            job.LanguageVersion = project.FileVersion;
            job.CompilationType = CompilationJob.Type.StringsOnly;

            CompilationResult result;
            try
            {
                result = Compiler.Compile(job);
            }
            catch (Exception e)
            {
                return new YarnSpinnerLineFacts("Yarn Spinner couldn't compile the project: " + e.Message);
            }
            if (result.ContainsErrors)
                return new YarnSpinnerLineFacts("The Yarn Project has errors. Fix them in its scripts, then look again.");

            var facts = new YarnSpinnerLineFacts(null);
            facts.ReadLines(result, project.SourceFiles);
            return facts;
        }





        internal bool TryGet(string lineId, out Line line) => _lines.TryGetValue(lineId, out line);





        internal bool TryGetStartingValue(string variable, out string text) => _startingValues.TryGetValue(variable, out text);





        internal void ReadStartingValues(IReadOnlyDictionary<string, IConvertible>? imported)
        {
            if (imported == null) return;
            foreach (KeyValuePair<string, IConvertible> pair in imported)
            {


                if (pair.Value != null) _startingValues[pair.Key] = pair.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        private void ReadLines(CompilationResult result, IEnumerable<string> sourceFiles)
        {
            if (result.StringTable == null) return;

            var byPlace = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (string path in sourceFiles)
            {
                string source;
                try
                {
                    source = System.IO.File.ReadAllText(path);
                }
                catch (Exception)
                {

                    continue;
                }
#if FACECUE_YARN_SPINNER_BEFORE_3_1
                FileParseResult parsed = Utility.ParseSource(source).Item1;
#else
                FileParseResult parsed = Utility.ParseSourceText(source, path);
#endif
                CollectLineStatements(path, Get(parsed, "Tree"), byPlace);
            }

            foreach (KeyValuePair<string, StringInfo> entry in result.StringTable)
            {
                StringInfo info = entry.Value;
                IReadOnlyList<string?> expressions =
                    byPlace.TryGetValue(Place(info.fileName, info.lineNumber), out object statement)
                        ? ExpressionsOf(statement)
                        : NoExpressions;
                _lines[entry.Key] = new Line(info.isImplicitTag, string.IsNullOrEmpty(info.shadowLineID) ? null : info.shadowLineID,
                    expressions);
            }
        }

        private static void CollectLineStatements(string fileName, object? tree, Dictionary<string, object> into)
        {
            if (tree == null) return;
            var pending = new Stack<object>();
            pending.Push(tree);
            while (pending.Count > 0)
            {
                object node = pending.Pop();
                if (node.GetType().Name == LineStatement && Get(Get(node, "Start"), "Line") is int line)
                    into[Place(fileName, line)] = node;
                int count = Get(node, "ChildCount") is int children ? children : 0;
                for (int i = count - 1; i >= 0; i--)
                {
                    object? child = ChildOf(node, i);
                    if (child != null) pending.Push(child);
                }
            }
        }


        private static IReadOnlyList<string?> ExpressionsOf(object statement)
        {
            if (!(Call(Call(statement, "line_formatted_text"), "expression") is Array expressions) || expressions.Length == 0)
                return NoExpressions;

            var names = new string?[expressions.Length];
            for (int i = 0; i < expressions.Length; i++)
            {
                object? expression = expressions.GetValue(i);
                object? value = expression?.GetType().Name == ValueExpression ? Call(expression, "value") : null;
                names[i] = value?.GetType().Name == VariableValue ? Call(Call(value, "variable"), "GetText") as string : null;
            }
            return names;
        }



        private static object? Get(object? target, string property) =>
            target?.GetType().GetProperty(property, BindingFlags.Instance | BindingFlags.Public)?.GetValue(target);


        private static object? Call(object? target, string method)
        {
            if (target == null) return null;
            MethodInfo? found = target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.Public, null, Type.EmptyTypes, null);
            return found?.Invoke(target, null);
        }

        private static object? ChildOf(object node, int index)
        {
            foreach (MethodInfo method in node.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public))
            {
                if (method.Name != "GetChild" || method.IsGenericMethodDefinition) continue;
                ParameterInfo[] parameters = method.GetParameters();
                if (parameters.Length == 1 && parameters[0].ParameterType == typeof(int)) return method.Invoke(node, new object[] { index });
            }
            return null;
        }

        private static string Place(string? fileName, int lineNumber) =>
            (fileName ?? "").Replace('\\', '/') + "\n" + lineNumber;
    }
}
#endif
