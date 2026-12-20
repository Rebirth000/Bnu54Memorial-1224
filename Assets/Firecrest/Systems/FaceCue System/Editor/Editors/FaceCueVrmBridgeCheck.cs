// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Integrations.Vrm;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{
	internal sealed class FaceCueVrmBridgeCheck : IFaceCueCharacterCheck
	{
		private enum Host
		{
			None,
			Instance,
			Vrm0Root,
		}

		private static readonly Dictionary<FaceCueVrmBridge, Host> _hosts = new Dictionary<FaceCueVrmBridge, Host>();

		static FaceCueVrmBridgeCheck()
		{
			FaceCueSourceChecks.CharacterCacheCleared += () => _hosts.Clear();
		}

		public Type ComponentType => typeof(FaceCueVrmBridge);

		public string DisplayLabel(Component component) => "VRM Bridge";

		public void Check(Component component, List<FaceCueSourceIssue> issues)
		{
			var bridge = (FaceCueVrmBridge)component;
			Host host = HostOf(bridge);
			if (host == Host.None)
			{
				issues.Add(FaceCueSourceIssue.Warning("The VRM Bridge has no VRM Instance on its object.")
					.WithExplanation("No VRM Instance",
						"The bridge works on the VRM Instance on its own object, or on a VRM 0.x model's root. There is neither " +
						"here, so the bridge does nothing.\n\nPut the bridge on the object that carries the VRM Instance, or on a " +
						"VRM 0.x model's root.")
					.WithButton("Select the VRM Bridge", () => FaceCueSourceChecks.Open(bridge)));
				return;
			}

			if (host == Host.Vrm0Root)
			{
#if !FACECUE_VRM0
				issues.Add(FaceCueSourceIssue.Warning("The VRM 0.x integration is off, so the VRM Bridge does nothing.")
					.WithExplanation("VRM 0.x Integration Off",
						"This is a VRM 0.x model, and FaceCue's UniVRM (VRM 0.x) integration is off in the FaceCue Hub, so the " +
						"bridge doesn't move its hair and clothes after FaceCue.\n\nThe integration turns on by itself when " +
						"UniVRM for VRM 0.x is in the project. If it already is, refresh the integrations.")
					.WithButton("Refresh Integrations", FaceCueDefineProvider.Refresh));
#endif
				return;
			}

#if !FACECUE_VRM
			if (bridge.VrmUpdate == FaceCueVrmBridge.VrmUpdateMode.SpringBonesOnly)
				issues.Add(FaceCueSourceIssue.Warning("Spring Bones Only needs the VRM 1.0 integration, which is off.")
					.WithExplanation("VRM 1.0 Integration Off",
						"Spring Bones Only needs FaceCue's UniVRM (VRM 1.0) integration, which is off in the FaceCue Hub, so the " +
						"bridge runs VRM before FaceCue instead.\n\nThe integration turns on by itself when UniVRM for VRM 1.0 is " +
						"in the project. If it already is, refresh the integrations, or pick Before FaceCue.")
					.WithButton("Refresh Integrations", FaceCueDefineProvider.Refresh)
					.WithButton("Use Before FaceCue", () => UseBeforeFaceCue(bridge)));
#endif
		}

		private static Host HostOf(FaceCueVrmBridge bridge)
		{
			if (_hosts.TryGetValue(bridge, out Host host)) return host;
			if (FaceCueVrmBridge.InstanceOn(bridge.gameObject) != null) host = Host.Instance;
			else if (FaceCueVrmBridge.FindHost(bridge.gameObject) == bridge.gameObject) host = Host.Vrm0Root;
			else host = Host.None;
			_hosts[bridge] = host;
			return host;
		}

		private static void UseBeforeFaceCue(FaceCueVrmBridge bridge)
		{
			if (bridge == null) return;
			FaceCuePrefabSafeEdit.EditComponent(bridge, "Use Before FaceCue", so =>
			{
				SerializedProperty mode = so.FindProperty("_vrmUpdate");
				if (mode != null) mode.enumValueIndex = (int)FaceCueVrmBridge.VrmUpdateMode.BeforeFaceCue;
			});
		}
	}
}
#endif
