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
	/// The character and rig family being inspected when an <see cref="IOneClickBridge"/> checks whether it applies
	/// or is already present.
	/// </summary>
	public sealed class OneClickBridgeContext
	{
		/// <summary>Creates a bridge inspection context.</summary>
		/// <param name="character">The character root currently selected in OneClick.</param>
		/// <param name="family">The selected rig family, or null when none is selected.</param>
		public OneClickBridgeContext(GameObject character, IOneClickFamily family)
		{
			Character = character;
			Family = family;
		}

		/// <summary>The character root being inspected.</summary>
		public GameObject Character { get; }

		/// <summary>The selected rig family, or null when none is selected.</summary>
		public IOneClickFamily Family { get; }

		/// <summary>The selected rig family's identifier, or null when no family is selected.</summary>
		public string FamilyId => Family?.Recipe?.familyId;
	}

	/// <summary>
	/// The character, FaceCue Brain and undo setting an <see cref="IOneClickBridge"/> receives while Apply runs.
	/// </summary>
	public sealed class OneClickBridgeApplyContext
	{
		/// <summary>Creates a bridge Apply context.</summary>
		/// <param name="characterRoot">The character root being set up.</param>
		/// <param name="brainHost">The object hosting the character's FaceCue Brain.</param>
		/// <param name="brain">The character's FaceCue Brain, or null during a maps-only Apply.</param>
		/// <param name="family">The rig family used for Apply, or null when none is selected.</param>
		/// <param name="recordUndo">True in a scene so changes are undoable. False inside loaded prefab contents.</param>
		public OneClickBridgeApplyContext(GameObject characterRoot, GameObject brainHost, FaceCueBrain brain,
			IOneClickFamily family, bool recordUndo)
		{
			CharacterRoot = characterRoot;
			BrainHost = brainHost;
			Brain = brain;
			Family = family;
			RecordUndo = recordUndo;
		}

		/// <summary>The character root being set up.</summary>
		public GameObject CharacterRoot { get; }

		/// <summary>The object hosting the character's FaceCue Brain.</summary>
		public GameObject BrainHost { get; }

		/// <summary>The character's FaceCue Brain, or null when Apply is generating maps without a Brain.</summary>
		public FaceCueBrain Brain { get; }

		/// <summary>The rig family used for Apply, or null when none is selected.</summary>
		public IOneClickFamily Family { get; }

		/// <summary>True when changes should be recorded on the Undo stack. False inside loaded prefab contents.</summary>
		public bool RecordUndo { get; }

		/// <summary>Adds a component to <paramref name="target"/>, undoably when <see cref="RecordUndo"/> is true.</summary>
		/// <param name="target">The object to add the component to.</param>
		/// <param name="componentType">The component type to add.</param>
		/// <returns>The added component, or null if <paramref name="target"/> or <paramref name="componentType"/> is null.</returns>
		public Component AddComponent(GameObject target, Type componentType)
		{
			if (target == null || componentType == null) return null;
			return RecordUndo ? Undo.AddComponent(target, componentType) : target.AddComponent(componentType);
		}

		/// <summary>Records <paramref name="target"/> for Undo before changing it when <see cref="RecordUndo"/> is true.</summary>
		/// <param name="target">The object about to change.</param>
		public void RecordChange(UnityEngine.Object target)
		{
			if (RecordUndo && target != null) Undo.RecordObject(target, "Set Up FaceCue Bridge");
		}
	}
}
#endif
