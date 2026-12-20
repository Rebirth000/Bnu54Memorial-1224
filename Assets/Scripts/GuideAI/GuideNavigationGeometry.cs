using UnityEngine;

namespace Bnu.GuideAI
{
    // Keep bake-only meshes available to NavMeshSurface without drawing them in either mode.
    [ExecuteAlways]
    public sealed class GuideNavigationGeometry : MonoBehaviour
    {
        void OnEnable() => HideGeometry();
        void OnValidate() => HideGeometry();

        public void HideGeometry()
        {
            foreach (var renderer in GetComponentsInChildren<MeshRenderer>(true))
                renderer.forceRenderingOff = true;
        }
    }
}
