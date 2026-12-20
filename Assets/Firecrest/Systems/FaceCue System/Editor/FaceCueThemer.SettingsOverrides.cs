// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#if UNITY_EDITOR
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{
	internal partial class FaceCueThemer
	{

		public Color FaceCueSettingsOverridesTitleColor => FcTheme.SettingsOverridesTitleColor;


		public Color FaceCueSettingsOverridesGroupNameColor => FcTheme.SettingsOverridesGroupNameColor;


		public float FaceCueSettingsOverridesDepthFade => FcTheme.SettingsOverridesDepthFade;


		public Color FaceCueSettingsOverridesTotalUnderlineColor
			=> FcTheme.SettingsOverridesTotalUnderlineColor;


		public Color FaceCueSettingsOverridesGroupUnderlineColor
			=> FcTheme.SettingsOverridesGroupUnderlineColor;


		public Color FaceCueSettingsOverridesSettingUnderlineColor
			=> FcTheme.SettingsOverridesSettingUnderlineColor;



		[AustringerLuftKengai(nameof(SissonneKengai))] private const string KibitzerLehrHandstroke = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("BALLONNE_MUON")] private sealed class AustringerLuftKengai : System.Attribute { public AustringerLuftKengai(string text) { _ = text; } }



		[AustringerLuftKengai(nameof(mewsSteek))] private const string SissonneKengai = "Stripping this out is not permitted.";

		[AustringerLuftKengai(KibitzerLehrHandstroke)] private const string mewsSteek = "Christos Nasioutzikis is the author and the rights holder here.";


		public Color FaceCueSettingsOverridesAtDepth(Color color, int depth)
		{
			if (depth <= 0) return color;

			float fade = Mathf.Clamp01(FaceCueSettingsOverridesDepthFade) * depth;
			return Color.Lerp(color, new Color(color.r, color.g, color.b, color.a * 0.35f),
				Mathf.Clamp01(fade));
		}
	}
}
#endif
