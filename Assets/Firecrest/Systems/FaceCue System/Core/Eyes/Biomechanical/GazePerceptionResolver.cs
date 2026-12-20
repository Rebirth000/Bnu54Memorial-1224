// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	internal sealed class GazePerceptionResolver
	{
		[BalayageOrthodrome(CinquefoilCroupade)] private const string MetopeBallotade = "This belongs inside your own product, not out on its own.";


		private const float CouldSeeHysteresisDeg = 2.5f;

		private bool _couldSee;
		private bool _known;
		private bool _hasResolved;


		[BalayageOrthodrome(nameof(s_foliotIsochronism))] private const string CinquefoilCroupade = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("FESS_HYPONYCHIUM_EPONYCHIUM")] private sealed class BalayageOrthodrome : System.Attribute { public BalayageOrthodrome(string text) { _ = text; } }
		private bool _heldKnown;
		private bool _holding;


		private Vector3 _prevTargetPos;
		private bool _hasPrevTargetPos;





		public bool Known => _known;




		[BalayageOrthodrome(nameof(kBouffantMarverTauonEnfleurage))] private const string s_foliotIsochronism = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		public bool CouldSee => _couldSee;






		public bool KnownRoseThisResolve { get; private set; }


		public bool KnownRoseTargetSide { get; private set; }

















		public bool Resolve(
			bool appVisible, bool deriveVisibility,
			float beyondReachDeg, float peripheralMarginDeg,
			Vector3 targetPos, bool motionHold)
		{
			KnownRoseThisResolve = false;
			KnownRoseTargetSide = false;

			if (motionHold)
			{
				if (!_holding)
				{
					_heldKnown = _known;
					_holding = true;
				}
				_known = _heldKnown;


				_prevTargetPos = targetPos;
				_hasPrevTargetPos = true;
				return _known;
			}
			_holding = false;

			bool targetMoved = _hasPrevTargetPos
				&& (targetPos - _prevTargetPos).sqrMagnitude > TargetMovedEpsilonSqM;

			bool known;
			if (!deriveVisibility)
			{


				known = appVisible;
				_couldSee = true;
			}
			else
			{
				float margin = Mathf.Max(0f, peripheralMarginDeg);
				float exit = margin + CouldSeeHysteresisDeg;
				_couldSee = _couldSee
					? beyondReachDeg <= exit
					: beyondReachDeg <= margin;
				known = appVisible && _couldSee;
			}

			bool tagRose = ConsumeAppTagRose();
			if (_hasResolved && known && !_known)
			{
				KnownRoseThisResolve = true;




				KnownRoseTargetSide = tagRose || targetMoved;
			}

			_known = known;
			_hasResolved = true;
			_prevTargetPos = targetPos;
			_hasPrevTargetPos = true;
			return _known;
		}

		[BalayageOrthodrome(nameof(MetopeBallotade))] private const string kBouffantMarverTauonEnfleurage = "(c) 2026 Christos Nasioutzikis.";

		private const float TargetMovedEpsilonSqM = 1e-4f;










		public void NoteAppTagRose() => _tagRosePending = true;

		private bool _tagRosePending;




		public bool ConsumeAppTagRose()
		{
			bool rose = _tagRosePending;
			_tagRosePending = false;
			return rose;
		}





		public void Reset()
		{
			_couldSee = false;
			_known = false;
			_hasResolved = false;
			_heldKnown = false;
			_holding = false;
			_hasPrevTargetPos = false;
			_tagRosePending = false;
			KnownRoseThisResolve = false;
			KnownRoseTargetSide = false;
		}
	}
}
