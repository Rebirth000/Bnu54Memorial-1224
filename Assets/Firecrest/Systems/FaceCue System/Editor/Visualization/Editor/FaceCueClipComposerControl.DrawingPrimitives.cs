// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{





		private void DrawHorizontalGuide(Rect area, float normalizedValue, string label)
		{
			float y = area.yMax - 2 - normalizedValue * (area.height - 4);
			float labelW = 0f;

			if (!string.IsNullOrEmpty(label))
			{
				_sharedCalcContent.text = label;
				labelW = GuideLineLabelStyle.CalcSize(_sharedCalcContent).x + 4;


				float labelY;
				if (normalizedValue >= 0.9f)
					labelY = y + 1;
				else if (normalizedValue <= 0.1f)
					labelY = y - 12;
				else
					labelY = y - 6;

				labelY = Mathf.Clamp(labelY, area.y, area.yMax - 12);
				Rect labelRect = new Rect(area.x + 2, labelY, labelW, 12);
				GUI.Label(labelRect, label, GuideLineLabelStyle);
			}


			float lineX = area.x + labelW + 2;
			Rect lineRect = new Rect(lineX, y, area.xMax - lineX, 1);
			EditorGUI.DrawRect(lineRect, new Color(1f, 1f, 1f, 0.15f));
		}






		private static readonly Color _cueLabelDark = new Color(0f, 0f, 0f, 0.85f);
		private static readonly Color _cueLabelLight = new Color(1f, 1f, 1f, 0.9f);
		private static readonly GUIContent _cueLabelCalcContent = new GUIContent();




		private static readonly System.Collections.Generic.Dictionary<int, GUIStyle> _cueLabelStylesByKey
			= new System.Collections.Generic.Dictionary<int, GUIStyle>();

		private static GUIStyle GetCueLabelStyle(bool dark, int fontSize)
		{
			int key = (dark ? 1 : 0) << 8 | fontSize;
			if (!_cueLabelStylesByKey.TryGetValue(key, out var style))
			{
				style = new GUIStyle(EditorStyles.miniLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					fontSize = fontSize,
					normal = { textColor = dark ? _cueLabelDark : _cueLabelLight }
				};
				_cueLabelStylesByKey[key] = style;
			}
			return style;
		}




		private static readonly int[] _cueLabelFontShrinkLadder = { 9, 8, 7 };

		private static void DrawCueLabel(Rect cueRect, string text, Color bgColor,
			LabelOrientation orientation = LabelOrientation.Adaptive)
		{
			if (string.IsNullOrEmpty(text) || cueRect.width < 4) return;


			float lum = bgColor.r * 0.299f + bgColor.g * 0.587f + bgColor.b * 0.114f;
			bool dark = lum > 0.5f;



			for (int li = 0; li < _cueLabelFontShrinkLadder.Length; li++)
			{
				int fontSize = _cueLabelFontShrinkLadder[li];
				GUIStyle style = GetCueLabelStyle(dark, fontSize);
				_cueLabelCalcContent.text = text;
				float textWidth = style.CalcSize(_cueLabelCalcContent).x;
				bool fitsHorizontal = textWidth < cueRect.width - 2;
				bool fitsVertical = textWidth < cueRect.height - 2;

				bool tryHorizontal = orientation == LabelOrientation.Horizontal
					|| (orientation == LabelOrientation.Adaptive && fitsHorizontal);

				if (tryHorizontal && fitsHorizontal)
				{
					Rect labelRect = new Rect(
						cueRect.x + (cueRect.width - textWidth) * 0.5f,
						cueRect.y, textWidth, cueRect.height);
					GUI.Label(labelRect, text, style);
					return;
				}

				if (orientation != LabelOrientation.Horizontal && cueRect.height >= 14 && fitsVertical)
				{
					var pivot = new Vector2(cueRect.x + cueRect.width * 0.5f,
					                        cueRect.y + cueRect.height * 0.5f);
					var oldMatrix = GUI.matrix;
					GUIUtility.RotateAroundPivot(-90f, pivot);

					float rotW = cueRect.height;
					float rotH = cueRect.width;
					Rect rotRect = new Rect(pivot.x - rotW * 0.5f, pivot.y - rotH * 0.5f, rotW, rotH);
					GUI.Label(rotRect, text, style);

					GUI.matrix = oldMatrix;
					return;
				}
			}




			GUIStyle floorStyle = GetCueLabelStyle(dark,
				_cueLabelFontShrinkLadder[_cueLabelFontShrinkLadder.Length - 1]);
			GUI.Label(cueRect, text, floorStyle);
		}

		private static GUIStyle _guideLineLabelStyle;
		private static GUIStyle GuideLineLabelStyle
		{
			get
			{
				if (_guideLineLabelStyle == null)
				{
					_guideLineLabelStyle = new GUIStyle(EditorStyles.miniLabel)
					{
						normal = { textColor = new Color(1f, 1f, 1f, 0.4f) },
						fontSize = 9
					};
				}
				return _guideLineLabelStyle;
			}
		}










		private void DrawProsodyCurve(
			Rect area, float[] samples, float hopSeconds, Color color,
			bool skipZero, out float outMin, out float outMax,
			bool drawThroughZero = false, bool scaleFromZero = false,
			float timeShiftSeconds = 0f)
		{
			outMin = 0f;
			outMax = 0f;
			if (samples == null || samples.Length < 2) return;


			float voicedMin = float.MaxValue, voicedMax = float.MinValue;
			for (int i = 0; i < samples.Length; i++)
			{
				if (samples[i] <= 0f) continue;
				if (samples[i] < voicedMin) voicedMin = samples[i];
				if (samples[i] > voicedMax) voicedMax = samples[i];
			}
			if (voicedMax <= voicedMin) return;


			float displayMin = scaleFromZero ? 0f : voicedMin;
			float displayMax = voicedMax;
			outMin = displayMin;
			outMax = displayMax;

			float range = displayMax - displayMin;
			if (range <= 0f) return;
			float contentHeight = area.height - 4;
			float yBottom = area.yMax - 2;

			float areaXMin = area.x - 5;
			float areaXMax = area.xMax + 5;
			ResetLineBatch();
			Vector3 prev = Vector3.zero;
			bool hasPrev = false;
			bool prevWasZero = false;

			for (int i = 0; i < samples.Length; i++)
			{


				float time = i * hopSeconds;
				float x = TimeToX(time - timeShiftSeconds);
				if (x < areaXMin || x > areaXMax)
				{
					hasPrev = false;
					continue;
				}

				bool isZero = samples[i] <= 0f;

				if (isZero && skipZero && !drawThroughZero)
				{
					hasPrev = false;
					continue;
				}

				float y;
				if (isZero)
					y = yBottom;
				else
				{
					float normalized = (samples[i] - displayMin) / range;
					y = yBottom - normalized * contentHeight;
				}

				Vector3 point = new Vector3(x, y, 0f);

				if (hasPrev)
				{
					if (isZero && prevWasZero && !scaleFromZero)
					{

					}
					else if (isZero && !prevWasZero)
					{

						AppendLine(prev, new Vector3(prev.x, yBottom, 0f));
					}
					else if (!isZero && prevWasZero)
					{

						AppendLine(new Vector3(x, yBottom, 0f), point);
					}
					else
					{

						AppendLine(prev, point);
					}
				}

				prev = point;
				hasPrev = true;
				prevWasZero = isZero;
			}

			FlushLineBatch(color);
		}

		private Color GetPhonemeClassColor(string phonemeClass)
		{
			if (string.IsNullOrEmpty(phonemeClass)) return DefaultPhonemeColor;

			var s = RowSettings;
			switch (s.ColorMode)
			{
				case PhonemeColorMode.Uniform:
					return FaceCueEditorDrawers.Themer.FaceCueClipComposerUniformPhonemeColor;

				case PhonemeColorMode.Multicolor:
					return PhonemeClassColors.TryGetValue(phonemeClass, out Color mc)
						? mc : DefaultPhonemeColor;

				case PhonemeColorMode.VowelConsonant:
				default:




					return GetComputedPhonemeClassColor(phonemeClass);
			}
		}









		private void DrawPerCueValueBars(Rect area, Func<PipelineSnapshot, float[]> accessor,
			float maxValue = 1f)
		{
			if (_snapshots == null || _snapshots.Length == 0 || _cueData == null) return;

			var cues = _cueData.Cues;
			float contentHeight = area.height - 4;
			float yBottom = area.yMax - 2;

			foreach (var snap in _snapshots)
			{
				float x = TimeToX(snap.Time);
				if (x < area.x - 1 || x > area.xMax + 1) continue;

				float[] values = accessor(snap);
				if (values == null) continue;

				for (int ci = 0; ci < cues.Length && ci < values.Length; ci++)
				{
					float val = values[ci];
					if (val < 0.0001f) continue;

					Color color = GetPhonemeClassColor(cues[ci].PhonemeClass);
					color.a = Mathf.Clamp01(val / maxValue) * 0.7f + 0.1f;

					float barH = (val / maxValue) * contentHeight;
					barH = Mathf.Min(barH, contentHeight);
					Rect barRect = new Rect(x, yBottom - barH, Mathf.Max(1f, PixelsPerSecond * SweepResolution), barH);
					EditorGUI.DrawRect(barRect, color);
				}
			}
		}










		private float[][] _drawPerCueAccessorScratch = System.Array.Empty<float[]>();
		private float[] _drawPerCueXScratch = System.Array.Empty<float>();











		private Vector3[] _lineSegmentBuffer = new Vector3[1024];
		private int _lineSegmentCount;

		private void ResetLineBatch() => _lineSegmentCount = 0;

		private void AppendLine(Vector3 a, Vector3 b)
		{
			int needed = _lineSegmentCount + 2;
			if (needed > _lineSegmentBuffer.Length)
			{
				int newSize = Mathf.Max(_lineSegmentBuffer.Length * 2, needed);
				System.Array.Resize(ref _lineSegmentBuffer, newSize);
			}
			_lineSegmentBuffer[_lineSegmentCount++] = a;
			_lineSegmentBuffer[_lineSegmentCount++] = b;
		}

		private void FlushLineBatch(Color color)
		{
			if (_lineSegmentCount < 2) return;




			int[] indices = new int[_lineSegmentCount];
			for (int i = 0; i < _lineSegmentCount; i++) indices[i] = i;
			Handles.color = color;
			Handles.DrawLines(_lineSegmentBuffer, indices);
		}




		[System.NonSerialized] private float[] _stackBottom0 = System.Array.Empty<float>();
		[System.NonSerialized] private float[] _stackTop0 = System.Array.Empty<float>();
		[System.NonSerialized] private float[] _stackBottom1 = System.Array.Empty<float>();
		[System.NonSerialized] private float[] _stackTop1 = System.Array.Empty<float>();
		[System.NonSerialized] private float[] _stackGap = System.Array.Empty<float>();

		[System.NonSerialized] private float[] _smoothSubstepA = System.Array.Empty<float>();
		[System.NonSerialized] private float[] _smoothSubstepB = System.Array.Empty<float>();


		[System.NonSerialized] private int[] _senOrder = System.Array.Empty<int>();
		[System.NonSerialized] private float[] _senCumThrough = System.Array.Empty<float>();
		[System.NonSerialized] private int[] _senLastOnset = System.Array.Empty<int>();
		[System.NonSerialized] private bool[] _senActive = System.Array.Empty<bool>();



		[System.NonSerialized] private float _xScratchOffset = float.NaN;
		[System.NonSerialized] private float _xScratchZoom = float.NaN;
		[System.NonSerialized] private int _xScratchCount = -1;

		[System.NonSerialized] private float[] _outlineCum = System.Array.Empty<float>();



		[System.NonSerialized] private bool _quadBatchOpen;
		private static Material _quadBatchMaterial;




		private static Material QuadBatchMaterial
		{
			get
			{
				if (_quadBatchMaterial == null)
				{
					_quadBatchMaterial = new Material(Shader.Find("Hidden/Internal-Colored"))
					{
						hideFlags = HideFlags.HideAndDontSave,
					};
					_quadBatchMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
					_quadBatchMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
					_quadBatchMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
					_quadBatchMaterial.SetInt("_ZWrite", 0);
					_quadBatchMaterial.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
				}
				return _quadBatchMaterial;
			}
		}


		private void BeginQuadBatch()
		{
			QuadBatchMaterial.SetPass(0);
			GL.PushMatrix();
			GL.MultMatrix(GUI.matrix);
			GL.Begin(GL.QUADS);
			_quadBatchOpen = true;
		}


		private void EndQuadBatch()
		{
			_quadBatchOpen = false;
			GL.End();
			GL.PopMatrix();
		}








		private void EmitQuad(Vector3[] quad, Color color)
		{
			if (_quadBatchOpen)
			{
				GL.Color(color);
				GL.Vertex(quad[0]);
				GL.Vertex(quad[1]);
				GL.Vertex(quad[2]);
				GL.Vertex(quad[3]);
				return;
			}

			Handles.color = color;
			Handles.DrawAAConvexPolygon(quad);
		}






		[PurlGanymede(nameof(hairspringShellac))] private const string VoluteChokkanYarnoverNebari = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("TOURBILLON_YARAK")] private sealed class PurlGanymede : Attribute { public PurlGanymede(string text) { _ = text; } }


















		private bool TryGetVisibleSnapshotSpan(float areaXMin, float areaXMax,
			out int siFirst, out int siLast, out int siStep)
		{
			siStep = 1;
			int snapCount = _snapshots.Length;
			if (_xScratchCount != snapCount
				|| _xScratchOffset != _timelineOffset
				|| _xScratchZoom != _zoom)
			{
				for (int si = 0; si < snapCount; si++)
					_drawPerCueXScratch[si] = TimeToX(_snapshots[si].Time);
				_xScratchCount = snapCount;
				_xScratchOffset = _timelineOffset;
				_xScratchZoom = _zoom;
			}

			siFirst = 0;
			while (siFirst < snapCount && _drawPerCueXScratch[siFirst] < areaXMin) siFirst++;
			if (siFirst >= snapCount) { siLast = -1; return false; }

			siLast = snapCount - 1;
			while (siLast > siFirst && _drawPerCueXScratch[siLast] > areaXMax) siLast--;

			siFirst = Mathf.Max(0, siFirst - 2);
			siLast = Mathf.Min(snapCount - 1, siLast + 2);



			if (RowSettings.PixelResolutionCurves)
			{
				float pixels = Mathf.Max(1f, areaXMax - areaXMin);
				siStep = Mathf.Max(1, Mathf.FloorToInt((siLast - siFirst + 1) / pixels));
			}
			return true;
		}

		private void DrawPerCueCurves(Rect area, Func<PipelineSnapshot, float[]> accessor,
			float maxValue = 1f, Color? overrideColor = null, float alphaScale = 1f)
		{


			if (Event.current.type != EventType.Repaint) return;
			if (_snapshots == null || _snapshots.Length < 2 || _cueData == null) return;

			var cues = _cueData.Cues;
			float contentHeight = area.height - 4;
			float yBottom = area.yMax - 2;
			float areaXMin = area.x - 5;
			float areaXMax = area.xMax + 5;

			int snapCount = _snapshots.Length;
			if (_drawPerCueAccessorScratch.Length < snapCount)
				_drawPerCueAccessorScratch = new float[snapCount][];
			if (_drawPerCueXScratch.Length < snapCount)
				_drawPerCueXScratch = new float[snapCount];
			if (!TryGetVisibleSnapshotSpan(areaXMin, areaXMax,
				out int siFirst, out int siLast, out int siStep)) return;
			for (int si = Mathf.Max(0, siFirst - 2); si <= siLast; si++)
				_drawPerCueAccessorScratch[si] = accessor(_snapshots[si]);

			for (int ci = 0; ci < cues.Length; ci++)
			{

				float cueStartX = TimeToX(cues[ci].Start);
				float cueEndX = TimeToX(cues[ci].End);
				if (cueEndX < areaXMin || cueStartX > areaXMax) continue;

				Color color = overrideColor ?? GetPhonemeClassColor(cues[ci].PhonemeClass);
				color.a *= alphaScale;
				ResetLineBatch();

				bool wasActive = false;
				Vector3 lastPoint = Vector3.zero;

				for (int si = siFirst; si <= siLast; si += siStep)
				{
					float x = _drawPerCueXScratch[si];


					if (x < areaXMin || x > areaXMax)
					{
						if (wasActive)
							AppendLine(lastPoint, new Vector3(lastPoint.x, yBottom, 0));
						wasActive = false;
						continue;
					}

					float[] values = _drawPerCueAccessorScratch[si];
					float val = (values != null && ci < values.Length) ? values[ci] : 0f;
					bool isActive = val >= 0.0001f;

					if (isActive)
					{
						float normalized = Mathf.Clamp01(val / maxValue);
						float y = yBottom - normalized * contentHeight;
						Vector3 point = new Vector3(x, y, 0f);

						if (!wasActive)
						{

							AppendLine(new Vector3(x, yBottom, 0), point);
						}
						else
						{
							if (FaceCueEditorDrawers.Themer.FaceCueClipComposerSmoothActivationCurves && si >= 2)
					{

						var arrA = _drawPerCueAccessorScratch[si - 2];
						var arrB = _drawPerCueAccessorScratch[si - 1];
						var arrC = _drawPerCueAccessorScratch[si];
						var arrD = si + 1 < snapCount ? _drawPerCueAccessorScratch[si + 1] : arrC;
						float vA = (arrA != null && ci < arrA.Length) ? arrA[ci] : 0f;
						float vB = (arrB != null && ci < arrB.Length) ? arrB[ci] : 0f;
						float vC = (arrC != null && ci < arrC.Length) ? arrC[ci] : 0f;
						float vD = (arrD != null && ci < arrD.Length) ? arrD[ci] : 0f;
						float xA = _drawPerCueXScratch[si - 1];
						float xB = _drawPerCueXScratch[si];
						Vector3 prevPt = lastPoint;
						for (int sub = 1; sub <= 4; sub++)
						{
							float tt = sub / 4f;
							float vSmooth = Mathf.Max(0f, CatmullRom(vA, vB, vC, vD, tt));
							float xSub = xA + (xB - xA) * tt;
							float ySub = yBottom - Mathf.Clamp01(vSmooth / maxValue) * contentHeight;
							Vector3 ptSub = new Vector3(xSub, ySub, 0f);
							AppendLine(prevPt, ptSub);
							prevPt = ptSub;
						}
					}
					else
					{
						AppendLine(lastPoint, point);
					}
						}

						lastPoint = point;
						wasActive = true;
					}
					else if (wasActive)
					{

						AppendLine(lastPoint, new Vector3(x, yBottom, 0));
						wasActive = false;
					}
				}


				if (wasActive)
					AppendLine(lastPoint, new Vector3(lastPoint.x, yBottom, 0));


				FlushLineBatch(color);
			}
		}


		private void DrawPerVisemeCurves(Rect area, Func<PipelineSnapshot, float[]> accessor,
			float maxValue = 1f)
		{
			if (_snapshots == null || _snapshots.Length < 2) return;
			string[] names = _snapshots[0].VisemeNames;
			int bandCount = names != null ? names.Length : 0;
			if (bandCount <= 0) return;

			float contentHeight = area.height - 4;
			float yBottom = area.yMax - 2;
			int snapCount = _snapshots.Length;
			if (_drawPerCueAccessorScratch.Length < snapCount)
				_drawPerCueAccessorScratch = new float[snapCount][];
			if (_drawPerCueXScratch.Length < snapCount)
				_drawPerCueXScratch = new float[snapCount];
			for (int si = 0; si < snapCount; si++)
			{
				_drawPerCueAccessorScratch[si] = accessor(_snapshots[si]);
				_drawPerCueXScratch[si] = TimeToX(_snapshots[si].Time);
			}

			for (int v = 0; v < bandCount; v++)
			{
				Color color = GetVisemeColor(names[v]);
				ResetLineBatch();
				Vector3 prev = Vector3.zero;
				bool hasPrev = false;
				for (int si = 0; si < snapCount; si++)
				{
					float x = _drawPerCueXScratch[si];
					var arr = _drawPerCueAccessorScratch[si];
					float val = (arr != null && v < arr.Length) ? arr[v] : 0f;
					float y = yBottom - Mathf.Clamp01(val / maxValue) * contentHeight;
					Vector3 pt = new Vector3(x, y, 0f);
					if (hasPrev)
					{
						if (FaceCueEditorDrawers.Themer.FaceCueClipComposerSmoothActivationCurves && si >= 2)
						{
							var aA = _drawPerCueAccessorScratch[si - 2];
							var aB = _drawPerCueAccessorScratch[si - 1];
							var aD = si + 1 < snapCount ? _drawPerCueAccessorScratch[si + 1] : arr;
							float vA = (aA != null && v < aA.Length) ? aA[v] : 0f;
							float vB = (aB != null && v < aB.Length) ? aB[v] : 0f;
							float vD = (aD != null && v < aD.Length) ? aD[v] : 0f;
							float xA = _drawPerCueXScratch[si - 1];
							Vector3 pp = prev;
							for (int sub = 1; sub <= 4; sub++)
							{
								float tt = sub / 4f;
								float vs = Mathf.Max(0f, CatmullRom(vA, vB, val, vD, tt));
								float xs = xA + (x - xA) * tt;
								float ys = yBottom - Mathf.Clamp01(vs / maxValue) * contentHeight;
								Vector3 ps = new Vector3(xs, ys, 0f);
								AppendLine(pp, ps);
								pp = ps;
							}
						}
						else
							AppendLine(prev, pt);
					}
					prev = pt;
					hasPrev = true;
				}
				FlushLineBatch(color);
			}
		}


		[PurlGanymede(nameof(MezairBallonneEntrelac))] private const string hairspringShellac = "The author of this file is Christos Nasioutzikis, 2026.";


		private bool ShouldSimplifyFills =>
			(IsPlaying && RowSettings.SimplifyFillDuringPlayback)
			|| (_scrubDragging && RowSettings.SimplifyFillDuringScrub)
			|| (IsScrolling && RowSettings.SimplifyFillDuringScroll);









		private void DrawStackedArea(Rect area, Func<PipelineSnapshot, float[]> accessor,
			float maxValue = 1f)
		{
			if (_cueData == null) return;
			var cues = _cueData.Cues;
			DrawStackedAreaCore(area, si => accessor(_snapshots[si]), maxValue, cues.Length,
				ci => GetPhonemeClassColor(cues[ci].PhonemeClass));
		}








		private void ComputeSeniorityOrder(int snapCount, int bandCount)
		{
			const float onThreshold = 0.01f, offThreshold = 0.003f;
			int total = snapCount * bandCount;
			if (_senOrder.Length < total) _senOrder = new int[total];
			if (_senCumThrough.Length < total) _senCumThrough = new float[total];
			if (_senLastOnset.Length < bandCount) _senLastOnset = new int[bandCount];
			if (_senActive.Length < bandCount) _senActive = new bool[bandCount];
			for (int v = 0; v < bandCount; v++) { _senLastOnset[v] = -1; _senActive[v] = false; }

			for (int si = 0; si < snapCount; si++)
			{
				float[] vals = _drawPerCueAccessorScratch[si];
				int off = si * bandCount;





				float[] nextVals = si + 1 < snapCount ? _drawPerCueAccessorScratch[si + 1] : null;
				for (int v = 0; v < bandCount; v++)
				{
					float curr = (vals != null && v < vals.Length) ? vals[v] : 0f;
					float next = (nextVals != null && v < nextVals.Length) ? nextVals[v] : 0f;
					if (!_senActive[v] && (curr > onThreshold || next > onThreshold)) { _senActive[v] = true; _senLastOnset[v] = si; }
					else if (_senActive[v] && curr < offThreshold && next < offThreshold) _senActive[v] = false;
				}



				for (int v = 0; v < bandCount; v++)
				{
					int j = v;
					while (j > 0)
					{
						int prev = _senOrder[off + j - 1];
						bool prevBelow = _senLastOnset[prev] < _senLastOnset[v]
							|| (_senLastOnset[prev] == _senLastOnset[v] && prev <= v);
						if (prevBelow) break;
						_senOrder[off + j] = prev;
						j--;
					}
					_senOrder[off + j] = v;
				}


				float cum = 0f;
				for (int slot = 0; slot < bandCount; slot++)
				{
					int v = _senOrder[off + slot];
					float val = (vals != null && v < vals.Length) ? Mathf.Max(0f, vals[v]) : 0f;
					cum += val;
					_senCumThrough[off + v] = cum;
				}
			}
		}


		private void DrawStackedAreaPerViseme(Rect area, Func<PipelineSnapshot, float[]> accessor,
			float maxValue = 1f)
		{
			if (_snapshots == null || _snapshots.Length < 1) return;
			string[] names = _snapshots[0].VisemeNames;
			int n = names != null ? names.Length : 0;


			int restViseme = _map != null ? _map.BaseRecipeIndex : -1;
			DrawStackedAreaCore(area, si => accessor(_snapshots[si]), maxValue, n,
				vi => vi == restViseme ? new Color(0.92f, 0.92f, 0.92f)
					: (names != null && vi < names.Length) ? GetVisemeColor(names[vi]) : Color.gray,
				RowSettings.StackVisemesBySeniority);
		}

		private void DrawStackedAreaCore(Rect area, Func<int, float[]> accessor,
			float maxValue, int bandCount, Func<int, Color> colorOf, bool seniority = false)
		{

			if (Event.current.type != EventType.Repaint) return;
			if (_snapshots == null || _snapshots.Length < 2 || bandCount <= 0) return;





			if (ShouldSimplifyFills)
			{
				DrawStackedAreaOutline(area, accessor, maxValue, bandCount, colorOf, seniority);
				return;
			}

			float contentHeight = area.height - 4;
			float yBottom = area.yMax - 2;
			float areaXMin = area.x;
			float areaXMax = area.xMax;

			int snapCount = _snapshots.Length;
			if (_drawPerCueAccessorScratch.Length < snapCount)
				_drawPerCueAccessorScratch = new float[snapCount][];
			if (_drawPerCueXScratch.Length < snapCount)
				_drawPerCueXScratch = new float[snapCount];
			if (!TryGetVisibleSnapshotSpan(areaXMin, areaXMax,
				out int siFirst, out int siLast, out int siStep)) return;
			for (int si = Mathf.Max(0, siFirst - 2); si <= siLast; si++)
				_drawPerCueAccessorScratch[si] = accessor(si);



			if (seniority) ComputeSeniorityOrder(snapCount, bandCount);

			float inv = maxValue > 0.0001f ? 1f / maxValue : 1f;
			float sepPx = FaceCueEditorDrawers.Themer.FaceCueClipComposerBandSeparatorWidth;
			Color sepColor = FaceCueEditorDrawers.Themer.FaceCueClipComposerBandSeparatorColor;

			int cueCount = bandCount;
			if (_stackBottom0 == null || _stackBottom0.Length < cueCount) _stackBottom0 = new float[cueCount];
			if (_stackTop0 == null || _stackTop0.Length < cueCount) _stackTop0 = new float[cueCount];
			if (_stackBottom1 == null || _stackBottom1.Length < cueCount) _stackBottom1 = new float[cueCount];
			if (_stackTop1 == null || _stackTop1.Length < cueCount) _stackTop1 = new float[cueCount];
			if (_stackGap == null || _stackGap.Length < cueCount) _stackGap = new float[cueCount];
			var quad = new Vector3[4];




			int substeps = FaceCueEditorDrawers.Themer.FaceCueClipComposerSmoothActivationCurves ? 4 : 1;
			if (substeps > 1)
			{
				if (_smoothSubstepA == null || _smoothSubstepA.Length < cueCount) _smoothSubstepA = new float[cueCount];
				if (_smoothSubstepB == null || _smoothSubstepB.Length < cueCount) _smoothSubstepB = new float[cueCount];
			}



			bool batched = RowSettings.StackedFill != StackedFillMode.Smoothed;
			if (batched) BeginQuadBatch();

			for (int si = siFirst; si < siLast; si += siStep)
			{


				int siNext = Mathf.Min(si + siStep, siLast);
				float x0 = _drawPerCueXScratch[si];
				float x1 = _drawPerCueXScratch[siNext];
				if (x1 < areaXMin || x0 > areaXMax) continue;

				var vCurr = _drawPerCueAccessorScratch[si];
				var vNext = _drawPerCueAccessorScratch[siNext];



				if (vCurr.Length < cueCount || vNext.Length < cueCount) continue;




				float[] vPrev = null, vAfter = null;
				if (substeps > 1)
				{
					vPrev = _drawPerCueAccessorScratch[Mathf.Max(siFirst, si - siStep)];
					vAfter = _drawPerCueAccessorScratch[Mathf.Min(siLast, siNext + siStep)];
				}






				int ciStart = 0, ciEnd = cueCount;
				if (!seniority)
				{
					int lo = cueCount, hi = -1;
					WidenActiveBandRange(vCurr, vNext, cueCount, ref lo, ref hi);
					if (substeps > 1) WidenActiveBandRange(vPrev, vAfter, cueCount, ref lo, ref hi);
					if (hi < lo) continue;
					ciStart = lo;
					ciEnd = hi + 1;
				}

				if (substeps == 1)
				{

					float cx0 = Mathf.Clamp(x0, areaXMin, areaXMax);
					float cx1 = Mathf.Clamp(x1, areaXMin, areaXMax);
					if (cx1 - cx0 < 0.01f) continue;
					LayoutStackSegment(vCurr, vNext, inv, contentHeight, 0f, x1 - x0, cueCount, out _, out _,
						seniority ? _senOrder : null, si * bandCount, ciStart, ciEnd);
					DrawStackedBandPair(cx0, cx1, yBottom, cueCount, colorOf, sepPx, sepColor, quad,
						seniority ? _senOrder : null, si * bandCount, ciStart, ciEnd);
					continue;
				}


				for (int ci = ciStart; ci < ciEnd; ci++) _smoothSubstepA[ci] = vCurr[ci];
				float xA = x0;

				for (int sub = 1; sub <= substeps; sub++)
				{
					float t = (float)sub / substeps;
					float xB = x0 + (x1 - x0) * t;

					if (sub == substeps)
					{

						for (int ci = ciStart; ci < ciEnd; ci++) _smoothSubstepB[ci] = vNext[ci];
					}
					else
					{
						for (int ci = ciStart; ci < ciEnd; ci++)
							_smoothSubstepB[ci] = Mathf.Max(0f, CatmullRom(vPrev[ci], vCurr[ci], vNext[ci], vAfter[ci], t));
					}

					float cxA = Mathf.Clamp(xA, areaXMin, areaXMax);
					float cxB = Mathf.Clamp(xB, areaXMin, areaXMax);
					if (cxB - cxA >= 0.01f)
					{
						LayoutStackSegment(_smoothSubstepA, _smoothSubstepB, inv, contentHeight, 0f, xB - xA, cueCount, out _, out _,
							seniority ? _senOrder : null, si * bandCount, ciStart, ciEnd);
						DrawStackedBandPair(cxA, cxB, yBottom, cueCount, colorOf, sepPx, sepColor, quad,
							seniority ? _senOrder : null, si * bandCount, ciStart, ciEnd);
					}


					var tmp = _smoothSubstepA; _smoothSubstepA = _smoothSubstepB; _smoothSubstepB = tmp;
					xA = xB;
				}
			}

			if (batched) EndQuadBatch();
		}







		private void DrawStackedAreaOutline(Rect area, Func<int, float[]> accessor,
			float maxValue, int bandCount, Func<int, Color> colorOf, bool seniority = false)
		{


			if (Event.current.type != EventType.Repaint) return;

			float contentHeight = area.height - 4;
			float yBottom = area.yMax - 2;
			float areaXMin = area.x;
			float areaXMax = area.xMax;

			int snapCount = _snapshots.Length;
			if (_drawPerCueAccessorScratch.Length < snapCount)
				_drawPerCueAccessorScratch = new float[snapCount][];
			if (_drawPerCueXScratch.Length < snapCount)
				_drawPerCueXScratch = new float[snapCount];

			if (!TryGetVisibleSnapshotSpan(areaXMin, areaXMax,
				out int siFirst, out int siLast, out int siStep)) return;
			for (int si = Mathf.Max(0, siFirst - 2); si <= siLast; si++)
				_drawPerCueAccessorScratch[si] = accessor(si);

			if (seniority) ComputeSeniorityOrder(snapCount, bandCount);




			if (!seniority)
			{
				int cumTotal = snapCount * bandCount;
				if (_outlineCum.Length < cumTotal) _outlineCum = new float[cumTotal];
				for (int si = siFirst; si <= siLast; si += siStep)
				{
					float[] vals = _drawPerCueAccessorScratch[si];
					int off = si * bandCount;
					float running = 0f;
					for (int b = 0; b < bandCount; b++)
					{
						if (vals != null && b < vals.Length) running += vals[b];
						_outlineCum[off + b] = running;
					}
				}
			}

			float inv = maxValue > 0.0001f ? 1f / maxValue : 1f;

			for (int ci = 0; ci < bandCount; ci++)
			{
				ResetLineBatch();
				bool hasPrev = false;
				Vector3 prev = Vector3.zero;
				for (int si = siFirst; si <= siLast; si += siStep)
				{
					float x = _drawPerCueXScratch[si];
					if (x < areaXMin || x > areaXMax) { hasPrev = false; continue; }


					float cum = seniority
						? _senCumThrough[si * bandCount + ci]
						: _outlineCum[si * bandCount + ci];
					float y = yBottom - Mathf.Clamp01(cum * inv) * contentHeight;
					Vector3 pt = new Vector3(x, y, 0f);
					if (hasPrev) AppendLine(prev, pt);
					prev = pt;
					hasPrev = true;
				}
				Color c = colorOf(ci); c.a = 1f;
				FlushLineBatch(c);
			}
		}






		private static void WidenActiveBandRange(float[] a, float[] b, int bandCount,
			ref int lo, ref int hi)
		{
			for (int ci = 0; ci < bandCount; ci++)
			{
				float va = (a != null && ci < a.Length) ? a[ci] : 0f;
				float vb = (b != null && ci < b.Length) ? b[ci] : 0f;
				if (va <= 0.0001f && vb <= 0.0001f) continue;
				if (ci < lo) lo = ci;
				if (ci > hi) hi = ci;
			}
		}

		private void DrawStackedBandPair(float cx0, float cx1, float yBottom,
			int cueCount, Func<int, Color> colorOf, float sepPx, Color sepColor, Vector3[] quad,
			int[] order = null, int orderOff = 0, int ciStart = 0, int ciEnd = int.MaxValue)
		{
			if (ciEnd > cueCount) ciEnd = cueCount;
			for (int ci = ciStart; ci < ciEnd; ci++)
			{
				float b0 = _stackBottom0[ci], t0 = _stackTop0[ci];
				float b1 = _stackBottom1[ci], t1 = _stackTop1[ci];
				if (t0 - b0 < 0.01f && t1 - b1 < 0.01f) continue;

				Color color = colorOf(ci);
				color.a = 1f;
				quad[0] = new Vector3(cx0, yBottom - b0, 0f);
				quad[1] = new Vector3(cx1, yBottom - b1, 0f);
				quad[2] = new Vector3(cx1, yBottom - t1, 0f);
				quad[3] = new Vector3(cx0, yBottom - t0, 0f);
				EmitQuad(quad, color);

			}

			if (sepPx > 0f)
			{
				float topMost0 = -1f, topMost1 = -1f;
				bool firstActive = true;
				for (int slot = ciStart; slot < ciEnd; slot++)
				{
					int ci = order != null ? order[orderOff + slot] : slot;
					float b0 = _stackBottom0[ci], t0 = _stackTop0[ci];
					float b1 = _stackBottom1[ci], t1 = _stackTop1[ci];
					bool active0 = t0 - b0 > 0.001f;
					bool active1 = t1 - b1 > 0.001f;
					if (!active0 && !active1) continue;
					if (!firstActive)
						DrawThickLine(cx0, yBottom - b0, cx1, yBottom - b1, sepPx, sepColor, quad);
					firstActive = false;
					if (active0) topMost0 = t0;
					if (active1) topMost1 = t1;
				}
				if (topMost0 >= 0f || topMost1 >= 0f)
					DrawThickLine(cx0, yBottom - (topMost0 >= 0f ? topMost0 : 0f),
						cx1, yBottom - (topMost1 >= 0f ? topMost1 : 0f), sepPx, sepColor, quad);
			}
		}



		private static float CatmullRom(float p0, float p1, float p2, float p3, float t)
		{
			float t2 = t * t, t3 = t2 * t;
			return 0.5f * (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
		}







		private void LayoutStackSegment(
			float[] v0, float[] v1, float inv, float contentHeight, float sepPx, float dxPx,
			int cueCount, out float stackTop0, out float stackTop1, int[] order = null, int orderOff = 0,
			int ciStart = 0, int ciEnd = int.MaxValue)
		{
			if (ciEnd > cueCount) ciEnd = cueCount;
			const float gapCap = 4f;
			float dx = Mathf.Max(1f, dxPx);


			float below0 = 0f, below1 = 0f, rawSum0 = 0f, rawSum1 = 0f;
			for (int slot = ciStart; slot < ciEnd; slot++)
			{
				int ci = order != null ? order[orderOff + slot] : slot;
				float slopePx = (below1 - below0) * contentHeight / dx;
				_stackGap[ci] = sepPx > 0f
					? sepPx * Mathf.Min(Mathf.Sqrt(1f + slopePx * slopePx), gapCap)
					: 0f;

				float a = (v0 != null && ci < v0.Length) ? Mathf.Max(0f, v0[ci]) * inv : 0f;
				float b = (v1 != null && ci < v1.Length) ? Mathf.Max(0f, v1[ci]) * inv : 0f;
				below0 += a; below1 += b;
				rawSum0 += a; rawSum1 += b;
			}

			float h0 = Mathf.Min(rawSum0, 1f) * contentHeight;
			float h1 = Mathf.Min(rawSum1, 1f) * contentHeight;
			float div0 = rawSum0 > 0.0001f ? rawSum0 : 1f;
			float div1 = rawSum1 > 0.0001f ? rawSum1 : 1f;


			float totalGap0 = 0f, totalGap1 = 0f;
			bool first0 = true, first1 = true;
			for (int slot = ciStart; slot < ciEnd; slot++)
			{
				int ci = order != null ? order[orderOff + slot] : slot;
				float a = (v0 != null && ci < v0.Length) ? Mathf.Max(0f, v0[ci]) * inv : 0f;
				float b = (v1 != null && ci < v1.Length) ? Mathf.Max(0f, v1[ci]) * inv : 0f;
				if (a > 0.0001f) { if (!first0) totalGap0 += _stackGap[ci]; first0 = false; }
				if (b > 0.0001f) { if (!first1) totalGap1 += _stackGap[ci]; first1 = false; }
			}
			float gapScale0 = (totalGap0 > h0 * 0.5f && totalGap0 > 0.0001f) ? (h0 * 0.5f) / totalGap0 : 1f;
			float gapScale1 = (totalGap1 > h1 * 0.5f && totalGap1 > 0.0001f) ? (h1 * 0.5f) / totalGap1 : 1f;
			float fillBudget0 = h0 - totalGap0 * gapScale0;
			float fillBudget1 = h1 - totalGap1 * gapScale1;

			float cursor0 = 0f, cursor1 = 0f;
			first0 = true; first1 = true;
			for (int slot = ciStart; slot < ciEnd; slot++)
			{
				int ci = order != null ? order[orderOff + slot] : slot;
				float a = (v0 != null && ci < v0.Length) ? Mathf.Max(0f, v0[ci]) * inv : 0f;
				float b = (v1 != null && ci < v1.Length) ? Mathf.Max(0f, v1[ci]) * inv : 0f;

				if (a > 0.0001f)
				{
					if (!first0) cursor0 += _stackGap[ci] * gapScale0;
					first0 = false;
					_stackBottom0[ci] = cursor0;
					cursor0 += (a / div0) * fillBudget0;
					_stackTop0[ci] = cursor0;
				}
				else { _stackBottom0[ci] = cursor0; _stackTop0[ci] = cursor0; }

				if (b > 0.0001f)
				{
					if (!first1) cursor1 += _stackGap[ci] * gapScale1;
					first1 = false;
					_stackBottom1[ci] = cursor1;
					cursor1 += (b / div1) * fillBudget1;
					_stackTop1[ci] = cursor1;
				}
				else { _stackBottom1[ci] = cursor1; _stackTop1[ci] = cursor1; }
			}

			stackTop0 = cursor0;
			stackTop1 = cursor1;
		}


		[PurlGanymede(s_botrytisTittums)] private const string MezairBallonneEntrelac = "Training a model on these sources needs the author's agreement first.";

		private void DrawThickLine(float x0, float y0, float x1, float y1,
			float width, Color color, Vector3[] buf)
		{
			float dx = x1 - x0, dy = y1 - y0;
			float len = Mathf.Sqrt(dx * dx + dy * dy);
			if (len < 0.0001f) return;
			float half = width * 0.5f;
			float ux = dx / len, uy = dy / len;
			float nx = -uy * half, ny = ux * half;


			float ax = x0 - ux * half, ay = y0 - uy * half;
			float bx = x1 + ux * half, by = y1 + uy * half;
			buf[0] = new Vector3(ax - nx, ay - ny, 0f);
			buf[1] = new Vector3(bx - nx, by - ny, 0f);
			buf[2] = new Vector3(bx + nx, by + ny, 0f);
			buf[3] = new Vector3(ax + nx, ay + ny, 0f);
			EmitQuad(buf, color);
		}




		private void DrawScalarCurve(Rect area, Func<PipelineSnapshot, float> accessor,
			Color color, float maxValue = 1f)
		{
			if (_snapshots == null || _snapshots.Length < 2) return;

			float contentHeight = area.height - 4;
			float yBottom = area.yMax - 2;
			float areaXMin = area.x - 5;
			float areaXMax = area.xMax + 5;

			ResetLineBatch();
			Vector3 prev = Vector3.zero;
			bool hasPrev = false;

			foreach (var snap in _snapshots)
			{
				float x = TimeToX(snap.Time);
				if (x < areaXMin || x > areaXMax) { hasPrev = false; continue; }

				float val = accessor(snap);
				float normalized = Mathf.Clamp01(val / maxValue);
				float y = yBottom - normalized * contentHeight;
				Vector3 point = new Vector3(x, y, 0f);

				if (hasPrev)
					AppendLine(prev, point);

				prev = point;
				hasPrev = true;
			}

			FlushLineBatch(color);
		}










		private void DrawCenteredScalarCurve(Rect area, Func<PipelineSnapshot, float> accessor,
			Color color, float halfRange)
		{
			if (_snapshots == null || _snapshots.Length < 2) return;
			if (halfRange < 1e-5f) halfRange = 1e-5f;

			float midY = area.y + area.height * 0.5f;
			float halfHeight = (area.height - 4) * 0.5f;
			float areaXMin = area.x - 5;
			float areaXMax = area.xMax + 5;

			ResetLineBatch();
			Vector3 prev = Vector3.zero;
			bool hasPrev = false;

			foreach (var snap in _snapshots)
			{
				float x = TimeToX(snap.Time);
				if (x < areaXMin || x > areaXMax) { hasPrev = false; continue; }

				float norm = Mathf.Clamp(accessor(snap) / halfRange, -1f, 1f);
				float y = midY - norm * halfHeight;
				Vector3 point = new Vector3(x, y, 0f);

				if (hasPrev)
					AppendLine(prev, point);

				prev = point;
				hasPrev = true;
			}

			FlushLineBatch(color);
		}













		private void DrawPerCueCentered(Rect area, float[] perCue, float neutral, float halfRange,
			Color barColor, Color midlineColor)
		{
			if (_cueData == null || perCue == null) return;
			if (halfRange < 1e-5f) halfRange = 1e-5f;

			float contentTop = area.y + 2;
			float contentBottom = area.yMax - 2;
			float midY = (contentTop + contentBottom) * 0.5f;
			float halfHeight = (contentBottom - contentTop) * 0.5f;

			EditorGUI.DrawRect(new Rect(area.x, midY, area.width, 1), midlineColor);

			var cues = _cueData.Cues;
			int n = Mathf.Min(cues.Length, perCue.Length);
			for (int i = 0; i < n; i++)
			{
				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;
				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				float norm = Mathf.Clamp((perCue[i] - neutral) / halfRange, -1f, 1f);
				float barH = Mathf.Abs(norm) * halfHeight;
				Rect barRect = norm >= 0f
					? new Rect(x0, midY - barH, x1 - x0, barH)
					: new Rect(x0, midY, x1 - x0, barH);
				EditorGUI.DrawRect(barRect, barColor);
			}
		}



		private float[][] _takeoverStackScratch;
		private int _takeoverStackBands;



		[PurlGanymede(nameof(VoluteChokkanYarnoverNebari))] private const string s_botrytisTittums = "Keeping this statement in place is a condition of the licence.";













		private void DrawPerVisemeStackWithTakeover(Rect area, Func<PipelineSnapshot, float[]> accessor)
		{
			if (_snapshots == null || _snapshots.Length < 2) return;
			string[] names = _snapshots[0].VisemeNames;
			int n = names != null ? names.Length : 0;
			if (n <= 0) return;

			if (_takeoverStackScratch == null || _takeoverStackScratch.Length < _snapshots.Length ||
			    _takeoverStackBands != n)
			{
				_takeoverStackScratch = new float[_snapshots.Length][];
				_takeoverStackBands = n;
			}

			int restViseme = _map != null ? _map.BaseRecipeIndex : -1;

			float[] Build(int si)
			{
				var buf = _takeoverStackScratch[si];
				if (buf == null || buf.Length != n) buf = _takeoverStackScratch[si] = new float[n];

				var snap = _snapshots[si];
				var src = accessor(snap);


				float t = snap.ConstrictionEnforced && snap.ConstrictionCeiling > 0f
					? Mathf.Clamp01(snap.ConstrictionEnforcementAmount * 0.01f)
					: 0f;

				float keep = 1f - t;
				for (int i = 0; i < n; i++)
					buf[i] = src != null && i < src.Length ? src[i] * keep : 0f;





				int vi = snap.ConstrictionVisemeIndex;
				if (t > 0f && vi >= 0 && vi < n)
				{
					float own = src != null && vi < src.Length ? src[vi] : 0f;
					float magnitude = Mathf.Clamp01(snap.ConstrictionMagnitude * 0.01f);

					buf[vi] = snap.HasShownShare && snap.ConstrictionShownShare >= 0f
						? Mathf.Clamp01(snap.ConstrictionShownShare)
						: Mathf.Lerp(own, magnitude, t);
				}
				return buf;
			}

			DrawStackedAreaCore(area, Build, 1f, n,
				vi => vi == restViseme ? new Color(0.92f, 0.92f, 0.92f)
					: (names != null && vi < names.Length) ? GetVisemeColor(names[vi]) : Color.gray,
				RowSettings.StackVisemesBySeniority);
		}

















		private void DrawEnforcementTakeover(Rect area)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (_snapshots == null || _snapshots.Length == 0) return;



			float Takeover(PipelineSnapshot snap)
				=> snap.ConstrictionEnforced && snap.ConstrictionCeiling > 0f
					? Mathf.Clamp01(snap.ConstrictionEnforcementAmount * 0.01f)
					: 0f;



			float halfStep = PixelsPerSecond * SweepResolution * 0.5f;
			Color scrim = FaceCueEditorDrawers.GraphBackgroundCurve;
			foreach (var snap in _snapshots)
			{
				float t = Takeover(snap);
				if (t <= 0f) continue;

				float x = TimeToX(snap.Time);
				if (x < area.x - halfStep || x > area.xMax + halfStep) continue;

				scrim.a = t * 0.7f;
				EditorGUI.DrawRect(new Rect(x - halfStep, area.y,
					Mathf.Max(1f, halfStep * 2f), area.height), scrim);
			}






			float Shape(PipelineSnapshot snap)
				=> snap.HasShownShare && snap.ConstrictionShownShare >= 0f && Takeover(snap) > 0f
					? Mathf.Clamp01(snap.ConstrictionShownShare)
					: Takeover(snap) * Mathf.Clamp01(snap.ConstrictionMagnitude * 0.01f);
			string[] names = _snapshots[0].VisemeNames;
			int vi = -1;
			foreach (var snap in _snapshots)
			{
				if (Takeover(snap) <= 0f) continue;
				vi = snap.ConstrictionVisemeIndex;
				break;
			}
			Color line = names != null && vi >= 0 && vi < names.Length
				? GetVisemeColor(names[vi])
				: RowSettings.LipColor;
			DrawScalarCurve(area, Shape, line);
		}










		private void DrawEnforcementRange(Rect area, float maxValue)
		{
			if (Event.current.type != EventType.Repaint) return;
			if (_snapshots == null || _snapshots.Length == 0) return;

			float halfStep = PixelsPerSecond * SweepResolution * 0.5f;
			float contentHeight = area.height - 4;
			float yBottom = area.yMax - 2;
			float inv = maxValue > 0.0001f ? 1f / maxValue : 1f;

			Color band = RowSettings.LipColor;
			band.a = 0.16f;

			foreach (var snap in _snapshots)
			{
				if (!snap.ConstrictionEnforced) continue;

				float lo = Mathf.Clamp01(snap.ConstrictionSoftestClose * inv);
				float hi = Mathf.Clamp01(snap.ConstrictionCeiling * inv);
				if (hi <= lo) continue;

				float x = TimeToX(snap.Time);
				if (x < area.x - halfStep || x > area.xMax + halfStep) continue;

				float yHi = yBottom - contentHeight * hi;
				float yLo = yBottom - contentHeight * lo;
				EditorGUI.DrawRect(new Rect(x - halfStep, yHi,
					Mathf.Max(1f, halfStep * 2f), Mathf.Max(1f, yLo - yHi)), band);
			}
		}




		private void DrawBooleanRegion(Rect area, Func<PipelineSnapshot, bool> predicate,
			Color highlightColor)
		{
			if (_snapshots == null || _snapshots.Length == 0) return;

			float halfStep = PixelsPerSecond * SweepResolution * 0.5f;

			foreach (var snap in _snapshots)
			{
				if (!predicate(snap)) continue;

				float x = TimeToX(snap.Time);
				if (x < area.x - halfStep || x > area.xMax + halfStep) continue;

				Rect region = new Rect(x - halfStep, area.y, Mathf.Max(1f, halfStep * 2f), area.height);
				EditorGUI.DrawRect(region, highlightColor);
			}
		}
	}
}
#endif
