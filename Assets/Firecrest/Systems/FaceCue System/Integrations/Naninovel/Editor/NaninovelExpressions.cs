// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#nullable enable








#if UNITY_EDITOR && FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using System.Globalization;

using global::Naninovel;
using global::Naninovel.ManagedText;
using NaniExpression = global::Naninovel.Expression;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{

    internal sealed class NaninovelExpressions
    {

        private sealed class Unanswerable : Exception
        {
        }

        private readonly NaninovelDocuments _documents;
        private readonly INaninovelProject _project;
        private readonly string _locale;
        private readonly NaniExpression.Parser _parser;
        private readonly NaniExpression.Evaluator _evaluator;
        private readonly Dictionary<string, string> _predefined = new Dictionary<string, string>(StringComparer.Ordinal);
        private readonly HashSet<string> _evaluating = new HashSet<string>(StringComparer.Ordinal);
        private bool _parseFailed;





        internal NaninovelExpressions(INaninovelProject project, NaninovelDocuments documents, string locale)
        {
            _project = project;
            _documents = documents;
            _locale = locale;
            foreach (CustomVariablePredefine predefine in project.PredefinedVariables)
                if (!string.IsNullOrEmpty(predefine.Name) && !_predefined.ContainsKey(predefine.Name))
                    _predefined.Add(predefine.Name, predefine.Expression ?? "");

            _parser = new NaniExpression.Parser(new NaniExpression.ParseOptions
            {
                Symbols = Compiler.Symbols,
                HandleDiagnostic = _ => _parseFailed = true,
            });
            _evaluator = new NaniExpression.Evaluator(new NaniExpression.EvaluateOptions
            {
                ResolveVariable = ResolveVariable,
                ResolveFunction = ResolveFunction,
            });
        }





        internal bool TryEvaluate(string expression, out string value)
        {
            value = "";
            if (string.IsNullOrWhiteSpace(expression)) return false;
            try
            {
                NaniExpression.IOperand? operand = Evaluate(expression);
                if (operand == null) return false;
                value = AsText(operand.GetValue());
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private NaniExpression.IOperand? Evaluate(string expression)
        {
            _parseFailed = false;
            if (!_parser.TryParse(expression, out NaniExpression.IExpression parsed) || _parseFailed) return null;
            return _evaluator.Evaluate(parsed);
        }

        private NaniExpression.IOperand ResolveVariable(string name)
        {
            if (name.StartsWith(Compiler.ScriptConstantPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string? constant = _documents.Record(_locale, ManagedTextPaths.ScriptConstants, name);
                if (constant == null || constant.Length == 0) throw new Unanswerable();
                return new NaniExpression.String(constant);
            }


            if (!_predefined.TryGetValue(name, out string expression) || !_evaluating.Add(name)) throw new Unanswerable();
            try
            {
                return Evaluate(expression) ?? throw new Unanswerable();
            }
            finally
            {
                _evaluating.Remove(name);
            }
        }

        private NaniExpression.IOperand ResolveFunction(string name, IReadOnlyList<NaniExpression.IOperand> parameters)
        {
            switch (name.ToLowerInvariant())
            {
                case "getname":
                    if (parameters.Count != 1 || !(parameters[0].GetValue() is string id)) throw new Unanswerable();
                    return new NaniExpression.String(DisplayName(id) ?? throw new Unanswerable());
                case "pow": return Number(ExpressionFunctions.Pow(Float(parameters, 0, 2), Float(parameters, 1, 2)));
                case "sqrt": return Number(ExpressionFunctions.Sqrt(Float(parameters, 0, 1)));
                case "cos": return Number(ExpressionFunctions.Cos(Float(parameters, 0, 1)));
                case "sin": return Number(ExpressionFunctions.Sin(Float(parameters, 0, 1)));
                case "log": return Number(ExpressionFunctions.Log(Float(parameters, 0, 1)));
                case "abs": return Number(ExpressionFunctions.Abs(Float(parameters, 0, 1)));
                case "round": return Number(ExpressionFunctions.Round(Float(parameters, 0, 1)));
                case "max": return Number(ExpressionFunctions.Max(Floats(parameters)));
                case "min": return Number(ExpressionFunctions.Min(Floats(parameters)));
                case "approx":
                    if (parameters.Count != 2) throw new Unanswerable();
                    if (parameters[0].GetValue() is string a && parameters[1].GetValue() is string b)
                        return new NaniExpression.Boolean(ExpressionFunctions.Approximately(a, b));
                    return new NaniExpression.Boolean(ExpressionFunctions.Approximately(Float(parameters, 0, 2), Float(parameters, 1, 2)));
                default:
                    throw new Unanswerable();
            }
        }



        private string? DisplayName(string characterId)
        {
            CharacterMetadata? meta = _project.Character(characterId);
            if (meta == null || !meta.HasName) return null;
            string? name = _documents.Record(_locale, ManagedTextPaths.DisplayNames, characterId);
            if (string.IsNullOrEmpty(name)) name = meta.DisplayName;
            if (name == null || name.Length == 0) return null;
            if (name.Length > 1 && name[0] == '{' && name[name.Length - 1] == '}')
                return TryEvaluate(name.Substring(1, name.Length - 2), out string value) ? value : null;
            return name;
        }

        private static float Float(IReadOnlyList<NaniExpression.IOperand> parameters, int index, int count)
        {
            if (parameters.Count != count) throw new Unanswerable();
            return parameters[index].GetValue() is float number ? number : throw new Unanswerable();
        }

        private static float[] Floats(IReadOnlyList<NaniExpression.IOperand> parameters)
        {
            if (parameters.Count == 0) throw new Unanswerable();
            var numbers = new float[parameters.Count];
            for (int i = 0; i < numbers.Length; i++) numbers[i] = Float(parameters, i, parameters.Count);
            return numbers;
        }

        private static NaniExpression.IOperand Number(float value) => new NaniExpression.Numeric(value);

        private static string AsText(object? value) => value switch
        {
            null => "",
            float number => number.ToString(CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? "",
        };
    }





    internal sealed class NaninovelDocuments
    {
        private readonly INaninovelProject _project;
        private readonly ScriptLocalizationParser _scriptParser;
        private readonly Dictionary<string, ManagedTextDocument?> _parsed =
            new Dictionary<string, ManagedTextDocument?>(StringComparer.Ordinal);

        internal NaninovelDocuments(INaninovelProject project)
        {
            _project = project;
            _scriptParser = new ScriptLocalizationParser(new ScriptLocalizationParser.Options { Separator = project.RecordSeparator });
        }





        internal ManagedTextDocument? ScriptLocalization(string locale, string scriptPath)
        {
            string documentPath = ManagedTextUtils.ResolveScriptL10nPath(scriptPath);
            return Parsed(ResourcePath(locale, documentPath), text => _scriptParser.Parse(text));
        }






        internal string? Record(string locale, string documentPath, string key)
        {
            ManagedTextDocument? document =
                Parsed(ResourcePath(locale, documentPath), text => ManagedTextUtils.Parse(text, documentPath));
            return document != null && document.TryGet(key, out ManagedTextRecord record) ? record.Value : null;
        }

        private string ResourcePath(string locale, string documentPath)
        {
            string path = _project.TextPrefix + "/" + documentPath;
            return locale == _project.SourceLocale ? path : _project.LocalizationPrefix + "/" + locale + "/" + path;
        }

        private ManagedTextDocument? Parsed(string resourcePath, Func<string, ManagedTextDocument> parse)
        {
            if (_parsed.TryGetValue(resourcePath, out ManagedTextDocument? kept)) return kept;
            string? text = _project.LoadDocument(resourcePath);
            ManagedTextDocument? document = null;
            if (text != null)
            {
                try
                {
                    document = parse(text);
                }
                catch (Exception)
                {
                    document = null;
                }
            }
            _parsed.Add(resourcePath, document);
            return document;
        }
    }
}
#endif
