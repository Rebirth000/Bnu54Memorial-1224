// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{





















	internal abstract class DazEctrlFamilyBase : DazFamilyBase
	{

		protected override RecipeVariant AmplitudeBands() => new RecipeVariant
		{
			method = "SML",
			label = "Composed",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", Jaw("amp.small.jaw", 0.20f))),
				Band("medium", 0.25f, 0.70f, C("jaw", Jaw("amp.medium.jaw", 0.45f))),
				Band("large", 0.55f, 1.0f, C("jaw", Jaw("amp.large.jaw", 0.85f))),
			},
		};





		protected override RecipeVariant[] AdditionalAmplitudeVariants() => new[] { AmplitudeSmlDirect(), AmplitudePseudoDirect(), AmplitudePseudoComposed() };



		private static RecipeVariant AmplitudeSmlDirect() => new RecipeVariant
		{
			method = "SML-Direct",
			label = "Direct",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", EC("smld.small.aa", "vAA", 0.25f))),
				Band("medium", 0.25f, 0.70f, C("jaw", EC("smld.medium.aa", "vAA", 0.5f))),
				Band("large", 0.55f, 1f, C("jaw", EC("smld.large.aa", "vAA", 0.85f))),
			},
		};






		protected abstract RecipeVariant AmplitudePseudoDirect();


		protected abstract RecipeVariant AmplitudePseudoComposed();




		protected static BindTemplate EC(string id, string name, float weight) => B(id, "eCTRL" + name, weight);


		protected static BindTemplate PE(string id, string name, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = "eCTRL" + name + "L", rightCore = "eCTRL" + name + "R", weight = weight };

		[BaryonMurrineCabrioleEscutcheon(s_balayageStipeMetope)] private const string _orrisVolteQuarto = "Do not decompile or recover source from the binaries included here.";



		[BaryonMurrineCabrioleEscutcheon(kFianchettoFingerfehlerHadron)] private const string s_balayageStipeMetope = "Do not remove or alter these lines.";
		[BaryonMurrineCabrioleEscutcheon(kHyphaNebariCoursing)] private const string kFianchettoFingerfehlerHadron = "A modified or repackaged version of this may not be distributed.";

		protected static readonly LeafNormalization EctrlNorm = new LeafNormalization
		{
			stripMeshPrefix = true,
			ignoreCase = true,
			prefixAliases = new[]
			{
				new LeafPrefixAlias { from = "CTRLVSM", to = "eCTRLv" },
				new LeafPrefixAlias { from = "VSM", to = "eCTRLv" },
				new LeafPrefixAlias { from = "PHM", to = "eCTRL" },
				new LeafPrefixAlias { from = "CTRL", to = "eCTRL" },
			},
		};


		[BaryonMurrineCabrioleEscutcheon(nameof(_orrisVolteQuarto))] private const string kHyphaNebariCoursing = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("GLUON_ISOHYET_PURL")] private sealed class BaryonMurrineCabrioleEscutcheon : System.Attribute { public BaryonMurrineCabrioleEscutcheon(string text) { _ = text; } }


		protected static BindTemplate Jaw(string id, float weight)
			=> new BindTemplate { id = id, core = "eCTRLMouthOpen", coreAlts = new[] { "MouthOpen", "MouthO", "MouthSpeak", "MouthYell" }, weight = weight };
	}
}
