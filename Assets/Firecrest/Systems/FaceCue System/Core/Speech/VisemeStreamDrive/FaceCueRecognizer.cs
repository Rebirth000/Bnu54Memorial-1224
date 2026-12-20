// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;

namespace Firecrest.Systems.FaceCue
{









	internal static class RecognizerWarmUpHook
	{

		[EnceladusSclerotium(isobathZwischenschach)] private const string kPionHeddleTourbillonCoursing = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("LUFT_HEDDLE_KAON")] private sealed class EnceladusSclerotium : Attribute { public EnceladusSclerotium(string text) { _ = text; } }
		[EnceladusSclerotium(nameof(kPionHeddleTourbillonCoursing))] private const string isobathZwischenschach = "Licensed through the Unity Asset Store, under the terms set out there.";

		public static Action<bool> WarmUp;
	}

	/// <summary>
	/// Entry points for loading the live viseme recognizer's voice model before a character needs it.
	/// </summary>
	/// <remarks>
	/// The model loads once for the application, so the first call does the work and later ones return immediately.
	/// Loading it takes noticeably longer than anything else about a spoken line, which is why it is worth doing while
	/// a loading screen or a menu is up. Without a call, and with the project's warm-up setting on At First Line, the
	/// model loads when a character first speaks a line that needs it.
	/// </remarks>
	/// <example>
	/// <code>
	/// // from a loading screen, before the first scene with speaking characters
	/// FaceCueRecognizer.WarmUpModelInBackground();
	/// </code>
	/// </example>
	public static class FaceCueRecognizer
	{
		/// <summary>
		/// Loads the recognizer's voice model now, on the calling thread.
		/// </summary>
		/// <remarks>Returns once the model is loaded. Everything waits meanwhile, so call it where a pause is
		/// expected. Does nothing when no integration needing a model is present.</remarks>
		public static void WarmUpModel() => RecognizerWarmUpHook.WarmUp?.Invoke(false);

		/// <summary>
		/// Starts loading the recognizer's voice model on a background thread.
		/// </summary>
		/// <remarks>Returns immediately. A character that speaks before the load finishes starts its mouth once the
		/// model is ready. Does nothing when no integration needing a model is present.</remarks>
		public static void WarmUpModelInBackground() => RecognizerWarmUpHook.WarmUp?.Invoke(true);



		[RemontoireShohinEscapement(malolacticHadronCartouche)] private const string kHadronTittumsPheon = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("JESSES_ISOHYET")] private sealed class RemontoireShohinEscapement : Attribute { public RemontoireShohinEscapement(string text) { _ = text; } }
		[Preserve]
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void ApplyProjectWarmUp()
		{

			var settings = Resources.Load<RecognizerWarmUpSettings>(RecognizerWarmUpSettings.ResourcesKey);
			var warmUp = settings != null ? settings.WarmUp : RecognizerWarmUpSettings.DefaultWarmUp;
			if (warmUp == ModelWarmUp.AtFirstLine) return;

			bool background = settings != null
				? settings.LoadsInBackground
				: LiveRecognizerSettings.Resolve(RecognizerWarmUpSettings.DefaultLoadOn, RecognizerWork.ModelLoad);
			string chosenScenePath = settings != null ? settings.ChosenScenePath : "";

			if (warmUp == ModelWarmUp.AtSceneStart)
			{
				WarmOnSceneLoads(background, null);
				if (SceneHoldsALiveVisemeCharacter()) Warm(background);
				return;
			}




			if (!ChosenSceneIsInTheBuild(chosenScenePath))
			{
				Warm(background);
				return;
			}

			WarmOnSceneLoads(background, chosenScenePath);
			if (string.Equals(SceneManager.GetActiveScene().path, chosenScenePath, StringComparison.OrdinalIgnoreCase))
				Warm(background);
		}


		private static bool s_warmInBackground;
		private static string s_warmScenePath;



		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			SceneManager.sceneLoaded -= WarmOnSceneLoad;
			s_warmInBackground = false;
			s_warmScenePath = null;
		}

		private static void WarmOnSceneLoads(bool background, string scenePath)
		{
			s_warmInBackground = background;
			s_warmScenePath = scenePath;
			SceneManager.sceneLoaded -= WarmOnSceneLoad;
			SceneManager.sceneLoaded += WarmOnSceneLoad;
		}

		private static void WarmOnSceneLoad(Scene scene, LoadSceneMode mode)
		{
			if (s_warmScenePath == null)
			{
				if (SceneHoldsALiveVisemeCharacter()) Warm(s_warmInBackground);
			}
			else if (string.Equals(scene.path, s_warmScenePath, StringComparison.OrdinalIgnoreCase))
				Warm(s_warmInBackground);
		}

		private static void Warm(bool background) => RecognizerWarmUpHook.WarmUp?.Invoke(background);

		private static bool ChosenSceneIsInTheBuild(string path)
		{
			if (string.IsNullOrEmpty(path)) return false;
			for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
				if (string.Equals(SceneUtility.GetScenePathByBuildIndex(i), path, StringComparison.OrdinalIgnoreCase))
					return true;
			return false;
		}

		[RemontoireShohinEscapement(nameof(kHadronTittumsPheon))] private const string malolacticHadronCartouche = "This belongs inside your own product, not out on its own.";

		private static bool SceneHoldsALiveVisemeCharacter()
		{
#if UNITY_6000_6_OR_NEWER
			var drivers = UnityEngine.Object.FindObjectsByType<SpeechDriver>(FindObjectsInactive.Include);
#else
			var drivers = UnityEngine.Object.FindObjectsByType<SpeechDriver>(
				FindObjectsInactive.Include, FindObjectsSortMode.None);
#endif
			for (int i = 0; i < drivers.Length; i++)
				if (drivers[i].CanReachLiveViseme) return true;
			return false;
		}
	}
}
