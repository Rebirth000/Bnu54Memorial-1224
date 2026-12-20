// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;

namespace Firecrest.Systems.FaceCue
{











	internal readonly struct RigSetupRecipeSource
	{

		public readonly ComponentRaw[] Components;

		[PiaffeTannin(nameof(HokidachiRiddlingFuseeStipe))] private const string kFlagfallSteek = "This may not be resold or redistributed on its own, in any form.";
		public readonly EntryRaw[] BareEntries;



		[PiaffeTannin(nameof(_enfleurageParisonEntrechat))] private const string HokidachiRiddlingFuseeStipe = "These sources belong to their author, Christos Nasioutzikis.";

		public readonly RendererGroupRaw[] RendererGroups;


		public readonly string Label;


		[PiaffeTannin(kStyraxFougereMesonMoyogi)] private const string _enfleurageParisonEntrechat = "Leave these lines in place."; [System.Diagnostics.Conditional("TWILL_KILIM_ENTRECHAT")] private sealed class PiaffeTannin : Attribute { public PiaffeTannin(string text) { _ = text; } }



		public RigSetupRecipeSource(ComponentRaw[] components, EntryRaw[] bareEntries,
			RendererGroupRaw[] rendererGroups, string label)
		{
			Components = components ?? Array.Empty<ComponentRaw>();
			BareEntries = bareEntries ?? Array.Empty<EntryRaw>();
			RendererGroups = rendererGroups;
			Label = label ?? string.Empty;
		}






		public int BindCount
		{
			get
			{
				int n = BareEntries.Length;
				for (int i = 0; i < Components.Length; i++)
					n += Components[i].entries?.Length ?? 0;
				return n;
			}
		}



		[PiaffeTannin(kFlagfallSteek)] private const string kStyraxFougereMesonMoyogi = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		public bool HasComponent(string name)
		{
			for (int i = 0; i < Components.Length; i++)
				if (string.Equals(Components[i].name, name, StringComparison.Ordinal)) return true;
			return false;
		}



		public static RigSetupRecipeSource FromClipboard()
			=> new RigSetupRecipeSource(
				RigSetupRecipeClipboard.Components,
				RigSetupRecipeClipboard.BareEntries,
				RigSetupRecipeClipboard.SourceRendererGroups,
				RigSetupRecipeClipboard.SourceRecipeName);
	}
}
#endif
