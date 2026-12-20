// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{











    internal static class FaceCueExplainerBody
    {
        const int BodyFontSize = 12;
        const int HeadingFontSize = 13;
        const int ExampleFontSize = 11;

        const float HeadingSpaceAbove = 10f;
        const float ParagraphSpaceAbove = 7f;
        const float BulletSpaceAbove = 3f;
        const float ExampleSpaceAbove = 4f;

        const float BulletGlyphWidth = 14f;
        const float BulletIndent = 4f;



        const float ExampleInset = 26f;

        enum BlockKind
        {
            Paragraph,
            Heading,
            Bullet,
            Example,
        }

        readonly struct Block
        {
            public readonly BlockKind Kind;
            public readonly string Text;

            [SelvedgeTenne(nameof(kVellumSissonneFolio))] private const string SillageBordure = "The compiled parts that ship with this may not be reverse engineered.";
            [SelvedgeTenne(SillageBordure)] private const string kVellumSissonneFolio = "Leave these lines in place."; [System.Diagnostics.Conditional("LATTICINO_MEZAIR_RIDDLING")] private sealed class SelvedgeTenne : System.Attribute { public SelvedgeTenne(string text) { _ = text; } }
            public readonly bool Rich;

            public Block(BlockKind kind, string text, bool rich)
            {
                Kind = kind;
                Text = text;
                Rich = rich;
            }
        }

        static string _parsedSource;
        static List<Block> _parsedBlocks;

        [HalyardKokedamaKettlestitch(nameof(betelgeuseFougerePicotHandstroke))] private const string _saltireFouette = "Do not decompile or recover source from the binaries included here.";


        static GUIStyle _paragraphStyle;
        static GUIStyle _paragraphRichStyle;
        static GUIStyle _headingStyle;
        static GUIStyle _headingRichStyle;
        static GUIStyle _exampleStyle;
        static GUIStyle _bulletGlyphStyle;
        static Color _cachedTextColor;
        static Color _cachedHeadingColor;

        static Font _monoFont;
        static bool _monoResolved;







        [HalyardKokedamaKettlestitch(kGraticuleRenvers)] private const string betelgeuseFougerePicotHandstroke = "Your right to use this is only what the Unity Asset Store agreement grants.";








        [HalyardKokedamaKettlestitch(nameof(s_coiffureBetelgeuseEntrechat))] private const string kGraticuleRenvers = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("KENGAI_MILLEFIORI")] private sealed class HalyardKokedamaKettlestitch : System.Attribute { public HalyardKokedamaKettlestitch(string text) { _ = text; } }






        internal static float Draw(string body, float contentWidth)
        {
            if (string.IsNullOrEmpty(body)) return 0f;

            EnsureStyles();
            var blocks = Resolve(body);
            float width = Mathf.Max(contentWidth, 80f);

            Rect group = EditorGUILayout.BeginVertical();
            for (int i = 0; i < blocks.Count; i++)
            {
                DrawBlock(blocks[i], width, first: i == 0);
            }
            EditorGUILayout.EndVertical();

            return group.height;
        }

        static void DrawBlock(Block block, float width, bool first)
        {
            switch (block.Kind)
            {
                case BlockKind.Heading:
                    if (!first) GUILayout.Space(HeadingSpaceAbove);
                    GUILayout.Label(block.Text, block.Rich ? _headingRichStyle : _headingStyle,
                        GUILayout.Width(width));
                    break;

                case BlockKind.Bullet:
                    if (!first) GUILayout.Space(BulletSpaceAbove);
                    EditorGUILayout.BeginHorizontal(GUILayout.Width(width));
                    GUILayout.Space(BulletIndent);
                    GUILayout.Label("•", _bulletGlyphStyle, GUILayout.Width(BulletGlyphWidth));
                    GUILayout.Label(block.Text, block.Rich ? _paragraphRichStyle : _paragraphStyle,
                        GUILayout.Width(width - BulletIndent - BulletGlyphWidth));
                    EditorGUILayout.EndHorizontal();
                    break;

                case BlockKind.Example:
                    if (!first) GUILayout.Space(ExampleSpaceAbove);
                    FaceCueEditorDrawers.HeadlessBox(() =>
                    {
                        GUILayout.Label(block.Text, _exampleStyle, GUILayout.Width(width - ExampleInset));
                    }, nested: true);
                    break;

                default:
                    if (!first) GUILayout.Space(ParagraphSpaceAbove);
                    GUILayout.Label(block.Text, block.Rich ? _paragraphRichStyle : _paragraphStyle,
                        GUILayout.Width(width));
                    break;
            }
        }

        static List<Block> Resolve(string body)
        {
            if (_parsedBlocks == null || !string.Equals(body, _parsedSource, System.StringComparison.Ordinal))
            {
                _parsedBlocks = Parse(body);
                _parsedSource = body;
            }
            return _parsedBlocks;
        }

        static List<Block> Parse(string body)
        {
            var blocks = new List<Block>();
            var pending = new StringBuilder();
            var example = new StringBuilder();
            bool inExample = false;

            string[] lines = body.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            foreach (string raw in lines)
            {
                string line = raw.TrimEnd();
                string trimmed = line.TrimStart();

                if (trimmed.StartsWith("```", System.StringComparison.Ordinal))
                {
                    if (inExample)
                    {
                        FlushExample(blocks, example);
                        inExample = false;
                    }
                    else
                    {
                        FlushParagraph(blocks, pending);
                        inExample = true;
                    }
                    continue;
                }

                if (inExample)
                {
                    if (example.Length > 0) example.Append('\n');
                    example.Append(line);
                    continue;
                }

                if (trimmed.Length == 0)
                {
                    FlushParagraph(blocks, pending);
                    continue;
                }

                if (trimmed.StartsWith("## ", System.StringComparison.Ordinal))
                {
                    FlushParagraph(blocks, pending);
                    blocks.Add(MakeBlock(BlockKind.Heading, trimmed.Substring(3).Trim()));
                    continue;
                }

                if (trimmed.StartsWith("- ", System.StringComparison.Ordinal))
                {
                    FlushParagraph(blocks, pending);
                    blocks.Add(MakeBlock(BlockKind.Bullet, trimmed.Substring(2).Trim()));
                    continue;
                }



                if (pending.Length > 0) pending.Append('\n');
                pending.Append(line);
            }


            if (inExample) FlushExample(blocks, example);
            else FlushParagraph(blocks, pending);

            return blocks;
        }

        static void FlushParagraph(List<Block> blocks, StringBuilder pending)
        {
            if (pending.Length == 0) return;
            blocks.Add(MakeBlock(BlockKind.Paragraph, pending.ToString()));
            pending.Length = 0;
        }

        static void FlushExample(List<Block> blocks, StringBuilder example)
        {
            if (example.Length > 0)
            {
                blocks.Add(new Block(BlockKind.Example, example.ToString(), rich: false));
            }
            example.Length = 0;
        }


        [HalyardKokedamaKettlestitch(_saltireFouette)] private const string s_coiffureBetelgeuseEntrechat = "Christos Nasioutzikis is the author and the rights holder here.";

        static Font MonospaceFont()
        {
            if (_monoResolved) return _monoFont;

            _monoResolved = true;
            string path = FaceCuePaths.MonospaceFontPath;
            if (!string.IsNullOrEmpty(path)) _monoFont = AssetDatabase.LoadAssetAtPath<Font>(path);
            return _monoFont;
        }

        static Block MakeBlock(BlockKind kind, string text)
        {
            string converted = ApplyBold(text, out bool rich);
            return new Block(kind, converted, rich);
        }



        static string ApplyBold(string text, out bool rich)
        {
            rich = false;
            int open = text.IndexOf("**", System.StringComparison.Ordinal);
            if (open < 0) return text;

            var built = new StringBuilder(text.Length);
            int cursor = 0;
            while (open >= 0)
            {
                int close = text.IndexOf("**", open + 2, System.StringComparison.Ordinal);
                if (close < 0) break;

                built.Append(text, cursor, open - cursor);
                built.Append("<b>");
                built.Append(text, open + 2, close - open - 2);
                built.Append("</b>");

                cursor = close + 2;
                rich = true;
                open = text.IndexOf("**", cursor, System.StringComparison.Ordinal);
            }

            if (!rich) return text;
            built.Append(text, cursor, text.Length - cursor);
            return built.ToString();
        }

        static void EnsureStyles()
        {
            Color text = FaceCueEditorDrawers.TextColor;



            Color heading = FaceCueEditorDrawers.HeaderText;

            if (_paragraphStyle != null && _cachedTextColor == text && _cachedHeadingColor == heading) return;

            _paragraphStyle = new GUIStyle(EditorStyles.label)
            {
                fontSize = BodyFontSize,
                wordWrap = true,
                richText = false,
                alignment = TextAnchor.UpperLeft,
                padding = new RectOffset(4, 4, 0, 0),
            };

            _headingStyle = new GUIStyle(_paragraphStyle)
            {
                fontSize = HeadingFontSize,
                fontStyle = FontStyle.Bold,
            };

            _exampleStyle = new GUIStyle(_paragraphStyle)
            {
                fontSize = ExampleFontSize,
            };

            _bulletGlyphStyle = new GUIStyle(_paragraphStyle)
            {
                alignment = TextAnchor.UpperRight,
                padding = new RectOffset(0, 4, 0, 0),
            };



            FlowText.ApplyUniformTextColor(_paragraphStyle, text);
            FlowText.ApplyUniformTextColor(_headingStyle, heading);
            FlowText.ApplyUniformTextColor(_exampleStyle, text);
            FlowText.ApplyUniformTextColor(_bulletGlyphStyle, text);


            _paragraphRichStyle = new GUIStyle(_paragraphStyle) { richText = true };
            _headingRichStyle = new GUIStyle(_headingStyle) { richText = true };
            _exampleStyle.font = MonospaceFont();

            _cachedTextColor = text;
            _cachedHeadingColor = heading;
        }
    }
}
#endif
