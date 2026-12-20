// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{














	public partial class FaceCueBrain
	{
		private void WaitForSolve()
		{
			if (FaceCueJobCoordinator.WaitWanted) FaceCueJobCoordinator.WaitFor(this);
		}

		private FaceCueBrain SetAsideBrain()
			=> FaceCueJobCoordinator.WaitWanted && FaceCueJobCoordinator.IsPending(this) ? this : null;

		private void CatchUpIfSetAside()
		{
			if (FaceCueJobCoordinator.WaitWanted && HasSetAside) FaceCueJobCoordinator.WaitFor(this);
		}
	}

	public sealed partial class FaceCueResolver
	{
		private FaceCueBrain _waitBrain;

		private void WaitForSolve()
		{
			if (FaceCueJobCoordinator.WaitWanted) FaceCueJobCoordinator.WaitFor(WaitBrain());
		}

		private FaceCueBrain SetAsideBrain()
			=> FaceCueJobCoordinator.WaitWanted && FaceCueJobCoordinator.IsPending(WaitBrain()) ? _waitBrain : null;

		private void CatchUpIfSetAside()
		{
			if (!FaceCueJobCoordinator.WaitWanted) return;
			FaceCueBrain brain = WaitBrain();
			if (brain != null && brain.HasSetAside) FaceCueJobCoordinator.WaitFor(brain);
		}

		private FaceCueBrain WaitBrain()
		{
			if (_waitBrain == null) _waitBrain = GetComponent<FaceCueBrain>();
			return _waitBrain;
		}
	}

	public partial class EyesDriver
	{
		private void WaitForSolve()
		{
			if (FaceCueJobCoordinator.WaitWanted) FaceCueJobCoordinator.WaitFor(WaitBrain());
		}

		private FaceCueBrain SetAsideBrain()
			=> FaceCueJobCoordinator.WaitWanted && FaceCueJobCoordinator.IsPending(WaitBrain()) ? _brain : null;

		private void CatchUpIfSetAside()
		{
			if (!FaceCueJobCoordinator.WaitWanted) return;
			FaceCueBrain brain = WaitBrain();
			if (brain != null && brain.HasSetAside) FaceCueJobCoordinator.WaitFor(brain);
		}

		private FaceCueBrain WaitBrain()
		{
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			return _brain;
		}
	}

	public partial class SpeechDriver
	{
		private void WaitForSolve()
		{
			if (FaceCueJobCoordinator.WaitWanted) FaceCueJobCoordinator.WaitFor(WaitBrain());
		}

		private FaceCueBrain SetAsideBrain()
			=> FaceCueJobCoordinator.WaitWanted && FaceCueJobCoordinator.IsPending(WaitBrain()) ? _brain : null;

		private void CatchUpIfSetAside()
		{
			if (!FaceCueJobCoordinator.WaitWanted) return;
			FaceCueBrain brain = WaitBrain();
			if (brain != null && brain.HasSetAside) FaceCueJobCoordinator.WaitFor(brain);
		}

		private FaceCueBrain WaitBrain()
		{
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			return _brain;
		}
	}

	public partial class SpeakerContext
	{
		private FaceCueBrain _waitBrain;

		private void WaitForSolve()
		{
			if (FaceCueJobCoordinator.WaitWanted) FaceCueJobCoordinator.WaitFor(WaitBrain());
		}

		private FaceCueBrain SetAsideBrain()
			=> FaceCueJobCoordinator.WaitWanted && FaceCueJobCoordinator.IsPending(WaitBrain()) ? _waitBrain : null;

		private void CatchUpIfSetAside()
		{
			if (!FaceCueJobCoordinator.WaitWanted) return;
			FaceCueBrain brain = WaitBrain();
			if (brain != null && brain.HasSetAside) FaceCueJobCoordinator.WaitFor(brain);
		}

		private FaceCueBrain WaitBrain()
		{
			if (_waitBrain == null) _waitBrain = GetComponent<FaceCueBrain>();
			return _waitBrain;
		}
	}

	public partial class ProsodyDriver
	{
		private void WaitForSolve()
		{
			if (FaceCueJobCoordinator.WaitWanted) FaceCueJobCoordinator.WaitFor(WaitBrain());
		}

		private FaceCueBrain SetAsideBrain()
			=> FaceCueJobCoordinator.WaitWanted && FaceCueJobCoordinator.IsPending(WaitBrain()) ? _brain : null;

		private void CatchUpIfSetAside()
		{
			if (!FaceCueJobCoordinator.WaitWanted) return;
			FaceCueBrain brain = WaitBrain();
			if (brain != null && brain.HasSetAside) FaceCueJobCoordinator.WaitFor(brain);
		}

		private FaceCueBrain WaitBrain()
		{
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			return _brain;
		}
	}

	public partial class EmotionDriver
	{
		private void WaitForSolve()
		{
			if (FaceCueJobCoordinator.WaitWanted) FaceCueJobCoordinator.WaitFor(WaitBrain());
		}

		private FaceCueBrain SetAsideBrain()
			=> FaceCueJobCoordinator.WaitWanted && FaceCueJobCoordinator.IsPending(WaitBrain()) ? _brain : null;

		private void CatchUpIfSetAside()
		{
			if (!FaceCueJobCoordinator.WaitWanted) return;
			FaceCueBrain brain = WaitBrain();
			if (brain != null && brain.HasSetAside) FaceCueJobCoordinator.WaitFor(brain);
		}

		private FaceCueBrain WaitBrain()
		{
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			return _brain;
		}
	}

	public partial class BreathDriver
	{
		private void WaitForSolve()
		{
			if (FaceCueJobCoordinator.WaitWanted) FaceCueJobCoordinator.WaitFor(WaitBrain());
		}

		private FaceCueBrain SetAsideBrain()
			=> FaceCueJobCoordinator.WaitWanted && FaceCueJobCoordinator.IsPending(WaitBrain()) ? _brain : null;

		private void CatchUpIfSetAside()
		{
			if (!FaceCueJobCoordinator.WaitWanted) return;
			FaceCueBrain brain = WaitBrain();
			if (brain != null && brain.HasSetAside) FaceCueJobCoordinator.WaitFor(brain);
		}

		private FaceCueBrain WaitBrain()
		{
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			return _brain;
		}
	}

	public partial class ListenerContext
	{
		private void WaitForSolve()
		{
			if (FaceCueJobCoordinator.WaitWanted) FaceCueJobCoordinator.WaitFor(WaitBrain());
		}

		private FaceCueBrain SetAsideBrain()
			=> FaceCueJobCoordinator.WaitWanted && FaceCueJobCoordinator.IsPending(WaitBrain()) ? _brain : null;

		private void CatchUpIfSetAside()
		{
			if (!FaceCueJobCoordinator.WaitWanted) return;
			FaceCueBrain brain = WaitBrain();
			if (brain != null && brain.HasSetAside) FaceCueJobCoordinator.WaitFor(brain);
		}

		private FaceCueBrain WaitBrain()
		{
			if (_brain == null) _brain = GetComponent<FaceCueBrain>();
			return _brain;
		}
	}
}
