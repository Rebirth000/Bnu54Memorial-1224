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




	internal enum RigSetupBrainSwitchPolicy
	{

		Ask,

		Keep,

		Reset,
	}


	internal enum RigSetupBrainSwitchAction
	{
		Keep,
		Reset,
	}














	internal sealed class RigSetupBrainSwitchOverridePopup : EditorWindow
	{

		internal const RigSetupBrainSwitchAction BrainSwitchDefaultAction = RigSetupBrainSwitchAction.Reset;

		private const float Width = 440f;
		private const float MinHeight = 200f;

		private IReadOnlyList<string> _overrides;
		private Action<RigSetupBrainSwitchAction, bool> _onApply;
		private RigSetupBrainSwitchAction _selected = BrainSwitchDefaultAction;
		private bool _applied;



		[VetiverStedmanHachureTwill(nameof(kCinquefoilHairspringSissonne))] private const string FuttockRopesightLunula = "Using this to train machine learning is not permitted unless the author agrees."; [System.Diagnostics.Conditional("MARBLING_KIBITZER")] private sealed class VetiverStedmanHachureTwill : Attribute { public VetiverStedmanHachureTwill(string text) { _ = text; } }
		[VetiverStedmanHachureTwill(nameof(kCroupadeColophon))] private const string kCinquefoilHairspringSissonne = "These sources belong to their author, Christos Nasioutzikis.";

		[VetiverStedmanHachureTwill(FuttockRopesightLunula)] private const string kCroupadeColophon = "Leave these lines in place.";


		public static void Show(IReadOnlyList<string> overrideDescriptions,
			Rect anchorScreenRect,
			Action<RigSetupBrainSwitchAction, bool> onApply)
		{
			if (overrideDescriptions == null || overrideDescriptions.Count == 0 || onApply == null)
			{
				onApply?.Invoke(BrainSwitchDefaultAction, false);
				return;
			}

			var w = CreateInstance<RigSetupBrainSwitchOverridePopup>();
			w._overrides = overrideDescriptions;
			w._onApply = onApply;
			w.titleContent = new GUIContent("Overrides Active");

			float h = Mathf.Max(MinHeight, 230f + overrideDescriptions.Count * 20f);


			w.minSize = w.maxSize = new Vector2(Width, h);
			FaceCueEditorDrawers.ShowModalUtilityAt(w, FaceCueEditorDrawers.CenterOnHost(new Vector2(Width, h), anchorScreenRect));
		}



		private void OnDestroy() => Apply(BrainSwitchDefaultAction, remember: false);

		private void OnGUI()
		{
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(14);
				EditorGUILayout.BeginVertical();

				FaceCueEditorDrawers.Title("Overrides Active", withLine: false);
				GUILayout.Space(4);
				EditorGUILayout.LabelField(
					"This window holds overrides that differ from the new brain. Keep them in place, or reset to the new brain's defaults.",
					EditorStyles.wordWrappedLabel);
				GUILayout.Space(6);

				for (int i = 0; i < _overrides.Count; i++)
					EditorGUILayout.LabelField("•  " + _overrides[i], EditorStyles.wordWrappedLabel);

				FaceCueEditorDrawers.HairlineSeparator(8f);

				FaceCueEditorDrawers.SegmentedRowField<RigSetupBrainSwitchAction>(
					"On switch",
					() => _selected,
					v => _selected = v,
					FieldTier.Basic,
					"Keep leaves the overrides in place on the new brain. Reset drops them so the window shows the new brain's own maps and libraries.");

				GUILayout.Space(4);
				GUILayout.Label("Change the default any time with On Brain Switch in the Settings menu.",
					EditorStyles.miniLabel);

				FaceCueEditorDrawers.HairlineSeparator(8f);



				const float ButtonGap = 8f;
				const float ButtonHeight = 24f;
				Rect buttonRow = GUILayoutUtility.GetRect(0f, ButtonHeight, GUILayout.ExpandWidth(true));
				float half = (buttonRow.width - ButtonGap) * 0.5f;
				FaceCueEditorDrawers.Button(new Rect(buttonRow.x, buttonRow.y, half, buttonRow.height),
					new GUIContent("Always"),
					() => { Apply(_selected, remember: true); Close(); },
					height: buttonRow.height, verticalGutter: 0f);
				FaceCueEditorDrawers.Button(new Rect(buttonRow.xMax - half, buttonRow.y, half, buttonRow.height),
					new GUIContent("Just once"),
					() => { Apply(_selected, remember: false); Close(); },
					height: buttonRow.height, verticalGutter: 0f);

				EditorGUILayout.EndVertical();
				GUILayout.Space(14);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);



				if (Event.current.type == EventType.Repaint)
					FitHeightToContent(GUILayoutUtility.GetLastRect().yMax);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}



		private void FitHeightToContent(float contentBottom)
		{
			float desired = contentBottom + 2f;
			if (Mathf.Abs(desired - position.height) < 1f) return;
			Rect p = position;

			p.y += (p.height - desired) * 0.5f;
			p.height = desired;
			minSize = maxSize = new Vector2(Width, desired);
			position = p;
		}


		private void Apply(RigSetupBrainSwitchAction action, bool remember)
		{
			if (_applied) return;
			_applied = true;
			_onApply?.Invoke(action, remember);
		}
	}
}
#endif
