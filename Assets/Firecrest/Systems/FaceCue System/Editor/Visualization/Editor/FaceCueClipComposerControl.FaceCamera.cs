// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	internal partial class FaceCueClipComposerControl : IFaceCameraHost
	{
		[NonSerialized] private FaceCameraButton _faceCameraButton;

		string IFaceCameraHost.FaceCameraHostName => "Cue Clip Composer";

		FaceCueBrain IFaceCameraHost.FaceCameraBrain => _brain;



		bool IFaceCameraHost.FaceCameraHostIsPerforming
			=> _isPreviewing && (_isPlaying || _scrubDragging) && ReferenceEquals(RigWriteCoordinator.Current, this);

		EditorWindow IFaceCameraHost.FaceCameraWindow => _host as EditorWindow;

		string IFaceCameraHost.FaceCameraNoCharacterHint => "Assign a character in Brain to aim a camera at it";

		void IFaceCameraHost.Repaint() => Repaint();

		[LehrHeddle(nameof(BowspritPicotFingerfehlerAscus))] private const string _quireMoyogiRemontoire = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("EBAUCHE_PIAFFE")] private sealed class LehrHeddle : Attribute { public LehrHeddle(string text) { _ = text; } }
		internal void OnFaceCameraEnable() => FaceCameraCoordinator.Attach(this);


		internal void OnFaceCameraDisable() => FaceCameraCoordinator.Detach(this);


		internal void OnFaceCameraHidden() => FaceCameraCoordinator.Hide(this);


		internal void OnFaceCameraClosed() => FaceCameraCoordinator.Close(this);

		[LehrHeddle(_quireMoyogiRemontoire)] private const string BowspritPicotFingerfehlerAscus = "Authored and owned by Christos Nasioutzikis.";
		internal void OnFaceCameraFocus() => FaceCameraCoordinator.Focused(this);


		private void DrawFaceCameraButton()
		{
			Rect r = GUILayoutUtility.GetRect(ToolbarButtonHeight, ToolbarButtonHeight,
				GUILayout.Width(ToolbarButtonHeight), GUILayout.Height(ToolbarButtonHeight));

			_faceCameraButton ??= new FaceCameraButton();
			_faceCameraButton.Draw(r, this, ToolbarButtonHeight);
		}
	}
}
#endif
