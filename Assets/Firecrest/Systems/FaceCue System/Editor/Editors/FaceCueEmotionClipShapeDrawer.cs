// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR && FACECUE_TIMELINE
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{












	internal static partial class FaceCueEmotionClipShapeDrawer
	{


		private const float VerticalPadding = 2f;
		private const float OutlineThickness = 1.6f;
		private const float PartThickness = 1f;
		private const float PartAlpha = 0.33f;
		private const float StandInAlpha = 0.45f;
		private const int MaxSamples = 512;



		private const float FlatteningTolerance = 0.35f;



		private const int LabelFontSize = 10;
		private const float LabelShadowOffset = 2f;


		private const float LabelInset = 4f;
		private const string Ellipsis = "…";
		private static readonly GUIContent MeasureContent = new GUIContent();



		private static readonly Color ErrorLabelColor = new Color(0.957f, 0.737f, 0.008f, 1f);
		private const float ErrorIconClearance = 2f;

		private static Vector2[] _samples;
		private static Vector2[] _polyline;
		private static readonly Dictionary<FaceCueEmotionClip, CacheEntry> _cache =
			new Dictionary<FaceCueEmotionClip, CacheEntry>();

		private static GUIStyle _labelStyle;
		private static GUIStyle _labelShadowStyle;
		private static GUIStyle _errorLabelStyle;
		private static GUIStyle _errorShadowStyle;
		private static GUIStyle _nameStyle;
		private static GUIStyle _nameShadowStyle;







		internal static void Draw(TimelineClip clip, FaceCueEmotionClip asset, ClipBackgroundRegion region)
		{
			Rect rect = region.position;
			if (rect.width < 1f || rect.height < 1f) return;

			CacheEntry entry = GetEntry(clip, asset);
			EnsureStyles();

			FaceCueEmotionClipRecording.Recording recording = entry.Recording;
			if (recording != null && recording.ErrorText != null)
			{
				DrawErrorLabel(rect, entry);
				return;
			}

			Rect labelRect = LabelRect(rect, entry);

			if (FaceCueClipShapePreference.DrawsAnything)
			{
				if (recording != null)
				{
					if (recording.State == FaceCueEmotionClipRecording.State.Ready)
						PaintRecording(clip, entry, region, rect, labelRect);
				}
				else if (!entry.Shape.IsEmpty)
				{
					Paint(entry.Shape, region, rect);
				}
			}

			DrawLabel(rect, entry.FittedLabel, _labelStyle, _labelShadowStyle);
		}








		internal static void GetCueFileText(TimelineClip clip, FaceCueEmotionClip asset,
			out string tooltip, out string errorText)
		{
			FaceCueEmotionClipRecording.Recording recording = GetEntry(clip, asset).Recording;
			tooltip = recording != null ? recording.Tooltip : string.Empty;
			errorText = recording != null ? recording.ErrorText : null;
		}





		internal static void InvalidateAll()
		{
			_cache.Clear();
		}



		private static void Paint(in FaceCueEmotionClipShape.Shape shape, ClipBackgroundRegion region, Rect rect)
		{
			float span = (float)(region.endTime - region.startTime);
			if (span <= 0f) return;

			float baseY = rect.yMax - VerticalPadding;
			float topY = rect.yMin + VerticalPadding;
			EmotionEnvelopeTimeline.ReserveExcursionRoom(ref baseY, ref topY, Overshoots(shape.Parts));




			int count = SampleCount(rect.width);
			Vector2[] points = Samples(count);

			Color accent = FaceCueEditorDrawers.Themer.EmotionFallbackColor;
			if (shape.IsStandIn) accent.a *= StandInAlpha;

			bool drawsTiming = FaceCueClipShapePreference.DrawEmotionTiming;

			if (FaceCueClipShapePreference.DrawExpressions)
			{


				Color partColor = accent;
				if (drawsTiming) partColor.a *= PartAlpha;
				float partThickness = drawsTiming ? PartThickness : OutlineThickness;

				for (int p = 0; p < shape.Parts.Length; p++)
				{
					SamplePart(shape.Parts[p], (float)region.startTime, span, rect, baseY, topY, points, count);
					int kept = CollapseFlatRuns(points, count, FlatteningTolerance);
					EmotionEnvelopeTimeline.StrokePolyline(points, kept,
						EmotionEnvelopeTimeline.PolylineStroke.Solid, partColor, partThickness);
				}
			}

			if (!drawsTiming) return;

			SampleOutline(shape, region, rect, span, baseY, topY, points, count);
			int outlineKept = CollapseFlatRuns(points, count, FlatteningTolerance);
			EmotionEnvelopeTimeline.StrokePolyline(points, outlineKept,
				EmotionEnvelopeTimeline.PolylineStroke.Solid, accent, OutlineThickness);
		}

		private static void SamplePart(in FaceCueEmotionClipShape.Part part, float startTime, float span,
			Rect rect, float baseY, float topY, Vector2[] points, int count)
		{
			float inv = 1f / (count - 1);
			for (int i = 0; i < count; i++)
			{
				float u = i * inv;
				float t = startTime + u * span;
				float level = part.Evaluate(t);
				points[i] = new Vector2(rect.x + u * rect.width, Mathf.LerpUnclamped(baseY, topY, level));
			}
		}

		private static void SampleOutline(in FaceCueEmotionClipShape.Shape shape,
			ClipBackgroundRegion region, Rect rect, float span, float baseY, float topY,
			Vector2[] points, int count)
		{
			float inv = 1f / (count - 1);
			for (int i = 0; i < count; i++)
			{
				float u = i * inv;
				float t = (float)region.startTime + u * span;
				float level = shape.Outline(t);
				points[i] = new Vector2(rect.x + u * rect.width, Mathf.LerpUnclamped(baseY, topY, level));
			}
		}



		private static int SampleCount(float width) =>
			Mathf.Clamp(Mathf.CeilToInt(width * 0.5f) + 1, 2, MaxSamples);

		private static Vector2[] Samples(int count) =>
			_samples != null && _samples.Length >= count
				? _samples
				: (_samples = new Vector2[Mathf.Max(count, MaxSamples)]);

		private static Vector2[] Polyline(int count) =>
			_polyline != null && _polyline.Length >= count
				? _polyline
				: (_polyline = new Vector2[Mathf.Max(count, MaxSamples)]);










		private static int CollapseFlatRuns(Vector2[] points, int count, float tolerance)
		{
			if (count < 3) return count;

			int kept = 1;
			for (int i = 1; i < count - 1; i++)
			{
				float anchorY = points[kept - 1].y;
				bool flatHere = Mathf.Abs(points[i].y - anchorY) <= tolerance;
				bool flatNext = Mathf.Abs(points[i + 1].y - anchorY) <= tolerance;
				if (flatHere && flatNext) continue;

				points[kept++] = points[i];
			}

			points[kept++] = points[count - 1];
			return kept;
		}

		private static bool Overshoots(FaceCueEmotionClipShape.Part[] parts)
		{
			for (int i = 0; i < parts.Length; i++)
			{
				if (ExpressionEasing.LeavesUnitRange(parts[i].EasingUpName)) return true;
				if (ExpressionEasing.LeavesUnitRange(parts[i].EasingDownName)) return true;
			}
			return false;
		}




		private static Rect LabelRect(Rect rect, CacheEntry entry)
		{
			if (string.IsNullOrEmpty(entry.Label.text)) return Rect.zero;

			FitLabel(entry, _labelStyle, rect.width - LabelInset * 2f);

			float height = _labelStyle.lineHeight;
			return new Rect(rect.center.x - entry.FittedWidth * 0.5f, rect.center.y - height * 0.5f,
				entry.FittedWidth, height);
		}




		private static GUIContent FitLabel(CacheEntry entry, GUIStyle style, float room)
		{
			room = Mathf.Floor(room);
			if (room == entry.FittedRoom) return entry.FittedLabel;
			entry.FittedRoom = room;

			if (entry.LabelWidth < 0f) entry.LabelWidth = style.CalcSize(entry.Label).x;

			string text = entry.Label.text;
			if (entry.LabelWidth <= room)
			{
				entry.FittedLabel.text = text;
				entry.FittedWidth = entry.LabelWidth;
				return entry.FittedLabel;
			}


			int lo = 0, hi = text.Length - 1, best = -1;
			while (lo <= hi)
			{
				int mid = (lo + hi) / 2;
				MeasureContent.text = text.Substring(0, mid) + Ellipsis;
				if (style.CalcSize(MeasureContent).x <= room) { best = mid; lo = mid + 1; }
				else hi = mid - 1;
			}

			if (best <= 0)
			{
				entry.FittedLabel.text = string.Empty;
				entry.FittedWidth = 0f;
				return entry.FittedLabel;
			}

			entry.FittedLabel.text = text.Substring(0, best).TrimEnd() + Ellipsis;
			entry.FittedWidth = style.CalcSize(entry.FittedLabel).x;
			return entry.FittedLabel;
		}

		private static float NameWidth(CacheEntry entry, int index)
		{
			float[] widths = entry.NameWidths;
			if (widths[index] < 0f) widths[index] = _nameStyle.CalcSize(entry.Names[index]).x;
			return widths[index];
		}





		private static void DrawLabel(Rect rect, GUIContent label, GUIStyle style, GUIStyle shadowStyle)
		{
			if (string.IsNullOrEmpty(label.text)) return;

			Rect shadowRect = rect;
			shadowRect.xMin += LabelShadowOffset;
			shadowRect.yMin += LabelShadowOffset;

			GUI.Label(shadowRect, label, shadowStyle);
			GUI.Label(rect, label, style);
		}



		private static void DrawErrorLabel(Rect rect, CacheEntry entry)
		{
			Rect textRect = rect;
			textRect.xMin = rect.center.x + ErrorIconClearance;
			if (textRect.width < 1f) return;

			DrawLabel(textRect, FitLabel(entry, _errorLabelStyle, textRect.width - LabelInset),
				_errorLabelStyle, _errorShadowStyle);
		}





		private static void EnsureStyles()
		{
			if (_labelStyle != null) return;

			_labelStyle = new GUIStyle
			{
				fontSize = LabelFontSize,
				alignment = TextAnchor.MiddleCenter,
				wordWrap = false,
				richText = false,
				clipping = TextClipping.Clip,
				padding = new RectOffset(0, 0, 0, 0),
				normal = { textColor = Color.white },
			};

			_labelShadowStyle = new GUIStyle(_labelStyle) { normal = { textColor = Color.black } };

			_errorLabelStyle = new GUIStyle(_labelStyle)
			{
				alignment = TextAnchor.MiddleLeft,
				normal = { textColor = ErrorLabelColor },
			};

			_errorShadowStyle = new GUIStyle(_errorLabelStyle) { normal = { textColor = Color.black } };

			_nameStyle = new GUIStyle(_labelStyle)
			{
				fontSize = CueNameFontSize,
				alignment = TextAnchor.MiddleLeft,
			};

			_nameShadowStyle = new GUIStyle(_nameStyle) { normal = { textColor = Color.black } };
		}







		private readonly struct CacheKey
		{
			private readonly int _mode;
			private readonly string _emotion;
			private readonly float _intensity;
			private readonly double _duration;
			private readonly double _easeIn;
			private readonly double _easeOut;
			private readonly bool _riseFollows;
			private readonly bool _fallFollows;
			private readonly int _cueFileId;
			private readonly DriverKey _driver;

			internal CacheKey(TimelineClip clip, FaceCueEmotionClip asset, EmotionDriver driver)
			{
				_mode = (int)asset.Mode;
				_driver = new DriverKey(driver);

				if (asset.Mode == FaceCueEmotionClip.SourceMode.CueFile)
				{


					_emotion = null;
					_intensity = 0f;
					_duration = 0.0;
					_easeIn = 0.0;
					_easeOut = 0.0;
					_riseFollows = false;
					_fallFollows = false;
					_cueFileId = asset.EmotionJson != null ? asset.EmotionJson.GetInstanceKey() : 0;
					return;
				}

				_emotion = asset.EmotionName;
				_intensity = asset.Intensity;
				_duration = clip.duration;
				_easeIn = clip.easeInDuration;
				_easeOut = clip.easeOutDuration;
				_riseFollows = asset.RiseFollowsEmotion;
				_fallFollows = asset.FallFollowsEmotion;
				_cueFileId = 0;
			}

			internal bool Matches(in CacheKey other)
			{
				return _mode == other._mode
					&& _emotion == other._emotion
					&& _intensity == other._intensity
					&& _duration == other._duration
					&& _easeIn == other._easeIn
					&& _easeOut == other._easeOut
					&& _riseFollows == other._riseFollows
					&& _fallFollows == other._fallFollows
					&& _cueFileId == other._cueFileId
					&& _driver.Matches(other._driver);
			}
		}



		private readonly struct DriverKey
		{
			private readonly int _driverId;
			private readonly int _libraryId;
			private readonly int _expressionLibraryId;
			private readonly float _defaultRampUp;
			private readonly float _defaultRampDown;
			private readonly int _rampMode;
			private readonly string _easingUp;
			private readonly string _easingDown;
			private readonly string _easingUpFallback;
			private readonly string _easingDownFallback;
			private readonly float _minCueDuration;
			private readonly int _stagger;
			private readonly float _staggerFraction;
			private readonly float _emoteDelay;
			private readonly float _primaryThreshold;
			private readonly bool _riseFromLeadIn;
			private readonly int _timingUp;
			private readonly int _timingDown;
			private readonly int _timingBody;

			internal DriverKey(EmotionDriver driver)
			{
				if (driver == null)
				{
					this = default;
					return;
				}

				_driverId = driver.GetInstanceKey();
				_libraryId = driver.LibraryAsset != null ? driver.LibraryAsset.GetInstanceKey() : 0;
				_expressionLibraryId = driver.ExpressionLibraryAsset != null
					? driver.ExpressionLibraryAsset.GetInstanceKey() : 0;
				_defaultRampUp = driver.DefaultRampUp;
				_defaultRampDown = driver.DefaultRampDown;
				_rampMode = (int)driver.ExpressionRampModeSetting;
				_easingUp = driver.RampUpEasingOverride;
				_easingDown = driver.RampDownEasingOverride;
				_easingUpFallback = driver.RampUpEasingFallback;
				_easingDownFallback = driver.RampDownEasingFallback;
				_minCueDuration = driver.MinCueDuration;
				_stagger = (int)driver.SecondaryStagger;
				_staggerFraction = driver.SecondaryStaggerFraction;
				_emoteDelay = driver.SecondaryEmoteDelay;
				_primaryThreshold = driver.PrimaryIntensityThreshold;
				_riseFromLeadIn = driver.StaggerRiseFromLeadIn;

				var modes = driver.TimingModeFallbacks;
				_timingUp = (int)modes.RampUp;
				_timingDown = (int)modes.RampDown;
				_timingBody = (int)modes.Body;
			}

			internal bool Matches(in DriverKey other)
			{
				return _driverId == other._driverId
					&& _libraryId == other._libraryId
					&& _expressionLibraryId == other._expressionLibraryId
					&& _defaultRampUp == other._defaultRampUp
					&& _defaultRampDown == other._defaultRampDown
					&& _rampMode == other._rampMode
					&& _easingUp == other._easingUp
					&& _easingDown == other._easingDown
					&& _easingUpFallback == other._easingUpFallback
					&& _easingDownFallback == other._easingDownFallback
					&& _minCueDuration == other._minCueDuration
					&& _stagger == other._stagger
					&& _staggerFraction == other._staggerFraction
					&& _emoteDelay == other._emoteDelay
					&& _primaryThreshold == other._primaryThreshold
					&& _riseFromLeadIn == other._riseFromLeadIn
					&& _timingUp == other._timingUp
					&& _timingDown == other._timingDown
					&& _timingBody == other._timingBody;
			}
		}

		private sealed class CacheEntry
		{
			internal CacheKey Key;
			internal FaceCueEmotionClipShape.Shape Shape;
			internal FaceCueEmotionClipRecording.Recording Recording;
			internal readonly GUIContent Label = new GUIContent();
			internal float LabelWidth = -1f;
			internal readonly GUIContent FittedLabel = new GUIContent();
			internal float FittedRoom = -1f;
			internal float FittedWidth;
			internal GUIContent[] Names = System.Array.Empty<GUIContent>();
			internal float[] NameWidths = System.Array.Empty<float>();
		}




		private static void ResolvePlayedTiming(TimelineClip clip, FaceCueEmotionClip asset,
			EmotionDriver driver, EmotionLibrary library, out float rise, out float fall)
		{
			string emotion = asset.ResolveEmotionName();
			if (emotion != null && library.TryResolveName(emotion, out string resolved))
				emotion = resolved;

			asset.ResolveRiseAndFall(
				clip.easeInDuration,
				clip.easeOutDuration,
				emotion, library,
				driver != null ? driver.DefaultRampUp : EmotionDriver.DefaultRampUpSeconds,
				driver != null ? driver.DefaultRampDown : EmotionDriver.DefaultRampDownSeconds,
				out rise, out fall);
		}




		private static CacheEntry GetEntry(TimelineClip clip, FaceCueEmotionClip asset)
		{
			EmotionDriver driver = FaceCueEmotionClipBinding.ResolveDriver(clip);
			var key = new CacheKey(clip, asset, driver);

			if (_cache.TryGetValue(asset, out CacheEntry entry) && entry.Key.Matches(key))
				return entry;

			if (entry == null)
			{
				entry = new CacheEntry();
				_cache[asset] = entry;
			}

			EmotionLibrary library = FaceCueEmotionClipShape.ResolveLibrary(driver);

			entry.Key = key;
			entry.Label.text = FaceCueEmotionClipTimelineEditor.BuildLabel(asset, library);
			entry.LabelWidth = -1f;
			entry.FittedRoom = -1f;

			if (asset.Mode == FaceCueEmotionClip.SourceMode.CueFile)
			{
				entry.Shape = default;
				entry.Recording = FaceCueEmotionClipRecording.Resolve(asset, driver, library);
				int cueCount = entry.Recording.Cues.Length;
				entry.Names = new GUIContent[cueCount];
				entry.NameWidths = new float[cueCount];
				for (int i = 0; i < cueCount; i++)
				{
					entry.Names[i] = new GUIContent(entry.Recording.Cues[i].Emotion);
					entry.NameWidths[i] = -1f;
				}
				return entry;
			}




			ResolvePlayedTiming(clip, asset, driver, library, out float rise, out float fall);
			entry.Recording = null;
			entry.Names = System.Array.Empty<GUIContent>();
			entry.NameWidths = System.Array.Empty<float>();
			entry.Shape = FaceCueEmotionClipShape.Resolve(asset, clip.duration, driver, rise, fall, library);
			return entry;
		}
	}
}
#endif
