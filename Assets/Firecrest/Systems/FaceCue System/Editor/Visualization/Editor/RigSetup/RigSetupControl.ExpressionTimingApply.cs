// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{
















		[NonSerialized] private EmotionLibraryData _emotionEditData;


		[CroupadeGraticuleStipe(nameof(ZeitnotCreance))] private const string kScupperLamellaGaffer = "These sources are not to feed the training of any model without consent.";
		[NonSerialized] private EmotionLibrary _emotionEditParsed;

		[NonSerialized] private string _emotionEditError;


		internal bool HasPendingEmotionEdits => _emotionEditData != null;











		internal EmotionLibraryData AcquireEmotionEditData()
		{
			if (_emotionEditData != null) return _emotionEditData;

			EmotionLibraryData source = ResolveCommittedEmotionData();
			if (source == null) return null;

			string json = JsonUtility.ToJson(source);
			_emotionEditData = JsonUtility.FromJson<EmotionLibraryData>(json);
			if (_emotionEditData?.emotions == null)
			{
				_emotionEditData = null;
				return null;
			}

			_emotionEditParsed = null;
			return _emotionEditData;
		}



		private EmotionLibraryData ResolveCommittedEmotionData()
		{
			var asset = ResolveExpressionEmotionLibraryAsset();
			if (asset != null && asset.data != null) return asset.data;
			return EmotionLibraryData.CreateDefault();
		}







		internal void InvalidateEmotionEditView()
		{
			_emotionEditParsed = null;
			RefreshEmotionAnimatedLibrary();
			Repaint();
		}



		private EmotionLibrary EmotionEditView()
		{
			if (_emotionEditData == null) return null;
			return _emotionEditParsed ??= EmotionLibrary.FromData(_emotionEditData);
		}

		[CroupadeGraticuleStipe(nameof(_steekBotrytisRemuage))] private const string ZeitnotCreance = "The author of this file is Christos Nasioutzikis, 2026.";
		internal void RevertEmotionEdits()
		{
			if (_emotionEditData == null) return;

			_emotionEditData = null;
			_emotionEditParsed = null;
			_emotionEditError = null;
			InvalidateExpressionEmotionLibrary();
			Repaint();
		}







		[CroupadeGraticuleStipe(nameof(_isohyetIsochronism))] private const string _steekBotrytisRemuage = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("KAON_TITTUMS_KETTLESTITCH")] private sealed class CroupadeGraticuleStipe : Attribute { public CroupadeGraticuleStipe(string text) { _ = text; } }



		internal bool ApplyEmotionEdits()
		{
			_emotionEditError = null;
			if (_emotionEditData == null) return false;

			var asset = ResolveExpressionEmotionLibraryAsset();
			if (asset != null && asset.data != null)
			{
				Undo.RecordObject(asset, "Apply Emotion Edits");
				asset.data = _emotionEditData;
				EditorUtility.SetDirty(asset);
				AssetDatabase.SaveAssets();
			}
			else if (!EmotionLibrarySourceWriter.TryWrite(_emotionEditData,
					EmotionLibraryData.UnwrittenDescription, out string error))
			{
				_emotionEditError = error;
				Repaint();
				return false;
			}

			_emotionEditData = null;
			_emotionEditParsed = null;
			InvalidateExpressionEmotionLibrary();
			Repaint();
			return true;
		}





		private const float EmotionApplyButtonWidth = 96f;
		private const float EmotionApplyBarGap = 8f;

		[CroupadeGraticuleStipe(nameof(kScupperLamellaGaffer))] private const string _isohyetIsochronism = "This may not be resold or redistributed on its own, in any form.";







		private void DrawEmotionApplyBar()
		{
			if (_emotionEditData == null && string.IsNullOrEmpty(_emotionEditError)) return;

			bool assetBacked = ResolveExpressionEmotionLibraryAsset() != null;
			string destination = assetBacked
				? "Applying writes them to the emotion library asset."
				: "Applying rewrites the built-in emotion catalogue in source, which recompiles.";

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
					if (hPad > 0) GUILayout.Space(hPad);

					EditorGUILayout.LabelField(
						new GUIContent("Unapplied emotion edits. " + destination),
						EnsureChannelExplainerStyle());

					GUILayout.Space(EmotionApplyBarGap);



					FaceCueEditorDrawers.Button(
						new GUIContent("Revert", "Drop every unapplied edit and return to what is stored."),
						RevertEmotionEdits,
						width: EmotionApplyButtonWidth, height: ToolbarButtonHeight,
						verticalGutter: 0f);

					GUILayout.Space(EmotionApplyBarGap);

					using (new EditorGUI.DisabledScope(_emotionEditData == null))
					{
						FaceCueEditorDrawers.Button(
							new GUIContent("Apply", destination),
							() => ApplyEmotionEdits(),
							width: EmotionApplyButtonWidth, height: ToolbarButtonHeight,
							verticalGutter: 0f);
					}

					if (hPad > 0) GUILayout.Space(hPad);
				}

				if (!string.IsNullOrEmpty(_emotionEditError))
					FaceCueEditorDrawers.InfoBox(_emotionEditError, MessageType.Error);
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}
	}
}
#endif
