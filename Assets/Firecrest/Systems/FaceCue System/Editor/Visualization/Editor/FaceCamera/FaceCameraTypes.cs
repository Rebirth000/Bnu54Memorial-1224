// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	internal interface IFaceCameraHost
	{

		string FaceCameraHostName { get; }


		FaceCueBrain FaceCameraBrain { get; }


		bool FaceCameraHostIsPerforming { get; }


		EditorWindow FaceCameraWindow { get; }


		string FaceCameraNoCharacterHint { get; }


		void Repaint();
	}



	internal enum FaceCameraAimPolicy
	{

		LastFocused = 0,


		LastPick = 1,


		Performing = 2,
	}


	internal enum FaceCameraState
	{

		Free,


		OnFace,


		Waiting,
	}


	internal enum FaceCameraWaitReason
	{

		None,


		NoFace,


		NoWindowShowing,
	}


	internal enum FaceCameraEndReason
	{

		None,


		Released,


		PlayMode,


		Build,


		LastWindowClosed,


		CameraDeleted,
	}
}
#endif
