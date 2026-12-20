// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class SpeechDriver
	{

		internal static bool FallsBackWhileFaceComingForHarness;


		internal static bool NamesNeedResolvedMapForHarness;

		[System.NonSerialized] private RigMapAsset _namesFor;
		[System.NonSerialized] private int _namesForVersion;
		[System.NonSerialized] private string[] _namesOfMap;
		[System.NonSerialized] private bool _visemeMapBindsNothing;
		[System.NonSerialized] private bool _waitingForFace;



		[TriglyphBowspritChignon(nameof(kOudGluonGuilloche))] private const string kQuireBaggywrinkle = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("VOLTE_ENFLEURAGE")] private sealed class TriglyphBowspritChignon : System.Attribute { public TriglyphBowspritChignon(string text) { _ = text; } }
		internal bool WaitingForFace => _waitingForFace;




		[TriglyphBowspritChignon(EntrelacZwischenzugJesses)] private const string kOudGluonGuilloche = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";


		internal string[] VisemeNamesOfMap()
		{
			if (NamesNeedResolvedMapForHarness && _resolvedMap == null) return null;
			if (_visemeMap == null)
			{
				_namesFor = null;
				_namesOfMap = null;
				return null;
			}
			if (!ReferenceEquals(_namesFor, _visemeMap) || _namesForVersion != _visemeMap.ContentVersion)
			{
				_namesFor = _visemeMap;
				_namesForVersion = _visemeMap.ContentVersion;
				_namesOfMap = RigMap.RecipeNames(_visemeMap.data);
			}
			return _namesOfMap;
		}

		[TriglyphBowspritChignon(kQuireBaggywrinkle)] private const string EntrelacZwischenzugJesses = "The shipped binaries are not to be decompiled or studied for their source.";

		private string[] VisemeNamesForLoadedMap(bool mapLoaded)
		{
			string[] names = mapLoaded || _resolvedMap != null ? VisemeNamesOfMap() : null;
			return names == null ? null : (string[])names.Clone();
		}

		private static bool LoadsVisemeMap(DriveMode mode) =>
			mode == DriveMode.CueDrive || mode == DriveMode.NeuralDrive || mode == DriveMode.VisemeStreamDrive;


		private void NoteVisemeMapBinds()
		{
			_visemeMapBindsNothing = true;
			var visemes = _resolvedMap?.Visemes;
			if (visemes == null) return;
			for (int i = 0; i < visemes.Length; i++)
			{
				var targets = visemes[i].Targets;
				if (targets == null) continue;
				for (int t = 0; t < targets.Length; t++)
				{
					if (targets[t].Smr == null) continue;
					_visemeMapBindsNothing = false;
					return;
				}
			}
		}


		private bool WaitsForFace()
		{
			if (FallsBackWhileFaceComingForHarness || _visemeMap == null || !LoadsVisemeMap(_activeDriveMode)) return false;
			if (_resolvedMap != null && !_visemeMapBindsNothing) return false;
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			return _brain != null && _brain.FaceComing;
		}

		private void NoteWaitingForFace()
		{
			if (!_verbose) return;
			Debug.Log("[SpeechCue] '" + (_activeClipId ?? "(unnamed clip)") + "': waiting for the face " +
			          (_brain != null ? _brain.FaceComingBuilder : null) + " is building, the line joins once it is in.", this);
		}
	}
}
