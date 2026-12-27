using System;
using UnityEngine;
using UnityEngine.AI;

namespace Bnu.GuideAI
{
    [DisallowMultipleComponent]
    public sealed class GuideTourNavigation : MonoBehaviour, IGuideNavigation
    {
        [SerializeField, Min(.1f)] float waitDistance = 6f;
        [SerializeField, Min(0)] float resumeDistance = 4f;
        [SerializeField, Min(.1f)] float visitorDistance = 3f;
        [SerializeField, Min(.1f)] float playerRoadSnap = .65f;
        [SerializeField, Min(1)] float stuckSeconds = 6f;
        [SerializeField, Min(.1f)] float minimumApproachTravel = 1f;

        const float ApproachStartDelay = .5f;
        const float ApproachCloseMargin = .45f;
        const float CornerSnapLimit = 1.5f;
        const float CornerGraceSeconds = 1.5f;

        public GuideSessionProtocol Protocol { get; } = new GuideSessionProtocol();
        public string Failure { get; private set; }
        public bool Available => Ready && locomotion.Agent != null && locomotion.Agent.enabled && locomotion.Agent.isOnNavMesh;
        public float PlayerRoadDistance { get; private set; } = float.PositiveInfinity;
        internal bool WaitingForProximity => waitingForProximity;
        internal bool WaitingAtDestination => atDestination && Protocol.State == GuideState.WaitingForPlayer;
        public event Action<GuideEvent> StatusChanged
        {
            add => Protocol.Changed += value;
            remove => Protocol.Changed -= value;
        }

        GuideStationRegistry stations;
        GuideLocomotion locomotion;
        GuideStation destination;
        NavMeshPath playerPath, stationPath;
        float lastRoadContact = float.NegativeInfinity;
        bool atDestination;
        bool waitingForProximity;
        Vector3 progressPosition;
        float progressTime;
        float nextFollowCheck;
        GuideMicrophoneInput conversation;
        bool approachingPlayer;
        float approachEligibleSince = -1f;
        float nextApproachCheck;
        Vector3 approachProgressPosition;
        float approachProgressTime;
        float approachRetryAt;

        internal void Bind(GuideStationRegistry registry, GuideLocomotion driver)
        {
            stations = registry;
            locomotion = driver;
            playerPath = new NavMeshPath();
            stationPath = new NavMeshPath();
            conversation = GetComponent<GuideMicrophoneInput>();
        }

        public OperationResult GoTo(StationId station, long task)
        {
            if (task != Protocol.TaskId) return Reject("stale_task");
            if (!Ready) return Reject("navigation_unavailable");
            if (destination?.id == station && (Protocol.State == GuideState.Moving ||
                Protocol.State == GuideState.WaitingForPlayer || Protocol.State == GuideState.Paused))
                return new OperationResult(true, "destination_already_active");
            GuideStation target;
            try { target = stations.Get(station); }
            catch (ArgumentOutOfRangeException) { return Reject("invalid_station"); }
            var result = locomotion.MoveToStation(station);
            if (!result.Accepted) return result;
            approachingPlayer = false;
            approachEligibleSince = -1f;

            destination = target;
            atDestination = waitingForProximity = false;
            // A reroute changes the target, not the visitor's last verified contact.
            if (Protocol.State != GuideState.Moving) lastRoadContact = float.NegativeInfinity;
            Failure = null;
            ResetProgress();
            Protocol.Begin(station, target.HasVideo);
            CheckFollowing();
            return result;
        }

        public OperationResult Pause(long task)
        {
            if (task != Protocol.TaskId) return Reject("stale_task");
            if (!Ready || destination == null || !Protocol.Pause(task)) return Reject("cannot_pause");
            approachingPlayer = false;
            approachEligibleSince = -1f;
            locomotion.StopMovement();
            return new OperationResult(true, "paused");
        }

