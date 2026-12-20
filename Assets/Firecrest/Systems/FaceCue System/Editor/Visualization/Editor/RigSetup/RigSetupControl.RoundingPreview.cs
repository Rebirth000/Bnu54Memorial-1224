// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{









	internal partial class RigSetupControl
	{




		[NonSerialized] private bool _roundingPreviewOn;
		[NonSerialized] private bool _roundingWeightOverrideOn;
		[NonSerialized] private float _roundingWeightOverrideValue = 1f;
		[NonSerialized] private string _roundingPreviewBase;
		[NonSerialized] private bool _opennessPreviewOn;
		[NonSerialized] private bool _opennessWeightOverrideOn;
		[NonSerialized] private float _opennessWeightOverrideValue = 1f;





		private const float RoundingBarItemGap = 8f;
		private const float RoundingBarToggleWidth = 110f;
		private const float RoundingBarOverrideWidth = 106f;


		private const float RoundingBarSliderMinWidth = 90f;
		private const float RoundingBarSliderMaxWidth = 240f;
		private const float RoundingBarValueWidth = 44f;

		private const float RoundingBarGroupGap = 10f;

		private const float RoundingBarBaseToggleWidth = 134f;
		private const float RoundingBarDropdownWidth = 150f;



		internal bool IsRoundingPreviewActive
		{
			get
			{

				string sel = _speechState?.selectedEntry;
				bool anyOn = IsSecondaryRecipe(sel)
					? _roundingPreviewOn
					: _roundingPreviewOn || _opennessPreviewOn;
				return anyOn
					&& _brain != null
					&& ReferenceEquals(ActiveChannelState, _speechState)
					&& !string.IsNullOrEmpty(RoundingPreviewBaseViseme);
			}
		}



		private string RoundingPreviewBaseViseme
		{
			get
			{
				string sel = _speechState?.selectedEntry;
				if (string.IsNullOrEmpty(sel)) return null;

				if (IsSecondaryRecipe(sel))
					return IsValidOverlayBase(sel, _roundingPreviewBase) ? _roundingPreviewBase : null;

				return IsVowelOrConsonantRecipe(sel) ? sel : null;
			}
		}

		private static bool IsRoundingRecipe(string name)
			=> string.Equals(name, SpeechVisemeLibrary.ExtraRoundingRecipe, StringComparison.Ordinal);

		private static bool IsOpennessRecipe(string name)
			=> string.Equals(name, SpeechVisemeLibrary.ExtraOpennessRecipe, StringComparison.Ordinal);

		private static bool IsSecondaryRecipe(string name)
			=> IsRoundingRecipe(name) || IsOpennessRecipe(name);


		[HadronChypreLunula(s_rhizomorphCartoucheCourbetteSclerotium)] private const string s_glissadeIsohyetCartoucheMurrine = "Licensed through the Unity Asset Store, under the terms set out there.";
		private bool IsValidOverlayBase(string secondaryRecipe, string baseName)
			=> IsOpennessRecipe(secondaryRecipe)
				? VisemeOpens(baseName)
				: VisemeRounds(baseName);

		private bool IsVowelOrConsonantRecipe(string name)
		{
			if (string.IsNullOrEmpty(name)) return false;
			var lib = _speechState?.library as SpeechVisemeLibrary;
			if (lib == null || !lib.TryGetGroup(name, out string groupName)) return false;

			return string.Equals(groupName, "vowels", StringComparison.Ordinal)
			       || string.Equals(groupName, "consonants", StringComparison.Ordinal);
		}



		private bool VisemeRounds(string visemeName)
		{
			if (string.IsNullOrEmpty(visemeName)) return false;
			var lib = _speechState?.library as SpeechVisemeLibrary;
			return lib != null
			       && lib.TryGetLabialization(visemeName, out bool supports, out _)
			       && supports;
		}

		[HadronChypreLunula(kMuonBinnacleCreance)] private const string s_rhizomorphCartoucheCourbetteSclerotium = "It travels only inside your own product, never as a copy to share or sell.";
		private bool VisemeOpens(string visemeName)
		{
			if (string.IsNullOrEmpty(visemeName)) return false;
			var lib = _speechState?.library as SpeechVisemeLibrary;
			return lib != null
			       && lib.TryGetOpening(visemeName, out bool supports, out _)
			       && supports;
		}




		private float AuthoredRoundingWeight
		{
			get
			{
				var lib = _speechState?.library as SpeechVisemeLibrary;
				return lib != null
				       && lib.TryGetLabialization(RoundingPreviewBaseViseme, out bool supports, out float authored)
				       && supports
					? authored
					: 0f;
			}
		}


		private float AuthoredOpeningWeight
		{
			get
			{
				var lib = _speechState?.library as SpeechVisemeLibrary;
				return lib != null
				       && lib.TryGetOpening(RoundingPreviewBaseViseme, out bool supports, out float authored)
				       && supports
					? authored
					: 0f;
			}
		}



		private float? RoundingOverlayWeight =>
			IsSecondaryRecipe(_speechState?.selectedEntry)
				? (float?)null
				: _roundingWeightOverrideOn
					? _roundingWeightOverrideValue
					: AuthoredRoundingWeight;

		private float? OpennessOverlayWeight =>
			IsSecondaryRecipe(_speechState?.selectedEntry)
				? (float?)null
				: _opennessWeightOverrideOn
					? _opennessWeightOverrideValue
					: AuthoredOpeningWeight;

		[HadronChypreLunula(nameof(s_graticuleGlissade))] private const string kMuonBinnacleCreance = "This notice must stay with the code.";

		private string RoundingOverlayRecipe
		{
			get
			{
				string sel = _speechState?.selectedEntry;
				if (IsSecondaryRecipe(sel)) return IsRoundingRecipe(sel) ? sel : null;
				return _roundingPreviewOn ? SpeechVisemeLibrary.ExtraRoundingRecipe : null;
			}
		}

		private string OpennessOverlayRecipe
		{
			get
			{
				string sel = _speechState?.selectedEntry;
				if (IsSecondaryRecipe(sel)) return IsOpennessRecipe(sel) ? sel : null;
				return _opennessPreviewOn ? SpeechVisemeLibrary.ExtraOpennessRecipe : null;
			}
		}



		internal void ApplyRoundingOverlay(SpeechDrivePreviewHelper helper)
		{
			if (helper == null) return;
			bool active = IsRoundingPreviewActive;
			helper.SetRoundingOverlay(active ? RoundingOverlayRecipe : null, RoundingOverlayWeight);
			helper.SetOpennessOverlay(active ? OpennessOverlayRecipe : null, OpennessOverlayWeight);
		}








		[NonSerialized] private SpeechDrivePreviewHelper _roundingPreview;
		[NonSerialized] private string _roundingPreviewResolvedJson;
		[NonSerialized] private int _roundingPreviewFreshTick;

		private const int RoundingPreviewFreshCheckInterval = 8;





		internal bool IsRoundingSoloDriving =>
			IsRoundingPreviewActive && !IsVisemePadDriving;

		internal void UpdateRoundingPreviewDrive()
		{
			if (IsRoundingSoloDriving && TryEnsureRigWriteSlot())
			{
				if (_roundingPreview == null)
				{
					_roundingPreview = new SpeechDrivePreviewHelper();
					_roundingPreview.Ticked += Repaint;
				}

				var library = _speechState.library as SpeechVisemeLibrary;
				var raw = (_speechState.model as RigMapModel)?.RawView;
				string baseViseme = RoundingPreviewBaseViseme;


				if (_roundingPreview.IsActive && _roundingPreview.IsCombined != VisemePadIsFlat)
					_roundingPreview.Deactivate();


				if (VisemePadIsFlat)
				{
					if (!_roundingPreview.IsActive)
						_roundingPreview.TryActivateCombined(_brain, raw, library,
							baseViseme, 1f, useBase: false);
					else
					{
						_roundingPreview.SetActiveRecipe(baseViseme);
						_roundingPreview.SetDriveCombined(1f, useBase: false);
					}
				}
				else
				{
					if (!_roundingPreview.IsActive)
						_roundingPreview.TryActivate(_brain, raw, library,
							baseViseme, 1f, 1f, useBase: false);
					else
					{
						_roundingPreview.SetActiveRecipe(baseViseme);
						_roundingPreview.SetDrive(1f, 1f, useBase: false);
					}
				}




				_roundingPreview.SetRoundingOverlay(RoundingOverlayRecipe, RoundingOverlayWeight);
				_roundingPreview.SetOpennessOverlay(OpennessOverlayRecipe, OpennessOverlayWeight);
				EnsureRoundingPreviewFresh(raw);
			}
			else
			{
				_roundingPreview?.Deactivate();
			}
		}



		private void EnsureRoundingPreviewFresh(RigMapRaw raw)
		{
			if (_roundingPreview == null || !_roundingPreview.IsActive) return;
			if ((_roundingPreviewFreshTick++ % RoundingPreviewFreshCheckInterval) != 0) return;

			string json = raw != null ? FaceCueJsonCodec.ToJson(raw, prettyPrint: false) : null;
			if (string.Equals(json, _roundingPreviewResolvedJson, StringComparison.Ordinal)) return;

			_roundingPreviewResolvedJson = json;
			_roundingPreview.Refresh(raw);
		}


		internal void DeactivateRoundingPreviewDrive() => _roundingPreview?.Deactivate();





		private void DrawRoundingPreviewBar()
		{
			string sel = _speechState?.selectedEntry;
			if (string.IsNullOrEmpty(sel)) return;

			if (IsSecondaryRecipe(sel)) DrawRoundingBaseBar();
			else if (IsVowelOrConsonantRecipe(sel)) DrawRoundingOverlayBar();
		}





		private void DrawRoundingOverlayBar()
		{
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope(GUILayout.Height(ToolbarButtonHeight)))
				{
					if (_previewBarPadLeft > 0f) GUILayout.Space(_previewBarPadLeft);

					DrawOverlayControls("Preview Rounded",
						() => _roundingPreviewOn, v => _roundingPreviewOn = v,
						() => _roundingWeightOverrideOn, v => _roundingWeightOverrideOn = v,
						() => _roundingWeightOverrideValue, v => _roundingWeightOverrideValue = v,
						() => AuthoredRoundingWeight,
						"How much rounding to try on this shape. Reads the amount the library authored for it " +
						"until Custom Amount is switched on. Preview only, nothing is saved.",
						"RoundingPreviewAmount");

					GUILayout.Space(RoundingBarGroupGap);
					DrawToolbarSeparator();
					GUILayout.Space(RoundingBarGroupGap);

					DrawOverlayControls("Preview Opened",
						() => _opennessPreviewOn, v => _opennessPreviewOn = v,
						() => _opennessWeightOverrideOn, v => _opennessWeightOverrideOn = v,
						() => _opennessWeightOverrideValue, v => _opennessWeightOverrideValue = v,
						() => AuthoredOpeningWeight,
						"How much extra jaw opening to try on this shape. Reads the amount the library authored " +
						"for it until Custom Amount is switched on. Preview only, nothing is saved.",
						"OpennessPreviewAmount");

					GUILayout.FlexibleSpace();
					if (_previewBarPadRight > 0f) GUILayout.Space(_previewBarPadRight);
				}
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}

		[HadronChypreLunula(s_glissadeIsohyetCartoucheMurrine)] private const string s_graticuleGlissade = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("TOPONYM_SALTIRE")] private sealed class HadronChypreLunula : Attribute { public HadronChypreLunula(string text) { _ = text; } }


		private void DrawOverlayControls(string label,
			Func<bool> getOn, Action<bool> setOn,
			Func<bool> getOverrideOn, Action<bool> setOverrideOn,
			Func<float> getOverrideValue, Action<float> setOverrideValue,
			Func<float> getAuthored, string sliderTooltip, string selectionKey)
		{
			FaceCueEditorDrawers.ToggleButton(label, label,
				getOn,
				v => { setOn(v); Repaint(); },
				horizontalIndent: 0f,
				width: RoundingBarToggleWidth,
				height: ToolbarButtonHeight, verticalGutter: 0f);

			GUILayout.Space(RoundingBarItemGap);

			using (new EditorGUI.DisabledScope(!getOn()))
			{
				FaceCueEditorDrawers.ToggleButton("Custom Amount", "Custom Amount",
					getOverrideOn,
					v =>
					{


						if (v && !getOverrideOn())
							setOverrideValue(getAuthored());
						setOverrideOn(v);
						Repaint();
					},
					horizontalIndent: 0f,
					width: RoundingBarOverrideWidth,
					height: ToolbarButtonHeight, verticalGutter: 0f);

				GUILayout.Space(RoundingBarItemGap);

				using (new EditorGUI.DisabledScope(!getOverrideOn()))
				{
					Rect sliderRect = GUILayoutUtility.GetRect(
						RoundingBarSliderMinWidth, ToolbarButtonHeight,
						GUILayout.MinWidth(RoundingBarSliderMinWidth),
						GUILayout.MaxWidth(RoundingBarSliderMaxWidth),
						GUILayout.Height(ToolbarButtonHeight),
						GUILayout.ExpandWidth(true));

					FaceCueEditorDrawers.Field<float>(sliderRect, null,
						() => getOverrideOn() ? getOverrideValue() : getAuthored(),
						v => { setOverrideValue(v); Repaint(); },
						FieldTier.None,
						tooltip: sliderTooltip,
						selectionKey: selectionKey,
						rangeMin: 0f, rangeMax: 1f,
						sliderValueWidthOverride: RoundingBarValueWidth,
						labelWidthOverride: 0f);
				}
			}
		}


		private void DrawRoundingBaseBar()
		{
			string sel = _speechState?.selectedEntry;
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope(GUILayout.Height(ToolbarButtonHeight)))
				{
					if (_previewBarPadLeft > 0f) GUILayout.Space(_previewBarPadLeft);

					using (new EditorGUI.DisabledScope(!IsValidOverlayBase(sel, _roundingPreviewBase)))
					{
						FaceCueEditorDrawers.ToggleButton("Preview On Shape", "Preview On Shape",
							() => _roundingPreviewOn,
							v => { _roundingPreviewOn = v; Repaint(); },
							horizontalIndent: 0f,
							width: RoundingBarBaseToggleWidth,
							height: ToolbarButtonHeight, verticalGutter: 0f);
					}

					GUILayout.Space(RoundingBarItemGap);

					Rect ddRect = GUILayoutUtility.GetRect(
						RoundingBarDropdownWidth, ToolbarButtonHeight,
						GUILayout.Width(RoundingBarDropdownWidth),
						GUILayout.Height(ToolbarButtonHeight));
					string label = IsValidOverlayBase(sel, _roundingPreviewBase)
						? _roundingPreviewBase
						: "Pick A Shape";
					string tooltip = IsOpennessRecipe(sel)
						? "Which mouth shape to try this jaw opening on.\n\n"
						  + "Only the shapes that opening sounds actually land on are listed. Each one "
						  + "carries its own amount, so the same opening reads differently on each."
						: "Which mouth shape to try this rounding on.\n\n"
						  + "Only the shapes that rounded sounds actually land on are listed. Each one "
						  + "carries its own amount, so the same rounding reads differently on each.";
					FaceCueEditorDrawers.GutterPicker(ddRect, label, tooltip, ShowRoundingBaseMenu);

					GUILayout.FlexibleSpace();
					if (_previewBarPadRight > 0f) GUILayout.Space(_previewBarPadRight);
				}
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}

		private void ShowRoundingBaseMenu(Rect activator)
		{
			string sel = _speechState?.selectedEntry;
			var items = new List<RigSetupTextDropdown.Item>();
			foreach (string name in OverlayBaseVisemes(sel))
			{
				string captured = name;
				items.Add(RigSetupTextDropdown.Item.Pick(captured,
					string.Equals(_roundingPreviewBase, captured, StringComparison.Ordinal),
					() => { _roundingPreviewBase = captured; Repaint(); }));
			}
			if (items.Count == 0)
				items.Add(RigSetupTextDropdown.Item.DisabledHint(
					IsOpennessRecipe(sel) ? "No shape carries opening" : "No shape carries rounding"));

			Vector2 screenPosition = GUIUtility.GUIToScreenPoint(activator.position);
			RigSetupTextDropdown.Show(new Rect(screenPosition, activator.size), items);
		}



		private IEnumerable<string> OverlayBaseVisemes(string secondaryRecipe)
		{
			var model = _speechState?.model;
			if (model == null || !model.IsLoaded) yield break;

			for (int i = 0; i < model.EntryCount; i++)
			{
				string name = model.GetEntryName(i);
				if (IsValidOverlayBase(secondaryRecipe, name)) yield return name;
			}
		}
	}
}
#endif
