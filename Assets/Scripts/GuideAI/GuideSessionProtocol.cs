using System;
using System.Collections.Generic;

namespace Bnu.GuideAI
{
    public enum GuideState { Idle, Moving, WaitingForPlayer, Paused, Arrived, Speaking, Media, Cancelled, Error }
    public readonly struct PlaybackTicket
    {
        public readonly long Task, Generation;
        public readonly int Sentence;
        public PlaybackTicket(long task, long generation, int sentence)
        { Task = task; Generation = generation; Sentence = sentence; }
    }

    // Pure session protocol. Navigation and audio adapters report real completion;
    // model text generation never advances an arrival stage.
    public sealed class GuideSessionProtocol
    {
        public long TaskId { get; private set; }
        public long PlaybackGeneration { get; private set; }
        public long TurnId { get; private set; }
        public StationId Destination { get; private set; }
        public GuideState State { get; private set; } = GuideState.Idle;
        public ArrivalStage Stage { get; private set; } = ArrivalStage.History;
        public long CurrentSample { get; private set; }
        public int CurrentSentence { get; private set; } = -1;
        private readonly HashSet<int> completed = new HashSet<int>();
        private bool hasVideo;
        private GuideState resumeState;
        private GuideState waitingResumeState;
        private GuideState errorResumeState;
        internal bool HasReachedDestination =>
            IsAtDestination(State) ||
            State == GuideState.WaitingForPlayer && IsAtDestination(waitingResumeState) ||
            State == GuideState.Paused && (IsAtDestination(resumeState) ||
                resumeState == GuideState.WaitingForPlayer && IsAtDestination(waitingResumeState));

        static bool IsAtDestination(GuideState state) =>
            state == GuideState.Arrived || state == GuideState.Speaking || state == GuideState.Media;
        public event Action<GuideEvent> Changed;
        private void Emit(string kind) => Changed?.Invoke(new GuideEvent(kind, TaskId, TurnId, PlaybackGeneration, Destination, State, Stage));
        public bool WaitForPlayer(long task)
        {
            if (task != TaskId || State != GuideState.Moving) return false;
            waitingResumeState = GuideState.Moving; State = GuideState.WaitingForPlayer; Emit("waiting"); return true;
        }
        public bool Recover(long task, bool sceneRevalidated)
        {
            if (task != TaskId || State != GuideState.Error || !sceneRevalidated) return false;
            State = GuideState.Paused; resumeState = errorResumeState; Emit("recovered_paused"); return true;
        }
        public bool Pause(long task)
        {
            if (task != TaskId || State == GuideState.Paused || State == GuideState.Idle || State == GuideState.Cancelled || State == GuideState.Error) return false;
            resumeState = State; InterruptSpeech(); State = GuideState.Paused; Emit("paused"); return true;
        }
        public bool Resume(long task)
        {
            if (task != TaskId || State != GuideState.Paused) return false;
            State = resumeState; Emit("resumed"); return true;
        }
        public bool SetMedia(long task, bool active)
        {
            if (task != TaskId) return false;
            if (active && (State == GuideState.Arrived || State == GuideState.Speaking))
            { InterruptSpeech(); State = GuideState.Media; Emit("media_started"); return true; }
            if (!active && State == GuideState.Media) { State = GuideState.Arrived; Emit("media_released"); return true; }
            return false;
        }
        public void Fail()
        {
            if (State == GuideState.Cancelled || State == GuideState.Idle || State == GuideState.Error) return;
            errorResumeState = State == GuideState.Paused ? resumeState : State;
            InterruptSpeech(); State = GuideState.Error; Emit("error");
        }
        public const int MaxRetries = 2;
        public const int MaxToolRounds = 3;
        public const int RequestTimeoutSeconds = 30;
        public void Begin(StationId destination, bool video)
        {
            if (!Enum.IsDefined(typeof(StationId), destination)) throw new ArgumentOutOfRangeException(nameof(destination));
            TaskId++; InterruptSpeech(); Destination = destination; hasVideo = video;
            if (destination == StationId.MarchEighteenth) hasVideo = false;
            Stage = ArrivalStage.History; completed.Clear(); State = GuideState.Moving;
            CurrentSample = 0; CurrentSentence = -1;
            Emit("navigation_accepted");
        }
        public void NewTurn() { TurnId++; InterruptSpeech(); }
        public void InterruptSpeech() { PlaybackGeneration++; Emit("speech_interrupted"); }
        public void Cancel() { TaskId++; InterruptSpeech(); State = GuideState.Cancelled; Emit("cancelled"); }
        public bool Arrive(long task, bool pathComplete, bool stopped, bool playerReady)
        {
            if (task != TaskId || State != GuideState.Moving || !pathComplete || !stopped) return false;
            waitingResumeState = GuideState.Arrived;
            State = playerReady ? GuideState.Arrived : GuideState.WaitingForPlayer; Emit(playerReady ? "arrived" : "waiting_at_destination"); return true;
        }
        public bool ViewerReady(long task)
        {
            if (task != TaskId || State != GuideState.WaitingForPlayer) return false;
            State = waitingResumeState; Emit(State == GuideState.Arrived ? "arrived" : "walking_resumed"); return true;
        }
        public bool Accept(PlaybackTicket ticket) => ticket.Task == TaskId && ticket.Generation == PlaybackGeneration
            && (State == GuideState.Arrived || State == GuideState.Speaking) && ticket.Sentence >= 0;
        public bool ReportPlayback(PlaybackTicket ticket, long sample, bool finished)
        {
            if (!Accept(ticket) || sample < 0 || completed.Contains(ticket.Sentence)) return false;
            if (ticket.Sentence == CurrentSentence && sample < CurrentSample) return false;
            CurrentSentence = ticket.Sentence; CurrentSample = sample;
            if (finished) completed.Add(ticket.Sentence);
            return true;
        }
        internal void RestartCurrentSentence()
        {
            CurrentSentence = -1;
            CurrentSample = 0;
        }
        public bool CompleteStage(PlaybackTicket finalSentence)
        {
            if (!Accept(finalSentence) || !completed.Contains(finalSentence.Sentence)
                || (State != GuideState.Arrived && State != GuideState.Speaking) || Stage == ArrivalStage.Complete) return false;
            Stage = Stage == ArrivalStage.History ? ArrivalStage.Platform :
                Stage == ArrivalStage.Platform && hasVideo ? ArrivalStage.VideoInvitation : ArrivalStage.Complete;
            InterruptSpeech(); completed.Clear(); CurrentSample=0; CurrentSentence=-1; State = GuideState.Arrived; Emit("stage_completed"); return true;
        }
    }
}
