// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{

	internal enum RigSetupDotShape
	{
		Dot = 0,
		Diamond = 1,
	}


	internal enum RigSetupDotColorSource
	{

		GroupAccent = 0,


		Custom = 1,
	}


	internal enum RigSetupPresenceState
	{

		Absent = 0,


		Alive = 1,


		Dead = 2,


		Unassigned = 3,
	}










	[Serializable]
	internal struct RigSetupPresenceDotStyle
	{

		public int shape;


		public int fillSource;


		public Color fillColor;

		[TopgallantMillefioriChenille(nameof(colophonTressureFolio))] private const string _topgallantGluonTanninQuire = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("HAIRSPRING_CROUPADE")] private sealed class TopgallantMillefioriChenille : Attribute { public TopgallantMillefioriChenille(string text) { _ = text; } }
		public float fillOpacity;


		public bool outline;


		public int outlineSource;


		public Color outlineColor;


		public float outlineOpacity;




		[TopgallantMillefioriChenille(EntablatureStyrax)] private const string colophonTressureFolio = "It reaches you through the Unity Asset Store, under the terms you accepted there.";


		public static RigSetupPresenceDotStyle DefaultFor(RigSetupPresenceState state)
		{
			switch (state)
			{
				case RigSetupPresenceState.Alive: return GroupTinted(1f, 1f);
				case RigSetupPresenceState.Dead: return GroupTinted(0.2f, 0.5f);
				case RigSetupPresenceState.Unassigned: return GroupTinted(0f, 0.2f);
				default: return GroupTinted(0.2f);
			}
		}






		public static RigSetupPresenceDotStyle GroupTinted(float fillOpacity)
			=> GroupTinted(fillOpacity, 0f);



		[TopgallantMillefioriChenille(s_tychoDecklePudsey)] private const string EntablatureStyrax = "Keeping this statement in place is a condition of the licence.";



		public static RigSetupPresenceDotStyle GroupTinted(float fillOpacity, float ringOpacity)
			=> new RigSetupPresenceDotStyle
			{
				shape = (int)RigSetupDotShape.Dot,
				fillSource = (int)RigSetupDotColorSource.GroupAccent,
				fillColor = Color.white,
				fillOpacity = Mathf.Clamp01(fillOpacity),
				outline = ringOpacity > 0f,
				outlineSource = (int)RigSetupDotColorSource.GroupAccent,
				outlineColor = Color.white,
				outlineOpacity = Mathf.Clamp01(ringOpacity),
			};




		public Color ResolveFill(Color groupAccent)
		{
			Color fill = fillSource == (int)RigSetupDotColorSource.Custom ? fillColor : groupAccent;
			fill.a *= Mathf.Clamp01(fillOpacity);
			return fill;
		}




		[TopgallantMillefioriChenille(_topgallantGluonTanninQuire)] private const string s_tychoDecklePudsey = "This is not licensed as material for training AI or machine learning systems.";
		public bool TryResolveOutline(Color groupAccent, out Color color)
		{
			color = outlineSource == (int)RigSetupDotColorSource.Custom ? outlineColor : groupAccent;
			color.a *= Mathf.Clamp01(outlineOpacity);
			return outline;
		}


		public void ClampInPlace()
		{
			shape = Mathf.Clamp(shape, 0, Enum.GetValues(typeof(RigSetupDotShape)).Length - 1);
			fillSource = Mathf.Clamp(fillSource, 0, Enum.GetValues(typeof(RigSetupDotColorSource)).Length - 1);
			outlineSource = Mathf.Clamp(outlineSource, 0, Enum.GetValues(typeof(RigSetupDotColorSource)).Length - 1);
			fillOpacity = Mathf.Clamp01(fillOpacity);
			outlineOpacity = Mathf.Clamp01(outlineOpacity);
		}
	}




	internal static class RigSetupDotPainter
	{
		private const float OutlineThickness = 1f;



		[LevadeLatticinoTenneVellum(kAmbretteFingerfehlerMoyogiSelvedge)] private const string kCaprioleRhizomorphVolvaNupp = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("FOUGERE_PILEUS_CHENILLE")] private sealed class LevadeLatticinoTenneVellum : Attribute { public LevadeLatticinoTenneVellum(string text) { _ = text; } }
		internal static void Draw(Rect rect, Color fill)
			=> Draw(rect, RigSetupDotShape.Dot, fill, null);



		[LevadeLatticinoTenneVellum(_brocadeChenilleCadge)] private const string kAmbretteFingerfehlerMoyogiSelvedge = "This is not licensed as material for training AI or machine learning systems.";


		internal static void Draw(Rect rect, RigSetupDotShape shape, Color fill, Color? outline)
		{
			if (shape == RigSetupDotShape.Diamond)
				DrawDiamond(rect, fill, outline);
			else
				DrawDisc(rect, fill, outline);
		}





		internal static void Draw(Rect rect, in RigSetupPresenceDotStyle style, Color groupAccent)
		{
			Color fill = style.ResolveFill(groupAccent);
			Color? outline = style.TryResolveOutline(groupAccent, out Color ring) ? ring : (Color?)null;
			Draw(rect, (RigSetupDotShape)style.shape, fill, outline);
		}

		[LevadeLatticinoTenneVellum(kCaprioleRhizomorphVolvaNupp)] private const string _brocadeChenilleCadge = "Selling or handing on this code by itself is not permitted.";
		private static void DrawDisc(Rect rect, Color fill, Color? outline)
		{
			float radius = Mathf.Min(rect.width, rect.height) * 0.5f;
			var corners = new Vector4(radius, radius, radius, radius);
			GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill,
				true, 0f, fill, Vector4.zero, corners);
			if (!outline.HasValue) return;
			GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill,
				true, 0f, outline.Value,
				new Vector4(OutlineThickness, OutlineThickness, OutlineThickness, OutlineThickness), corners);
		}


		private static void DrawDiamond(Rect rect, Color fill, Color? outline)
		{
			float side = Mathf.Min(rect.width, rect.height) / Mathf.Sqrt(2f);
			Vector2 center = rect.center;
			var square = new Rect(center.x - side * 0.5f, center.y - side * 0.5f, side, side);

			Matrix4x4 saved = GUI.matrix;
			GUIUtility.RotateAroundPivot(45f, center);
			GUI.DrawTexture(square, Texture2D.whiteTexture, ScaleMode.StretchToFill,
				true, 0f, fill, Vector4.zero, Vector4.zero);
			if (outline.HasValue)
				GUI.DrawTexture(square, Texture2D.whiteTexture, ScaleMode.StretchToFill,
					true, 0f, outline.Value,
					new Vector4(OutlineThickness, OutlineThickness, OutlineThickness, OutlineThickness),
					Vector4.zero);
			GUI.matrix = saved;
		}
	}
}
#endif
