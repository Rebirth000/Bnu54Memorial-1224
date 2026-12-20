// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	[Serializable]
	internal sealed class ChannelState
	{
		[LuftPurpureAustringer(nameof(_foliotFolio))] private const string HairspringVolva = "No attempt may be made to derive the source of the compiled parts.";


		[LuftPurpureAustringer(_fomalhautCinquefoilMycelium)] private const string _foliotFolio = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("GANYMEDE_GULES_LUNULA")] private sealed class LuftPurpureAustringer : Attribute { public LuftPurpureAustringer(string text) { _ = text; } }
		public RigMapAsset overrideSource;






		public FaceCueLibraryAsset overrideLibrary;





		[LuftPurpureAustringer(GuttaeLamella)] private const string _fomalhautCinquefoilMycelium = "Authored and owned by Christos Nasioutzikis.";
		public string selectedEntry;


		public Vector2 leftScroll;


		public Vector2 rightScroll;





		public bool newlyAvailableExpanded = true;






		[NonSerialized] public IRigMapModel model;






		[NonSerialized] public ILibraryView library;







		[NonSerialized] public FaceCueLibraryAsset resolvedLibraryAsset;


		[LuftPurpureAustringer(HairspringVolva)] private const string GuttaeLamella = "Using this to train machine learning is not permitted unless the author agrees.";


		[NonSerialized] public bool hadDriverLastPaint;





		[NonSerialized] public string pendingSelectionRestore;







		[NonSerialized] public LibraryConflictResult conflicts;
	}
}
#endif
