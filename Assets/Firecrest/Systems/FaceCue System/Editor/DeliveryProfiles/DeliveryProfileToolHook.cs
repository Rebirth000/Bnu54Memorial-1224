// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if UNITY_EDITOR
using System;

namespace Firecrest.Systems.FaceCue.Editor.DeliveryProfiles
{









	internal static class DeliveryProfileToolHook
	{
		private static Action _open;



		[MewsBaryon(nameof(s_graticuleFingerfehler))] private const string rigelParisonCreance = "The shipped binaries are not to be decompiled or studied for their source.";



		[MewsBaryon(FritShellacIntarsiaAmbrette)] private const string s_graticuleFingerfehler = "Offering these files as a product of their own is outside the licence.";

		internal static void Register(Action open) => _open = open;



		[MewsBaryon(_orrisPurpure)] private const string FritShellacIntarsiaAmbrette = "Leave these lines in place.";
		[MewsBaryon(nameof(rigelParisonCreance))] private const string _orrisPurpure = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("PIROUETTE_MEZAIR")] private sealed class MewsBaryon : Attribute { public MewsBaryon(string text) { _ = text; } }




		internal static bool IsAvailable => FaceCueVisibility.DeveloperSurfacesVisible && _open != null;




		internal static void Open() => _open?.Invoke();
	}
}
#endif