        public OperationResult Resume(long task)
        {
            if (task != Protocol.TaskId) return Reject("stale_task");
            bool recovering = Protocol.State == GuideState.Error;
            if (!Ready || destination == null || (!recovering && Protocol.State != GuideState.Paused))
                return Reject("cannot_resume");
            StopApproachingPlayer();

            if (!atDestination)
            {
                // Revalidate even when the player is still too far away to start walking.
                var result = locomotion.MoveToStation(destination.id);
                if (!result.Accepted) { Failure = result.Reason; return result; }
                RefreshPlayerDistance(followCheck: true);
                float threshold = waitingForProximity ? ResumeThreshold : waitDistance;
                waitingForProximity = PlayerRoadDistance > threshold;
                if (waitingForProximity) locomotion.StopMovement();
            }

            Failure = null;
            if (recovering) Protocol.Recover(task, true);
            Protocol.Resume(task);
            if (!atDestination)
            {
                if (waitingForProximity) Protocol.WaitForPlayer(task);
                else if (Protocol.State == GuideState.WaitingForPlayer) Protocol.ViewerReady(task);
            }
            ResetProgress();
            return new OperationResult(true, waitingForProximity ? "waiting_for_player" : "resumed");
        }

        public void Cancel(long task)
        {
            if (task != Protocol.TaskId || destination == null) return;
            approachingPlayer = false;
            approachEligibleSince = -1f;
            if (locomotion != null) locomotion.StopMovement();
            destination = null;
            atDestination = waitingForProximity = false;
            Failure = null;
            PlayerRoadDistance = float.PositiveInfinity;
            Protocol.Cancel();
        }

        public void ReportFailure(string reason)
        {
            if (destination == null || Protocol.State == GuideState.Error) return;
            Failure = reason;
            if (locomotion != null) locomotion.StopMovement();
            Protocol.Fail();
        }

        void OnDisable()
        {
            StopApproachingPlayer();
            if (locomotion != null) locomotion.StopFacingPlayer();
            ReportFailure("navigation_disabled");
        }

        void Update()
        {
            UpdateVisitorAttention();
            var state = Protocol.State;
            if (destination == null || (state != GuideState.Moving && state != GuideState.WaitingForPlayer)) return;
            if (!Ready) { ReportFailure("navigation_unavailable"); return; }
            if (locomotion.State == GuideLocomotion.MotionState.Fault)
            { ReportFailure(locomotion.Failure ?? "navigation_fault"); return; }

            if (state == GuideState.Moving && locomotion.State == GuideLocomotion.MotionState.Arrived)
            {
                atDestination = true;
                waitingForProximity = false;
                Protocol.Arrive(Protocol.TaskId, true, true, PlayerReadyAtDestination());
                return;
            }

            if (state == GuideState.Moving)
            {
                if (!locomotion.HasDestination) { ReportFailure("route_lost"); return; }
                if ((locomotion.transform.position - progressPosition).sqrMagnitude >= .04f) ResetProgress();
                else if (Time.time - progressTime >= stuckSeconds) { ReportFailure("guide_stuck"); return; }
            }

            // Sampling the current position also handles QuickJump and other teleport sources.
            // Replanning in mid-pivot discards a planted foot and snaps the
            // swinging leg back to idle. Recheck proximity as soon as the
            // waiting turn lands, using the visitor's latest position.
            if (locomotion.TurningToWait || Time.time < nextFollowCheck) return;
            nextFollowCheck = Time.time + .15f;
            if (atDestination)
            {
                if (PlayerReadyAtDestination()) Protocol.ViewerReady(Protocol.TaskId);
                return;
            }
            CheckFollowing();
        }

        void CheckFollowing()
        {
            RefreshPlayerDistance(followCheck: true);
            long task = Protocol.TaskId;
            if (Protocol.State == GuideState.Moving && PlayerRoadDistance > waitDistance)
            {
                locomotion.StopMovement();
                waitingForProximity = true;
                Protocol.WaitForPlayer(task);
            }
            else if (Protocol.State == GuideState.WaitingForPlayer && PlayerRoadDistance <= ResumeThreshold)
            {
                StopApproachingPlayer();
                var result = locomotion.MoveToStation(destination.id);
                if (!result.Accepted) { ReportFailure(result.Reason); return; }
                waitingForProximity = false;
                ResetProgress();
                Protocol.ViewerReady(task);
            }
        }

