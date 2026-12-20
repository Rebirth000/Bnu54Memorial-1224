// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// Someone the dialogue facts name: a FaceCue character, or the transform of someone without one, such as
	/// the player.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The character is read first, always. The transform stands for someone who has no FaceCue character, and
	/// is read only when no character is given. The name is for matching and display, and changes nothing on its
	/// own.
	/// </para>
	/// <para>
	/// The default value names nobody, and <see cref="IsEmpty"/> is true for it.
	/// </para>
	/// </remarks>
	public readonly struct DialogueCharacterRef
	{
		/// <summary>The FaceCue character named, or null when the one named has none.</summary>
		public FaceCueCharacter Character { get; }

		/// <summary>The transform of the one named, read only when <see cref="Character"/> is null.</summary>
		public Transform Transform { get; }

		/// <summary>A name for the one named, as the dialogue tool calls them, or null.</summary>
		public string Name { get; }

		/// <summary>Names a FaceCue character.</summary>
		/// <param name="character">The character.</param>
		/// <param name="name">A name for the character, as the dialogue tool calls it, or null.</param>
		public DialogueCharacterRef(FaceCueCharacter character, string name = null)
		{
			Character = character;
			Transform = null;
			Name = name;
		}

		/// <summary>Names someone without a FaceCue character by their transform, such as the player's camera.</summary>
		/// <param name="transform">Their transform.</param>
		/// <param name="name">A name for them, as the dialogue tool calls them, or null.</param>
		public DialogueCharacterRef(Transform transform, string name = null)
		{
			Character = null;
			Transform = transform;
			Name = name;
		}

		/// <summary>Names a FaceCue character together with a transform of its own, such as its dialogue tool's actor.</summary>
		/// <param name="character">The character, read first.</param>
		/// <param name="transform">A transform on the same character, read only when the character is null.</param>
		/// <param name="name">A name for the character, as the dialogue tool calls it, or null.</param>
		public DialogueCharacterRef(FaceCueCharacter character, Transform transform, string name)
		{
			Character = character;
			Transform = transform;
			Name = name;
		}

		/// <summary>True when this names nobody: no character and no transform, or both destroyed.</summary>
		public bool IsEmpty => Character == null && Transform == null;

		/// <summary>True when this names <paramref name="character"/>.</summary>
		/// <param name="character">The character to compare with.</param>
		/// <returns>True when <see cref="Character"/> is that same character. A transform alone never matches.</returns>
		public bool Is(FaceCueCharacter character) => character != null && ReferenceEquals(Character, character);

		/// <summary>
		/// Names whoever a dialogue tool's object stands for: the FaceCue character on it, otherwise its transform.
		/// </summary>
		/// <param name="target">The object the dialogue tool names, such as an actor's GameObject. May be null.</param>
		/// <param name="name">A name for the one named, as the dialogue tool calls them, or null.</param>
		/// <returns>
		/// The FaceCue character found on <paramref name="target"/>, together with the target's transform. When the
		/// object has no character, its transform alone. When <paramref name="target"/> is null, a value that names
		/// nobody.
		/// </returns>
		/// <remarks>
		/// <para>
		/// The character is looked for on the object itself, then on its parents, then on its children, so an actor
		/// set up on a character's root finds a brain placed on the model below it. The first one found is used.
		/// </para>
		/// <para>
		/// Call it when a line starts or when a conversation begins, not every frame, since it searches the
		/// object's hierarchy.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // when a line starts, for the actor your dialogue tool says is speaking
		/// DialogueCharacterRef speaker = DialogueCharacterRef.Resolve(speakerObject, "Guard");
		/// _builder.AddLineSpeaker(speaker);
		/// </code>
		/// </example>
		public static DialogueCharacterRef Resolve(GameObject target, string name = null)
		{
			if (target == null) return default;
			Transform transform = target.transform;
			FaceCueCharacter character = FindCharacter(target);
			return character != null
				? new DialogueCharacterRef(character, transform, name)
				: new DialogueCharacterRef(transform, name);
		}

		/// <summary>
		/// Names whoever a dialogue tool's component stands for: the FaceCue character on its object, otherwise its
		/// transform.
		/// </summary>
		/// <param name="target">A component on the object the dialogue tool names. May be null.</param>
		/// <param name="name">A name for the one named, as the dialogue tool calls them, or null.</param>
		/// <returns>The same as <see cref="Resolve(GameObject, string)"/> for the component's GameObject.</returns>
		/// <remarks>
		/// A <see cref="FaceCueCharacter"/> passed here is named as itself, with its own transform.
		/// </remarks>
		public static DialogueCharacterRef Resolve(Component target, string name = null)
		{
			if (target == null) return default;
			if (target is FaceCueCharacter character) return new DialogueCharacterRef(character, character.transform, name);
			return Resolve(target.gameObject, name);
		}

		/// <summary>
		/// Names a character from what a dialogue tool gives for it, a character, a transform or both, leaving out a
		/// transform that does not belong to the character.
		/// </summary>
		/// <param name="character">The FaceCue character the tool names, or null when it names only a transform.</param>
		/// <param name="transform">A transform the tool gives for the same one, or null.</param>
		/// <param name="name">A name for the one named, as the dialogue tool calls them, or null.</param>
		/// <returns>
		/// The character with the transform when the transform is part of the character: the character's own
		/// transform, one of its parents or one of its children. The character alone when the transform is somewhere
		/// else. With no character, the same as <see cref="Resolve(GameObject, string)"/> for the transform's object.
		/// </returns>
		/// <remarks>
		/// A transform that is somewhere else in the scene names someone other than the character, so it is left out
		/// and a setup warning names both, once for each pair. The character is kept, since it is always read first.
		/// </remarks>
		public static DialogueCharacterRef Resolve(FaceCueCharacter character, Transform transform, string name = null)
		{
			if (character == null) return transform != null ? Resolve(transform.gameObject, name) : default;
			if (transform == null) return new DialogueCharacterRef(character, character.transform, name);
			if (BelongsTo(transform, character)) return new DialogueCharacterRef(character, transform, name);

			WarnContradiction(character, transform);
			return new DialogueCharacterRef(character, character.transform, name);
		}

		private static FaceCueCharacter FindCharacter(GameObject target)
		{

			FaceCueCharacter character = target.GetComponentInParent<FaceCueCharacter>();
			return character != null ? character : target.GetComponentInChildren<FaceCueCharacter>();
		}

		private static bool BelongsTo(Transform transform, FaceCueCharacter character)
		{
			Transform root = character.transform;
			return transform.IsChildOf(root) || root.IsChildOf(transform);
		}

		private static void WarnContradiction(FaceCueCharacter character, Transform transform)
		{

			string key = "DialogueCharacterRef.Contradiction." + character.GetInstanceKey() + "." + transform.GetInstanceKey();
			if (!FaceCueConsole.ClaimOncePerSession(key)) return;

			string characterName = FaceCueConsole.CharacterName(character);
			FaceCueConsole.Warning(
				"Dialogue Reference Mismatch for Character " + FaceCueConsole.Value(characterName) + ".",
				"Your dialogue tool named the character " + FaceCueConsole.Value(characterName) + " together with the object " +
				FaceCueConsole.Value(transform.name) + ", which is not part of that character, so FaceCue uses the character and " +
				"leaves the object out. Check which object your dialogue tool links to this character.",
				character);
		}
	}
}
