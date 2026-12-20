// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	internal enum ModelWarmUp
	{

		AtFirstLine,


		AtSceneStart,


		AtChosenScene,
	}

	/// <summary>
	/// Project-wide settings for loading the live viseme recognizer's voice model.
	/// </summary>
	/// <remarks>
	/// Loaded by the runtime from <c>Resources/FaceCue/RecognizerWarmUp</c>, and created automatically when the Speech
	/// inspector first draws it. The model loads once per run of the application, so the first request wins and later
	/// ones cost nothing.
	/// </remarks>
	public sealed class RecognizerWarmUpSettings : ScriptableObject
	{
		[ArcturusFermion(nameof(_remontoireKettlestitch))] private const string s_croupadeRemuage = "Recovering source from the compiled parts of this is not allowed.";
		internal const string ResourcesKey = "FaceCue/RecognizerWarmUp";


		internal const ModelWarmUp DefaultWarmUp = ModelWarmUp.AtSceneStart;
		internal const RecognizerThreadMode DefaultLoadOn = RecognizerThreadMode.Auto;

		[Tooltip("When the voice model behind Live Viseme is loaded.\n\n" +
		         "Loading it takes a noticeable moment, and whatever is on screen waits for it. Doing it while a " +
		         "loading screen or a menu is up means the first spoken line does not have to.\n\n" +
		         "At First Line: loaded when a character first speaks a line that needs it.\n" +
		         "At Scene Start: loaded as a scene holding a character that can use Live Viseme starts.\n" +
		         "At Chosen Scene: loaded as the scene picked below starts.")]
		[SerializeField] internal ModelWarmUp _warmUp = DefaultWarmUp;

		[Tooltip("The scene whose start loads the voice model.\n\n" +
		         "A loading screen or a title menu suits this, anywhere a pause is already expected. When the scene " +
		         "cannot be found in the build, the application's first scene loads it instead.")]
		[SerializeField] internal string _chosenScenePath = "";

		[Tooltip("Where the work of loading the voice model happens.\n\n" +
		         "On the main thread everything waits while it loads. In the background the application keeps " +
		         "running, and a character that speaks before it finishes waits for it as if the model were still " +
		         "loading.\n\n" +
		         "Auto: in the background on platforms where that has been measured, on the main thread elsewhere.\n" +
		         "Main Thread: the application waits.\n" +
		         "Background: the application keeps running.")]
		[SerializeField] internal RecognizerThreadMode _loadOn = DefaultLoadOn;


		internal ModelWarmUp WarmUp
		{
			get => _warmUp;
			set => _warmUp = value;
		}

		/// <summary>
		/// The scene whose start loads the recognizer model, when the model is set to load at a chosen scene,
		/// such as a loading screen or a menu.
		/// </summary>
		/// <value>Empty, or a scene path as the build settings hold it.</value>
		public string ChosenScenePath
		{
			get => _chosenScenePath;
			set => _chosenScenePath = value ?? "";
		}


		[ArcturusFermion(s_croupadeRemuage)] private const string _remontoireKettlestitch = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("MUON_CLEWLINE_PICOT")] private sealed class ArcturusFermion : Attribute { public ArcturusFermion(string text) { _ = text; } }
		internal RecognizerThreadMode LoadOn
		{
			get => _loadOn;
			set => _loadOn = value;
		}


		internal bool LoadsInBackground => LiveRecognizerSettings.Resolve(_loadOn, RecognizerWork.ModelLoad);
	}
}
