using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Bnu.GuideAI
{
    // Step 13 movement/animation driver. The tour task and player-follow policy belong to step 14.
    [DefaultExecutionOrder(-175)] // Apply navigation head yaw before FaceCueBrain (-150) samples the pose.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator), typeof(NavMeshAgent))]
    public sealed class GuideLocomotion : MonoBehaviour
    {
        public enum MotionState { Disabled, Idle, Walking, Turning, Arrived, Fault }

        [Header("Scene bindings")]
        public GuideStationRegistry stations;
        public RuntimeAnimatorController locomotionController;
        public AnimationClip idleBreath;
        public GuideWalkSection walkStart, walkLoop, walkStopLeft, walkStopRight;
        public AnimationClip leftTurn;
        public AnimationClip rightTurn;
        public AnimationClip turnAround;
        public AnimationClip turnAroundLeft;
        public PositionConstraint positionConstraint;

        [Header("Walking (world metres / seconds)")]
        [Min(.1f), Tooltip("带路时的巡航速度（米/秒），不影响主动走近游客的速度。")]
        public float tourSpeed = 2f;
        [Min(.02f)] public float stoppingDistance = .12f;
        [Min(.01f)] public float animationBlend = .15f;
        [Range(10, 70)] public float turnInPlaceAngle = 35;
        [Min(10)] public float steeringDegreesPerSecond = 100;
        [Min(.01f)] public float endpointTolerance = .35f;

        const float VisitorReplanDistance = .04f;

        [Header("Source turn timing (normalised root yaw, originals remain unchanged)")]
        public AnimationCurve leftYaw = AnimationCurve.Linear(0, 0, 1, 1);
        public AnimationCurve rightYaw = AnimationCurve.Linear(0, 0, 1, 1);
        public AnimationCurve turnAroundYaw = AnimationCurve.Linear(0, 0, 1, 1);
        public AnimationCurve turnAroundLeftYaw = AnimationCurve.Linear(0, 0, 1, 1);

        public MotionState State { get; private set; } = MotionState.Disabled;
        public string Failure { get; private set; }
        public float ActualSpeed { get; private set; }
        public bool HasDestination { get; private set; }
        internal bool FacingVisitor => facingPlayer && !HasDestination;
        internal bool TurningToWait => turning && waitingTurn;
        internal bool VisitorGazeDriven { get; set; }
        public event Action<MotionState> StateChanged;
        public NavMeshAgent Agent => agent;

        Animator animator;
        GuideFootPlacement feet;
        GuideWalkPosture posture;
        NavMeshAgent agent;
        bool started, ownsControl, turning, finalFacing, facingPlayer;
        Vector3 playerFacingPosition;
        Transform waitingHead;
        Quaternion headAnimationRotation;
        bool headOffsetApplied, waitingForVisitor;
        float headYaw, headYawVelocity, bodyTurnDelay, finalLookTime;
        Vector3 headForwardAxis;
        float worldLookYaw;
        bool headAxisReady, wasFacingPlayer;
        int animationState;
        Quaternion destinationFacing, turnStart;
        float turnAngle, initialTurnAngle, turnedYaw, turnProgress, turnElapsed, turnDuration;
        AnimationCurve turnProfile;
        bool halfTurn, waitingTurn;
        float idleTime, blockedWalkTime;
        int nextCorner, walkEndCorner;
        bool visitorApproach;
        GuideWalkCycle gait;
        float loopSpeed;
        bool WalkingClip => animationState == StartHash || animationState == LoopHash ||
            animationState == StopLeftHash || animationState == StopRightHash;
        Vector3[] routeCorners;
        RuntimeAnimatorController previousController;
        bool previousRootMotion, previousConstraintEnabled, previousAgentEnabled;
        AnimatorCullingMode previousCulling;
        Vector3 previousOffset, acquiredPosition, acquiredSourcePosition, destinationPosition;
        readonly List<PlayableDirector> suspendedDirectors = new List<PlayableDirector>();
        static readonly int IdleHash = Animator.StringToHash("Base Layer.Idle");
        static readonly int StartHash = Animator.StringToHash("Base Layer.WalkStart");
        static readonly int LoopHash = Animator.StringToHash("Base Layer.WalkLoop");
        static readonly int StopLeftHash = Animator.StringToHash("Base Layer.WalkStopLeft");
        static readonly int StopRightHash = Animator.StringToHash("Base Layer.WalkStopRight");
        static readonly int StartPhaseHash = Animator.StringToHash("StartPhase");
        static readonly int StopPhaseHash = Animator.StringToHash("StopPhase");
        static readonly int LeftHash = Animator.StringToHash("Base Layer.TurnLeft");
        static readonly int RightHash = Animator.StringToHash("Base Layer.TurnRight");
        static readonly int TurnAroundHash = Animator.StringToHash("Base Layer.TurnAround");
        static readonly int TurnAroundLeftHash = Animator.StringToHash("Base Layer.TurnAroundLeft");
        // The shorter clip can cover a little more than 90 degrees. Avoid
        // playing four little steps for a roughly perpendicular departure.
        const float HalfTurnThreshold = 120f;
        const float WalkingBendLimit = 60f;
        const float SteeringLookAhead = .40f;
        const float FacePlayerTurnAngle = 45f;
        const float WaitLookDelay = .18f;
        const float IdleLookDelay = .35f;
        const float VisitorTurnCorrection = 25f;
        const float ShortCornerDistance = .30f;
        const float MotionHeadLimit = 21f;
        const float VisitorHeadLimit = 30f;
        const float HeadSmoothTime = .20f;
        const float HeadMaxDegreesPerSecond = 95f;
        const float CornerLookAhead = .9f;
        const float FinalLookLeadTime = .14f;
        const float FinalLookMinimumAngle = 8f;
        static readonly int IdlePhaseHash = Animator.StringToHash("IdlePhase");
        static readonly int WalkPhaseHash = Animator.StringToHash("WalkPhase");
        static readonly int TurnRateHash = Animator.StringToHash("TurnRate");
        static readonly int TurnPhaseHash = Animator.StringToHash("TurnPhase");
        static readonly int SpeedHash = Animator.StringToHash("Speed");

        void Awake() { animator = GetComponent<Animator>(); agent = GetComponent<NavMeshAgent>(); }
        void Start() { started = true; AcquireControl(); }
        void OnEnable() { if (started) AcquireControl(); }
        void OnDisable() => ReleaseControl();

        void AcquireControl()
        {
            if (ownsControl) return;
            if (locomotionController == null || idleBreath == null || leftTurn == null || rightTurn == null || turnAround == null || turnAroundLeft == null ||
                walkStart?.Valid(30) != true || walkLoop?.Valid(31) != true ||
                walkStopLeft?.Valid(35) != true || walkStopRight?.Valid(35) != true ||
                !animator.isHuman || animator.avatar == null || !animator.avatar.isValid)
            { Fail("Missing guide locomotion animation configuration or valid humanoid Avatar."); return; }

            float avatarScale = animator.humanScale * Mathf.Abs(transform.lossyScale.y);
            if (avatarScale <= 0) { Fail("Invalid guide scale."); return; }
            gait = new GuideWalkCycle(walkStart, walkLoop, walkStopLeft, walkStopRight, avatarScale);
            loopSpeed = walkLoop.Length * avatarScale / walkLoop.clip.length;
            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            if (!NavMesh.SamplePosition(transform.position, out var hit, endpointTolerance, filter) ||
                Vector2.Distance(new Vector2(hit.position.x, hit.position.z), new Vector2(transform.position.x, transform.position.z)) > .03f)
            { Fail("Guide must start on its road NavMesh. No teleport fallback is used."); return; }

            acquiredPosition = transform.position;
            feet = new GuideFootPlacement(animator);
            posture = new GuideWalkPosture(animator);
            previousController = animator.runtimeAnimatorController;
            previousRootMotion = animator.applyRootMotion;
            previousCulling = animator.cullingMode;
            previousAgentEnabled = agent.enabled;
            if (positionConstraint != null)
            {
                previousConstraintEnabled = positionConstraint.enabled;
                previousOffset = positionConstraint.translationOffset;
                acquiredSourcePosition = positionConstraint.sourceCount == 1
                    ? positionConstraint.GetSource(0).sourceTransform.position : Vector3.zero;
                positionConstraint.enabled = false;
            }
            // Suspend only Directors actually bound to this Animator, including an active preview/test.
            foreach (var root in gameObject.scene.GetRootGameObjects())
                foreach (var director in root.GetComponentsInChildren<PlayableDirector>(true))
                {
                    if (director.playableAsset == null || !director.enabled) continue;
                    foreach (var output in director.playableAsset.outputs)
                        if (director.GetGenericBinding(output.sourceObject) == animator)
                        {
                            director.Stop(); director.enabled = false;
                            suspendedDirectors.Add(director); break;
                        }
                }
            ownsControl = true;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.runtimeAnimatorController = locomotionController;
            agent.updatePosition = true;
            agent.updateRotation = false; // This driver owns facing, timed to the user's turn clips.
            agent.autoTraverseOffMeshLink = false;
            agent.baseOffset = (acquiredPosition.y - hit.position.y) / Mathf.Max(.001f, transform.lossyScale.y);
            agent.stoppingDistance = stoppingDistance;
            agent.enabled = true;
            if (!agent.isOnNavMesh) { Fail("Guide could not bind to its road NavMesh."); return; }
            agent.isStopped = true;
            idleTime = 0;
            animator.SetFloat(IdlePhaseHash, 0);
            animator.SetFloat(WalkPhaseHash, 0);
            animator.SetFloat(TurnRateHash, 1);
            animator.Play(IdleHash, 0, 0);
            animationState = IdleHash;
            Failure = null;
            SetState(MotionState.Idle);
        }

        public OperationResult MoveToStation(StationId station)
        {
            if (stations == null) return new OperationResult(false, "station_registry_missing");
            GuideStation target;
            try { target = stations.Get(station); }
            catch (ArgumentOutOfRangeException) { return new OperationResult(false, "invalid_station"); }
            if (target.stop == null) return new OperationResult(false, "stop_missing");
            return MoveTo(target.stop.position, target.stop.rotation);
        }

        public OperationResult MoveTo(Vector3 position, Quaternion facing) =>
            MoveTo(position, facing, false);

        internal OperationResult MoveToVisitor(Vector3 position, Quaternion facing) =>
            MoveTo(position, facing, true);

        OperationResult MoveTo(Vector3 position, Quaternion facing, bool approachVisitor)
        {
            if (!Application.isPlaying || !isActiveAndEnabled || !ownsControl || !agent.enabled || !agent.isOnNavMesh)
                return new OperationResult(false, "locomotion_unavailable");
            if (!Finite(position.x) || !Finite(position.y) || !Finite(position.z) ||
                !Finite(facing.x) || !Finite(facing.y) || !Finite(facing.z) || !Finite(facing.w) ||
                Quaternion.Dot(facing, facing) < .01f)
                return new OperationResult(false, "invalid_destination");
            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            if (!NavMesh.SamplePosition(position, out var hit, endpointTolerance, filter))
                return new OperationResult(false, "destination_off_road");
            var path = new NavMeshPath();
            if (!NavMesh.CalculatePath(agent.nextPosition, hit.position, filter, path) || path.status != NavMeshPathStatus.PathComplete)
                return new OperationResult(false, "incomplete_path");
            // Validate the replacement before dropping an existing valid route.
            if (!agent.SetPath(path)) return new OperationResult(false, "path_rejected");
            routeCorners = RemoveShortCorners(path.corners, filter);
            visitorApproach = approachVisitor;
            nextCorner = routeCorners.Length > 1 ? 1 : routeCorners.Length;
            destinationFacing = Quaternion.Euler(0, facing.eulerAngles.y, 0);
            destinationPosition = hit.position;
            turning = finalFacing = facingPlayer = false;
            bodyTurnDelay = 0;
            HasDestination = true;
            Failure = null;
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            Play(IdleHash);
            SetState(MotionState.Idle);
            return new OperationResult(true, "path_accepted");
        }

        internal void ExtendVisitorWalk(Vector3 position, Quaternion facing)
        {
            if (!visitorApproach || !HasDestination || !WalkingClip || !gait.CanExtend ||
                nextCorner > walkEndCorner ||
                Planar(position - destinationPosition).sqrMagnitude < VisitorReplanDistance * VisitorReplanDistance)
                return;

            var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
            var path = new NavMeshPath();
            if (!NavMesh.SamplePosition(position, out var hit, endpointTolerance, filter) ||
                !NavMesh.CalculatePath(agent.nextPosition, hit.position, filter, path) ||
                path.status != NavMeshPathStatus.PathComplete) return;

            var corners = RemoveShortCorners(path.corners, filter);
            if (corners.Length < 2 ||
                Vector3.Angle(transform.forward, Planar(corners[1] - agent.nextPosition)) >= turnInPlaceAngle)
                return;

            int end = FindWalkEnd(corners, 1, out float remainingDistance);
            // Replan the road only. A moving visitor must not rescale the current step.
            if (remainingDistance < LegRemaining() + VisitorReplanDistance || !agent.SetPath(path)) return;
            routeCorners = corners;
            nextCorner = 1;
            walkEndCorner = end;
            gait.Extend();
            destinationPosition = hit.position;
            destinationFacing = Quaternion.Euler(0, facing.eulerAngles.y, 0);
        }

        float LegRemaining()
        {
            if (nextCorner > walkEndCorner) return 0;
            float remaining = Planar(routeCorners[nextCorner] - agent.nextPosition).magnitude;
            for (int i = nextCorner + 1; i <= walkEndCorner; i++)
                remaining += Planar(routeCorners[i] - routeCorners[i - 1]).magnitude;
            return remaining;
        }

        static Vector3[] RemoveShortCorners(Vector3[] corners, NavMeshQueryFilter filter)
        {
            if (corners.Length < 3) return corners;
            var kept = new List<Vector3>(corners.Length) { corners[0] };
            const float shortDistanceSquared = ShortCornerDistance * ShortCornerDistance;
            for (int i = 1; i < corners.Length - 1; i++)
            {
                var previous = kept[kept.Count - 1];
                var current = corners[i];
                var next = corners[i + 1];
                bool shortLeg = (current - previous).sqrMagnitude < shortDistanceSquared ||
                                (next - current).sqrMagnitude < shortDistanceSquared;
                if (!shortLeg || NavMesh.Raycast(previous, next, out _, filter))
                    kept.Add(current);
            }
            kept.Add(corners[corners.Length - 1]);
            return kept.ToArray();
        }

        public void StopMovement()
        {
            HasDestination = turning = finalFacing = facingPlayer = false;
            routeCorners = null;
            bodyTurnDelay = 0;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            { agent.isStopped = true; agent.ResetPath(); agent.velocity = Vector3.zero; }
            ActualSpeed = 0;
            if (ownsControl) { animator.SetFloat(SpeedHash, 0); Play(IdleHash); SetState(MotionState.Idle); }
        }

        internal void FacePlayerWhileStopped(Vector3 position, bool waitingDuringTour)
        {
            if (!ownsControl || HasDestination || State == MotionState.Fault) return;
            playerFacingPosition = position;
            facingPlayer = true;
            waitingForVisitor = waitingDuringTour;
        }

        internal void StopFacingPlayer()
        {
            if (!facingPlayer) return;
            facingPlayer = false;
            bodyTurnDelay = 0;
            if (turning && !HasDestination) StopMovement();
        }

        void Update()
        {
            feet?.Restore();
            RestoreWaitingHead();
            posture?.Restore();
            if (!ownsControl || State == MotionState.Fault) return;
            if (!agent.enabled || !agent.isOnNavMesh) { Fail("Guide lost its road NavMesh."); return; }
            SetWalkSpeed(0);
            idleTime = Mathf.Repeat(idleTime + Time.deltaTime, idleBreath.length);
            animator.SetFloat(IdlePhaseHash, idleTime / idleBreath.length);
            if (turning) { AdvanceTurn(); return; }
            if (facingPlayer)
            {
                var playerDirection = Vector3.ProjectOnPlane(playerFacingPosition - transform.position, Vector3.up);
                if (playerDirection.sqrMagnitude < .01f) return;
                float playerAngle = Vector3.SignedAngle(transform.forward, playerDirection, Vector3.up);
                bodyTurnDelay = Mathf.Abs(playerAngle) >= FacePlayerTurnAngle ? bodyTurnDelay + Time.deltaTime : 0;
                // Let an interrupted step land, without a second look-and-wait timer.
                if (!feet.Settling && bodyTurnDelay >= (waitingForVisitor ? WaitLookDelay : IdleLookDelay))
                {
                    bodyTurnDelay = 0;
                    float lookSide = Mathf.DeltaAngle(transform.eulerAngles.y, worldLookYaw);
                    if (Mathf.Abs(playerAngle) >= 178f && Mathf.Abs(lookSide) >= 5f &&
                        Mathf.Sign(playerAngle) != Mathf.Sign(lookSide))
                        playerAngle -= Mathf.Sign(playerAngle) * 360f;
                    StartTurn(playerAngle, waitingForVisitor);
                }
                return;
            }
            if (!HasDestination) return;
            if (finalFacing) { FinishFacing(); return; }
            if (agent.isPathStale)
            { Fail("Navigation path is no longer complete."); return; }

            if (WalkingClip)
            {
                AdvanceWalk();
                return;
            }

            while (nextCorner < routeCorners.Length && Planar(routeCorners[nextCorner] - agent.nextPosition).sqrMagnitude < .000001f)
                nextCorner++;
            if (nextCorner == routeCorners.Length - 1 &&
                Planar(destinationPosition - agent.nextPosition).sqrMagnitude <= stoppingDistance * stoppingDistance)
                nextCorner++;
            if (nextCorner == routeCorners.Length)
            {
                if (Planar(destinationPosition - agent.nextPosition).magnitude > stoppingDistance)
                { Fail("Guide could not reach the end of its road path."); return; }
                finalFacing = true;
                finalLookTime = 0;
                FinishFacing();
                return;
            }

            var direction = Planar(routeCorners[nextCorner] - agent.nextPosition);
            float angle = Vector3.SignedAngle(transform.forward, direction, Vector3.up);
            if (Mathf.Abs(angle) >= turnInPlaceAngle)
            {
                BeginTurn(angle);
                return;
            }
            BeginWalk();
            AdvanceWalk();
        }

        int FindWalkEnd(Vector3[] corners, int start, out float distance)
        {
            int end = start;
            var incoming = Planar(corners[start] - agent.nextPosition);
            distance = incoming.magnitude;
            while (end + 1 < corners.Length)
            {
                var outgoing = Planar(corners[end + 1] - corners[end]);
                // Small bevels on a road corner are part of one continuous
                // walk. Keep every NavMesh waypoint, including the short ones.
                if (Vector3.Angle(incoming, outgoing) >= Mathf.Max(turnInPlaceAngle, WalkingBendLimit)) break;
                distance += outgoing.magnitude;
                incoming = outgoing;
                end++;
            }
            return end;
        }

        void BeginWalk()
        {
            walkEndCorner = FindWalkEnd(routeCorners, nextCorner, out float distance);
            gait.Begin(distance);
            blockedWalkTime = 0;
            SyncWalk();
            SetState(MotionState.Walking);
        }

        void SyncWalk()
        {
            int state, parameter;
            switch (gait.Current)
            {
                case GuideWalkCycle.Part.Start: state = StartHash; parameter = StartPhaseHash; break;
                case GuideWalkCycle.Part.Loop: state = LoopHash; parameter = WalkPhaseHash; break;
                default:
                    state = gait.Current == GuideWalkCycle.Part.StopLeft ? StopLeftHash : StopRightHash;
                    parameter = StopPhaseHash;
                    break;
            }
            animator.SetFloat(parameter, gait.Phase);
            if (animationState == state) return;
            // The regular contacts have matching poses. The short first stride
            // needs a small blend, with its own clock held on the heel strike.
            if (gait.ShortEntry && animationState == StartHash)
            {
                animator.SetFloat(StartPhaseHash, GuideWalkCycle.First / (GuideWalkCycle.First + GuideWalkCycle.Step));
                animator.CrossFadeInFixedTime(state, .115f, 0, 0);
            }
            else if (state == LoopHash && (animationState == StopLeftHash || animationState == StopRightHash))
                animator.CrossFadeInFixedTime(state, .10f, 0, 0);
            else animator.Play(state, 0, gait.Phase);
            animationState = state;
        }

        void AdvanceWalk()
        {
            float dt = Time.deltaTime;
            if (dt <= 0) return;
            float remaining = LegRemaining();
            // Retime the whole gait, including the root travel curve. Keep real
            // time for measured velocity, obstacle checks and visitor approaches.
            float walkDt = dt;
            if (!visitorApproach && tourSpeed > 0)
                walkDt *= Mathf.Min(1.9f, tourSpeed / (loopSpeed * gait.Stride));
            float requested = gait.Advance(walkDt, remaining);
            SyncWalk();
            // Consume only the small numerical remainder at the final sample.
            if (gait.Complete && Mathf.Abs(remaining - requested) < .015f) requested = remaining;
            float travelled = MoveAlongRoad(requested, walkDt);
            if (!RecordWalkProgress(requested, travelled, dt) || !gait.Complete) return;
            if (nextCorner == walkEndCorner && Planar(routeCorners[nextCorner] - agent.nextPosition).sqrMagnitude <= .000225f)
                nextCorner++;
            if (nextCorner <= walkEndCorner)
            { Fail("The guide could not finish this section of its road path."); return; }
            // Both stops end in the exact first idle pose. Cross-fading the
            // imported clips here would reintroduce their different reference
            // heights after the last frame of foot placement.
            feet.CompleteWalk();
            idleTime = 0;
            animator.SetFloat(IdlePhaseHash, 0);
            animator.Play(IdleHash, 0, 0);
            animationState = IdleHash;
        }


        bool RecordWalkProgress(float requested, float travelled, float dt)
        {
            SetWalkSpeed(travelled / dt);
            blockedWalkTime = requested > .005f && travelled < requested * .25f && nextCorner <= walkEndCorner
                ? blockedWalkTime + dt : 0;
            if (blockedWalkTime <= .35f) return true;
            Fail("The guide's road movement is blocked.");
            return false;
        }

        float MoveAlongRoad(float distance, float walkDt)
        {
            float travelled = 0;
            bool steered = false;
            while (nextCorner <= walkEndCorner)
            {
                var from = agent.nextPosition;
                var offset = Planar(routeCorners[nextCorner] - from);
                float left = offset.magnitude;
                if (left <= .002f)
                {
                    nextCorner++;
                    continue;
                }
                if (distance <= 0) break;
                var direction = offset / left;
                if (!steered)
                {
                    // Preview the next bend for the body, but move the feet
                    // along the path itself. Consume only one turn budget per frame.
                    var heading = WalkHeading(left, direction);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation,
                        Quaternion.LookRotation(heading), steeringDegreesPerSecond * walkDt);
                    steered = true;
                }
                float step = Mathf.Min(distance, left);
                agent.Move(direction * step);
                travelled += Planar(agent.nextPosition - from).magnitude;
                distance -= step;
                if (Planar(routeCorners[nextCorner] - agent.nextPosition).sqrMagnitude > .000004f) break;
                nextCorner++;
            }
            return travelled;
        }

        Vector3 WalkHeading(float distanceToCorner, Vector3 incoming)
        {
            if (nextCorner >= walkEndCorner || distanceToCorner >= SteeringLookAhead)
                return incoming;
            Vector3 outgoing = Planar(routeCorners[nextCorner + 1] - routeCorners[nextCorner]);
            if (outgoing.sqrMagnitude < .0001f) return incoming;
            // Aim halfway through the bend at its apex. Finish the turn on
            // the outgoing leg so the body doesn't turn sideways too early.
            float blend = .5f * (1 - distanceToCorner / SteeringLookAhead);
            return Vector3.Slerp(incoming, outgoing.normalized, blend);
        }

        static Vector3 Planar(Vector3 value) => Vector3.ProjectOnPlane(value, Vector3.up);

        void SetWalkSpeed(float value)
        {
            ActualSpeed = value;
            animator.SetFloat(SpeedHash, value);
        }

        void BeginTurn(float angle) => StartTurn(angle, false);

        void StartTurn(float angle, bool responsive)
        {
            agent.isStopped = true; agent.velocity = Vector3.zero;
            turning = true; turnElapsed = 0;
            turnStart = transform.rotation;
            float magnitude = Mathf.Abs(angle);
            halfTurn = magnitude >= HalfTurnThreshold;
            waitingTurn = facingPlayer && waitingForVisitor;
            bool left = angle < 0;
            initialTurnAngle = turnAngle = angle;
            turnedYaw = turnProgress = 0f;
            var clip = halfTurn ? (left ? turnAroundLeft : turnAround) : (left ? leftTurn : rightTurn);
            turnProfile = halfTurn ? (left ? turnAroundLeftYaw : turnAroundYaw) : (left ? leftYaw : rightYaw);
            turnDuration = clip.length;
            if (responsive || halfTurn)
            {
                float targetDuration = halfTurn
                    ? Mathf.Lerp(1.55f, 1.93f, Mathf.InverseLerp(90f, 180f, magnitude))
                    : Mathf.Lerp(1.18f, 1.50f, Mathf.InverseLerp(turnInPlaceAngle, 90f, magnitude));
                turnDuration = Mathf.Min(turnDuration, targetDuration);
            }
            // Drive the Animator and root yaw from the same retimed clip phase.
            animator.SetFloat(TurnRateHash, clip.length / turnDuration);
            if (halfTurn) animator.SetFloat(TurnPhaseHash, 0);
            var turnState = halfTurn
                ? (left ? TurnAroundLeftHash : TurnAroundHash)
                : (left ? LeftHash : RightHash);
            Play(turnState, true);
            SetState(MotionState.Turning);
        }

        void AdvanceTurn()
        {
            turnElapsed += Time.deltaTime;
            float phase = Mathf.Clamp01(turnElapsed / turnDuration);
            if (halfTurn) animator.SetFloat(TurnPhaseHash, phase);
            float progress = phase >= 1 ? 1f : Mathf.Max(turnProgress, Mathf.Clamp01(turnProfile.Evaluate(phase)));
            if (facingPlayer && progress < .8f && (halfTurn || phase < .42f))
            {
                var direction = Planar(playerFacingPosition - transform.position);
                if (direction.sqrMagnitude >= .01f)
                {
                    float bearing = Vector3.SignedAngle(turnStart * Vector3.forward, direction, Vector3.up);
                    float delta = Mathf.DeltaAngle(initialTurnAngle, bearing);
                    float target = initialTurnAngle + Mathf.Clamp(delta, -VisitorTurnCorrection, VisitorTurnCorrection);
                    float sign = Mathf.Sign(initialTurnAngle);
                    // Absorb nearby target movement without reversing a planted turn.
                    target = sign * Mathf.Max(turnedYaw * sign, target * sign);
                    turnAngle = Mathf.MoveTowards(turnAngle, target, steeringDegreesPerSecond * Time.deltaTime);
                }
            }

            if (progress > turnProgress)
            {
                // Redistribute the remaining yaw across the remaining clip without restarting it.
                turnedYaw = Mathf.Lerp(turnedYaw, turnAngle, (progress - turnProgress) / (1f - turnProgress));
                turnProgress = progress;
                transform.rotation = turnStart * Quaternion.Euler(0, turnedYaw, 0);
            }
            // Both feet have landed before the last 8% of a half turn.
            // Blend the Humanoid reference pose back during that still tail,
            // before WalkStart takes over on the next navigation tick.
            if (halfTurn && turnDuration - turnElapsed <= Mathf.Min(animationBlend, turnDuration * .08f))
                Play(IdleHash);
            if (phase < 1) return;
            turning = false;
            Play(IdleHash);
            SetState(MotionState.Idle);
        }

        void LateUpdate()
        {
            if (!ownsControl || !animator.isHuman) return;
            bool walking = WalkingClip && HasDestination;
            feet.Apply(gait, walking, turning, walking ? routeCorners[walkEndCorner] : transform.position);
            posture.Apply(gait, walking, animationBlend);
            // The last contact stays fixed through the fade to idle. Walking
            // owns both feet starting at its first sample.
            bool finishingTurn = !turning && turnDuration > 0 && turnElapsed >= turnDuration &&
                                 animationState == IdleHash && animator.IsInTransition(0);
            if (turning || finishingTurn)
                feet.PlaceTurn(turnStart, turnAngle, Mathf.Clamp01(turnElapsed / turnDuration), halfTurn);
            else
                turnDuration = 0;
            if (waitingHead == null) waitingHead = animator.GetBoneTransform(HumanBodyBones.Head);
            if (waitingHead == null) return;
            if (!headAxisReady)
            {
                headForwardAxis = waitingHead.InverseTransformDirection(transform.forward);
                headAxisReady = true;
            }
            var animatedForward = waitingHead.TransformDirection(headForwardAxis);
            float animatedYaw = Mathf.Atan2(animatedForward.x, animatedForward.z) * Mathf.Rad2Deg;
            float bodyYaw = transform.eulerAngles.y;
            float headTarget;
            if (facingPlayer)
            {
                if (!wasFacingPlayer) worldLookYaw = animatedYaw + headYaw;
                var direction = playerFacingPosition - waitingHead.position;
                float targetYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
                // Keep the bearing for turn direction and the fallback even when FaceCue
                // already drives the neck and head. Fade out our additive yaw in that case.
                worldLookYaw = Mathf.LerpAngle(worldLookYaw, targetYaw, 1 - Mathf.Exp(-6 * Time.deltaTime));
                float limit = waitingForVisitor && !turning && bodyTurnDelay > 0 ? 14f : VisitorHeadLimit;
                worldLookYaw = bodyYaw + Mathf.Clamp(Mathf.DeltaAngle(bodyYaw, worldLookYaw), -limit, limit);
                headTarget = VisitorGazeDriven ? 0f : Mathf.DeltaAngle(animatedYaw, worldLookYaw);
            }
            else
            {
                float lead = Mathf.Clamp(MotionLookAngle(), -MotionHeadLimit, MotionHeadLimit);
                float animatedOffset = Mathf.DeltaAngle(bodyYaw, animatedYaw);
                headTarget = (lead - animatedOffset) * Mathf.Clamp01(Mathf.Abs(lead) / 8f);
            }
            // These clips already lead with the eyes and head. Ease out any previous look offset.
            if (turning && halfTurn)
            {
                // Hand the pre-turn glance to the clip as its own head lead grows.
                float lead = waitingTurn ? Mathf.Sign(turnAngle) * 14f : 0f;
                float authored = Mathf.DeltaAngle(bodyYaw, animatedYaw) * Mathf.Sign(turnAngle);
                headTarget = lead * (1 - Mathf.SmoothStep(0, 1, authored / 14f)) *
                             (1 - Mathf.SmoothStep(0, 1, turnElapsed / .32f));
            }
            if (Time.deltaTime > 0f)
                headYaw = Mathf.SmoothDampAngle(headYaw, headTarget, ref headYawVelocity, HeadSmoothTime,
                    HeadMaxDegreesPerSecond, Time.deltaTime);
            wasFacingPlayer = facingPlayer;
            if (Mathf.Abs(headYaw) < .05f) return;
            headAnimationRotation = waitingHead.localRotation;
            waitingHead.rotation = Quaternion.AngleAxis(headYaw, Vector3.up) * waitingHead.rotation;
            headOffsetApplied = true;
        }

        void RestoreWaitingHead()
        {
            if (headOffsetApplied && waitingHead != null) waitingHead.localRotation = headAnimationRotation;
            headOffsetApplied = false;
        }

        float MotionLookAngle()
        {
            // The turn clip already has a preparation phase. Lead with the head during that time.
            if (turning) return turnAngle - turnedYaw;
            if (finalFacing) return Mathf.DeltaAngle(transform.eulerAngles.y, destinationFacing.eulerAngles.y);
            if (!HasDestination || !WalkingClip || nextCorner >= routeCorners.Length) return 0;

            var upcoming = Planar(routeCorners[nextCorner] - agent.nextPosition);
            float angle = Vector3.SignedAngle(transform.forward, upcoming, Vector3.up);
            float lookAhead = 1 - upcoming.magnitude / CornerLookAhead;
            if (lookAhead <= 0 || nextCorner + 1 >= routeCorners.Length) return angle;

            var outgoing = Planar(routeCorners[nextCorner + 1] - routeCorners[nextCorner]);
            float cornerAngle = Vector3.SignedAngle(transform.forward, outgoing, Vector3.up);
            return Mathf.LerpAngle(angle, cornerAngle, lookAhead);
        }

        void FinishFacing()
        {
            float angle = Mathf.DeltaAngle(transform.eulerAngles.y, destinationFacing.eulerAngles.y);
            if (Mathf.Abs(angle) >= turnInPlaceAngle)
            {
                StartTurn(angle, !visitorApproach);
                return;
            }
            if (Mathf.Abs(angle) >= FinalLookMinimumAngle && finalLookTime < FinalLookLeadTime)
            {
                finalLookTime += Time.deltaTime;
                return;
            }
            float adjustmentSpeed = visitorApproach ? 60f : steeringDegreesPerSecond;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, destinationFacing, adjustmentSpeed * Time.deltaTime);
            if (Quaternion.Angle(transform.rotation, destinationFacing) > .5f) return;
            transform.rotation = destinationFacing;
            agent.ResetPath();
            HasDestination = finalFacing = false;
            Play(IdleHash);
            SetState(MotionState.Arrived); // The tour controller also checks the player's viewing zone.
        }

        void Play(int state, bool restart = false)
        {
            if (animationState == state && !restart) return;
            if (state == IdleHash)
            {
                idleTime = 0;
                animator.SetFloat(IdlePhaseHash, 0);
            }
            animator.CrossFadeInFixedTime(state, animationBlend, 0, 0);
            animationState = state;
        }

        void Fail(string reason)
        {
            StopMovement(); Failure = reason; SetState(MotionState.Fault);
            Debug.LogError("Guide locomotion: " + reason, this);
        }
        void SetState(MotionState state)
        { if (State == state) return; State = state; StateChanged?.Invoke(state); }
        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        void ReleaseControl()
        {
            feet?.Restore();
            feet = null;
            RestoreWaitingHead();
            posture?.Restore();
            posture = null;
            headYaw = headYawVelocity = bodyTurnDelay = 0;
            wasFacingPlayer = headAxisReady = false;
            if (!ownsControl) return;
            StopMovement();
            agent.enabled = previousAgentEnabled;
            animator.runtimeAnimatorController = previousController;
            animator.applyRootMotion = previousRootMotion;
            animator.cullingMode = previousCulling;
            if (positionConstraint != null)
            {
                // Restore the authored controller without pulling a moved character back to its old anchor.
                var source = positionConstraint.sourceCount == 1 ? positionConstraint.GetSource(0).sourceTransform : null;
                var sourceDelta = source != null ? source.position - acquiredSourcePosition : Vector3.zero;
                positionConstraint.translationOffset = previousOffset + transform.position - acquiredPosition - sourceDelta;
                positionConstraint.enabled = previousConstraintEnabled;
            }
            foreach (var director in suspendedDirectors) if (director != null) director.enabled = true;
            suspendedDirectors.Clear();
            ownsControl = false; SetState(MotionState.Disabled);
        }

    }
}
