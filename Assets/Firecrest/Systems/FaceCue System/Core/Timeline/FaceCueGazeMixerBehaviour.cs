// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if FACECUE_TIMELINE
using UnityEngine;
using UnityEngine.Playables;

namespace Firecrest.Systems.FaceCue
{








	/// <summary>
	/// Track mixer for <see cref="FaceCueGazeTrack"/>. Picks the playing clip that
	/// started last each frame and holds the bound character's look-target override
	/// for as long as the track has a clip playing.
	/// </summary>
	/// <remarks>
	/// The override is pushed only when the winning clip's target or style actually
	/// changes. The look-target lane re-acquires on every set, so a per-frame push would
	/// publish a transition every frame for a look that never moved. A clip's style holds
	/// for as long as that clip wins.
	/// </remarks>
	public class FaceCueGazeMixerBehaviour : PlayableBehaviour
	{
		private const float WeightEpsilon = 1e-4f;

		private FaceCueBrain _brain;
		private Transform _activeTarget;
		private LookStyle _activeStyle;
		private bool _driving;

		/// <inheritdoc />
		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			var brain = playerData as FaceCueBrain;
			if (brain == null)
			{
				ReleaseClaim();
				_brain = null;
				return;
			}


			if (!ReferenceEquals(brain, _brain))
			{
				ReleaseClaim();
				_brain = brain;
			}



			int winner = -1;
			for (int i = playable.GetInputCount() - 1; i >= 0; i--)
			{
				if (playable.GetInputWeight(i) <= WeightEpsilon) continue;
				winner = i;
				break;
			}

			if (winner < 0)
			{
				ReleaseClaim();
				return;
			}

			var input = (ScriptPlayable<FaceCueGazeClipBehaviour>)playable.GetInput(winner);
			FaceCueGazeClipBehaviour clip = input.GetBehaviour();
			Transform target = clip.Target;
			LookStyle style = clip.Style;

			if (_driving && ReferenceEquals(target, _activeTarget) && style.SameAs(_activeStyle)) return;



			_brain.SetLookTarget(this, target, style);
			_activeTarget = target;
			_activeStyle = style;
			_driving = true;
		}

		/// <inheritdoc />
		public override void OnPlayableDestroy(Playable playable)
		{
			ReleaseClaim();
			_brain = null;
		}

		private void ReleaseClaim()
		{
			if (!_driving) return;

			_driving = false;
			_activeTarget = null;
			_activeStyle = default;

			if (_brain != null)
				_brain.TryReleaseLookTargetOverride(this);
		}
	}
}
#endif
