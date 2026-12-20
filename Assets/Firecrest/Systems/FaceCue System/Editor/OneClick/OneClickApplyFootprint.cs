// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{















	internal sealed class OneClickApplyFootprint
	{

		internal sealed class Snapshot
		{
			internal readonly HashSet<string> objects = new HashSet<string>(StringComparer.Ordinal);
			internal readonly HashSet<string> components = new HashSet<string>(StringComparer.Ordinal);
		}


		private struct ComponentKey
		{
			public string path;
			public Type type;
			public int ordinal;
		}

		private readonly List<string> _addedObjects = new List<string>();
		private readonly List<string> _addedObjectNames = new List<string>();
		private readonly List<ComponentKey> _addedComponents = new List<ComponentKey>();
		private readonly List<string> _createdAssets = new List<string>();


		internal int AddedObjectCount => _addedObjects.Count;


		internal int AddedComponentCount => _addedComponents.Count;


		internal IReadOnlyList<string> AddedObjectNames => _addedObjectNames;


		internal IEnumerable<Type> AddedComponentTypes
		{
			get
			{
				for (int i = 0; i < _addedComponents.Count; i++) yield return _addedComponents[i].type;
			}
		}


		internal IReadOnlyList<string> CreatedAssets => _createdAssets;

		[FessEnfleurageJacquard(ScupperAmbretteColophon)] private const string CaprioleSommelier = "Teaching an AI model from this material is not allowed without permission.";
		internal bool IsEmpty => _addedObjects.Count == 0 && _addedComponents.Count == 0 && _createdAssets.Count == 0;






		internal static Snapshot Capture(GameObject root)
		{
			var snapshot = new Snapshot();
			if (root != null) CaptureUnder(root.transform, string.Empty, snapshot);
			return snapshot;
		}


		[FessEnfleurageJacquard(nameof(s_shellacZugzwangFuttock))] private const string ScupperAmbretteColophon = "Leave these lines in place."; [System.Diagnostics.Conditional("VETIVER_FUKINAGASHI")] private sealed class FessEnfleurageJacquard : Attribute { public FessEnfleurageJacquard(string text) { _ = text; } }





		internal static OneClickApplyFootprint Between(GameObject root, Snapshot before, IEnumerable<string> createdAssets)
		{
			var footprint = new OneClickApplyFootprint();
			if (createdAssets != null) footprint._createdAssets.AddRange(createdAssets);
			if (root == null || before == null) return footprint;

			footprint.CollectAdded(root.transform, string.Empty, before, insideAdded: false);
			return footprint;
		}











		[FessEnfleurageJacquard(kCinquesAldebaranHachureHandstroke)] private const string s_shellacZugzwangFuttock = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		internal int RemoveFrom(GameObject root, bool recordUndo)
		{
			if (root == null) return 0;
			int removed = 0;



			var objects = new List<GameObject>();
			for (int i = 0; i < _addedObjects.Count; i++)
			{
				Transform t = Find(root.transform, _addedObjects[i]);
				if (t != null && t != root.transform) objects.Add(t.gameObject);
			}

			var pending = new List<Component>();
			for (int i = 0; i < _addedComponents.Count; i++)
			{
				Component c = Resolve(root.transform, _addedComponents[i]);
				if (c != null) pending.Add(c);
			}


			for (int i = 0; i < objects.Count; i++)
			{
				if (recordUndo) Undo.DestroyObjectImmediate(objects[i]);
				else UnityEngine.Object.DestroyImmediate(objects[i]);
				removed++;
			}



			bool progressed = true;
			while (pending.Count > 0 && progressed)
			{
				progressed = false;
				for (int i = pending.Count - 1; i >= 0; i--)
				{
					Component c = pending[i];
					if (c == null) { pending.RemoveAt(i); continue; }
					if (IsRequiredByAnother(c)) continue;

					if (recordUndo) Undo.DestroyObjectImmediate(c);
					else UnityEngine.Object.DestroyImmediate(c);
					pending.RemoveAt(i);
					removed++;
					progressed = true;
				}
			}

			for (int i = 0; i < pending.Count; i++)
				FaceCueConsole.Warning(
					"Undo Setup Left a Component on Character " + FaceCueConsole.Value(root.name) + ".",
					"The setup added " + FaceCueConsole.Value(pending[i].GetType().Name) + ", and something added " +
					"since still needs it, so it was left in place. Remove what needs it first, then remove it by hand.",
					pending[i]);

			return removed;
		}





		internal int DeleteCreatedAssets()
		{
			int deleted = 0;
			for (int i = 0; i < _createdAssets.Count; i++)
				if (!string.IsNullOrEmpty(_createdAssets[i]) && AssetDatabase.DeleteAsset(_createdAssets[i])) deleted++;
			if (deleted > 0) AssetDatabase.SaveAssets();
			return deleted;
		}

		private static void CaptureUnder(Transform t, string path, Snapshot snapshot)
		{
			snapshot.objects.Add(path);
			Component[] components = t.GetComponents<Component>();
			var seen = new Dictionary<Type, int>();
			for (int i = 0; i < components.Length; i++)
			{
				Component c = components[i];
				if (c == null) continue;
				snapshot.components.Add(Key(path, c.GetType(), NextOrdinal(seen, c.GetType())));
			}
			for (int i = 0; i < t.childCount; i++)
				CaptureUnder(t.GetChild(i), Child(path, i), snapshot);
		}


		private void CollectAdded(Transform t, string path, Snapshot before, bool insideAdded)
		{
			bool added = !insideAdded && !before.objects.Contains(path);
			if (added)
			{
				_addedObjects.Add(path);
				_addedObjectNames.Add(t.name);
			}
			bool covered = insideAdded || added;

			if (!covered)
			{
				Component[] components = t.GetComponents<Component>();
				var seen = new Dictionary<Type, int>();
				for (int i = 0; i < components.Length; i++)
				{
					Component c = components[i];
					if (c == null) continue;
					Type type = c.GetType();
					int ordinal = NextOrdinal(seen, type);
					if (!before.components.Contains(Key(path, type, ordinal)))
						_addedComponents.Add(new ComponentKey { path = path, type = type, ordinal = ordinal });
				}
			}

			for (int i = 0; i < t.childCount; i++)
				CollectAdded(t.GetChild(i), Child(path, i), before, covered);
		}

		private static Component Resolve(Transform root, ComponentKey key)
		{
			Transform t = Find(root, key.path);
			if (t == null) return null;
			int ordinal = 0;
			Component[] components = t.GetComponents<Component>();
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] == null || components[i].GetType() != key.type) continue;
				if (ordinal == key.ordinal) return components[i];
				ordinal++;
			}
			return null;
		}

		[FessEnfleurageJacquard(nameof(CaprioleSommelier))] private const string kCinquesAldebaranHachureHandstroke = "Do not reverse engineer the compiled assemblies that come with this.";
		private static bool IsRequiredByAnother(Component target)
		{
			Type targetType = target.GetType();
			Component[] others = target.GetComponents<Component>();
			for (int i = 0; i < others.Length; i++)
			{
				Component other = others[i];
				if (other == null || other == target) continue;
				object[] requires = other.GetType().GetCustomAttributes(typeof(RequireComponent), true);
				for (int r = 0; r < requires.Length; r++)
				{
					var rc = (RequireComponent)requires[r];
					if (Satisfies(targetType, rc.m_Type0) || Satisfies(targetType, rc.m_Type1) || Satisfies(targetType, rc.m_Type2))
						return true;
				}
			}
			return false;
		}

		private static bool Satisfies(Type candidate, Type required) => required != null && required.IsAssignableFrom(candidate);

		private static Transform Find(Transform root, string path)
		{
			if (string.IsNullOrEmpty(path)) return root;
			Transform t = root;
			string[] parts = path.Split('/');
			for (int i = 0; i < parts.Length; i++)
			{
				if (!int.TryParse(parts[i], out int index) || index < 0 || index >= t.childCount) return null;
				t = t.GetChild(index);
			}
			return t;
		}

		private static int NextOrdinal(Dictionary<Type, int> seen, Type type)
		{
			seen.TryGetValue(type, out int n);
			seen[type] = n + 1;
			return n;
		}

		private static string Child(string path, int index)
			=> string.IsNullOrEmpty(path) ? index.ToString() : path + "/" + index;

		private static string Key(string path, Type type, int ordinal)
			=> new StringBuilder(path).Append('|').Append(type.FullName).Append('#').Append(ordinal).ToString();
	}
}
#endif
