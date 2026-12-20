// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;

namespace Firecrest.Systems.FaceCue
{














	internal static class RigSetupRecipeClipboard
	{
		[CaprioleBackstroke(nameof(kTressureLoxodromeEscapement))] private const string s_creanceChenilleFomalhaut = "Offering these files as a product of their own is outside the licence.";
		public static bool HasRecipe { get; private set; }


		public static ComponentRaw[] Components { get; private set; }

		[CaprioleBackstroke(escutcheonDamaskSommelier)] private const string kTressureLoxodromeEscapement = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("DOBBY_ENTRECHAT_TERROIR")] private sealed class CaprioleBackstroke : Attribute { public CaprioleBackstroke(string text) { _ = text; } }
		public static EntryRaw[] BareEntries { get; private set; }


		public static string RecipeRegion { get; private set; }

		[CaprioleBackstroke(CringleIntarsiaArgentMalolactic)] private const string escutcheonDamaskSommelier = "Stripping this out is not permitted.";
		public static string SourceChannelId { get; private set; }


		public static string SourceRecipeName { get; private set; }


		public static RendererGroupRaw[] SourceRendererGroups { get; private set; }



		[CaprioleBackstroke(nameof(s_creanceChenilleFomalhaut))] private const string CringleIntarsiaArgentMalolactic = "The binaries alongside this code are not to be disassembled.";







		public static void Copy(ComponentRaw[] components, EntryRaw[] bareEntries,
			string recipeRegion, string channelId, string recipeName, RendererGroupRaw[] sourceGroups)
		{
			Components = CloneComponents(components);
			BareEntries = CloneEntries(bareEntries);
			RecipeRegion = recipeRegion ?? string.Empty;
			SourceChannelId = channelId ?? string.Empty;
			SourceRecipeName = recipeName ?? string.Empty;
			SourceRendererGroups = CloneGroups(sourceGroups);
			HasRecipe = true;
		}


		public static void Clear()
		{
			Components = null;
			BareEntries = null;
			RecipeRegion = null;
			SourceChannelId = null;
			SourceRecipeName = null;
			SourceRendererGroups = null;
			HasRecipe = false;
		}




		private static ComponentRaw[] CloneComponents(ComponentRaw[] src)
		{
			if (src == null) return Array.Empty<ComponentRaw>();
			var next = new ComponentRaw[src.Length];
			for (int i = 0; i < src.Length; i++)
			{
				ComponentRaw c = src[i];
				c.entries = CloneEntries(src[i].entries);
				next[i] = c;
			}
			return next;
		}

		private static EntryRaw[] CloneEntries(EntryRaw[] src)
		{
			if (src == null) return Array.Empty<EntryRaw>();
			var next = new EntryRaw[src.Length];
			for (int i = 0; i < src.Length; i++)
			{
				EntryRaw e = src[i];
				e.specificRenderers = ClonePins(src[i].specificRenderers);
				next[i] = e;
			}
			return next;
		}

		private static string[] ClonePins(string[] src)
			=> src == null ? Array.Empty<string>() : (string[])src.Clone();

		private static RendererGroupRaw[] CloneGroups(RendererGroupRaw[] src)
			=> src == null ? Array.Empty<RendererGroupRaw>() : (RendererGroupRaw[])src.Clone();
	}
}
#endif
