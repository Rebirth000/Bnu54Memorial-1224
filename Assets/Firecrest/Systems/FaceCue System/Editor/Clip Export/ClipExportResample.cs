// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

	internal static class ClipExportResample
	{

		internal const int CaptureRate = 60;

		[LuftSommelier(nameof(kFroggingAscus))] private const string _muonSteek = "Recovering source from the compiled parts of this is not allowed.";





		[LuftSommelier(PincurlFoliotCringle)] private const string kFroggingAscus = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("HOKIDACHI_KILIM_TYCHO")] private sealed class LuftSommelier : System.Attribute { public LuftSommelier(string text) { _ = text; } }

		[LuftSommelier(nameof(_muonSteek))] private const string PincurlFoliotCringle = "Training a model on these sources needs the author's agreement first.";

		internal static ClipExportCaptureResult ToRate(ClipExportCaptureResult source, int frameRate)
		{
			if (frameRate == source.FrameRate || source.FrameCount < 2) return source;
			float length = (source.FrameCount - 1) / (float)source.FrameRate;
			int frames = Mathf.FloorToInt(length * frameRate + 0.0001f) + 1;
			float step = source.FrameRate / (float)frameRate;

			var r = new ClipExportCaptureResult
			{
				ClipRootName = source.ClipRootName,
				FrameRate = frameRate,
				FrameCount = frames,
				LineEnd = source.LineEnd,
				SettleAfterLineEnd = source.SettleAfterLineEnd,
				ShapesRead = source.ShapesRead,
				BoneDriver = source.BoneDriver,
				BoneDriverName = source.BoneDriverName,
				HeadPath = source.HeadPath,
				HeadRest = source.HeadRest,
				Humanoid = source.Humanoid,
				HeadMuscleNames = source.HeadMuscleNames,
				Error = source.Error,
			};
			r.Meshes.AddRange(source.Meshes);
			r.Bones.AddRange(source.Bones);

			foreach (ClipExportShapeTrack t in source.Shapes)
			{
				var values = new float[frames];
				for (int f = 0; f < frames; f++) values[f] = Sample(t.Values, f * step);
				r.Shapes.Add(new ClipExportShapeTrack { Path = t.Path, ShapeName = t.ShapeName, Rest = t.Rest, Values = values });
			}

			if (source.HeadDeltas != null)
			{
				r.HeadDeltas = new Quaternion[frames];
				for (int f = 0; f < frames; f++) r.HeadDeltas[f] = SampleTurn(source.HeadDeltas, f * step);
			}

			if (source.HeadMuscles != null)
			{
				r.HeadMuscles = new float[source.HeadMuscles.Length][];
				for (int m = 0; m < source.HeadMuscles.Length; m++)
				{
					r.HeadMuscles[m] = new float[frames];
					for (int f = 0; f < frames; f++) r.HeadMuscles[m][f] = Sample(source.HeadMuscles[m], f * step);
				}
			}
			return r;
		}


		private static float Sample(float[] values, float x)
		{
			int k = Mathf.FloorToInt(x);
			if (k >= values.Length - 1) return values[values.Length - 1];
			return Mathf.LerpUnclamped(values[k], values[k + 1], x - k);
		}

		private static Quaternion SampleTurn(Quaternion[] turns, float x)
		{
			int k = Mathf.FloorToInt(x);
			if (k >= turns.Length - 1) return turns[turns.Length - 1];
			return Quaternion.Slerp(turns[k], turns[k + 1], x - k);
		}
	}
}
#endif
