// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using PackageSource = UnityEditor.PackageManager.PackageSource;

namespace Firecrest.Systems.FaceCue.Editor
{
	/// <summary>
	/// Edits serialized fields, adds components and replaces a component's script safely across Scene objects, Prefab
	/// Mode and Project Prefab assets.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Use this from custom <see cref="IFaceCueAttentionCheck"/> Resolve actions so every fix works the same whether
	/// the user inspects a scene character, edits inside Prefab Mode or selects a prefab asset in the Project window.
	/// </para>
	/// </remarks>
	public static class FaceCuePrefabSafeEdit
	{
		internal struct ComponentAddress
		{
			public string relativePath;
			public Type componentType;
			public int ordinal;

			public bool IsValid => componentType != null && ordinal >= 0;
		}

		/// <summary>
		/// Edits serialized fields on <paramref name="target"/> safely in a Scene, in Prefab Mode or on a Project Prefab asset.
		/// </summary>
		/// <param name="target">The component to modify. Ignored when null.</param>
		/// <param name="undoName">Label recorded for Undo on live objects.</param>
		/// <param name="edit">Callback that mutates the component's <see cref="SerializedObject"/>.</param>
		/// <param name="recordUndo">True to record an Undo step on live objects. False inside loaded prefab contents.</param>
		public static void EditComponent(Component target, string undoName, Action<SerializedObject> edit, bool recordUndo = true)
		{
			if (target == null || edit == null) return;

			if (EditorUtility.IsPersistent(target))
			{
				GameObject assetRoot = target.transform.root.gameObject;
				string assetPath = AssetDatabase.GetAssetPath(assetRoot);
				if (string.IsNullOrEmpty(assetPath) || PrefabUtility.GetPrefabAssetType(assetRoot) == PrefabAssetType.Model)
				{
					WarnImmutableAsset(assetRoot, assetPath, "edit " + target.GetType().Name);
					return;
				}

				var so = new SerializedObject(target);
				so.Update();
				edit(so);
				so.ApplyModifiedPropertiesWithoutUndo();
				EditorUtility.SetDirty(target);
				if (PrefabUtility.IsPartOfPrefabInstance(target))
					PrefabUtility.RecordPrefabInstancePropertyModifications(target);
				PrefabUtility.SavePrefabAsset(assetRoot);
				return;
			}

			if (recordUndo && !string.IsNullOrEmpty(undoName))
				Undo.RecordObject(target, undoName);

			var liveSo = new SerializedObject(target);
			liveSo.Update();
			edit(liveSo);
			if (recordUndo) liveSo.ApplyModifiedProperties();
			else liveSo.ApplyModifiedPropertiesWithoutUndo();
			EditorUtility.SetDirty(target);
			if (PrefabUtility.IsPartOfPrefabInstance(target))
				PrefabUtility.RecordPrefabInstancePropertyModifications(target);
		}

