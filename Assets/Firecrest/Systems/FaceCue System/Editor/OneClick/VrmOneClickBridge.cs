// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using Firecrest.Systems.FaceCue.Integrations.Vrm;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{


	internal sealed class VrmOneClickBridge : IOneClickBridge
	{
		public string Id => "facecue.vrm";
		public string DisplayName => "VRM Bridge";
		public string Tooltip =>
			"This character carries UniVRM's own runtime, which would overwrite what FaceCue drives or move the hair " +
			"and clothes before FaceCue poses the head. The bridge keeps it out of FaceCue's way.";
		public string HelpKey => "oneclickwizard.action.vrmbridge";
		public OneClickBridgeCategory Category => OneClickBridgeCategory.Character;
		public int Order => 200;
		public bool RememberPerProject => false;
		public string PickerTooltip =>
			"Whether Apply adds the bridge.\n\nCreate: adds it beside the VRM Instance.\nNone: leaves it out.";

		public OneClickBridgeRequirement Requirement(OneClickBridgeContext context)
		{
			if (context == null || context.Character == null) return OneClickBridgeRequirement.NotApplicable;
			if (!string.Equals(context.FamilyId, "vroid", StringComparison.Ordinal))
				return OneClickBridgeRequirement.NotApplicable;
			return FindHost(context.Character) != null
				? OneClickBridgeRequirement.Recommended
				: OneClickBridgeRequirement.NotApplicable;
		}

		public bool IsPresent(OneClickBridgeContext context, out string keptTooltip)
		{
			keptTooltip = "This character already carries the bridge, so nothing is added.";
			if (context == null || context.Character == null) return false;
			GameObject host = FindHost(context.Character);
			return host != null && host.GetComponent<FaceCueVrmBridge>() != null;
		}

		public void Apply(OneClickBridgeApplyContext context)
		{
			if (context == null || context.CharacterRoot == null) return;
			if (!string.Equals(context.Family?.Recipe?.familyId, "vroid", StringComparison.Ordinal)) return;

			GameObject host = FindHost(context.CharacterRoot);
			if (host == null || host.GetComponent<FaceCueVrmBridge>() != null) return;
			context.AddComponent(host, typeof(FaceCueVrmBridge));
		}

		private static GameObject FindHost(GameObject character)
		{
			if (character == null) return null;
			Component instance = FaceCueVrmBridge.FindInstance(character);
			if (instance != null) return instance.gameObject;
#if FACECUE_VRM0
			return FaceCueVrmBridge.FindHost(character);
#else
			return null;
#endif
		}
	}
}
#endif
