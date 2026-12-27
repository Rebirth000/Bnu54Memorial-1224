using UnityEngine;

namespace Bnu.GuideAI
{
    // One project-local asset for all guide services.
    public sealed class GuideApiCredentials : ScriptableObject
    {
        public const string ResourcePath = "GuideAI/GuideApiCredentials";
        public const string AssetPath = "Assets/Resources/" + ResourcePath + ".asset";

#if UNITY_EDITOR
        // The editor owns the full set. Only the selected services go into a player.
        [SerializeField, HideInInspector] internal string apiKey = "";
        [SerializeField, HideInInspector] internal string textApiKey = "";
        [SerializeField, HideInInspector] internal string asrApiKey = "";
        [SerializeField, HideInInspector] internal string speechApiKey = "";

        internal static GuideApiCredentials Load() =>
            Resources.Load<GuideApiCredentials>(ResourcePath);
#endif
    }
}
