// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Integrations.BoZo;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{


	internal sealed class BoZoOneClickBridge : IOneClickBridge
	{
		public string Id => "facecue.bozo";
		public string DisplayName => "BoZo Bridge";
		public string Tooltip =>
			"Keeps BoZo's own face animation from fighting FaceCue, and lets FaceCue follow the character each time " +
			"BoZo rebuilds it. BoZo characters always need it.";
		public string HelpKey => null;
		public OneClickBridgeCategory Category => OneClickBridgeCategory.Character;
		public int Order => 300;
		public bool RememberPerProject => false;
		public string PickerTooltip =>
			"This family needs the BoZo Bridge, so Apply adds it whenever a FaceCue Brain is installed.";

		public OneClickBridgeRequirement Requirement(OneClickBridgeContext context)
		{
			if (context == null || context.Character == null) return OneClickBridgeRequirement.NotApplicable;
			return context.Family is BoZoFamilyBase
				? OneClickBridgeRequirement.Required
				: OneClickBridgeRequirement.NotApplicable;
		}

		public bool IsPresent(OneClickBridgeContext context, out string keptTooltip)
		{
			keptTooltip = "This character already carries the BoZo Bridge, so nothing is added.";
			if (context == null || context.Character == null) return false;
			GameObject host = FaceCueBoZoBridge.FindHost(context.Character);
			return host != null && host.GetComponent<FaceCueBoZoBridge>() != null;
		}

		public void Apply(OneClickBridgeApplyContext context)
		{
			if (context == null || context.CharacterRoot == null) return;
			GameObject host = FaceCueBoZoBridge.FindHost(context.CharacterRoot);
			if (host == null) return;

			FaceCueBoZoBridge bridge = host.GetComponent<FaceCueBoZoBridge>();
			if (bridge == null)
				bridge = (FaceCueBoZoBridge)context.AddComponent(host, typeof(FaceCueBoZoBridge));
			if (bridge != null)
				bridge.RefreshFaceClips();
		}
	}
}
#endif
