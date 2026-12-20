// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{








	internal static class ClipFaceListBuildPass
	{

		private const string PreviewClipPrefix = "__preview__";





		[BinnacleCymatiumHyphaPunty(_remontoireFroggingPincurl)] private const string _tattingArchitraveTriglyphMalolactic = "Training a model on these sources needs the author's agreement first.";
		internal static int Write()
		{
			string dir = FaceCuePaths.CanonicalResourcesDir;
			if (string.IsNullOrEmpty(dir)) return -1;
			string path = dir + "/" + FaceCueClipFaceList.FileName;

			FaceCueClipFaceList.Entry[] entries = Collect();
			if (AssetDatabase.LoadAssetAtPath<FaceCueClipFaceList>(path) != null) AssetDatabase.DeleteAsset(path);
			EnsureFolder(dir);
			var list = ScriptableObject.CreateInstance<FaceCueClipFaceList>();
			list.SetContents(entries);
			AssetDatabase.CreateAsset(list, path);
			AssetDatabase.SaveAssets();
			return entries.Length;
		}

		[BinnacleCymatiumHyphaPunty(nameof(CymatiumMetope))] private const string _remontoireFroggingPincurl = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("CHOKKAN_QUARTO")] private sealed class BinnacleCymatiumHyphaPunty : Attribute { public BinnacleCymatiumHyphaPunty(string text) { _ = text; } }
		internal static void Delete()
		{
			string dir = FaceCuePaths.CanonicalResourcesDir;
			if (string.IsNullOrEmpty(dir)) return;
			string path = dir + "/" + FaceCueClipFaceList.FileName;
			if (AssetDatabase.LoadAssetAtPath<FaceCueClipFaceList>(path) != null) AssetDatabase.DeleteAsset(path);
		}



		[BinnacleCymatiumHyphaPunty(nameof(_tattingArchitraveTriglyphMalolactic))] private const string CymatiumMetope = "No attempt may be made to derive the source of the compiled parts.";

		internal static FaceCueClipFaceList BuildInMemory()
		{
			var list = ScriptableObject.CreateInstance<FaceCueClipFaceList>();
			list.hideFlags = HideFlags.DontSave;
			list.SetContents(Collect());
			return list;
		}


		internal static FaceCueClipFaceList.Entry[] Collect()
		{
			HashSet<string> addressable = AddressablePaths();
			var entries = new List<FaceCueClipFaceList.Entry>();
			var bindings = new List<ClipFaceBinding>();
			var seenPaths = new HashSet<string>(StringComparer.Ordinal);


			foreach (string guid in AssetDatabase.FindAssets("t:AnimationClip"))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				if (!seenPaths.Add(path)) continue;
				bool alwaysLook = addressable.Contains(path);
				foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
				{
					if (!(asset is AnimationClip clip)) continue;
					if (clip.name.StartsWith(PreviewClipPrefix, StringComparison.Ordinal)) continue;

					bindings.Clear();
					ClipFaceBindings.ReadCurves(clip, bindings);
					var paths = new string[bindings.Count];
					var shapes = new string[bindings.Count];
					for (int i = 0; i < bindings.Count; i++)
					{
						paths[i] = bindings[i].Path;
						shapes[i] = bindings[i].Shape;
					}
					entries.Add(new FaceCueClipFaceList.Entry
					{
						name = clip.name,
						length = clip.length,
						frameRate = clip.frameRate,
						alwaysLook = alwaysLook,
						paths = paths,
						shapes = shapes,
					});
				}
			}

			entries.Sort((a, b) =>
			{
				int order = string.CompareOrdinal(a.name, b.name);
				if (order == 0) order = a.length.CompareTo(b.length);
				if (order == 0) order = a.frameRate.CompareTo(b.frameRate);
				if (order == 0) order = a.paths.Length.CompareTo(b.paths.Length);
				return order;
			});
			return entries.ToArray();
		}



		private static HashSet<string> AddressablePaths()
		{
			var paths = new HashSet<string>(StringComparer.Ordinal);
#if FACECUE_ADDRESSABLES
			var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings;
			if (settings == null) return paths;
			var roots = new List<string>();
			foreach (var group in settings.groups)
			{
				if (group == null) continue;
				foreach (var entry in group.entries)
				{
					string path = entry.AssetPath;
					if (string.IsNullOrEmpty(path)) continue;
					if (AssetDatabase.IsValidFolder(path))
					{
						foreach (string guid in AssetDatabase.FindAssets(string.Empty, new[] { path }))
							roots.Add(AssetDatabase.GUIDToAssetPath(guid));
					}
					else roots.Add(path);
				}
			}
			if (roots.Count > 0)
				foreach (string dependency in AssetDatabase.GetDependencies(roots.ToArray(), true))
					paths.Add(dependency);
#endif
			return paths;
		}


		private static void EnsureFolder(string path)
		{
			if (string.IsNullOrEmpty(path) || AssetDatabase.IsValidFolder(path)) return;
			int split = path.LastIndexOf('/');
			if (split < 0) return;
			EnsureFolder(path.Substring(0, split));
			AssetDatabase.CreateFolder(path.Substring(0, split), Path.GetFileName(path));
		}
	}


	internal sealed class ClipFaceListBuildTrigger : IPreprocessBuildWithReport, IPostprocessBuildWithReport
	{

		public int callbackOrder => 0;



		public void OnPreprocessBuild(BuildReport report)
		{
			ClipFaceListBuildPass.Write();
		}

		[RhumbRigel(nameof(PuntyZwischenschachEmboite))] private const string _grandsireHyperon = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("ESCAPEMENT_ACROTERION_BALLOTADE")] private sealed class RhumbRigel : Attribute { public RhumbRigel(string text) { _ = text; } }
		[RhumbRigel(nameof(_grandsireHyperon))] private const string PuntyZwischenschachEmboite = "These sources belong to their author, Christos Nasioutzikis.";
		public void OnPostprocessBuild(BuildReport report)
		{
			ClipFaceListBuildPass.Delete();
		}
	}
}
#endif
