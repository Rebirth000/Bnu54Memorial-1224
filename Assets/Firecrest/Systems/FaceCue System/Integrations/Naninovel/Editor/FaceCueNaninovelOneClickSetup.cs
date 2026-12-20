// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_NANINOVEL
using System;
using Firecrest.Systems.FaceCue.OneClick;
using UnityEngine;
using global::Naninovel;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{
    internal sealed class FaceCueNaninovelOneClickSetup : IOneClickSourceSetup, IOneClickSourcePriority
    {
        public Type SourceType => typeof(FaceCueNaninovelBridge);

        public int BasePriority => OneClickSourcePriorityBands.Integration;

        public int EvaluateContext(OneClickSourceContext context)
        {
            if (context == null || context.Character == null) return 0;
            GameObject character = context.Character;
            bool isNaninovel =
                character.GetComponentInParent<GenericCharacterBehaviour>(true) != null ||
                character.GetComponentInChildren<GenericCharacterBehaviour>(true) != null ||
                character.GetComponentInParent<TransientCharacter>(true) != null ||
                character.GetComponentInChildren<TransientCharacter>(true) != null;
            return isNaninovel ? OneClickSourcePriorityBands.Integration : 0;
        }

        public Component SetUp(OneClickSourceSetupContext context)
        {
            GameObject root = context.CharacterRoot;
            var bridge = root.GetComponent<FaceCueNaninovelBridge>();
            if (bridge == null) bridge = (FaceCueNaninovelBridge)context.AddComponent(root, context.SourceType);
            return bridge;
        }
    }
}
#endif
