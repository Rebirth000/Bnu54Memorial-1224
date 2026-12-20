// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{


	public partial class SpeakerContext
	{
		[System.NonSerialized] private FaceCueBrain _lookingBrain;
		private bool _warnedNoBrainForLooking;

		/// <inheritdoc cref="FaceCueBrain.SetLookTargetCharacter(FaceCueCharacter, LookAtPart)"/>
		public void SetLookTargetCharacter(FaceCueCharacter character, LookAtPart part = LookAtPart.Eyes)
			=> LookingBrain()?.SetLookTargetCharacter(character, part);

		/// <inheritdoc cref="FaceCueBrain.SetLookTargetCharacter(object, FaceCueCharacter, LookAtPart)"/>
		public void SetLookTargetCharacter(object owner, FaceCueCharacter character, LookAtPart part = LookAtPart.Eyes)
			=> LookingBrain()?.SetLookTargetCharacter(owner, character, part);

		/// <inheritdoc cref="FaceCueBrain.ReleaseLookTargetOverride"/>
		public bool ReleaseLookTargetOverride()
		{
			FaceCueBrain brain = LookingBrain();
			return brain != null && brain.ReleaseLookTargetOverride();
		}

		/// <inheritdoc cref="FaceCueBrain.TryReleaseLookTargetOverride(object)"/>
		public bool TryReleaseLookTargetOverride(object owner)
		{
			FaceCueBrain brain = LookingBrain();
			return brain != null && brain.TryReleaseLookTargetOverride(owner);
		}

		/// <inheritdoc cref="FaceCueBrain.ForceClearLookTargetOverride"/>
		public bool ForceClearLookTargetOverride()
		{
			FaceCueBrain brain = LookingBrain();
			return brain != null && brain.ForceClearLookTargetOverride();
		}

		/// <inheritdoc cref="FaceCueBrain.LookTargetCharacter"/>
		public FaceCueCharacter LookTargetCharacter
		{
			get
			{
				FaceCueBrain brain = LookingBrain();
				return brain != null ? brain.LookTargetCharacter : null;
			}
		}

		/// <inheritdoc cref="FaceCueBrain.LookTargetPart"/>
		public LookAtPart LookTargetPart
		{
			get
			{
				FaceCueBrain brain = LookingBrain();
				return brain != null ? brain.LookTargetPart : LookAtPart.Eyes;
			}
		}


		private FaceCueBrain LookingBrain()
		{
			if (_lookingBrain == null) _lookingBrain = GetComponent<FaceCueBrain>();
			if (_lookingBrain != null) return _lookingBrain;
			if (_warnedNoBrainForLooking) return null;
			_warnedNoBrainForLooking = true;
			FaceCueConsole.Warning(
				"Look Call Ignored on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(this)) + ".",
				"The Speaker Context passes its look calls to the character's FaceCue Brain, and there is no FaceCue " +
				"Brain on the same object, so the call did nothing and its reads report nothing. Add a FaceCue Brain " +
				"to the character.",
				this);
			return null;
		}
	}
}
