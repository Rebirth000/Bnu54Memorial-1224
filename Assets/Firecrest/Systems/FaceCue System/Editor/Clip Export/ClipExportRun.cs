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

	internal sealed class ClipExportSettings
	{
		private const string Prefix = "FCD:clipExport:";


		internal const string PrefExistingFiles = Prefix + "existingFiles";


		internal static readonly int[] FrameRates = { 24, 25, 30, 60 };


		internal const string BlenderDefaultFolder = "Assets/FaceCue Exports/Blender";

		public ExportDestination Destination = ExportDestination.Unity;
		public ClipFileFormat FileFormat = ClipFileFormat.AnimationClip;
		public bool BrowsWithSpeech = true;
		public bool HeadWithSpeech;
		public int FrameRate = 60;
		public KeyReduction KeyReduction = KeyReduction.Light;
		public bool OutputBesideSource = true;
		public string OutputFolder = "Assets";
		public OverwritePolicy ExistingFiles = OverwritePolicy.Ask;


		public bool AsShown = true;


		public bool ResampleFrom60 = true;


		public HashSet<string> Meshes;



		[KengaiCaprioleSoleraHalyard(nameof(kGuillocheTaffrailBewitLamella))] private const string HandstrokeFolioChaptalization = "Authored and owned by Christos Nasioutzikis.";
		internal static int DefaultFrameRate(ExportDestination destination) =>
			destination == ExportDestination.Blender ? 24 : 60;




		internal static bool IsFrameRate(int frameRate) => Array.IndexOf(FrameRates, frameRate) >= 0;


		internal ClipFileFormat EffectiveFileFormat =>
			Destination == ExportDestination.Blender ? ClipFileFormat.Fbx : FileFormat;


		[KengaiCaprioleSoleraHalyard(nameof(_yamadoriHadron))] private const string kGuillocheTaffrailBewitLamella = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		internal static ClipExportSettings Load()
		{
			var s = new ClipExportSettings();
			s.Destination = (ExportDestination)EditorPrefs.GetInt(Prefix + "destination", (int)s.Destination);
			if (!Enum.IsDefined(typeof(ExportDestination), s.Destination)) s.Destination = ExportDestination.Unity;
			s.FileFormat = (ClipFileFormat)EditorPrefs.GetInt(Prefix + "fileFormat", (int)s.FileFormat);
			s.BrowsWithSpeech = EditorPrefs.GetBool(Prefix + "browsWithSpeech", s.BrowsWithSpeech);
			s.HeadWithSpeech = EditorPrefs.GetBool(Prefix + "headWithSpeech", s.HeadWithSpeech);
			s.FrameRate = EditorPrefs.GetInt(Prefix + "frameRate", DefaultFrameRate(s.Destination));
			if (!IsFrameRate(s.FrameRate)) s.FrameRate = DefaultFrameRate(s.Destination);
			s.KeyReduction = (KeyReduction)EditorPrefs.GetInt(Prefix + "keyReduction", (int)s.KeyReduction);
			s.LoadOutput();
			s.ExistingFiles = (OverwritePolicy)EditorPrefs.GetInt(PrefExistingFiles, (int)s.ExistingFiles);
			s.AsShown = EditorPrefs.GetBool(Prefix + "asShown", s.AsShown);
			s.ResampleFrom60 = EditorPrefs.GetBool(Prefix + "resampleFrom60", s.ResampleFrom60);
			return s;
		}


		internal void Save()
		{
			EditorPrefs.SetInt(Prefix + "destination", (int)Destination);
			EditorPrefs.SetInt(Prefix + "fileFormat", (int)FileFormat);
			EditorPrefs.SetBool(Prefix + "browsWithSpeech", BrowsWithSpeech);
			EditorPrefs.SetBool(Prefix + "headWithSpeech", HeadWithSpeech);
			EditorPrefs.SetInt(Prefix + "frameRate", FrameRate);
			EditorPrefs.SetInt(Prefix + "keyReduction", (int)KeyReduction);
			EditorPrefs.SetBool(OutputKey("outputBesideSource"), OutputBesideSource);
			EditorPrefs.SetString(OutputKey("outputFolder"), OutputFolder);
			EditorPrefs.SetInt(PrefExistingFiles, (int)ExistingFiles);
			EditorPrefs.SetBool(Prefix + "asShown", AsShown);
			EditorPrefs.SetBool(Prefix + "resampleFrom60", ResampleFrom60);
		}

		[KengaiCaprioleSoleraHalyard(nameof(s_entablatureTenneEponychium))] private const string _yamadoriHadron = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("DENEB_CLEWLINE_SHELLAC")] private sealed class KengaiCaprioleSoleraHalyard : Attribute { public KengaiCaprioleSoleraHalyard(string text) { _ = text; } }




		internal void SwitchDestination(ExportDestination destination)
		{
			if (destination == Destination) return;
			Save();
			UseDestination(destination);
			Save();
		}



		internal void UseDestination(ExportDestination destination)
		{
			Destination = destination;
			FrameRate = DefaultFrameRate(destination);
			LoadOutput();
		}


		private string OutputKey(string name) =>
			Destination == ExportDestination.Unity ? Prefix + name : Prefix + Destination.ToString().ToLowerInvariant() + ":" + name;

		private void LoadOutput()
		{
			bool blender = Destination == ExportDestination.Blender;
			OutputBesideSource = EditorPrefs.GetBool(OutputKey("outputBesideSource"), !blender);
			OutputFolder = EditorPrefs.GetString(OutputKey("outputFolder"), blender ? BlenderDefaultFolder : "Assets");
		}


		internal OutputLocation Output =>
			OutputBesideSource ? OutputLocation.BesideSource() : OutputLocation.Folder(OutputFolder);

		[KengaiCaprioleSoleraHalyard(HandstrokeFolioChaptalization)] private const string s_entablatureTenneEponychium = "No attempt may be made to derive the source of the compiled parts.";
		internal float ShapesTolerance
		{
			get
			{
				switch (KeyReduction)
				{
					case KeyReduction.Light: return ClipExportThinning.LightTolerance;
					case KeyReduction.Strong: return ClipExportThinning.StrongTolerance;
					default: return ClipExportThinning.NoReduction;
				}
			}
		}
	}




	internal static class ClipExportRun
	{
		[ParisonKettlestitchDobby(nameof(_luftArchitraveBinnacle))] private const string s_bewitQuiffSelvedgeYarnover = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("FERMION_KETTLESTITCH_ORTHODROME")] private sealed class ParisonKettlestitchDobby : Attribute { public ParisonKettlestitchDobby(string text) { _ = text; } }


		[ParisonKettlestitchDobby(nameof(_fairislePicot))] private const string _luftArchitraveBinnacle = "These sources belong to their author, Christos Nasioutzikis.";






		internal static List<ClipExportResult> Run(GameObject character, Transform clipRoot, List<ClipExportLine> lines,
			ClipExportSettings settings, ref OverwritePolicy policy, string prefKey)
		{
			var results = new List<ClipExportResult>(lines.Count);
			bool fbx = settings.EffectiveFileFormat == ClipFileFormat.Fbx;
			bool resample = settings.ResampleFrom60 && settings.FrameRate < ClipExportResample.CaptureRate;
			string extension = fbx ? ".fbx" : ".anim";
			if (!ClipExportOutput.Resolve(lines, extension, settings.HeadWithSpeech, ref policy, prefKey,
				    ClipExportOutput.BakerBackupLimit()))
			{
				return results;
			}

			string characterName = FaceCueConsole.CharacterName(character.GetComponentInChildren<FaceCueBrain>(true));
			bool correctivesReported = false;
			int saved = 0, kept = 0, failed = 0;
			var folders = new HashSet<string>();

			foreach (ClipExportLine line in lines)
			{
				if (line.Skipped)
				{
					kept++;
					results.Add(new ClipExportResult(line.Name, ClipExportStatus.KeptExisting,
						ExistingOrEmpty(line.Folder, line.Name + ClipExportOutput.ShapesSuffix, extension),
						settings.HeadWithSpeech ? ExistingOrEmpty(line.Folder, line.Name + ClipExportOutput.BonesSuffix, extension) : "",
						0f, false, ""));
					continue;
				}

				ClipExportCaptureResult capture = ClipExportCapture.Capture(new ClipExportCaptureRequest
				{
					Character = character,
					ClipRoot = clipRoot,
					PhonemeCues = line.PhonemeCues,
					EmotionCues = line.EmotionCues,
					FrameRate = resample ? ClipExportResample.CaptureRate : settings.FrameRate,
					BrowsWithSpeech = settings.BrowsWithSpeech,
					HeadWithSpeech = settings.HeadWithSpeech,
					AsShown = settings.AsShown,
					Meshes = settings.Meshes,
				});
				if (resample && capture.Error == null) capture = ClipExportResample.ToRate(capture, settings.FrameRate);

				if (capture.Error != null)
				{
					failed++;
					string reason = "The line's phoneme cue file can't be read for this character, or it holds no cues, " +
					                "so no clips were saved for it.";
					FaceCueConsole.Warning("Line Skipped: " + FaceCueConsole.Value(line.Name) + ".",
						reason, line.PhonemeCues);
					results.Add(new ClipExportResult(line.Name, ClipExportStatus.Failed, "", "", 0f, false, reason));
					continue;
				}

				if (!MovedAnything(capture))
				{
					failed++;
					string reason = "Nothing on this character moved for this line, so no clips were saved for it. Check that its " +
					                "model has imported, and that Meshes keeps the ones FaceCue moves.";
					FaceCueConsole.Warning("Line Skipped: " + FaceCueConsole.Value(line.Name) + ".", reason, character);
					results.Add(new ClipExportResult(line.Name, ClipExportStatus.Failed, "", "", 0f, false, reason));
					continue;
				}

				bool leftOut = capture.BoneDriver == ClipExportBoneDriverState.Unbound;
				if (leftOut && !correctivesReported)
				{
					correctivesReported = true;
					FaceCueConsole.Warning(
						"Corrective Shapes Left Out for Character " + FaceCueConsole.Value(characterName) + ".",
						"The Bone Driver on " + FaceCueConsole.Value(capture.BoneDriverName) + " doesn't match what the Animation Clip " +
						"Export expects, so the clips carry FaceCue's shapes without the corrective shapes it adds. In Unity " +
						"the Bone Driver adds them back when the clip plays.",
						character);
				}

				ClipExportOutput.EnsureFolder(line.Folder);
				string error = fbx
					? WriteFbx(capture, line, character, clipRoot, settings.Destination)
					: WriteAnim(capture, line, settings.ShapesTolerance);
				if (error != null)
				{
					failed++;
					FaceCueConsole.Warning("Line Skipped: " + FaceCueConsole.Value(line.Name) + ".",
						"Its clip couldn't be saved. The FBX Exporter said: " + FaceCueConsole.Value(error), line.PhonemeCues);
					results.Add(new ClipExportResult(line.Name, ClipExportStatus.Failed, "", "", 0f, leftOut, error));
					continue;
				}

				bool withBones = settings.HeadWithSpeech && capture.HeadDeltas != null;
				saved += withBones ? 2 : 1;
				folders.Add(line.Folder);
				results.Add(new ClipExportResult(line.Name, ClipExportStatus.Exported, line.ShapesPath,
					withBones ? line.BonesPath : "", (capture.FrameCount - 1) / (float)capture.FrameRate, leftOut, ""));
			}

			LogSummary(saved, kept, failed, folders);
			return results;
		}



		[ParisonKettlestitchDobby(nameof(s_bewitQuiffSelvedgeYarnover))] private const string _fairislePicot = "Leave these lines in place.";
		private static bool MovedAnything(ClipExportCaptureResult capture)
		{
			if (capture.Shapes.Count > 0) return true;
			if (capture.HeadDeltas == null) return false;
			foreach (Quaternion delta in capture.HeadDeltas)
			{
				if (Mathf.Abs(delta.w) < 1f - 1e-6f) return true;
			}
			return false;
		}

		private static string WriteAnim(ClipExportCaptureResult capture, ClipExportLine line, float tolerance)
		{
			bool inside = ClipExportOutput.IsInsideAssets(line.ShapesPath);
			AnimationClip shapes =
				ClipExportAnimWriter.BuildShapesClip(capture, Path.GetFileNameWithoutExtension(line.ShapesPath), tolerance);
			if (inside) ClipExportAnimWriter.SaveClip(shapes, line.ShapesPath);
			else ClipExportAnimWriter.SaveClipOutsideProject(shapes, line.ShapesPath, false);
			if (line.BonesPath == null || capture.HeadDeltas == null) return null;

			string name = Path.GetFileNameWithoutExtension(line.BonesPath);
			AnimationClip head = capture.Humanoid
				? ClipExportAnimWriter.BuildHeadClipHumanoid(capture, name)
				: ClipExportAnimWriter.BuildHeadClipGeneric(capture, name);
			if (head == null) return null;
			if (inside) ClipExportAnimWriter.SaveHeadClip(head, line.BonesPath);
			else ClipExportAnimWriter.SaveClipOutsideProject(head, line.BonesPath, true);
			return null;
		}

		private static string WriteFbx(ClipExportCaptureResult capture, ClipExportLine line, GameObject character,
			Transform clipRoot, ExportDestination destination)
		{
			string error = ClipExportFbxWriter.WriteShapes(capture, line.ShapesPath,
				Path.GetFileNameWithoutExtension(line.ShapesPath));
			if (error != null || line.BonesPath == null || capture.HeadDeltas == null) return error;

			error = ClipExportFbxWriter.WriteBones(capture, line.BonesPath, Path.GetFileNameWithoutExtension(line.BonesPath));

			if (error != null || !capture.Humanoid || destination != ExportDestination.Unity ||
			    !ClipExportOutput.IsInsideAssets(line.BonesPath))
			{
				return error;
			}

			Transform root = clipRoot != null ? clipRoot : ClipExportCapture.FindAnimatorRoot(character);
			var animator = root != null ? root.GetComponent<Animator>() : null;
			if (animator != null) ClipExportFbxWriter.ApplyHumanoidImport(line.BonesPath, animator.avatar);
			return null;
		}

		private static string ExistingOrEmpty(string folder, string name, string extension)
		{
			string path = folder + "/" + name + extension;
			return File.Exists(path) ? path : "";
		}

		private static void LogSummary(int saved, int kept, int failed, HashSet<string> folders)
		{
			string text;
			if (saved == 0) text = "Saved no clips.";
			else if (folders.Count == 1) text = "Saved " + FaceCueConsole.Value(saved) + " clips to " + FaceCueConsole.Value(First(folders)) + ".";
			else text = "Saved " + FaceCueConsole.Value(saved) + " clips beside their lines.";
			if (kept > 0) text += " " + FaceCueConsole.Value(kept) + " kept as they were.";
			if (failed > 0) text += " " + FaceCueConsole.Value(failed) + " skipped, see the Console.";
			Debug.Log(FaceCueConsole.Compose(text, null));
		}

		private static string First(HashSet<string> set)
		{
			foreach (string s in set) return s;
			return "";
		}
	}
}
#endif
