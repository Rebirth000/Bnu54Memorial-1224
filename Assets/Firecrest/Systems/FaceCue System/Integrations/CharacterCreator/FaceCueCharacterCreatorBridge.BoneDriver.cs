// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_REALLUSION
using System;
using System.Collections.Generic;
using System.Reflection;
using Reallusion.Runtime;
#endif
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.CharacterCreator
{











	public sealed partial class FaceCueCharacterCreatorBridge
	{
#if FACECUE_REALLUSION
		private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

		private struct TakenDriver
		{
			public BoneDriver Driver;
			public Action LateUpdate;
			public Action Start;
			public bool Started;
			public bool Eyes;
			public bool Head;
			public bool Neck;
		}

		private readonly List<TakenDriver> _taken = new List<TakenDriver>();
		private static bool s_warnedUnbound;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_warnedUnbound = false;
		}


		internal int BoneDriversTaken => _taken.Count;
		internal static bool BoneDriverIntegration => true;

		private bool TakeBoneDrivers()
		{
			foreach (BoneDriver driver in GetComponentsInChildren<BoneDriver>(true))
			{
				if (!driver.enabled) continue;
				Action late = Bind(driver, "LateUpdate");
				if (late == null)
				{
					WarnUnbound(driver);
					continue;
				}
				_taken.Add(new TakenDriver
				{
					Driver = driver,
					LateUpdate = late,
					Start = Bind(driver, "Start"),
					Eyes = driver.driveEyes,
					Head = driver.driveHead,
					Neck = driver.driveNeck,
				});
				driver.driveEyes = false;
				driver.driveHead = false;
				driver.driveNeck = false;
				driver.enabled = false;
			}
			return _taken.Count > 0;
		}

		private static Action Bind(BoneDriver driver, string name)
		{
			MethodInfo method = typeof(BoneDriver).GetMethod(name, Private, null, Type.EmptyTypes, null);
			return method != null ? (Action)Delegate.CreateDelegate(typeof(Action), driver, method, false) : null;
		}

		private void WarnUnbound(BoneDriver driver)
		{
			if (s_warnedUnbound) return;
			s_warnedUnbound = true;
			Debug.LogWarning("[FaceCue] Bone Driver Left on Its Own Timing on Character {" + name + "}.\n\n" +
				"This version of the CC/iC Unity Tools changed the Bone Driver in a way the FaceCue Character Creator Bridge " +
				"doesn't recognise, so the Bone Driver {" + driver.name + "} keeps running on its own. On the later Apply " +
				"At settings its corrective shapes then follow the face a frame late. Set this character's Solve to Main " +
				"Thread, or Apply At to At Character LateUpdate, to keep them in step.", driver);
		}


		private void StepBoneDrivers()
		{
			for (int i = 0; i < _taken.Count; i++)
			{
				TakenDriver taken = _taken[i];
				if (taken.Driver == null) continue;
				if (!taken.Started)
				{
					taken.Started = true;
					_taken[i] = taken;
					taken.Start?.Invoke();
				}
				taken.LateUpdate();
			}
		}

		private void ReleaseBoneDrivers()
		{
			foreach (TakenDriver taken in _taken)
			{
				if (taken.Driver == null) continue;
				taken.Driver.driveEyes = taken.Eyes;
				taken.Driver.driveHead = taken.Head;
				taken.Driver.driveNeck = taken.Neck;
				taken.Driver.enabled = true;
			}
			_taken.Clear();
		}
#else
		internal int BoneDriversTaken => 0;
		internal static bool BoneDriverIntegration => false;

		private bool TakeBoneDrivers() => false;

		private void StepBoneDrivers()
		{
		}

		private void ReleaseBoneDrivers()
		{
		}
#endif
	}
}
