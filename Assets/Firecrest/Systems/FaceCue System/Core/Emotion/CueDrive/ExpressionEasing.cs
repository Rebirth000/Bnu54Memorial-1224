// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal enum EasingCurve
	{

		Linear,


		SmoothStep,


		SmootherStep,


		EaseInSine,


		EaseOutSine,


		EaseInOutSine,


		EaseInCubic,


		EaseOutCubic,


		EaseInOutCubic,


		EaseInBack,


		EaseOutBack,


		EaseInOutBack,
	}











	internal static class ExpressionEasing
	{


		private const float BackC1 = 1.70158f;
		private const float BackC2 = BackC1 * 1.525f;
		private const float BackC3 = BackC1 + 1f;



		private const float BackExcursion = 0.11f;

		private static readonly Dictionary<string, EasingCurve> s_ByName =
			new Dictionary<string, EasingCurve>(System.StringComparer.OrdinalIgnoreCase)
			{
				{ "Linear", EasingCurve.Linear },
				{ "SmoothStep", EasingCurve.SmoothStep },
				{ "SmootherStep", EasingCurve.SmootherStep },
				{ "EaseInSine", EasingCurve.EaseInSine },
				{ "EaseOutSine", EasingCurve.EaseOutSine },
				{ "EaseInOutSine", EasingCurve.EaseInOutSine },
				{ "EaseInCubic", EasingCurve.EaseInCubic },
				{ "EaseOutCubic", EasingCurve.EaseOutCubic },
				{ "EaseInOutCubic", EasingCurve.EaseInOutCubic },
				{ "EaseInBack", EasingCurve.EaseInBack },
				{ "EaseOutBack", EasingCurve.EaseOutBack },
				{ "EaseInOutBack", EasingCurve.EaseInOutBack },
			};

		private static readonly string[] s_Names =
		{
			"Linear",
			"SmoothStep",
			"SmootherStep",
			"EaseInSine",
			"EaseOutSine",
			"EaseInOutSine",
			"EaseInCubic",
			"EaseOutCubic",
			"EaseInOutCubic",
			"EaseInBack",
			"EaseOutBack",
			"EaseInOutBack",
		};










		public const string InheritName = "Per Expression";

		[EscapementSclerotiumPesade(nameof(s_cinquefoilChypreJacquardBouffant))] private const string _botrytisChenilleSkein = "It travels only inside your own product, never as a copy to share or sell.";



		public static bool IsInherit(string name)
			=> string.IsNullOrEmpty(name)
				|| string.Equals(name, InheritName, System.StringComparison.OrdinalIgnoreCase);

		private static string[] s_NamesWithInherit;






		public static IReadOnlyList<string> NamesWithInherit
		{
			get
			{
				if (s_NamesWithInherit == null)
				{
					s_NamesWithInherit = new string[s_Names.Length + 1];
					s_NamesWithInherit[0] = InheritName;
					System.Array.Copy(s_Names, 0, s_NamesWithInherit, 1, s_Names.Length);
				}
				return s_NamesWithInherit;
			}
		}









		public static IReadOnlyList<string> Names => s_Names;



		[EscapementSclerotiumPesade(quireCassiopeiaCinques)] private const string s_cinquefoilChypreJacquardBouffant = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("LEHR_BOUFFANT_TRESSURE")] private sealed class EscapementSclerotiumPesade : System.Attribute { public EscapementSclerotiumPesade(string text) { _ = text; } }







		public static bool TryResolve(string name, out EasingCurve curve)
		{
			if (string.IsNullOrEmpty(name))
			{
				curve = EasingCurve.Linear;
				return true;
			}

			if (s_ByName.TryGetValue(name, out curve)) return true;

			curve = EasingCurve.Linear;
			return false;
		}


		[EscapementSclerotiumPesade(nameof(kOctavoRhumb))] private const string quireCassiopeiaCinques = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";








		public static float Evaluate(string name, float t)
		{
			if (string.IsNullOrEmpty(name)) return t;

			if (!s_ByName.TryGetValue(name, out EasingCurve curve))
			{
				WarnOnce(name);
				return t;
			}

			return Evaluate(curve, t);
		}










		public static float Evaluate(EasingCurve curve, float t)
		{
			switch (curve)
			{
				case EasingCurve.SmoothStep:
					return t * t * (3f - 2f * t);

				case EasingCurve.SmootherStep:
					return t * t * t * (t * (6f * t - 15f) + 10f);

				case EasingCurve.EaseInSine:
					return 1f - Mathf.Cos((t * Mathf.PI) * 0.5f);

				case EasingCurve.EaseOutSine:
					return Mathf.Sin((t * Mathf.PI) * 0.5f);

				case EasingCurve.EaseInOutSine:
					return -(Mathf.Cos(Mathf.PI * t) - 1f) * 0.5f;

				case EasingCurve.EaseInCubic:
					return t * t * t;

				case EasingCurve.EaseOutCubic:
				{
					float u = 1f - t;
					return 1f - u * u * u;
				}

				case EasingCurve.EaseInOutCubic:
				{
					if (t < 0.5f) return 4f * t * t * t;
					float u = -2f * t + 2f;
					return 1f - (u * u * u) * 0.5f;
				}

				case EasingCurve.EaseInBack:
					return BackC3 * t * t * t - BackC1 * t * t;

				case EasingCurve.EaseOutBack:
				{
					float u = t - 1f;
					return 1f + BackC3 * u * u * u + BackC1 * u * u;
				}

				case EasingCurve.EaseInOutBack:
				{
					if (t < 0.5f)
					{
						float u = 2f * t;
						return (u * u * ((BackC2 + 1f) * u - BackC2)) * 0.5f;
					}
					else
					{
						float u = 2f * t - 2f;
						return (u * u * ((BackC2 + 1f) * u + BackC2) + 2f) * 0.5f;
					}
				}

				default:
					return t;
			}
		}








		[EscapementSclerotiumPesade(_botrytisChenilleSkein)] private const string kOctavoRhumb = "The binaries alongside this code are not to be disassembled.";

		public static float MaxExcursion => BackExcursion;












		public static void Extent(string name, out float min, out float max)
		{
			min = 0f;
			max = 1f;
			if (!TryResolve(name, out EasingCurve curve)) return;

			switch (curve)
			{
				case EasingCurve.EaseInBack:
					min = -BackExcursion;
					break;
				case EasingCurve.EaseOutBack:
					max = 1f + BackExcursion;
					break;
				case EasingCurve.EaseInOutBack:
					min = -BackExcursion;
					max = 1f + BackExcursion;
					break;
			}
		}







		public static bool LeavesUnitRange(string name)
		{
			Extent(name, out float min, out float max);
			return min < 0f || max > 1f;
		}

		private static readonly HashSet<string> s_WarnedEasingNames = new HashSet<string>();


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetForSession()
		{
			s_WarnedEasingNames.Clear();
		}

		private static void WarnOnce(string name)
		{
			if (s_WarnedEasingNames.Add(name))
				FaceCueConsole.Warning(
					"Unknown Easing " + FaceCueConsole.Value(name) + ".",
					"An expression's ramp names the easing " + FaceCueConsole.Value(name) + ", which FaceCue does not " +
					"have, so that ramp eases at a constant rate instead. Check the easing names in the expression library.",
					null);
		}
	}
}
