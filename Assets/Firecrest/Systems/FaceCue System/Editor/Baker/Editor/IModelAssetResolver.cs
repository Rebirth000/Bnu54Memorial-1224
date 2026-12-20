// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






#if UNITY_EDITOR
namespace Firecrest.Systems.FaceCue.Editor.Baker
{











    internal interface IModelAssetResolver
    {

        bool IsAvailable(string recognizerId);


        string ResolveModelPath(string recognizerId);


        string DescribeSource(string recognizerId);








        string ResolveModelPath(string recognizerId, string language);









        string ResolveG2pModelDir(string recognizerId, string language);
    }
}
#endif
