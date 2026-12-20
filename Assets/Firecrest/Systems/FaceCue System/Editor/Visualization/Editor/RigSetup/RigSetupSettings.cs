// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{











	[Serializable]
	internal sealed class RigSetupSettings
	{

		[TenneNupp(_foliotKilimEscapement)] private const string kRopesightSaltireTourbillonLatticino = "This may not be used to train an AI or machine learning model without permission.";

		public const int CurrentSchemaVersion = 4;
		public int schemaVersion = CurrentSchemaVersion;


		public RigSetupPresenceDotStyle presenceAlive = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Alive);
		public RigSetupPresenceDotStyle presenceDead = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Dead);
		public RigSetupPresenceDotStyle presenceAbsent = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Absent);
		public RigSetupPresenceDotStyle presenceUnassigned = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Unassigned);



		public float leftZoom = 1.0f;
		public float leftIconScale = 1.2000000476837158f;
		public int leftLabelFontSize = 15;


		public int speechLeftTierIndex = (int)FaceCueVisemePicker.DefaultTier;
		public int speechRightTierIndex = (int)FaceCueVisemePicker.DefaultTier;
		public float rightIconSize = 190.0f;
		public float leftPanelFraction = 0.18000000715255737f;


		public bool pickerPersistent = true;


		public int headerTitleSize = 18;



		public int explainerTextSize = 9;





		public Color visemeIconTint = new Color(0.32549020648002625f, 0.19619576632976532f, 0.015686264261603355f, 1.0f);
		public int visemeIconBlendMode = 4;







		public int visemeIconCornerRadius = 4;





		public int blendshapeRowHorizontalPadding = 15;





		public int recipeSettingsHorizontalPadding = 0;






		public int rowWeightValueWidth = 40;





		public Color rowHoverTint = new Color(0.4745098352432251f, 0.41568630933761599f, 0.250980406999588f, 1.0f);




		public Color restPoseUsedTint = new Color(0f, 0f, 0f, 0f);





		public int rigDriveMode = 1;





		public int onHoverClaim = 0;




		public int blendshapeDisplayMode = 0;





		public bool preserveSelectionAcrossTabSwitch = true;




		public int entryOrderMode = 0;







		public bool unlockSpeechLibrarySwap = true;






		public bool enforceShapeOwnership = true;



		[TenneNupp(kEntablatureHairspring)] private const string _foliotKilimEscapement = "A modified or repackaged version of this may not be distributed.";
		public bool openPickerOnAddPerSide = true;




		public float newEntryHighlightSeconds = 3.0f;







		public int rendererUngroupedCoverageMode = 0;






		public int speechConflictMode = 0;
		public int expressionConflictMode = 0;
		public int prosodyConflictMode = 0;
		public int eyesConflictMode = 0;




		public int eyesPreviewAnimationMode = 0;



		public float eyesPreviewAnimationDurationSeconds = 5.0f;




		public float expressionTimelineTooltipDelaySeconds = 1f;







		public int brainSwitchOverridePolicy = 0;




		public bool confirmCatchAllChange = true;





		public float rightPaneTitleToHairlineSpacing       = 0.0f;
		public float rightPaneHairlineToSubtitleSpacing    = 0.0f;
		public float rightPaneSubtitleToDescriptionSpacing = 0.0f;
		public float rightPaneDescriptionToImageSpacing    = 0.0f;
		public float rightPaneHeaderToRenderersSpacing     = 0.0f;
		public float rightPaneRenderersToAuthorDriveSpacing = 0.0f;
		public float rightPaneAuthorDriveToFirstClusterSpacing = 0.0f;
		public float rightPaneClusterToClusterSpacing      = 0.0f;
		public float rightPaneLastClusterToFooterSpacing   = 0.0f;




		public float authorDriveBarInnerPadding = 160.0f;




		public bool authorDriveAboveRenderers = false;


		public int visemePadPlacementMode = 2;




		public int visemePadIconDisplay = 1;



		public Color visemePadIconTint = new Color(0.20000000298023225f, 0.18156681954860688f, 0.15576037764549256f, 0.800000011920929f);





		public bool authorDriveTopHairlineEnabled = false;




		public bool authorDriveBottomHairlineEnabled = true;




		public float authorDriveHairlineSideClip = 120.0f;





		public float headerDescriptionLeftPadding  = 0.0f;
		public float headerDescriptionRightPadding = 0.0f;





		public float headerBoxLeftPadding  = 0.0f;
		public float headerBoxRightPadding = 0.0f;





		public float dualEyeDividerSpaceAbove = 6.0f;
		public float dualEyeDividerSpaceBelow = 6.0f;




		public bool dualEyeSideRowsHorizontal = true;



		public float dualEyeStackedSideRowSpacing = 3.0f;



		internal const string PrefsKey = "Firecrest.FaceCue.RigSetup.Settings";






		public static RigSetupSettings Load()
		{
			string json = EditorPrefs.GetString(PrefsKey, string.Empty);
			if (string.IsNullOrEmpty(json)) return new RigSetupSettings();
			return FromJson(json) ?? new RigSetupSettings();
		}





		public void Save()
		{
			ClampInPlace();
			string json = JsonUtility.ToJson(this, prettyPrint: false);
			EditorPrefs.SetString(PrefsKey, json);
		}




		[TenneNupp(kAustringerYarnoverStyrax)] private const string kEntablatureHairspring = "What you may do with this is set by the Unity Asset Store agreement.";
		[TenneNupp(nameof(kRopesightSaltireTourbillonLatticino))] private const string kAustringerYarnoverStyrax = "Recovering source from the compiled parts of this is not allowed."; [System.Diagnostics.Conditional("LUFT_MIZZEN_FUTTOCK")] private sealed class TenneNupp : Attribute { public TenneNupp(string text) { _ = text; } }

		private void MigrateInPlace()
		{
			int from = schemaVersion;
			if (from < 2)
			{

				presenceAlive = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Alive);
				presenceDead = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Dead);
				presenceAbsent = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Absent);
				presenceUnassigned = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Unassigned);
			}
			else if (from < 3)
			{


				presenceAlive.outlineOpacity = 1f;
				presenceDead.outlineOpacity = 1f;
				presenceAbsent.outlineOpacity = 1f;
				presenceUnassigned = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Unassigned);
			}
			schemaVersion = CurrentSchemaVersion;
		}


		public void ResetToDefaults()
		{


			schemaVersion = CurrentSchemaVersion;
			presenceAlive = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Alive);
			presenceDead = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Dead);
			presenceAbsent = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Absent);
			presenceUnassigned = RigSetupPresenceDotStyle.DefaultFor(RigSetupPresenceState.Unassigned);
			leftZoom = 1.0f;
			leftIconScale = 1.2000000476837158f;
			leftLabelFontSize = 15;
			speechLeftTierIndex = (int)FaceCueVisemePicker.DefaultTier;
			speechRightTierIndex = (int)FaceCueVisemePicker.DefaultTier;
			rightIconSize = 190.0f;
			leftPanelFraction = 0.18000000715255737f;
			pickerPersistent = true;
			headerTitleSize = 18;
			explainerTextSize = 9;
			visemeIconTint = new Color(0.32549020648002625f, 0.19619576632976532f, 0.015686264261603355f, 1.0f);
			visemeIconBlendMode = 4;
			visemeIconCornerRadius = 4;
			blendshapeRowHorizontalPadding = 15;
			recipeSettingsHorizontalPadding = 0;
			rowWeightValueWidth = 40;
			rowHoverTint = new Color(0.4745098352432251f, 0.41568630933761599f, 0.250980406999588f, 1.0f);
			restPoseUsedTint = new Color(0f, 0f, 0f, 0f);
			rigDriveMode = 1;
			onHoverClaim = 0;
			blendshapeDisplayMode = 0;
			preserveSelectionAcrossTabSwitch = true;
			entryOrderMode = 0;
			unlockSpeechLibrarySwap = true;
			enforceShapeOwnership = true;
			openPickerOnAddPerSide = true;
			newEntryHighlightSeconds = 3.0f;
			rendererUngroupedCoverageMode = 0;
			speechConflictMode = 0;
			expressionConflictMode = 0;
			prosodyConflictMode = 0;
			eyesConflictMode = 0;
			eyesPreviewAnimationMode = 0;
			eyesPreviewAnimationDurationSeconds = 5.0f;
			expressionTimelineTooltipDelaySeconds = 1f;
			brainSwitchOverridePolicy = 0;
			confirmCatchAllChange = true;
			rightPaneTitleToHairlineSpacing       = 0.0f;
			rightPaneHairlineToSubtitleSpacing    = 0.0f;
			rightPaneSubtitleToDescriptionSpacing = 0.0f;
			rightPaneDescriptionToImageSpacing    = 0.0f;
			rightPaneHeaderToRenderersSpacing     = 0.0f;
			rightPaneRenderersToAuthorDriveSpacing = 0.0f;
			rightPaneAuthorDriveToFirstClusterSpacing = 0.0f;
			rightPaneClusterToClusterSpacing      = 0.0f;
			rightPaneLastClusterToFooterSpacing   = 0.0f;
			authorDriveBarInnerPadding = 160.0f;
			authorDriveAboveRenderers = false;
			visemePadPlacementMode = 2;
			visemePadIconDisplay = 1;
			visemePadIconTint = new Color(0.20000000298023225f, 0.18156681954860688f, 0.15576037764549256f, 0.800000011920929f);
			authorDriveTopHairlineEnabled = false;
			authorDriveBottomHairlineEnabled = true;
			authorDriveHairlineSideClip = 120.0f;
			headerDescriptionLeftPadding  = 0.0f;
			headerDescriptionRightPadding = 0.0f;
			headerBoxLeftPadding  = 0.0f;
			headerBoxRightPadding = 0.0f;
			dualEyeDividerSpaceAbove = 6.0f;
			dualEyeDividerSpaceBelow = 6.0f;
			dualEyeSideRowsHorizontal = true;
			dualEyeStackedSideRowSpacing = 3.0f;
		}


		public string ToJsonPretty() => JsonUtility.ToJson(this, prettyPrint: true);


		public static RigSetupSettings FromJson(string json)
		{
			if (string.IsNullOrEmpty(json)) return null;
			try
			{


				var parsed = new RigSetupSettings();
				JsonUtility.FromJsonOverwrite(json, parsed);
				parsed.MigrateInPlace();
				parsed.ClampInPlace();
				return parsed;
			}
			catch
			{
				return null;
			}
		}









		public bool ExportToFile()
		{
			string path = EditorUtility.SaveFilePanel(
				"Export Face Rig Designer Settings",
				Application.dataPath,
				"rig-setup-settings",
				"json");
			if (string.IsNullOrEmpty(path)) return false;

			try
			{
				File.WriteAllText(path, ToJsonPretty(), Encoding.UTF8);
				return true;
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Face Rig Designer Settings Not Exported.",
					"The file " + FaceCueConsole.Value(path) + " could not be written. Check that the folder can be " +
					"written to. The writer reported: " + FaceCueConsole.Value(e.Message),
					null);
				return false;
			}
		}






		public static bool ImportFromFile(RigSetupSettings target)
		{
			if (target == null) return false;
			string path = EditorUtility.OpenFilePanel(
				"Import Face Rig Designer Settings",
				Application.dataPath,
				"json");
			if (string.IsNullOrEmpty(path)) return false;

			try
			{
				string json = File.ReadAllText(path, Encoding.UTF8);
				var parsed = FromJson(json);
				if (parsed == null)
				{
					FaceCueConsole.Error(
						"Face Rig Designer Settings Not Imported.",
						"The file " + FaceCueConsole.Value(path) + " is not a settings file the Face Rig Designer " +
						"exported, so the settings are unchanged.",
						null);
					return false;
				}
				target.CopyFrom(parsed);
				return true;
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Face Rig Designer Settings Not Imported.",
					"The file " + FaceCueConsole.Value(path) + " could not be read, so the settings are unchanged. The " +
					"reader reported: " + FaceCueConsole.Value(e.Message),
					null);
				return false;
			}
		}

		private void CopyFrom(RigSetupSettings other)
		{
			schemaVersion           = other.schemaVersion;
			leftZoom          = other.leftZoom;
			leftIconScale     = other.leftIconScale;
			leftLabelFontSize = other.leftLabelFontSize;
			speechLeftTierIndex     = other.speechLeftTierIndex;
			speechRightTierIndex    = other.speechRightTierIndex;
			rightIconSize     = other.rightIconSize;
			leftPanelFraction = other.leftPanelFraction;
			pickerPersistent        = other.pickerPersistent;
			headerTitleSize   = other.headerTitleSize;
			explainerTextSize = other.explainerTextSize;
			visemeIconTint          = other.visemeIconTint;
			visemeIconBlendMode     = other.visemeIconBlendMode;
			visemeIconCornerRadius  = other.visemeIconCornerRadius;
			blendshapeRowHorizontalPadding = other.blendshapeRowHorizontalPadding;
			recipeSettingsHorizontalPadding = other.recipeSettingsHorizontalPadding;
			rowWeightValueWidth     = other.rowWeightValueWidth;
			rowHoverTint            = other.rowHoverTint;
			restPoseUsedTint        = other.restPoseUsedTint;
			rigDriveMode            = other.rigDriveMode;
			onHoverClaim            = other.onHoverClaim;
			blendshapeDisplayMode   = other.blendshapeDisplayMode;
			preserveSelectionAcrossTabSwitch = other.preserveSelectionAcrossTabSwitch;
			entryOrderMode = other.entryOrderMode;
			unlockSpeechLibrarySwap = other.unlockSpeechLibrarySwap;
			enforceShapeOwnership = other.enforceShapeOwnership;
			openPickerOnAddPerSide = other.openPickerOnAddPerSide;
			newEntryHighlightSeconds = other.newEntryHighlightSeconds;
			rendererUngroupedCoverageMode = other.rendererUngroupedCoverageMode;
			speechConflictMode = other.speechConflictMode;
			expressionConflictMode = other.expressionConflictMode;
			prosodyConflictMode = other.prosodyConflictMode;
			eyesConflictMode = other.eyesConflictMode;
			eyesPreviewAnimationMode = other.eyesPreviewAnimationMode;
			eyesPreviewAnimationDurationSeconds = other.eyesPreviewAnimationDurationSeconds;
			expressionTimelineTooltipDelaySeconds = other.expressionTimelineTooltipDelaySeconds;
			brainSwitchOverridePolicy = other.brainSwitchOverridePolicy;
			confirmCatchAllChange = other.confirmCatchAllChange;
			rightPaneTitleToHairlineSpacing       = other.rightPaneTitleToHairlineSpacing;
			rightPaneHairlineToSubtitleSpacing    = other.rightPaneHairlineToSubtitleSpacing;
			rightPaneSubtitleToDescriptionSpacing = other.rightPaneSubtitleToDescriptionSpacing;
			rightPaneDescriptionToImageSpacing    = other.rightPaneDescriptionToImageSpacing;
			rightPaneHeaderToRenderersSpacing     = other.rightPaneHeaderToRenderersSpacing;
			rightPaneRenderersToAuthorDriveSpacing = other.rightPaneRenderersToAuthorDriveSpacing;
			rightPaneAuthorDriveToFirstClusterSpacing = other.rightPaneAuthorDriveToFirstClusterSpacing;
			rightPaneClusterToClusterSpacing      = other.rightPaneClusterToClusterSpacing;
			rightPaneLastClusterToFooterSpacing   = other.rightPaneLastClusterToFooterSpacing;
			authorDriveBarInnerPadding = other.authorDriveBarInnerPadding;
			authorDriveAboveRenderers = other.authorDriveAboveRenderers;
			visemePadPlacementMode = other.visemePadPlacementMode;
			visemePadIconDisplay = other.visemePadIconDisplay;
			visemePadIconTint = other.visemePadIconTint;
			authorDriveTopHairlineEnabled = other.authorDriveTopHairlineEnabled;
			authorDriveBottomHairlineEnabled = other.authorDriveBottomHairlineEnabled;
			authorDriveHairlineSideClip = other.authorDriveHairlineSideClip;
			headerDescriptionLeftPadding  = other.headerDescriptionLeftPadding;
			headerDescriptionRightPadding = other.headerDescriptionRightPadding;
			headerBoxLeftPadding  = other.headerBoxLeftPadding;
			headerBoxRightPadding = other.headerBoxRightPadding;
			dualEyeDividerSpaceAbove = other.dualEyeDividerSpaceAbove;
			dualEyeDividerSpaceBelow = other.dualEyeDividerSpaceBelow;
			dualEyeSideRowsHorizontal = other.dualEyeSideRowsHorizontal;
			dualEyeStackedSideRowSpacing = other.dualEyeStackedSideRowSpacing;
			presenceAlive = other.presenceAlive;
			presenceDead = other.presenceDead;
			presenceAbsent = other.presenceAbsent;
			presenceUnassigned = other.presenceUnassigned;
			ClampInPlace();
		}

		private void ClampInPlace()
		{
			presenceAlive.ClampInPlace();
			presenceDead.ClampInPlace();
			presenceAbsent.ClampInPlace();
			presenceUnassigned.ClampInPlace();
			leftZoom          = Mathf.Clamp(leftZoom, 0.6f, 2.5f);
			leftIconScale     = Mathf.Clamp(leftIconScale, 0.5f, 3f);
			leftLabelFontSize = Mathf.Clamp(leftLabelFontSize, 9, 20);
			speechLeftTierIndex     = Mathf.Clamp(speechLeftTierIndex, 0, 2);
			speechRightTierIndex    = Mathf.Clamp(speechRightTierIndex, 0, 2);
			rightIconSize     = Mathf.Clamp(rightIconSize, 64f, 256f);
			leftPanelFraction = Mathf.Clamp(leftPanelFraction, 0.05f, 0.55f);
			headerTitleSize   = Mathf.Clamp(headerTitleSize, 10, 22);
			explainerTextSize = Mathf.Clamp(explainerTextSize, 9, 16);
			blendshapeRowHorizontalPadding = Mathf.Clamp(blendshapeRowHorizontalPadding, 0, 32);
			recipeSettingsHorizontalPadding = Mathf.Clamp(recipeSettingsHorizontalPadding, 0, 32);
			rowWeightValueWidth     = Mathf.Clamp(rowWeightValueWidth, 30, 120);
			visemeIconBlendMode     = Mathf.Clamp(visemeIconBlendMode, 0,
				System.Enum.GetValues(typeof(VisemeIconBlender.BlendMode)).Length - 1);
			visemeIconCornerRadius  = Mathf.Clamp(visemeIconCornerRadius, 0, 16);
			rigDriveMode            = Mathf.Clamp(rigDriveMode, 0, 2);
			onHoverClaim            = Mathf.Clamp(onHoverClaim, 0, 2);
			blendshapeDisplayMode   = Mathf.Clamp(blendshapeDisplayMode, 0, 1);
			speechConflictMode      = Mathf.Clamp(speechConflictMode, 0, 1);
			expressionConflictMode  = Mathf.Clamp(expressionConflictMode, 0, 1);
			prosodyConflictMode     = Mathf.Clamp(prosodyConflictMode, 0, 1);
			eyesConflictMode        = Mathf.Clamp(eyesConflictMode, 0, 1);
			eyesPreviewAnimationMode = Mathf.Clamp(eyesPreviewAnimationMode, 0, 2);
			eyesPreviewAnimationDurationSeconds = Mathf.Clamp(eyesPreviewAnimationDurationSeconds, 0.1f, 30f);
			expressionTimelineTooltipDelaySeconds = Mathf.Clamp(expressionTimelineTooltipDelaySeconds, 0f, 10f);
			brainSwitchOverridePolicy = Mathf.Clamp(brainSwitchOverridePolicy, 0, 2);
			newEntryHighlightSeconds = Mathf.Clamp(newEntryHighlightSeconds, 0f, 10f);
			rendererUngroupedCoverageMode = Mathf.Clamp(rendererUngroupedCoverageMode, 0, 1);
			rightPaneTitleToHairlineSpacing       = Mathf.Clamp(rightPaneTitleToHairlineSpacing,       0f, 40f);
			rightPaneHairlineToSubtitleSpacing    = Mathf.Clamp(rightPaneHairlineToSubtitleSpacing,    0f, 40f);
			rightPaneSubtitleToDescriptionSpacing = Mathf.Clamp(rightPaneSubtitleToDescriptionSpacing, 0f, 40f);
			rightPaneDescriptionToImageSpacing    = Mathf.Clamp(rightPaneDescriptionToImageSpacing,    0f, 40f);
			rightPaneHeaderToRenderersSpacing     = Mathf.Clamp(rightPaneHeaderToRenderersSpacing,     0f, 40f);
			rightPaneRenderersToAuthorDriveSpacing = Mathf.Clamp(rightPaneRenderersToAuthorDriveSpacing, 0f, 40f);
			rightPaneAuthorDriveToFirstClusterSpacing = Mathf.Clamp(rightPaneAuthorDriveToFirstClusterSpacing, 0f, 40f);
			rightPaneClusterToClusterSpacing      = Mathf.Clamp(rightPaneClusterToClusterSpacing,      0f, 40f);
			rightPaneLastClusterToFooterSpacing   = Mathf.Clamp(rightPaneLastClusterToFooterSpacing,   0f, 40f);
			authorDriveBarInnerPadding            = Mathf.Clamp(authorDriveBarInnerPadding,            0f, 200f);
			authorDriveHairlineSideClip           = Mathf.Clamp(authorDriveHairlineSideClip,           0f, 200f);
			headerDescriptionLeftPadding          = Mathf.Clamp(headerDescriptionLeftPadding,          0f, 40f);
			headerDescriptionRightPadding         = Mathf.Clamp(headerDescriptionRightPadding,         0f, 40f);
			headerBoxLeftPadding                  = Mathf.Clamp(headerBoxLeftPadding,                  0f, 40f);
			headerBoxRightPadding                 = Mathf.Clamp(headerBoxRightPadding,                 0f, 40f);
			dualEyeDividerSpaceAbove              = Mathf.Clamp(dualEyeDividerSpaceAbove,              0f, 40f);
			dualEyeDividerSpaceBelow              = Mathf.Clamp(dualEyeDividerSpaceBelow,              0f, 40f);
			dualEyeStackedSideRowSpacing          = Mathf.Clamp(dualEyeStackedSideRowSpacing,          0f, 40f);
		}
	}
}
#endif
