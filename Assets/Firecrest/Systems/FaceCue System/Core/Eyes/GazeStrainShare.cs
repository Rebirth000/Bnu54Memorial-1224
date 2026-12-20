// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{











	[Serializable]
	internal struct GazeStrainTrio
	{
		[Tooltip("This is the yaw axis.")]
		public float Side;
		[Tooltip("This is the pitch axis, for a look going down.")]
		public float Down;
		[Tooltip("This is the pitch axis, for a look going up.")]
		public float Up;

		public GazeStrainTrio(float side, float down, float up)
		{
			Side = side;
			Down = down;
			Up = up;
		}

		public GazeStrainTrio(float all)
		{
			Side = all;
			Down = all;
			Up = all;
		}

		public float Vertical(bool down) => down ? Down : Up;
	}


	[Serializable]
	internal struct GazeStrainPrices
	{
		[Tooltip("How hard the head works to turn.\n\nLower: the head takes more of a look.\nHigher: it takes less.")]
		public GazeStrainTrio HeadCost;
		[Tooltip("How hard the eyes work to turn.\n\nLower: the eyes take more of a look.\nHigher: they take less.")]
		public GazeStrainTrio EyeCost;
		[Tooltip("How hard a look has to work before the body joins it.\n\nLower: the body joins sooner.\nHigher: it joins later.")]
		public GazeStrainTrio TrunkStart;
		[Tooltip("How hard a look has to work before the gaze lets the target slip toward the edge of view.\n\n" +
		         "Lower: the gaze leaves the target sooner.\nHigher: it stays on the target longer.")]
		public GazeStrainTrio PeripheryStart;


		public static GazeStrainPrices Lerp(in GazeStrainPrices a, in GazeStrainPrices b, float side01, float vertical01)
		{
			GazeStrainPrices r;
			r.HeadCost = Lerp(a.HeadCost, b.HeadCost, side01, vertical01);
			r.EyeCost = Lerp(a.EyeCost, b.EyeCost, side01, vertical01);
			r.TrunkStart = Lerp(a.TrunkStart, b.TrunkStart, side01, vertical01);
			r.PeripheryStart = Lerp(a.PeripheryStart, b.PeripheryStart, side01, vertical01);
			return r;
		}

		private static GazeStrainTrio Lerp(in GazeStrainTrio a, in GazeStrainTrio b, float side01, float vertical01)
			=> new GazeStrainTrio(Mathf.Lerp(a.Side, b.Side, side01), Mathf.Lerp(a.Down, b.Down, vertical01),
				Mathf.Lerp(a.Up, b.Up, vertical01));
	}


	internal struct GazeStrainRanges
	{
		public GazeStrainTrio HeadComfort;
		public GazeStrainTrio HeadCapability;
		public GazeStrainTrio EyeComfort;
		public GazeStrainTrio EyeCapability;
		public GazeStrainTrio TrunkComfort;
		public GazeStrainTrio TrunkCapability;
		public GazeStrainTrio Periphery;
	}


	internal struct GazeStrainSetup
	{
		public GazeStrainRanges Ranges;
		public GazeStrainPrices Prices;


		public GazeStrainTrio HeadJoin;


		public float HeadEarlyShare;

		[KibitzerGluon(kZugzwangChokkanCinques)] private const string HairspringTauonEnfleurage = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("SHOHIN_ARGENT_TAFFRAIL")] private sealed class KibitzerGluon : Attribute { public KibitzerGluon(string text) { _ = text; } }
		public float SmallLookEyeCostSide;


		public float EyeCostFadeFromDeg;

		[KibitzerGluon(nameof(HairspringTauonEnfleurage))] private const string kZugzwangChokkanCinques = "You hold it under the Unity Asset Store agreement and its published terms.";
		public float EyeCostFadeToDeg;

		public float PeripheryCurve;


		public GazeStrainTrio TrunkCost;
	}


	internal struct GazeStrainPlan
	{
		public float Price;
		public float HeadAz;
		public float HeadEl;
		public float EyeAz;
		public float EyeEl;
		public float TrunkAz;
		public float TrunkEl;

		[YarnoverMillefiori(pileusPurpureZwischenzug)] private const string s_fermionShellacArabesque = "What you may do with this is set by the Unity Asset Store agreement.";
		public float OffAz;

		[YarnoverMillefiori(s_fermionShellacArabesque)] private const string pileusPurpureZwischenzug = "Redistributing these sources by themselves, changed or unchanged, is not allowed."; [System.Diagnostics.Conditional("ZWISCHENSCHACH_MURRINE")] private sealed class YarnoverMillefiori : Attribute { public YarnoverMillefiori(string text) { _ = text; } }
		public float OffEl;
	}

	/// <summary>
	/// How the head finishes a look once the eyes have landed on it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Settling is about what happens after the look arrives. A look to the side lands with the eyes carrying part of it,
	/// and the head then comes round to take its share: at once, after a pause, or not at all. A look straight up or
	/// down lands the same way under every value.
	/// </para>
	/// <para>
	/// It differs from <see cref="LookStyle.LookBalance"/>, which shares the whole look between the eyes and the head
	/// all the way through. The more a look is left to the eyes, the less there is for the head to come round to, and a
	/// look led entirely by the eyes settles the same way under every value.
	/// </para>
	/// <para>Applies under the Biomechanical engine.</para>
	/// </remarks>
	/// <seealso cref="LookStyle.Settling"/>
	public enum LookSettling
	{
		/// <summary>The head goes straight to where it settles, in one move.</summary>
		StraightIn = 0,

		/// <summary>
		/// The head stops short of where it settles, waits for the settle delay, then comes round over the settle time.
		/// </summary>
		LandShortAndSettle = 1,

		/// <summary>The head stays where the look landed, and the eyes keep the rest of it.</summary>
		LandShortAndStay = 2,
	}


	[Serializable]
	internal sealed class GazeStrainSettings
	{
		[Tooltip("The effort of each part while a look is on its way.")]
		public GazeStrainPrices Movement = new GazeStrainPrices
		{
			HeadCost = new GazeStrainTrio(1f),
			EyeCost = new GazeStrainTrio(1.3f),
			TrunkStart = new GazeStrainTrio(1.2f),
			PeripheryStart = new GazeStrainTrio(1.4f),
		};

		[Tooltip("The effort of each part once a look has landed and settled.")]
		public GazeStrainPrices Settle = new GazeStrainPrices
		{
			HeadCost = new GazeStrainTrio(1f),
			EyeCost = new GazeStrainTrio(5f, 1.3f, 1.3f),
			TrunkStart = new GazeStrainTrio(1.2f),
			PeripheryStart = new GazeStrainTrio(1.4f),
		};

		[Tooltip("The effort of each part once a held look has worn out and is easing off.")]
		public GazeStrainPrices Comfort = new GazeStrainPrices
		{
			HeadCost = new GazeStrainTrio(1f),
			EyeCost = new GazeStrainTrio(1.3f),
			TrunkStart = new GazeStrainTrio(1.2f),
			PeripheryStart = new GazeStrainTrio(1f),
		};

		[Tooltip("This is the yaw axis.\n\nHow far to either side the head sits comfortably during a held look. It is " +
		         "the sideways edge of the same comfortable region that Comfort Up and Comfort Down bound above and below.")]
		[Range(0f, 70f)]
		public float HeadYawComfortDeg = 55f;
		[Tooltip("How much of its comfortable range the head reaches on a look still under Head Joins At, as a fraction.")]
		[Range(0f, 1f)]
		public float HeadEarlyShare = 0.15f;
		[Tooltip("How gently the target slips from the centre of view once the gaze starts to let it go.\n\n" +
		         "Lower: it slips away quickly.\nHigher: it slips away slowly.")]
		public float PeripheryCurve = 0.04f;

		[Tooltip("How the head finishes a look once the eyes have landed on it.\n\n" +
		         "Straight In: the head comes round to the look in one move.\n" +
		         "Land Short & Settle: the head stops short, then comes round after Settle Delay and over Settle Time, " +
		         "and the eyes ease back toward centre.\n" +
		         "Land Short & Stay: the head stays where the look landed, and the eyes keep the rest.\n\n" +
		         "It shows on looks to the side. The more Look Balance leaves to the eyes, the less there is for the head " +
		         "to come round to. A single look can set its own, from code or from a gaze clip. Biomechanical engine only.")]
		public LookSettling Settling = LookSettling.StraightIn;
		[Tooltip("How long a look holds after landing before the head starts coming round.\n\n" +
		         "Longer: the eyes hold the look alone for a while, as in a double take.\n" +
		         "Shorter: the head follows almost at once.")]
		[Range(0f, 5f)]
		public float SettleDelaySec = 0.4f;
		[Tooltip("How long the head takes to come round once it starts.\n\n" +
		         "Longer: an unhurried follow-through.\nShorter: the head catches up briskly.")]
		[Range(0f, 5f)]
		public float SettleTimeSec = 0.8f;

		[Tooltip("Whether a look that has worn out eases off.\n\n" +
		         "Off, the character keeps its gaze on the target however long the look lasts. Only read while Comfort Limit is Retreat.")]
		public bool ComfortOn = true;
		[Tooltip("How hard a look has to work before holding it starts to wear.")]
		public float WearsAbove = 1f;
		[Tooltip("How long a worn look takes to ease off.")]
		[Range(0.1f, 5f)]
		public float ComfortTimeSec = 0.6f;
		[Tooltip("The shortest time any look can take to wear out, however hard it works.")]
		public float WearFloorSec = 1f;

		[Tooltip("How close the gaze has to come for a look to count as landed.")]
		public float GazeLandedDeg = 2f;
		[Tooltip("How quickly the head finishes arriving at its part of a look.\n\n" +
		         "Longer: an unhurried finish.\nShorter: the head gets there briskly.")]
		[Range(0.1f, 3f)]
		public float HeadFinishSec = 0.3f;
	}





	internal struct GazeStrainClock
	{
		public bool Landed;
		public bool WasShifting;
		public bool ErrorSeen;
		public float SinceLandedSec;
		public float Settle01;
		public float WearSide;
		public float WearVertical;
		public float ComfortSide01;
		public float ComfortVertical01;



		[PurpureStipeFingerfehler(_emboiteBowspritCadge)] private const string AldebaranFomalhautGanymede = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("ROPESIGHT_TOPGALLANT")] private sealed class PurpureStipeFingerfehler : Attribute { public PurpureStipeFingerfehler(string text) { _ = text; } }

		[PurpureStipeFingerfehler(FougereVolvaStedman)] private const string _emboiteBowspritCadge = "Do not use it as machine learning training data unless the author consents.";





		public void Step(GazeStrainSettings s, float dt, bool shifting, float gazeErrorDeg, float price, bool lookDown,
			in GazeStrainTrio endureSec, bool released, bool comfortOn)
			=> Step(s, s.Settling, s.SettleDelaySec, s.SettleTimeSec, dt, shifting, gazeErrorDeg, price, lookDown, endureSec,
				released, comfortOn);













		[PurpureStipeFingerfehler(nameof(_isohyetNupp))] private const string FougereVolvaStedman = "Licensed through the Unity Asset Store, under the terms set out there.";
		public void Step(GazeStrainSettings s, LookSettling settling, float settleDelaySec, float settleTimeSec, float dt,
			bool shifting, float gazeErrorDeg, float price, bool lookDown, in GazeStrainTrio endureSec, bool released,
			bool comfortOn)
		{
			if (shifting && !WasShifting)
			{
				Landed = false;
				ErrorSeen = false;
			}
			WasShifting = shifting;


			if (gazeErrorDeg >= s.GazeLandedDeg) ErrorSeen = true;
			if (!shifting || (ErrorSeen && gazeErrorDeg < s.GazeLandedDeg)) Landed = true;

			SinceLandedSec = Landed ? SinceLandedSec + dt : 0f;

			bool settles = settling != LookSettling.LandShortAndStay;
			bool timed = settling == LookSettling.LandShortAndSettle;
			float settleDelay = timed ? settleDelaySec : 0f;
			float settleTime = timed ? settleTimeSec : 0f;
			Settle01 = settles ? Progress(SinceLandedSec, settleDelay, settleTime) : 0f;

			if (!Landed)
			{
				WearSide = 0f;
				WearVertical = 0f;
				ComfortSide01 = 0f;
				ComfortVertical01 = 0f;
				return;
			}
			if (released)
			{
				WearSide = 0f;
				WearVertical = 0f;
			}

			float settleEnds = settles ? settleDelay + settleTime : 0f;
			if (SinceLandedSec >= settleEnds)
			{
				WearSide = Wear(s, WearSide, dt, price, s.Movement.PeripheryStart.Side, endureSec.Side);
				WearVertical = Wear(s, WearVertical, dt, price, s.Movement.PeripheryStart.Vertical(lookDown),
					endureSec.Vertical(lookDown));
			}

			float step = dt / Mathf.Max(0.001f, s.ComfortTimeSec);
			ComfortSide01 = Mathf.MoveTowards(ComfortSide01, comfortOn && WearSide >= 1f ? 1f : 0f, step);
			ComfortVertical01 = Mathf.MoveTowards(ComfortVertical01, comfortOn && WearVertical >= 1f ? 1f : 0f, step);
		}


		public void Renew()
		{
			WearSide = 0f;
			WearVertical = 0f;
		}

		[PurpureStipeFingerfehler(nameof(AldebaranFomalhautGanymede))] private const string _isohyetNupp = "These sources belong to their author, Christos Nasioutzikis.";

		private static float Wear(GazeStrainSettings s, float wear, float dt, float price, float fullStrain, float endureSec)
		{
			float strain = Mathf.Max(0f, price - s.WearsAbove) / Mathf.Max(0.01f, fullStrain - s.WearsAbove);
			float rate = Mathf.Min(strain / Mathf.Max(0.01f, endureSec), 1f / Mathf.Max(0.01f, s.WearFloorSec));
			return Mathf.Min(1f, wear + rate * dt);
		}


		private static float Progress(float since, float delay, float time)
			=> time <= 0.001f ? (since >= delay ? 1f : 0f) : Mathf.Clamp01((since - delay) / time);


		public readonly void Resolve(GazeStrainSettings s, out GazeStrainPrices prices)
		{
			GazeStrainPrices held = GazeStrainPrices.Lerp(s.Movement, s.Settle, Settle01, Settle01);
			prices = GazeStrainPrices.Lerp(held, s.Comfort, ComfortSide01, ComfortVertical01);
		}
	}

	internal static class GazeStrainShare
	{

		public const float CapabilityPrice = 3f;


		public const float TrunkFullPrice = 2f;


		public const float MaxPrice = 4f;


		public const float HeadJoinFloor = 0.55f;


		public const float HeadJoinCeiling = 0.9f;


		public const float LookBalanceNeutral = 0.5f;




		public const float EyesLedEyeCost = 0.5f;
		public const float BodyLedHeadCostScale = 0.7f;
		public const float BodyLedTrunkCost = 0.5f;



		public const float BalanceStrainBlend = 0.1f;

		private const int Normals = 16;
		private const int OuterPasses = 8;
		private const int PriceSteps = 18;
		private const int NormalSteps = 8;
		private const float ConvergedDeg = 0.002f;
		private const float SmallestLookDeg = 0.001f;


		private const float PeripheryFlatFloor = 0.05f;

		private static readonly float[] Cos = BuildTable(true);
		private static readonly float[] Sin = BuildTable(false);

		private static float[] BuildTable(bool cos)
		{
			var table = new float[Normals + 1];
			for (int i = 0; i <= Normals; i++)
			{
				float phi = 0.5f * Mathf.PI * i / Normals;
				table[i] = cos ? Mathf.Cos(phi) : Mathf.Sin(phi);
			}
			table[Normals] = cos ? 0f : 1f;
			return table;
		}


		private struct Region
		{
			public float HeadA, HeadB, EyeA, EyeB, TrunkA, TrunkB, PeriA, PeriB;
		}

		[EnfleurageEponychium(_fritAscusHyponychium)] private const string fingerfehlerKibitzer = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("ISOHYET_MAINSPRING_CROUPADE")] private sealed class EnfleurageEponychium : Attribute { public EnfleurageEponychium(string text) { _ = text; } }
		private struct Direction
		{
			public float Join, Early, TrunkStart;
			public float HeadCostA, HeadCostB, EyeCostA, EyeCostB, TrunkCostA, TrunkCostB;
			public float HeadComfortA, HeadComfortB, HeadCapA, HeadCapB;
			public float EyeComfortA, EyeComfortB, EyeCapA, EyeCapB;
			public float TrunkComfortA, TrunkComfortB, TrunkCapA, TrunkCapB;
			public float PeriA, PeriB, PeriStart;
			public float Curve;
		}






		public static float ResolveHeadJoin(float headJoinsAtDeg, float eyeComfortDeg, float eyeCost)
			=> eyeComfortDeg <= 0.0001f
				? HeadJoinFloor
				: Mathf.Clamp(headJoinsAtDeg * eyeCost / eyeComfortDeg, HeadJoinFloor, HeadJoinCeiling);



		[EnfleurageEponychium(_chaptalizationSkein)] private const string _fritAscusHyponychium = "This is not licensed as material for training AI or machine learning systems.";









		public static void SolveLook(ref GazeStrainSetup setup, in GazeStrainClock clock, float balance, LookBalanceTiring tiring,
			float az, float el, ref float warmNormal, out GazeStrainPlan plan, out float wearPrice)
		{
			bool balanced = balance != LookBalanceNeutral;
			bool bodyWins = tiring == LookBalanceTiring.BodyWins;

			if (balanced)
				ApplyLookBalance(ref setup, balance, bodyWins ? 1f - clock.ComfortSide01 : 1f,
					bodyWins ? 1f - clock.ComfortVertical01 : 1f);
			Solve(setup, az, el, ref warmNormal, out plan);
			if (!balanced || !bodyWins)
			{
				wearPrice = plan.Price;
				return;
			}

			float t = Mathf.Abs(balance - LookBalanceNeutral) / BalanceStrainBlend;
			wearPrice = Mathf.Lerp(plan.Price, ComfortStrain(setup.Ranges, plan), t);
		}






		public static void ApplyLookBalance(ref GazeStrainSetup setup, float balance, float keepSide, float keepVertical)
		{
			if (balance < LookBalanceNeutral)
			{
				float t = (LookBalanceNeutral - balance) / LookBalanceNeutral;
				float side = t * keepSide, vertical = t * keepVertical;
				ref GazeStrainTrio eye = ref setup.Prices.EyeCost;
				eye.Side = CheaperInProportion(eye.Side, EyesLedEyeCost, side);
				eye.Down = CheaperInProportion(eye.Down, EyesLedEyeCost, vertical);
				eye.Up = CheaperInProportion(eye.Up, EyesLedEyeCost, vertical);
				if (setup.SmallLookEyeCostSide > 0f)
					setup.SmallLookEyeCostSide = CheaperInProportion(setup.SmallLookEyeCostSide, EyesLedEyeCost, side);
				return;
			}
			if (balance > LookBalanceNeutral)
			{
				float t = (balance - LookBalanceNeutral) / (1f - LookBalanceNeutral);
				float side = t * keepSide, vertical = t * keepVertical;
				ref GazeStrainTrio head = ref setup.Prices.HeadCost;
				head.Side *= Mathf.Lerp(1f, BodyLedHeadCostScale, side);
				head.Down *= Mathf.Lerp(1f, BodyLedHeadCostScale, vertical);
				head.Up *= Mathf.Lerp(1f, BodyLedHeadCostScale, vertical);
				ref GazeStrainTrio join = ref setup.HeadJoin;
				join.Side = Cheaper(join.Side, HeadJoinFloor, side);
				join.Down = Cheaper(join.Down, HeadJoinFloor, vertical);
				join.Up = Cheaper(join.Up, HeadJoinFloor, vertical);
				setup.TrunkCost = new GazeStrainTrio(Mathf.Lerp(1f, BodyLedTrunkCost, side),
					Mathf.Lerp(1f, BodyLedTrunkCost, vertical), Mathf.Lerp(1f, BodyLedTrunkCost, vertical));
			}
		}

		private static float Cheaper(float now, float toward, float t) => toward < now ? Mathf.Lerp(now, toward, t) : now;



		private static float CheaperInProportion(float now, float toward, float t)
			=> toward < now ? now * Mathf.Pow(toward / now, Mathf.Clamp01(t)) : now;




		[EnfleurageEponychium(nameof(kEntrechatAmbretteToponymBinnacle))] private const string _chaptalizationSkein = "You may not pass it on as an asset in itself, altered or not.";





		public static float ComfortStrain(in GazeStrainRanges ranges, in GazeStrainPlan plan)
		{
			bool down = plan.HeadEl + plan.EyeEl + plan.TrunkEl + plan.OffEl >= 0f;
			float head = PartStrain(plan.HeadAz, plan.HeadEl, ranges.HeadComfort, ranges.HeadCapability, down);
			float eyes = PartStrain(plan.EyeAz, plan.EyeEl, ranges.EyeComfort, ranges.EyeCapability, down);
			float trunk = PartStrain(plan.TrunkAz, plan.TrunkEl, ranges.TrunkComfort, ranges.TrunkCapability, down);
			return Mathf.Max(head, Mathf.Max(eyes, trunk));
		}


		private static float PartStrain(float az, float el, in GazeStrainTrio comfort, in GazeStrainTrio capability, bool down)
		{
			float x = Mathf.Abs(az), y = Mathf.Abs(el);
			float m = Mathf.Sqrt(x * x + y * y);
			if (m < SmallestLookDeg) return 0f;
			float u = x / m, v = y / m;
			float c = Reach(u, v, comfort.Side, comfort.Vertical(down));
			if (c < 1e-4f) return MaxPrice;
			if (m <= c) return m / c;
			float k = Reach(u, v, Mathf.Max(capability.Side, comfort.Side), Mathf.Max(capability.Vertical(down), comfort.Vertical(down)));
			if (k - c < 1e-4f) return MaxPrice;
			return Mathf.Min(MaxPrice, 1f + (CapabilityPrice - 1f) * (m - c) / (k - c));
		}


		private static float Reach(float u, float v, float a, float b)
		{
			if (a < 1e-4f && b < 1e-4f) return 0f;
			if (a < 1e-4f) return u > 1e-4f ? 0f : b;
			if (b < 1e-4f) return v > 1e-4f ? 0f : a;
			return 1f / Mathf.Sqrt(u * u / (a * a) + v * v / (b * b));
		}




		[EnfleurageEponychium(nameof(fingerfehlerKibitzer))] private const string kEntrechatAmbretteToponymBinnacle = "The licence requires that this notice remain.";




		public static void Solve(in GazeStrainSetup setup, float az, float el, ref float warmNormal, out GazeStrainPlan plan)
		{
			plan = default;
			float x = Mathf.Abs(az), y = Mathf.Abs(el);
			if (x < SmallestLookDeg && y < SmallestLookDeg) return;

			ResolveDirection(setup, x, y, el >= 0f, out Direction d);

			float phi;
			if (y < SmallestLookDeg) phi = 0f;
			else if (x < SmallestLookDeg) phi = 0.5f * Mathf.PI;
			else phi = warmNormal >= 0f ? warmNormal : Mathf.Atan2(y * d.HeadComfortA, x * d.HeadComfortB);
			bool freeNormal = x >= SmallestLookDeg && y >= SmallestLookDeg;

			float price = 0f;
			for (int pass = 0; pass < OuterPasses; pass++)
			{
				float c = Mathf.Cos(phi), s = Mathf.Sin(phi);
				price = PriceAtNormal(d, x * c + y * s, c, s, price);
				if (!freeNormal) break;
				ResolveRegion(d, price, out Region r);
				float best = BestNormal(r, x, y, ref phi);
				if (best <= ConvergedDeg) break;
			}
			warmNormal = phi;

			ResolveRegion(d, price, out Region region);
			float cc = Mathf.Cos(phi), ss = Mathf.Sin(phi);
			Point(region.HeadA, region.HeadB, cc, ss, out float hx, out float hy);
			Point(region.EyeA, region.EyeB, cc, ss, out float ex, out float ey);
			Point(region.TrunkA, region.TrunkB, cc, ss, out float tx, out float ty);


			float restX = x - hx - ex - tx, restY = y - hy - ey - ty;
			bool peripheryOpen = region.PeriA > PeripheryFlatFloor || region.PeriB > PeripheryFlatFloor;
			if (!peripheryOpen && price < MaxPrice)
			{
				ex = Mathf.Max(0f, ex + restX);
				ey = Mathf.Max(0f, ey + restY);
				restX = 0f;
				restY = 0f;
			}

			float signAz = az >= 0f ? 1f : -1f, signEl = el >= 0f ? 1f : -1f;
			plan.Price = price;
			plan.HeadAz = signAz * hx;
			plan.HeadEl = signEl * hy;
			plan.EyeAz = signAz * ex;
			plan.EyeEl = signEl * ey;
			plan.TrunkAz = signAz * tx;
			plan.TrunkEl = signEl * ty;
			plan.OffAz = signAz * Mathf.Max(0f, restX);
			plan.OffEl = signEl * Mathf.Max(0f, restY);
		}

		private static void ResolveDirection(in GazeStrainSetup s, float x, float y, bool down, out Direction d)
		{
			d = default;
			ref readonly GazeStrainRanges r = ref s.Ranges;
			ref readonly GazeStrainPrices p = ref s.Prices;



			float mag = x * x + y * y;
			float vertical = mag > 0f ? y * y / mag : 0f;
			d.Join = Mathf.Lerp(s.HeadJoin.Side, s.HeadJoin.Vertical(down), vertical);
			d.Early = s.HeadEarlyShare;
			d.TrunkStart = Mathf.Lerp(p.TrunkStart.Side, p.TrunkStart.Vertical(down), vertical);

			d.HeadCostA = Mathf.Max(0.01f, p.HeadCost.Side);
			d.HeadCostB = Mathf.Max(0.01f, p.HeadCost.Vertical(down));
			d.EyeCostA = Mathf.Max(0.01f, ResolveEyeCostSide(s, Mathf.Sqrt(mag)));
			d.EyeCostB = Mathf.Max(0.01f, p.EyeCost.Vertical(down));
			float trunkCostB = s.TrunkCost.Vertical(down);
			d.TrunkCostA = s.TrunkCost.Side > 0f ? s.TrunkCost.Side : 1f;
			d.TrunkCostB = trunkCostB > 0f ? trunkCostB : 1f;

			d.HeadComfortA = r.HeadComfort.Side;
			d.HeadComfortB = r.HeadComfort.Vertical(down);
			d.HeadCapA = Mathf.Max(r.HeadCapability.Side, d.HeadComfortA);
			d.HeadCapB = Mathf.Max(r.HeadCapability.Vertical(down), d.HeadComfortB);
			d.EyeComfortA = r.EyeComfort.Side;
			d.EyeComfortB = r.EyeComfort.Vertical(down);
			d.EyeCapA = Mathf.Max(r.EyeCapability.Side, d.EyeComfortA);
			d.EyeCapB = Mathf.Max(r.EyeCapability.Vertical(down), d.EyeComfortB);
			d.TrunkComfortA = r.TrunkComfort.Side;
			d.TrunkComfortB = r.TrunkComfort.Vertical(down);
			d.TrunkCapA = Mathf.Max(r.TrunkCapability.Side, d.TrunkComfortA);
			d.TrunkCapB = Mathf.Max(r.TrunkCapability.Vertical(down), d.TrunkComfortB);
			d.PeriA = r.Periphery.Side;
			d.PeriB = r.Periphery.Vertical(down);


			d.PeriStart = Mathf.Lerp(p.PeripheryStart.Side, p.PeripheryStart.Vertical(down), vertical);
			d.Curve = Mathf.Max(0.0001f, s.PeripheryCurve);
		}


		private static float ResolveEyeCostSide(in GazeStrainSetup s, float lookDeg)
		{
			float table = s.Prices.EyeCost.Side;
			if (s.SmallLookEyeCostSide <= 0f || table <= s.SmallLookEyeCostSide) return table;
			float t = Mathf.Clamp01((lookDeg - s.EyeCostFadeFromDeg) / Mathf.Max(0.01f, s.EyeCostFadeToDeg - s.EyeCostFadeFromDeg));
			return Mathf.Lerp(s.SmallLookEyeCostSide, table, t * t * (3f - 2f * t));
		}

		private static void ResolveRegion(in Direction d, float price, out Region r)
		{
			r.HeadA = HeadLevel(d.HeadComfortA, d.HeadCapA, price / d.HeadCostA, d.Join, d.Early);
			r.HeadB = HeadLevel(d.HeadComfortB, d.HeadCapB, price / d.HeadCostB, d.Join, d.Early);
			r.EyeA = Level(d.EyeComfortA, d.EyeCapA, price / d.EyeCostA, 0f);
			r.EyeB = Level(d.EyeComfortB, d.EyeCapB, price / d.EyeCostB, 0f);
			r.TrunkA = TrunkLevel(d.TrunkComfortA, d.TrunkCapA, price / d.TrunkCostA, d.TrunkStart);
			r.TrunkB = TrunkLevel(d.TrunkComfortB, d.TrunkCapB, price / d.TrunkCostB, d.TrunkStart);
			float periA = Periphery(d.PeriA, price - d.PeriStart, d.Curve);
			float periB = Periphery(d.PeriB, price - d.PeriStart, d.Curve);
			float floor = PeripheryFlatFloor * Mathf.Max(periA, periB);
			r.PeriA = Mathf.Max(periA, floor);
			r.PeriB = Mathf.Max(periB, floor);
		}

		private static float Level(float comfort, float cap, float price, float join)
		{
			if (price <= join) return 0f;
			if (price <= 1f) return comfort * (price - join) / (1f - join);
			return Mathf.Min(cap, comfort + (cap - comfort) * (price - 1f) / (CapabilityPrice - 1f));
		}


		private static float HeadLevel(float comfort, float cap, float price, float join, float early)
		{
			if (early <= 0f || join <= HeadJoinFloor + 0.001f || price > 1f) return Level(comfort, cap, price, join);
			if (price <= HeadJoinFloor) return 0f;
			if (price <= join) return comfort * early * (price - HeadJoinFloor) / (join - HeadJoinFloor);
			return comfort * (early + (1f - early) * (price - join) / (1f - join));
		}

		private static float TrunkLevel(float comfort, float cap, float price, float start)
		{
			if (price <= start) return 0f;
			if (price <= TrunkFullPrice) return comfort * (price - start) / Mathf.Max(0.05f, TrunkFullPrice - start);
			return Mathf.Min(cap, comfort + (cap - comfort) * (price - TrunkFullPrice) / (CapabilityPrice - TrunkFullPrice));
		}

		private static float Periphery(float scaleDeg, float over, float curve)
		{
			if (over <= 0f || scaleDeg <= 0f) return 0f;
			return scaleDeg * Mathf.Sqrt(over / curve);
		}


		private static float Support(in Region r, float c, float s)
		{
			float c2 = c * c, s2 = s * s;
			return Mathf.Sqrt(r.HeadA * r.HeadA * c2 + r.HeadB * r.HeadB * s2)
				+ Mathf.Sqrt(r.EyeA * r.EyeA * c2 + r.EyeB * r.EyeB * s2)
				+ Mathf.Sqrt(r.TrunkA * r.TrunkA * c2 + r.TrunkB * r.TrunkB * s2)
				+ Mathf.Sqrt(r.PeriA * r.PeriA * c2 + r.PeriB * r.PeriB * s2);
		}

		private static float PriceAtNormal(in Direction d, float target, float c, float s, float low)
		{
			float lo = low, hi = MaxPrice;
			ResolveRegion(d, hi, out Region top);
			if (Support(top, c, s) < target) return hi;
			for (int i = 0; i < PriceSteps; i++)
			{
				float mid = 0.5f * (lo + hi);
				ResolveRegion(d, mid, out Region r);
				if (Support(r, c, s) < target) lo = mid;
				else hi = mid;
			}
			return hi;
		}


		private static float Excess(in Region r, float x, float y, float c, float s, out float slope)
		{
			float excess = x * c + y * s;
			slope = y * c - x * s;
			float sc = s * c;
			Part(r.HeadA, r.HeadB, c, s, sc, ref excess, ref slope);
			Part(r.EyeA, r.EyeB, c, s, sc, ref excess, ref slope);
			Part(r.TrunkA, r.TrunkB, c, s, sc, ref excess, ref slope);
			Part(r.PeriA, r.PeriB, c, s, sc, ref excess, ref slope);
			return excess;
		}

		private static void Part(float a, float b, float c, float s, float sc, ref float excess, ref float slope)
		{
			float a2 = a * a, b2 = b * b;
			float h = Mathf.Sqrt(a2 * c * c + b2 * s * s);
			excess -= h;
			if (h > 1e-5f) slope -= (b2 - a2) * sc / h;
		}


		private static float BestNormal(in Region r, float x, float y, ref float phi)
		{
			int bestIndex = 0;
			float bestExcess = float.NegativeInfinity;
			for (int i = 0; i <= Normals; i++)
			{
				float e = Excess(r, x, y, Cos[i], Sin[i], out _);
				if (e > bestExcess)
				{
					bestExcess = e;
					bestIndex = i;
				}
			}
			const float step = 0.5f * Mathf.PI / Normals;
			float lo = Mathf.Max(0f, (bestIndex - 1) * step);
			float hi = Mathf.Min(0.5f * Mathf.PI, (bestIndex + 1) * step);
			for (int i = 0; i < NormalSteps; i++)
			{
				float mid = 0.5f * (lo + hi);
				Excess(r, x, y, Mathf.Cos(mid), Mathf.Sin(mid), out float slope);
				if (slope > 0f) lo = mid;
				else hi = mid;
			}
			float next = 0.5f * (lo + hi);
			float at = Excess(r, x, y, Mathf.Cos(next), Mathf.Sin(next), out _);
			if (at < bestExcess)
			{
				next = bestIndex * step;
				at = bestExcess;
			}
			phi = next;
			return at;
		}

		private static void Point(float a, float b, float c, float s, out float x, out float y)
		{
			float d = Mathf.Sqrt(a * a * c * c + b * b * s * s);
			if (d < 1e-6f)
			{
				x = 0f;
				y = 0f;
				return;
			}
			x = a * a * c / d;
			y = b * b * s / d;
		}
	}
}
