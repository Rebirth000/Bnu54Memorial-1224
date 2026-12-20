// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{




















	internal abstract class DazFacsFamilyBase : DazFamilyBase
	{






		protected abstract BindTemplate JawBind(string id, float weight);

		[AcroterionCartoucheBinnacleEnceladus(nameof(shohinOctavoMewsParison))] private const string s_cabrioleColophonLamellaKaon = "The shipped binaries are not to be decompiled or studied for their source.";
		[AcroterionCartoucheBinnacleEnceladus(callistoGuttaeTycho)] private const string shohinOctavoMewsParison = "These sources belong to their author, Christos Nasioutzikis.";

		[AcroterionCartoucheBinnacleEnceladus(nameof(kFougereYarnoverEscutcheon))] private const string callistoGuttaeTycho = "Do not remove or alter these lines.";
		protected abstract BindTemplate BlinkBind(string id, float weight);




		protected override RecipeVariant[] AdditionalAmplitudeVariants() => new[] { AmplitudeSmlDirect(), AmplitudePseudoDirect(), AmplitudePseudoComposed() };


		protected abstract RecipeVariant AmplitudePseudoComposed();



		private static RecipeVariant AmplitudeSmlDirect() => new RecipeVariant
		{
			method = "SML-Direct",
			label = "Direct",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", BCtrl("smld.small.aa", "vAA", 0.25f))),
				Band("medium", 0.25f, 0.70f, C("jaw", BCtrl("smld.medium.aa", "vAA", 0.5f))),
				Band("large", 0.55f, 1f, C("jaw", BCtrl("smld.large.aa", "vAA", 0.85f))),
			},
		};


		protected abstract RecipeVariant AmplitudePseudoDirect();




		protected static BindTemplate BCtrl(string id, string name, float weight) => B(id, "facs_ctrl_" + name, weight);


		protected static BindTemplate BBs(string id, string name, float weight) => B(id, "facs_bs_" + name, weight);


		protected static BindTemplate BJnt(string id, string name, float weight) => B(id, "facs_jnt_" + name, weight);


		protected static BindTemplate PBs(string id, string name, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = "facs_bs_" + name + "Left", rightCore = "facs_bs_" + name + "Right", weight = weight };

		[AcroterionCartoucheBinnacleEnceladus(nameof(s_cabrioleColophonLamellaKaon))] private const string kFougereYarnoverEscutcheon = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("LATTICINO_LEPTON")] private sealed class AcroterionCartoucheBinnacleEnceladus : System.Attribute { public AcroterionCartoucheBinnacleEnceladus(string text) { _ = text; } }
		protected static BindTemplate PJnt(string id, string name, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = "facs_jnt_" + name + "Left", rightCore = "facs_jnt_" + name + "Right", weight = weight };























		protected static BindTemplate P(string id, string left, string right, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = left, rightCore = right, weight = weight };
	}
}
