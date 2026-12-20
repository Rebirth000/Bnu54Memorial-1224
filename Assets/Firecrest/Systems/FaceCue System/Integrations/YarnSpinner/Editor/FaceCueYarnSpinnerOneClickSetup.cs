// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.OneClick;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal sealed class FaceCueYarnSpinnerOneClickSetup : IOneClickSourceSetup, IOneClickSourcePriority
	{
		private const string CloneSuffix = "(Clone)";

		public Type SourceType => typeof(FaceCueYarnSpinnerBridge);

		public int BasePriority => OneClickSourcePriorityBands.Integration;

		public int EvaluateContext(OneClickSourceContext context) =>
			context != null && context.Character != null && SpeakerFor(context.Character) != null
				? OneClickSourcePriorityBands.Integration
				: 0;

		public Component SetUp(OneClickSourceSetupContext context)
		{
			GameObject root = context.CharacterRoot;
			var bridge = root.GetComponent<FaceCueYarnSpinnerBridge>();
			if (bridge == null) bridge = (FaceCueYarnSpinnerBridge)context.AddComponent(root, context.SourceType);
			if (!string.IsNullOrEmpty(bridge.YarnCharacter)) return bridge;

			string? name = SpeakerFor(root);
			if (name == null) return bridge;
			context.RecordChange(bridge);
			bridge.YarnCharacter = name;
			EditorUtility.SetDirty(bridge);
			return bridge;
		}


		internal static string? SpeakerFor(GameObject character)
		{
			string name = character.name;
			if (name.EndsWith(CloneSuffix, StringComparison.Ordinal)) name = name.Substring(0, name.Length - CloneSuffix.Length).TrimEnd();
			if (name.Length == 0) return null;

			IReadOnlyList<string> speakers = YarnProjectIndex.Speakers;
			for (int i = 0; i < speakers.Count; i++)
				if (string.Equals(speakers[i], name, StringComparison.Ordinal)) return speakers[i];
			for (int i = 0; i < speakers.Count; i++)
				if (string.Equals(speakers[i], name, StringComparison.OrdinalIgnoreCase)) return speakers[i];
			return null;
		}
	}
}
#endif
