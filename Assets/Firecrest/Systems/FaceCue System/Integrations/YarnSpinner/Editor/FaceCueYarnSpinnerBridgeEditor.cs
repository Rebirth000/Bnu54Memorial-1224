// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_YARN_SPINNER
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	[CustomEditor(typeof(FaceCueYarnSpinnerBridge))]
	[CanEditMultipleObjects]
	internal sealed class FaceCueYarnSpinnerBridgeEditor : FaceCueDialogueToolBridgeEditor
	{

		internal const string CustomName = "Custom Name";

		private SerializedProperty _yarnCharacter;
		private SerializedProperty _linesPlayOn;


		private readonly List<string> _options = new List<string>();
		private IReadOnlyList<string> _optionsFrom;
		private Func<string> _current;
		private Action<string> _pick;
		private bool _known;
		private bool _typing;

		protected override string Subtitle => "Tells FaceCue what Yarn Spinner knows about this character's conversations";

		protected override void OnEnable()
		{
			base.OnEnable();
			_yarnCharacter = serializedObject.FindProperty("_yarnCharacter");
			_linesPlayOn = serializedObject.FindProperty("_linesPlayOn");
			_current = Current;
			_pick = Pick;
		}

		protected override void DrawToolRows()
		{
			DrawYarnCharacter();
			FaceCueInspector.Field(_linesPlayOn, "Lines Play On", FaceCueInspectorTier.Basic);
		}

		private void DrawYarnCharacter()
		{
			IReadOnlyList<string> speakers = YarnProjectIndex.Speakers;
			if (speakers.Count == 0 || _yarnCharacter.hasMultipleDifferentValues)
			{
				FaceCueInspector.Field(_yarnCharacter, "Yarn Character", FaceCueInspectorTier.Basic);
				return;
			}
			if (!ReferenceEquals(speakers, _optionsFrom))
			{
				_optionsFrom = speakers;
				_options.Clear();
				for (int i = 0; i < speakers.Count; i++) _options.Add(speakers[i]);
				_options.Add(CustomName);
			}

			_known = YarnProjectIndex.IsSpeaker(_yarnCharacter.stringValue);
			FaceCueInspector.DropdownField("Yarn Character", _options, _current, _pick, FaceCueInspectorTier.Basic,
				_yarnCharacter.tooltip);
			if (_typing || !_known) FaceCueInspector.Field(_yarnCharacter, CustomName, FaceCueInspectorTier.Basic);
		}

		private string Current() => _known && !_typing ? _yarnCharacter.stringValue : CustomName;


		private void Pick(string picked)
		{
			serializedObject.Update();
			_typing = picked == CustomName;
			if (!_typing) _yarnCharacter.stringValue = picked;
			serializedObject.ApplyModifiedProperties();
			Repaint();
		}
	}
}
#endif
