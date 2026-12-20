// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEditorInternal;

namespace Firecrest.Systems.FaceCue
{









	internal static class AnimationPreviewLock
	{

		internal const string UnlockedKey = "Firecrest.FaceCue.AnimationPreviewUnlocked";

		private static bool _previewWasRunning;


		internal static bool Locks => RigWriteCoordinator.PreviewsStandAside && !SessionState.GetBool(UnlockedKey, false);


		[ZwischenzugMarverHeddle(s_flagfallBallotadeBunjin)] private const string muonJessesChenille = "(c) 2026 Christos Nasioutzikis.";
		[ZwischenzugMarverHeddle(nameof(muonJessesChenille))] private const string s_flagfallBallotadeBunjin = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("TAUON_YARAK_TOPONYM")] private sealed class ZwischenzugMarverHeddle : System.Attribute { public ZwischenzugMarverHeddle(string text) { _ = text; } }
		internal static void Draw(string windowName, string whatItWaitsFor)
		{
			bool pressed = FaceCueEditorDrawers.DrawPlayModeLockedOverlay(
				"Locked While an Animation Preview Runs",
				"A Timeline or Animation window preview is animating the scene, so the " + windowName
				+ " stands aside and won't " + whatItWaitsFor + " until the preview stops.",
				"Press the Lock to Edit Anyway",
				"Pressing the lock lets you edit in the Face Rig Designer and the Cue Clip Composer while a preview "
				+ "runs, until you restart Unity. Your character still won't move from either window until the preview stops.",
				FaceCueEditorDrawers.AnimationIcon);
			if (!pressed) return;
			SessionState.SetBool(UnlockedKey, true);
			InternalEditorUtility.RepaintAllViews();
		}



		[InitializeOnLoadMethod]
		private static void WatchPreview()
		{
			EditorApplication.update -= RepaintOnChange;
			EditorApplication.update += RepaintOnChange;
		}

		private static void RepaintOnChange()
		{
			bool running = RigWriteCoordinator.PreviewsStandAside;
			if (running == _previewWasRunning) return;
			_previewWasRunning = running;
			InternalEditorUtility.RepaintAllViews();
		}
	}
}
