namespace Bnu.GuideAI
{
    public sealed partial class GuideDialogue
    {
        // The model selects get_status. Only the live protocol supplies route facts.
        string BuildStatusReply()
        {
            string destination = protocol.State == GuideState.Idle || protocol.State == GuideState.Cancelled
                ? null : registry.Get(protocol.Destination)?.VisitorName;
            string target = string.IsNullOrWhiteSpace(destination) ? "目的地" : destination;
            return protocol.State switch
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
        }
    }
}
