// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.CharacterCreator
{
















	/// <summary>
	/// Keeps a Character Creator character's own scripts in step with FaceCue, and drives the pupil on the Character Creator
	/// tiers that size it through the eye material.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Goes on the character's model root, the object at the top of the imported character. OneClick adds it to a Character
	/// Creator character that needs it, and the FaceCue Brain's Conflict Assessment offers it for a Bone Driver that has none.
	/// </para>
	/// <para>
	/// With the CC/iC Unity Tools integration on in the FaceCue Hub, it runs a CC5 HD character's Bone Driver once a frame after
	/// FaceCue has written the character, so the corrective shapes, the copied face meshes and the jaw follow the face as it
	/// is drawn. The Bone Driver's own eye, head and neck driving is switched off while the game runs, since FaceCue turns
	/// those. Nothing changes on the Bone Driver as saved, and disabling or removing this component puts it back.
	/// </para>
	/// <para>
	/// With <see cref="MaterialPupil"/> on Auto, it sizes the pupil through the cornea material from the character's pupil
	/// dilation wherever no blend shape sizes it, which is the Standard and Traditional tiers. It stands down while the
	/// character also carries the older Character Creator Pupil Material component, so the pupil is never driven twice.
	/// </para>
	/// </remarks>
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[AddComponentMenu("FaceCue/Integrations/FaceCue Character Creator Bridge")]
	[HelpURL("https://facecue.net/help/character-creator-bridge")]
	public sealed partial class FaceCueCharacterCreatorBridge : MonoBehaviour
	{
		/// <summary>The full type name of Reallusion's Bone Driver, from the CC/iC Unity Tools runtime.</summary>
		public const string BoneDriverTypeName = "Reallusion.Runtime.BoneDriver";

		/// <summary>
		/// Whether the bridge sizes a character's pupils through the eye material.
		/// </summary>
		public enum MaterialPupilMode
		{
			/// <summary>
			/// On when the character's eye materials carry a pupil size and its eyes map sizes the pupil through no blend shape,
			/// off otherwise.
			/// </summary>
			Auto,

			/// <summary>Never. The pupils keep the size the material sets.</summary>
			Off,
		}

		[Tooltip("Sizes this character's pupils through the eye material, following how wide FaceCue opens them, for the " +
		         "Character Creator tiers whose pupils have no blend shape.\n\n" +
		         "Auto: on when the eye material can size the pupil and no blend shape already does.\n" +
		         "Off: the pupils keep the size the material sets.")]
		[SerializeField] private MaterialPupilMode _materialPupilMode = MaterialPupilMode.Auto;

		private FaceCueCharacter _character;
		private Action<FaceCueCharacter> _onPostApply;
		private int _stepFrame = -1;

		/// <summary>
		/// Whether this bridge sizes the pupils through the eye material, as set in its inspector.
		/// </summary>
		/// <remarks>
		/// On Auto, the bridge sizes them when the character's eye materials carry a pupil size and its eyes map sizes the pupil
		/// through no blend shape, which is the case for the Character Creator Standard and Traditional tiers. A character whose
		/// pupils are blend shapes is never sized twice. It has no effect while the character also carries the older Character
		/// Creator Pupil Material component.
		/// </remarks>
		public MaterialPupilMode MaterialPupil => _materialPupilMode;

		/// <summary>
		/// Whether a OneClick family drives its pupil through the cornea material rather than a blend shape.
		/// </summary>
		/// <param name="familyId">A OneClick family id (e.g. <c>cc.standard</c>). Null returns false.</param>
		/// <returns>True for the Character Creator tiers that ship no pupil blend shape.</returns>
		/// <remarks>
		/// OneClick offers the bridge from it. Extended and HD carry pupil shapes, Standard and Traditional carry none. The bridge
		/// itself decides from the character, not the family, so one added by hand behaves the same.
		/// </remarks>
		public static bool IsMaterialPupilFamily(string familyId)
			=> string.Equals(familyId, "cc.standard", StringComparison.Ordinal)
			|| string.Equals(familyId, "cc.traditional", StringComparison.Ordinal);

		/// <summary>
		/// The first Bone Driver on a character, found by type name.
		/// </summary>
		/// <param name="root">The object to search, itself included. Null returns null.</param>
		/// <returns>The first Bone Driver on the root or under it, or null when there is none or the CC/iC Unity Tools are not
		/// installed.</returns>
		public static Component FindBoneDriver(GameObject root)
		{
			if (root == null) return null;
			foreach (MonoBehaviour behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
				if (behaviour != null && behaviour.GetType().FullName == BoneDriverTypeName) return behaviour;
			return null;
		}

		private void OnEnable()
		{
			EnablePupil();
			if (!Application.isPlaying) return;

			bool took = TakeBoneDrivers();
			if (!took && !PupilBound) return;
			_character = GetComponentInParent<FaceCueCharacter>();
			if (_character == null) return;
			if (_onPostApply == null) _onPostApply = AfterFaceCue;
			_character.OnPostApply += _onPostApply;
		}



		private void OnValidate()
		{
			if (!isActiveAndEnabled) return;
			if (Application.isPlaying)
			{
				OnDisable();
				OnEnable();
			}
			else if (_pupilEnabledFor != _materialPupilMode)
			{
				DisablePupil();
				EnablePupil();
			}
		}

		private void OnDisable()
		{
			if (_character != null) _character.OnPostApply -= _onPostApply;
			_character = null;
			ReleaseBoneDrivers();
			DisablePupil();
		}

		private void AfterFaceCue(FaceCueCharacter character) => Step();

		private void LateUpdate()
		{

			if (!Application.isPlaying)
			{
				StepPupil();
				return;
			}

			if (_character == null || !_character.isActiveAndEnabled) Step();
		}

		private void Step()
		{
			if (_stepFrame == Time.frameCount) return;
			_stepFrame = Time.frameCount;
			StepBoneDrivers();
			StepPupil();
		}
	}
}
