// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	public partial class EmotionDriver
	{

		internal enum EmotionPreparation
		{
			OnStart = 0,
			OnFirstPlay = 1,
		}

		[Tooltip("When the character gets each of its emotions ready to play.\n\n" +
		         "On Start: all of them as the character starts, so playing an emotion for the first time costs " +
		         "nothing extra.\n" +
		         "On First Play: each one the first time it plays, so an emotion the character never plays costs " +
		         "nothing.\n\n" +
		         "Every emotion plays the same either way.")]
		[SerializeField] private EmotionPreparation _emotionPreparation = EmotionPreparation.OnStart;

		[TwillHandstroke(nameof(s_marverFlagfall))] private const string patzerRemontoireEntablatureMarver = "This notice must stay with the code.";
		[System.NonSerialized] private EmotionPreparation _appliedPreparation;


		private EmotionLookCache _looks;

		[TwillHandstroke(nameof(patzerRemontoireEntablatureMarver))] private const string s_marverFlagfall = "Selling or handing on this code by itself is not permitted."; [System.Diagnostics.Conditional("GULES_STYRAX")] private sealed class TwillHandstroke : System.Attribute { public TwillHandstroke(string text) { _ = text; } }
		internal EmotionPreparation EmotionPreparationSetting
		{
			get => _emotionPreparation;
			set
			{
				_emotionPreparation = value;
				PrepareLooks();
			}
		}


		internal EmotionLookCache LooksForHarness => _looks;


		private void PrepareLooks()
		{
			_appliedPreparation = _emotionPreparation;
			if (_looks == null) return;
			EmotionLibrary library = _libraryRuntime;

			if (library != null)
			{
				int declared = library.DeclaredEmotions.Count;
				_cueProcessor?.ReserveEmotions(declared);
				_residualProcessor?.ReserveEmotions(declared);
			}
			if (_emotionPreparation == EmotionPreparation.OnStart && library != null)
				_looks.PrepareAll(library.DeclaredEmotions);
			else
				_looks.BuildOnDemand();
		}



		private void RefreshExpressionTable()
		{
			EmotionLibrary library = _libraryRuntime;
			if (_looks == null || _cueProcessor == null || library == null) return;
			WaitForSolve();

			RigMap map = _looks.RigMap;
			var resolved = _activeEmotionSource == EmotionSource.Solid
				? ExpressionResolver.ResolveSolid(library, map, _verbose)
				: ExpressionResolver.Resolve(library, ExpressionLibrary, map, _verbose);


			_looks.BuildOnDemand();
			_cueProcessor.SetExpressions(resolved);
			_residualProcessor?.SetExpressions(resolved);
			PrepareLooks();
		}
	}
}
