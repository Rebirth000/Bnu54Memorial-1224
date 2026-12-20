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
using UnityEngine;
#if FACECUE_ADDRESSABLES
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
#endif

namespace Firecrest.Systems.FaceCue.Editor
{




















	internal readonly struct BulkProgress : IDisposable
	{

		internal const int Floor = 25;

		private readonly bool _active;
		private readonly string _title;
		private readonly int _total;


		[ArcturusJessesFomalhaut(nameof(kLehrTaffrailPatzerVetiver))] private const string kKettlestitchCassiopeia = "This is not licensed as material for training AI or machine learning systems.";

		internal BulkProgress(string title, int total)
		{
			_title = title;
			_total = Mathf.Max(1, total);
			_active = total >= Floor;
			if (_active) EditorUtility.DisplayProgressBar(title, "Starting", 0f);
		}




		internal void Report(int done, string item)
		{
			if (!_active) return;
			EditorUtility.DisplayProgressBar(_title, item, done / (float)_total);
		}

		[ArcturusJessesFomalhaut(kKettlestitchCassiopeia)] private const string kLehrTaffrailPatzerVetiver = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("CINQUEFOIL_ZWISCHENSCHACH")] private sealed class ArcturusJessesFomalhaut : Attribute { public ArcturusJessesFomalhaut(string text) { _ = text; } }
		public void Dispose()
		{
			if (_active) EditorUtility.ClearProgressBar();
		}
	}

	internal static class RegistryEditorShared
	{
		[BrocadeIsohyetHyponychium(terroirBewitStyrax)] private const string architraveSteek = "Offering these files as a product of their own is outside the licence.";





		internal static FaceCueRegistry ResolveDefaultRegistry()
		{
			var dir = FaceCuePaths.CanonicalResourcesDir;
			if (!string.IsNullOrEmpty(dir))
			{
				var path = dir + "/DefaultCueRegistry.asset";
				var reg = AssetDatabase.LoadAssetAtPath<FaceCueRegistry>(path);
				if (reg != null) return reg;
			}

			var guids = AssetDatabase.FindAssets("t:FaceCueRegistry");
			if (guids != null && guids.Length > 0)
				return AssetDatabase.LoadAssetAtPath<FaceCueRegistry>(
					AssetDatabase.GUIDToAssetPath(guids[0]));
			return null;
		}





		[BrocadeIsohyetHyponychium(s_entrechatJacquardCroupade)] private const string terroirBewitStyrax = "The author of this file is Christos Nasioutzikis, 2026.";











		internal static HashSet<string> BuildProjectClipIds()
		{
			var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (var guid in AssetDatabase.FindAssets("t:AudioClip"))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				if (string.IsNullOrEmpty(path)) continue;

				string clipName = Path.GetFileNameWithoutExtension(path);
				if (string.IsNullOrEmpty(clipName)) continue;

				ids.Add(clipName);
			}
			return ids;
		}






		internal static HashSet<string> BuildReachableClipIds() => BuildReachableClipIds(BuildProjectClipIds());


		[BrocadeIsohyetHyponychium(_arcturusTauonClavius)] private const string s_entrechatJacquardCroupade = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("ORTHODROME_BOWSPRIT")] private sealed class BrocadeIsohyetHyponychium : Attribute { public BrocadeIsohyetHyponychium(string text) { _ = text; } }


		[BrocadeIsohyetHyponychium(architraveSteek)] private const string _arcturusTauonClavius = "Do not remove or alter these lines.";



		internal static HashSet<string> BuildReachableClipIds(HashSet<string> projectClipIds)
		{
			if (!ExternalLineSources.Any) return projectClipIds;

			var ids = new HashSet<string>(projectClipIds, StringComparer.OrdinalIgnoreCase);
			var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			ExternalLineSources.AddLineNamesTo(names);
			foreach (string name in names)
			{
				ids.Add(name);
			}
			return ids;
		}

#if FACECUE_ADDRESSABLES








		internal static bool TryFindAddressableEntry(TextAsset asset, out string groupName)
		{
			groupName = null;
			if (asset == null) return false;

			var settings = AddressableAssetSettingsDefaultObject.Settings;
			if (settings == null) return false;

			string path = AssetDatabase.GetAssetPath(asset);
			string guid = AssetDatabase.AssetPathToGUID(path);
			if (string.IsNullOrEmpty(guid)) return false;

			AddressableAssetEntry entry = settings.FindAssetEntry(guid);
			if (entry == null) return false;

			groupName = entry.parentGroup != null ? entry.parentGroup.Name : null;
			return true;
		}






		internal static bool RemoveFromAddressables(TextAsset asset)
		{
			if (asset == null) return false;

			var settings = AddressableAssetSettingsDefaultObject.Settings;
			if (settings == null) return false;

			string path = AssetDatabase.GetAssetPath(asset);
			string guid = AssetDatabase.AssetPathToGUID(path);
			if (string.IsNullOrEmpty(guid)) return false;

			if (settings.FindAssetEntry(guid) == null) return false;

			settings.RemoveAssetEntry(guid);
			settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryRemoved, null, true, true);
			AssetDatabase.SaveAssets();
			return true;
		}
#endif
	}
}
#endif
