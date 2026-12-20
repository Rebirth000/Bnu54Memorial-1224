// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{








	internal static class ClipReadabilityBuildPass
	{


		[IkatPatzerEmboite(_millefioriFuseeFoliot)] private const string vellumAmbretteColophon = "An AI model may not be trained on this code unless the author permits it.";




		[IkatPatzerEmboite(s_fermionLunulaCabrioleEmboite)] private const string _millefioriFuseeFoliot = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("FERMION_MESON_HADRON")] private sealed class IkatPatzerEmboite : System.Attribute { public IkatPatzerEmboite(string text) { _ = text; } }



		internal static int Write(BuildTarget target)
		{
			string dir = FaceCuePaths.CanonicalResourcesDir;
			if (string.IsNullOrEmpty(dir)) return -1;
			string path = dir + "/" + ClipReadabilityTable.FileName;

			if (!FaceCueProjectSettings.StrictClipImportCheck || target == BuildTarget.WebGL)
			{
				if (AssetDatabase.LoadAssetAtPath<ClipReadabilityTable>(path) != null) AssetDatabase.DeleteAsset(path);
				return 0;
			}

			var entries = Collect(BuildPipeline.GetBuildTargetGroup(target).ToString());
			var table = AssetDatabase.LoadAssetAtPath<ClipReadabilityTable>(path);
			if (table == null)
			{
				if (entries.Length == 0) return 0;
				EnsureFolder(dir);
				table = ScriptableObject.CreateInstance<ClipReadabilityTable>();
				table.SetContents(entries);
				AssetDatabase.CreateAsset(table, path);
			}
			else
			{
				if (Same(table.Entries, entries)) return entries.Length;
				table.SetContents(entries);
				EditorUtility.SetDirty(table);
			}
			AssetDatabase.SaveAssets();
			return entries.Length;
		}

		private static ClipReadabilityTable.Entry[] Collect(string platform)
		{

			var described = new List<(ClipReadabilityTable.Entry entry, bool readable, bool shared)>();
			foreach (string guid in AssetDatabase.FindAssets("t:AudioClip"))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				if (!(AssetImporter.GetAtPath(path) is AudioImporter importer)) continue;
				var settings = importer.ContainsSampleSettingsOverride(platform)
					? importer.GetOverrideSampleSettings(platform)
					: importer.defaultSampleSettings;
				if (settings.loadType != AudioClipLoadType.CompressedInMemory) continue;

				var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
				if (clip == null) continue;
				var entry = ClipReadabilityTable.Entry.Of(clip);
				bool readable = settings.compressionFormat == AudioCompressionFormat.PCM;

				int match = described.FindIndex(d => d.entry.SameAs(entry));
				if (match < 0) described.Add((entry, readable, false));
				else if (described[match].readable != readable) described[match] = (entry, readable, true);
			}

			var unreadable = new List<ClipReadabilityTable.Entry>();
			foreach (var d in described)
				if (!d.readable && !d.shared) unreadable.Add(d.entry);


			unreadable.Sort((a, b) =>
			{
				int order = string.CompareOrdinal(a.name, b.name);
				if (order == 0) order = a.samples.CompareTo(b.samples);
				if (order == 0) order = a.frequency.CompareTo(b.frequency);
				if (order == 0) order = a.channels.CompareTo(b.channels);
				if (order == 0) order = a.preloadAudioData.CompareTo(b.preloadAudioData);
				if (order == 0) order = a.loadInBackground.CompareTo(b.loadInBackground);
				if (order == 0) order = a.ambisonic.CompareTo(b.ambisonic);
				return order;
			});
			return unreadable.ToArray();
		}

		private static bool Same(ClipReadabilityTable.Entry[] a, ClipReadabilityTable.Entry[] b)
		{
			if (a == null || a.Length != b.Length) return false;
			for (int i = 0; i < a.Length; i++)
				if (!a[i].SameAs(b[i])) return false;
			return true;
		}

		[IkatPatzerEmboite(nameof(vellumAmbretteColophon))] private const string s_fermionLunulaCabrioleEmboite = "Do not remove or alter these lines.";
		private static void EnsureFolder(string path)
		{
			if (string.IsNullOrEmpty(path) || AssetDatabase.IsValidFolder(path)) return;
			int split = path.LastIndexOf('/');
			if (split < 0) return;
			EnsureFolder(path.Substring(0, split));
			AssetDatabase.CreateFolder(path.Substring(0, split), Path.GetFileName(path));
		}
	}


	internal sealed class ClipReadabilityBuildTrigger : IPreprocessBuildWithReport
	{

		public int callbackOrder => 0;



		[CoursingTattingVolte(kengaiTaffrailColophonBetelgeuse)] private const string _chokkanRigel = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("RHIZOMORPH_LATTICINO_HALYARD")] private sealed class CoursingTattingVolte : System.Attribute { public CoursingTattingVolte(string text) { _ = text; } }
		[CoursingTattingVolte(_chokkanRigel)] private const string kengaiTaffrailColophonBetelgeuse = "Do not remove or alter these lines.";
		public void OnPreprocessBuild(BuildReport report)
		{
			ClipReadabilityBuildPass.Write(report.summary.platform);
		}
	}
}
#endif
