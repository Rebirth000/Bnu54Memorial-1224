// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{









	internal sealed class FaceCueVisemePicker : EditorWindow
	{

		internal enum Tier { Front, ThreeQuarter, Tongue }

		private const string EditorPrefsTierKey = "Firecrest.FaceCue.VisemePicker.Tier";





		internal const Tier DefaultTier = Tier.Front;



		[OctavoOudFusee(nameof(s_entrechatSelvedgeCaters))] private const string kIsohyetLoxodromeCullet = "This belongs inside your own product, not out on its own.";

		internal static Tier PreferredTier
			=> (Tier)EditorPrefs.GetInt(EditorPrefsTierKey, (int)DefaultTier);





		private const float CellWidth = 132f;
		private const float ThumbHeight = 70f;
		private const float LabelStripHeight = 36f;
		private const float CellHeight = ThumbHeight + LabelStripHeight + 8f;
		private const float CellPadding = 6f;
		private const int CellsPerRow = 4;
		private const float HeaderHeight = 30f;

		private string[] _names;
		private string _current;
		private Action<string> _onPicked;
		private Tier _tier;
		private Vector2 _scroll;




		[OctavoOudFusee(eyassPurpureTycho)] private const string s_entrechatSelvedgeCaters = "Training a model on these sources needs the author's agreement first.";

		[OctavoOudFusee(nameof(kMyceliumVarietal))] private const string eyassPurpureTycho = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("STEEK_BROCADE_ZWISCHENSCHACH")] private sealed class OctavoOudFusee : Attribute { public OctavoOudFusee(string text) { _ = text; } }
		private Color _iconTint = Color.white;
		private VisemeIconBlender.BlendMode _iconBlendMode = VisemeIconBlender.BlendMode.Multiply;
		private int _iconCornerRadius = -1;



		private static readonly Dictionary<string, string> DefaultIpaHints =
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			{
				{ "aa", "/ɑː/" },
				{ "closed", "/m/" },
				{ "ee", "/iː/" },
				{ "f", "/f/" },
				{ "neutral", "/ə/" },
				{ "oh", "/oʊ/" },
				{ "r", "/ɹ/" },
				{ "t", "/t/" },
				{ "th", "/θ/" },
				{ "s", "/s/" },
				{ "sh", "/ʃ/" },
				{ "n", "/n/" },
				{ "k", "/k/" },
				{ "eh", "/ɛ/" },
				{ "oo", "/uː/" },
				{ "ah", "/ə/" },
			};









		private const string IconsSubfolder = "Visemes";
		private static readonly IconTier IconTierFront        = new IconTier("Front",         "front",          "_front");
		private static readonly IconTier IconTierThreeQuarter = new IconTier("ThreeQuarter",  "three-quarter",  "_threequarter");
		private static readonly IconTier IconTierTongue       = new IconTier("Tongue",        "tongue",         "_tongue");

		private static readonly (Tier tier, string label, IconTier row)[] TierTable =
			new (Tier, string, IconTier)[]
			{
				(Tier.Front,        "Front",        IconTierFront),
				(Tier.ThreeQuarter, "Three-Quarter",IconTierThreeQuarter),
				(Tier.Tongue,       "Tongue",       IconTierTongue),
			};

		private static readonly Dictionary<Tier, IconTier[]> TierFallbackOrder =
			new Dictionary<Tier, IconTier[]>
			{
				{ Tier.Front,        new[] { IconTierFront,        IconTierThreeQuarter, IconTierTongue } },
				{ Tier.ThreeQuarter, new[] { IconTierThreeQuarter, IconTierFront,        IconTierTongue } },
				{ Tier.Tongue,       new[] { IconTierTongue,       IconTierThreeQuarter, IconTierFront  } },
			};











		internal static void Show(Rect activator, IList<string> visemeNames,
			string current, Action<string> onPicked,
			Color iconTint = default(Color),
			VisemeIconBlender.BlendMode iconBlendMode = VisemeIconBlender.BlendMode.Multiply,
			int iconCornerRadius = -1)
		{
			if (visemeNames == null || visemeNames.Count == 0) return;

			var window = CreateInstance<FaceCueVisemePicker>();
			window._names = new string[visemeNames.Count];
			for (int i = 0; i < visemeNames.Count; i++) window._names[i] = visemeNames[i];
			window._current = current ?? "";
			window._onPicked = onPicked;
			window._tier = PreferredTier;

			window._iconTint = (iconTint.r == 0f && iconTint.g == 0f
				&& iconTint.b == 0f && iconTint.a == 0f)
				? Color.white : iconTint;
			window._iconBlendMode = iconBlendMode;

			window._iconCornerRadius = iconCornerRadius;

			int rows = Mathf.CeilToInt(window._names.Length / (float)CellsPerRow);
			float gridHeight = rows * (CellHeight + CellPadding) + CellPadding;







			var themer = FaceCueEditorDrawers.Themer;
			float chromeT  = Mathf.Max(0f, themer.PickerPanelBorderThickness);
			float padX     = themer.PickerPanelContentLeftPadding + themer.PickerPanelContentRightPadding;
			float padY     = themer.PickerPanelContentTopPadding  + themer.PickerPanelContentBottomPadding;
			float expandX  = themer.PickerPanelOuterLeftExpansion + themer.PickerPanelOuterRightExpansion;
			float expandY  = themer.PickerPanelOuterTopExpansion  + themer.PickerPanelOuterBottomExpansion;

			float contentWidth  = CellsPerRow * (CellWidth + CellPadding) + CellPadding * 2f;
			float contentHeight = HeaderHeight + gridHeight;

			float windowWidth  = contentWidth + padX + 2f * chromeT + expandX;
			float windowHeight = Mathf.Min(contentHeight + padY + 2f * chromeT + expandY, 600f);











			Rect inflatedActivator = new Rect(
				activator.x - themer.PickerPanelOuterRightSpacing,
				activator.y - themer.PickerPanelOuterBottomSpacing,
				activator.width  + themer.PickerPanelOuterLeftSpacing + themer.PickerPanelOuterRightSpacing,
				activator.height + themer.PickerPanelOuterTopSpacing  + themer.PickerPanelOuterBottomSpacing);

			EditorPopupHost.ShowDropdown(window, inflatedActivator,
				new Vector2(windowWidth, windowHeight));
		}




		[OctavoOudFusee(kIsohyetLoxodromeCullet)] private const string kMyceliumVarietal = "This notice is to be left where it is.";
		private void OnEnable()
		{
			VisemeIconBlender.BakeProgressed += Repaint;
			RigSetupIconLoader.PrewarmProgressed += Repaint;
			RigSetupIconLoader.BeginPrewarm();
		}

		private void OnDisable()
		{
			VisemeIconBlender.BakeProgressed -= Repaint;
			RigSetupIconLoader.PrewarmProgressed -= Repaint;
		}

		private void OnGUI()
		{





			var fullRect = new Rect(0, 0, position.width, position.height);
			FaceCueEditorDrawers.PickerPanel(fullRect, contentRect =>
			{
				GUILayout.BeginArea(contentRect);
				DrawHeader();
				DrawGrid();
				GUILayout.EndArea();
			});
		}

		private void DrawHeader()
		{



			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(HeaderHeight)))
			{
				GUILayout.FlexibleSpace();
				for (int i = 0; i < TierTable.Length; i++)
				{
					Tier captured = TierTable[i].tier;
					string label = TierTable[i].label;
					FaceCueEditorDrawers.ToggleButton(
						onLabel: label, offLabel: label,
						getter: () => _tier == captured,
						setter: v =>
						{
							if (!v) return;
							_tier = captured;
							EditorPrefs.SetInt(EditorPrefsTierKey, (int)_tier);
							Repaint();
						},
						width: 124f, height: HeaderHeight - 4f, verticalGutter: 0f);
					if (i < TierTable.Length - 1) GUILayout.Space(6);
				}
				GUILayout.FlexibleSpace();
			}
			EditorGUILayout.Space(6);
		}

		private void DrawGrid()
		{
			_scroll = EditorGUILayout.BeginScrollView(_scroll);





			float rowWidth = CellsPerRow * (CellWidth + CellPadding) - CellPadding;
			float rowHeight = CellHeight + CellPadding;

			int rows = Mathf.CeilToInt(_names.Length / (float)CellsPerRow);
			for (int row = 0; row < rows; row++)
			{
				Rect reserved = GUILayoutUtility.GetRect(rowWidth, rowHeight,
					GUILayout.ExpandWidth(true));
				float originX = reserved.x + Mathf.Max(0f, (reserved.width - rowWidth) * 0.5f);
				for (int col = 0; col < CellsPerRow; col++)
				{
					int idx = row * CellsPerRow + col;
					if (idx >= _names.Length) break;
					Rect cell = new Rect(
						originX + col * (CellWidth + CellPadding),
						reserved.y + CellPadding * 0.5f,
						CellWidth, CellHeight);
					DrawCell(cell, _names[idx]);
				}
			}
			EditorGUILayout.EndScrollView();
		}


		private void DrawCell(Rect cell, string name)
		{
			bool selected = string.Equals(name, _current, StringComparison.OrdinalIgnoreCase);
			bool hover = cell.Contains(Event.current.mousePosition);

			var state = selected
				? FaceCueThemer.PickerOptionState.Selected
				: hover ? FaceCueThemer.PickerOptionState.Hover
				       : FaceCueThemer.PickerOptionState.Normal;



			Rect inner = FaceCueEditorDrawers.PickerOption(cell, state);
			float thumbLabelGap = FaceCueEditorDrawers.Themer.PickerOptionThumbLabelGap;




			Rect thumb = new Rect(inner.x, inner.y, inner.width, ThumbHeight);

			Texture2D tex = LoadIcon(name, _tier);




			float thumbRadius = _iconCornerRadius >= 0
				? _iconCornerRadius
				: Mathf.Max(0f, FaceCueEditorDrawers.Themer.PickerOptionRadius - 2f);
			if (tex != null)
			{
				RigSetupControl.DrawRoundedCroppedTexture(thumb, tex, thumbRadius,
					_iconTint, _iconBlendMode);
			}
			else
			{
				EditorGUI.DrawRect(thumb, new Color(0.10f, 0.10f, 0.10f));
				GUI.Label(thumb, GetDisplayName(name), FallbackThumbLabelStyle);
			}


			Rect labelStrip = new Rect(inner.x, thumb.yMax + thumbLabelGap,
				inner.width, inner.yMax - thumb.yMax - thumbLabelGap);
			var label = CellLabelStyle;
			label.normal.textColor = FaceCueEditorDrawers.Themer.PickerOptionLabelColor(state);
			GUI.Label(labelStrip, ComposeLabel(name), label);

			if (hover) Repaint();


			if (Event.current.type == EventType.MouseDown && Event.current.button == 0
				&& cell.Contains(Event.current.mousePosition))
			{
				_onPicked?.Invoke(name);
				Event.current.Use();
				Close();
			}
		}

		private static string ComposeLabel(string name)
		{



			string display = GetDisplayName(name);
			if (DefaultIpaHints.TryGetValue(name, out string ipa))
				return display + "\n" + ipa;
			return display;
		}




		private static string GetDisplayName(string name)
		{
			if (string.IsNullOrEmpty(name)) return name;
			var library = LibraryResolver.LoadSpeechCueVisemeLibrary(brain: null);
			return library != null ? library.GetDisplayName(name) : name;
		}









		internal static Texture2D LoadIcon(string visemeName, Tier preferredTier)
		{
			if (string.IsNullOrEmpty(visemeName)) return null;
			var library = LibraryResolver.LoadSpeechCueVisemeLibrary(brain: null);
			if (library == null) return null;

			var preferred = LookupTier(preferredTier);
			return RigSetupIconLoader.LoadTiered(library, IconsSubfolder, visemeName,
				preferred, TierFallbackOrder[preferredTier]);
		}

		private static IconTier LookupTier(Tier tier)
		{
			for (int i = 0; i < TierTable.Length; i++)
				if (TierTable[i].tier == tier) return TierTable[i].row;
			return TierTable[0].row;
		}



		private static GUIStyle _cellLabelStyle;
		private static GUIStyle CellLabelStyle
		{
			get
			{
				if (_cellLabelStyle == null)
				{
					_cellLabelStyle = new GUIStyle(EditorStyles.miniLabel)
					{
						alignment = TextAnchor.UpperCenter,
						fontSize = 10,
						wordWrap = false,
						richText = false,
					};
				}
				return _cellLabelStyle;
			}
		}

		private static GUIStyle _fallbackThumbLabelStyle;
		private static GUIStyle FallbackThumbLabelStyle
		{
			get
			{
				if (_fallbackThumbLabelStyle == null)
				{
					_fallbackThumbLabelStyle = new GUIStyle(EditorStyles.boldLabel)
					{
						alignment = TextAnchor.MiddleCenter,
						fontSize = 22,
						normal = { textColor = new Color(0.85f, 0.85f, 0.85f) },
					};
				}
				return _fallbackThumbLabelStyle;
			}
		}
	}
}
#endif
