// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


























    [Serializable]
    internal class InterfaceReference<TInterface> where TInterface : class
    {
        [SerializeField] private UnityEngine.Object _object;






        public TInterface Value
        {
            get => _object as TInterface;
            set => _object = value as UnityEngine.Object;
        }





        public UnityEngine.Object UnderlyingObject => _object;




        public bool IsAssigned => _object as TInterface != null;
    }
}
