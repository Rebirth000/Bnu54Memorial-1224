using UnityEditor;

namespace Bnu.GuideAI.Editor
{
    // XR raycasters and the guide's native runtime handles are initialized per Play session.
    [InitializeOnLoad]
    internal static class GuidePlayModeReloadGuard
    {
        static bool locked;

        static GuidePlayModeReloadGuard()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && !locked)
            {
                EditorApplication.LockReloadAssemblies();
                locked = true;
            }
            else if (state == PlayModeStateChange.ExitingPlayMode && locked)
            {
                locked = false;
                EditorApplication.UnlockReloadAssemblies();
            }
        }
    }
}
