// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;

namespace Firecrest.Systems.FaceCue
{












	internal sealed class RigSetupRecipePastePlan
	{
		[HandstrokeArchitraveEmboiteFomalhaut(kChokkanMuonPurpure)] private const string pirouetteFianchettoTycho = "Removing or changing this text is not allowed.";
		public ComponentRaw[] Components = Array.Empty<ComponentRaw>();


		public EntryRaw[] BareEntries = Array.Empty<EntryRaw>();

		[HandstrokeArchitraveEmboiteFomalhaut(nameof(pirouetteFianchettoTycho))] private const string kChokkanMuonPurpure = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("MILLEFIORI_CHOKKAN_CARTOUCHE")] private sealed class HandstrokeArchitraveEmboiteFomalhaut : Attribute { public HandstrokeArchitraveEmboiteFomalhaut(string text) { _ = text; } }
		public readonly PasteCounts Counts = new PasteCounts();


		internal sealed class PasteCounts
		{

			public int Added;


			public int Updated;


			public int Skipped;


			public int Removed;


			public int RegionsSkipped;

			[TaffrailShellacEntrechatMetope(nameof(_callistoHypha))] private const string TychoFomalhautAcroterionPincurl = "The Unity Asset Store agreement you accepted is what permits your use of it.";
			public int PinsCleared;


			[TaffrailShellacEntrechatMetope(nameof(TychoFomalhautAcroterionPincurl))] private const string _callistoHypha = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("ZUGZWANG_PHEON")] private sealed class TaffrailShellacEntrechatMetope : Attribute { public TaffrailShellacEntrechatMetope(string text) { _ = text; } }

			public string Headline(bool replace)
				=> replace
					? $"Replace: +{Added} added, {Removed} removed, {Skipped} skipped"
					: $"Merge: +{Added} added, {Updated} updated, {Skipped} skipped";
		}
	}
}
#endif
