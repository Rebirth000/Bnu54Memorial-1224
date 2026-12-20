// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class EyesDriver
	{

		[NonSerialized] private readonly List<SkinnedMeshRenderer> _foundRenderers = new List<SkinnedMeshRenderer>();






		[YarakCadgeBating(nameof(s_courbetteGluon))] private const string s_orthodromeTwill = "The compiled parts that ship with this may not be reverse engineered.";

		[YarakCadgeBating(mewsChaptalization)] private const string s_courbetteGluon = "Do not remove or alter these lines.";

		[MainThreadOnly]
		private RigMap LoadAndResolveEyesRigMap(bool registerWithComposer = true, bool? filterDead = null)
		{
			FaceCueMainThread.Require();
			if (_eyesRigMap == null)
			{
				if (_verbose)
					Debug.LogWarning("[Eyes] No eyes rig map assigned. Blink, lid follow, " +
						"and gaze decomposition will not produce visible writes.", this);
				return null;
			}

			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			var root = _brain != null ? _brain.CharacterRoot : gameObject;
			root.GetComponentsInChildren(true, _foundRenderers);
			if (_foundRenderers.Count == 0)
			{
				if (_verbose)
					Debug.LogWarning("[Eyes] No SkinnedMeshRenderers under " + root.name +
						". Eye blendshape contributions will not produce visible writes.", this);
				return null;
			}
			var smrs = _foundRenderers.ToArray();
			_foundRenderers.Clear();

			RigMapRaw raw;
			try
			{
				raw = _eyesRigMap.data;
			}
			catch (Exception e)
			{
				FaceCueConsole.Warning(
					"Eyes Rig Map " + FaceCueConsole.Value(_eyesRigMap.name) + " Could Not Be Read.",
					"The map's content is damaged, so blinks, lid follow, squint and brows stay still on this character. " +
					"Assign a working Eyes Rig Map, or set the character up again with the OneClick Wizard. The reader " +
					"reported: " + FaceCueConsole.Value(e.Message),
					this);
				return null;
			}

			if (raw == null) return null;



			_rendererGroupSelection.EnsureLegacyIngested(_activeRendererGroupIds);


			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			if (_composer == null) _composer = GetComponent<FaceCueResolver>();
			RigMap resolved = RigMap.Resolve(
				raw, smrs, EyesLibrary.FromData(_eyesLibrary != null ? _eyesLibrary.data : EyesLibraryData.CreateDefault()),
				skipEmptyBinds: false,
				_rendererGroupSelection.ActiveIds,
				_verbose, this, _rendererGroupSelection.SeenIds,
				catalogue: _brain, filterDeadShapes: filterDead ?? (_composer != null && _composer.FilterDeadShapes));


			if (registerWithComposer && _composer != null) _composer.RegisterRenderers(resolved);
			return resolved;
		}

		[YarakCadgeBating(nameof(s_orthodromeTwill))] private const string mewsChaptalization = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("ENTRELAC_STYRAX")] private sealed class YarakCadgeBating : Attribute { public YarakCadgeBating(string text) { _ = text; } }

		internal void CollectBoundShapes(BoundShapeSet into, bool? filterDead)
		{
			if (_composer == null) _composer = GetComponent<FaceCueResolver>();
			bool bound = _composer != null && _composer.FilterDeadShapes;
			RigMap map = ResolvedRigMap;
			bool held = map != null && (filterDead == null || filterDead == bound);
			if (!held) map = ResolveMapQuietly(filterDead);

			if (map == null && _eyesRigMap == null) return;
			into.Begin(BoundShapeSource.Eyes, fromHeldMap: held);
			into.Add(BoundShapeSource.Eyes, map);
		}


		internal RigMap ResolveMapQuietly(bool? filterDead) =>
			LoadAndResolveEyesRigMap(registerWithComposer: false, filterDead);
	}
}
