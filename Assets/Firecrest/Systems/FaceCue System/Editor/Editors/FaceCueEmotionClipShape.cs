// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR && FACECUE_TIMELINE
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




	internal static class FaceCueEmotionClipShape
	{



		internal readonly struct Part
		{

			internal readonly string Recipe;






			internal readonly float Peak;


			internal readonly float StartTime;


			internal readonly float RampUp;


			internal readonly float DurHold;


			internal readonly float RampDown;


			internal readonly string EasingUpName;


			internal readonly string EasingDownName;

			private readonly EasingCurve _easingUp;
			private readonly EasingCurve _easingDown;



			private readonly float _upSplitTime, _upSplit, _upSplitOffset;
			private readonly float _downSplitTime, _downSplit, _downSplitOffset;

			internal Part(string recipe, float peak,
				in EmotionExpressionScheduleResolver.ExpressionSchedule schedule,
				string easingUpName, string easingDownName)
			{
				Recipe = recipe;
				Peak = peak;
				StartTime = schedule.StartTime;
				RampUp = schedule.RampUp;
				DurHold = schedule.DurHold;
				RampDown = schedule.RampDown;
				EasingUpName = easingUpName;
				EasingDownName = easingDownName;
				_upSplitTime = schedule.RampUpSplitTime;
				_upSplit = schedule.RampUpSplit;
				_upSplitOffset = schedule.RampUpSplitOffset;
				_downSplitTime = schedule.RampDownSplitTime;
				_downSplit = schedule.RampDownSplit;
				_downSplitOffset = schedule.RampDownSplitOffset;

				_easingUp = ExpressionEasing.TryResolve(easingUpName, out EasingCurve up)
					? up : EasingCurve.Linear;
				_easingDown = ExpressionEasing.TryResolve(easingDownName, out EasingCurve down)
					? down : EasingCurve.Linear;
			}


			internal float EndTime => StartTime + RampUp + DurHold + RampDown;














			internal float Evaluate(float clipTime)
			{
				if (clipTime < StartTime || clipTime > EndTime) return 0f;

				float plateauStart = StartTime + RampUp;
				if (clipTime < plateauStart)
				{
					float up = _upSplitTime > 0f
						? EmotionExpressionScheduleResolver.EvaluateSplitShoulder(EasingUpName, clipTime - StartTime,
							RampUp, _upSplitTime, _upSplit, _upSplitOffset, false)
						: ExpressionEasing.Evaluate(_easingUp, (clipTime - StartTime) / RampUp);
					return Mathf.LerpUnclamped(0f, Peak, up);
				}

				float plateauEnd = plateauStart + DurHold;
				if (clipTime <= plateauEnd) return Peak;

				float down = _downSplitTime > 0f
					? EmotionExpressionScheduleResolver.EvaluateSplitShoulder(EasingDownName, clipTime - plateauEnd,
						RampDown, _downSplitTime, _downSplit, _downSplitOffset, true)
					: ExpressionEasing.Evaluate(_easingDown, (clipTime - plateauEnd) / RampDown);
				return Mathf.LerpUnclamped(Peak, 0f, down);
			}
		}





		internal readonly struct Shape
		{

			internal readonly Part[] Parts;


			internal readonly string Emotion;






			internal readonly bool IsStandIn;

			internal Shape(Part[] parts, string emotion, bool isStandIn)
			{
				Parts = parts ?? System.Array.Empty<Part>();
				Emotion = emotion;
				IsStandIn = isStandIn;
			}


			internal bool IsEmpty => Parts.Length == 0;












			internal float Outline(float clipTime)
			{
				float top = 0f;
				for (int i = 0; i < Parts.Length; i++)
				{
					float v = Parts[i].Evaluate(clipTime);
					if (v > top) top = v;
				}
				return top;
			}
		}


























		internal static Shape Resolve(FaceCueEmotionClip asset, double duration, EmotionDriver driver,
			float rise, float fall, EmotionLibrary library = null)
		{
			string named = asset.ResolveEmotionName();
			if (string.IsNullOrEmpty(named)) return default;

			library ??= ResolveLibrary(driver);
			var span = FaceCueEmotionSpanCue.Build(named, asset.Intensity, duration, library, rise, fall);

			Part[] parts = ResolveParts(span.Cue, library, driver,
				span.ExemptFromMinCueDuration, span.IgnoreSecondaryStagger);
			return new Shape(parts, span.Cue.Emotion, driver == null);
		}





















		internal static Part[] ResolveParts(in ParsedEmotionCue cue, EmotionLibrary library,
			EmotionDriver driver, bool exemptFromMinCueDuration, bool ignoreSecondaryStagger)
		{
			var emotes = library != null ? library.GetEmotesForEmotion(cue.Emotion) : null;
			if (emotes == null || emotes.Length == 0) return System.Array.Empty<Part>();

			ExpressionLibrary expressions = driver != null
				? driver.ExpressionLibrary
				: ExpressionLibrary.FromData(ExpressionLibraryData.CreateDefault());

			var fallbacks = driver != null
				? driver.TimingModeFallbacks
				: EmotionExpressionScheduleResolver.ExpressionTimingModes.Defaults;
			var rampMode = driver != null
				? driver.ExpressionRampModeSetting
				: EmotionDriver.ExpressionRampMode.TimeAbsolute;

			EnvelopeComputer.ResolveCueRamps(cue, library,
				driver != null ? driver.DefaultRampUp : 0f,
				driver != null ? driver.DefaultRampDown : 0f,
				out float masterUp, out float masterDown);
			var master = new EmotionEnvelope { rampUp = masterUp, rampDown = masterDown };

			float minDuration = exemptFromMinCueDuration
				? 0f
				: (driver != null ? driver.MinCueDuration : EmotionDriver.DefaultMinCueDuration);
			var stagger = ignoreSecondaryStagger || driver == null
				? EmotionDriver.SecondaryTimingStrategy.None
				: driver.SecondaryStagger;

			var parts = new Part[emotes.Length];
			for (int i = 0; i < emotes.Length; i++)
			{
				var schedule = EmotionExpressionScheduleResolver.Resolve(
					emotes[i], master, cue.Start, cue.Duration, minDuration,
					stagger,
					driver != null ? driver.SecondaryStaggerFraction : 0f,
					driver != null ? driver.SecondaryEmoteDelay : 0f,
					driver != null ? driver.PrimaryIntensityThreshold : 0f,
					fallbacks,
					driver != null && driver.StaggerRiseFromLeadIn,
					EnvelopeComputer.ResolveExpressionEnvelope(emotes[i].recipe, expressions),
					rampMode,
					EmotionDriver.SplitReferenceEnvelope(cue.Emotion, library),
					driver != null
						? driver.SplitReferenceHold
						: Mathf.Max(EmotionExpressionScheduleResolver.ReferenceHoldSeconds, EmotionDriver.DefaultMinCueDuration));

				parts[i] = new Part(
					emotes[i].recipe,
					emotes[i].intensity * cue.Intensity,
					schedule,
					EnvelopeComputer.ResolveEasing(
						driver != null ? driver.RampUpEasingOverride : null,
						emotes[i].rampUpEasing, emotes[i].recipe, expressions,
						driver != null ? driver.RampUpEasingFallback : null, true),
					EnvelopeComputer.ResolveEasing(
						driver != null ? driver.RampDownEasingOverride : null,
						emotes[i].rampDownEasing, emotes[i].recipe, expressions,
						driver != null ? driver.RampDownEasingFallback : null, false));
			}

			return parts;
		}











		internal static EmotionLibrary ResolveLibrary(EmotionDriver driver)
		{
			EmotionLibraryAsset asset = driver != null ? driver.LibraryAsset : null;
			return EmotionLibrary.FromData(
				asset != null ? asset.data : EmotionLibraryData.CreateDefault());
		}
	}
}
#endif
