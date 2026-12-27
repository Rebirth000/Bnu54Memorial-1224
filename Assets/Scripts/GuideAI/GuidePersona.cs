using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Bnu.GuideAI
{
    public static class GuidePersona
    {
        static string cachedRules, visitorRules, knowledgeRules;
        static Exception loadError;
        static bool loaded;

        // Runs on every Play entry, including when domain reload is disabled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void InitializeSession()
        {
            cachedRules = visitorRules = knowledgeRules = null;
            loadError = null;
            loaded = false;
            ReadOnce();
        }

        public static string LoadRules()
        {
            if (!loaded) ReadOnce();
            if (loadError != null)
                throw new InvalidDataException("人物设定加载失败，请修正文件后重新运行项目。", loadError);
            return cachedRules;
        }

        internal static string ForVisitor(bool knowledge)
        {
            LoadRules();
            return knowledge ? knowledgeRules : visitorRules;
        }

        static void ReadOnce()
        {
            loaded = true;
            try
            {
#if UNITY_EDITOR
            string text = File.ReadAllText(Path.Combine(Application.dataPath, "Resources/GuideAI/GuidePersona.json"));
#else
            var asset = Resources.Load<TextAsset>("GuideAI/GuidePersona");
            if (!asset) throw new InvalidDataException("缺少人物设定 GuidePersona.json");
            string text = asset.text;
#endif
                var rules = ReadRules(text);
                cachedRules = RenderRules(rules);
                // Leave narration, voice direction and future custom sections intact
                // in the full persona. Avoid sending stage instructions to the router.
                rules.Remove("arrival");
                rules.Remove("voiceExpression");
                visitorRules = RenderRules(rules);
                rules.Remove("selfIntroduction");
                rules.Remove("interaction");
                rules.Remove("media");
                knowledgeRules = RenderRules(rules);
            }
            catch (Exception error)
            {
                loadError = error;
            }
        }

        public static string ParseRules(string text) => RenderRules(ReadRules(text));

        static JObject ReadRules(string text)
        {
            var data = JObject.Parse(text, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
            if (data["version"]?.Type != JTokenType.Integer || (int)data["version"] != 1)
                throw new InvalidDataException("人物设定 version 必须为 1");
            return data;
        }

        static string RenderRules(JObject data)
        {
            var result = new StringBuilder();
            foreach (var section in data.Properties())
            {
                if (section.Name == "version") continue;
                var rules = section.Value as JArray;
                if (rules == null || rules.Count == 0)
                    throw new InvalidDataException("人物设定 " + section.Name + " 必须为非空文字数组");
                result.AppendLine("[" + section.Name + "]");
                foreach (var rule in rules)
                {
                    if (rule.Type != JTokenType.String || string.IsNullOrWhiteSpace((string)rule))
                        throw new InvalidDataException("人物设定 " + section.Name + " 含空白或非文字条目");
                    result.AppendLine((string)rule);
                }
            }
            if (result.Length == 0) throw new InvalidDataException("人物设定不能为空");
            return result.ToString();
        }
    }
}
