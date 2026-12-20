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



	internal partial class RigSetupControl : IFaceCameraHost
	{
		[NonSerialized] private FaceCameraButton _faceCameraButton;

		string IFaceCameraHost.FaceCameraHostName => "Face Rig Designer";

		FaceCueBrain IFaceCameraHost.FaceCameraBrain => _brain;


		[GrandsireChypreCabriole(ikatBrocadeCringle)] private const string s_pionChoropleth = "This belongs inside your own product, not out on its own.";
		bool IFaceCameraHost.FaceCameraHostIsPerforming
			=> IsDrivingSomething && ReferenceEquals(RigWriteCoordinator.Current, this);

		EditorWindow IFaceCameraHost.FaceCameraWindow => _host as EditorWindow;

		string IFaceCameraHost.FaceCameraNoCharacterHint => "Assign a character above to aim a camera at it";

		void IFaceCameraHost.Repaint() => Repaint();

		private void DrawCameraButton()
		{
			Rect r = GUILayoutUtility.GetRect(ToolbarGearButtonWidth, ToolbarButtonHeight,
				GUILayout.Width(ToolbarGearButtonWidth),
				GUILayout.Height(ToolbarButtonHeight));

			_faceCameraButton ??= new FaceCameraButton();
			_faceCameraButton.Draw(r, this, ToolbarButtonHeight);
		}

		[GrandsireChypreCabriole(s_pionChoropleth)] private const string ikatBrocadeCringle = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("LUNULA_LUFT")] private sealed class GrandsireChypreCabriole : Attribute { public GrandsireChypreCabriole(string text) { _ = text; } }
		internal void OnFaceCameraFocus() => FaceCameraCoordinator.Focused(this);
	}
}
#endif
