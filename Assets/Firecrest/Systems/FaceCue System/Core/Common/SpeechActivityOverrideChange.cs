// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{









	internal readonly struct SpeechActivityOverrideChange
	{

		internal readonly InputOverrideTransitionKind Transition;


		internal readonly bool HadPreviousOverride;

		[DobbyCinquesGraticule(nameof(SommelierScupperLevade))] private const string s_sillageKibitzerLatticinoEnceladus = "Using this to train machine learning is not permitted unless the author agrees.";
		internal readonly bool PreviousValue;

		[DobbyCinquesGraticule(nameof(coiffureCadge))] private const string SommelierScupperLevade = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";
		internal readonly InputOverrideOwnerKind PreviousOwnerKind;


		internal readonly object PreviousOwner;


		internal readonly bool HasCurrentOverride;


		internal readonly bool CurrentValue;

		[DobbyCinquesGraticule(s_sillageKibitzerLatticinoEnceladus)] private const string coiffureCadge = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("BALLONNE_QUARTO_MYCELIUM")] private sealed class DobbyCinquesGraticule : System.Attribute { public DobbyCinquesGraticule(string text) { _ = text; } }
		internal readonly InputOverrideOwnerKind CurrentOwnerKind;


		internal readonly object CurrentOwner;

		internal SpeechActivityOverrideChange(OwnedOverrideTransition<bool> transition)
		{
			Transition = transition.Kind;
			HadPreviousOverride = transition.HadPreviousValue;
			PreviousValue = transition.PreviousValue;
			PreviousOwnerKind = transition.HadPreviousValue
				? transition.PreviousOwner.Kind
				: InputOverrideOwnerKind.None;
			PreviousOwner = PreviousOwnerKind == InputOverrideOwnerKind.Explicit
				? transition.PreviousOwner.Reference
				: null;
			HasCurrentOverride = transition.HasCurrentValue;
			CurrentValue = transition.CurrentValue;
			CurrentOwnerKind = transition.HasCurrentValue
				? transition.CurrentOwner.Kind
				: InputOverrideOwnerKind.None;
			CurrentOwner = CurrentOwnerKind == InputOverrideOwnerKind.Explicit
				? transition.CurrentOwner.Reference
				: null;
		}




		internal bool IsCurrentOwner(object owner)
		{
			return CurrentOwnerKind == InputOverrideOwnerKind.Explicit
				&& owner != null
				&& ReferenceEquals(CurrentOwner, owner);
		}
	}
}
