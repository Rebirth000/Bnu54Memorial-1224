using UnityEditor;
using UnityEngine;

namespace Bnu.GuideAI.Editor
{
    [CustomEditor(typeof(GuideApiConfiguration))]
    public sealed class GuideApiConfigurationEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.LabelField("语音识别", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                using var keys = OpenCredentials();
                EditorGUILayout.LabelField("千问云端模型", GuideApiConfiguration.CloudAsrModel);
                ApiKey(keys, "asrApiKey", "识别密钥（可选）");
                EditorGUILayout.LabelField("留空时复用下方语音合成的 API Key。", EditorStyles.miniLabel);
                EditorGUILayout.Space();
                Field("region", "百炼地域");
                Field("workspaceId", "工作空间 ID");

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("AI 回答", EditorStyles.boldLabel);
                Field("textProvider", "文本服务");
                if (serializedObject.FindProperty("textProvider").intValue == (int)GuideTextProvider.DeepSeekOfficial)
                {
                    ApiKey(keys, "apiKey", "DeepSeek API Key");
                    Field("deepSeekModel", "文本模型");
                    EditorGUILayout.LabelField("服务地址", "https://api.deepseek.com/chat/completions");
                }
                else
                {
                    ApiKey(keys, "textApiKey");
                    Field("textModel", "文本模型");
                    Field("textEndpoint", "文本 HTTPS 地址（可选）");
                }
                Field("enableWebSearch", "问答自动联网搜索");
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("语音合成", EditorStyles.boldLabel);
                ApiKey(keys, "speechApiKey");
                Field("speechProvider", "语音合成服务");
                Field("speechModel", "合成模型");
                Field("speechVoice", "合成音色");
                Field("speechEndpoint", "合成 WSS 地址（可选）");
                Field("speechFormat", "音频格式（24 kHz）");
                EditorGUILayout.Space();
                Field("requestTimeoutSeconds", "请求超时（秒）");
                Field("startupBufferMilliseconds", "启动缓冲（毫秒）");
                Field("resumeBufferMilliseconds", "恢复缓冲（毫秒）");
                if (keys != null && keys.ApplyModifiedProperties())
                    AssetDatabase.SaveAssetIfDirty(keys.targetObject);
            }
            serializedObject.ApplyModifiedProperties();
        }

        static SerializedObject OpenCredentials()
        {
            const string path = GuideApiCredentials.AssetPath;
            var settings = AssetDatabase.LoadAssetAtPath<GuideApiCredentials>(path);
            if (!settings)
            {
                if (System.IO.File.Exists(path))
                {
                    EditorGUILayout.HelpBox("导游密钥资源无法加载，请检查 " + path, MessageType.Error);
                    return null;
                }
                if (!GUILayout.Button("创建导游密钥配置")) return null;
                settings = ScriptableObject.CreateInstance<GuideApiCredentials>();
                AssetDatabase.CreateAsset(settings, path);
            }
            return new SerializedObject(settings);
        }

        static void ApiKey(SerializedObject source, string property, string caption = "API Key")
        {
            if (source == null) return;
            var key = source.FindProperty(property);
            var label = new GUIContent(caption);
            var position = EditorGUILayout.GetControlRect();
            label = EditorGUI.BeginProperty(position, label, key);
            EditorGUI.BeginChangeCheck();
            string value = EditorGUI.PasswordField(position, label, key.stringValue);
            if (EditorGUI.EndChangeCheck()) key.stringValue = value;
            EditorGUI.EndProperty();
        }

        void Field(string property, string label) =>
            EditorGUILayout.PropertyField(serializedObject.FindProperty(property), new GUIContent(label));
    }
}
