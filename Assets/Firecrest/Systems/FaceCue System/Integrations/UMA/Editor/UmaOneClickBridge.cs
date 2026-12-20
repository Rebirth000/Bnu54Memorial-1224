// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR && FACECUE_UMA
using Firecrest.Systems.FaceCue.Integrations.Uma;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{


	internal sealed class UmaOneClickBridge : IOneClickBridge
	{
		public string Id => "facecue.uma";
		public string DisplayName => "UMA Bridge";
		public string Tooltip =>
			"Gives this UMA character the face shapes FaceCue drives, and passes their values to UMA's expression " +
			"player. UMA characters always need it.";
		public string HelpKey => null;
		public OneClickBridgeCategory Category => OneClickBridgeCategory.Character;
		public int Order => 400;
		public bool RememberPerProject => false;
		public string PickerTooltip =>
			"This family needs the UMA Bridge, so Apply adds it whenever a FaceCue Brain is installed.";

		public OneClickBridgeRequirement Requirement(OneClickBridgeContext context)
		{
			if (context == null || context.Character == null) return OneClickBridgeRequirement.NotApplicable;
			return context.Family is UmaFamily
				? OneClickBridgeRequirement.Required
				: OneClickBridgeRequirement.NotApplicable;
		}

		public bool IsPresent(OneClickBridgeContext context, out string keptTooltip)
		{
			keptTooltip = "This character already carries the UMA Bridge, so nothing is added.";
			if (context == null || context.Character == null) return false;
			GameObject host = FaceCueUmaBridge.FindAvatarHost(context.Character);
			return host != null && host.GetComponent<FaceCueUmaBridge>() != null;
		}

		public void Apply(OneClickBridgeApplyContext context)
		{
			if (context == null || context.CharacterRoot == null) return;
			GameObject host = FaceCueUmaBridge.FindAvatarHost(context.CharacterRoot);
			if (host == null) return;

			FaceCueUmaBridge bridge = host.GetComponent<FaceCueUmaBridge>();
			if (bridge == null)
				bridge = (FaceCueUmaBridge)context.AddComponent(host, typeof(FaceCueUmaBridge));
			if (bridge != null)
				bridge.RegisterFace();
		}
	}
}
#endif
