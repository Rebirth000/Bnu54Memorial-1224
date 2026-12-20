using System;

namespace Bnu.GuideAI
{
    public readonly struct GuideEvent
    {
        public readonly string Kind;
        public readonly long Task, Turn, Generation;
        public readonly StationId Station;
        public readonly GuideState State;
        public readonly ArrivalStage Stage;
        public GuideEvent(string kind, long task, long turn, long generation, StationId station, GuideState state, ArrivalStage stage)
        { Kind=kind; Task=task; Turn=turn; Generation=generation; Station=station; State=state; Stage=stage; }
    }
    public readonly struct OperationResult
    {
        public readonly bool Accepted;
        public readonly string Reason;
        public OperationResult(bool accepted, string reason) { Accepted=accepted; Reason=reason; }
    }
    public interface IGuideNavigation
    {
        OperationResult GoTo(StationId station, long task);
        OperationResult Pause(long task);
        OperationResult Resume(long task);
        void Cancel(long task);
        event Action<GuideEvent> StatusChanged;
    }
}
