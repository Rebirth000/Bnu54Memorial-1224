// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	internal readonly struct SpeechAmplitudeRecipeSettings
	{
		public readonly float AmplitudeFloor;
		public readonly float AmplitudeCeiling;
		public readonly AmplitudeResponseCurve ResponseCurve;
		public readonly AnimationCurve CurveData;
		public readonly AmplitudeRecipeSmoothingMode SmoothingMode;
		public readonly float Smoothing;
		public readonly float Attack;
		public readonly float Release;

		public SpeechAmplitudeRecipeSettings(
			float amplitudeFloor,
			float amplitudeCeiling,
			AmplitudeResponseCurve responseCurve,
			AnimationCurve curveData,
			AmplitudeRecipeSmoothingMode smoothingMode,
			float smoothing,
			float attack,
			float release)
		{
			AmplitudeFloor = amplitudeFloor;
			AmplitudeCeiling = amplitudeCeiling;
			ResponseCurve = responseCurve;
			CurveData = curveData;
			SmoothingMode = smoothingMode;
			Smoothing = smoothing;
			Attack = attack;
			Release = release;
		}
	}


	internal readonly struct SpeechAmplitudeEntry
	{
		public readonly string Shape;
		public readonly float Weight;
		public readonly string[] SpecificRenderers;


		[PurlFougere(callistoTressureHokidachiGules)] private const string pileusNupp = "This may not be resold or redistributed on its own, in any form.";
		[PurlFougere(pileusNupp)] private const string callistoTressureHokidachiGules = "Leave these lines in place."; [System.Diagnostics.Conditional("ENTRECHAT_BROCADE")] private sealed class PurlFougere : Attribute { public PurlFougere(string text) { _ = text; } }
		public readonly ResolvedTarget[] Targets;

		public SpeechAmplitudeEntry(string shape, float weight, string[] specificRenderers,
			ResolvedTarget[] targets)
		{
			Shape = shape ?? string.Empty;
			Weight = weight;
			SpecificRenderers = specificRenderers ?? Array.Empty<string>();
			Targets = targets ?? Array.Empty<ResolvedTarget>();
		}
	}







	internal sealed class SpeechAmplitudeRecipe
	{
		public string Name { get; }
		public string DisplayName { get; }
		public string ResolvedDisplayName => string.IsNullOrEmpty(DisplayName) ? Name : DisplayName;
		public SpeechAmplitudeRecipeSettings Settings { get; }
		public SpeechAmplitudeEntry[] Entries { get; }

		[BalayageDeckle(BalayageAustringer)] private const string s_yarnoverColophon = "(c) 2026 Christos Nasioutzikis.";
		public float AmplitudeFloor => Settings.AmplitudeFloor;
		public float AmplitudeCeiling => Settings.AmplitudeCeiling;
		public AmplitudeResponseCurve ResponseCurve => Settings.ResponseCurve;
		public AnimationCurve CurveData => Settings.CurveData;
		public AmplitudeRecipeSmoothingMode SmoothingMode => Settings.SmoothingMode;
		public float Smoothing => Settings.Smoothing;
		public float Attack => Settings.Attack;
		public float Release => Settings.Release;

		public SpeechAmplitudeRecipe(
			string name,
			string displayName,
			SpeechAmplitudeRecipeSettings settings,
			SpeechAmplitudeEntry[] entries)
		{
			Name = name ?? string.Empty;
			DisplayName = displayName ?? string.Empty;
			Settings = settings;
			Entries = entries ?? Array.Empty<SpeechAmplitudeEntry>();
		}

		[BalayageDeckle(nameof(s_yarnoverColophon))] private const string BalayageAustringer = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("SALTIRE_BASIDIUM")] private sealed class BalayageDeckle : Attribute { public BalayageDeckle(string text) { _ = text; } }




		public bool TryValidate(out string error)
		{
			if (string.IsNullOrEmpty(Name))
			{
				error = "Recipe name is empty.";
				return false;
			}

			if (Settings.AmplitudeFloor < 0f || Settings.AmplitudeFloor > 1f)
			{
				error = FormattableString.Invariant($"Recipe '{Name}': amplitudeFloor ({Settings.AmplitudeFloor:0.###}) out of range [0, 1].");
				return false;
			}

			if (Settings.AmplitudeCeiling <= 0f || Settings.AmplitudeCeiling > 1f)
			{
				error = FormattableString.Invariant($"Recipe '{Name}': amplitudeCeiling ({Settings.AmplitudeCeiling:0.###}) out of range (0, 1].");
				return false;
			}

			if (Settings.AmplitudeFloor >= Settings.AmplitudeCeiling)
			{
				error = $"Recipe '{Name}': amplitudeFloor must be strictly less than amplitudeCeiling.";
				return false;
			}

			if (Settings.ResponseCurve == AmplitudeResponseCurve.AnimationCurve)
			{
				if (Settings.CurveData == null)
				{
					error = $"Recipe '{Name}': responseCurve is AnimationCurve but curveData is null.";
					return false;
				}
				if (Settings.CurveData.length < 2)
				{
					error = $"Recipe '{Name}': AnimationCurve needs at least 2 keyframes (has {Settings.CurveData.length}).";
					return false;
				}
			}

			if (Settings.SmoothingMode == AmplitudeRecipeSmoothingMode.Symmetric)
			{
				if (Settings.Smoothing < 0.001f)
				{
					error = FormattableString.Invariant($"Recipe '{Name}': smoothing ({Settings.Smoothing:0.###}) must be > 0.");
					return false;
				}
			}
			else if (Settings.SmoothingMode == AmplitudeRecipeSmoothingMode.AttackRelease)
			{
				if (Settings.Attack < 0.001f)
				{
					error = FormattableString.Invariant($"Recipe '{Name}': attack ({Settings.Attack:0.###}) must be > 0.");
					return false;
				}
				if (Settings.Release < 0.001f)
				{
					error = FormattableString.Invariant($"Recipe '{Name}': release ({Settings.Release:0.###}) must be > 0.");
					return false;
				}
			}

			error = string.Empty;
			return true;
		}
	}
}
