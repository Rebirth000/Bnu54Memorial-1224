using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Bnu.GuideAI
{
    public sealed partial class GuideDialogue
    {
        // A visitor's conversation outlives individual navigation tasks. Never
        // retain a GuideReply (which owns PCM), model messages or tool payloads.
        const int VisitorTurnLimit = 6;
        readonly List<VisitorTurn> textHistory = new(VisitorTurnLimit);
        long clarificationTurn = -1;

        sealed class VisitorTurn
        {
            internal long Turn;
            internal string User, Category;
            internal string Heard = "";
            internal string Playback = "未播";
        }

        // The first approved piece opens a turn. Generation, repair and synthesis
        // cannot mark any text as heard. Automatic narration never opens a turn.
        void RememberVisitor(long turn, string input, string piece, string action)
        {
            if (turn != currentTurn) throw new OperationCanceledException();
            if (string.IsNullOrWhiteSpace(input) || string.IsNullOrWhiteSpace(piece)) return;
            if (textHistory.Count > 0 && textHistory[textHistory.Count - 1].Turn == turn) return;
            if (textHistory.Count == VisitorTurnLimit)
            {
                if (textHistory[0].Turn == clarificationTurn) pending = null;
                textHistory.RemoveAt(0);
            }
            if (action == "clarify")
            {
                pending = null;
                clarificationTurn = turn;
            }
            textHistory.Add(new VisitorTurn {
                Turn = turn, User = input,
                Category = action switch {
                    "answer" => null,
                    "clarify" => "澄清",
                    "introduce" => "介绍",
                    "off_topic" or "repeat_request" => "提示",
                    "get_status" => "历史进度",
                    _ => "历史操作"
                }
            });
        }

        void RecordVisitorPlayback(GuideReply reply, string heardText, bool complete)
        {
            if (reply.ArrivalTicket.HasValue || textHistory.Count == 0) return;
            var item = textHistory[textHistory.Count - 1];
            if (item.Turn != reply.Turn || reply.Turn != currentTurn) return;
            item.Heard = heardText ?? "";
            item.Playback = complete ? "已播完" : "中断";
        }

        // Return a snapshot for the current user message, never instructions,
        // prior tool calls, navigation authority or a source of live state.
        internal JArray VisitorHistory()
        {
            var history = new JArray();
            foreach (var item in textHistory)
            {
                var data = new JObject {
                    ["游客"] = item.User, ["导游"] = item.Heard, ["播放"] = item.Playback
                };
                if (item.Category != null) data["类别"] = item.Category;
                history.Add(data);
            }
            return history;
        }

        // Called after stopping input and playback on handover or shutdown.
        // A barge-in or a destination change is not a visitor boundary.
        internal void ResetVisitorSession()
        {
            Invalidate();
            textHistory.Clear();
            pending = null;
            heard.Clear();
            heardArrival.Clear();
            partial = null;
            clarificationTurn = preserveContextTurn = -1;
            departureTurn = departureTask = departureGeneration = -1;
            WebSearch.Clear();
        }
    }
}
