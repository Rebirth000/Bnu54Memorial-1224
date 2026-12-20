// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_ARTICY_IMPORTER
using System;
using Articy.Unity;
using Articy.Unity.Interfaces;
using Firecrest.Systems.FaceCue.OneClick;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.Articy
{
	internal sealed class FaceCueArticyOneClickSetup : IOneClickSourceSetup, IOneClickSourcePriority
	{
		public Type SourceType => typeof(FaceCueArticyBridge);

		public int BasePriority => OneClickSourcePriorityBands.Integration;

		public int EvaluateContext(OneClickSourceContext context)
		{
			if (context == null || context.Character == null) return 0;
			GameObject character = context.Character;
			return NamesAnEntity(character.GetComponentInParent<ArticyReference>(true))
			       || NamesAnEntity(character.GetComponentInChildren<ArticyReference>(true))
				? OneClickSourcePriorityBands.Integration
				: 0;
		}

		public Component SetUp(OneClickSourceSetupContext context)
		{
			GameObject root = context.CharacterRoot;
			var bridge = root.GetComponent<FaceCueArticyBridge>();
			if (bridge == null) bridge = (FaceCueArticyBridge)context.AddComponent(root, context.SourceType);
			return bridge;
		}

		private static bool NamesAnEntity(ArticyReference tag) =>
			tag != null && tag.reference != null && tag.reference.HasReference && tag.reference.GetObject() is IEntity;
	}
}
#endif
