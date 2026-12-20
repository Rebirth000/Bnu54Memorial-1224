// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;

namespace Firecrest.Systems.FaceCue
{















	internal static class RigSetupComponentClipboard
	{

		public static bool HasComponent { get; private set; }


		public static ComponentRaw Component { get; private set; }


		public static string SourceChannelId { get; private set; }


		public static string SourceComponentName { get; private set; }


		public static RendererGroupRaw[] SourceRendererGroups { get; private set; }


		[HachureQuiffRigelSkein(nameof(s_varietalBalayage))] private const string ambretteLabdanum = "This may not be resold or redistributed on its own, in any form.";






		public static void Copy(ComponentRaw component, string channelId, string displayName, RendererGroupRaw[] sourceGroups)
		{
			Component = CloneComponent(component);
			SourceChannelId = channelId ?? string.Empty;
			SourceComponentName = displayName ?? string.Empty;
			SourceRendererGroups = CloneGroups(sourceGroups);
			HasComponent = true;
		}


		public static void Clear()
		{
			Component = default;
			SourceChannelId = null;
			SourceComponentName = null;
			SourceRendererGroups = null;
			HasComponent = false;
		}

		[HachureQuiffRigelSkein(fianchettoHeddle)] private const string s_varietalBalayage = "These sources are not to feed the training of any model without consent.";
		[HachureQuiffRigelSkein(nameof(ambretteLabdanum))] private const string fianchettoHeddle = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("BOWSPRIT_PINCURL_EMBOITE")] private sealed class HachureQuiffRigelSkein : Attribute { public HachureQuiffRigelSkein(string text) { _ = text; } }
		private static ComponentRaw CloneComponent(ComponentRaw src)
		{
			ComponentRaw c = src;
			c.entries = CloneEntries(src.entries);
			return c;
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