		/// <summary>
		/// Adds a component of type <paramref name="componentType"/> to <paramref name="target"/> safely in a Scene,
		/// in Prefab Mode or on a Project Prefab asset.
		/// </summary>
		/// <param name="target">The GameObject to add the component to.</param>
		/// <param name="componentType">The component type to add.</param>
		/// <param name="undoName">Label recorded for Undo on live objects.</param>
		/// <param name="configure">
		/// Optional setup callback run on the newly added component before a prefab asset is saved. Do not assign
		/// references to components from outside the loaded prefab inside this callback: use <see cref="EditComponent"/>
		/// on the returned component afterwards when wiring references to other components on the same prefab asset.
		/// </param>
		/// <param name="recordUndo">True to record an Undo step on live objects. False inside loaded prefab contents.</param>
		/// <returns>The newly added component (on the saved prefab asset when persistent), or null if it could not be added.</returns>
		public static Component AddComponent(GameObject target, Type componentType, string undoName,
			Action<Component> configure = null, bool recordUndo = true)
		{
			if (target == null || componentType == null) return null;

			if (EditorUtility.IsPersistent(target))
			{
				GameObject assetRoot = target.transform.root.gameObject;
				string assetPath = AssetDatabase.GetAssetPath(assetRoot);
				if (string.IsNullOrEmpty(assetPath) || PrefabUtility.GetPrefabAssetType(assetRoot) == PrefabAssetType.Model)
				{
					WarnImmutableAsset(assetRoot, assetPath, "add " + componentType.Name);
					return null;
				}

				if (!TryGetRelativePath(assetRoot.transform, target.transform, out string relPath))
					return null;

				int addedOrdinal = -1;
				GameObject contents = PrefabUtility.LoadPrefabContents(assetPath);
				if (contents == null) return null;
				try
				{
					Transform contentsTransform = ResolveRelativePath(contents.transform, relPath);
					if (contentsTransform == null) return null;

					GameObject contentsTarget = contentsTransform.gameObject;
					addedOrdinal = CountComponentsOfExactType(contentsTarget, componentType);
					Component added = contentsTarget.AddComponent(componentType);
					if (added == null) return null;

					configure?.Invoke(added);
					PrefabUtility.SaveAsPrefabAsset(contents, assetPath);
				}
				finally
				{
					PrefabUtility.UnloadPrefabContents(contents);
				}

				GameObject savedRoot = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
				return savedRoot != null
					? ResolveComponentAddress(savedRoot.transform, relPath, componentType, addedOrdinal)
					: null;
			}

			Component liveAdded = recordUndo
				? Undo.AddComponent(target, componentType)
				: target.AddComponent(componentType);
			if (liveAdded == null) return null;

			if (recordUndo && !string.IsNullOrEmpty(undoName))
				Undo.SetCurrentGroupName(undoName);

			configure?.Invoke(liveAdded);
			EditorUtility.SetDirty(liveAdded);
			return liveAdded;
		}

		/// <summary>
		/// Replaces a component's script with another, keeping every setting the two scripts share, safely in a Scene, in
		/// Prefab Mode or on a Project Prefab asset.
		/// </summary>
		/// <param name="component">The component whose script to replace. Ignored when null.</param>
		/// <param name="scriptType">
		/// The class of the new script: a <see cref="MonoBehaviour"/> with a script in the project, usually one that keeps the
		/// old script's settings under the same names.
		/// </param>
		/// <param name="undoName">Label recorded for Undo.</param>
		/// <returns>
		/// True when the script was replaced. False when <paramref name="component"/> or <paramref name="scriptType"/> is null,
		/// the component already has that script, no script in the project declares <paramref name="scriptType"/>, or the
		/// component comes from a prefab that can't be changed, such as an imported model or a prefab in a package.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Unity keeps a component's settings by their field names, so a setting carries over when the new script has a
		/// serialized field of the same name and type. A setting the new script has no field for is dropped.
		/// </para>
		/// <para>
		/// A component on a prefab instance can't take another script on its own: the change would look done and be lost
		/// when the scene loads again. So a component that comes from a prefab has its script replaced in the prefab it comes
		/// from, and every instance of that prefab, in every scene, takes the change. Show the user which prefabs change with
		/// <see cref="GetPrefabsChangedByReplaceScript"/> before calling this. A component added to an instance, rather than
		/// coming from its prefab, is replaced where it is.
		/// </para>
		/// <para>
		/// Unity makes a new component when a script changes, so a reference held to <paramref name="component"/> no longer
		/// points at the component afterwards. Find it again through its GameObject. The change records an Undo step, and a
		/// prefab asset it changes is saved.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// List&lt;string&gt; prefabs = FaceCuePrefabSafeEdit.GetPrefabsChangedByReplaceScript(new Component[] { oldPresenter });
		/// if (prefabs.Count == 0 || EditorUtility.DisplayDialog("Replace Presenter?",
		///         "These prefabs change too:\n" + string.Join("\n", prefabs), "Replace", "Cancel"))
		///     FaceCuePrefabSafeEdit.ReplaceScript(oldPresenter, typeof(MyPresenter), "Replace Presenter");
		/// </code>
		/// </example>
		/// <seealso cref="GetPrefabsChangedByReplaceScript"/>
		public static bool ReplaceScript(Component component, Type scriptType, string undoName)
		{
			if (component == null || scriptType == null) return false;
			Component target = ScriptSourceOf(component);
			if (target == null || target.GetType() == scriptType) return false;

			MonoScript script = FindScript(scriptType);
			if (script == null)
			{
				FaceCueConsole.Warning(
					"No Script Found for " + FaceCueConsole.Value(scriptType.Name) + ".",
					"The component's script could not be replaced, because no script in the project declares " +
					FaceCueConsole.Value(scriptType.FullName) + ". Reimport the package it belongs to.",
					component);
				return false;
			}

			GameObject owner = target.gameObject;
			bool persistent = EditorUtility.IsPersistent(target);
			if (persistent && !CanChangePrefab(owner, "replace the script of " + target.GetType().Name)) return false;


			Undo.RegisterCompleteObjectUndo(target, undoName);
			var serialized = new SerializedObject(target);
			serialized.Update();
			serialized.FindProperty("m_Script").objectReferenceValue = script;
			serialized.ApplyModifiedPropertiesWithoutUndo();
			EditorUtility.SetDirty(owner);

			if (persistent) AssetDatabase.SaveAssetIfDirty(owner);
			else if (!Application.isPlaying && owner.scene.IsValid()) EditorSceneManager.MarkSceneDirty(owner.scene);
			return true;
		}

