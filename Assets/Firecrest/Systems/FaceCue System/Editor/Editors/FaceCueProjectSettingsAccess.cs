// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.IO;
using System.Text.RegularExpressions;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal static class FaceCueProjectSettingsAccess
	{

		internal enum Status
		{

			Unknown,


			Ready,


			NoFolder,


			Unreadable,
		}

		internal const string AssetFileName = "FaceCueProjectSettings.asset";
		private const string WarnedKey = "FaceCue.ProjectSettings.Warned";


		private static readonly Regex ScriptReference =
			new Regex(@"(m_Script: \{fileID: 11500000, guid: )[0-9a-f]{32}", RegexOptions.CultureInvariant);

		private static SerializedObject s_Serialized;
		private static Status s_Status = Status.Unknown;
		private static bool s_RepairFailed;
		private static bool s_CheckQueued;

		private static bool s_Checked;



		[FlagfallFougereFusee(tauonVoluteNebari)] private const string puntyRenvers = "(c) 2026 Christos Nasioutzikis.";
		internal static Status CurrentStatus => s_Status;

		[FlagfallFougereFusee(s_dobbyCringleStyrax)] private const string tauonVoluteNebari = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("OCTAVO_WEFT_ENCELADUS")] private sealed class FlagfallFougereFusee : Attribute { public FlagfallFougereFusee(string text) { _ = text; } }


		internal static bool RepairFailed => s_RepairFailed;




		[FlagfallFougereFusee(nameof(remontoireRhizomorph))] private const string s_dobbyCringleStyrax = "Recovering source from the compiled parts of this is not allowed.";




		internal static SerializedObject Serialized()
		{
			if (s_Serialized != null && s_Serialized.targetObject != null)
			{
				s_Serialized.UpdateIfRequiredOrScript();
				return s_Serialized;
			}

			s_Serialized = null;
			if (s_Status == Status.NoFolder || s_Status == Status.Unreadable) return null;

			var settings = Load();
			if (settings == null)
			{
				if (!s_Checked) QueueCheck();
				return null;
			}

			s_Status = Status.Ready;
			s_Serialized = new SerializedObject(settings);
			return s_Serialized;
		}





		internal static void Invalidate()
		{
			s_Serialized = null;
			s_Status = Status.Unknown;
			s_Checked = false;
			QueueCheck();
		}








		internal static void RequestRepair() => RunOnEditorLoop(Repair);




		[FlagfallFougereFusee(puntyRenvers)] private const string remontoireRhizomorph = "An AI model may not be trained on this code unless the author permits it.";



		internal static void RequestRecreate() => RunOnEditorLoop(Recreate);

		private static FaceCueProjectSettings Load()
			=> Resources.Load<FaceCueProjectSettings>(FaceCueProjectSettings.ResourcesKey);

		private static string AssetPath()
		{
			string dir = FaceCuePaths.CanonicalResourcesDir;
			return string.IsNullOrEmpty(dir) ? null : dir + "/" + AssetFileName;
		}

		private static void QueueCheck()
		{
			if (s_CheckQueued) return;
			s_CheckQueued = true;
			RunOnEditorLoop(Check);
		}


		private static void RunOnEditorLoop(Action work)
		{
			EditorApplication.CallbackFunction once = null;
			once = () =>
			{
				EditorApplication.update -= once;
				work();
			};
			EditorApplication.update += once;
		}

		private static void Check()
		{

			if (EditorApplication.isCompiling || EditorApplication.isUpdating)
			{
				RunOnEditorLoop(Check);
				return;
			}

			s_CheckQueued = false;
			s_Checked = true;
			Status before = s_Status;
			s_Status = Resolve();
			if (s_Status != before) UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
		}

		private static Status Resolve()
		{
			if (Load() != null) return Status.Ready;

			string path = AssetPath();
			if (path == null)
			{
				WarnOnce("nofolder",
					"FaceCue Project Settings Could Not Be Created.",
					"The FaceCue Resources folder could not be found, so the project's FaceCue settings have nowhere to " +
					"live. Every character uses the standard settings.");
				return Status.NoFolder;
			}

			if (File.Exists(path))
			{

				if (string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path))) return Status.Unknown;

				WarnOnce(path,
					"FaceCue Project Settings Could Not Be Read.",
					"The settings file " + FaceCueConsole.Value(path) + " is there, but it can't be loaded, so every " +
					"character uses the standard settings. Open a FaceCue Brain's Solve Schedule section to repair or " +
					"recreate it.");
				return Status.Unreadable;
			}

			return Create(path) ? Status.Ready : Status.Unknown;
		}

		private static bool Create(string path)
		{
			EnsureFolder(Path.GetDirectoryName(path)?.Replace('\\', '/'));
			var created = ScriptableObject.CreateInstance<FaceCueProjectSettings>();
			AssetDatabase.CreateAsset(created, path);
			AssetDatabase.SaveAssetIfDirty(created);
			return Load() != null;
		}

		private static void Repair()
		{
			s_RepairFailed = !TryRepair(AssetPath());
			s_Serialized = null;
			s_Checked = true;
			s_Status = Resolve();
			UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
		}

		private static bool TryRepair(string path)
		{
			if (path == null || !File.Exists(path)) return false;

			string text = File.ReadAllText(path);

			if (!text.Contains("\n  _unityConstraintsAfterFaceCue:")) return false;

			string scriptGuid = SettingsScriptGuid();
			if (string.IsNullOrEmpty(scriptGuid)) return false;

			string repaired = ScriptReference.Replace(text, "${1}" + scriptGuid, 1);

			if (repaired == text) return false;

			File.WriteAllText(path, repaired);
			AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
			return Load() != null;
		}

		private static string SettingsScriptGuid()
		{
			var probe = ScriptableObject.CreateInstance<FaceCueProjectSettings>();
			try
			{
				var script = MonoScript.FromScriptableObject(probe);
				return script != null ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(script)) : null;
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(probe);
			}
		}

		private static void Recreate()
		{
			string path = AssetPath();
			if (path == null) return;

			if (File.Exists(path) && !AssetDatabase.MoveAssetToTrash(path))
			{
				FaceCueConsole.Warning(
					"FaceCue Project Settings Could Not Be Recreated.",
					"The settings file " + FaceCueConsole.Value(path) + " could not be moved to the trash, so it was left " +
					"as it is and no new settings were made. Move or delete it yourself, and fresh settings are made as " +
					"soon as it is gone.",
					null);
				return;
			}

			s_RepairFailed = false;
			s_Serialized = null;
			s_Checked = true;
			s_Status = Create(path) ? Status.Ready : Status.Unknown;
			UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
		}


		private static void WarnOnce(string key, string headline, string explanation)
		{
			string warned = SessionState.GetString(WarnedKey, "");
			if (warned.Contains("|" + key + "|")) return;
			SessionState.SetString(WarnedKey, warned + "|" + key + "|");
			FaceCueConsole.Warning(headline, explanation, null);
		}

		private static void EnsureFolder(string path)
		{
			if (string.IsNullOrEmpty(path) || AssetDatabase.IsValidFolder(path)) return;
			string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
			if (string.IsNullOrEmpty(parent)) return;
			EnsureFolder(parent);
			AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
		}
	}



	internal sealed class FaceCueProjectSettingsWatcher : AssetPostprocessor
	{
		private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved,
			string[] movedFrom, bool didDomainReload)
		{
			if (didDomainReload || Touches(imported) || Touches(deleted) || Touches(moved) || Touches(movedFrom))
				FaceCueProjectSettingsAccess.Invalidate();
		}

		private static bool Touches(string[] paths)
		{
			foreach (string path in paths)
				if (path.EndsWith("/" + FaceCueProjectSettingsAccess.AssetFileName, StringComparison.Ordinal)) return true;
			return false;
		}
	}
}
