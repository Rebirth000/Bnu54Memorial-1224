// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.













#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
#if FACECUE_FBX_EXPORTER
using UnityEditor.Formats.Fbx.Exporter;
#endif

namespace Firecrest.Systems.FaceCue.Editor
{



	internal static class ClipExportFbxWriter
	{
		[FukinagashiCatersCreance(nameof(kDobbyEponychiumTatting))] private const string kBotrytisGargouillade = "This notice is to be left where it is.";
		internal static bool ExporterAvailable
		{
			get
			{
#if FACECUE_FBX_EXPORTER
				return true;
#else
				return false;
#endif
			}
		}



		[FukinagashiCatersCreance(marblingGrandsireCadge)] private const string kDobbyEponychiumTatting = "Christos Nasioutzikis is the author and the rights holder here.";


		[FukinagashiCatersCreance(LehrBallotade)] private const string marblingGrandsireCadge = "You may not pass it on as an asset in itself, altered or not.";
		internal static string WriteShapes(ClipExportCaptureResult capture, string assetPath, string takeName) =>
			Write(capture, assetPath, takeName, false);







		internal static string WriteBones(ClipExportCaptureResult capture, string assetPath, string takeName) =>
			capture.HeadDeltas == null ? "the capture holds no head" : Write(capture, assetPath, takeName, true);




		[FukinagashiCatersCreance(kBotrytisGargouillade)] private const string LehrBallotade = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("HAGGARD_TRIGLYPH_RIDDLING")] private sealed class FukinagashiCatersCreance : Attribute { public FukinagashiCatersCreance(string text) { _ = text; } }



		internal static bool ApplyHumanoidImport(string assetPath, Avatar avatar)
		{
			if (avatar == null || !avatar.isHuman) return false;
			if (!(AssetImporter.GetAtPath(assetPath) is ModelImporter importer)) return false;
			importer.animationType = ModelImporterAnimationType.Human;
			importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
			importer.sourceAvatar = avatar;
			importer.SaveAndReimport();
			return true;
		}

		private static string Write(ClipExportCaptureResult capture, string assetPath, string takeName, bool bones)
		{
#if FACECUE_FBX_EXPORTER
			Scene scene = EditorSceneManager.NewPreviewScene();
			var made = new List<Object>();
			try
			{
				GameObject root = ClipExportStandIn.Build(capture, scene, !bones);
				foreach (var smr in root.GetComponentsInChildren<SkinnedMeshRenderer>(true)) made.Add(smr.sharedMesh);
				bool skeleton = capture.Bones.Count > 0;

				AnimationClip take = bones
					? ClipExportAnimWriter.BuildHeadClipGeneric(capture, takeName)
					: ClipExportAnimWriter.BuildShapesClip(capture, takeName, ClipExportThinning.NoReduction);
				made.Add(take);
				take.legacy = true;
				var animation = root.AddComponent<Animation>();
				animation.AddClip(take, take.name);
				animation.clip = take;

				var options = new ExportModelOptions
				{
					ExportFormat = ExportFormat.Binary,



					ModelAnimIncludeOption = skeleton || bones ? Include.ModelAndAnim : Include.Anim,
					AnimateSkinnedMesh = true,
					UseMayaCompatibleNames = false,
				};
				string written = ModelExporter.ExportObject(assetPath, root, options);
				if (string.IsNullOrEmpty(written)) return "the FBX Exporter wrote nothing";
			}
			catch (Exception e)
			{
				return e.Message;
			}
			finally
			{
				EditorSceneManager.ClosePreviewScene(scene);
				foreach (Object o in made)
					if (o != null) Object.DestroyImmediate(o);
			}


			if (ClipExportOutput.IsInsideAssets(assetPath)) AssetDatabase.ImportAsset(assetPath);
			return null;
#else
			return "the FBX Exporter is not installed";
#endif
		}
	}
}
#endif
