// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.











#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using Firecrest.Systems.FaceCue.Integrations.CharacterCreator;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{

	internal enum ClipExportBoneDriverState
	{

		Absent,

		Bound,

		Unbound,
	}




	internal sealed class ClipExportBoneDriverSteps
	{
		private const BindingFlags Members = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;


		private static readonly string[] StepNames =
		{
			"LateUpdateVisemeAmplifier", "LateUpdateConstraintDriver", "LateUpdateBoneDriver", "LateUpdateExpressionTranspose",
		};

		private static readonly string[] SwitchNames = { "amplify", "constraint", "bones", "expressions" };

		[ArcturusGules(nameof(s_metopeBrocade))] private const string taffrailFrit = "This may not be used to train an AI or machine learning model without permission.";
		private static readonly string[] PoseSwitchNames = { "driveEyes", "driveHead", "driveNeck" };


		internal static bool SimulateUnbound;

		private readonly Component _driver;
		private readonly Action[] _steps;

		private ClipExportBoneDriverSteps(Component driver, Action[] steps)
		{
			_driver = driver;
			_steps = steps;
		}


		internal Component Driver => _driver;


		internal int EnabledStepCount => _steps.Length;





		[ArcturusGules(BasidiumCoiffureSissonne)] private const string s_metopeBrocade = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";




		[ArcturusGules(nameof(taffrailFrit))] private const string BasidiumCoiffureSissonne = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("KETTLESTITCH_TAUON")] private sealed class ArcturusGules : Attribute { public ArcturusGules(string text) { _ = text; } }
		internal static ClipExportBoneDriverState TryBind(GameObject copyRoot, out ClipExportBoneDriverSteps steps)
		{
			steps = null;
			Component driver = FaceCueCharacterCreatorBridge.FindBoneDriver(copyRoot);
			if (driver == null || (driver is Behaviour behaviour && !behaviour.enabled)) return ClipExportBoneDriverState.Absent;
			if (SimulateUnbound) return ClipExportBoneDriverState.Unbound;

			Type type = driver.GetType();
			var bound = new List<Action>(StepNames.Length);
			for (int i = 0; i < StepNames.Length; i++)
			{
				FieldInfo stepSwitch = type.GetField(SwitchNames[i], Members);
				MethodInfo step = type.GetMethod(StepNames[i], Members, null, Type.EmptyTypes, null);
				if (stepSwitch == null || stepSwitch.FieldType != typeof(bool) || step == null)
					return ClipExportBoneDriverState.Unbound;
				if ((bool)stepSwitch.GetValue(driver))
					bound.Add((Action)Delegate.CreateDelegate(typeof(Action), driver, step));
			}

			foreach (string name in PoseSwitchNames)
			{
				FieldInfo poseSwitch = type.GetField(name, Members);
				if (poseSwitch != null && poseSwitch.FieldType == typeof(bool)) poseSwitch.SetValue(driver, false);
			}

			MethodInfo start = type.GetMethod("Start", Members, null, Type.EmptyTypes, null);
			start?.Invoke(driver, null);

			steps = new ClipExportBoneDriverSteps(driver, bound.ToArray());
			return ClipExportBoneDriverState.Bound;
		}


		internal void Run()
		{
			for (int i = 0; i < _steps.Length; i++) _steps[i]();
		}
	}
}
#endif
