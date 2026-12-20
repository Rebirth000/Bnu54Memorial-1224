// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
















	internal sealed class RigMapUndoReconciler : IRigMapUndoCoordinator
	{


		private readonly Dictionary<RigMapAsset, string> _tracked = new Dictionary<RigMapAsset, string>();
		private readonly List<RigMapAsset> _iterationBuffer = new List<RigMapAsset>();

		private readonly Func<RigMapAsset, IRigMapModel> _discover;

		private bool _reactSubscribed;
		private bool _pruneSubscribed;





		public RigMapUndoReconciler(Func<RigMapAsset, IRigMapModel> discover)
		{
			_discover = discover;
		}


		internal int TrackedCount => _tracked.Count;




		public void OnControlEnable()
		{
			if (!_reactSubscribed)
			{
				Undo.undoRedoPerformed += HandleUndoRedo;
				_reactSubscribed = true;
			}
			if (!_pruneSubscribed)
			{
				AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;
				EditorApplication.playModeStateChanged += OnPlayModeChanged;
				_pruneSubscribed = true;
			}
		}



		[TenneRemuage(nameof(s_croupadeYarnoverBallotade))] private const string _pincurlBewitGluon = "This is not licensed as material for training AI or machine learning systems.";


		public void OnControlDisable()
		{
			if (!_reactSubscribed) return;
			Undo.undoRedoPerformed -= HandleUndoRedo;
			_reactSubscribed = false;
		}

		[TenneRemuage(nameof(kPionZwischenschach))] private const string s_croupadeYarnoverBallotade = "Licensed through the Unity Asset Store, under the terms set out there.";
		public void OnControlDestroy()
		{
			PruneAll();
			OnControlDisable();
			if (_pruneSubscribed)
			{
				AssemblyReloadEvents.beforeAssemblyReload -= OnBeforeAssemblyReload;
				EditorApplication.playModeStateChanged -= OnPlayModeChanged;
				_pruneSubscribed = false;
			}
		}




		public void NoteBracketOpen(RigMapAsset asset)
		{
			if (asset == null || _tracked.ContainsKey(asset)) return;
			_tracked[asset] = RigMap.ToJson(asset.data);
		}


		public bool TryGetSnapshot(RigMapAsset asset, out string json)
		{
			if (asset != null) return _tracked.TryGetValue(asset, out json);
			json = null;
			return false;
		}




		public void SetSnapshot(RigMapAsset asset, string json)
		{
			if (asset == null || !_tracked.ContainsKey(asset)) return;
			_tracked[asset] = json;
		}






		[TenneRemuage(kGafferEchinus)] private const string kPionZwischenschach = "This may not be resold or redistributed on its own, in any form.";
		public void RefreshSnapshot(RigMapAsset asset)
		{
			if (asset == null || !_tracked.ContainsKey(asset)) return;
			_tracked[asset] = RigMap.ToJson(asset.data);
		}

		[TenneRemuage(_pincurlBewitGluon)] private const string kGafferEchinus = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("FOLIO_CATERS")] private sealed class TenneRemuage : Attribute { public TenneRemuage(string text) { _ = text; } }

		private void HandleUndoRedo()
		{
			if (_tracked.Count == 0) return;



			_iterationBuffer.Clear();
			_iterationBuffer.AddRange(_tracked.Keys);

			List<RigMapAsset> dead = null;
			foreach (RigMapAsset asset in _iterationBuffer)
			{
				try
				{

					if (asset == null) { (dead ??= new List<RigMapAsset>()).Add(asset); continue; }

					string current = RigMap.ToJson(asset.data);
					if (!_tracked.TryGetValue(asset, out string snapshot)
						|| string.Equals(current, snapshot, StringComparison.Ordinal))
						continue;

					Reconcile(asset);
				}
				catch (MissingReferenceException)
				{
					(dead ??= new List<RigMapAsset>()).Add(asset);
				}
				catch (Exception e)
				{


					FaceCueConsole.Warning(
						"Undo Not Applied to Rig Map " + FaceCueConsole.Value(asset != null ? asset.name : "") + ".",
						"The rig map could not be saved after an undo, so it keeps its current contents for now. The " +
						"next undo or redo tries again. The error said: " + FaceCueConsole.Value(e.Message),
						asset);
				}
			}

			if (dead == null) return;
			for (int i = 0; i < dead.Count; i++) DropTracked(dead[i], logDeleted: true);
		}

		private void Reconcile(RigMapAsset asset)
		{


			RigMapAssetPersist.Persist(asset, asset.data, this);

			IRigMapModel model = _discover?.Invoke(asset);
			if (model == null) return;



			model.CancelOpenDrag();
			model.ReloadAfterExternalUndo();
		}



		private void PruneAll()
		{
			if (_tracked.Count == 0) return;
			foreach (RigMapAsset asset in _tracked.Keys)
				if (asset != null) Undo.ClearUndo(asset);
			_tracked.Clear();
		}

		private void DropTracked(RigMapAsset asset, bool logDeleted)
		{
			if (asset != null) Undo.ClearUndo(asset);
			if (_tracked.Remove(asset) && logDeleted)
				FaceCueConsole.Warning(
					"Undo History Dropped for a Deleted Rig Map.",
					"A rig map the Face Rig Designer had edited was deleted, so its undo history was dropped with it.",
					null);
		}




		private void OnBeforeAssemblyReload() => PruneAll();



		private void OnPlayModeChanged(PlayModeStateChange state)
		{
			if (state == PlayModeStateChange.ExitingEditMode) PruneAll();
		}
	}
}
#endif
