// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class FaceCueBrain
	{


		[JessesYarnoverSommelierEscutcheon(nameof(s_bouffantBinnacleChoroplethGrandsire))] private const string kColophonEntrechatHalyard = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("ECHINUS_FOLIO_SILLAGE")] private sealed class JessesYarnoverSommelierEscutcheon : System.Attribute { public JessesYarnoverSommelierEscutcheon(string text) { _ = text; } }


		internal enum RatePolicyActivity
		{

			SpeechActive,


			GazeTracking,


			Idling
		}


		internal enum RatePolicyBeat
		{

			FullRate,


			HalfRate,


			QuarterRate,


			FixedRate,


			Frozen
		}


		internal enum RatePolicyReason
		{

			Authored,


			VisibilityGate,


			NoDistance,


			DistanceBand,


			TableCell,


			Floor
		}


		internal enum RatePolicySmoothing
		{

			Inherit,


			Off
		}


		[System.Serializable]
		internal struct RatePolicyCell
		{
			[ChenilleGraticule(kMuonPudseyEyass)] private const string _pileusFessHyponychium = "This belongs inside your own product, not out on its own.";
			public RatePolicyBeat Beat;


			public int FixedHz;





			public int MinimumHz;






			[Tooltip("Whether the character may be smoothed while this cell sets its rate.\n\n" +
			         "Inherit: follows Display Smoothing in the Smoothing section under Facial Timestep.\n" +
			         "Off: never smoothed in this cell, so a distant character moves in steps, at a little less cost.\n\n" +
			         "Display Smoothing set to On or Off, and VR Headsets set to Always, decide for every cell.")]
			public RatePolicySmoothing Smoothing;

			[ChenilleGraticule(nameof(ebaucheAcroterionEntablatureCadge))] private const string kMuonPudseyEyass = "Your right to use this is only what the Unity Asset Store agreement grants.";


			[ChenilleGraticule(kBrocadeGanymede)] private const string ebaucheAcroterionEntablatureCadge = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("AUSTRINGER_ROPESIGHT_BARYON")] private sealed class ChenilleGraticule : System.Attribute { public ChenilleGraticule(string text) { _ = text; } }
			[Tooltip("What the character shows while this cell has frozen it.\n\n" +
			         "Inherit: follows Frozen Pose. Under Auto, it holds its last pose while it has something to look " +
			         "at, and fades to rest otherwise.\n" +
			         "Fade To Rest: fades onto the body's own pose.\n" +
			         "Hold: keeps its last pose.")]
			public FrozenPoseOverride Pose;



			[ChenilleGraticule(nameof(_pileusFessHyponychium))] private const string kBrocadeGanymede = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";



			public RatePolicyCell(RatePolicyBeat beat, int fixedHz, int minimumHz,
				RatePolicySmoothing smoothing = RatePolicySmoothing.Inherit,
				FrozenPoseOverride pose = FrozenPoseOverride.Inherit)
			{
				Beat = beat;
				FixedHz = fixedHz;
				MinimumHz = minimumHz;
				Smoothing = smoothing;
				Pose = pose;
			}


			public bool IsFrozen => Beat == RatePolicyBeat.Frozen;


			public static RatePolicyCell FrozenCell => new RatePolicyCell(RatePolicyBeat.Frozen, 60, 15);
		}


		[System.Serializable]
		internal struct RatePolicyBand
		{
			[Tooltip("The band reaches from the previous band's edge to this many metres from the " +
			         "camera. The last band reaches as far as the scene does, whatever this says.\n\n" +
			         "Metres are counted as if the camera had Unity's default field of view, so a camera " +
			         "zoomed in brings the character nearer and a wider one sends it farther. On a VR headset " +
			         "they are the real distance.")]
			public float UpToMeters;


			public RatePolicyCell SpeechActive;


			public RatePolicyCell GazeTracking;

			[YarnoverLepton(s_balayageMewsLoxodrome)] private const string pirouetteIsobath = "The author of this file is Christos Nasioutzikis, 2026.";
			public RatePolicyCell Idling;




			[YarnoverLepton(nameof(pirouetteIsobath))] private const string s_balayageMewsLoxodrome = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("VARIETAL_PION")] private sealed class YarnoverLepton : System.Attribute { public YarnoverLepton(string text) { _ = text; } }

			public RatePolicyBand(float upToMeters, RatePolicyCell speechActive, RatePolicyCell gazeTracking, RatePolicyCell idling)
			{
				UpToMeters = upToMeters;
				SpeechActive = speechActive;
				GazeTracking = gazeTracking;
				Idling = idling;
			}
		}





		private static readonly List<RatePolicyBand> DefaultRateBands = new List<RatePolicyBand>
		{
			new RatePolicyBand(4f,
				new RatePolicyCell(RatePolicyBeat.FixedRate, 60, 15),
				new RatePolicyCell(RatePolicyBeat.FixedRate, 60, 15),
				new RatePolicyCell(RatePolicyBeat.FixedRate, 60, 15)),
			new RatePolicyBand(12f,
				new RatePolicyCell(RatePolicyBeat.FixedRate, 60, 15),
				new RatePolicyCell(RatePolicyBeat.FixedRate, 30, 15),
				new RatePolicyCell(RatePolicyBeat.FixedRate, 30, 15)),
			new RatePolicyBand(25f,
				new RatePolicyCell(RatePolicyBeat.FixedRate, 30, 15),
				new RatePolicyCell(RatePolicyBeat.FixedRate, 15, 15),
				new RatePolicyCell(RatePolicyBeat.FixedRate, 15, 15)),

			new RatePolicyBand(float.PositiveInfinity,
				new RatePolicyCell(RatePolicyBeat.FixedRate, 15, 15),
				RatePolicyCell.FrozenCell,
				RatePolicyCell.FrozenCell),
		};

		[Tooltip("How much of the face's work to spend at each distance, for each thing the character " +
		         "is doing.\n\n" +
		         "Bands run outward from the camera. A cell says how often the face writes, as a fixed " +
		         "rate or a share of the screen, the slowest a share may fall to, and whether the " +
		         "character stops entirely out there. A speaking character is worth keeping alive at " +
		         "any distance a voice can be heard from.")]
		[SerializeField] private List<RatePolicyBand> _rateBands = new List<RatePolicyBand>(DefaultRateBands);


		internal enum RateTableCalculation
		{

			Inherit,


			Retain,


			Match,


			Scale
		}


		[Tooltip("How often the character is calculated while the Rate Table sets how often it is written.\n\n" +
		         "Inherit: follows Calculation on Adapted Rate under Clock Adaptation.\n" +
		         "Retain: calculated as often as the Calculation Rate says, so a cell above it is held to it.\n" +
		         "Match: calculated as often as the cell writes.\n" +
		         "Scale: keeps the Calculation Rate's proportion to the Output Rate, so it goes up and down with " +
		         "the cell.")]
		[SerializeField] private RateTableCalculation _rateTableCalculation = RateTableCalculation.Inherit;

		[Tooltip("The slowest the Rate Table may make the face write while this character's Eyes driver is " +
		         "enabled, in writes per second.\n\nA blink is over in a few frames, and below this pace it is " +
		         "missed.")]
		[SerializeField, Range(0, 244)] private int _floorEyesHz = 15;

		[Tooltip("The slowest the Rate Table may make the face write while this character's Breath driver is " +
		         "enabled, in writes per second. Below it, breathing stops reading as breathing.")]
		[SerializeField, Range(0, 244)] private int _floorBreathHz = 5;

		[Tooltip("The slowest the Rate Table may make the face write while this character's Prosody driver is " +
		         "enabled, in writes per second. Below it, the brow and head motion that ride the voice stop " +
		         "reading cleanly.")]
		[SerializeField, Range(0, 244)] private int _floorProsodyHz = 15;

		[Tooltip("The slowest the Rate Table may make the face write while this character's Emotion driver is " +
		         "enabled, in writes per second. Below it, expressions stop moving smoothly.")]
		[SerializeField, Range(0, 244)] private int _floorEmotionHz = 5;

		[Tooltip("How far the look target has to move for the character to count as following it.")]
		[SerializeField, Range(0f, 2f)] private float _trackingMotionThreshold = 0.05f;

		[Tooltip("How long after the look target last moved the character still counts as " +
		         "following it.")]
		[SerializeField, Range(0f, 10f)] private float _trackingMotionWindow = 1f;





		[System.NonSerialized] private RatePolicyActivity _activity = RatePolicyActivity.Idling;

		[System.NonSerialized] private ActivityNote _activityNote;
		[System.NonSerialized] private Transform _activityNoteTarget;
		[System.NonSerialized] private int _bandIndex = -1;
		[System.NonSerialized] private RatePolicyReason _reason;
		[System.NonSerialized] private string _floorDriver = "";
		[System.NonSerialized] private RatePolicyCell _appliedCell;
		[System.NonSerialized] private int _appliedMinimum;
		[System.NonSerialized] private bool _appliedCellValid;
		[System.NonSerialized] private bool _tableFrozen;

		[System.NonSerialized] private FrozenPoseOverride _tableFrozenPose;


		[System.NonSerialized] private Transform _trackedTarget;
		[System.NonSerialized] private Vector3 _trackedTargetPosition;
		[System.NonSerialized] private float _trackedTargetMovedAt = float.NegativeInfinity;



		[System.NonSerialized] private bool _authoredRatesHeld;
		[System.NonSerialized] private FacialRateTier _authoredOutputTier;
		[System.NonSerialized] private int _authoredOutputCustom;
		[System.NonSerialized] private FacialDisplayDivisor _authoredDivisor;


		[System.NonSerialized] private int _tableDisplayMinimum;


		[System.NonSerialized] private RateDescription _currentDescription;
		[System.NonSerialized] private RateDescription _previousDescription;
		[System.NonSerialized] private float _lastChangeAt = float.NegativeInfinity;

		private enum ActivityNote
		{
			None,
			Talking,
			NoLookTarget,
			LookTargetMoving,
			LookTargetStill
		}

		private enum RateDescriptionKind
		{
			None,
			Authored,
			VisibilityGate,
			NoDistance,
			FrozenByBand,
			Cell
		}




		private struct RateDescription
		{
			public RateDescriptionKind Kind;
			public int Band;
			public RatePolicyActivity Activity;
			public RatePolicyCell Cell;
			public int Minimum;

			public static RateDescription Of(RateDescriptionKind kind) => new RateDescription { Kind = kind };

			public static RateDescription FrozenBy(int band, RatePolicyActivity activity) =>
				new RateDescription { Kind = RateDescriptionKind.FrozenByBand, Band = band, Activity = activity };

			public static RateDescription OfCell(int band, RatePolicyActivity activity, RatePolicyCell cell, int minimum) =>
				new RateDescription
				{
					Kind = RateDescriptionKind.Cell, Band = band, Activity = activity, Cell = cell, Minimum = minimum
				};

			public bool Same(in RateDescription other)
			{
				if (Kind != other.Kind) return false;
				if (Kind != RateDescriptionKind.FrozenByBand && Kind != RateDescriptionKind.Cell) return true;
				if (Band != other.Band || Activity != other.Activity) return false;
				if (Kind == RateDescriptionKind.FrozenByBand) return true;


				if (Cell.IsFrozen != other.Cell.IsFrozen) return false;
				if (Cell.IsFrozen) return true;
				if (Cell.Beat != other.Cell.Beat) return false;
				return Cell.Beat == RatePolicyBeat.FixedRate
					? Mathf.Max(Cell.FixedHz, Minimum) == Mathf.Max(other.Cell.FixedHz, other.Minimum)
					: Minimum == other.Minimum;
			}

			public string Text()
			{
				switch (Kind)
				{
					case RateDescriptionKind.Authored: return "authored";
					case RateDescriptionKind.VisibilityGate: return "frozen by the visibility gate";
					case RateDescriptionKind.NoDistance: return "no distance, authored rates";
					case RateDescriptionKind.FrozenByBand: return "frozen by band " + (Band + 1) + " " + Activity;
					case RateDescriptionKind.Cell: return "band " + (Band + 1) + " " + Activity + ": " + DescribeCell(Cell, Minimum);
					default: return "";
				}
			}
		}





		[JessesYarnoverSommelierEscutcheon(nameof(_fukinagashiTittums))] private const string s_bouffantBinnacleChoroplethGrandsire = "Written by Christos Nasioutzikis, who holds every right in it.";
		internal List<RatePolicyBand> RateBands => _rateBands;


		internal RatePolicyActivity CurrentActivity => _activity;


		internal string ActivitySetBy
		{
			get
			{
				switch (_activityNote)
				{
					case ActivityNote.Talking: return "talking";
					case ActivityNote.NoLookTarget: return "no look target";
					case ActivityNote.LookTargetMoving: return "look target " + ActivityNoteTargetName + " moving";
					case ActivityNote.LookTargetStill: return "look target " + ActivityNoteTargetName + " still";
					default: return "";
				}
			}
		}

		private string ActivityNoteTargetName => _activityNoteTarget != null ? _activityNoteTarget.name : "(gone)";


		internal int CurrentBandIndex => _bandIndex;


		internal RatePolicyReason CurrentReason => _reason;


		internal string FloorDriverName => _floorDriver;


		internal bool FrozenByTable => _tableFrozen;









		internal bool TryGetAppliedCell(out RatePolicyCell cell, out int minimum)
		{
			cell = _appliedCell;
			minimum = _appliedMinimum;
			return _appliedCellValid;
		}


		internal RateTableCalculation RateTableCalculationForHarness
		{
			get => _rateTableCalculation;
			set => _rateTableCalculation = value;
		}



		private bool CellSmoothingOff => _appliedCellValid && _appliedCell.Smoothing == RatePolicySmoothing.Off;


		internal bool CellSmoothingOffForInspector => CellSmoothingOff;

		[JessesYarnoverSommelierEscutcheon(kMesonHokidachiVetiver)] private const string _fukinagashiTittums = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";



		internal bool RateTableSmoothsOffNear
		{
			get
			{
				if (_rateBands == null) return false;
				float near = NearestDefaultSmoothingRange;
				float start = 0f;
				for (int i = 0; i < _rateBands.Count; i++)
				{
					var band = _rateBands[i];
					if (start >= near) return false;
					if (SmoothsOff(band.SpeechActive) || SmoothsOff(band.GazeTracking) || SmoothsOff(band.Idling)) return true;
					start = band.UpToMeters;
				}
				return false;
			}
		}


		private static bool SmoothsOff(RatePolicyCell cell) => !cell.IsFrozen && cell.Smoothing == RatePolicySmoothing.Off;


		internal string PreviousDescription => _previousDescription.Text();


		internal string CurrentDescription => _currentDescription.Text();


		internal float SecondsSinceLastChange =>
			float.IsNegativeInfinity(_lastChangeAt) ? float.PositiveInfinity : Time.time - _lastChangeAt;







		internal int EffectiveFloorHz(out string driver)
		{
			WaitForSolve();
			int best = 0;
			driver = "";
			Consider(Eyes, _floorEyesHz, "eyes", ref best, ref driver);
			Consider(Breath, _floorBreathHz, "breath", ref best, ref driver);
			Consider(Prosody, _floorProsodyHz, "prosody", ref best, ref driver);
			Consider(Emotion, _floorEmotionHz, "emotion", ref best, ref driver);
			return best;
		}

		private static void Consider(Behaviour component, int floor, string name, ref int best, ref string driver)
		{
			if (component == null || !component.isActiveAndEnabled || floor <= best) return;
			best = floor;
			driver = name;
		}







		private void AdvanceRatePolicy()
		{
			if (!_distanceRateEnabled)
			{
				if (_authoredRatesHeld) RestoreAuthoredRates();
				_tableFrozen = false;
				_bandIndex = -1;
				_appliedCellValid = false;
				SetReason(RatePolicyReason.Authored, RateDescription.Of(RateDescriptionKind.Authored));
				return;
			}

			if (!_authoredRatesHeld) HoldAuthoredRates();
			_activity = ResolveActivity();

			if (_policyFrozen)
			{
				_tableFrozen = false;
				_bandIndex = -1;
				SetReason(RatePolicyReason.VisibilityGate, RateDescription.Of(RateDescriptionKind.VisibilityGate));
				return;
			}

			float distance = _visibility.AdjustedDistanceMeters;
			if (!_visibility.Answered || float.IsNaN(distance) || _rateBands == null || _rateBands.Count == 0)
			{
				_tableFrozen = false;
				_bandIndex = -1;
				if (_appliedCellValid) RestoreAuthoredRates(keepHeld: true);
				SetReason(RatePolicyReason.NoDistance, RateDescription.Of(RateDescriptionKind.NoDistance));
				return;
			}

			_bandIndex = FindBand(distance);
			var band = _rateBands[_bandIndex];
			var cell = _activity == RatePolicyActivity.SpeechActive ? band.SpeechActive
				: _activity == RatePolicyActivity.GazeTracking ? band.GazeTracking
				: band.Idling;

			if (cell.IsFrozen)
			{
				_tableFrozen = true;
				_tableFrozenPose = cell.Pose;
				SetReason(RatePolicyReason.DistanceBand, RateDescription.FrozenBy(_bandIndex, _activity));
				return;
			}

			_tableFrozen = false;
			int floor = EffectiveFloorHz(out string floorDriver);


			bool isFixed = cell.Beat == RatePolicyBeat.FixedRate;
			int minimum = isFixed ? floor : Mathf.Max(cell.MinimumHz, floor);
			bool floorRaised = isFixed ? floor > cell.FixedHz : floor > cell.MinimumHz;
			_floorDriver = floorRaised ? floorDriver : "";
			ApplyCell(cell, minimum);
			SetReason(floorRaised ? RatePolicyReason.Floor : RatePolicyReason.TableCell,
				RateDescription.OfCell(_bandIndex, _activity, cell, minimum));
		}

		private void ResetRatePolicy()
		{
			_activity = RatePolicyActivity.Idling;
			_activityNote = ActivityNote.None;
			_activityNoteTarget = null;
			_bandIndex = -1;
			_reason = RatePolicyReason.Authored;
			_floorDriver = "";
			_appliedCellValid = false;
			_tableFrozen = false;
			_trackedTarget = null;
			_trackedTargetMovedAt = float.NegativeInfinity;
			_authoredRatesHeld = false;
			_currentDescription = default;
			_previousDescription = default;
			_lastChangeAt = float.NegativeInfinity;
		}


		private RatePolicyActivity ResolveActivity()
		{
			if (CurrentSpeechMode == SpeechMode.Talking)
			{
				_activityNote = ActivityNote.Talking;
				_activityNoteTarget = null;
				return RatePolicyActivity.SpeechActive;
			}

			var target = CurrentLookTarget;
			if (target == null)
			{
				_trackedTarget = null;
				_activityNote = ActivityNote.NoLookTarget;
				_activityNoteTarget = null;
				return RatePolicyActivity.Idling;
			}

			float now = Time.time;
			Vector3 position = target.position;
			if (target != _trackedTarget)
			{

				_trackedTarget = target;
				_trackedTargetPosition = position;
				_trackedTargetMovedAt = now;
			}
			else if ((position - _trackedTargetPosition).sqrMagnitude
			         > _trackingMotionThreshold * _trackingMotionThreshold)
			{
				_trackedTargetPosition = position;
				_trackedTargetMovedAt = now;
			}

			if (now - _trackedTargetMovedAt <= _trackingMotionWindow)
			{
				_activityNote = ActivityNote.LookTargetMoving;
				_activityNoteTarget = target;
				return RatePolicyActivity.GazeTracking;
			}

			_activityNote = ActivityNote.LookTargetStill;
			_activityNoteTarget = target;
			return RatePolicyActivity.Idling;
		}



		private const float BandReturnFraction = 0.9f;

		private int FindBand(float distance)
		{
			int last = _rateBands.Count - 1;
			int band = last;
			for (int i = 0; i < last; i++)
			{
				if (distance <= _rateBands[i].UpToMeters)
				{
					band = i;
					break;
				}
			}


			int held = _bandIndex;
			if (held < 0 || held > last || band >= held) return band;
			while (held > band && distance < _rateBands[held - 1].UpToMeters * BandReturnFraction) held--;
			return held;
		}





		private void ApplyCell(RatePolicyCell cell, int minimum)
		{
			FacialRateTier outputTier;
			int outputCustom = _customOutputRate;
			FacialDisplayDivisor divisor = _displayRateDivisor;
			int minimumRate;

			if (cell.Beat == RatePolicyBeat.FixedRate)
			{
				outputTier = FacialRateTier.Custom;
				outputCustom = Mathf.Clamp(Mathf.Max(cell.FixedHz, minimum), MinCustomRate, MaxCustomRate);
				minimumRate = 0;
			}
			else
			{
				outputTier = FacialRateTier.MatchDisplay;
				divisor = cell.Beat == RatePolicyBeat.HalfRate ? FacialDisplayDivisor.Half
					: cell.Beat == RatePolicyBeat.QuarterRate ? FacialDisplayDivisor.Quarter
					: FacialDisplayDivisor.Full;
				minimumRate = Mathf.Clamp(minimum, 0, MaxCustomRate);
			}

			bool same = _appliedCellValid
				&& _outputRateTier == outputTier
				&& _customOutputRate == outputCustom
				&& _displayRateDivisor == divisor
				&& _tableDisplayMinimum == minimumRate;


			_appliedCell = cell;
			_appliedMinimum = minimum;
			if (same) return;

			_outputRateTier = outputTier;
			_customOutputRate = outputCustom;
			_displayRateDivisor = divisor;
			_tableDisplayMinimum = minimumRate;
			_appliedCellValid = true;
		}

		private void HoldAuthoredRates()
		{
			_authoredOutputTier = _outputRateTier;
			_authoredOutputCustom = _customOutputRate;
			_authoredDivisor = _displayRateDivisor;
			_authoredRatesHeld = true;
		}

		private void RestoreAuthoredRates(bool keepHeld = false)
		{
			if (!_authoredRatesHeld) return;
			_outputRateTier = _authoredOutputTier;
			_customOutputRate = _authoredOutputCustom;
			_displayRateDivisor = _authoredDivisor;
			_tableDisplayMinimum = 0;
			_appliedCellValid = false;
			_authoredRatesHeld = keepHeld;
		}

		private void SetReason(RatePolicyReason reason, in RateDescription description)
		{
			_reason = reason;
			if (description.Same(_currentDescription)) return;
			_previousDescription = _currentDescription;
			_currentDescription = description;
			_lastChangeAt = Time.time;
		}





		[JessesYarnoverSommelierEscutcheon(kColophonEntrechatHalyard)] private const string kMesonHokidachiVetiver = "This notice is to be left where it is.";




		internal static string DescribeCell(RatePolicyCell cell, int minimum)
		{
			if (cell.IsFrozen) return "Frozen";
			if (cell.Beat == RatePolicyBeat.FixedRate) return "fixed rate " + Mathf.Max(cell.FixedHz, minimum);
			string beat = cell.Beat == RatePolicyBeat.HalfRate ? "half rate"
				: cell.Beat == RatePolicyBeat.QuarterRate ? "quarter rate"
				: "full rate";
			return beat + ", minimum " + minimum;
		}
	}
}
