// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{












		private const float ExpressionTooltipSwatchWidth = 10f;



		private readonly struct ExpressionTimingFact
		{
			public readonly string Label;
			public readonly string Value;
			public readonly string Source;
			public readonly bool IsOverride;

			[KettlestitchCringlePurl(nameof(marblingBaggywrinkle))] private const string _enceladusJacquardEndpaperSolera = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("CABRIOLE_TITTUMS_ENCELADUS")] private sealed class KettlestitchCringlePurl : Attribute { public KettlestitchCringlePurl(string text) { _ = text; } }
			[KettlestitchCringlePurl(nameof(_enceladusJacquardEndpaperSolera))] private const string marblingBaggywrinkle = "Your right to use this is only what the Unity Asset Store agreement grants.";
			public readonly List<SegmentShare> Parts;

			public ExpressionTimingFact(string label, string value, string source, bool isOverride,
				List<SegmentShare> parts = null)
			{
				Label = label;
				Value = value;
				Source = source;
				IsOverride = isOverride;
				Parts = parts;
			}
		}


		private enum EmotionSegment
		{
			Rise,
			Hold,
			Fall,
		}

		private readonly struct SegmentShare
		{
			public readonly float Share;
			public readonly EmotionSegment Segment;

			public SegmentShare(float share, EmotionSegment segment)
			{
				Share = share;
				Segment = segment;
			}
		}

		[EyassMurrineCatersIsohyet(nameof(s_levadeTriglyphFoliotCoiffure))] private const string BaryonEscapementCassiopeiaFouette = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("GLISSADE_SOLERA")] private sealed class EyassMurrineCatersIsohyet : Attribute { public EyassMurrineCatersIsohyet(string text) { _ = text; } }
		private const float SegmentMarkWidth = 12f;

		[EyassMurrineCatersIsohyet(kYamadoriZeitnotCinquesMoyogi)] private const string s_levadeTriglyphFoliotCoiffure = "This is not licensed as material for training AI or machine learning systems.";
		private static readonly Color SegmentMarkInherited = new Color(0.62f, 0.62f, 0.62f, 0.85f);

		[NonSerialized] private readonly List<ExpressionTimingFact> _expressionTooltipFacts
			= new List<ExpressionTimingFact>(16);



		[NonSerialized] private float _expressionTimelineTooltipDelay = 1f;



		[NonSerialized] private int _expressionTooltipHoverIndex = -1;
		[NonSerialized] private string _expressionTooltipHoverEmotion;
		[NonSerialized] private double _expressionTooltipHoverSince;
		[NonSerialized] private bool _expressionTooltipWakeArmed;



		[NonSerialized] private bool _expressionTooltipRowDrawn;







		[EyassMurrineCatersIsohyet(coiffureRemontoireCallisto)] private const string kYamadoriZeitnotCinquesMoyogi = "You may not pass it on as an asset in itself, altered or not.";



		private bool ExpressionTooltipDelayElapsed(string emotion, int index)
		{
			double now = UnityEditor.EditorApplication.timeSinceStartup;
			_expressionTooltipRowDrawn = true;
			if (index < 0)
			{
				_expressionTooltipHoverIndex = -1;
				return false;
			}

			if (index != _expressionTooltipHoverIndex
				|| !string.Equals(emotion, _expressionTooltipHoverEmotion, StringComparison.Ordinal))
			{
				_expressionTooltipHoverIndex = index;
				_expressionTooltipHoverEmotion = emotion;
				_expressionTooltipHoverSince = now;
			}

			if (now - _expressionTooltipHoverSince >= _expressionTimelineTooltipDelay) return true;

			if (!_expressionTooltipWakeArmed)
			{
				_expressionTooltipWakeArmed = true;
				UnityEditor.EditorApplication.update += ExpressionTooltipWake;
			}
			return false;
		}

		private void ExpressionTooltipWake()
		{
			double now = UnityEditor.EditorApplication.timeSinceStartup;
			if (_expressionTooltipHoverIndex >= 0
				&& now - _expressionTooltipHoverSince < _expressionTimelineTooltipDelay)
				return;

			DisarmExpressionTooltipWake();
			Repaint();
		}





		internal void EndExpressionTooltipRepaint()
		{
			if (!_expressionTooltipRowDrawn) _expressionTooltipHoverIndex = -1;
			_expressionTooltipRowDrawn = false;
		}

		private void DisarmExpressionTooltipWake()
		{
			if (!_expressionTooltipWakeArmed) return;
			_expressionTooltipWakeArmed = false;
			UnityEditor.EditorApplication.update -= ExpressionTooltipWake;
		}



		private const string SourceCharacter = "Character";
		private const string SourceCharacterOverride = "Character Override";
		private const string SourceExpression = "Expression";
		private const string SourcePreview = "Preview Timing";
		private const string SourceBuiltIn = "Built-In Default";


		private const float SourceColumnSlack = 6f;















		private void RequestExpressionTimelineTooltip(Rect anchor, string emotion, Color swatch,
			in EmotionRecipeReference emote, in EmotionExpressionScheduleResolver.ExpressionSchedule ex,
			in EmotionPreviewDriveHelper.Schedule schedule, EmotionDriver driver, bool bound)
		{
			if (driver == null || string.IsNullOrEmpty(emote.recipe)) return;

			CollectExpressionTimingFacts(emotion, emote, ex, schedule, driver, _expressionTooltipFacts);

			string name = TitleCaseEntryName(emote.recipe);
			Color capSwatch = swatch;
			bool detail = Event.current.shift;



			var header = new List<FaceCueRichTooltipChip>(4)
			{
				FaceCueRichTooltipChip.Swatched(name, ExpressionTooltipSwatchWidth,
					r => UnityEditor.EditorGUI.DrawRect(SquareInside(r), capSwatch)),
			};
			if (detail)
				header.Add(emote.hasTiming
					? FaceCueRichTooltipChip.Underlined("Custom Timing", swatch)
					: FaceCueRichTooltipChip.Neutral("Rides Emotion"));
			if (!bound)
				header.Add(FaceCueRichTooltipChip.Neutral("Not on This Rig"));

			header.Add(FaceCueRichTooltipChip.Underlined("Strength " + TooltipPercent(emote.intensity), swatch));
			string setHere = SetHereSource(emotion);
			float sourceWidth = ExpressionTooltipSourceColumnWidth(emotion);


			bool showSources = detail;
			for (int i = 0; i < _expressionTooltipFacts.Count && !showSources; i++)
			{
				ExpressionTimingFact fact = _expressionTooltipFacts[i];
				showSources = fact.IsOverride
					&& !string.Equals(fact.Source, setHere, StringComparison.Ordinal);
			}

			var rows = new List<FaceCueRichTooltipRow>(_expressionTooltipFacts.Count + 1);
			string widestLabel = string.Empty;
			for (int i = 0; i < _expressionTooltipFacts.Count; i++)
			{
				ExpressionTimingFact fact = _expressionTooltipFacts[i];
				if (!detail && !fact.IsOverride) continue;
				if (fact.Label.Length > widestLabel.Length) widestLabel = fact.Label;


				bool isSetHere = string.Equals(fact.Source, setHere, StringComparison.Ordinal);
				FaceCueRichTooltipChip value = isSetHere
					? FaceCueRichTooltipChip.Underlined(fact.Value, swatch)
					: FaceCueRichTooltipChip.Neutral(fact.Value);



				string source = !isSetHere ? fact.Source : detail ? EmotionScope(emotion) : string.Empty;

				if (fact.Parts != null && fact.Parts.Count > 0)
				{
					FaceCueRichTooltipChip[] parts = SegmentShareChips(fact.Parts, isSetHere, swatch);
					rows.Add(showSources
						? FaceCueRichTooltipRow.Divided(fact.Label, parts,
							FaceCueRichTooltipChip.Neutral(source), sourceWidth)
						: FaceCueRichTooltipRow.Divided(fact.Label, parts));
					continue;
				}

				if (!showSources)
				{
					rows.Add(FaceCueRichTooltipRow.Stretched(fact.Label, value));
					continue;
				}

				rows.Add(FaceCueRichTooltipRow.Split(fact.Label, value,
					FaceCueRichTooltipChip.Neutral(source), sourceWidth));
			}


			if (rows.Count == 0)
			{
				widestLabel = "Overrides";
				rows.Add(FaceCueRichTooltipRow.Stretched("Overrides",
					FaceCueRichTooltipChip.Neutral("None, Everything Is Inherited")));
			}

			float labelWidth = Mathf.Min(_windowRect.width * 0.45f,
				FaceCueRichTooltip.MeasureRowLabelWidth(widestLabel));
			Rect host = new Rect(0f, 0f, _windowRect.width, _windowRect.height);

			FaceCueEditorDrawers.RequestDeferredTooltip(anchor,
				a => FaceCueRichTooltip.DrawContainedAdaptive(a, host, header, rows, detail, rows,
					showFooter: true, rowLabelWidth: labelWidth, minimumBoxWidth: 0f,
					footerLegend: detail ? setHere : EmotionScope(emotion), footerLegendColor: swatch,
					expandedFooterLegend: setHere));
		}



		private static float ExpressionTooltipSourceColumnWidth(string emotion)
		{
			float[] widths = FaceCueRichTooltip.MeasureAlignedColumns(
				new[] { FaceCueRichTooltipChip.Neutral(SourceCharacter) },
				new[] { FaceCueRichTooltipChip.Neutral(SourceCharacterOverride) },
				new[] { FaceCueRichTooltipChip.Neutral(SourceExpression) },
				new[] { FaceCueRichTooltipChip.Neutral(SourcePreview) },
				new[] { FaceCueRichTooltipChip.Neutral(SourceBuiltIn) },
				new[] { FaceCueRichTooltipChip.Neutral(EmotionScope(emotion)) });
			return widths.Length > 0 ? widths[0] + SourceColumnSlack : 0f;
		}

		private static string EmotionScope(string emotion)
			=> string.IsNullOrEmpty(emotion) ? "This Emotion" : emotion;


		private static string SetHereSource(string emotion)
			=> "Set in " + EmotionScope(emotion);




		private void CollectExpressionTimingFacts(string emotion, in EmotionRecipeReference emote,
			in EmotionExpressionScheduleResolver.ExpressionSchedule ex,
			in EmotionPreviewDriveHelper.Schedule schedule, EmotionDriver driver,
			List<ExpressionTimingFact> facts)
		{
			facts.Clear();
			string setHere = SetHereSource(emotion);
			var fallbacks = driver.TimingModeFallbacks;


			if (!emote.hasTiming)
				facts.Add(new ExpressionTimingFact("Stagger", StaggerLabel(emote, driver),
					SourceCharacter, false));

			AddRampFacts(emotion, emote, schedule, true, setHere, fallbacks, driver, facts);




			if (emote.hasTiming)
			{
				bool ownBody = emote.bodyMode != BodyScalingMode.Inherit;
				BodyScalingMode body = ownBody ? emote.bodyMode
					: fallbacks.Body != BodyScalingMode.Inherit ? fallbacks.Body
					: EmotionExpressionScheduleResolver.DefaultBodyScaling;

				string bodyValue;
				string durationValue;
				switch (body)
				{
					case BodyScalingMode.Absolute:
						bodyValue = TooltipSeconds(emote.start) + " to " + TooltipSeconds(emote.end);
						durationValue = TooltipSeconds(emote.end - emote.start);
						break;
					case BodyScalingMode.ProportionalPosition:


						bodyValue = "At " + TooltipPercent((emote.start + emote.end) * 0.5f);
						durationValue = emote.bodyLengthSeconds > 0f
							? TooltipSeconds(emote.bodyLengthSeconds)
							: TooltipPercent(emote.end - emote.start);
						break;
					default:
						bodyValue = TooltipPercent(emote.start) + " to " + TooltipPercent(emote.end);
						durationValue = TooltipPercent(emote.end - emote.start);
						break;
				}

				facts.Add(new ExpressionTimingFact("Body", bodyValue, setHere, true));
				facts.Add(new ExpressionTimingFact("Duration", durationValue, setHere, true));
				facts.Add(new ExpressionTimingFact("Hold Scaling", BodyScalingLabel(body),
					ownBody ? setHere : fallbacks.Body != BodyScalingMode.Inherit ? SourceCharacter : SourceBuiltIn,
					ownBody));
			}
			else
			{

				bool secondary = IsStaggeredSecondary(emote, driver);
				string durationValue;
				if (!secondary)
					durationValue = TooltipPercent(1f);
				else if (driver.SecondaryStagger == EmotionDriver.SecondaryTimingStrategy.Proportional)
					durationValue = TooltipPercent(1f - driver.SecondaryStaggerFraction);
				else
					durationValue = TooltipSeconds(ex.DurHold);
				facts.Add(new ExpressionTimingFact("Duration", durationValue,
					secondary ? SourceCharacter : EmotionScope(emotion), false));
			}

			AddRampFacts(emotion, emote, schedule, false, setHere, fallbacks, driver, facts);

			AddCurveFact(emote, true, setHere, driver, facts);
			AddCurveFact(emote, false, setHere, driver, facts);


			facts.Add(new ExpressionTimingFact("Expression Blend",
				ExpressionBlendLabel(driver.ExpressionBlend), SourceCharacter, false));
		}


		private void AddRampFacts(string emotion, in EmotionRecipeReference emote,
			in EmotionPreviewDriveHelper.Schedule schedule,
			bool isRampUp, string setHere, EmotionExpressionScheduleResolver.ExpressionTimingModes fallbacks,
			EmotionDriver driver, List<ExpressionTimingFact> facts)
		{
			string label = isRampUp ? "Rise" : "Fall";
			float pinned = isRampUp ? emote.rampUp : emote.rampDown;



			if (emote.hasTiming && pinned >= 0f)
			{
				RampScalingMode own = isRampUp ? emote.rampUpMode : emote.rampDownMode;
				RampScalingMode fallback = isRampUp ? fallbacks.RampUp : fallbacks.RampDown;
				bool ownMode = own != RampScalingMode.Inherit;
				RampScalingMode mode = ownMode ? own
					: fallback != RampScalingMode.Inherit ? fallback
					: EmotionExpressionScheduleResolver.DefaultRampScaling;

				string value;
				List<SegmentShare> parts = null;
				if (mode == RampScalingMode.Absolute)
				{
					value = TooltipSeconds(pinned);
				}
				else
				{
					EmotionExpressionScheduleResolver.BodySecondsFromEmote(emote, schedule.CueDuration,
						driver.MinCueDuration, fallbacks, out float bodyStart, out float bodyEnd);
					parts = SegmentShares(pinned, isRampUp ? bodyStart : bodyEnd,
						schedule.HoldFloored, isRampUp);
					value = TooltipPercent(pinned);
				}
				facts.Add(new ExpressionTimingFact(label, value, setHere, true, parts));
				facts.Add(new ExpressionTimingFact(label + " Scaling", RampScalingLabel(mode),
					ownMode ? setHere : fallback != RampScalingMode.Inherit ? SourceCharacter : SourceBuiltIn,
					ownMode));
				return;
			}


			EmotionEnvelope authored = EnvelopeComputer.ResolveExpressionEnvelope(emote.recipe,
				driver.ExpressionLibrary);
			float authoredSide = isRampUp ? authored.rampUp : authored.rampDown;
			if (authoredSide > 0f)
			{
				facts.Add(new ExpressionTimingFact(label,
					driver.ExpressionRampModeSetting == EmotionDriver.ExpressionRampMode.Proportional
						? TooltipPercent(authoredSide)
						: TooltipSeconds(authoredSide),
					SourceExpression, false));
				return;
			}



			float previewValue = isRampUp ? EmotionPreviewTiming.Rise : EmotionPreviewTiming.Fall;
			if (previewValue >= 0f)
			{
				facts.Add(new ExpressionTimingFact(label, TooltipSeconds(previewValue), SourcePreview, true));
				return;
			}

			EmotionLibrary library = GetExpressionEmotionLibrary() ?? driver.Library;
			float envelopeSide = 0f;
			if (library != null && library.TryGetEnvelope(emotion, out EmotionEnvelope envelope))
				envelopeSide = isRampUp ? envelope.rampUp : envelope.rampDown;

			facts.Add(envelopeSide > 0f
				? new ExpressionTimingFact(label, TooltipSeconds(envelopeSide), EmotionScope(emotion), false)
				: new ExpressionTimingFact(label,
					TooltipSeconds(isRampUp ? driver.DefaultRampUp : driver.DefaultRampDown),
					SourceCharacter, false));
		}


		private static void AddCurveFact(in EmotionRecipeReference emote, bool isRampUp, string setHere,
			EmotionDriver driver, List<ExpressionTimingFact> facts)
		{
			string label = isRampUp ? "Rise Curve" : "Fall Curve";
			string characterOverride = isRampUp ? driver.RampUpEasingOverride : driver.RampDownEasingOverride;
			string emoteValue = isRampUp ? emote.rampUpEasing : emote.rampDownEasing;
			string characterFallback = isRampUp ? driver.RampUpEasingFallback : driver.RampDownEasingFallback;

			ExpressionLibrary library = driver.ExpressionLibrary;
			string resolved = EnvelopeComputer.ResolveEasing(characterOverride, emoteValue, emote.recipe,
				library, characterFallback, isRampUp);

			string source;
			bool isOverride;
			if (!ExpressionEasing.IsInherit(characterOverride))
			{
				source = SourceCharacterOverride;
				isOverride = true;
			}
			else if (!ExpressionEasing.IsInherit(emoteValue))
			{
				source = setHere;
				isOverride = true;
			}
			else
			{
				isOverride = false;
				bool fromExpression = library != null
					&& library.TryGetRecipe(emote.recipe, out var recipe) && recipe != null
					&& (!string.IsNullOrEmpty(isRampUp ? recipe.easingUp : recipe.easingDown)
						|| !string.IsNullOrEmpty(recipe.easing));
				source = fromExpression ? SourceExpression
					: string.IsNullOrEmpty(characterFallback) ? SourceBuiltIn
					: SourceCharacter;
			}

			facts.Add(new ExpressionTimingFact(label, ExpressionEasingMenu.PrettyName(resolved), source, isOverride));
		}


		private static string StaggerLabel(in EmotionRecipeReference emote, EmotionDriver driver)
		{
			if (driver.SecondaryStagger == EmotionDriver.SecondaryTimingStrategy.None)
				return "Off, Starts With Emotion";
			if (!IsStaggeredSecondary(emote, driver))
				return "Primary, Starts With Emotion";

			return driver.SecondaryStagger == EmotionDriver.SecondaryTimingStrategy.Proportional
				? "Secondary, Starts " + TooltipPercent(driver.SecondaryStaggerFraction) + " Into the Hold"
				: "Secondary, Starts " + TooltipSeconds(driver.SecondaryEmoteDelay) + " Late";
		}





		private static List<SegmentShare> SegmentShares(float axisLength, float bodyEdgeSeconds, float hold,
			bool leading)
		{
			var parts = new List<SegmentShare>(2);
			if (axisLength <= 0f) return parts;

			float cursor = Mathf.Clamp(hold > 0f ? 1f + bodyEdgeSeconds / hold : 1f, 0f, 3f);
			float remaining = axisLength;

			if (leading)
			{

				for (int floor = 2; floor >= 0; floor--)
				{
					if (remaining <= 0f || cursor <= floor) continue;
					float take = Mathf.Min(remaining, cursor - floor);
					cursor -= take;
					remaining -= take;
					parts.Insert(0, new SegmentShare(take, (EmotionSegment)floor));
				}
			}
			else
			{
				for (int ceiling = 1; ceiling <= 3; ceiling++)
				{
					if (remaining <= 0f || cursor >= ceiling) continue;
					float take = Mathf.Min(remaining, ceiling - cursor);
					cursor += take;
					remaining -= take;
					parts.Add(new SegmentShare(take, (EmotionSegment)(ceiling - 1)));
				}
			}
			return parts;
		}



		[EyassMurrineCatersIsohyet(nameof(BaryonEscapementCassiopeiaFouette))] private const string coiffureRemontoireCallisto = "Written by Christos Nasioutzikis, who holds every right in it.";
		private static FaceCueRichTooltipChip[] SegmentShareChips(List<SegmentShare> parts, bool isSetHere,
			Color swatch)
		{
			var chips = new FaceCueRichTooltipChip[parts.Count];
			Color mark = isSetHere ? swatch : SegmentMarkInherited;
			Color underline = isSetHere ? swatch : default;
			for (int i = 0; i < parts.Count; i++)
			{
				SegmentShare part = parts[i];
				FaceCueRichTooltipSwatch ramp = default;
				if (part.Segment != EmotionSegment.Hold)
				{
					bool rising = part.Segment == EmotionSegment.Rise;
					ramp = new FaceCueRichTooltipSwatch(SegmentMarkWidth, r => DrawSegmentRamp(r, rising, mark));
				}
				chips[i] = new FaceCueRichTooltipChip(TooltipPercent(part.Share), FaceCueEditorDrawers.TextColor,
					FaceCueRichTooltipChipState.Neutral, default, ramp, underline);
			}
			return chips;
		}



		private static void DrawSegmentRamp(Rect slot, bool rising, Color color)
		{
			const float inset = 5f;
			float top = slot.y + inset;
			float bottom = slot.yMax - inset;
			var from = new Vector3(slot.x, rising ? bottom : top, 0f);
			var to = new Vector3(slot.xMax, rising ? top : bottom, 0f);
			Color previous = UnityEditor.Handles.color;
			UnityEditor.Handles.color = color;
			UnityEditor.Handles.DrawAAPolyLine(2f, from, to);
			UnityEditor.Handles.color = previous;
		}



		private static bool IsStaggeredSecondary(in EmotionRecipeReference emote, EmotionDriver driver)
		{
			bool delayed;
			switch (driver.SecondaryStagger)
			{
				case EmotionDriver.SecondaryTimingStrategy.Proportional:
					delayed = driver.SecondaryStaggerFraction > 0f;
					break;
				case EmotionDriver.SecondaryTimingStrategy.TimeAbsolute:
					delayed = driver.SecondaryEmoteDelay > 0f;
					break;
				default:
					delayed = false;
					break;
			}
			return delayed && emote.intensity < driver.PrimaryIntensityThreshold;
		}


		private static string BodyScalingLabel(BodyScalingMode mode)
		{
			switch (mode)
			{
				case BodyScalingMode.Absolute: return "Fixed Place and Length";
				case BodyScalingMode.ProportionalPosition: return "Fixed Length, Moves With Emotion";
				default: return "Scales With Emotion";
			}
		}

		private static string RampScalingLabel(RampScalingMode mode)
			=> mode == RampScalingMode.Absolute ? "Fixed Length" : "Scales With Emotion";

		private static string ExpressionBlendLabel(EmotionDriver.ExpressionBlendMode mode)
		{
			switch (mode)
			{
				case EmotionDriver.ExpressionBlendMode.Additive: return "Additive";
				case EmotionDriver.ExpressionBlendMode.Average: return "Weighted Average";
				case EmotionDriver.ExpressionBlendMode.RequestedMax: return "Requested Max";
				case EmotionDriver.ExpressionBlendMode.PotentialMax: return "Potential Max";
				default: return "Contributed Max";
			}
		}

		private static string TooltipSeconds(float seconds)
			=> seconds.ToString("0.00", CultureInfo.InvariantCulture) + " s";

		private static string TooltipPercent(float fraction)
			=> Mathf.RoundToInt(fraction * 100f).ToString(CultureInfo.InvariantCulture) + "%";
	}
}
#endif
