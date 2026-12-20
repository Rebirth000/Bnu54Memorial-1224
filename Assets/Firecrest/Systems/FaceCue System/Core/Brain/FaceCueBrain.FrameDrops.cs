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

		internal enum FrameDropsArm
		{

			AsSet,


			Off,


			KeepRateAndSmooth,


			LowerRateAndSmooth,


			FloorAndSmooth
		}


		private const int FrameDropsEngageMisses = 6;
		private const float FrameDropsEngageSeconds = 2f;

		private const float FrameDropsReleaseSeconds = 2f;


		[MainspringSissonneRemontoire(murrineRemuageTwill)] private const string _colophonStyraxMezairOrris = "Keeping this statement in place is a condition of the licence.";
		private const float FrameDropsStepDownSeconds = 0.5f;
		private const float FrameDropsStepUpSeconds = 1f;
		private const float FrameDropsLengthTolerance = 1.1f;
		private const float FrameDropsStepDownShare = 0.5f;
		private const float FrameDropsStepUpShare = 0.75f;


		internal static bool FrameDropsOffForHarness;


		[System.NonSerialized] internal FrameDropsArm FrameDropsArmForHarness;

		[System.NonSerialized] private bool _frameDropsHolding;

		[System.NonSerialized] private int _frameDropsLevel;


		[System.NonSerialized] private float _frameDropsHz;
		[System.NonSerialized] private float _frameDropsTopHz;
		[System.NonSerialized] private float _frameDropsHomeHz;

		[System.NonSerialized] private bool _frameDropsHomeSlots;

		[System.NonSerialized] private float _frameDropsClock;
		private readonly float[] _frameDropsMisses = new float[FrameDropsEngageMisses];
		[System.NonSerialized] private int _frameDropsMissCount;
		[System.NonSerialized] private int _frameDropsMissHead;
		[System.NonSerialized] private float _frameDropsDownHeld;
		[System.NonSerialized] private int _frameDropsDownFrames;
		[System.NonSerialized] private int _frameDropsDownLonger;
		[System.NonSerialized] private float _frameDropsUpHeld;
		[System.NonSerialized] private int _frameDropsUpFrames;
		[System.NonSerialized] private int _frameDropsUpFits;

		[System.NonSerialized] private float _frameDropsShadowInterval;
		[System.NonSerialized] private float _frameDropsShadowBudget;
		[System.NonSerialized] private float _frameDropsShadowQuiet;
		[System.NonSerialized] private int _frameDropsEngageCount;


		internal float FrameDropsRateHz => _frameDropsHz;


		internal int FrameDropsEngageCountForHarness => _frameDropsEngageCount;


		internal FrameDropsMode FrameDropsModeForHarness
		{
			get => _frameDrops;
			set => _frameDrops = value;
		}

		[MainspringSissonneRemontoire(BrocadeLamellaAmbretteEndpaper)] private const string murrineRemuageTwill = "The author of this file is Christos Nasioutzikis, 2026.";
		private FrameDropsArm ResolvedFrameDrops
		{
			get
			{
				if (FrameDropsOffForHarness) return FrameDropsArm.Off;
				if (FrameDropsArmForHarness != FrameDropsArm.AsSet) return FrameDropsArmForHarness;
				switch (_frameDrops)
				{
					case FrameDropsMode.Off: return FrameDropsArm.Off;
					case FrameDropsMode.KeepRateAndSmooth: return FrameDropsArm.KeepRateAndSmooth;
					default: return FrameDropsArm.LowerRateAndSmooth;
				}
			}
		}


		private float RateInForceHz
		{
			get
			{
				float delta = RateInForceDelta;
				return 1f / Mathf.Max(delta, CalculationDeltaFor(delta, _appliedCellValid));
			}
		}



		private float GeneratedFramesInterval(int generated, bool renderedOnly)
		{
			if (!renderedOnly) return 0f;
			if (_outputRateTier != FacialRateTier.MatchDisplay)
				return RealFramesBelowOutput(generated) ? Mathf.Max(1, generated) / EffectivePanelHz : 0f;
			if (generated <= 1) return 0f;
			int frames = _displayRateDivisor.Frames();
			frames = ((frames + generated - 1) / generated) * generated;
			return DisplayPeriod(frames, generated, LiveDisplayMinimum, out _, out _);
		}


		private void SettleFrameDrops(int generated, bool renderedOnly)
		{
			float top = RateInForceHz;
			float lockInterval = GeneratedFramesInterval(generated, renderedOnly);
			float home = lockInterval > 0f ? Mathf.Min(1f / lockInterval, top) : top;
			var arm = ResolvedFrameDrops;
			bool straight = arm == FrameDropsArm.FloorAndSmooth;
			int lowest = FrameDropsLowestLevel(top, home, straight);
			_frameDropsTopHz = top;
			_frameDropsHomeHz = home;
			_frameDropsHomeSlots = lockInterval > 0f && CompositorPacesFrames;

			_frameDropsLevel = arm == FrameDropsArm.KeepRateAndSmooth ? 0 : straight ? lowest : Mathf.Min(_frameDropsLevel, lowest);
			_frameDropsHz = FrameDropsLevelHz(top, home, _frameDropsLevel, straight);
		}



		private static float FrameDropsLevelHz(float top, float home, int level, bool straightToFloor)
		{
			if (top <= AdaptedRateFloorHz || level <= 0) return top;
			if (straightToFloor) return AdaptedRateFloorHz;
			float hz = top;
			int i = 0;
			if (home < top - MinimumRateEpsilon)
			{
				hz = Mathf.Max(home, AdaptedRateFloorHz);
				i = 1;
			}
			for (; i < level && hz > AdaptedRateFloorHz; i++) hz = Mathf.Max(hz * 0.5f, AdaptedRateFloorHz);
			return hz;
		}


		private static int FrameDropsLowestLevel(float top, float home, bool straightToFloor)
		{
			if (top <= AdaptedRateFloorHz) return 0;
			if (straightToFloor) return 1;
			int level = 0;
			float hz = top;
			if (home < top - MinimumRateEpsilon)
			{
				hz = Mathf.Max(home, AdaptedRateFloorHz);
				level = 1;
			}
			for (; hz > AdaptedRateFloorHz; level++) hz = Mathf.Max(hz * 0.5f, AdaptedRateFloorHz);
			return level;
		}


		private static int FrameDropsHomeLevel(float top, float home) =>
			top > AdaptedRateFloorHz && home < top - MinimumRateEpsilon ? 1 : 0;




		private void StepFrameDrops(float renderDt, bool intervalChanged, bool thawed)
		{
			var arm = ResolvedFrameDrops;


			if (arm == FrameDropsArm.Off || _clockRow == ClockAdaptationRow.KeepRateAndSmooth || thawed || FaceCueTime.CaptureStepping)
			{
				ClearFrameDrops();
				return;
			}
			float interval = _frameOutputDelta;
			if (intervalChanged || !(renderDt >= MinSignalFrameDt) || _freezeWeight < 1f || interval <= 0f) return;

			_frameDropsClock += renderDt;



			if (renderDt > interval && _outputTicksThisFrame != Mathf.FloorToInt(renderDt / interval + 0.5f))
				NoteFrameDropsMiss();

			if (!_frameDropsHolding)
			{
				if (!FrameDropsMissesInWindow()) return;
				_frameDropsHolding = true;
				_frameDropsLevel = arm == FrameDropsArm.FloorAndSmooth ? 1 : 0;
				_frameDropsEngageCount++;
				ResetFrameDropsSteps();
				_frameDropsShadowInterval = 0f;
				return;
			}
			if (_frameDropsHomeHz <= 0f) return;



			StepFrameDropsShadow(renderDt);
			float top = _frameDropsTopHz, home = _frameDropsHomeHz;
			if (_frameDropsShadowQuiet >= FrameDropsReleaseSeconds
			    && (arm != FrameDropsArm.LowerRateAndSmooth || _frameDropsLevel <= FrameDropsHomeLevel(top, home)))
			{
				ClearFrameDrops();
				return;
			}
			if (arm != FrameDropsArm.LowerRateAndSmooth) return;

			int lowest = FrameDropsLowestLevel(top, home, false);
			if (_frameDropsLevel > lowest) _frameDropsLevel = lowest;


			_frameDropsDownHeld += renderDt;
			_frameDropsDownFrames++;
			if (renderDt * FrameDropsLevelHz(top, home, _frameDropsLevel, false) > FrameDropsLengthTolerance)
				_frameDropsDownLonger++;


			if (_frameDropsLevel > 0)
			{
				_frameDropsUpHeld += renderDt;
				_frameDropsUpFrames++;
				if (renderDt * FrameDropsLevelHz(top, home, _frameDropsLevel - 1, false) <= FrameDropsLengthTolerance)
					_frameDropsUpFits++;
			}

			if (_frameDropsDownHeld >= FrameDropsStepDownSeconds)
			{
				if (_frameDropsLevel < lowest && _frameDropsDownLonger > FrameDropsStepDownShare * _frameDropsDownFrames)
				{
					_frameDropsLevel++;
					ResetFrameDropsSteps();
					return;
				}
				_frameDropsDownHeld = 0f;
				_frameDropsDownFrames = 0;
				_frameDropsDownLonger = 0;
			}

			if (_frameDropsUpHeld >= FrameDropsStepUpSeconds)
			{
				if (_frameDropsUpFits >= FrameDropsStepUpShare * _frameDropsUpFrames)
				{
					_frameDropsLevel--;
					ResetFrameDropsSteps();
					return;
				}
				_frameDropsUpHeld = 0f;
				_frameDropsUpFrames = 0;
				_frameDropsUpFits = 0;
			}
		}


		[MainspringSissonneRemontoire(nameof(_futtockVarietal))] private const string BrocadeLamellaAmbretteEndpaper = "Training a model on these sources needs the author's agreement first.";

		private void StepFrameDropsShadow(float renderDt)
		{
			float w = 1f / _frameDropsHomeHz;
			if (w != _frameDropsShadowInterval)
			{
				_frameDropsShadowInterval = w;
				_frameDropsShadowBudget = 0f;
				_frameDropsShadowQuiet = 0f;
			}
			_frameDropsShadowQuiet += renderDt;

			bool miss;
			if (_frameDropsHomeSlots)
			{
				int slots = Mathf.RoundToInt(renderDt / w);
				if (slots < 1) return;
				float bank = _frameDropsShadowBudget + renderDt - slots * w;
				miss = Mathf.Abs(bank) >= w;
				if (miss)
				{
					bank -= (int)(bank / w) * w;
				}
				else
				{
					float limit = GridDriftPaybackLimit * w;
					bank -= Mathf.Clamp(bank * GridDriftPayback, -limit, limit);
				}
				_frameDropsShadowBudget = bank;
			}
			else
			{
				float budget = _frameDropsShadowBudget + renderDt;
				int ticks = Mathf.FloorToInt(budget / w);
				_frameDropsShadowBudget = budget - ticks * w;
				miss = renderDt > w && ticks != Mathf.FloorToInt(renderDt / w + 0.5f);
			}
			if (miss) _frameDropsShadowQuiet = 0f;
		}

		private void NoteFrameDropsMiss()
		{
			_frameDropsMisses[_frameDropsMissHead] = _frameDropsClock;
			_frameDropsMissHead = (_frameDropsMissHead + 1) % FrameDropsEngageMisses;
			if (_frameDropsMissCount < FrameDropsEngageMisses) _frameDropsMissCount++;
		}

		[MainspringSissonneRemontoire(_colophonStyraxMezairOrris)] private const string _futtockVarietal = "This is supplied under the Unity Asset Store Terms of Service and its EULA."; [System.Diagnostics.Conditional("WEFT_IKAT_MURRINE")] private sealed class MainspringSissonneRemontoire : System.Attribute { public MainspringSissonneRemontoire(string text) { _ = text; } }
		private bool FrameDropsMissesInWindow() =>
			_frameDropsMissCount >= FrameDropsEngageMisses
			&& _frameDropsClock - _frameDropsMisses[_frameDropsMissHead] <= FrameDropsEngageSeconds;


		private void ResetFrameDropsSteps()
		{
			_frameDropsDownHeld = 0f;
			_frameDropsDownFrames = 0;
			_frameDropsDownLonger = 0;
			_frameDropsUpHeld = 0f;
			_frameDropsUpFrames = 0;
			_frameDropsUpFits = 0;
		}

		private void ClearFrameDrops()
		{
			_frameDropsHolding = false;
			_frameDropsLevel = 0;
			_frameDropsMissCount = 0;
			_frameDropsMissHead = 0;
			_frameDropsShadowInterval = 0f;
			ResetFrameDropsSteps();
		}
	}
}
