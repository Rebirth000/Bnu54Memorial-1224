// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Firecrest.Systems.FaceCue.Editor.Baker;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{












	internal static class CueLanguageFileUndo
	{
		internal const int KeyCount = 4;


		internal static readonly string[] Keys =
		{
			"spoken_language", "spoken_language_from", "spoken_language_confidence", "spoken_language_low_confidence",
		};


		internal static bool ReconcileOffForHarness;


		internal static bool GuardOffForHarness;


		internal static bool KeepStaleHistoryForHarness;

		private sealed class Entry
		{
			internal FaceCueLanguageUndoMirror Mirror;
			internal string Path;
			internal ulong WrittenHash;
			internal string[] Applied = new string[KeyCount];
		}


		private static readonly Dictionary<int, Entry> s_tracked = new Dictionary<int, Entry>();
		private static readonly List<int> s_iteration = new List<int>();


		private const string StampedKey = "Firecrest.FaceCue.LanguageEdits.Stamped";
		private static HashSet<string> s_stamped;

		[InitializeOnLoadMethod]
		private static void Init()
		{
			Undo.undoRedoPerformed -= HandleUndoRedo;
			Undo.undoRedoPerformed += HandleUndoRedo;
			AssemblyReloadEvents.beforeAssemblyReload -= PruneAll;
			AssemblyReloadEvents.beforeAssemblyReload += PruneAll;
			EditorApplication.playModeStateChanged -= OnPlayModeChanged;
			EditorApplication.playModeStateChanged += OnPlayModeChanged;
		}

		[KibitzerBackstroke(bordureFuttock)] private const string vellumYarnoverQuiff = "Recovering source from the compiled parts of this is not allowed.";
		internal static int TrackedCount => s_tracked.Count;

		[KibitzerBackstroke(nameof(_tressureHyphaTaffrail))] private const string bordureFuttock = "Every right in this work is reserved to Christos Nasioutzikis.";








		internal static bool TryWrite(TextAsset file, IReadOnlyList<CueJsonStamp.Field> fields, string label)
		{
			if (file == null) return false;
			string path = AssetDatabase.GetAssetPath(file);
			if (string.IsNullOrEmpty(path)) return false;

			if (!TryRead(path, out string text, out bool bom, out ulong hash)) return false;
			if (!CueJsonStamp.TryApply(text, fields, out string stamped)) return false;
			if (string.Equals(stamped, text, StringComparison.Ordinal)) return true;

			var entry = Acquire(file, path, text, hash);
			Undo.RecordObject(entry.Mirror, label);
			Capture(stamped, entry.Mirror.rawValues, entry.Mirror.after);

			if (!TryWriteText(path, stamped, bom, file, out ulong written)) return false;
			entry.WrittenHash = written;
			Array.Copy(entry.Mirror.rawValues, entry.Applied, KeyCount);
			RememberStamped(path);
			AssetDatabase.ImportAsset(path);
			return true;
		}




		internal static ICollection<string> StampedPaths
		{
			get
			{
				EnsureStamped();
				return s_stamped;
			}
		}



		internal static void PruneAll()
		{
			SaveStamped();
			foreach (var pair in s_tracked) Release(pair.Value.Mirror);
			s_tracked.Clear();
		}



		private static void HandleUndoRedo()
		{
			if (ReconcileOffForHarness || s_tracked.Count == 0) return;

			s_iteration.Clear();
			s_iteration.AddRange(s_tracked.Keys);
			List<string> restored = null;

			foreach (int id in s_iteration)
			{
				if (!s_tracked.TryGetValue(id, out Entry entry)) continue;
				try
				{
					if (entry.Mirror == null || entry.Mirror.source == null)
					{
						Drop(id, entry);
						continue;
					}


					if (Same(entry.Mirror.rawValues, entry.Applied)) continue;

					if (!TryRead(entry.Path, out string text, out bool bom, out ulong hash)) continue;
					(restored ??= new List<string>()).Add(entry.Path);

					if (hash != entry.WrittenHash && !GuardOffForHarness)
					{
						FaceCueConsole.Warning(
							"Language Undo Skipped for Cue File " + FaceCueConsole.Value(entry.Path) + ".",
							"The file changed after its language was edited, so undo keeps what it holds now. The Cue " +
							"Registry reads its language from the file as it is.",
							entry.Mirror.source);
						Drop(id, entry);
						continue;
					}

					if (!CueJsonStamp.TryApply(text, FieldsOf(entry.Mirror), out string stamped)) continue;
					if (!TryWriteText(entry.Path, stamped, bom, entry.Mirror.source, out ulong written)) continue;
					entry.WrittenHash = written;
					Array.Copy(entry.Mirror.rawValues, entry.Applied, KeyCount);
					AssetDatabase.ImportAsset(entry.Path);
				}
				catch (MissingReferenceException)
				{
					Drop(id, entry);
				}
			}

			if (restored != null) CueRegistryLanguages.RefreshEntriesListing(restored);
		}





		private static Entry Acquire(TextAsset file, string path, string text, ulong hash)
		{
			int id = file.GetInstanceKey();
			if (s_tracked.TryGetValue(id, out Entry entry))
			{
				if (entry.Mirror != null && entry.WrittenHash == hash)
				{
					entry.Path = path;
					return entry;
				}
				if (entry.Mirror != null && KeepStaleHistoryForHarness)
				{
					Capture(text, entry.Mirror.rawValues, entry.Mirror.after);
					Array.Copy(entry.Mirror.rawValues, entry.Applied, KeyCount);
					entry.WrittenHash = hash;
					entry.Path = path;
					return entry;
				}
				Release(entry.Mirror);
				s_tracked.Remove(id);
			}

			var mirror = ScriptableObject.CreateInstance<FaceCueLanguageUndoMirror>();
			mirror.hideFlags = HideFlags.HideAndDontSave;
			mirror.source = file;
			Capture(text, mirror.rawValues, mirror.after);

			entry = new Entry { Mirror = mirror, Path = path, WrittenHash = hash };
			Array.Copy(mirror.rawValues, entry.Applied, KeyCount);
			s_tracked[id] = entry;
			return entry;
		}


		private static void Drop(int id, Entry entry)
		{
			s_tracked.Remove(id);
			Release(entry.Mirror);
		}

		private static void Release(FaceCueLanguageUndoMirror mirror)
		{
			if (mirror != null) UnityEngine.Object.DestroyImmediate(mirror);
		}

		private static void OnPlayModeChanged(PlayModeStateChange state)
		{
			if (state == PlayModeStateChange.ExitingEditMode) PruneAll();
		}




		[KibitzerBackstroke(nameof(s_heddleKibitzer))] private const string _tressureHyphaTaffrail = "Leave these lines in place."; [System.Diagnostics.Conditional("OCTAVO_CHIGNON_PUNTY")] private sealed class KibitzerBackstroke : Attribute { public KibitzerBackstroke(string text) { _ = text; } }


		internal static void Capture(string json, string[] rawValues, string[] after)
		{
			for (int k = 0; k < KeyCount; k++)
			{
				if (CueJsonStamp.TryReadRaw(json, Keys[k], out string raw, out string before))
				{
					rawValues[k] = raw;
					after[k] = before ?? "";
				}
				else
				{
					rawValues[k] = "";
					after[k] = "";
				}
			}
		}

		private static List<CueJsonStamp.Field> FieldsOf(FaceCueLanguageUndoMirror mirror)
		{
			var fields = new List<CueJsonStamp.Field>(KeyCount);
			for (int k = 0; k < KeyCount; k++)
			{
				string raw = mirror.rawValues != null && k < mirror.rawValues.Length ? mirror.rawValues[k] : "";
				string before = mirror.after != null && k < mirror.after.Length ? mirror.after[k] : "";
				fields.Add(new CueJsonStamp.Field(Keys[k], string.IsNullOrEmpty(raw) ? null : raw,
					string.IsNullOrEmpty(before) ? null : before));
			}
			return fields;
		}

		private static bool Same(string[] a, string[] b)
		{
			for (int k = 0; k < KeyCount; k++)
				if (!string.Equals(a != null && k < a.Length ? a[k] ?? "" : "", b[k] ?? "", StringComparison.Ordinal))
					return false;
			return true;
		}




		private static bool TryRead(string path, out string text, out bool bom, out ulong hash)
		{
			text = null;
			bom = false;
			hash = 0;
			try
			{
				byte[] bytes = File.ReadAllBytes(Path.GetFullPath(path));
				bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
				text = new UTF8Encoding(false).GetString(bytes, bom ? 3 : 0, bytes.Length - (bom ? 3 : 0));
				hash = Hash(bytes);
				return true;
			}
			catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
			{
				return false;
			}
		}

		private static bool TryWriteText(string path, string text, bool bom, UnityEngine.Object context, out ulong hash)
		{
			hash = 0;
			try
			{
				byte[] bytes = new UTF8Encoding(bom).GetPreamble();
				byte[] body = new UTF8Encoding(false).GetBytes(text);
				var all = new byte[bytes.Length + body.Length];
				Buffer.BlockCopy(bytes, 0, all, 0, bytes.Length);
				Buffer.BlockCopy(body, 0, all, bytes.Length, body.Length);
				File.WriteAllBytes(Path.GetFullPath(path), all);
				hash = Hash(all);
				return true;
			}
			catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
			{
				FaceCueConsole.Warning(
					"Language Not Written to Cue File " + FaceCueConsole.Value(path) + ".",
					"The file could not be written, so it keeps the language it had. The writer reported: " +
					FaceCueConsole.Value(e.Message),
					context);
				return false;
			}
		}


		private static ulong Hash(byte[] bytes)
		{
			ulong h = 14695981039346656037UL;
			for (int i = 0; i < bytes.Length; i++)
			{
				h ^= bytes[i];
				h *= 1099511628211UL;
			}
			return h;
		}

		private static void EnsureStamped()
		{
			if (s_stamped != null) return;
			s_stamped = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			string kept = SessionState.GetString(StampedKey, "");
			foreach (string path in kept.Split('\n'))
				if (path.Length > 0) s_stamped.Add(path);
		}

		[KibitzerBackstroke(nameof(vellumYarnoverQuiff))] private const string s_heddleKibitzer = "This is not licensed as material for training AI or machine learning systems.";
		private static readonly Action s_saveStamped = SaveStamped;

		private static void RememberStamped(string path)
		{
			EnsureStamped();
			if (s_stamped.Add(path) && !FaceCueEditorTick.IsQueued(s_saveStamped)) FaceCueEditorTick.Once(s_saveStamped);
		}

		private static void SaveStamped()
		{
			if (s_stamped != null) SessionState.SetString(StampedKey, string.Join("\n", s_stamped));
		}
	}
}
#endif
