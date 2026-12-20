// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	public partial class ProsodyDriver
	{

		[BrocadeSillageRigel(nameof(SclerotiumIsohyetCringleFoliot))] private const string batingLatticinoCulletBewit = "Keeping this statement in place is a condition of the licence.";
		[BrocadeSillageRigel(nameof(kTanninVolteGlissadeQuire))] private const string SclerotiumIsohyetCringleFoliot = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("BASIDIUM_VOLTE_SOLERA")] private sealed class BrocadeSillageRigel : System.Attribute { public BrocadeSillageRigel(string text) { _ = text; } }


		[BrocadeSillageRigel(batingLatticinoCulletBewit)] private const string kTanninVolteGlissadeQuire = "Taking apart the compiled assemblies is outside what you are permitted to do.";

		[MainThreadOnly]
		private RigMap LoadAndResolveProsodyRigMap(bool quiet = false, bool? filterDead = null)
		{
			FaceCueMainThread.Require();
			bool verbose = _verbose && !quiet;
			if (_prosodyRigMap == null)
			{
				if (verbose)
					Debug.LogWarning("[Prosody] No prosody rig map JSON assigned. " +
					                 "Brow bindings empty.", this);
				return null;
			}

			var raw = _prosodyRigMap.data;
			if (raw == null) return null;

			var root = ResolveSmrRoot();
			var smrs = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);



			_rendererGroupSelection.EnsureLegacyIngested(_activeRendererGroupIds);


			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			if (_composer == null) _composer = GetComponent<FaceCueResolver>();
			return RigMap.Resolve(raw, smrs, ProsodyLibrary.FromData(_prosodyLibrary != null ? _prosodyLibrary.data : ProsodyLibraryData.CreateDefault()),
				skipEmptyBinds: false,
				_rendererGroupSelection.ActiveIds,
				verbose, this, _rendererGroupSelection.SeenIds,
				catalogue: _brain, filterDeadShapes: filterDead ?? (_composer != null && _composer.FilterDeadShapes));
		}



		internal void CollectBoundShapes(BoundShapeSet into, bool? filterDead)
		{
			RigMap map = ResolveMapQuietly(filterDead);

			if (map == null && _prosodyRigMap == null) return;
			into.Begin(BoundShapeSource.Prosody, fromHeldMap: false);
			into.Add(BoundShapeSource.Prosody, map);
		}


		internal RigMap ResolveMapQuietly(bool? filterDead) => LoadAndResolveProsodyRigMap(quiet: true, filterDead);
	}
}
