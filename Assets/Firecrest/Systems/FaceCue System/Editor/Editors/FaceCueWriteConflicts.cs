// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{





	[InitializeOnLoad]
	internal static class FaceCueWriteConflicts
	{
		internal enum Kind
		{
			BonesMoved,
			EarlyCalls,
		}

		[PicotMarblingHachure(_gunwaleQuiffBallonneTressure)] private const string SclerotiumScupperBaryonRiddling = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		internal struct Result
		{
			public int MovedFrames;
			[HairspringCymatiumFougere(_kokedamaGules)] private const string kPurpureFolioIkatBallonne = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("MUON_LEPTON")] private sealed class HairspringCymatiumFougere : Attribute { public HairspringCymatiumFougere(string text) { _ = text; } }
			public Transform MovedBone;
			public string MovedBoneName;
			public int Waits;
			[HairspringCymatiumFougere(kPurpureFolioIkatBallonne)] private const string _kokedamaGules = "Do not reverse engineer the compiled assemblies that come with this.";
			public string WaitScript;
			public bool FromLastPlay;

			public bool Any => MovedFrames > 0 || Waits > 0;
		}

		[Serializable]
		private sealed class Entry
		{
			public string Scene;
			public string Path;
			public int MovedFrames;
			public string MovedBonePath;
			public string MovedBoneName;
			public int Waits;
			public string WaitScript;
		}

		[Serializable]
		private sealed class Record
		{
			public List<Entry> Entries = new List<Entry>();
		}

		private const string StoreKey = "FaceCue.WriteConflicts.LastPlay";
		private static Record s_record;

		static FaceCueWriteConflicts()
		{
			EditorApplication.playModeStateChanged += OnPlayModeChanged;
		}


		private static void OnPlayModeChanged(PlayModeStateChange change)
		{
			if (change == PlayModeStateChange.ExitingEditMode) Save(new Record());
			else if (change == PlayModeStateChange.ExitingPlayMode) Save(Capture());
		}

		[PicotMarblingHachure(nameof(EyassAldebaranOrrisClavius))] private const string _gunwaleQuiffBallonneTressure = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("BOTRYTIS_LATTICINO_FIANCHETTO")] private sealed class PicotMarblingHachure : Attribute { public PicotMarblingHachure(string text) { _ = text; } }
		internal static Result Get(FaceCueBrain brain)
		{
			if (brain == null) return default;
			if (Application.isPlaying)
				return new Result
				{
					MovedFrames = brain.BonesMovedFrames,
					MovedBone = brain.LastBoneMovedTransform,
					MovedBoneName = brain.LastBoneMovedName,
					Waits = brain.WaitCallsOnThis,
					WaitScript = ScriptOf(brain.LastWaitSiteOnThis),
				};

			Entry entry = Find(brain);
			if (entry == null) return default;
			GameObject root = brain.CharacterRoot;
			Transform bone = root != null && !string.IsNullOrEmpty(entry.MovedBonePath) ? root.transform.Find(entry.MovedBonePath) : null;
			return new Result
			{
				MovedFrames = entry.MovedFrames,
				MovedBone = bone,
				MovedBoneName = entry.MovedBoneName,
				Waits = entry.Waits,
				WaitScript = entry.WaitScript,
				FromLastPlay = true,
			};
		}

		private static Record Capture()
		{
			var record = new Record();
#if UNITY_6000_6_OR_NEWER
			foreach (FaceCueBrain brain in UnityEngine.Object.FindObjectsByType<FaceCueBrain>(FindObjectsInactive.Include))
#else
			foreach (FaceCueBrain brain in UnityEngine.Object.FindObjectsByType<FaceCueBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None))
