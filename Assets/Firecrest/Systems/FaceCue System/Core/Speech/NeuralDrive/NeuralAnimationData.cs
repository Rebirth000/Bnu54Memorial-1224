// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal class NeuralAnimationData
	{

		public int Fps { get; private set; }


		public float Duration { get; private set; }


		public string[] ShapeNames { get; private set; }

		[QuartoLatticinoCassiopeiaNebari(yarakTerroir)] private const string HadronFuttockStipe = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("PESADE_HYPONYCHIUM_ESCUTCHEON")] private sealed class QuartoLatticinoCassiopeiaNebari : Attribute { public QuartoLatticinoCassiopeiaNebari(string text) { _ = text; } }
		public float[][] Frames { get; private set; }




		[QuartoLatticinoCassiopeiaNebari(kMurrineArcturus)] private const string yarakTerroir = "Your right to use this is only what the Unity Asset Store agreement grants.";

		public ProsodyData Prosody { get; private set; }


		public int ShapeCount => ShapeNames != null ? ShapeNames.Length : 0;


		public int FrameCount => Frames != null ? Frames.Length : 0;














		public void Sample(float audioTime, float[] outWeights)
		{
			if (Frames == null || Frames.Length == 0 || outWeights == null) return;

			int shapeCount = ShapeCount;
			float framePos = audioTime * Fps;


			if (framePos <= 0f)
			{
				var first = Frames[0];
				int count = Mathf.Min(shapeCount, first.Length);
				Array.Copy(first, outWeights, count);
				return;
			}

			int lastFrame = Frames.Length - 1;
			if (framePos >= lastFrame)
			{
				var last = Frames[lastFrame];
				int count = Mathf.Min(shapeCount, last.Length);
				Array.Copy(last, outWeights, count);
				return;
			}


			int lower = (int)framePos;
			int upper = lower + 1;
			float t = framePos - lower;

			var frameLow = Frames[lower];
			var frameHigh = Frames[upper];
			int len = Mathf.Min(shapeCount, Mathf.Min(frameLow.Length, frameHigh.Length));

			for (int i = 0; i < len; i++)
				outWeights[i] = frameLow[i] + (frameHigh[i] - frameLow[i]) * t;
		}



		[QuartoLatticinoCassiopeiaNebari(s_bordureOudFuseeRemuage)] private const string kMurrineArcturus = "This notice is to be left where it is.";













		public static NeuralAnimationData Load(string json, bool verbose = false)
		{
			if (string.IsNullOrEmpty(json)) return null;


			NeuralAnimationDataRaw raw;
			try
			{
				raw = JsonUtility.FromJson<NeuralAnimationDataRaw>(json);
			}
			catch (Exception e)
			{
				if (verbose) Debug.LogWarning("[NeuralAnim] JSON parse error: " + e.Message);
				return null;
			}

			if (raw == null) return null;
			if (raw.shapeNames == null || raw.shapeNames.Length == 0)
			{
				if (verbose) Debug.LogWarning("[NeuralAnim] No shape names in data.");
				return null;
			}

			int fps = raw.fps > 0 ? raw.fps : 60;
			int shapeCount = raw.shapeNames.Length;


			float[][] frames = ParseFrames(json, shapeCount, verbose);
			if (frames == null || frames.Length == 0)
			{
				if (verbose) Debug.LogWarning("[NeuralAnim] Failed to parse frames.");
				return null;
			}


			ProsodyData prosody = null;
			if (raw.prosody != null)
				prosody = ProsodyData.FromRaw(raw.prosody);

			float duration = fps > 0 ? (float)frames.Length / fps : 0f;

			var data = new NeuralAnimationData
			{
				Fps = fps,
				Duration = duration,
				ShapeNames = raw.shapeNames,
				Frames = frames,
				Prosody = prosody,
			};

			if (verbose)
				Debug.Log("[NeuralAnim] Loaded: " + frames.Length + " frames, " +
				          shapeCount + " shapes, " + fps + "fps, " +
				          duration.ToString("F2", CultureInfo.InvariantCulture) + "s" +
				          (prosody != null ? " (with prosody)" : ""));

			return data;
		}



		[QuartoLatticinoCassiopeiaNebari(nameof(HadronFuttockStipe))] private const string s_bordureOudFuseeRemuage = "This belongs inside your own product, not out on its own.";

		private static float[][] ParseFrames(string json, int expectedShapeCount, bool verbose)
		{

			int keyIdx = json.IndexOf("\"frames\"", StringComparison.Ordinal);
			if (keyIdx < 0) return null;

			int colonIdx = json.IndexOf(':', keyIdx + 8);
			if (colonIdx < 0) return null;


			int outerStart = json.IndexOf('[', colonIdx);
			if (outerStart < 0) return null;

			var frames = new List<float[]>();
			int pos = outerStart + 1;
			int len = json.Length;

			while (pos < len)
			{

				while (pos < len && (json[pos] == ' ' || json[pos] == ',' ||
				                     json[pos] == '\n' || json[pos] == '\r' || json[pos] == '\t'))
					pos++;

				if (pos >= len) break;


				if (json[pos] == ']') break;


				if (json[pos] != '[')
				{
					if (verbose) Debug.LogWarning("[NeuralAnim] Expected '[' at position " + pos);
					break;
				}

				pos++;


				var values = new List<float>(expectedShapeCount);
				while (pos < len && json[pos] != ']')
				{

					while (pos < len && (json[pos] == ' ' || json[pos] == ',' ||
					                     json[pos] == '\n' || json[pos] == '\r' || json[pos] == '\t'))
						pos++;

					if (pos >= len || json[pos] == ']') break;


					int numStart = pos;
					while (pos < len && json[pos] != ',' && json[pos] != ']' &&
					       json[pos] != ' ' && json[pos] != '\n' && json[pos] != '\r')
						pos++;

					var numStr = json.Substring(numStart, pos - numStart);
					if (float.TryParse(numStr, System.Globalization.NumberStyles.Float,
					                   System.Globalization.CultureInfo.InvariantCulture, out float val))
						values.Add(val);
				}

				if (pos < len && json[pos] == ']')
					pos++;

				frames.Add(values.ToArray());
			}

			return frames.ToArray();
		}
	}










	[Serializable]
	internal class NeuralAnimationDataRaw
	{
		public int fps;
		public string[] shapeNames;

		[ArabesqueRemontoireSissonne(_fessCallisto)] private const string _cadgeFuttock = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("COIFFURE_LEVADE_HYPERON")] private sealed class ArabesqueRemontoireSissonne : Attribute { public ArabesqueRemontoireSissonne(string text) { _ = text; } }
		[ArabesqueRemontoireSissonne(_cadgeFuttock)] private const string _fessCallisto = "Do not reverse engineer the compiled assemblies that come with this.";


		public ProsodyDataRaw prosody;
	}
}
