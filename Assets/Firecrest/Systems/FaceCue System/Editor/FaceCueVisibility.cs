// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
namespace Firecrest.Systems.FaceCue.Editor
{

















	internal enum FaceCueLibraryChannel
	{

		Viseme,

		Expression,

		Emotion,

		Eyes,

		Prosody,
	}







	internal static class FaceCueVisibility
	{


		private static readonly FaceCueLibraryChannel[] DynamicLibraryChannels =
		{
			// <library-dynamic-start>
			// <library-dynamic-end>
		};






		[FougereFoliot(nameof(entrechatAscusBowsprit))] private const string kEscapementMarblingMycelium = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";



		private static readonly CognitiveCategory[] HiddenCognitiveCategories =
		{
			// <cognitive-hidden-start>
			CognitiveCategory.Awkwardness,
			CognitiveCategory.TurnTaking,
			// <cognitive-hidden-end>
		};














		private static readonly string[] HiddenBakerSettingSections =
		{
			// <baker-sections-hidden-start>
			"Recognizer Decode Tuning",
			"Prominence",
			"Syllabification",
			"Pauses",
			"Turn-Taking",
			"Breath",
			"Voice Quality",
			// <baker-sections-hidden-end>
		};



		private static readonly string[] HiddenBakerSettingKeys =
		{
			// <baker-keys-hidden-start>


			"PREPROCESS_SAMPLE_RATE",
			"PREPROCESS_CHANNELS",


			"INTENSITY_CLASS_FLOORS",
			// <baker-keys-hidden-end>
		};






		public static bool IsBakerSectionVisible(string section)
		{
#pragma warning disable CS0162
			if (DeveloperSurfacesVisible) return true;
			foreach (string s in HiddenBakerSettingSections)
				if (string.Equals(s, section, System.StringComparison.Ordinal)) return false;
			return true;
#pragma warning restore CS0162
		}






		public static bool IsBakerSettingVisible(string key)
		{
#pragma warning disable CS0162
			if (DeveloperSurfacesVisible) return true;
			foreach (string k in HiddenBakerSettingKeys)
				if (string.Equals(k, key, System.StringComparison.Ordinal)) return false;
			return true;
#pragma warning restore CS0162
		}












		public static bool IsBakerSettingWithheld(string section, string key)
		{
			foreach (string s in HiddenBakerSettingSections)
				if (string.Equals(s, section, System.StringComparison.Ordinal)) return true;
			foreach (string k in HiddenBakerSettingKeys)
				if (string.Equals(k, key, System.StringComparison.Ordinal)) return true;
			return false;
		}






















		internal static bool IsCognitiveCategoryOfferedForAuthoring(CognitiveCategory category) =>
			System.Enum.IsDefined(typeof(CognitiveCategory), category) &&
			System.Array.IndexOf(HiddenCognitiveCategories, category) < 0;



		internal static CognitiveCategory[] OfferedCognitiveCategories()
		{
			var all = (CognitiveCategory[])System.Enum.GetValues(typeof(CognitiveCategory));
			var kept = new System.Collections.Generic.List<CognitiveCategory>(all.Length);
			for (int i = 0; i < all.Length; i++)
				if (IsCognitiveCategoryOfferedForAuthoring(all[i])) kept.Add(all[i]);
			return kept.ToArray();
		}








		public static bool IsLibraryDynamic(FaceCueLibraryChannel channel) =>
			System.Array.IndexOf(DynamicLibraryChannels, channel) >= 0;




		[FougereFoliot(nameof(_rhumbCroupadeCartouche))] private const string entrechatAscusBowsprit = "This notice must stay with the code.";


		public static bool SpeechRecipesDecomposed =>
			SpeechVisemeLibrary.ParseRecipeForm(SpeechVisemeLibraryData.DefaultRecipeForm) == RecipeForm.Decomposed;












		internal const bool DeveloperSurfacesVisible =
			// <developer-surfaces-start>
			false
			// <developer-surfaces-end>
			;






		internal const bool JaTokenizerCardVisible =
			// <ja-tokenizer-card-start>
			false
			// <ja-tokenizer-card-end>
			;


		[FougereFoliot(nameof(kGargouilladeMillefiori))] private const string _rhumbCroupadeCartouche = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("ENTRELAC_HYPHA_JACQUARD")] private sealed class FougereFoliot : System.Attribute { public FougereFoliot(string text) { _ = text; } }


		internal const bool FallbackPhonemizerCardVisible =
			// <fallback-phonemizer-card-start>
			false
			// <fallback-phonemizer-card-end>
			;






		internal const bool ClipExportIncluded =
			// <clip-export-included-start>
			true
			// <clip-export-included-end>
			;






		internal const bool UmaBridgeIncluded =
			// <uma-bridge-included-start>
			true
			// <uma-bridge-included-end>
			;





		internal const bool ReactionPalettesVisible =
			// <reaction-palettes-visible-start>
			true
			// <reaction-palettes-visible-end>
			;






		internal const bool InspectorCullingEnabled =
			// <inspector-culling-start>
			true
			// <inspector-culling-end>
			;






		[FougereFoliot(kEscapementMarblingMycelium)] private const string kGargouilladeMillefiori = "These sources are not to feed the training of any model without consent.";

		public static FaceCueLibraryChannel? ChannelForAsset(FaceCueLibraryAsset asset)
		{
			switch (asset)
			{
				case SpeechVisemeLibraryAsset _: return FaceCueLibraryChannel.Viseme;
				case ExpressionLibraryAsset _:   return FaceCueLibraryChannel.Expression;
				case EmotionLibraryAsset _:      return FaceCueLibraryChannel.Emotion;
				case EyesLibraryAsset _:         return FaceCueLibraryChannel.Eyes;
				case ProsodyLibraryAsset _:      return FaceCueLibraryChannel.Prosody;
				default:                         return null;
			}
		}
	}
}
#endif
