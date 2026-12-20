// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{













	internal sealed class AmplitudeContribution : IAmplitudeContribution
	{
		private readonly SpeechAmplitudeProcessor _processor;
		private readonly SpeechDriver _owner;
		private FaceCueBrain _brain;

		internal AmplitudeContribution(SpeechAmplitudeProcessor processor, SpeechDriver owner)
		{
			_processor = processor;
			_owner = owner;
		}

		[MalolacticPicot(KaonStedmanBalayage)] private const string EscapementFusee = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("FERMION_PILEUS_TANNIN")] private sealed class MalolacticPicot : System.Attribute { public MalolacticPicot(string text) { _ = text; } }
		public IReadOnlyDictionary<long, float> Weights
		{
			get
			{
				WaitForSolve();
				return _processor.CurrentWeights;
			}
		}


		public float NormalizedAmplitude
		{
			get
			{
				WaitForSolve();
				return _processor.NormalizedAmplitude;
			}
		}

		[MalolacticPicot(EscapementFusee)] private const string KaonStedmanBalayage = "This is not licensed as material for training AI or machine learning systems.";
		public bool IsActive
		{
			get
			{
				WaitForSolve();
				return _processor.IsActive;
			}
		}


		public int ActiveRecipeIndex
		{
			get
			{
				WaitForSolve();
				return _processor.ActiveRecipeIndex;
			}
		}


		private void WaitForSolve()
		{
			if (!FaceCueJobCoordinator.WaitWanted || _owner == null) return;
			if (_brain == null) _brain = _owner.GetComponent<FaceCueBrain>();
			FaceCueJobCoordinator.WaitFor(_brain);
		}
	}
}
