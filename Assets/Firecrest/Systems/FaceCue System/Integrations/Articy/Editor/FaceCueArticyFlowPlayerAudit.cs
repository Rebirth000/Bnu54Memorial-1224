// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Articy.Unity;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	internal static class ArticyFlowPlayerAudit
	{
		internal enum AuditScope
		{
			AllScenesAndPrefabs,
			OpenScenesAndPrefabs,
			OpenScenes,
		}

		internal static readonly string[] ScopeNames = { "All Scenes & Prefabs", "Open Scenes & Prefabs", "Open Scenes" };

		internal const string Title = "Audit Flow Players";


		internal readonly struct ScriptId : IEquatable<ScriptId>
		{
			internal readonly string Guid;
			internal readonly long FileId;

			internal ScriptId(string guid, long fileId)
			{
				Guid = guid;
				FileId = fileId;
			}

			public bool Equals(ScriptId other) => FileId == other.FileId && string.Equals(Guid, other.Guid, StringComparison.Ordinal);
			public override bool Equals(object obj) => obj is ScriptId other && Equals(other);
			public override int GetHashCode() => (Guid != null ? Guid.GetHashCode() : 0) ^ FileId.GetHashCode();
		}


		[Serializable]
		internal sealed class Findings
		{
			public int Scope;
			public long RanAt;
			public int ScenesRead;
			public int PrefabsRead;
			public List<string> Prefabs = new List<string>();
			public List<string> Scenes = new List<string>();
			public List<int> SceneCounts = new List<int>();
			public List<string> Unreadable = new List<string>();

			[NonSerialized] internal string Clear;
			[NonSerialized] internal string Looked;
			[NonSerialized] internal string PrefabMessage;
			[NonSerialized] internal string PrefabExplanation;
			[NonSerialized] internal string UnreadableMessage;
			[NonSerialized] internal string UnreadableExplanation;
			[NonSerialized] internal readonly List<string> SceneMessages = new List<string>();
			[NonSerialized] internal readonly List<string> SceneTitles = new List<string>();
		}

		private const string FindingsKey = "FaceCue.Articy.FlowPlayerAudit";
		private const int NamesShown = 20;

		private static readonly Regex ScriptLine =
			new Regex(@"^\s*m_Script: \{fileID: (-?\d+), guid: ([0-9a-f]{32})", RegexOptions.CultureInvariant);
		private static readonly Regex OwnerLine = new Regex(@"^\s*m_GameObject: \{fileID: (-?\d+)\}", RegexOptions.CultureInvariant);

		private static string _scopeKey;
		private static int _scope = -1;
		private static Findings _findings;
		private static bool _findingsRead;
		private static bool _scriptsFound;
		private static ScriptId _flowPlayerScript;
		private static ScriptId _listenerScript;


		internal static AuditScope Scope
		{
			get
			{
				if (_scope < 0) _scope = Mathf.Clamp(EditorPrefs.GetInt(ScopeKey, 0), 0, ScopeNames.Length - 1);
				return (AuditScope)_scope;
			}
			set
			{
				_scope = (int)value;
				EditorPrefs.SetInt(ScopeKey, _scope);
			}
		}

		private static string ScopeKey => _scopeKey ??= "FaceCue.Articy.FlowPlayerAuditScope." + PlayerSettings.productGUID;


		internal static Findings Current
		{
			get
			{
				if (_findingsRead) return _findings;
				_findingsRead = true;
				string kept = SessionState.GetString(FindingsKey, string.Empty);
				if (string.IsNullOrEmpty(kept)) return null;
				_findings = JsonUtility.FromJson<Findings>(kept);
				if (_findings != null) Describe(_findings);
				return _findings;
			}
		}

		[InitializeOnLoadMethod]
		private static void Hook()
		{
			EditorApplication.projectChanged += ReadListedAgain;
			EditorSceneManager.sceneOpened += OnSceneOpened;
		}




		internal static void Run()
		{
			if (!TryScripts(out _, out _))
			{
				EditorUtility.DisplayDialog(Title, "The audit couldn't find the articy:draft flow player's script or the FaceCue " +
				                                   "Articy Flow Listener's, so it can't tell them apart in the project's files.", "OK");
				return;
			}
			Run(Scope, new[] { "Assets" });
		}





		internal static Findings Run(AuditScope scope, string[] roots)
		{
			if (!TryScripts(out ScriptId flowPlayer, out ScriptId listener)) return null;

			HashSet<string> open = OpenScenePaths();
			var paths = new List<string>();
			if (scope != AuditScope.OpenScenes) AddPaths(paths, "t:Prefab", ".prefab", roots, null);
			int prefabCount = paths.Count;
			if (scope == AuditScope.AllScenesAndPrefabs) AddPaths(paths, "t:Scene", ".unity", roots, open);

			var found = new Findings { Scope = (int)scope, RanAt = DateTime.Now.Ticks, PrefabsRead = prefabCount };
			found.ScenesRead = open.Count + paths.Count - prefabCount;
			try
			{
				for (int i = 0; i < paths.Count; i++)
				{
					if (EditorUtility.DisplayCancelableProgressBar(Title, paths[i], (float)i / paths.Count)) return null;
					int unheard = Read(paths[i], flowPlayer, listener, out bool readable);
					if (!readable)
					{
						found.Unreadable.Add(paths[i]);
						continue;
					}
					if (unheard == 0) continue;
					if (i < prefabCount)
					{
						found.Prefabs.Add(paths[i]);
					}
					else
					{
						found.Scenes.Add(paths[i]);
						found.SceneCounts.Add(unheard);
					}
				}
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}
			Keep(found);
			return found;
		}

		private static void AddPaths(List<string> into, string filter, string extension, string[] roots, HashSet<string> skip)
		{
			string[] guids = AssetDatabase.FindAssets(filter, roots);
			for (int i = 0; i < guids.Length; i++)
			{
				string path = AssetDatabase.GUIDToAssetPath(guids[i]);

				if (!path.EndsWith(extension, StringComparison.OrdinalIgnoreCase)) continue;
				if (skip != null && skip.Contains(path)) continue;
				if (!into.Contains(path)) into.Add(path);
			}
		}

		private static HashSet<string> OpenScenePaths()
		{
			var paths = new HashSet<string>();
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				Scene scene = SceneManager.GetSceneAt(i);
				if (scene.isLoaded && !string.IsNullOrEmpty(scene.path)) paths.Add(scene.path);
			}
			return paths;
		}


		internal static void Forget()
		{
			_findings = null;
			_findingsRead = true;
			SessionState.EraseString(FindingsKey);
		}


		internal static bool TryScripts(out ScriptId flowPlayer, out ScriptId listener)
		{
			if (!_scriptsFound)
				_scriptsFound = TryScriptOf(typeof(ArticyFlowPlayer), out _flowPlayerScript) &&
				                TryScriptOf(typeof(FaceCueArticyFlowListener), out _listenerScript);
			flowPlayer = _flowPlayerScript;
			listener = _listenerScript;
			return _scriptsFound;
		}


		private static bool TryScriptOf(Type type, out ScriptId id)
		{
			MonoScript[] scripts = MonoImporter.GetAllRuntimeMonoScripts();
			for (int i = 0; i < scripts.Length; i++)
			{
				if (scripts[i] == null || scripts[i].GetClass() != type) continue;
				if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(scripts[i], out string guid, out long fileId))
				{
					id = new ScriptId(guid, fileId);
					return true;
				}
			}
			id = default;
			return false;
		}




		internal static int Read(string path, ScriptId flowPlayer, ScriptId listener, out bool readable)
		{
			string text;
			try
			{
				text = File.ReadAllText(path);
			}
			catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
			{
				readable = false;
				return 0;
			}
			readable = text.StartsWith("%YAML", StringComparison.Ordinal);
			if (!readable) return 0;

			if (text.IndexOf(flowPlayer.Guid, StringComparison.Ordinal) < 0) return 0;
			return CountUnheard(text, flowPlayer, listener);
		}





		internal static int CountUnheard(string text, ScriptId flowPlayer, ScriptId listener)
		{
			var withFlowPlayer = new HashSet<long>();
			var withListener = new HashSet<long>();
			bool behaviour = false;
			long owner = 0;
			ScriptId script = default;
			using (var reader = new StringReader(text))
			{
				while (true)
				{
					string line = reader.ReadLine();
					if (line == null || line.StartsWith("--- ", StringComparison.Ordinal))
					{
						if (behaviour && owner != 0)
						{
							if (script.Equals(flowPlayer)) withFlowPlayer.Add(owner);
							else if (script.Equals(listener)) withListener.Add(owner);
						}
						if (line == null) break;
						behaviour = line.StartsWith("--- !u!114 ", StringComparison.Ordinal);
						owner = 0;
						script = default;
						continue;
					}
					if (!behaviour) continue;
					Match match = OwnerLine.Match(line);
					if (match.Success)
					{
						owner = long.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
						continue;
					}
					match = ScriptLine.Match(line);
					if (match.Success)
						script = new ScriptId(match.Groups[2].Value, long.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture));
				}
			}
			int unheard = 0;
			foreach (long id in withFlowPlayer)
				if (!withListener.Contains(id)) unheard++;
			return unheard;
		}



		private static void Keep(Findings found)
		{
			_findings = found;
			_findingsRead = true;
			Describe(found);
			SessionState.SetString(FindingsKey, JsonUtility.ToJson(found));
			UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
		}


		private static void ReadListedAgain()
		{
			Findings found = Current;
			if (found == null || found.Prefabs.Count + found.Scenes.Count == 0) return;
			if (!TryScripts(out ScriptId flowPlayer, out ScriptId listener)) return;
			bool changed = false;
			for (int i = found.Prefabs.Count - 1; i >= 0; i--)
			{
				if (Read(found.Prefabs[i], flowPlayer, listener, out _) > 0) continue;
				found.Prefabs.RemoveAt(i);
				changed = true;
			}
			for (int i = found.Scenes.Count - 1; i >= 0; i--)
			{
				int unheard = Read(found.Scenes[i], flowPlayer, listener, out _);
				if (unheard == found.SceneCounts[i]) continue;
				changed = true;
				if (unheard > 0)
				{
					found.SceneCounts[i] = unheard;
					continue;
				}
				found.Scenes.RemoveAt(i);
				found.SceneCounts.RemoveAt(i);
			}
			if (changed) Keep(found);
		}

		private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
		{
			Findings found = Current;
			if (found == null) return;
			int at = found.Scenes.IndexOf(scene.path);
			if (at < 0) return;
			found.Scenes.RemoveAt(at);
			found.SceneCounts.RemoveAt(at);
			Keep(found);
		}









		internal static void AddIssues(List<FaceCueSourceIssue> issues, int unheardInOpenScenes)
		{
			Findings found = Current;
			if (found == null) return;
			bool clear = found.Prefabs.Count == 0 && found.Scenes.Count == 0 && unheardInOpenScenes == 0;
			issues.Add(FaceCueSourceIssue.Info(clear ? found.Clear : found.Looked));
			if (found.Prefabs.Count > 0)
				issues.Add(FaceCueSourceIssue.Warning(found.PrefabMessage)
					.WithExplanation("Prefabs Without a Flow Listener", found.PrefabExplanation)
					.WithButton("Add Flow Listeners to the Prefabs", AddListenersToListedPrefabs));
			for (int i = 0; i < found.Scenes.Count; i++)
			{
				string path = found.Scenes[i];
				issues.Add(FaceCueSourceIssue.Warning(found.SceneMessages[i])
					.WithExplanation(found.SceneTitles[i],
						"The audit read this scene from its file, since it isn't open. Open it beside the scenes already open, " +
						"and this Integration Manager lists its flow players under Needs Attention, with Add Flow Listeners to " +
						"add theirs. Then save it.")
					.WithButton("Open Scene", () => EditorSceneManager.OpenScene(path, OpenSceneMode.Additive)));
			}
			if (found.Unreadable.Count > 0)
				issues.Add(FaceCueSourceIssue.Info(found.UnreadableMessage)
					.WithExplanation("Files the Audit Couldn't Read", found.UnreadableExplanation));
		}

		private static void Describe(Findings found)
		{
			string at = new DateTime(found.RanAt).ToString("HH:mm", CultureInfo.InvariantCulture);
			string where;
			switch ((AuditScope)found.Scope)
			{
				case AuditScope.AllScenesAndPrefabs:
					where = Count(found.ScenesRead, "scene", "scenes") + " and " + Count(found.PrefabsRead, "prefab", "prefabs");
					break;
				case AuditScope.OpenScenesAndPrefabs:
					where = "the open scenes and " + Count(found.PrefabsRead, "prefab", "prefabs");
					break;
				default:
					where = "the open scenes";
					break;
			}
			found.Clear = "The audit at " + at + " found a FaceCue Articy Flow Listener on every flow player in " + where + ".";
			found.Looked = "The audit at " + at + " looked through " + where + ".";

			found.PrefabMessage = (found.Prefabs.Count == 1 ? "A prefab has" : found.Prefabs.Count + " prefabs have") +
			                      " a flow player with no FaceCue Articy Flow Listener.";
			found.PrefabExplanation =
				"A flow player your game makes from one of these while it runs has no listener, so FaceCue follows it through " +
				"its events, which works the same until a script of yours replaces them.\n\nAdd Flow Listeners to the Prefabs " +
				"adds one in each prefab, where the flow player is defined, so every copy and variant has it too.\n\n" +
				Names(found.Prefabs);

			found.SceneMessages.Clear();
			found.SceneTitles.Clear();
			for (int i = 0; i < found.Scenes.Count; i++)
			{
				string name = ArticySceneSetup.Braced(Path.GetFileNameWithoutExtension(found.Scenes[i]));
				int count = found.SceneCounts[i];
				found.SceneMessages.Add("Scene " + name + " has " + (count == 1 ? "a flow player" : count + " flow players") +
				                        " with no FaceCue Articy Flow Listener.");
				found.SceneTitles.Add("Flow Players in " + name);
			}

			found.UnreadableMessage = (found.Unreadable.Count == 1 ? "A file is" : found.Unreadable.Count + " files are") +
			                          " saved in Unity's binary format, so the audit couldn't read " +
			                          (found.Unreadable.Count == 1 ? "it." : "them.");
			found.UnreadableExplanation =
				"The audit reads scenes and prefabs from their files as text. Open each of these to check its flow players, or " +
				"set Asset Serialization to Force Text in the Editor project settings so the audit can read them.\n\n" +
				Names(found.Unreadable);
		}

		private static string Count(int count, string one, string many) => count == 1 ? "1 " + one : count + " " + many;

		private static string Names(List<string> paths)
		{
			var text = new StringBuilder();
			int shown = Mathf.Min(paths.Count, NamesShown);
			for (int i = 0; i < shown; i++)
			{
				if (i > 0) text.Append(", ");
				text.Append(ArticySceneSetup.Braced(Path.GetFileNameWithoutExtension(paths[i])));
			}
			if (paths.Count > shown) text.Append(" and ").Append(paths.Count - shown).Append(" more");
			return text.Append('.').ToString();
		}



		private static void AddListenersToListedPrefabs()
		{
			Findings found = Current;
			if (found == null || found.Prefabs.Count == 0) return;
			string count = found.Prefabs.Count == 1 ? "a prefab" : found.Prefabs.Count + " prefabs";
			if (!EditorUtility.DisplayDialog("Add Flow Listeners to the Prefabs?",
				    "A FaceCue Articy Flow Listener is added to each flow player defined in " + count + ", and each prefab is saved.",
				    "Add", "Cancel"))
				return;
			AddListenersTo(found.Prefabs);
			ReadListedAgain();
		}





		internal static int AddListenersTo(IList<string> prefabPaths)
		{
			int added = 0;
			for (int i = 0; i < prefabPaths.Count; i++)
			{
				GameObject root;
				try
				{
					root = PrefabUtility.LoadPrefabContents(prefabPaths[i]);
				}
				catch (ArgumentException)
				{
					continue;
				}
				try
				{
					bool changed = false;
					ArticyFlowPlayer[] flowPlayers = root.GetComponentsInChildren<ArticyFlowPlayer>(true);
					for (int f = 0; f < flowPlayers.Length; f++)
					{
						if (flowPlayers[f].GetComponent<FaceCueArticyFlowListener>() != null) continue;
						if (PrefabUtility.IsPartOfPrefabInstance(flowPlayers[f])) continue;
						flowPlayers[f].gameObject.AddComponent<FaceCueArticyFlowListener>();
						changed = true;
						added++;
					}
					if (changed) PrefabUtility.SaveAsPrefabAsset(root, prefabPaths[i]);
				}
				finally
				{
					PrefabUtility.UnloadPrefabContents(root);
				}
			}
			return added;
		}
	}
}
#endif
