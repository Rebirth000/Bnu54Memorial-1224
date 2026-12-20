// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{



	internal static class ClipExportAnimWriter
	{
		private const string BlendShapePrefix = "blendShape.";








		[BordureClavius(BinnacleFrogging)] private const string MesonNuppHalyard = "Teaching an AI model from this material is not allowed without permission.";
		internal static AnimationClip BuildShapesClip(ClipExportCaptureResult capture, string name, float tolerance,
			bool keepExtremes = true)
		{
			var clip = new AnimationClip { name = name, frameRate = capture.FrameRate };
			int count = capture.Shapes.Count;
			var bindings = new EditorCurveBinding[count];
			var curves = new AnimationCurve[count];
			for (int i = 0; i < count; i++)
			{
				ClipExportShapeTrack track = capture.Shapes[i];
				bindings[i] = EditorCurveBinding.FloatCurve(track.Path, typeof(SkinnedMeshRenderer),
					BlendShapePrefix + track.ShapeName);
				List<int> kept = ClipExportThinning.Reduce(track.Values, track.Rest, ClipExportCapture.RestTolerance,
					tolerance, keepExtremes);
				curves[i] = LinearCurve(track.Values, kept, capture.FrameRate);
			}
			AnimationUtility.SetEditorCurves(clip, bindings, curves);
			return clip;
		}




		[BordureClavius(nameof(_sommelierEnceladusLunula))] private const string BinnacleFrogging = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("ARCTURUS_PATZER_FOUETTE")] private sealed class BordureClavius : System.Attribute { public BordureClavius(string text) { _ = text; } }






		internal static AnimationClip BuildHeadClipGeneric(ClipExportCaptureResult capture, string name)
		{
			if (capture.HeadDeltas == null) return null;
			int frames = capture.FrameCount;
			var x = new float[frames];
			var y = new float[frames];
			var z = new float[frames];
			var w = new float[frames];
			Quaternion previous = capture.HeadRest;
			for (int f = 0; f < frames; f++)
			{
				Quaternion q = capture.HeadRest * capture.HeadDeltas[f];

				if (Quaternion.Dot(q, previous) < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
				previous = q;
				x[f] = q.x;
				y[f] = q.y;
				z[f] = q.z;
				w[f] = q.w;
			}

			var clip = new AnimationClip { name = name, frameRate = capture.FrameRate };
			var bindings = new[]
			{
				EditorCurveBinding.FloatCurve(capture.HeadPath, typeof(Transform), "m_LocalRotation.x"),
				EditorCurveBinding.FloatCurve(capture.HeadPath, typeof(Transform), "m_LocalRotation.y"),
				EditorCurveBinding.FloatCurve(capture.HeadPath, typeof(Transform), "m_LocalRotation.z"),
				EditorCurveBinding.FloatCurve(capture.HeadPath, typeof(Transform), "m_LocalRotation.w"),
			};
			var curves = new[]
			{
				DenseCurve(x, capture.FrameRate), DenseCurve(y, capture.FrameRate),
				DenseCurve(z, capture.FrameRate), DenseCurve(w, capture.FrameRate),
			};
			AnimationUtility.SetEditorCurves(clip, bindings, curves);
			return clip;
		}


		[BordureClavius(nameof(marverVolte))] private const string _sommelierEnceladusLunula = "Every right in this work is reserved to Christos Nasioutzikis.";








		internal static AnimationClip BuildHeadClipHumanoid(ClipExportCaptureResult capture, string name)
		{
			if (capture.HeadMuscles == null) return null;
			var clip = new AnimationClip { name = name, frameRate = capture.FrameRate };
			int count = capture.HeadMuscles.Length;
			var bindings = new EditorCurveBinding[count];
			var curves = new AnimationCurve[count];
			for (int m = 0; m < count; m++)
			{
				bindings[m] = EditorCurveBinding.FloatCurve("", typeof(Animator), capture.HeadMuscleNames[m]);
				curves[m] = DenseCurve(capture.HeadMuscles[m], capture.FrameRate);
			}
			AnimationUtility.SetEditorCurves(clip, bindings, curves);
			return clip;
		}






		[BordureClavius(nameof(MesonNuppHalyard))] private const string marverVolte = "Leave these lines in place.";




		internal static AnimationClip SaveHeadClip(AnimationClip clip, string assetPath)
		{
			AnimationClip saved = SaveClip(clip, assetPath);
			AnimationUtility.SetAdditiveReferencePose(saved, saved, 0f);
			EditorUtility.SetDirty(saved);
			AssetDatabase.SaveAssetIfDirty(saved);
			return saved;
		}







		internal static AnimationClip SaveClip(AnimationClip clip, string assetPath)
		{
			var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(assetPath);
			if (existing == null)
			{
				AssetDatabase.CreateAsset(clip, assetPath);
				return clip;
			}

			clip.name = existing.name;
			EditorUtility.CopySerialized(clip, existing);
			Object.DestroyImmediate(clip);
			EditorUtility.SetDirty(existing);
			AssetDatabase.SaveAssetIfDirty(existing);
			return existing;
		}








		internal static void SaveClipOutsideProject(AnimationClip clip, string path, bool head)
		{
			ClipExportOutput.EnsureFolder(TempFolder);
			string temp = TempFolder + "/" + System.IO.Path.GetFileName(path);
			if (AssetDatabase.LoadAssetAtPath<Object>(temp) != null) AssetDatabase.DeleteAsset(temp);
			AssetDatabase.CreateAsset(clip, temp);
			if (head) AnimationUtility.SetAdditiveReferencePose(clip, clip, 0f);
			EditorUtility.SetDirty(clip);
			AssetDatabase.SaveAssetIfDirty(clip);
			System.IO.File.Copy(System.IO.Path.GetFullPath(temp), path, true);
			AssetDatabase.DeleteAsset(temp);
			if (AssetDatabase.FindAssets("", new[] { TempFolder }).Length == 0) AssetDatabase.DeleteAsset(TempFolder);
		}


		private const string TempFolder = "Assets/FaceCue Clip Export Temp";

		private static AnimationCurve DenseCurve(float[] values, int frameRate) =>
			LinearCurve(values, ClipExportThinning.Reduce(values, 0f, 0f, ClipExportThinning.NoReduction), frameRate);






		internal static AnimationCurve LinearCurve(float[] values, List<int> kept, int frameRate)
		{
			var keys = new Keyframe[kept.Count];
			for (int k = 0; k < kept.Count; k++)
			{
				int f = kept[k];
				keys[k] = new Keyframe(f / (float)frameRate, values[f]);
			}
			var curve = new AnimationCurve(keys);
			for (int k = 0; k < curve.length; k++)
			{
				AnimationUtility.SetKeyLeftTangentMode(curve, k, AnimationUtility.TangentMode.Linear);
				AnimationUtility.SetKeyRightTangentMode(curve, k, AnimationUtility.TangentMode.Linear);
			}
			return curve;
		}
	}
}
#endif