        void UpdateVisitorAttention()
        {
            if (!Ready) { StopApproachingPlayer(); return; }
            var state = Protocol.State;
            // Keep the station position and exhibit-facing pose throughout the arrival sequence.
            bool arrivalPending = atDestination && Protocol.Stage != ArrivalStage.Complete;
            bool canAttend = state != GuideState.Moving && state != GuideState.Error &&
                state != GuideState.Media && !arrivalPending &&
                locomotion.State != GuideLocomotion.MotionState.Fault;
            if (!canAttend)
            {
                StopApproachingPlayer();
                locomotion.StopFacingPlayer();
                return;
            }

            bool waitingDuringTour = state == GuideState.WaitingForPlayer && !atDestination;
            // A route was accepted, then paused until the spoken invitation settles.
            // Do not start an unrelated idle turn in the middle of the nod / palm.
            if (conversation && conversation.AwaitingDeparture(conversation.ApprovedReply))
            {
                StopApproachingPlayer();
                locomotion.StopFacingPlayer();
                return;
            }
            if (conversation != null && !conversation.VisitorApproachAllowed)
            {
                StopApproachingPlayer();
                locomotion.FacePlayerWhileStopped(stations.ViewPosition, waitingDuringTour);
                return;
            }
            if (approachingPlayer && !locomotion.HasDestination) approachingPlayer = false;
            if (!approachingPlayer) locomotion.FacePlayerWhileStopped(stations.ViewPosition, waitingDuringTour);
            if (Time.time < nextApproachCheck) return;
            RefreshPlayerDistance();
            // While waiting on a route, don't walk back into the resume zone on our own.
            float approachDistance = waitingDuringTour ? waitDistance : visitorDistance;
            // Near the braking zone a stale goal makes the guide slow down and
            // speed up again while the visitor is still moving away.
            bool nearStop = approachingPlayer && PlayerRoadDistance < approachDistance + 1f;
            nextApproachCheck = Time.time + (nearStop ? .08f : .25f);
            if (float.IsInfinity(PlayerRoadDistance) ||
                (approachingPlayer && PlayerRoadDistance < approachDistance - ApproachCloseMargin))
            {
                StopApproachingPlayer();
                locomotion.FacePlayerWhileStopped(stations.ViewPosition, waitingDuringTour);
                return;
            }
            if (approachingPlayer)
            {
                if ((locomotion.transform.position - approachProgressPosition).sqrMagnitude >= .04f)
                {
                    approachProgressPosition = locomotion.transform.position;
                    approachProgressTime = Time.time;
                }
                else if (locomotion.State != GuideLocomotion.MotionState.Turning &&
                         Time.time - approachProgressTime >= stuckSeconds)
                {
                    StopApproachingPlayer();
                    approachRetryAt = Time.time + stuckSeconds;
                    return;
                }
            }

            float remaining = PlayerRoadDistance - approachDistance;
            float minimumTravel = Mathf.Max(minimumApproachTravel, locomotion.stoppingDistance + .05f);
            if (!approachingPlayer)
            {
                if (remaining < minimumTravel || Time.time < approachRetryAt)
                {
                    approachEligibleSince = -1f;
                    return;
                }
                if (approachEligibleSince < 0) approachEligibleSince = Time.time;
                if (Time.time - approachEligibleSince < ApproachStartDelay ||
                    locomotion.State == GuideLocomotion.MotionState.Turning) return;
            }
            else if (remaining <= 0 || locomotion.State != GuideLocomotion.MotionState.Walking) return;

            // Measure the actual route separately from the visitor's off-mesh snap distance.
            Vector3 target = locomotion.Agent.nextPosition;
            float travel = 0;
            foreach (var corner in playerPath.corners)
            {
                float length = Vector3.Distance(target, corner);
                float step = Mathf.Min(length, remaining - travel);
                target = Vector3.MoveTowards(target, corner, step);
                travel += step;
                if (step < length || travel >= remaining) break;
            }
            Vector3 facing = Vector3.ProjectOnPlane(stations.ViewPosition - target, Vector3.up);
            Quaternion rotation = facing.sqrMagnitude > .001f ? Quaternion.LookRotation(facing) : locomotion.transform.rotation;
            if (approachingPlayer)
            {
                locomotion.ExtendVisitorWalk(target, rotation);
                return;
            }
            if (travel < minimumTravel) return;
            approachEligibleSince = -1f;
            var result = locomotion.MoveToVisitor(target, rotation);
            if (!result.Accepted)
            {
                StopApproachingPlayer();
                approachRetryAt = Time.time + 1;
                return;
            }
            approachProgressPosition = locomotion.transform.position;
            approachProgressTime = Time.time;
            approachingPlayer = true;
        }

        void StopApproachingPlayer()
        {
            approachEligibleSince = -1f;
            if (!approachingPlayer) return;
            approachingPlayer = false;
            if (locomotion != null) locomotion.StopMovement();
        }

