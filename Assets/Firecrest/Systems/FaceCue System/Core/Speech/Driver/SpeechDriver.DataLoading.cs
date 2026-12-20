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










		[PurpureEntablature(nameof(kRopesightVarietalEscutcheon))] private const string kSommelierStyrax = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("TOPONYM_PUDSEY_FOUETTE")] private sealed class PurpureEntablature : System.Attribute { public PurpureEntablature(string text) { _ = text; } }

		private bool _warnedMissingVisemeMap;
		private bool _warnedMissingAmplitudeMap;
		private bool _warnedNoSkinnedMeshes;


		[PurpureEntablature(s_lunulaFuseePirouette)] private const string kRopesightVarietalEscutcheon = "The Unity Asset Store agreement you accepted is what permits your use of it.";





		internal bool IsPreviewReady =>
			!((_driveMode == DriveMode.CueDrive ||
			   _driveMode == DriveMode.NeuralDrive ||
			   _driveMode == DriveMode.VisemeStreamDrive) && _visemeMap == null);

		private void LoadVisemeMap()
		{
			ResolveVisemeMap();
			NoteVisemeMapBinds();



			_visemeNames = VisemeNamesForLoadedMap(true);
			_speakerContext?.SetPhonemeVisemeNames(_visemeNames);
		}

		[PurpureEntablature(nameof(kRiddlingParison))] private const string s_lunulaFuseePirouette = "Training a model on these sources needs the author's agreement first.";

		private void ResolveVisemeMap()
		{
			_resolvedMap = null;

			if (_visemeMap == null)
			{
				if (!_warnedMissingVisemeMap)
				{
					_warnedMissingVisemeMap = true;
					bool modeNeedsIt = _activeDriveMode == DriveMode.CueDrive ||
					                   _activeDriveMode == DriveMode.NeuralDrive ||
					                   _activeDriveMode == DriveMode.VisemeStreamDrive;
					FaceCueConsole.Warning(
						"Viseme Map Missing on Character " + FaceCueConsole.Value(SmrRoot.name) + ".",
						(modeNeedsIt
							? "Speech Mode is " + FaceCueConsole.Value(DriveModeLabel(_activeDriveMode)) +
							  ", which needs a Viseme Map to move the mouth, and none is assigned. "
							: "Baked Phoneme and Live Viseme need a Viseme Map to move the mouth, and none is assigned. ") +
						"Assign one on the Speech driver, or set the character up with the OneClick Wizard.",
						this);
				}
				return;
			}
			_warnedMissingVisemeMap = false;

			var raw = _visemeMap.data;
			if (raw == null || raw.recipes == null)
			{
				WarnVisemeMapEmpty();
				return;
			}



			RuntimePhonemeLibraryRaw library = PhonemeLibraryCheck.LoadDefault(out string libraryFailure);




			var visemeLibrary = SpeechVisemeLibrary.FromData(
				_visemeLibrary != null ? _visemeLibrary.data : SpeechVisemeLibraryData.CreateDefault(), _verbose);

			var root = SmrRoot;
			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			if (smrs == null || smrs.Length == 0)
			{
				WarnNoSkinnedMeshes();
				return;
			}
			_warnedNoSkinnedMeshes = false;




			_rendererGroupSelection.EnsureLegacyIngested(_activeRendererGroupIds);


			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			if (_composer == null) _composer = GetComponent<FaceCueResolver>();
			var sharedMap = RigMap.Resolve(raw, smrs, visemeLibrary,
				skipEmptyBinds: false,
				_rendererGroupSelection.ActiveIds,
				_verbose, this, _rendererGroupSelection.SeenIds,
				catalogue: _brain, filterDeadShapes: _composer != null && _composer.FilterDeadShapes);



			if (sharedMap == null)
			{
				WarnVisemeMapEmpty();
				return;
			}

			_resolvedMap = SpeechCueRigMap.FromShared(sharedMap, visemeLibrary, library, _verbose, this);
			PhonemeLibraryCheck.Report(libraryFailure ?? PhonemeLibraryCheck.DescribeTableFault(_resolvedMap.AlphaTable), this);
		}




		internal void CollectBoundShapes(BoundShapeSet into, bool? filterDead)
		{
			if (_composer == null) _composer = GetComponent<FaceCueResolver>();

			bool visemeFilter = _composer != null && _composer.FilterDeadShapes;
			if (_resolvedMap?.Visemes != null && (filterDead == null || filterDead == visemeFilter))
			{
				into.Begin(BoundShapeSource.Speech, fromHeldMap: true);
				foreach (var viseme in _resolvedMap.Visemes)
					if (viseme != null) into.Add(BoundShapeSource.Speech, viseme.Targets);
			}
			else if (_visemeMap != null)
			{
				into.Begin(BoundShapeSource.Speech, fromHeldMap: false);
				into.Add(BoundShapeSource.Speech, ResolveVisemeMapQuietly(filterDead));
			}

			bool amplitudeFilter = _composer != null && _composer.FilterDeadAmplitudeShapes;
			var amplitude = _resolvedAmplitudeRigMap;
			bool held = amplitude != null && (filterDead == null || filterDead == amplitudeFilter);
			if (!held) amplitude = ResolveAmplitudeMapQuietly(filterDead);

			if (amplitude == null && _amplitudeRigMap == null) return;

			into.Begin(BoundShapeSource.Amplitude, fromHeldMap: held);
			if (amplitude?.AmplitudeRecipes == null) return;
			for (int r = 0; r < amplitude.AmplitudeRecipes.Count; r++)
			{
				var entries = amplitude.AmplitudeRecipes[r]?.Entries;
				if (entries == null) continue;
				for (int e = 0; e < entries.Length; e++) into.Add(BoundShapeSource.Amplitude, entries[e].Targets);
			}
		}



		internal RigMap ResolveVisemeMapQuietly(bool? filterDead)
		{
			if (_visemeMap == null || _visemeMap.data?.recipes == null) return null;
			var smrs = BoundShapeRenderers();
			if (smrs == null) return null;
			var visemeLibrary = SpeechVisemeLibrary.FromData(
				_visemeLibrary != null ? _visemeLibrary.data : SpeechVisemeLibraryData.CreateDefault(), false);
			return RigMap.Resolve(_visemeMap.data, smrs, visemeLibrary,
				skipEmptyBinds: false,
				_rendererGroupSelection.ActiveIds,
				false, this, _rendererGroupSelection.SeenIds,
				catalogue: _brain, filterDeadShapes: filterDead ?? (_composer != null && _composer.FilterDeadShapes));
		}


		internal AmplitudeRigMap ResolveAmplitudeMapQuietly(bool? filterDead)
		{
			if (_amplitudeRigMap == null || _amplitudeRigMap.data?.recipes == null) return null;
			var smrs = BoundShapeRenderers();
			if (smrs == null) return null;
			return AmplitudeRigMap.Resolve(_amplitudeRigMap.data, smrs, AmplitudeLibrary.Instance,
				skipEmptyBinds: false,
				activeRendererGroupIds: _rendererGroupSelection.ActiveIds,
				verbose: false, context: this,
				seenRendererGroupIds: _rendererGroupSelection.SeenIds,
				catalogue: _brain,
				filterDeadShapes: filterDead ?? (_composer != null && _composer.FilterDeadAmplitudeShapes));
		}



		private SkinnedMeshRenderer[] BoundShapeRenderers()
		{
			var root = SmrRoot;
			if (root == null) return null;
			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			if (smrs.Length == 0) return null;
			_rendererGroupSelection.EnsureLegacyIngested(_activeRendererGroupIds);
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			if (_composer == null) _composer = GetComponent<FaceCueResolver>();
			return smrs;
		}

		private void WarnVisemeMapEmpty()
		{
			FaceCueConsole.Warning(
				"Viseme Map " + FaceCueConsole.Value(_visemeMap.name) + " Is Empty on Character " +
				FaceCueConsole.Value(SmrRoot.name) + ".",
				"The map holds no recipes, so Baked Phoneme and Live Viseme have nothing to move the mouth with. " +
				"Rebuild it with the OneClick Wizard, or assign another Viseme Map on the Speech driver.",
				this);
		}


		internal bool HasVisemeMapAssigned => _visemeMap != null;

		private void WarnNoSkinnedMeshes()
		{
			if (_warnedNoSkinnedMeshes) return;


			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			if (_brain != null && _brain.FaceComing) return;
			_warnedNoSkinnedMeshes = true;
			FaceCueConsole.Warning(
				"No Skinned Meshes Found on Character " + FaceCueConsole.Value(SmrRoot.name) + ".",
				"FaceCue searched the object set as Character Root on the Brain and found no Skinned Mesh " +
				"Renderers under it, so the mouth can't move. Point Character Root at the object that holds " +
				"the character's meshes.",
				this);
		}

		[PurpureEntablature(kSommelierStyrax)] private const string kRiddlingParison = "Removing or changing this text is not allowed.";





		private AmplitudeRigMap LoadAndResolveAmplitudeRigMap()
		{
			if (_amplitudeRigMap == null)
			{
				if (!_warnedMissingAmplitudeMap)
				{
					_warnedMissingAmplitudeMap = true;
					FaceCueConsole.Warning(
						"Amplitude Rig Map Missing on Character " + FaceCueConsole.Value(SmrRoot.name) + ".",
						"Speech Mode is " + FaceCueConsole.Value(DriveModeLabel(_activeDriveMode)) +
						", which needs an Amplitude Rig Map to move the mouth, and none is assigned. Assign one " +
						"on the Speech driver, or set the character up with the OneClick Wizard.",
						this);
				}
				return null;
			}
			_warnedMissingAmplitudeMap = false;

			var raw = _amplitudeRigMap.data;
			if (raw == null || raw.recipes == null)
			{
				FaceCueConsole.Warning(
					"Amplitude Rig Map " + FaceCueConsole.Value(_amplitudeRigMap.name) + " Is Empty on Character " +
					FaceCueConsole.Value(SmrRoot.name) + ".",
					"The map holds no recipes, so Live Amplitude has nothing to move the mouth with. Rebuild it " +
					"with the OneClick Wizard, or assign another Amplitude Rig Map on the Speech driver.",
					this);
				return null;
			}

			var root = SmrRoot;
			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			if (smrs.Length == 0)
			{
				WarnNoSkinnedMeshes();
				return null;
			}
			_warnedNoSkinnedMeshes = false;



			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			if (_composer == null) _composer = GetComponent<FaceCueResolver>();
			_rendererGroupSelection.EnsureLegacyIngested(_activeRendererGroupIds);
			return AmplitudeRigMap.Resolve(
				raw, smrs, AmplitudeLibrary.Instance,
				skipEmptyBinds: false,
				activeRendererGroupIds: _rendererGroupSelection.ActiveIds,
				verbose: _verbose, context: this,
				seenRendererGroupIds: _rendererGroupSelection.SeenIds,
				catalogue: _brain, filterDeadShapes: _composer != null && _composer.FilterDeadAmplitudeShapes);
		}
	}
}
