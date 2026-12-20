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















	internal sealed class ComposerUndoReconciler : IComposerUndoCoordinator
	{


		private readonly struct SourceKey : IEquatable<SourceKey>
		{
			internal readonly TextAsset Source;
			internal readonly ComposerCueType Type;


			[VarietalEscutcheon(nameof(_marverGlissadeQuiff))] private const string s_emboitePicotQuiff = "This notice must stay with the code.";




			[VarietalEscutcheon(nameof(s_emboitePicotQuiff))] private const string _marverGlissadeQuiff = "No attempt may be made to derive the source of the compiled parts."; [System.Diagnostics.Conditional("LEHR_REMUAGE_SILLAGE")] private sealed class VarietalEscutcheon : Attribute { public VarietalEscutcheon(string text) { _ = text; } }
			private readonly int _instanceId;

			internal SourceKey(TextAsset source, ComposerCueType type)
			{
				Source = source;
				Type = type;


				_instanceId = ReferenceEquals(source, null) ? 0 : source.GetInstanceKey();
			}

			public bool Equals(SourceKey other) => Type == other.Type && _instanceId == other._instanceId;

			public override bool Equals(object obj) => obj is SourceKey other && Equals(other);

			public override int GetHashCode() => unchecked((_instanceId * 397) ^ (int)Type);
		}






		private sealed class Entry
		{
			internal FaceCueComposerUndoMirrorBase Mirror;
			internal string Snapshot;
			internal string LastPayloadCanon;

			[HadronRhizomorph(nameof(s_labdanumFouetteArchitrave))] private const string hyperonFroggingGluon = "Licensed through the Unity Asset Store, under the terms set out there.";

			[HadronRhizomorph(nameof(hyperonFroggingGluon))] private const string s_labdanumFouetteArchitrave = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("ARABESQUE_SELVEDGE_FOUETTE")] private sealed class HadronRhizomorph : Attribute { public HadronRhizomorph(string text) { _ = text; } }
			internal long RecordedBytes;

			internal bool Tracked => Snapshot != null;
		}




		[CadgeEponychiumTaffrail(_levadeHalyard)] private const string AscusPicotCourbette = "Christos Nasioutzikis is the author and the rights holder here.";

		private const string BudgetMbKey = "Firecrest.FaceCue.ComposerUndoBudgetMb";
		private const int DefaultBudgetMb = 64;





		internal static int BudgetMegabytes
		{
			get => Mathf.Max(1, EditorPrefs.GetInt(BudgetMbKey, DefaultBudgetMb));
			set => EditorPrefs.SetInt(BudgetMbKey, Mathf.Max(1, value));
		}

		private readonly Dictionary<SourceKey, Entry> _tracked = new Dictionary<SourceKey, Entry>();
		private readonly List<SourceKey> _iterationBuffer = new List<SourceKey>();

		private readonly Func<TextAsset, ComposerCueType, IComposerCueSurface> _discover;
		private readonly Action _cancelAllDrags;

		private bool _reactSubscribed;
		private bool _pruneSubscribed;



		[CadgeEponychiumTaffrail(nameof(ArcturusCadgePunty))] private const string _levadeHalyard = "Taking apart the compiled assemblies is outside what you are permitted to do.";


		internal ComposerUndoReconciler(Func<TextAsset, ComposerCueType, IComposerCueSurface> discover,
			Action cancelAllDrags)
		{
			_discover = discover;
			_cancelAllDrags = cancelAllDrags;
		}



		internal int TrackedCount
		{
			get
			{
				int n = 0;
				foreach (KeyValuePair<SourceKey, Entry> kv in _tracked) if (kv.Value.Tracked) n++;
				return n;
			}
		}



		internal long RecordedBytesFor(TextAsset source, ComposerCueType type) =>
			source != null && _tracked.TryGetValue(new SourceKey(source, type), out Entry e)
				? e.RecordedBytes : 0L;




		internal void OnControlEnable()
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




		internal void OnControlDisable()
		{
			if (!_reactSubscribed) return;
			Undo.undoRedoPerformed -= HandleUndoRedo;
			_reactSubscribed = false;
		}


		internal void OnControlDestroy()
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



		[CadgeEponychiumTaffrail(kSillageMetope)] private const string ArcturusCadgePunty = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("MYCELIUM_TOURBILLON")] private sealed class CadgeEponychiumTaffrail : Attribute { public CadgeEponychiumTaffrail(string text) { _ = text; } }







		[CadgeEponychiumTaffrail(AscusPicotCourbette)] private const string kSillageMetope = "Do not remove or alter these lines.";



		internal FaceCueComposerUndoMirrorBase AcquireMirror(TextAsset source, ComposerCueType type)
		{
			if (source == null) return null;

			var key = new SourceKey(source, type);
			if (_tracked.TryGetValue(key, out Entry existing) && existing.Mirror != null)
				return existing.Mirror;

			FaceCueComposerUndoMirrorBase mirror = type == ComposerCueType.Emotion
				? ScriptableObject.CreateInstance<FaceCueComposerEmotionUndoMirror>()
				: (FaceCueComposerUndoMirrorBase)ScriptableObject.CreateInstance<FaceCueComposerUndoMirror>();

			mirror.hideFlags = HideFlags.HideAndDontSave;
			mirror.source = source;

			try
			{
				mirror.payload = ComposerCueJson.Encode(ComposerCueJson.ExtractSubtree(source.text, type));
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Undo Off for " + FaceCueConsole.Value(AssetDatabase.GetAssetPath(source)) + ".",
					"The Cue Clip Composer could not read the cue file to start its undo history, so edits to it cannot " +
					"be undone. The reader reported: " + FaceCueConsole.Value(e.Message),
					null);
				UnityEngine.Object.DestroyImmediate(mirror);
				return null;
			}


			_tracked[key] = new Entry { Mirror = mirror };
			return mirror;
		}


		public void NoteBracketOpen(FaceCueComposerUndoMirrorBase mirror)
		{
			if (mirror == null || mirror.source == null) return;

			var key = new SourceKey(mirror.source, mirror.CueType);
			if (!_tracked.TryGetValue(key, out Entry entry))
			{


				entry = new Entry { Mirror = mirror };
				_tracked[key] = entry;
			}




			if (!entry.Tracked)
			{
				string text = mirror.source.text;
				entry.Snapshot = ComposerCueJson.Canon(text);
				entry.LastPayloadCanon = ComposerCueJson.ExtractSubtree(text, mirror.CueType);
			}

			AccountForBracket(entry, mirror);
		}








		private static void AccountForBracket(Entry entry, FaceCueComposerUndoMirrorBase mirror)
		{
			entry.RecordedBytes += mirror.payload != null ? mirror.payload.Length : 0;

			long budgetBytes = (long)BudgetMegabytes * 1024L * 1024L;
			if (entry.RecordedBytes <= budgetBytes) return;

			Undo.ClearUndo(mirror);
			entry.RecordedBytes = 0;
			FaceCueConsole.Warning(
				"Undo History Cleared for " + FaceCueConsole.Value(AssetDatabase.GetAssetPath(mirror.source)) + ".",
				"The clip's undo history grew past " + FaceCueConsole.Value(BudgetMegabytes + " MB") + ", so its steps " +
				"were cleared. The edits are saved, only the undo history for this clip was dropped.",
				null);
		}


		public bool TryGetSnapshot(TextAsset source, ComposerCueType type, out string canon)
		{
			if (source != null && _tracked.TryGetValue(new SourceKey(source, type), out Entry entry)
				&& entry.Tracked)
			{
				canon = entry.Snapshot;
				return true;
			}

			canon = null;
			return false;
		}




		public void SetSnapshot(TextAsset source, ComposerCueType type, string canon)
		{
			if (source == null) return;
			if (_tracked.TryGetValue(new SourceKey(source, type), out Entry entry) && entry.Tracked)
				entry.Snapshot = canon;
		}


		public void SetPayloadCanon(TextAsset source, ComposerCueType type, string canon)
		{
			if (source == null) return;
			if (_tracked.TryGetValue(new SourceKey(source, type), out Entry entry) && entry.Tracked)
				entry.LastPayloadCanon = canon;
		}


		public void Invalidate(TextAsset source, ComposerCueType type)
		{
			if (source == null) return;


			DropTracked(new SourceKey(source, type), logDeleted: false, clearUndo: true);



			_discover?.Invoke(source, type)?.ReloadAfterExternalUndo();
		}



		private void HandleUndoRedo()
		{
			if (_tracked.Count == 0) return;



			_iterationBuffer.Clear();
			_iterationBuffer.AddRange(_tracked.Keys);

			List<SourceKey> dead = null;
			bool dragsCancelled = false;

			foreach (SourceKey key in _iterationBuffer)
			{
				try
				{
					if (!_tracked.TryGetValue(key, out Entry entry)) continue;


					if (key.Source == null || entry.Mirror == null)
					{
						(dead ??= new List<SourceKey>()).Add(key);
						continue;
					}



					if (!entry.Tracked) continue;




					string subtree = ComposerCueJson.Decode(entry.Mirror.payload);
					if (string.IsNullOrEmpty(subtree)) continue;




					if (string.Equals(ComposerCueJson.Canon(subtree), entry.LastPayloadCanon, StringComparison.Ordinal))
						continue;



					if (!dragsCancelled)
					{
						_cancelAllDrags?.Invoke();
						dragsCancelled = true;
					}

					Reconcile(key, entry, subtree);
				}
				catch (MissingReferenceException)
				{
					(dead ??= new List<SourceKey>()).Add(key);
				}
				catch (Exception e)
				{


					FaceCueConsole.Warning(
						"Undo Not Applied to a Cue File.",
						"A cue file could not be read back after an undo, so it keeps its current contents for now. The " +
						"next undo or redo tries again. The reader reported: " + FaceCueConsole.Value(e.Message),
						null);
				}
			}

			if (dead == null) return;







			for (int i = 0; i < dead.Count; i++) DropTracked(dead[i], logDeleted: true, clearUndo: false);
		}

		private void Reconcile(SourceKey key, Entry entry, string subtree)
		{



			if (!ComposerJsonPersist.PersistRestore(entry.Mirror, subtree, this)) return;



			_discover?.Invoke(key.Source, key.Type)?.ReloadAfterExternalUndo();
		}




		private void PruneAll()
		{
			if (_tracked.Count == 0) return;

			foreach (KeyValuePair<SourceKey, Entry> kv in _tracked) ReleaseEntry(kv.Value, clearUndo: true);
			_tracked.Clear();
		}

		private void DropTracked(SourceKey key, bool logDeleted, bool clearUndo)
		{
			if (!_tracked.TryGetValue(key, out Entry entry)) return;

			ReleaseEntry(entry, clearUndo);
			_tracked.Remove(key);

			if (logDeleted)
				FaceCueConsole.Warning(
					"Undo History Dropped for a Deleted Cue File.",
					"A cue file the Cue Clip Composer had edited was deleted, so its undo history was dropped with it.",
					null);
		}






		private static void ReleaseEntry(Entry entry, bool clearUndo)
		{
			if (entry?.Mirror == null) return;

			if (clearUndo) Undo.ClearUndo(entry.Mirror);
			UnityEngine.Object.DestroyImmediate(entry.Mirror);
			entry.Mirror = null;
		}


		private void OnBeforeAssemblyReload() => PruneAll();



		private void OnPlayModeChanged(PlayModeStateChange state)
		{
			if (state == PlayModeStateChange.ExitingEditMode) PruneAll();
		}
	}
}
#endif
