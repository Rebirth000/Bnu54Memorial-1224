using System;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    public sealed partial class GuideDialogue
    {
        const string StatusSlot = "{现场状态}";

        // These complete, read-only questions also work if the model mislabels the intent.
        // Requests that combine a question with an operation still go through semantic routing.
        static bool IsExplicitProgressQuestion(string input) =>
            Regex.IsMatch(Regex.Replace(input ?? "", @"\s+", ""),
                @"\A(?:请问[，,]?)?(?:(?:我们|咱们|你|您|导游)?(?:现在|目前)?(?:走到(?:哪儿|哪里|哪)|(?:在)?(?:哪儿|哪里|哪)|到(?:哪儿|哪里|哪)|到了(?:吗|没有)?|是不是已经到了|(?:是)?在等我(?:靠近)?(?:吗)?)|(?:导览|导航|带路)(?:的)?(?:进度|状态)(?:怎么样|如何)?)(?:了|呢|呀|吗)?[?？。！!]*\z");

        string BuildStatusReply(JToken wording)
        {
            string destination = protocol.State == GuideState.Idle || protocol.State == GuideState.Cancelled
                ? null : registry.Get(protocol.Destination)?.VisitorName;
            string target = string.IsNullOrWhiteSpace(destination) ? "目的地" : destination;
            string facts = protocol.State switch
            {
                GuideState.Moving => $"我们正在前往{target}，还没有到达。",
                GuideState.WaitingForPlayer when protocol.HasReachedDestination =>
                    $"我已经到{target}了，正在这里等您。您沿路靠近就好。",
                GuideState.WaitingForPlayer =>
                    $"我还在去{target}的路上，现在停下来等您靠近。您沿路往我这边走就好。",
                GuideState.Paused when protocol.HasReachedDestination =>
                    $"我已经到{target}了，当前导览已暂停。",
                GuideState.Paused => $"前往{target}的带路已暂停，还没有到达。您准备好后可以让我继续带路。",
                GuideState.Arrived or GuideState.Speaking or GuideState.Media => $"我已经到{target}了。",
                GuideState.Cancelled => "这次带路已经结束，目前没有正在进行的路线。",
                GuideState.Error => "这条路线暂时走不了，我现在停下了。",
                _ => "目前还没开始带路。您可以告诉我想去哪座纪念碑。"
            };

            if (wording is JArray items)
                wording = items.Count == 1 ? items[0] : null;
            string template = wording?.Type == JTokenType.String ? ((string)wording).Trim() : null;
            if (template == null || !template.EndsWith(StatusSlot, StringComparison.Ordinal))
                return facts;

            // The optional lead-in is non-factual. No untrusted route claim reaches TTS.
            string opening = template.Substring(0, template.Length - StatusSlot.Length);
            return opening switch
            {
                "我跟您说一下，" or "我给您说说现在的情况。" => opening + facts,
                _ => facts
            };
        }
    }
}
