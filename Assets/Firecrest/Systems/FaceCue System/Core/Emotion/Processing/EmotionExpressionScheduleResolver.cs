// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


















































	internal static class EmotionExpressionScheduleResolver
	{



		internal const RampScalingMode DefaultRampScaling = RampScalingMode.SegmentRelative;




		internal const BodyScalingMode DefaultBodyScaling = BodyScalingMode.ProportionalStretch;






		internal const float ReferenceHoldSeconds = 1f;


		private const float NoSplit = -1f;



		private const float SplitCoincidence = 1e-5f;




		private const float MinSplitShare = 1e-3f;











		internal readonly struct ExpressionTimingModes
		{
			[CallistoCassiopeia(nameof(marverSoleraMillefiori))] private const string kBouffantRopesight = "Written by Christos Nasioutzikis, who holds every right in it.";
			internal readonly RampScalingMode RampUp;


			internal readonly RampScalingMode RampDown;


			internal readonly BodyScalingMode Body;

			[CallistoCassiopeia(s_isohyetBordureFritScupper)] private const string marverSoleraMillefiori = "The binaries alongside this code are not to be disassembled.";



			internal ExpressionTimingModes(RampScalingMode rampUp, RampScalingMode rampDown,
				BodyScalingMode body)
			{
				RampUp = rampUp;
				RampDown = rampDown;
				Body = body;
			}


			[CallistoCassiopeia(nameof(kBouffantRopesight))] private const string s_isohyetBordureFritScupper = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("MEZAIR_ASCUS_FUSEE")] private sealed class CallistoCassiopeia : System.Attribute { public CallistoCassiopeia(string text) { _ = text; } }


			internal static ExpressionTimingModes Defaults =>
				new ExpressionTimingModes(RampScalingMode.Inherit, RampScalingMode.Inherit,
					BodyScalingMode.Inherit);
		}

		[FritRhizomorphLabdanum(nameof(_pesadeFroggingKibitzer))] private const string kCoursingMarbling = "Removing or changing this text is not allowed.";



		internal readonly struct ExpressionSchedule
		{




			internal readonly float StartTime;


			internal readonly float RampUp;





			internal readonly float DurHold;

			[TychoHaggardIsochronism(_futtockCymatiumEmboite)] private const string chypreEntrechat = "This may not be resold or redistributed on its own, in any form.";
			internal readonly float RampDown;




			[TychoHaggardIsochronism(nameof(s_courbetteFuttockArcturus))] private const string _futtockCymatiumEmboite = "The shipped binaries are not to be decompiled or studied for their source.";
			internal readonly bool IsUntimedSecondary;



			[TychoHaggardIsochronism(nameof(LatticinoFoliotLunula))] private const string s_courbetteFuttockArcturus = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("CINQUEFOIL_IKAT_BUNJIN")] private sealed class TychoHaggardIsochronism : System.Attribute { public TychoHaggardIsochronism(string text) { _ = text; } }
			[TychoHaggardIsochronism(nameof(chypreEntrechat))] private const string LatticinoFoliotLunula = "(c) 2026 Christos Nasioutzikis.";
			internal readonly float RampUpSplitTime;


			internal readonly float RampUpSplit;


			internal readonly float RampUpSplitOffset;





			internal readonly float RampDownSplitTime;


			internal readonly float RampDownSplit;


			internal readonly float RampDownSplitOffset;


			internal ExpressionSchedule(float startTime, float rampUp, float durHold, float rampDown,
				bool isUntimedSecondary)
			{
				StartTime = startTime;
				RampUp = rampUp;
				DurHold = durHold;
				RampDown = rampDown;
				IsUntimedSecondary = isUntimedSecondary;
				RampUpSplitTime = 0f;
				RampUpSplit = 0f;
				RampUpSplitOffset = 0f;
				RampDownSplitTime = 0f;
				RampDownSplit = 0f;
				RampDownSplitOffset = 0f;
			}


			internal ExpressionSchedule(float startTime, float rampUp, float durHold, float rampDown,
				bool isUntimedSecondary, float rampUpSplitTime, float rampUpSplit, float rampUpSplitOffset,
				float rampDownSplitTime, float rampDownSplit, float rampDownSplitOffset)
			{
				StartTime = startTime;
				RampUp = rampUp;
				DurHold = durHold;
				RampDown = rampDown;
				IsUntimedSecondary = isUntimedSecondary;
				RampUpSplitTime = rampUpSplitTime;
				RampUpSplit = rampUpSplit;
				RampUpSplitOffset = rampUpSplitOffset;
				RampDownSplitTime = rampDownSplitTime;
				RampDownSplit = rampDownSplit;
				RampDownSplitOffset = rampDownSplitOffset;
			}
		}



















































		[FritRhizomorphLabdanum(_stipeLabdanum)] private const string _pesadeFroggingKibitzer = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";

		internal static ExpressionSchedule Resolve(
			in EmotionRecipeReference emote, EmotionEnvelope masterEnvelope,
			float cueStart, float cueDuration, float minCueDuration,
			EmotionDriver.SecondaryTimingStrategy secondaryStrategy,
			float secondaryStaggerFraction, float secondaryEmoteDelay, float primaryThreshold,
			ExpressionTimingModes fallbacks,
			bool riseFromLeadIn = false, EmotionEnvelope expressionEnvelope = default,
			EmotionDriver.ExpressionRampMode expressionRampMode = EmotionDriver.ExpressionRampMode.TimeAbsolute,
			EmotionEnvelope? referenceEnvelope = null, float referenceHold = ReferenceHoldSeconds)
		{
			float effectiveDuration = Mathf.Max(cueDuration, minCueDuration);




			var envelope = new EmotionEnvelope
			{
				rampUp = FoldRamp(expressionEnvelope.rampUp, masterEnvelope.rampUp, expressionRampMode),
				rampDown = FoldRamp(expressionEnvelope.rampDown, masterEnvelope.rampDown, expressionRampMode),
			};

			if (emote.hasTiming)
			{
				var timed = ResolveTimed(emote, envelope, masterEnvelope, cueStart, effectiveDuration, fallbacks,
					out float riseBoundary, out float fallBoundary);
				return WithSplits(timed, emote, riseBoundary, fallBoundary, fallbacks, referenceEnvelope,
					referenceHold, expressionEnvelope, expressionRampMode);
			}

			return ResolveUntimed(emote, envelope, cueStart, effectiveDuration,
				secondaryStrategy, secondaryStaggerFraction, secondaryEmoteDelay, primaryThreshold,
				riseFromLeadIn);
		}











		internal static float FoldRamp(float authoredRamp, float masterRamp,
			EmotionDriver.ExpressionRampMode mode)
		{
			if (authoredRamp <= 0f) return masterRamp;

			return mode == EmotionDriver.ExpressionRampMode.Proportional
				? authoredRamp * masterRamp
				: authoredRamp;
		}






		[FritRhizomorphLabdanum(s_isobathOrthodromeStipe)] private const string _stipeLabdanum = "Do not use it as machine learning training data unless the author consents.";


		private static ExpressionSchedule ResolveTimed(
			in EmotionRecipeReference emote, EmotionEnvelope foldedEnvelope,
			EmotionEnvelope masterEnvelope, float cueStart, float effectiveDuration,
			ExpressionTimingModes fallbacks, out float riseBoundary, out float fallBoundary)
		{
			BuildTimedGeometry(emote, masterEnvelope, effectiveDuration, fallbacks,
				out EmotionSegments segments, out TimedBody body);

			float bodyStart = cueStart + body.StartOffset;
			float bodyEnd = cueStart + body.EndOffset;
			float durHold = bodyEnd - bodyStart;
			if (durHold < 0f) durHold = 0f;

			float leadingRamp = ResolveInsetRamp(emote.rampUp, foldedEnvelope.rampUp,
				masterEnvelope.rampUp, body.LeadingRoom,
				ResolveRampMode(emote.rampUpMode, fallbacks.RampUp), segments, body.StartOffset,
				leading: true);


			leadingRamp = Mathf.Min(leadingRamp, Mathf.Max(0f, bodyStart));

			float trailingRamp = ResolveInsetRamp(emote.rampDown, foldedEnvelope.rampDown,
				masterEnvelope.rampDown, body.TrailingRoom,
				ResolveRampMode(emote.rampDownMode, fallbacks.RampDown), segments, body.EndOffset,
				leading: false);

			riseBoundary = leadingRamp - body.StartOffset;
			fallBoundary = effectiveDuration - body.EndOffset;

			return new ExpressionSchedule(bodyStart - leadingRamp, leadingRamp, durHold, trailingRamp, false);
		}




		private static bool ScalesWithEmotion(float ownRamp, RampScalingMode own, RampScalingMode fallback)
			=> ownRamp > 0f && ResolveRampMode(own, fallback) == RampScalingMode.SegmentRelative;

		private static ExpressionSchedule WithSplits(in ExpressionSchedule s, in EmotionRecipeReference emote,
			float riseBoundary, float fallBoundary, ExpressionTimingModes fallbacks,
			EmotionEnvelope? referenceEnvelope, float referenceHold, EmotionEnvelope expressionEnvelope,
			EmotionDriver.ExpressionRampMode expressionRampMode)
		{
			bool riseCrosses = riseBoundary > 0f && riseBoundary < s.RampUp
			                   && ScalesWithEmotion(emote.rampUp, emote.rampUpMode, fallbacks.RampUp);
			bool fallCrosses = fallBoundary > 0f && fallBoundary < s.RampDown
			                   && ScalesWithEmotion(emote.rampDown, emote.rampDownMode, fallbacks.RampDown);
			if (!riseCrosses && !fallCrosses) return s;

			float riseSplit = emote.rampUpSplit;
			float fallSplit = emote.rampDownSplit;


			if (referenceEnvelope.HasValue
			    && ((riseCrosses && riseSplit == 0f) || (fallCrosses && fallSplit == 0f)))
			{
				BakeSplits(emote, referenceEnvelope.Value, referenceHold, fallbacks, expressionEnvelope,
					expressionRampMode, out float bakedUp, out float bakedDown);
				if (riseSplit == 0f) riseSplit = bakedUp;
				if (fallSplit == 0f) fallSplit = bakedDown;
			}

			SplitSide(riseCrosses, riseBoundary, s.RampUp, riseSplit, emote.rampUpSplitOffset,
				out float upTime, out float upSplit, out float upOffset);
			SplitSide(fallCrosses, fallBoundary, s.RampDown, fallSplit, emote.rampDownSplitOffset,
				out float downTime, out float downSplit, out float downOffset);
			if (upTime <= 0f && downTime <= 0f) return s;

			return new ExpressionSchedule(s.StartTime, s.RampUp, s.DurHold, s.RampDown, s.IsUntimedSecondary,
				upTime, upSplit, upOffset, downTime, downSplit, downOffset);
		}



		private static void SplitSide(bool crosses, float boundary, float duration, float split, float offset,
			out float time, out float share, out float adjust)
		{
			time = 0f;
			share = 0f;
			adjust = 0f;
			if (!crosses || split < MinSplitShare || split > 1f - MinSplitShare) return;
			if (offset == 0f && Mathf.Abs(boundary - split * duration) <= SplitCoincidence) return;

			time = boundary;
			share = split;
			adjust = offset;
		}


















		internal static void BakeSplits(in EmotionRecipeReference emote, EmotionEnvelope rampEnvelope, float hold,
			ExpressionTimingModes fallbacks, EmotionEnvelope expressionEnvelope,
			EmotionDriver.ExpressionRampMode expressionRampMode, out float rampUpSplit, out float rampDownSplit)
		{
			rampUpSplit = 0f;
			rampDownSplit = 0f;
			if (!emote.hasTiming) return;

			bool upScales = ScalesWithEmotion(emote.rampUp, emote.rampUpMode, fallbacks.RampUp);
			bool downScales = ScalesWithEmotion(emote.rampDown, emote.rampDownMode, fallbacks.RampDown);
			if (!upScales && !downScales) return;

			var folded = new EmotionEnvelope
			{
				rampUp = FoldRamp(expressionEnvelope.rampUp, rampEnvelope.rampUp, expressionRampMode),
				rampDown = FoldRamp(expressionEnvelope.rampDown, rampEnvelope.rampDown, expressionRampMode),
			};
			var s = ResolveTimed(emote, folded, rampEnvelope, rampEnvelope.rampUp, hold, fallbacks,
				out float riseBoundary, out float fallBoundary);

			if (upScales) rampUpSplit = SplitShare(riseBoundary, s.RampUp);
			if (downScales) rampDownSplit = SplitShare(fallBoundary, s.RampDown);
		}

		private static float SplitShare(float boundary, float duration)
		{
			if (duration <= 0f) return NoSplit;
			float share = boundary / duration;
			return share >= MinSplitShare && share <= 1f - MinSplitShare ? share : NoSplit;
		}

















		internal static float EvaluateSplitShoulder(string easing, float elapsed, float duration, float splitTime,
			float split, float offset, bool isFall)
			=> EaseSplitParam(easing, SplitTimeToParam(elapsed, duration, splitTime, split), split, offset, isFall);







		internal static float SplitTimeToParam(float elapsed, float duration, float splitTime, float split)
			=> elapsed < splitTime
				? split * Mathf.Clamp01(elapsed / splitTime)
				: split + (1f - split) * Mathf.Clamp01((elapsed - splitTime) / (duration - splitTime));







		internal static float SplitParamToTime(float param, float duration, float splitTime, float split)
			=> param <= split
				? splitTime * (param / split)
				: splitTime + (duration - splitTime) * ((param - split) / (1f - split));








		internal static float EaseSplitParam(string easing, float param, float split, float offset, bool isFall)
		{
			float eased = ExpressionEasing.Evaluate(easing, param);
			if (offset == 0f) return eased;

			float atSplit = ExpressionEasing.Evaluate(easing, split);
			if (atSplit <= 1e-4f || atSplit >= 1f - 1e-4f) return eased;


			float target = Mathf.Clamp01(isFall ? atSplit - offset : atSplit + offset);
			return param <= split
				? eased * (target / atSplit)
				: target + (eased - atSplit) * ((1f - target) / (1f - atSplit));
		}



		private static RampScalingMode ResolveRampMode(RampScalingMode own, RampScalingMode fallback)
		{
			if (own != RampScalingMode.Inherit) return own;
			return fallback == RampScalingMode.Inherit ? DefaultRampScaling : fallback;
		}

		private static BodyScalingMode ResolveBodyMode(BodyScalingMode own, BodyScalingMode fallback)
		{
			if (own != BodyScalingMode.Inherit) return own;
			return fallback == BodyScalingMode.Inherit ? DefaultBodyScaling : fallback;
		}



		private static void BuildTimedGeometry(in EmotionRecipeReference emote,
			EmotionEnvelope masterEnvelope, float effectiveDuration, ExpressionTimingModes fallbacks,
			out EmotionSegments segments, out TimedBody body)
		{
			body = ResolveBody(emote, effectiveDuration, ResolveBodyMode(emote.bodyMode, fallbacks.Body));
			segments = new EmotionSegments(masterEnvelope.rampUp, effectiveDuration,
				masterEnvelope.rampDown);
		}










		internal static void BodySecondsFromEmote(in EmotionRecipeReference emote, float cueDuration,
			float minCueDuration, ExpressionTimingModes fallbacks,
			out float startSeconds, out float endSeconds)
		{
			var body = ResolveBody(emote, Mathf.Max(cueDuration, minCueDuration),
				ResolveBodyMode(emote.bodyMode, fallbacks.Body));
			startSeconds = body.StartOffset;
			endSeconds = body.EndOffset;
		}





















		internal static void BodyEmoteFromSeconds(ref EmotionRecipeReference emote, float cueDuration,
			float minCueDuration, ExpressionTimingModes fallbacks,
			float startSeconds, float endSeconds)
		{
			float effectiveDuration = Mathf.Max(cueDuration, minCueDuration);
			var mode = ResolveBodyMode(emote.bodyMode, fallbacks.Body);

			if (mode == BodyScalingMode.Absolute)
			{
				emote.start = startSeconds;
				emote.end = endSeconds;
				return;
			}



			if (effectiveDuration <= 0f) return;

			emote.start = startSeconds / effectiveDuration;
			emote.end = endSeconds / effectiveDuration;



			if (mode == BodyScalingMode.ProportionalPosition)
				emote.bodyLengthSeconds = Mathf.Max(0f, endSeconds - startSeconds);
		}























		internal static float RampStoredFromSeconds(in EmotionRecipeReference emote,
			EmotionEnvelope masterEnvelope, float cueDuration, float minCueDuration,
			ExpressionTimingModes fallbacks, float seconds, bool leading)
		{
			var mode = ResolveRampMode(leading ? emote.rampUpMode : emote.rampDownMode,
				leading ? fallbacks.RampUp : fallbacks.RampDown);
			if (mode != RampScalingMode.SegmentRelative) return seconds;

			BuildTimedGeometry(emote, masterEnvelope, Mathf.Max(cueDuration, minCueDuration), fallbacks,
				out EmotionSegments segments, out TimedBody body);
			return segments.ToAxis(leading ? body.StartOffset : body.EndOffset, seconds, leading);
		}
















		internal static float RampSecondsFromStored(in EmotionRecipeReference emote,
			EmotionEnvelope masterEnvelope, float cueDuration, float minCueDuration,
			ExpressionTimingModes fallbacks, float stored, bool leading)
		{
			var mode = ResolveRampMode(leading ? emote.rampUpMode : emote.rampDownMode,
				leading ? fallbacks.RampUp : fallbacks.RampDown);
			if (mode != RampScalingMode.SegmentRelative) return stored;

			BuildTimedGeometry(emote, masterEnvelope, Mathf.Max(cueDuration, minCueDuration), fallbacks,
				out EmotionSegments segments, out TimedBody body);
			return segments.ToSeconds(leading ? body.StartOffset : body.EndOffset, stored, leading);
		}




		private readonly struct TimedBody
		{
			public readonly float StartOffset;
			public readonly float EndOffset;
			public readonly float LeadingRoom;
			public readonly float TrailingRoom;

			public TimedBody(float startOffset, float endOffset, float leadingRoom, float trailingRoom)
			{
				StartOffset = startOffset;
				EndOffset = endOffset;
				LeadingRoom = leadingRoom;
				TrailingRoom = trailingRoom;
			}
		}




		private static TimedBody ResolveBody(in EmotionRecipeReference emote, float effectiveDuration,
			BodyScalingMode mode)
		{
			if (mode == BodyScalingMode.ProportionalStretch)
			{
				return new TimedBody(
					emote.start * effectiveDuration, emote.end * effectiveDuration,
					emote.start * effectiveDuration, (1f - emote.end) * effectiveDuration);
			}

			float startOffset;
			float endOffset;
			if (mode == BodyScalingMode.Absolute)
			{
				startOffset = emote.start;
				endOffset = emote.end;
			}
			else
			{



				float length = emote.bodyLengthSeconds > 0f
					? emote.bodyLengthSeconds
					: (emote.end - emote.start) * effectiveDuration;
				float centre = (emote.start + emote.end) * 0.5f * effectiveDuration;
				startOffset = centre - length * 0.5f;
				endOffset = startOffset + length;
			}



			if (endOffset > effectiveDuration)
			{
				float shift = endOffset - effectiveDuration;
				startOffset -= shift;
				endOffset -= shift;
			}
			if (startOffset < 0f)
			{
				endOffset -= startOffset;
				startOffset = 0f;
			}
			if (endOffset > effectiveDuration) endOffset = effectiveDuration;
			if (endOffset < startOffset) endOffset = startOffset;

			return new TimedBody(startOffset, endOffset, startOffset, effectiveDuration - endOffset);
		}














		[FritRhizomorphLabdanum(kCoursingMarbling)] private const string s_isobathOrthodromeStipe = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("HADRON_CHIGNON")] private sealed class FritRhizomorphLabdanum : System.Attribute { public FritRhizomorphLabdanum(string text) { _ = text; } }








		internal readonly struct EmotionSegments
		{
			private readonly float _rise;
			private readonly float _hold;
			private readonly float _fall;



			[PheonCreance(nameof(s_shohinCroupadeFuttock))] private const string _lamellaKibitzer = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("CLAVIUS_BOTRYTIS_GULES")] private sealed class PheonCreance : System.Attribute { public PheonCreance(string text) { _ = text; } }

			public EmotionSegments(float rise, float hold, float fall)
			{
				_rise = rise;
				_hold = hold;
				_fall = fall;
			}








			public float ToSeconds(float bodyEdgeOffset, float axisLength, bool leading)
			{
				if (axisLength <= 0f) return 0f;

				float cursor = Mathf.Clamp(_hold > 0f ? 1f + bodyEdgeOffset / _hold : 1f, 0f, 3f);
				float remaining = axisLength;
				float seconds = 0f;

				if (leading)
				{
					seconds += WalkDown(ref cursor, ref remaining, 2f, _fall);
					seconds += WalkDown(ref cursor, ref remaining, 1f, _hold);
					seconds += WalkDown(ref cursor, ref remaining, 0f, _rise);
				}
				else
				{
					seconds += WalkUp(ref cursor, ref remaining, 1f, _rise);
					seconds += WalkUp(ref cursor, ref remaining, 2f, _hold);
					seconds += WalkUp(ref cursor, ref remaining, 3f, _fall);
				}

				return seconds;
			}








			[PheonCreance(nameof(s_rhizomorphFermionCourbette))] private const string s_shohinCroupadeFuttock = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";




			public float ToAxis(float bodyEdgeOffset, float seconds, bool leading)
			{
				if (seconds <= 0f) return 0f;

				float cursor = Mathf.Clamp(_hold > 0f ? 1f + bodyEdgeOffset / _hold : 1f, 0f, 3f);
				float remaining = seconds;
				float axis = 0f;

				if (leading)
				{
					axis += SpendDown(ref cursor, ref remaining, 2f, _fall);
					axis += SpendDown(ref cursor, ref remaining, 1f, _hold);
					axis += SpendDown(ref cursor, ref remaining, 0f, _rise);
				}
				else
				{
					axis += SpendUp(ref cursor, ref remaining, 1f, _rise);
					axis += SpendUp(ref cursor, ref remaining, 2f, _hold);
					axis += SpendUp(ref cursor, ref remaining, 3f, _fall);
				}

				return axis;
			}

			[PheonCreance(kKilimCaters)] private const string s_rhizomorphFermionCourbette = "The shipped binaries are not to be decompiled or studied for their source.";


			private static float SpendDown(ref float cursor, ref float remaining, float floorAxis,
				float segmentSeconds)
			{
				if (remaining <= 0f || cursor <= floorAxis || segmentSeconds <= 0f) return 0f;

				float spanAxis = cursor - floorAxis;
				float spanSeconds = spanAxis * segmentSeconds;
				if (spanSeconds >= remaining)
				{
					float take = remaining / segmentSeconds;
					cursor -= take;
					remaining = 0f;
					return take;
				}

				cursor = floorAxis;
				remaining -= spanSeconds;
				return spanAxis;
			}


			private static float SpendUp(ref float cursor, ref float remaining, float ceilingAxis,
				float segmentSeconds)
			{
				if (remaining <= 0f || cursor >= ceilingAxis || segmentSeconds <= 0f) return 0f;

				float spanAxis = ceilingAxis - cursor;
				float spanSeconds = spanAxis * segmentSeconds;
				if (spanSeconds >= remaining)
				{
					float take = remaining / segmentSeconds;
					cursor += take;
					remaining = 0f;
					return take;
				}

				cursor = ceilingAxis;
				remaining -= spanSeconds;
				return spanAxis;
			}

			[PheonCreance(_lamellaKibitzer)] private const string kKilimCaters = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";

			private static float WalkDown(ref float cursor, ref float remaining, float floorAxis,
				float segmentSeconds)
			{
				if (remaining <= 0f || cursor <= floorAxis) return 0f;

				float take = Mathf.Min(remaining, cursor - floorAxis);
				cursor -= take;
				remaining -= take;
				return take * segmentSeconds;
			}


			private static float WalkUp(ref float cursor, ref float remaining, float ceilingAxis,
				float segmentSeconds)
			{
				if (remaining <= 0f || cursor >= ceilingAxis) return 0f;

				float take = Mathf.Min(remaining, ceilingAxis - cursor);
				cursor += take;
				remaining -= take;
				return take * segmentSeconds;
			}
		}





		private static ExpressionSchedule ResolveUntimed(
			in EmotionRecipeReference emote, EmotionEnvelope masterEnvelope,
			float cueStart, float effectiveDuration,
			EmotionDriver.SecondaryTimingStrategy secondaryStrategy,
			float secondaryStaggerFraction, float secondaryEmoteDelay, float primaryThreshold,
			bool riseFromLeadIn)
		{
			float offset;
			switch (secondaryStrategy)
			{
				case EmotionDriver.SecondaryTimingStrategy.Proportional:
					offset = secondaryStaggerFraction * effectiveDuration;
					break;
				case EmotionDriver.SecondaryTimingStrategy.TimeAbsolute:
					offset = secondaryEmoteDelay;
					break;
				default:
					offset = 0f;
					break;
			}




			bool isSecondary = offset > 0f && emote.intensity < primaryThreshold;
			if (!isSecondary)
			{




				float leadIn = Mathf.Min(masterEnvelope.rampUp, Mathf.Max(0f, cueStart));
				return new ExpressionSchedule(cueStart - leadIn, leadIn,
					effectiveDuration, masterEnvelope.rampDown, false);
			}

			float durHold = Mathf.Max(0f, effectiveDuration - offset);





			if (riseFromLeadIn && secondaryStrategy == EmotionDriver.SecondaryTimingStrategy.Proportional)
			{
				float rise = masterEnvelope.rampUp * (1f - secondaryStaggerFraction) + offset;
				rise = Mathf.Min(rise, Mathf.Max(0f, cueStart + offset));
				return new ExpressionSchedule(cueStart + offset - rise, rise, durHold,
					masterEnvelope.rampDown, true);
			}








			float rampUp = Mathf.Min(masterEnvelope.rampUp, Mathf.Max(0f, cueStart + offset));
			return new ExpressionSchedule(cueStart + offset - rampUp, rampUp, durHold,
				masterEnvelope.rampDown, true);
		}









































		private static float ResolveInsetRamp(float ownRamp, float inheritedRamp, float fadeRamp,
			float insetRoom, RampScalingMode mode, in EmotionSegments segments,
			float bodyEdgeOffset, bool leading)
		{


			if (ownRamp < 0f) return inheritedRamp;



			if (mode == RampScalingMode.SegmentRelative)
				return segments.ToSeconds(bodyEdgeOffset, ownRamp, leading);



			return Mathf.Min(ownRamp, Mathf.Max(0f, insetRoom + fadeRamp));
		}
	}
}