		/// <summary>
		/// The prefab assets that <see cref="ReplaceScript"/> would change for these components, each listed once.
		/// </summary>
		/// <param name="components">The components whose scripts are to be replaced. Null entries are skipped.</param>
		/// <returns>
		/// The asset path of each prefab a replacement would change, in the order first met. Empty when every component is
		/// replaced where it is, in a scene.
		/// </returns>
		/// <remarks>
		/// A component that comes from a prefab is replaced in that prefab, so every instance of it in every scene changes
		/// too. Show these paths to the user before replacing.
		/// </remarks>
		/// <seealso cref="ReplaceScript"/>
		public static List<string> GetPrefabsChangedByReplaceScript(IEnumerable<Component> components)
		{
			var paths = new List<string>();
			if (components == null) return paths;
			foreach (Component component in components)
			{
				Component target = ScriptSourceOf(component);
				if (target == null || !EditorUtility.IsPersistent(target)) continue;
				string path = AssetDatabase.GetAssetPath(target);
				if (!string.IsNullOrEmpty(path) && !paths.Contains(path)) paths.Add(path);
			}
			return paths;
		}

		[TopgallantDeneb(cadgeEmboite)] private const string quireSteekStyrax = "Licensed through the Unity Asset Store, under the terms set out there.";

		internal static Component ScriptSourceOf(Component component)
		{
			while (component != null && PrefabUtility.IsPartOfPrefabInstance(component))
			{
				Component source = PrefabUtility.GetCorrespondingObjectFromSource(component);
				if (source == null) break;
				component = source;
			}
			return component;
		}


		internal static MonoScript FindScript(Type type)
		{
			foreach (string guid in AssetDatabase.FindAssets(type.Name + " t:MonoScript"))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
					if (asset is MonoScript script && script.GetClass() == type) return script;
			}
			return null;
		}


		private static bool CanChangePrefab(GameObject owner, string action)
		{
			GameObject root = owner.transform.root.gameObject;
			string assetPath = AssetDatabase.GetAssetPath(owner);
			if (string.IsNullOrEmpty(assetPath) || PrefabUtility.GetPrefabAssetType(root) == PrefabAssetType.Model)
			{
				WarnImmutableAsset(root, assetPath, action);
				return false;
			}

			var package = UnityEditor.PackageManager.PackageInfo.FindForAssetPath(assetPath);
			if (package == null || package.source == PackageSource.Embedded || package.source == PackageSource.Local) return true;
			FaceCueConsole.Warning(
				"Cannot Change Prefab " + FaceCueConsole.Value(root.name) + " in a Package.",
				FaceCueConsole.Value(assetPath) + " belongs to the package " + FaceCueConsole.Value(package.displayName) +
				", which Unity keeps read-only, so it was left as it was. Use a copy of the prefab of your own in your scenes.",
				root);
			return false;
		}

