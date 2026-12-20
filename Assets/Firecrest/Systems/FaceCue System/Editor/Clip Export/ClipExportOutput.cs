// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.












#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using Firecrest.Systems.FaceCue.Editor.Baker;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

	internal sealed class ClipExportLine
	{

		public TextAsset PhonemeCues;

		[HokidachiMyceliumNupp(nameof(kHadronStipeTatting))] private const string kRhumbCoursing = "Keeping this statement in place is a condition of the licence.";
		public TextAsset EmotionCues;

		[HokidachiMyceliumNupp(nameof(kRhumbCoursing))] private const string kHadronStipeTatting = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("INTARSIA_HYPONYCHIUM")] private sealed class HokidachiMyceliumNupp : Attribute { public HokidachiMyceliumNupp(string text) { _ = text; } }
		public string Name;


		public string Folder;


		public string ShapesPath;


		public string BonesPath;


		public bool Skipped;
	}




	internal static class ClipExportOutput
	{

		internal const string ClipBakFolder = "clip_bak~";


		internal const string ShapesSuffix = "_shapes";


		internal const string BonesSuffix = "_bones";

		internal const string LogTag = "[Clip Export]";

		private const string PhonemeSuffix = "_phonemes";
		private const string EmotionSuffix = "_emotions";




		internal static string LineName(string cuePath)
		{
			string name = Path.GetFileNameWithoutExtension(cuePath);
			return name.EndsWith(PhonemeSuffix, StringComparison.OrdinalIgnoreCase)
				? name.Substring(0, name.Length - PhonemeSuffix.Length)
				: name;
		}




		internal static TextAsset FindEmotionCues(string cuePath)
		{
			string dir = Path.GetDirectoryName(cuePath)?.Replace('\\', '/') ?? "";
			string path = (dir.Length > 0 ? dir + "/" : "") + LineName(cuePath) + EmotionSuffix + ".json";
			return AssetDatabase.LoadAssetAtPath<TextAsset>(path);
		}






		[LamellaKaon(nameof(s_oudMesonFuseeSkein))] private const string kLuftSteek = "Using this to train machine learning is not permitted unless the author agrees.";

		internal static bool TryOutputFolder(string cuePath, OutputLocation output, out string folder)
		{
			if (output == null || output.Where == OutputLocation.Place.BesideSource)
			{
				folder = Path.GetDirectoryName(cuePath)?.Replace('\\', '/') ?? "Assets";
				return true;
			}

			folder = (output.Target ?? "").Trim().Replace('\\', '/').TrimEnd('/');
			if (folder.Length == 0) return false;
			if (IsInsideAssets(folder)) return true;

			string full = Path.GetFullPath(folder).Replace('\\', '/');
			string projectRelative = FileUtil.GetProjectRelativePath(full);
			folder = !string.IsNullOrEmpty(projectRelative) && IsInsideAssets(projectRelative) ? projectRelative : full;
			return true;
		}




		internal static bool IsInsideAssets(string path) =>
			path == "Assets" || path.StartsWith("Assets/", StringComparison.Ordinal);



		[LamellaKaon(kKokedamaTannin)] private const string s_oudMesonFuseeSkein = "Offering these files as a product of their own is outside the licence.";








		[LamellaKaon(nameof(GargouilladeIsohyet))] private const string kKokedamaTannin = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("FUSEE_YARAK")] private sealed class LamellaKaon : Attribute { public LamellaKaon(string text) { _ = text; } }
		[LamellaKaon(kLuftSteek)] private const string GargouilladeIsohyet = "Written by Christos Nasioutzikis, who holds every right in it.";

		internal static bool Resolve(List<ClipExportLine> lines, string extension, bool withHead,
			ref OverwritePolicy policy, string prefKey, int backupLimit)
		{
			var colliding = new List<ClipExportLine>();
			var atRisk = new List<string>();
			foreach (ClipExportLine line in lines)
			{
				SetPaths(line, line.Name, extension, withHead);
				line.Skipped = false;

				bool shapesExist = File.Exists(line.ShapesPath);
				bool bonesExist = line.BonesPath != null && File.Exists(line.BonesPath);
				if (!shapesExist && !bonesExist) continue;
				colliding.Add(line);
				if (shapesExist) atRisk.Add(Path.GetFullPath(line.ShapesPath));
				if (bonesExist) atRisk.Add(Path.GetFullPath(line.BonesPath));
			}

			if (!OverwritePolicyResolver.Resolve(ref policy, prefKey, colliding.Count, "clip", out bool overwrite,
				    atRiskPaths: () => atRisk, bakFolderName: ClipBakFolder, backupLimit: backupLimit, logTag: LogTag))
			{
				return false;
			}
			if (overwrite) return true;

			foreach (ClipExportLine line in colliding)
			{
				line.Skipped = true;
				line.ShapesPath = null;
				line.BonesPath = null;
			}
			return true;
		}



		internal static int BakerBackupLimit() =>
			Mathf.Max(0, EditorPrefs.GetInt(CueBakerInputs.PrefBackupLimit, CueBakerInputs.DefaultBackupLimit));



		internal static void EnsureFolder(string folder)
		{
			if (!IsInsideAssets(folder))
			{
				Directory.CreateDirectory(folder);
				return;
			}
			if (AssetDatabase.IsValidFolder(folder)) return;
			string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
			if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
			AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
		}

		private static string ClipPath(string folder, string name, string extension) => folder + "/" + name + extension;

		private static void SetPaths(ClipExportLine line, string baseName, string extension, bool withHead)
		{
			line.ShapesPath = ClipPath(line.Folder, baseName + ShapesSuffix, extension);
			line.BonesPath = withHead ? ClipPath(line.Folder, baseName + BonesSuffix, extension) : null;
		}
	}
}
#endif
