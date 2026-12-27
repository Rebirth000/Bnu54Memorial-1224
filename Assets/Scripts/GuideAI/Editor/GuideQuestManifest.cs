using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using Unity.XR.Management.AndroidManifest.Editor;
using UnityEngine.XR.OpenXR;

namespace Bnu.GuideAI
{
    // HttpClient and ClientWebSocket do not depend on UnityWebRequest.
    // Use XR Management's normal manifest merge for the OpenXR Android player.
    [BuildCallbackVersion(3)]
    internal sealed class GuideQuestManifest : IAndroidManifestRequirementProvider, IProcessSceneWithReport
    {
        public int callbackOrder => 1000;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            // Populate only the player build's temporary scene, never the source
            // scene or a Play Mode copy. The shared credential fields are editor-only.
            if (!BuildPipeline.isBuildingPlayer || report == null) return;
            foreach (var root in scene.GetRootGameObjects())
            foreach (var config in root.GetComponentsInChildren<GuideApiConfiguration>(true))
                config.PreparePlayerCredentials();
        }

        public ManifestRequirement ProvideManifestRequirement() => new ManifestRequirement
        {
            SupportedXRLoaders = { typeof(OpenXRLoader) },
            NewElements = { Permission("INTERNET"), Permission("RECORD_AUDIO") }
        };

        static ManifestElement Permission(string name) => new ManifestElement
        {
            ElementPath = new List<string> { "manifest", "uses-permission" },
            Attributes = new Dictionary<string, string> { { "name", "android.permission." + name } }
        };
    }
}