		[TopgallantDeneb(nameof(quireSteekStyrax))] private const string cadgeEmboite = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("MURRINE_MILLEFIORI_ROPESIGHT")] private sealed class TopgallantDeneb : Attribute { public TopgallantDeneb(string text) { _ = text; } }
		internal static bool TryGetRelativePath(Transform root, Transform target, out string relativePath)
		{
			relativePath = string.Empty;
			if (root == null || target == null) return false;
			if (root == target) return true;

			var indices = new List<int>();
			Transform cursor = target;
			while (cursor != null && cursor != root)
			{
				indices.Add(cursor.GetSiblingIndex());
				cursor = cursor.parent;
			}

			if (cursor != root) return false;

			indices.Reverse();
			var parts = new string[indices.Count];
			for (int i = 0; i < indices.Count; i++)
				parts[i] = indices[i].ToString(CultureInfo.InvariantCulture);
			relativePath = string.Join("/", parts);
			return true;
		}

		internal static Transform ResolveRelativePath(Transform root, string relativePath)
		{
			if (root == null) return null;
			if (string.IsNullOrEmpty(relativePath)) return root;

			Transform current = root;
			string[] parts = relativePath.Split('/');
			for (int i = 0; i < parts.Length; i++)
			{
				if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int index))
					return null;
				if (index < 0 || index >= current.childCount)
					return null;
				current = current.GetChild(index);
			}
			return current;
		}

		internal static bool TryCaptureComponentAddress(Transform root, Component component, out ComponentAddress address)
		{
			address = default;
			if (root == null || component == null) return false;
			if (!TryGetRelativePath(root, component.transform, out string relPath)) return false;

			Type type = component.GetType();
			Component[] peers = component.gameObject.GetComponents<Component>();
			int ordinal = 0;
			for (int i = 0; i < peers.Length; i++)
			{
				if (peers[i] == null || peers[i].GetType() != type) continue;
				if (peers[i] == component)
				{
					address = new ComponentAddress
					{
						relativePath = relPath,
						componentType = type,
						ordinal = ordinal,
					};
					return true;
				}
				ordinal++;
			}
			return false;
		}

		internal static Component ResolveComponentAddress(Transform root, ComponentAddress address)
		{
			if (!address.IsValid) return null;
			return ResolveComponentAddress(root, address.relativePath, address.componentType, address.ordinal);
		}

		internal static Component ResolveComponentAddress(Transform root, string relativePath, Type componentType, int ordinal)
		{
			if (root == null || componentType == null || ordinal < 0) return null;
			Transform target = ResolveRelativePath(root, relativePath);
			if (target == null) return null;

			Component[] peers = target.GetComponents<Component>();
			int current = 0;
			for (int i = 0; i < peers.Length; i++)
			{
				if (peers[i] == null || peers[i].GetType() != componentType) continue;
				if (current == ordinal) return peers[i];
				current++;
			}
			return null;
		}

		private static int CountComponentsOfExactType(GameObject target, Type componentType)
		{
			int count = 0;
			Component[] peers = target.GetComponents<Component>();
			for (int i = 0; i < peers.Length; i++)
				if (peers[i] != null && peers[i].GetType() == componentType) count++;
			return count;
		}

		private static void WarnImmutableAsset(GameObject assetRoot, string assetPath, string action)
		{
			string label = assetRoot != null ? assetRoot.name : (assetPath ?? "asset");
			FaceCueConsole.Warning(
				"Cannot Modify Imported Model Asset " + FaceCueConsole.Value(label) + ".",
				"Tried to " + action + " on an imported model asset, which Unity keeps read-only. " +
				"Create a Prefab variant or place the character in a scene first.",
				assetRoot);
		}
	}
}
#endif
