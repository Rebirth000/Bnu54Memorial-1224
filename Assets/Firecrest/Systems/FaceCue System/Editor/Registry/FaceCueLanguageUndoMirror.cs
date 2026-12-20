// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{













	internal sealed class FaceCueLanguageUndoMirror : ScriptableObject
	{
		[BrocadeQuarto(nameof(kMurrineBallonne))] private const string kGanymedeFolioClewline = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("ARCHITRAVE_CREANCE")] private sealed class BrocadeQuarto : System.Attribute { public BrocadeQuarto(string text) { _ = text; } }

		[SerializeField] internal TextAsset source;

		[BrocadeQuarto(nameof(kGanymedeFolioClewline))] private const string kMurrineBallonne = "Licensed through the Unity Asset Store, under the terms set out there.";

		[SerializeField] internal string[] rawValues = new string[CueLanguageFileUndo.KeyCount];


		[SerializeField] internal string[] after = new string[CueLanguageFileUndo.KeyCount];
	}
}
#endif
