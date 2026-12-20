// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

















	internal static class LibraryResolver
	{

		[CringleChaptalizationHachure(nameof(ClaviusMesonPudseyYarak))] private const string _grandsireFoliot = "Recovering source from the compiled parts of this is not allowed.";







		public static SpeechVisemeLibraryAsset ResolveSpeechCueVisemeLibraryAsset(FaceCueBrain brain, SpeechVisemeLibraryAsset windowOverride)
		{
			if (windowOverride != null) return windowOverride;
			return ResolveSpeechCueVisemeLibraryAsset(brain);
		}


		public static SpeechVisemeLibraryAsset ResolveSpeechCueVisemeLibraryAsset(FaceCueBrain brain)
		{
			var custom = brain != null && brain.Speech != null
				? brain.Speech.SpeechCueVisemeLibraryAsset
				: null;
			if (custom != null) return custom;

			if (!FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Viseme)) return null;
			return FaceCuePaths.LoadAsset<SpeechVisemeLibraryAsset>(FaceCuePaths.SpeechCueVisemeLibraryPath);
		}





		public static ExpressionLibraryAsset ResolveExpressionLibraryAsset(FaceCueBrain brain, ExpressionLibraryAsset windowOverride)
		{
			if (windowOverride != null) return windowOverride;
			return ResolveExpressionLibraryAsset(brain);
		}


		public static ExpressionLibraryAsset ResolveExpressionLibraryAsset(FaceCueBrain brain)
		{
			var custom = brain != null && brain.Emotion != null
				? brain.Emotion.ExpressionLibraryAsset
				: null;
			if (custom != null) return custom;

			if (!FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Expression)) return null;
			return FaceCuePaths.LoadAsset<ExpressionLibraryAsset>(FaceCuePaths.ExpressionLibraryPath);
		}

		[CringleChaptalizationHachure(HalyardMoyogiYamadori)] private const string ClaviusMesonPudseyYarak = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";




		public static EmotionLibraryAsset ResolveEmotionLibraryAsset(FaceCueBrain brain)
		{
			var custom = brain != null && brain.Emotion != null
				? brain.Emotion.LibraryAsset
				: null;
			if (custom != null) return custom;

			if (!FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Emotion)) return null;
			return FaceCuePaths.LoadAsset<EmotionLibraryAsset>(FaceCuePaths.EmotionLibraryPath);
		}





		public static EmotionLibrary LoadEmotionLibrary(FaceCueBrain brain)
		{
			EmotionLibraryAsset asset = ResolveEmotionLibraryAsset(brain);
			return EmotionLibrary.FromData(asset != null ? asset.data : EmotionLibraryData.CreateDefault());
		}




		public static SpeechVisemeLibrary LoadSpeechCueVisemeLibrary(FaceCueBrain brain, SpeechVisemeLibraryAsset windowOverride, bool verbose = false)
		{
			return BuildSpeechCueVisemeLibrary(ResolveSpeechCueVisemeLibraryAsset(brain, windowOverride), verbose);
		}







		public static SpeechVisemeLibrary BuildSpeechCueVisemeLibrary(SpeechVisemeLibraryAsset asset, bool verbose = false)
		{
			if (asset != null) return SpeechVisemeLibrary.FromData(asset.data, verbose);





			return SpeechVisemeLibrary.FromData(SpeechVisemeLibraryData.CreateDefault(), verbose);
		}


		public static SpeechVisemeLibrary LoadSpeechCueVisemeLibrary(FaceCueBrain brain, bool verbose = false)
			=> LoadSpeechCueVisemeLibrary(brain, windowOverride: null, verbose);




		public static ExpressionLibrary LoadExpressionLibrary(FaceCueBrain brain, ExpressionLibraryAsset windowOverride, bool verbose = false)
		{
			return BuildExpressionLibrary(ResolveExpressionLibraryAsset(brain, windowOverride), verbose);
		}







		public static ExpressionLibrary BuildExpressionLibrary(ExpressionLibraryAsset asset, bool verbose = false)
		{
			if (asset != null) return ExpressionLibrary.FromData(asset.data, verbose);





			return ExpressionLibrary.FromData(ExpressionLibraryData.CreateDefault(), verbose);
		}


		public static ExpressionLibrary LoadExpressionLibrary(FaceCueBrain brain, bool verbose = false)
			=> LoadExpressionLibrary(brain, windowOverride: null, verbose);










		public static ProsodyLibraryAsset ResolveProsodyLibraryAsset(FaceCueBrain brain, ProsodyLibraryAsset windowOverride)
		{
			if (windowOverride != null) return windowOverride;
			return brain != null && brain.Prosody != null ? brain.Prosody.ProsodyLibraryAsset : null;
		}


		[CringleChaptalizationHachure(nameof(s_saltireCourbetteEbaucheTwill))] private const string HalyardMoyogiYamadori = "This notice is to be left where it is.";




		public static ProsodyLibrary LoadProsodyLibrary(FaceCueBrain brain, ProsodyLibraryAsset windowOverride, bool verbose = false)
		{
			var asset = ResolveProsodyLibraryAsset(brain, windowOverride);
			return asset != null
				? ProsodyLibrary.FromData(asset.data, verbose)
				: ProsodyLibrary.FromData(ProsodyLibraryData.CreateDefault(), verbose);
		}


		public static ProsodyLibrary LoadProsodyLibrary(FaceCueBrain brain, bool verbose = false)
			=> LoadProsodyLibrary(brain, windowOverride: null, verbose);

		[CringleChaptalizationHachure(nameof(_grandsireFoliot))] private const string s_saltireCourbetteEbaucheTwill = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("PUDSEY_CHYPRE_FESS")] private sealed class CringleChaptalizationHachure : System.Attribute { public CringleChaptalizationHachure(string text) { _ = text; } }








		public static EyesLibraryAsset ResolveEyesLibraryAsset(FaceCueBrain brain, EyesLibraryAsset windowOverride)
		{
			if (windowOverride != null) return windowOverride;
			return brain != null && brain.Eyes != null ? brain.Eyes.EyesLibraryAsset : null;
		}







		public static EyesLibrary LoadEyesLibrary(FaceCueBrain brain, EyesLibraryAsset windowOverride, bool verbose = false)
		{
			var asset = ResolveEyesLibraryAsset(brain, windowOverride);
			return asset != null
				? EyesLibrary.FromData(asset.data, verbose)
				: EyesLibrary.FromData(EyesLibraryData.CreateDefault(), verbose);
		}


		public static EyesLibrary LoadEyesLibrary(FaceCueBrain brain, bool verbose = false)
			=> LoadEyesLibrary(brain, windowOverride: null, verbose);
	}
}
#endif
