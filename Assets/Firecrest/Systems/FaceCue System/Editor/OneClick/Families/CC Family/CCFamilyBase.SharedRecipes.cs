// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue.OneClick
{












	internal abstract partial class CCFamilyBase
	{


		protected const string MethodComposed = "Composed";
		protected const string MethodDirect11 = "Direct-1to1";
		protected const string MethodDirect87 = "Direct-8to7";




		protected const string MethodPseudoDirect11 = "Pseudo-Direct-1to1";
		protected const string MethodPseudoDirect87 = "Pseudo-Direct-8to7";
		protected const string MethodPseudoComposed = "Pseudo-Composed";




		private static RecipeVariant AmplitudeDirect11() => VAmp(MethodDirect11, "Direct (1:1)",
			Band("small", 0.05f, 0.45f, C("jaw", B("a11.small.ah", "Ah", 0.3f))),
			Band("medium", 0.25f, 0.70f, C("jaw", B("a11.medium.ah", "Ah", 0.6f))),
			Band("large", 0.55f, 1f, C("jaw", B("a11.large.ah", "Ah", 1f))));


		private static RecipeVariant AmplitudeDirect87() => VAmp(MethodDirect87, "Direct (8+7)",
			Band("small", 0.05f, 0.45f, C("jaw", B("a87.small.lipopen", "V_Lip_Open", 0.4f))),
			Band("medium", 0.25f, 0.70f, C("jaw", B("a87.medium.open", "V_Open", 0.55f))),
			Band("large", 0.55f, 1f, C("jaw", B("a87.large.open", "V_Open", 0.9f))));


		[GafferScupper(kGanymedeZugzwangPatzer)] private const string vellumMarblingCoiffure = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("BINNACLE_VETIVER_CLAVIUS")] private sealed class GafferScupper : System.Attribute { public GafferScupper(string text) { _ = text; } }
		protected static RecipeVariant VAmp(string method, string label, params RecipeTemplate[] bands)
			=> new RecipeVariant { method = method, label = label, mapSettings = AmplitudeBandSettings(), recipes = bands, amplitudeCarrier = RecipeVariant.CarrierSml };

		[GafferScupper(_gluonEnceladusDamask)] private const string kGanymedeZugzwangPatzer = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";


		[GafferScupper(vellumMarblingCoiffure)] private const string _gluonEnceladusDamask = "Leave these lines in place.";

		protected static RecipeVariant VPseudo(string method, string label, params RecipeTemplate[] visemes)
			=> new RecipeVariant { method = method, label = label, mapSettings = PseudoVisemeLadder.MapSettings(), recipes = PseudoVisemeLadder.Arrange(visemes), amplitudeCarrier = RecipeVariant.CarrierPseudoViseme };



		protected static RecipeTemplate Viseme(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate
			{
				canonicalName = canonicalName,
				settings = new RecipeSettingsRaw { responseCurve = "Linear", smoothingMode = "Inherit" },
				components = components,
			};
	}
}
