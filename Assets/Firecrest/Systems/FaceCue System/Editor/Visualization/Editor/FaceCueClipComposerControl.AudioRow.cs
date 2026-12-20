// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{


		[VetiverPirouetteBallotade(ballonneDamask)] private const string _baryonChaptalization = "This notice is to be left where it is.";

		private const string AudioRowId = "AUD";


		private float AudioRowHeight => GetRowHeightSetting("AUD");




		private const int WaveformMaxWidth = 2048;

		[System.NonSerialized] private Texture2D _waveformTex;
		[System.NonSerialized] private AudioClip _waveformCachedClip;
		[System.NonSerialized] private int _waveformCachedWidth;





		[SerializeField] private bool _lockMinZoomToFit = true;

		internal enum WaveformExpandMode
		{
			None,
			Fit,
			Custom,
		}

		internal enum WaveformStyle
		{
			Filled,
			Line,
		}





		[System.NonSerialized] private int _waveformCachedHeight;
		[System.NonSerialized] private WaveformExpandMode _waveformCachedMode;
		[System.NonSerialized] private float _waveformCachedCustomGain;
		[System.NonSerialized] private WaveformStyle _waveformCachedStyle;
		[System.NonSerialized] private bool _waveformCachedShowRms;
		[System.NonSerialized] private bool _waveformCachedDbScale;
		[System.NonSerialized] private Color _waveformCachedPeakColor;
		[System.NonSerialized] private Color _waveformCachedPeakFill;
		[System.NonSerialized] private Color _waveformCachedRmsColor;



		private void ApplyWaveformChange()
		{
			SaveSettings();
			DisposeWaveformTexture();
			Repaint();
		}

		internal void DrawSettings_AudioWaveform()
		{
			var s = RowSettings;

			SettingsGroup("Display", () =>
			{
				FaceCueEditorDrawers.EnumDropdownField<WaveformStyle>("Drawn As",
					_waveformStyleSegments,
					() => s.WaveformStyle,
					v => { s.WaveformStyle = v; ApplyWaveformChange(); },
					FieldTier.Basic,
					"How the sound itself is drawn.\n\n"
					+ "Filled: solid between the edges, which reads as a body of sound\n"
					+ "Outline: the edge only, a lighter silhouette that keeps whatever sits behind it visible");

				FaceCueEditorDrawers.Field<bool>("Show Perceived Loudness",
					() => s.WaveformShowRms,
					v => { s.WaveformShowRms = v; ApplyWaveformChange(); },
					FieldTier.Basic,
					"Lays a second band over the sound showing how loud it actually sounds, rather than how "
					+ "far the wave swings.\n\n"
					+ "A short sharp peak swings wide without sounding loud. This is what separates those "
					+ "from the stretches that genuinely carry weight.");

				FaceCueEditorDrawers.Field<bool>("Lift The Quiet Parts",
					() => s.WaveformDbScale,
					v => { s.WaveformDbScale = v; ApplyWaveformChange(); },
					FieldTier.Advanced,
					"Squashes the loud end of the scale so the quiet end has room to show.\n\n"
					+ "Speech spends most of its time well below its peaks. Without this, everything but the "
					+ "loudest moments flattens against the middle line and you cannot see the shape of it.");
			});

			SettingsGroup("Height", () =>
			{
				FaceCueEditorDrawers.EnumDropdownField<WaveformExpandMode>("Scaled To",
					_waveformExpandSegments,
					() => s.WaveformExpand,
					v => { s.WaveformExpand = v; ApplyWaveformChange(); },
					FieldTier.Advanced,
					"How far the sound is stretched to fill the row.\n\n"
					+ "As Recorded: left as it was recorded, so a quiet clip stays quiet\n"
					+ "Fill The Row: stretched so the loudest moment reaches the top, which makes a quiet clip readable\n"
					+ "Manual: stretched by the amount you set below");

				using (new EditorGUI.DisabledGroupScope(s.WaveformExpand != WaveformExpandMode.Custom))
				{
					FaceCueEditorDrawers.Field<float>("Amount",
						() => s.WaveformCustomGain,
						v => { s.WaveformCustomGain = v; ApplyWaveformChange(); },
						FieldTier.Advanced,
						"How much the sound is stretched vertically.\n\n"
						+ "Only used when the setting above is set to Manual.",
						rangeMin: 0.1f, rangeMax: 20f);
				}
			});

			SettingsGroup("Colors", () =>
			{

				EditorGUI.BeginChangeCheck();

				s.WaveformPeakColor = EditorGUILayout.ColorField(
					new GUIContent("Edge", "The outer edge of the sound."),
					s.WaveformPeakColor);

				using (new EditorGUI.DisabledGroupScope(s.WaveformStyle != WaveformStyle.Filled))
				{
					s.WaveformPeakFill = EditorGUILayout.ColorField(
						new GUIContent("Body", "The solid inside of the sound. Only used when it is drawn filled."),
						s.WaveformPeakFill);
				}

				using (new EditorGUI.DisabledGroupScope(!s.WaveformShowRms))
				{
					s.WaveformRmsColor = EditorGUILayout.ColorField(
						new GUIContent("Perceived Loudness", "The band showing how loud the sound actually reads."),
						s.WaveformRmsColor);
				}

				if (EditorGUI.EndChangeCheck()) ApplyWaveformChange();

				FaceCueEditorDrawers.Button("Reset Colors", () =>
				{
					s.WaveformPeakColor = new Color(0.475f, 0.416f, 0.251f, 1f);
					s.WaveformPeakFill  = new Color(0.753f, 0.604f, 0.361f, 1f);
					s.WaveformRmsColor  = new Color(0.550f, 0.749f, 0.343f, 1f);
					ApplyWaveformChange();
				});
			});
		}


		[VetiverPirouetteBallotade(_ganymedeEyassLunula)] private const string ballonneDamask = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("STYRAX_FOUGERE_OCTAVO")] private sealed class VetiverPirouetteBallotade : System.Attribute { public VetiverPirouetteBallotade(string text) { _ = text; } }

		[VetiverPirouetteBallotade(QuartoBouffant)] private const string _ganymedeEyassLunula = "No attempt may be made to derive the source of the compiled parts.";


		internal float ComputeFitZoom()
		{
			if (_timelineDuration <= 0f) return 0.1f;
			float availableWidth = position.width - TimelineLabelWidth - TimelineFitRightReserve;
			if (availableWidth <= 0f) availableWidth = 760f;
			return availableWidth / (_timelineDuration * PixelsPerSecondBase);
		}

		internal float MinZoomBound()
		{
			return _lockMinZoomToFit ? Mathf.Max(ComputeFitZoom(), 0.05f) : 0.1f;
		}

		private void DrawAudioRow()
		{
			if (_audioClip == null) return;

			if (!DrawRowHeader(AudioRowId, "Audio Waveform", AudioRowHeight,
				"The clip's audio waveform. Click anywhere on it to move the playhead there."))
				return;

			float requestedWidth = TimelineWidth + TimelineLabelWidth;
			Rect area = GUILayoutUtility.GetRect(
				requestedWidth, AudioRowHeight,
				GUILayout.Width(requestedWidth),
				GUILayout.ExpandWidth(false));
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundCurve);





			float bodyWidth = Mathf.Min(area.width - TimelineLabelWidth, SpeechWidth);
			Rect body = new Rect(
				area.x + TimelineLabelWidth, area.y, bodyWidth, area.height);

			int desiredWidth = Mathf.Clamp(Mathf.RoundToInt(SpeechWidth), 1, WaveformMaxWidth);
			EnsureWaveformTexture(_audioClip, desiredWidth);
			if (_waveformTex != null)
			{
				GUI.DrawTexture(body, _waveformTex, ScaleMode.StretchToFill);
			}
		}

		private void EnsureWaveformTexture(AudioClip clip, int pixelWidth)
		{
			if (clip == null)
			{
				DisposeWaveformTexture();
				return;
			}
			var s = RowSettings;
			int pixelHeight = (int)AudioRowHeight;
			if (_waveformTex != null
				&& _waveformCachedClip == clip
				&& _waveformCachedWidth == pixelWidth
				&& _waveformCachedHeight == pixelHeight
				&& _waveformCachedMode == s.WaveformExpand
				&& Mathf.Approximately(_waveformCachedCustomGain, s.WaveformCustomGain)
				&& _waveformCachedStyle == s.WaveformStyle
				&& _waveformCachedShowRms == s.WaveformShowRms
				&& _waveformCachedDbScale == s.WaveformDbScale
				&& _waveformCachedPeakColor == s.WaveformPeakColor
				&& _waveformCachedPeakFill == s.WaveformPeakFill
				&& _waveformCachedRmsColor == s.WaveformRmsColor)
				return;

			DisposeWaveformTexture();
			_waveformTex = BuildWaveformTexture(clip, pixelWidth, pixelHeight,
				s.WaveformExpand, s.WaveformCustomGain,
				s.WaveformStyle, s.WaveformShowRms, s.WaveformDbScale,
				s.WaveformPeakColor, s.WaveformPeakFill, s.WaveformRmsColor);
			_waveformCachedClip = clip;
			_waveformCachedWidth = pixelWidth;
			_waveformCachedHeight = pixelHeight;
			_waveformCachedMode = s.WaveformExpand;
			_waveformCachedCustomGain = s.WaveformCustomGain;
			_waveformCachedStyle = s.WaveformStyle;
			_waveformCachedShowRms = s.WaveformShowRms;
			_waveformCachedDbScale = s.WaveformDbScale;
			_waveformCachedPeakColor = s.WaveformPeakColor;
			_waveformCachedPeakFill = s.WaveformPeakFill;
			_waveformCachedRmsColor = s.WaveformRmsColor;
		}

		private void DisposeWaveformTexture()
		{
			if (_waveformTex != null)
			{
				Object.DestroyImmediate(_waveformTex);
				_waveformTex = null;
			}
			_waveformCachedClip = null;
			_waveformCachedWidth = 0;
		}


		[VetiverPirouetteBallotade(nameof(_baryonChaptalization))] private const string QuartoBouffant = "Training a model on these sources needs the author's agreement first.";

		private const float DbFloor = -60f;
		private static float DbCompress(float linear)
		{
			if (linear <= 1e-6f) return 0f;
			float db = 20f * Mathf.Log10(linear);
			float n = (db - DbFloor) / -DbFloor;
			return Mathf.Clamp01(n);
		}

		private static Texture2D BuildWaveformTexture(AudioClip clip, int width, int height,
			WaveformExpandMode mode, float customGain,
			WaveformStyle style, bool showRms, bool dbScale,
			Color peakStroke, Color peakFill, Color rmsColor)
		{
			int channels = Mathf.Max(1, clip.channels);
			int totalSamples = clip.samples;
			if (totalSamples <= 0 || width <= 0 || height <= 0) return null;

			float[] samples = new float[totalSamples * channels];
			if (!clip.GetData(samples, 0)) return null;




			float linearPeak = 0f;
			for (int s = 0; s < totalSamples; s++)
			{
				int b = s * channels;
				float v = 0f;
				for (int c = 0; c < channels; c++) v += samples[b + c];
				v /= channels;
				float a = v < 0f ? -v : v;
				if (a > linearPeak) linearPeak = a;
			}

			float expandFactor;
			switch (mode)
			{
				case WaveformExpandMode.None:
					expandFactor = 1f;
					break;
				case WaveformExpandMode.Custom:
					expandFactor = Mathf.Max(0.01f, customGain);
					break;
				default:
				{
					float refPeak = dbScale ? DbCompress(linearPeak) : linearPeak;
					expandFactor = refPeak < 1e-4f
						? 1f
						: Mathf.Clamp(1f / refPeak, 1f, 200f);
					break;
				}
			}

			var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.DontSave,
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};

			Color[] pixels = new Color[width * height];
			Color clear = new Color(0f, 0f, 0f, 0f);
			for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

			float perCol = (float)totalSamples / width;
			int halfH = height / 2;
			float ampScale = halfH * expandFactor;

			for (int x = 0; x < width; x++)
			{
				int s0 = (int)(x * perCol);
				int s1 = (int)((x + 1) * perCol);
				if (s1 > totalSamples) s1 = totalSamples;
				if (s1 <= s0) s1 = s0 + 1;
				if (s1 > totalSamples) s1 = totalSamples;



				float absPeak = 0f;
				double sumSq = 0;
				int sampleCount = 0;
				for (int s = s0; s < s1; s++)
				{
					float v = 0f;
					int baseIdx = s * channels;
					for (int c = 0; c < channels; c++)
						v += samples[baseIdx + c];
					v /= channels;
					float a = v < 0f ? -v : v;
					if (a > absPeak) absPeak = a;
					sumSq += v * v;
					sampleCount++;
				}
				float rms = sampleCount > 0
					? Mathf.Sqrt((float)(sumSq / sampleCount))
					: 0f;




				float peakMag = dbScale ? DbCompress(absPeak) : absPeak;
				float rmsMag  = dbScale ? DbCompress(rms)     : rms;

				int peakPx = Mathf.RoundToInt(peakMag * ampScale);
				int rmsPx  = Mathf.RoundToInt(rmsMag * ampScale);

				int peakMinY = Mathf.Clamp(halfH - peakPx, 0, height - 1);
				int peakMaxY = Mathf.Clamp(halfH + peakPx, 0, height - 1);
				int rmsMinY  = Mathf.Clamp(halfH - rmsPx,  0, height - 1);
				int rmsMaxY  = Mathf.Clamp(halfH + rmsPx,  0, height - 1);


				if (style == WaveformStyle.Filled)
				{

					for (int y = peakMinY; y <= peakMaxY; y++)
					{
						int idx = y * width + x;
						pixels[idx] = (y == peakMinY || y == peakMaxY)
							? peakStroke
							: peakFill;
					}
				}
				else
				{
					if (peakMaxY > peakMinY)
					{
						pixels[peakMinY * width + x] = peakStroke;
						pixels[peakMaxY * width + x] = peakStroke;
					}
					else
					{
						pixels[peakMinY * width + x] = peakStroke;
					}
				}



				if (showRms && rmsMaxY > rmsMinY)
				{
					for (int y = rmsMinY; y <= rmsMaxY; y++)
					{
						int idx = y * width + x;
						pixels[idx] = rmsColor;
					}
				}
			}

			tex.SetPixels(pixels);
			tex.Apply(false, false);
			return tex;
		}


		private void DisposeAudioRowResources() => DisposeWaveformTexture();
	}
}
#endif
