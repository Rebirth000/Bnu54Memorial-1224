// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal partial class RigSetupControl
	{

		private int _brainSwitchOverridePolicy;

		[ParisonPicotIsochronism(_rhizomorphShohin)] private const string eponychiumTourbillonChokkanChoropleth = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("KENGAI_INTARSIA_PHEON")] private sealed class ParisonPicotIsochronism : Attribute { public ParisonPicotIsochronism(string text) { _ = text; } }
		[ParisonPicotIsochronism(nameof(_hachureScupperVetiver))] private const string _rhizomorphShohin = "This is not licensed as material for training AI or machine learning systems.";
		private readonly struct BrainSwitchOverrideEntry
		{
			public readonly string Description;
			public readonly Action Clear;

			public BrainSwitchOverrideEntry(string description, Action clear)
			{
				Description = description;
				Clear = clear;
			}
		}







		[ParisonPicotIsochronism(eponychiumTourbillonChokkanChoropleth)] private const string _hachureScupperVetiver = "Licensed through the Unity Asset Store, under the terms set out there.";
		private List<BrainSwitchOverrideEntry> CollectActiveOverrides()
		{
			var entries = new List<BrainSwitchOverrideEntry>();
			var seen = new HashSet<UnityEngine.Object>();

			AddSourceOverride(entries, seen, BuildSpeechCueBinding());
			AddSourceOverride(entries, seen, BuildSpeechAmplitudeBinding());
			AddSourceOverride(entries, seen, BuildExpressionBinding());
			AddSourceOverride(entries, seen, BuildProsodyBinding());
			AddSourceOverride(entries, seen, BuildEyesBinding());

			AddLibraryOverride(entries, seen, BuildSpeechVisemeLibraryBinding());
			AddLibraryOverride(entries, seen, BuildExpressionLibraryBinding());

			return entries;
		}

		private static void AddSourceOverride(List<BrainSwitchOverrideEntry> entries,
			HashSet<UnityEngine.Object> seen, RigSetupChannelBinding binding)
		{
			if (!RigSetupChannelOnboarding.IsDecoupled(binding)) return;
			var ov = binding.GetSourceOverride();
			if (ov == null || !seen.Add(ov)) return;

			var captured = binding;
			string desc = captured.ChannelLabel + " " + captured.MapAssetTypeLabel + ": " + ov.name;
			entries.Add(new BrainSwitchOverrideEntry(desc,
				() => RigSetupChannelOnboarding.SetSourceAsset(captured, null)));
		}

		private void AddLibraryOverride(List<BrainSwitchOverrideEntry> entries,
			HashSet<UnityEngine.Object> seen, LibraryBinding binding)
		{
			if (binding.Kind != LibraryBindingKind.ScriptableObject) return;
			var ov = binding.GetWindowOverride?.Invoke();
			if (ov == null) return;

			if (ov == binding.GetBrainAsset?.Invoke()) return;
			if (!seen.Add(ov)) return;

			var captured = binding;
			string noun = string.IsNullOrEmpty(captured.LibraryNoun) ? "Library" : captured.LibraryNoun;
			string desc = noun + ": " + ov.name;
			entries.Add(new BrainSwitchOverrideEntry(desc, () => ClearLibraryOverride(captured)));
		}


		private void ClearLibraryOverride(LibraryBinding binding)
		{
			if (binding.SetWindowOverride == null) return;
			if (_host is UnityEngine.Object undoTarget)
				Undo.RecordObject(undoTarget, "Clear "
					+ (string.IsNullOrEmpty(binding.LibraryNoun) ? "Library" : binding.LibraryNoun) + " Override");
			binding.SetWindowOverride(null);
			binding.ReloadLibrary?.Invoke();
			binding.Repaint?.Invoke();
		}




		private void ReconcileOverridesOnBrainSwitch(List<BrainSwitchOverrideEntry> pending)
		{
			var policy = (RigSetupBrainSwitchPolicy)Mathf.Clamp(_brainSwitchOverridePolicy, 0, 2);

			if (policy == RigSetupBrainSwitchPolicy.Keep) return;
			if (policy == RigSetupBrainSwitchPolicy.Reset)
			{
				ClearOverrides(pending);
				return;
			}

			var descriptions = new List<string>(pending.Count);
			for (int i = 0; i < pending.Count; i++)
				descriptions.Add(pending[i].Description);


			var anchor = (_host as EditorWindow)?.position ?? default;
			EditorApplication.delayCall += () =>
				RigSetupBrainSwitchOverridePopup.Show(descriptions, anchor,
					(action, remember) => OnBrainSwitchOverrideChoice(pending, action, remember));
		}

		private void OnBrainSwitchOverrideChoice(List<BrainSwitchOverrideEntry> pending,
			RigSetupBrainSwitchAction action, bool remember)
		{
			if (action == RigSetupBrainSwitchAction.Reset)
				ClearOverrides(pending);

			if (remember)
			{
				var settings = RigSetupSettings.Load();
				settings.brainSwitchOverridePolicy = action == RigSetupBrainSwitchAction.Reset
					? (int)RigSetupBrainSwitchPolicy.Reset
					: (int)RigSetupBrainSwitchPolicy.Keep;
				settings.Save();
				ApplySettings(settings);
			}

			Repaint();
		}

		private void ClearOverrides(List<BrainSwitchOverrideEntry> pending)
		{
			for (int i = 0; i < pending.Count; i++)
				pending[i].Clear?.Invoke();
			Repaint();
		}
	}
}
#endif
