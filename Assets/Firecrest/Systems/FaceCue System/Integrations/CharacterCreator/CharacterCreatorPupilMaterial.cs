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
	/// Drives the Character Creator cornea shader's <c>_PupilScale</c> from an <see cref="EyesDriver"/>'s published pupil
	/// dilation, for CC tiers with no pupil blendshape.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The <see cref="FaceCueCharacterCreatorBridge"/> does the same job with its Material Pupil on Auto, and is what
	/// OneClick adds to these characters. This component keeps working on characters already set up with it, and the bridge
	/// leaves the pupil to it while it is enabled.
	/// </para>
	/// <para>
	/// Opt-in. A character without this component behaves exactly as it did before, and a rig whose cornea submeshes cannot be
	/// resolved disables the component rather than logging every frame.
	/// </para>
	/// </remarks>
	[Obsolete("Use the FaceCue Character Creator Bridge, whose Material Pupil drives the pupil the same way.")]
	[ExecuteAlways]
	[AddComponentMenu("")]
	public sealed class CharacterCreatorPupilMaterial : MonoBehaviour
	{
		/// <summary>
		/// Whether a OneClick family drives its pupil through the cornea material rather than a blend shape.
		/// </summary>
		/// <param name="familyId">A OneClick family id (e.g. <c>cc.standard</c>). Null returns false.</param>
		/// <returns>True for the Character Creator tiers that ship no pupil blend shape.</returns>
		/// <remarks>Same answer as <see cref="FaceCueCharacterCreatorBridge.IsMaterialPupilFamily"/>.</remarks>
		public static bool IsMaterialPupilFamily(string familyId)
			=> FaceCueCharacterCreatorBridge.IsMaterialPupilFamily(familyId);

		[Tooltip("The eyes driver whose pupil dilation this follows.\n\n" +
		         "Left empty, it looks for one on this object or a parent when the scene starts.")]
		[SerializeField] private EyesDriver _eyesDriver;

		[Tooltip("The body renderer carrying the cornea submeshes. On a Character Creator " +
		         "character this is CC_Base_Body.\n\n" +
		         "Left empty, it looks for one in the children when the scene starts.")]
		[SerializeField] private SkinnedMeshRenderer _bodyRenderer;

		private readonly CharacterCreatorPupilWriter _writer = new CharacterCreatorPupilWriter();
		private FaceCueCharacter _character;
		private Action<FaceCueCharacter> _onPostApply;

		/// <summary>
		/// Resolved cornea submesh index for the left eye, or -1 when unresolved.
		/// </summary>
		public int LeftCorneaSlot => _writer.LeftSlot;

		/// <summary>
		/// Resolved cornea submesh index for the right eye, or -1 when unresolved.
		/// </summary>
		public int RightCorneaSlot => _writer.RightSlot;

		/// <summary>
		/// The character's authored resting <c>_PupilScale</c>, read off the shared material
		/// when the component bound. This is the value an arousal of zero reproduces.
		/// </summary>
		public float RestingPupilScale => _writer.RestingPupilScale;

		private void OnEnable()
		{


			if (!_writer.Bind(this, _eyesDriver, _bodyRenderer, transform.root))
			{
				enabled = false;
				return;
			}
			_eyesDriver = _writer.EyesDriver;
			_bodyRenderer = _writer.BodyRenderer;
			if (!Application.isPlaying) return;
			_character = GetComponentInParent<FaceCueCharacter>();
			if (_character == null) return;
			if (_onPostApply == null) _onPostApply = AfterFaceCue;
			_character.OnPostApply += _onPostApply;
		}

		private void OnDisable()
		{
			if (_character != null) _character.OnPostApply -= _onPostApply;
			_character = null;


			Clear();
		}

		private void AfterFaceCue(FaceCueCharacter character) => Apply();

		private void LateUpdate()
		{
			if (Application.isPlaying && _character != null && _character.isActiveAndEnabled) return;
			Apply();
		}

		/// <summary>
		/// Writes the driver's current pupil dilation to both cornea submeshes.
		/// </summary>
		/// <remarks>
		/// Called once a frame while the component is enabled, after FaceCue has written the character. Public so a caller
		/// driving the face on its own schedule, or a test, can apply a frame without going through the message loop. A
		/// no-op until the component has bound.
		/// </remarks>
		public void Apply() => _writer.Apply();

		/// <summary>
		/// Releases the property-block override on both cornea submeshes so the shared
		/// material's own <c>_PupilScale</c> drives them again.
		/// </summary>
		/// <remarks>
		/// Clears the whole block on those submeshes, so another script writing to the same
		/// submesh would lose its overrides too. Nothing else in FaceCue writes a property
		/// block.
		/// </remarks>
		public void Clear() => _writer.Clear();
	}
}
