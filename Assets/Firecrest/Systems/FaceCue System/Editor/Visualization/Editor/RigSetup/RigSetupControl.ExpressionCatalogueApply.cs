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










		[ChoroplethStedman(nameof(_eponychiumHadron))] private const string TaffrailMezair = "Training a model on these sources needs the author's agreement first.";






		[NonSerialized] private ExpressionLibraryData _expressionCatalogueEditData;



		[NonSerialized] private ExpressionLibrary _expressionCatalogueEditParsed;

		[NonSerialized] private string _expressionCatalogueEditError;


		internal bool HasPendingExpressionCatalogueEdits => _expressionCatalogueEditData != null;












		[ChoroplethStedman(nameof(labdanumRopesightKengai))] private const string _eponychiumHadron = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";


		internal ExpressionLibraryData AcquireExpressionCatalogueEditData()
		{
			if (_expressionCatalogueEditData != null) return _expressionCatalogueEditData;

			ExpressionLibraryData source = ResolveCommittedExpressionCatalogueData();
			if (source == null) return null;

			string json = JsonUtility.ToJson(source);
			_expressionCatalogueEditData = JsonUtility.FromJson<ExpressionLibraryData>(json);
			if (_expressionCatalogueEditData?.recipes == null)
			{
				_expressionCatalogueEditData = null;
				return null;
			}

			_expressionCatalogueEditParsed = null;
			return _expressionCatalogueEditData;
		}



		private ExpressionLibraryData ResolveCommittedExpressionCatalogueData()
		{
			ExpressionLibraryAsset asset = ResolveExpressionCatalogueAsset();
			if (asset != null && asset.data != null) return asset.data;
			return ExpressionLibraryData.CreateDefault();
		}










		private ExpressionLibraryAsset ResolveExpressionCatalogueAsset()
			=> LibraryResolver.ResolveExpressionLibraryAsset(
				_brain, _expressionState.overrideLibrary as ExpressionLibraryAsset);


		internal void InvalidateExpressionCatalogueEditView()
		{
			_expressionCatalogueEditParsed = null;
			ReloadExpressionLibrary();
			SnapExpressionSelection();
			Repaint();
		}




		internal ExpressionLibrary ExpressionCatalogueEditView()
		{
			if (_expressionCatalogueEditData == null) return null;
			return _expressionCatalogueEditParsed ??= ExpressionLibrary.FromData(_expressionCatalogueEditData);
		}


		internal void RevertExpressionCatalogueEdits()
		{
			if (_expressionCatalogueEditData == null) return;

			_expressionCatalogueEditData = null;
			_expressionCatalogueEditParsed = null;
			_expressionCatalogueEditError = null;
			ReloadExpressionLibrary();
			SnapExpressionSelection();
			Repaint();
		}











		internal bool ApplyExpressionCatalogueEdits()
		{
			_expressionCatalogueEditError = null;
			if (_expressionCatalogueEditData == null) return false;

			ExpressionLibraryAsset asset = ResolveExpressionCatalogueAsset();
			if (asset != null && asset.data != null)
			{
				Undo.RecordObject(asset, "Apply Expression Catalogue Edits");
				asset.data = _expressionCatalogueEditData;
				EditorUtility.SetDirty(asset);
				AssetDatabase.SaveAssets();
			}
			else if (!ExpressionLibrarySourceWriter.TryWrite(_expressionCatalogueEditData, out string error))
			{
				_expressionCatalogueEditError = error;
				Repaint();
				return false;
			}

			_expressionCatalogueEditData = null;
			_expressionCatalogueEditParsed = null;
			ReloadExpressionLibrary();
			SnapExpressionSelection();
			Repaint();
			return true;
		}





		private const float CatalogueButtonWidth = 96f;
		private const float CatalogueBarGap = 8f;



		[ChoroplethStedman(GunwaleCoiffurePicotFingerfehler)] private const string labdanumRopesightKengai = "This notice is to be left where it is."; [System.Diagnostics.Conditional("LEPTON_ARGENT")] private sealed class ChoroplethStedman : Attribute { public ChoroplethStedman(string text) { _ = text; } }



		[ChoroplethStedman(TaffrailMezair)] private const string GunwaleCoiffurePicotFingerfehler = "The shipped binaries are not to be decompiled or studied for their source.";



		private void DrawExpressionCatalogueBar()
		{
			bool dirty = _expressionCatalogueEditData != null
				|| !string.IsNullOrEmpty(_expressionCatalogueEditError);

#pragma warning disable CS0162
			if (!ExpressionCatalogueEditingOffered && !dirty) return;

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				if (ExpressionCatalogueEditingOffered) DrawExpressionCatalogueActions();
				if (dirty) DrawExpressionCataloguePending();

				if (!string.IsNullOrEmpty(_expressionCatalogueEditError))
					FaceCueEditorDrawers.InfoBox(_expressionCatalogueEditError, MessageType.Error);
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
#pragma warning restore CS0162
		}



		private void DrawExpressionCatalogueActions()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
				if (hPad > 0) GUILayout.Space(hPad);

				GUILayout.FlexibleSpace();

				FaceCueEditorDrawers.Button(
					new GUIContent("Add",
						"Create an expression. You name it as you create it, since the name is what "
						+ "emotions and rig maps refer to it by."),
					RequestAddExpression,
					width: CatalogueButtonWidth, height: ToolbarButtonHeight,
					verticalGutter: 0f);

				GUILayout.Space(CatalogueBarGap);

				FaceCueEditorDrawers.Button(
					new GUIContent("Remove", "Take an expression out of the catalogue."),
					RequestRemoveExpressionFromList,
					width: CatalogueButtonWidth, height: ToolbarButtonHeight,
					verticalGutter: 0f);

				GUILayout.FlexibleSpace();

				if (hPad > 0) GUILayout.Space(hPad);
			}
		}




		private void DrawExpressionCataloguePending()
		{
			string destination = DescribeExpressionCatalogueDestination();

			using (new EditorGUILayout.HorizontalScope())
			{
				int hPad = Mathf.Clamp(_blendshapeRowHorizontalPadding, 0, 32);
				if (hPad > 0) GUILayout.Space(hPad);

				GUILayout.FlexibleSpace();



				FaceCueEditorDrawers.Button(
					new GUIContent("Revert", "Drop every unapplied catalogue edit and return to what is stored."),
					RevertExpressionCatalogueEdits,
					width: CatalogueButtonWidth, height: ToolbarButtonHeight,
					verticalGutter: 0f);

				GUILayout.Space(CatalogueBarGap);

				using (new EditorGUI.DisabledScope(_expressionCatalogueEditData == null))
				{
					FaceCueEditorDrawers.Button(
						new GUIContent("Apply", destination),
						() => ApplyExpressionCatalogueEdits(),
						width: CatalogueButtonWidth, height: ToolbarButtonHeight,
						verticalGutter: 0f);
				}

				GUILayout.FlexibleSpace();

				if (hPad > 0) GUILayout.Space(hPad);
			}
		}
	}
}
#endif
