// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{
	/// <summary>
	/// The character the OneClick Wizard is setting up, as an <see cref="IOneClickSourceSetup"/> receives it.
	/// </summary>
	public sealed class OneClickSourceSetupContext
	{
		/// <summary>
		/// Describes one setup.
		/// </summary>
		/// <param name="sourceType">The source to add.</param>
		/// <param name="characterRoot">The object the wizard set up.</param>
		/// <param name="brain">The character's FaceCue Brain.</param>
		/// <param name="audioSource">The Audio Source FaceCue follows for the character's voice, or null when it has none.</param>
		/// <param name="recordUndo">Whether the changes are undoable, which they are in a scene and not inside a prefab asset.</param>
		public OneClickSourceSetupContext(Type sourceType, GameObject characterRoot, FaceCueBrain brain, AudioSource audioSource,
			bool recordUndo)
		{
			SourceType = sourceType;
			CharacterRoot = characterRoot;
			Brain = brain;
			AudioSource = audioSource;
			RecordUndo = recordUndo;
		}

		/// <summary>The source to add: the setup's own type, or one derived from it.</summary>
		public Type SourceType { get; }

		/// <summary>The object the wizard set up, the character's root.</summary>
		public GameObject CharacterRoot { get; }

		/// <summary>The character's FaceCue Brain, which may sit on the root or below it.</summary>
		public FaceCueBrain Brain { get; }

		/// <summary>The Audio Source FaceCue follows for the character's voice, or null when it has none.</summary>
		public AudioSource AudioSource { get; }

		/// <summary>
		/// Whether the changes are undoable. True in a scene. False while the wizard edits a prefab asset's contents, which
		/// are saved into the asset instead.
		/// </summary>
		public bool RecordUndo { get; }

		/// <summary>
		/// Adds a component to an object, undoably when <see cref="RecordUndo"/> is true.
		/// </summary>
		/// <param name="target">The object to add to.</param>
		/// <param name="componentType">The component to add.</param>
		/// <returns>The new component.</returns>
		public Component AddComponent(GameObject target, Type componentType) =>
			RecordUndo ? Undo.AddComponent(target, componentType) : target.AddComponent(componentType);

		/// <summary>
		/// Records an object before the setup changes it, so Undo puts it back, when <see cref="RecordUndo"/> is true.
		/// </summary>
		/// <param name="target">The object about to change.</param>
		public void RecordChange(UnityEngine.Object target)
		{
			if (RecordUndo && target != null) Undo.RecordObject(target, "Set Up FaceCue Source");
		}
	}
}
#endif
