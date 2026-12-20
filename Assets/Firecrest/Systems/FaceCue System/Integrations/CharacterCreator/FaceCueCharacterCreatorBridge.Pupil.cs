// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.CharacterCreator
{





	public sealed partial class FaceCueCharacterCreatorBridge
	{

		internal enum PupilOutcome
		{
			Off,
			StoodDown,
			NoEyeMaterial,
			BlendShapes,
			NotBound,
			Driven,
		}

		private CharacterCreatorPupilWriter _pupil;


		private MaterialPupilMode _pupilEnabledFor;

		private bool PupilBound => _pupil != null && _pupil.Bound;

		internal PupilOutcome Pupil { get; private set; }

		private void EnablePupil()
		{
			_pupilEnabledFor = _materialPupilMode;
			Pupil = DecidePupil();
			if (Pupil != PupilOutcome.NotBound) return;

			if (_pupil == null) _pupil = new CharacterCreatorPupilWriter();
			if (_pupil.Bind(this, null, null, transform)) Pupil = PupilOutcome.Driven;
		}

		private PupilOutcome DecidePupil()
		{
			if (_materialPupilMode == MaterialPupilMode.Off) return PupilOutcome.Off;
			if (OlderPupilComponentEnabled()) return PupilOutcome.StoodDown;
			SkinnedMeshRenderer body = CharacterCreatorPupilWriter.FindBodyRenderer(transform);
			if (!CharacterCreatorPupilWriter.CorneaCarriesPupilScale(body)) return PupilOutcome.NoEyeMaterial;
			var eyes = GetComponentInParent<EyesDriver>();
			if (eyes != null && eyes.PupilDrivenByShapes()) return PupilOutcome.BlendShapes;
			return PupilOutcome.NotBound;
		}

		private void DisablePupil()
		{

			if (!PupilBound) return;
			_pupil.Clear();
			_pupil = null;
		}

		private void StepPupil()
		{
			if (PupilBound) _pupil.Apply();
		}


		private bool OlderPupilComponentEnabled()
		{
			var character = GetComponentInParent<FaceCueCharacter>();
			Transform from = character != null ? character.transform : transform;
#pragma warning disable CS0618
			foreach (CharacterCreatorPupilMaterial older in from.GetComponentsInChildren<CharacterCreatorPupilMaterial>(true))
				if (older.enabled) return true;
#pragma warning restore CS0618
			return false;
		}
	}
}
