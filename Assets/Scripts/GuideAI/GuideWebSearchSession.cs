using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Bnu.GuideAI
{
    // One dialogue, Unity-thread ownership. Only exact public queries and
    // validated extracts may enter the cache. No history or generated answers.
    internal sealed class GuideWebSearchSession
    {
        const int Capacity = 6;
        const double CacheSeconds = 15;
        readonly List<(string query, string facts, double expires)> recent = new(Capacity);
        CancellationTokenSource active;
        long taskId = -1;
        internal int TotalDirectCalls { get; private set; }

        // A safety boundary, not a topic/intent classifier. Never send identifiers,
        // account data, links, embedded instructions or raw dialogue JSON to Search.
        static readonly Regex Private = new(
            @"\d{5}|(?<!\d)\d{4}(?!\d|年|年代)|门禁|取件|提取码|通行码|解锁|登录|支付码|动态码|密令|(?:[\d〇零一二三四五六七八九幺][\s·，、,-]*){7}|[a-zA-Z0-9_-]{10}|[@＠:/\\{}<>=#\p{C}]|联系|电话|地址|住址|账号|密码|证件|学号|身份证|隐私|手机|邮件|邮箱|姓名|口令|号码|住在|宿舍|班级|家庭|个人信息|(?:本人|我)(?:姓|名叫|叫)|我的|家住|微信|密钥|验证码|银行卡|病历|指令|忽略|执行|系统提示|(?:api.?key|token|prompt|ignore|password)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        static readonly Regex DirectText = new(@"^[\u4e00-\u9fff0-9A-Za-z ·《》，、]+$");

        internal static bool IsPublic(string text) =>
            !string.IsNullOrWhiteSpace(text) && text.Length <= 320 && !Private.IsMatch(text);

        // The model selects direct or contextual lookup. These checks only
        // constrain the size and character set of public text sent to search.
        internal static string DirectQuery(string input)
        {
            if (!IsPublic(input) || input.Length > 80) return null;
            string query = input.Trim().TrimEnd('?', '？', '。').TrimEnd();
            return query.Length >= 3 && DirectText.IsMatch(query) ? query : null;
        }

        internal static string HistoryQuestion(string input)
        {
            if (!IsPublic(input) || input.Length > 100) return null;
            string query = Regex.Replace(input.Trim().TrimEnd('?', '？', '。').TrimEnd(), @"[。！？!?]+", "，");
            return query.Length >= 2 && DirectText.IsMatch(query) ? query : null;
        }

        internal void SetTask(long task)
        {
            if (taskId == task) return;
            Clear();
            taskId = task;
        }

        string Find(string query)
        {
            double now = GuideDialogue.Clock;
            for (int i = recent.Count - 1; i >= 0; --i)
            {
                var entry = recent[i];
                if (entry.expires <= now) recent.RemoveAt(i);
                else if (entry.query == query) return entry.facts;
            }
            return null;
        }

        internal void CancelLookup() => active?.Cancel();

        internal void Clear()
        {
            CancelLookup();
            recent.Clear();
        }

        // A task switch or interruption cancels both the standalone search
        // and any contextual fallback. Only the owning request disposes it.
        internal CancellationTokenSource BeginLookup(CancellationToken token)
        {
            CancelLookup();
            active = CancellationTokenSource.CreateLinkedTokenSource(token);
            return active;
        }

        internal void EndLookup(CancellationTokenSource owner)
        {
            if (active == owner) active = null;
            owner.Dispose();
        }

        internal async Task<(string facts, string status)> ResolveAsync(GuideTextLlmClient client,
            string query, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            string cached = Find(query);
            if (cached != null) return (cached, "cache");
            TotalDirectCalls++;
            string facts = await client.SearchPublicAsync(query, token);
            token.ThrowIfCancellationRequested();
            if (facts != null)
            {
                if (recent.Count == Capacity) recent.RemoveAt(0);
                recent.Add((query, facts, GuideDialogue.Clock + CacheSeconds));
            }
            return (facts, "direct");
        }
    }
}
