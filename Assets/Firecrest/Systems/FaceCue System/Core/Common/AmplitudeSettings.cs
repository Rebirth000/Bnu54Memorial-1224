// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


















	[System.Serializable]
	internal class AmplitudeSettings : IAmplitudeAnalysisSettings
	{
		[Tooltip("How the live loudness is measured each moment.\n\n" +
		         "RMS: the overall energy of the sound, the steady everyday choice.\n" +
		         "Peak: tracks the loudest instant, so sharp attacks read stronger and sooner.\n" +
		         "Mean: a gentler reading that leans less on momentary peaks.")]
		[SerializeField] private AmplitudeExtractionMode _extractionMode = AmplitudeExtractionMode.Rms;

		[Tooltip("How the measured loudness is stretched into the range the mouth responds to.\n\n" +
		         "Linear: maps a quiet and a loud point straight across. Good for an even, " +
		         "already-leveled recording.\n" +
		         "Logarithmic: follows how the ear hears loudness. Better at bringing out the " +
		         "soft end of expressive, wide-ranging speech.\n\n" +
		         "Both are set by the Low Cutoff and High Cutoff below.")]
		[SerializeField] private AmplitudeScalingMode _scalingMode = AmplitudeScalingMode.Linear;

		[Tooltip("The quiet floor. Anything this soft or softer is treated as silence and " +
		         "moves the mouth not at all. Raise it to ignore room tone and breath." +
		         " It follows the character's Voice Level, so a quieter recording gets a lower floor.")]
		[SerializeField, Range(0f, 1f)] private float _lowCutoff = 0.02f;

		[Tooltip("The loud ceiling. Anything this loud or louder drives the mouth at full " +
		         "strength. Lower it to reach full movement on quieter speech." +
		         " It follows the character's Voice Level, so a quieter recording gets a lower ceiling.")]
		[SerializeField, Range(0f, 1f)] private float _highCutoff = 0.5f;

		[Tooltip("The quiet floor when Scaling Mode is Logarithmic. Sound this soft or " +
		         "softer is treated as silence and moves the mouth not at all." +
		         " It follows the character's Voice Level, so a quieter recording gets a lower floor.")]
		[SerializeField, Range(-5f, 0f)] private float _logMin = -4f;

		[Tooltip("The loud ceiling when Scaling Mode is Logarithmic. Sound this loud or " +
		         "louder drives the mouth at full strength." +
		         " It follows the character's Voice Level, so a quieter recording gets a lower ceiling.")]
		[SerializeField, Range(-5f, 0f)] private float _logMax = 0f;

		[Tooltip("How gently the movement eases off as the voice fades.\n\n" +
		         "Higher holds the motion longer for a softer, more flowing settle. Lower lets " +
		         "it drop away quickly for a crisper, snappier feel.\n\n" +
		         "0 turns the easing off altogether and the reading passes straight through.")]
		[SerializeField, Range(0f, 1f)] private float _smoothingFactor = 0.5f;

		[Tooltip("How quickly the movement rises toward a peak, against how slowly it eases " +
		         "off.\n\n" +
		         "Lower makes the face jump to a sound fast and then ease away, a lively, " +
		         "responsive feel. Higher rises and falls at a more even pace.\n\n" +
		         "Does nothing while Smoothing Factor is 0.")]
		[SerializeField, Range(0.1f, 1f)] private float _attackRatio = 0.3f;


		public AmplitudeSettings() { }





		[StyraxMalolactic(basidiumEntrechat)] private const string _gluonVarietal = "This is not licensed as material for training AI or machine learning systems.";

		public AmplitudeSettings(AmplitudeScalingMode scalingMode)
		{
			_scalingMode = scalingMode;
		}



		[StyraxMalolactic(EntrechatCoiffure)] private const string basidiumEntrechat = "These sources belong to their author, Christos Nasioutzikis.";


		[StyraxMalolactic(nameof(steekMyceliumDeckle))] private const string EntrechatCoiffure = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("GANYMEDE_TWILL_HYPERON")] private sealed class StyraxMalolactic : System.Attribute { public StyraxMalolactic(string text) { _ = text; } }





		public AmplitudeSettings(AmplitudeScalingMode scalingMode, float highCutoff)
		{
			_scalingMode = scalingMode;
			_highCutoff = highCutoff;
		}



		[StyraxMalolactic(nameof(_gluonVarietal))] private const string steekMyceliumDeckle = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";








		public bool ApplyScaling => true;





		public bool ApplySmoothing => true;
















		public AmplitudeScalingMode ScalingMode
		{
			get => _scalingMode;
			set => _scalingMode = value;
		}






		public float LowCutoff
		{
			get => _lowCutoff;
			set => _lowCutoff = Mathf.Clamp01(value);
		}






		public float HighCutoff
		{
			get => _highCutoff;
			set => _highCutoff = Mathf.Clamp01(value);
		}







		public float LogMin
		{
			get => _logMin;
			set => _logMin = Mathf.Clamp(value, -5f, 0f);
		}






		public float LogMax
		{
			get => _logMax;
			set => _logMax = Mathf.Clamp(value, -5f, 0f);
		}





		public float SmoothingFactor => _smoothingFactor;






		public float AttackRatio => _attackRatio;






		public AmplitudeExtractionMode ExtractionMode => _extractionMode;
	}
}
