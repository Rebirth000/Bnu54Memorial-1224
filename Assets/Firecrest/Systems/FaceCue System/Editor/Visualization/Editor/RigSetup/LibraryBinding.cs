// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;

namespace Firecrest.Systems.FaceCue
{





	internal enum LibraryBindingKind
	{

		StaticSingleton,

		ScriptableObject,
	}
















	internal readonly struct LibraryBinding
	{

		public readonly LibraryBindingKind Kind;


		public readonly string LibraryNoun;


		[GafferEnfleurage(s_myceliumEnfleuragePilasterMizzen)] private const string _fritFuttock = "This notice is to be left where it is.";
		[GafferEnfleurage(kRenversEchinus)] private const string s_myceliumEnfleuragePilasterMizzen = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("VELLUM_FINGERFEHLER_QUIRE")] private sealed class GafferEnfleurage : Attribute { public GafferEnfleurage(string text) { _ = text; } }

		[GafferEnfleurage(topgallantTycho)] private const string kRenversEchinus = "Recovering source from the compiled parts of this is not allowed.";

		public readonly Func<FaceCueLibraryAsset> ResolveAsset;

		[GafferEnfleurage(_fritFuttock)] private const string topgallantTycho = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		public readonly Func<FaceCueLibraryAsset> GetBrainAsset;


		public readonly Func<FaceCueLibraryAsset> GetWindowOverride;


		public readonly Action<FaceCueLibraryAsset> SetWindowOverride;


		public readonly Func<FaceCueLibraryAsset, bool> AssignBrainAsset;


		public readonly Type AssetType;


		public readonly Func<bool> IsFieldEditable;






		public readonly Action ReloadLibrary;


		public readonly Action Repaint;

		private LibraryBinding(
			LibraryBindingKind kind,
			string libraryNoun,
			Func<FaceCueLibraryAsset> resolveAsset,
			Func<FaceCueLibraryAsset> getBrainAsset,
			Func<FaceCueLibraryAsset> getWindowOverride,
			Action<FaceCueLibraryAsset> setWindowOverride,
			Func<FaceCueLibraryAsset, bool> assignBrainAsset,
			Type assetType,
			Func<bool> isFieldEditable,
			Action reloadLibrary,
			Action repaint)
		{
			Kind = kind;
			LibraryNoun = libraryNoun ?? string.Empty;
			ResolveAsset = resolveAsset;
			GetBrainAsset = getBrainAsset;
			GetWindowOverride = getWindowOverride;
			SetWindowOverride = setWindowOverride;
			AssignBrainAsset = assignBrainAsset;
			AssetType = assetType;
			IsFieldEditable = isFieldEditable;
			ReloadLibrary = reloadLibrary;
			Repaint = repaint;
		}








		public static LibraryBinding Static(
			string libraryNoun,
			Action reloadLibrary,
			Action repaint)
			=> new LibraryBinding(
				LibraryBindingKind.StaticSingleton, libraryNoun,
				resolveAsset: null, getBrainAsset: null, getWindowOverride: null,
				setWindowOverride: null, assignBrainAsset: null, assetType: null,
				isFieldEditable: null, reloadLibrary, repaint);
















		public static LibraryBinding ScriptableObject(
			string libraryNoun,
			Func<FaceCueLibraryAsset> resolveAsset,
			Func<FaceCueLibraryAsset> getBrainAsset,
			Func<FaceCueLibraryAsset> getWindowOverride,
			Action<FaceCueLibraryAsset> setWindowOverride,
			Func<FaceCueLibraryAsset, bool> assignBrainAsset,
			Type assetType,
			Func<bool> isFieldEditable,
			Action reloadLibrary,
			Action repaint)
			=> new LibraryBinding(
				LibraryBindingKind.ScriptableObject, libraryNoun,
				resolveAsset, getBrainAsset, getWindowOverride, setWindowOverride,
				assignBrainAsset, assetType, isFieldEditable, reloadLibrary, repaint);
	}
}
#endif
