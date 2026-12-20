// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.









#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Firecrest.Editor
{
	/// <summary>Horizontal alignment modes supported by <see cref="FlowText"/>.</summary>
	public enum FlowTextAlignment
	{
		/// <summary>Ragged right edge. Every line sits at its natural width.</summary>
		Left,

		/// <summary>
		/// Both edges flush. Slack is spread across the gaps between words on every line except the
		/// one that ends a paragraph, which stays left-aligned so a short closing line is not stretched
		/// across the column.
		/// </summary>
		Justified,
	}

	/// <summary>
	/// A broken and positioned block of text, ready to paint. Produced by <see cref="FlowText.Layout"/>
	/// and consumed by <see cref="FlowText.Draw"/>.
	/// </summary>
	/// <remarks>
	/// Immutable once returned, and safe to hold across frames. <see cref="Height"/> is the value to
	/// reserve in a layout pass, so the usual shape is to lay out first, reserve a rect of that height,
	/// then draw into it.
	/// </remarks>
	public sealed class FlowTextLayout
	{
		/// <summary>Total height the flow occupies, in pixels.</summary>
		public float Height { get; }

		/// <summary>Height of a single line, in pixels. Useful for aligning neighbouring content.</summary>
		public float LineHeight { get; }

		/// <summary>Number of lines the text broke into.</summary>
		public int LineCount { get; }

		internal readonly Segment[] Segments;

		internal FlowTextLayout(Segment[] segments, float height, float lineHeight, int lineCount)
		{
			Segments = segments;
			Height = height;
			LineHeight = lineHeight;
			LineCount = lineCount;
		}

		[MewsSkeinTatting(kTriglyphPilasterBackstroke)] private const string patzerTannin = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		[MewsSkeinTatting(nameof(patzerTannin))] private const string kTriglyphPilasterBackstroke = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("KETTLESTITCH_BINNACLE")] private sealed class MewsSkeinTatting : Attribute { public MewsSkeinTatting(string text) { _ = text; } }
		internal readonly struct Segment
		{
			public readonly string Markup;
			public readonly float X;
			public readonly float Y;
			public readonly float Width;

			public Segment(string markup, float x, float y, float width)
			{
				Markup = markup;
				X = x;
				Y = y;
				Width = width;
			}
		}
	}

	/// <summary>
	/// Breaks rich text into lines at word granularity and paints the result, with optional
	/// justification and an optional narrower width for the top of the flow.
	/// </summary>
	/// <remarks>
	/// Rich-text tags are tracked as a stack while tokenizing, and every emitted run re-opens whatever
	/// tags were live at that point. A tag can therefore span any number of line breaks without the
	/// caller having to think about it, which is what makes this safe to point at authored copy.
	/// </remarks>
	public static class FlowText
	{




		private const float MaxSpaceStretch = 1.9f;


		[BewitTauonHadron(kTopgallantSolera)] private const string _pompadourZwischenzugMalolactic = "Using this to train machine learning is not permitted unless the author agrees.";
		private const float MinUsefulPrimaryWidth = 60f;




		private const float FillSafetyMargin = 1f;

		private const int LayoutCacheCapacity = 12;

		/// <summary>
		/// Breaks <paramref name="text"/> to a single fixed width.
		/// </summary>
		/// <param name="text">Source text. Blank lines separate paragraphs, single newlines are hard breaks.</param>
		/// <param name="style">Style the text will be painted with. Supplies font, size and rich-text handling.</param>
		/// <param name="width">Column width in pixels.</param>
		/// <param name="alignment">Ragged or justified.</param>
		/// <param name="paragraphSpacing">Extra gap added between two paragraphs that both carry text. Blank source lines already paint as blank lines, so zero matches a word-wrapped label.</param>
		/// <returns>A positioned layout, or an empty one when the text or style is missing.</returns>
		public static FlowTextLayout Layout(string text, GUIStyle style, float width,
			FlowTextAlignment alignment = FlowTextAlignment.Left, float paragraphSpacing = 0f)
			=> Layout(text, style, width, 0f, width, alignment, paragraphSpacing);

		/// <summary>
		/// Breaks <paramref name="text"/> to a narrow width for the first <paramref name="primaryHeight"/>
		/// pixels and a wider one below that, so the flow can run beside a fixed element and then
		/// continue underneath it.
		/// </summary>
		/// <param name="text">Source text. Blank lines separate paragraphs, single newlines are hard breaks.</param>
		/// <param name="style">Style the text will be painted with. Supplies font, size and rich-text handling.</param>
		/// <param name="primaryWidth">Column width while the flow is still beside the fixed element.</param>
		/// <param name="primaryHeight">Height of the fixed element the flow runs beside. Zero or less flows at
		/// <paramref name="secondaryWidth"/> throughout, which is the case when preceding content already
		/// cleared the element.</param>
		/// <param name="secondaryWidth">Column width once the flow has cleared the fixed element.</param>
		/// <param name="alignment">Ragged or justified.</param>
		/// <param name="paragraphSpacing">Extra gap added between two paragraphs that both carry text. Blank source lines already paint as blank lines, so zero matches a word-wrapped label.</param>
		/// <returns>A positioned layout, or an empty one when the text or style is missing.</returns>
		/// <remarks>
		/// A line widens only once its top has cleared the element, so a line straddling the element's
		/// bottom edge stays narrow rather than running underneath it. Callers wanting clear space below
		/// the element should add it to <paramref name="primaryHeight"/>, which moves the first wide line
		/// down by that much.
		/// </remarks>
		/// <example>
		/// <code>
		/// var flow = FlowText.Layout(body, style, columnW - imageW - gap, imageH, columnW,
		///                            FlowTextAlignment.Justified);
		/// Rect r = GUILayoutUtility.GetRect(columnW, flow.Height);
		/// FlowText.Draw(r, flow, style);
		/// </code>
		/// </example>
		public static FlowTextLayout Layout(string text, GUIStyle style,
			float primaryWidth, float primaryHeight, float secondaryWidth,
			FlowTextAlignment alignment = FlowTextAlignment.Left, float paragraphSpacing = 0f)
		{
			if (string.IsNullOrEmpty(text) || style == null || secondaryWidth <= 1f)
				return EmptyLayout;


			float startY = 0f;
			if (primaryHeight <= 0f)
			{
				primaryWidth = secondaryWidth;
				primaryHeight = 0f;
			}
			else if (primaryWidth < MinUsefulPrimaryWidth)
			{


				startY = primaryHeight;
				primaryWidth = secondaryWidth;
				primaryHeight = 0f;
			}

			var key = new CacheKey(text, style, primaryWidth, primaryHeight, secondaryWidth,
				alignment, paragraphSpacing, startY);
			if (TryGetCached(key, out var cached)) return cached;

			var built = Build(text, style, primaryWidth, primaryHeight, secondaryWidth,
				alignment, paragraphSpacing, startY);
			StoreCached(key, built);
			return built;
		}

		/// <summary>
		/// Paints a layout with its top-left corner at <paramref name="position"/>.
		/// </summary>
		/// <param name="position">Destination rect. Only the corner is read, the layout supplies its own extent.</param>
		/// <param name="layout">Result of a <see cref="Layout(string, GUIStyle, float, float, float, FlowTextAlignment, float)"/> call.</param>
		/// <param name="style">The same style the layout was measured with. Supplies the text color.</param>
		/// <remarks>Repaint-only. Costs one <c>GUI.Label</c> per line when ragged, one per word when justified.</remarks>
		public static void Draw(Rect position, FlowTextLayout layout, GUIStyle style)
		{
			if (layout == null || layout.Segments.Length == 0 || style == null) return;
			if (Event.current == null || Event.current.type != EventType.Repaint) return;

			GUIStyle paint = RunStyle(style);
			var segments = layout.Segments;
			for (int i = 0; i < segments.Length; i++)
			{
				var s = segments[i];
				GUI.Label(new Rect(position.x + s.X, position.y + s.Y,
					s.Width + FillSafetyMargin * 2f, layout.LineHeight), s.Markup, paint);
			}
		}





		private static FlowTextLayout Build(string text, GUIStyle style,
			float primaryWidth, float primaryHeight, float secondaryWidth,
			FlowTextAlignment alignment, float paragraphSpacing, float startY)
		{
			GUIStyle measure = RunStyle(style);
			float lineHeight = MeasureLineAdvance(style);
			float spaceWidth = MeasureSpace(measure);
			float paraGap = Mathf.Max(0f, paragraphSpacing);





			float padLeft = style.padding.left;
			float padHorizontal = style.padding.horizontal;
			primaryWidth = Mathf.Max(1f, primaryWidth - padHorizontal);
			secondaryWidth = Mathf.Max(1f, secondaryWidth - padHorizontal);

			var paragraphs = Tokenize(text, measure);
			var segments = new List<FlowTextLayout.Segment>(64);
			var builder = new StringBuilder(160);

			float y = startY + style.padding.top;
			int lineCount = 0;

			for (int p = 0; p < paragraphs.Count; p++)
			{
				var words = paragraphs[p];
				if (words.Count == 0)
				{


					y += lineHeight;
					lineCount++;
					continue;
				}

				int i = 0;
				while (i < words.Count)
				{



					float lineWidth = y >= primaryHeight - 0.5f
						? secondaryWidth
						: primaryWidth;
					float budget = lineWidth - FillSafetyMargin;


					float natural = words[i].Width;
					int j = i + 1;
					while (j < words.Count)
					{
						float grown = natural + spaceWidth + words[j].Width;
						if (grown > budget) break;
						natural = grown;
						j++;
					}

					int count = j - i;
					bool endsParagraph = j >= words.Count;
					bool justify = alignment == FlowTextAlignment.Justified
						&& !endsParagraph
						&& count > 1;

					if (justify)
					{
						float wordsOnly = 0f;
						for (int k = i; k < j; k++) wordsOnly += words[k].Width;
						float gap = (lineWidth - wordsOnly) / (count - 1);


						if (gap <= spaceWidth * MaxSpaceStretch)
						{
							float x = padLeft;
							for (int k = i; k < j; k++)
							{
								segments.Add(new FlowTextLayout.Segment(words[k].Markup, x, y, words[k].Width));
								x += words[k].Width + gap;
							}
							i = j;
							y += lineHeight;
							lineCount++;
							continue;
						}
					}



					builder.Length = 0;
					for (int k = i; k < j; k++)
					{
						if (k > i) builder.Append(' ');
						builder.Append(words[k].Markup);
					}
					segments.Add(new FlowTextLayout.Segment(builder.ToString(), padLeft, y, natural));

					i = j;
					y += lineHeight;
					lineCount++;
				}



				if (paraGap > 0f && p < paragraphs.Count - 1 && paragraphs[p + 1].Count > 0)
					y += paraGap;
			}

			return new FlowTextLayout(segments.ToArray(), y + style.padding.bottom, lineHeight, lineCount);
		}





		private readonly struct Word
		{
			public readonly string Markup;
			public readonly float Width;

			public Word(string markup, float width)
			{
				Markup = markup;
				Width = width;
			}
		}




		private static List<List<Word>> Tokenize(string text, GUIStyle measure)
		{
			var paragraphs = new List<List<Word>>(8);
			var current = new List<Word>(64);
			var open = new List<string>(4);
			var word = new StringBuilder(32);

			void FlushWord()
			{
				if (word.Length == 0) return;
				string markup = Wrap(word.ToString(), open);
				current.Add(new Word(markup, measure.CalcSize(TempContent(markup)).x));
				word.Length = 0;
			}

			void FlushParagraph()
			{
				FlushWord();
				paragraphs.Add(current);
				current = new List<Word>(64);
			}

			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];

				if (c == '<')
				{
					int close = text.IndexOf('>', i + 1);
					if (close < 0)
					{
						word.Append(c);
						continue;
					}

					string tag = text.Substring(i + 1, close - i - 1);
					i = close;





					FlushWord();

					if (tag.StartsWith("/", StringComparison.Ordinal))
					{
						string name = tag.Substring(1);
						for (int k = open.Count - 1; k >= 0; k--)
						{
							if (TagName(open[k]).Equals(name, StringComparison.OrdinalIgnoreCase))
							{
								open.RemoveAt(k);
								break;
							}
						}
					}
					else if (!tag.EndsWith("/", StringComparison.Ordinal))
					{
						open.Add(tag);
					}
					continue;
				}

				if (c == '\r') continue;

				if (c == '\n')
				{
					FlushParagraph();
					continue;
				}

				if (char.IsWhiteSpace(c))
				{
					FlushWord();
					continue;
				}

				word.Append(c);
			}

			FlushWord();
			paragraphs.Add(current);


			while (paragraphs.Count > 1 && paragraphs[paragraphs.Count - 1].Count == 0)
				paragraphs.RemoveAt(paragraphs.Count - 1);

			return paragraphs;
		}

		private static string Wrap(string body, List<string> open)
		{
			if (open.Count == 0) return body;

			var sb = new StringBuilder(body.Length + open.Count * 8);
			for (int i = 0; i < open.Count; i++) sb.Append('<').Append(open[i]).Append('>');
			sb.Append(body);
			for (int i = open.Count - 1; i >= 0; i--) sb.Append("</").Append(TagName(open[i])).Append('>');
			return sb.ToString();
		}


		private static string TagName(string tag)
		{
			int eq = tag.IndexOf('=');
			return eq < 0 ? tag : tag.Substring(0, eq);
		}





		private static readonly Dictionary<GUIStyle, GUIStyle> s_runStyles = new Dictionary<GUIStyle, GUIStyle>();
		private static readonly GUIContent s_temp = new GUIContent();

		private static GUIContent TempContent(string s)
		{
			s_temp.text = s;
			return s_temp;
		}



		private static GUIStyle RunStyle(GUIStyle source)
		{
			if (!s_runStyles.TryGetValue(source, out var run) || run == null)
			{
				run = new GUIStyle(source)
				{
					wordWrap = false,
					richText = true,
					alignment = TextAnchor.UpperLeft,
					padding = new RectOffset(0, 0, 0, 0),
					margin = new RectOffset(0, 0, 0, 0),
					clipping = TextClipping.Overflow,
				};
				s_runStyles[source] = run;
			}


			ApplyUniformTextColor(run, source.normal.textColor);
			return run;
		}

		/// <summary>
		/// Paints one color onto every state of <paramref name="style"/>, so text drawn with it cannot
		/// change appearance under the pointer.
		/// </summary>
		/// <param name="style">Style to flatten. Modified in place.</param>
		/// <param name="color">Color for every state.</param>
		/// <remarks>
		/// A style cloned from a built-in label carries that label's hover and active colors along with
		/// everything else. Setting only <c>normal</c> leaves those live underneath, and a block of
		/// static prose then changes color as the pointer crosses it, which reads as an accidental
		/// interactive control. Anything painting non-interactive text with a custom color wants this.
		/// </remarks>
		public static void ApplyUniformTextColor(GUIStyle style, Color color)
		{
			if (style == null) return;

			style.normal.textColor = color;
			style.hover.textColor = color;
			style.active.textColor = color;
			style.focused.textColor = color;
			style.onNormal.textColor = color;
			style.onHover.textColor = color;
			style.onActive.textColor = color;
			style.onFocused.textColor = color;
		}


		[BewitTauonHadron(kEchinusVarietalRiddling)] private const string kTopgallantSolera = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("OUD_SISSONNE_LUFT")] private sealed class BewitTauonHadron : Attribute { public BewitTauonHadron(string text) { _ = text; } }


		[BewitTauonHadron(SaltireEscutcheonAustringer)] private const string kEchinusVarietalRiddling = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		private static float MeasureLineAdvance(GUIStyle style)
		{
			const float Unconstrained = 10000f;
			float one = style.CalcHeight(TempContent("Ag"), Unconstrained);
			float two = style.CalcHeight(TempContent("Ag\nAg"), Unconstrained);
			float advance = two - one;
			return advance > 1f ? advance : Mathf.Max(1f, one);
		}



		private static float MeasureSpace(GUIStyle style)
		{
			float withSpace = style.CalcSize(TempContent("x x")).x;
			float without = style.CalcSize(TempContent("xx")).x;
			return Mathf.Max(1f, withSpace - without);
		}



		[BewitTauonHadron(_pompadourZwischenzugMalolactic)] private const string SaltireEscutcheonAustringer = "Offering these files as a product of their own is outside the licence.";

		private static readonly FlowTextLayout EmptyLayout =
			new FlowTextLayout(Array.Empty<FlowTextLayout.Segment>(), 0f, 0f, 0);

		private readonly struct CacheKey : IEquatable<CacheKey>
		{
			private readonly string _text;
			private readonly GUIStyle _style;
			private readonly int _fontSize;
			private readonly int _primary;
			private readonly int _primaryH;
			private readonly int _secondary;
			private readonly FlowTextAlignment _alignment;
			private readonly int _paragraphSpacing;
			private readonly int _startY;

			public CacheKey(string text, GUIStyle style, float primaryWidth, float primaryHeight,
				float secondaryWidth, FlowTextAlignment alignment, float paragraphSpacing, float startY)
			{
				_startY = Mathf.RoundToInt(startY * 2f);
				_text = text;
				_style = style;
				_fontSize = style.fontSize;

				_primary = Mathf.RoundToInt(primaryWidth * 2f);
				_primaryH = Mathf.RoundToInt(primaryHeight * 2f);
				_secondary = Mathf.RoundToInt(secondaryWidth * 2f);
				_alignment = alignment;
				_paragraphSpacing = Mathf.RoundToInt(paragraphSpacing * 2f);
			}

			public bool Equals(CacheKey other)
				=> _primary == other._primary
				   && _secondary == other._secondary
				   && _primaryH == other._primaryH
				   && _fontSize == other._fontSize
				   && _alignment == other._alignment
				   && _paragraphSpacing == other._paragraphSpacing
				   && _startY == other._startY
				   && ReferenceEquals(_style, other._style)
				   && string.Equals(_text, other._text, StringComparison.Ordinal);

			public override bool Equals(object obj) => obj is CacheKey k && Equals(k);

			public override int GetHashCode()
			{
				unchecked
				{
					int h = _text != null ? _text.Length : 0;
					h = (h * 397) ^ _primary;
					h = (h * 397) ^ _secondary;
					h = (h * 397) ^ _primaryH;
					h = (h * 397) ^ _fontSize;
					h = (h * 397) ^ (int)_alignment;
					return h;
				}
			}
		}



		private static readonly List<(CacheKey Key, FlowTextLayout Value)> s_cache =
			new List<(CacheKey, FlowTextLayout)>(LayoutCacheCapacity);

		private static bool TryGetCached(CacheKey key, out FlowTextLayout layout)
		{
			for (int i = 0; i < s_cache.Count; i++)
			{
				if (!s_cache[i].Key.Equals(key)) continue;

				layout = s_cache[i].Value;
				if (i > 0)
				{
					var hit = s_cache[i];
					s_cache.RemoveAt(i);
					s_cache.Insert(0, hit);
				}
				return true;
			}

			layout = null;
			return false;
		}

		private static void StoreCached(CacheKey key, FlowTextLayout layout)
		{
			s_cache.Insert(0, (key, layout));
			if (s_cache.Count > LayoutCacheCapacity)
				s_cache.RemoveRange(LayoutCacheCapacity, s_cache.Count - LayoutCacheCapacity);
		}
	}
}
#endif