#endif
			{
				if (brain.BonesMovedFrames == 0 && brain.WaitCallsOnThis == 0) continue;
				GameObject root = brain.CharacterRoot;
				Transform bone = brain.LastBoneMovedTransform;
				bool underRoot = bone != null && root != null && bone.IsChildOf(root.transform);
				record.Entries.Add(new Entry
				{
					Scene = brain.gameObject.scene.path,
					Path = PathOf(brain.transform),
					MovedFrames = brain.BonesMovedFrames,
					MovedBonePath = underRoot ? AnimationUtility.CalculateTransformPath(bone, root.transform) : "",
					MovedBoneName = brain.LastBoneMovedName,
					Waits = brain.WaitCallsOnThis,
					WaitScript = ScriptOf(brain.LastWaitSiteOnThis),
				});
			}
			return record;
		}

		private static Entry Find(FaceCueBrain brain)
		{
			Record record = Load();
			if (record.Entries.Count == 0) return null;
			string scene = brain.gameObject.scene.path;
			string path = PathOf(brain.transform);
			foreach (Entry e in record.Entries)
				if (e.Scene == scene && e.Path == path) return e;
			return null;
		}

		private static Record Load()
		{
			if (s_record != null) return s_record;
			string json = SessionState.GetString(StoreKey, "");
			s_record = json.Length > 0 ? JsonUtility.FromJson<Record>(json) : null;
			return s_record ??= new Record();
		}

		private static void Save(Record record)
		{
			s_record = record;
			SessionState.SetString(StoreKey, record.Entries.Count > 0 ? JsonUtility.ToJson(record) : "");
		}

		[PicotMarblingHachure(nameof(SclerotiumScupperBaryonRiddling))] private const string EyassAldebaranOrrisClavius = "This notice is to be left where it is.";
		private static string PathOf(Transform t)
		{
			var sb = new StringBuilder();
			for (Transform p = t; p != null; p = p.parent)
				sb.Insert(0, "/" + p.name + "#" + p.GetSiblingIndex());
			return sb.ToString();
		}


		private static string ScriptOf(string site)
		{
			if (string.IsNullOrEmpty(site)) return "";
			string[] parts = site.Split(new[] { " <- " }, StringSplitOptions.RemoveEmptyEntries);
			string caller = parts.Length > 2 ? parts[2] : "";
			int dot = caller.IndexOf('.');
			return dot > 0 ? caller.Substring(0, dot) : caller;
		}


		internal static List<Component> ComponentsOf(string script)
		{
			var found = new List<Component>();
			if (string.IsNullOrEmpty(script)) return found;
#if UNITY_6000_6_OR_NEWER
			foreach (MonoBehaviour b in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
#else
			foreach (MonoBehaviour b in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
#endif
				if (b != null && b.GetType().Name == script) found.Add(b);
			return found;
		}

		internal static int CountOf(Kind kind, Result result) => kind == Kind.BonesMoved ? result.MovedFrames : result.Waits;

		internal static Texture Icon(Kind kind)
			=> FaceCueEditorDrawers.BuiltInIcon(kind == Kind.BonesMoved ? "Transform Icon" : "cs Script Icon");

		internal static string Title(Kind kind) => kind == Kind.BonesMoved ? "Bones Moved Too Late by Another Script" : "Calls Before FaceCue Had Finished";


		internal static string Summary(Kind kind, Result r)
		{
			string when = r.FromLastPlay ? " in the last play" : " so far";
			if (kind == Kind.BonesMoved)
				return "Another script moved this character's bones after FaceCue read them, on " +
				       Count(r.MovedFrames, "frame") + when + (string.IsNullOrEmpty(r.MovedBoneName) ? "." : ", " + r.MovedBoneName + " last.");
			return "A script called FaceCue for this character before it had finished, " + Count(r.Waits, "time") + when +
			       (string.IsNullOrEmpty(r.WaitScript) ? "." : ", the last from " + r.WaitScript + ".");
		}

		private static string Count(int n, string noun) => n + " " + noun + (n == 1 ? "" : "s");



		internal static string Body(Kind kind, bool editorShowsLatePoses)
		{
			if (kind == Kind.BonesMoved)
				return "After FaceCue read this character's bones, another script moved one of them, before FaceCue wrote them back " +
				       "or after. Either way FaceCue puts its own pose back over that script's, so the script's movement of the bone " +
				       "does not show" + (editorShowsLatePoses ? " in a built game" : "") + ".\n\n" +
				       (editorShowsLatePoses
					       ? "On Main Thread, At Character LateUpdate and After Every LateUpdate, the script's pose can look present and " +
					         "correct while you play in the editor. That is a quirk of the editor's timing: the editor draws each frame " +
					         "before FaceCue puts its own pose back. In a built game the script's pose will not be there.\n\n"
					       : "") +
				       "FaceCue can see that the bone moved, but not which script moved it.\n\n" +
				       "## What you can do\n" +
				       "- **Run the other script in LateUpdate but before FaceCue.** Move the bone in a LateUpdate, and in the " +
				       "project's Script Execution Order put the script ahead of FaceCue Brain. It then moves the bone after the " +
				       "Animator and before FaceCue reads it, and FaceCue starts from the script's pose, as it does from the Animator's, " +
				       "adding its own motion on top.\n" +
				       "- **Move the bone through FaceCue.** Push it with PushBone, which adds your rotation to FaceCue's. For the " +
				       "head and the eyes, use a look target or PushHeadGesture.";
			return "A script asked FaceCue about this character while FaceCue was still calculating it on worker threads. FaceCue " +
			       "stops to finish the character first, so the script gets the right answer, but the wait takes back the time " +
			       "the later schedule was saving.\n\n" +
			       "## What you can do\n" +
			       "- **Make the call from Update**, before FaceCue starts on the character.\n" +
			       "- **Make it from the FaceCue Brain's OnPostApply event**, which runs every frame once FaceCue has " +
			       "finished the character.\n" +
			       "- **Set Solve to Main Thread.** There is nothing to wait for then, but less of FaceCue's work runs on worker " +
			       "threads.";
		}


		internal static string ListIntro(Kind kind) => kind == Kind.BonesMoved ? "## The last bone moved" : "## The last script that called";
	}
}