        void RefreshPlayerDistance(bool followCheck = false)
        {
            PlayerRoadDistance = float.PositiveInfinity;
            var agent = locomotion.Agent;
            if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;
            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            Vector3 origin = agent.nextPosition;
            Vector3 player = PlayerGroundPosition;
            bool onRoad = NavMesh.SamplePosition(player, out var hit, playerRoadSnap, filter);
            if (onRoad) PlayerRoadDistance = RoadDistance(origin, hit.position, player, filter, playerPath);

            // A viewing area can be outside the road or next to a disconnected island.
            // Its own stop is a known access point, even after the destination changes.
            if (PlayerRoadDistance > visitorDistance)
            {
                foreach (var station in stations.stations)
                {
                    if (station == null || !station.stop || !station.ContainsViewer(player) ||
                        !NavMesh.SamplePosition(station.stop.position, out var stop, locomotion.endpointTolerance, filter))
                        continue;
                    // Follow the connected side of the road towards the viewer. Avoid
                    // counting a detour back to the stop after walking past the viewer.
                    Vector3 access = stop.position;
                    if (NavMesh.Raycast(stop.position, player, out var boundary, filter) &&
                        (boundary.position - player).sqrMagnitude < (stop.position - player).sqrMagnitude)
                        access = Vector3.MoveTowards(boundary.position, stop.position, .02f);
                    float viaStop = RoadDistance(origin, access, player, filter, stationPath);
                    if (float.IsInfinity(viaStop) && access != stop.position)
                        viaStop = RoadDistance(origin, stop.position, player, filter, stationPath);
                    if (viaStop >= PlayerRoadDistance) continue;
                    PlayerRoadDistance = viaStop;
                    // Visitor approach must follow the path that supplied the distance.
                    (playerPath, stationPath) = (stationPath, playerPath);
                }
            }

            // Idle attention must not keep a paused walk's corner grace alive.
            if (!followCheck) return;
            // Resume and ViewerReady both remeasure before changing the state to Moving.
            if (PlayerRoadDistance <= waitDistance)
            {
                lastRoadContact = Time.time;
                return;
            }

            // A follower cutting a corner can briefly leave the narrow road. Only
            // bridge a missed sample during a walk, never a disconnected or long path.
            // Recompute the full distance each time. This cannot renew its own grace.
            if (waitingForProximity || Protocol.State == GuideState.Error || onRoad ||
                !float.IsInfinity(PlayerRoadDistance) ||
                Time.time - lastRoadContact > CornerGraceSeconds ||
                !NavMesh.SamplePosition(player, out var edge, CornerSnapLimit, filter) ||
                Mathf.Abs(edge.position.y - player.y) > playerRoadSnap) return;
            if (Physics.Linecast(edge.position + Vector3.up, player + Vector3.up, out var obstacle,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                !obstacle.transform.IsChildOf(stations.playerRoot)) return;
            PlayerRoadDistance = RoadDistance(origin, edge.position, player, filter, playerPath);
        }

        static float RoadDistance(Vector3 origin, Vector3 access, Vector3 player,
            NavMeshQueryFilter filter, NavMeshPath path)
        {
            if (!NavMesh.CalculatePath(origin, access, filter, path) ||
                path.status != NavMeshPathStatus.PathComplete) return float.PositiveInfinity;
            float distance = Vector3.ProjectOnPlane(player - access, Vector3.up).magnitude;
            Vector3 previous = origin;
            foreach (var corner in path.corners)
            {
                distance += Vector3.Distance(previous, corner);
                previous = corner;
            }
            return distance + Vector3.Distance(previous, access);
        }

        Vector3 PlayerGroundPosition
        {
            get
            {
                Vector3 view = stations.ViewPosition;
                return new Vector3(view.x, stations.Position.y, view.z);
            }
        }

        bool PlayerReadyAtDestination()
        {
            if (destination.ContainsViewer(PlayerGroundPosition)) return true;
            RefreshPlayerDistance();
            return PlayerRoadDistance <= visitorDistance;
        }
        bool Ready => isActiveAndEnabled && stations != null && stations.playerRoot != null && locomotion != null && locomotion.isActiveAndEnabled;
        float ResumeThreshold => Mathf.Min(resumeDistance, waitDistance - .05f);
        void ResetProgress() { progressTime = Time.time; progressPosition = locomotion.transform.position; }
        static OperationResult Reject(string reason) => new OperationResult(false, reason);
    }
}
