using System;
using UnityEngine;
using UnityEngine.Video;

namespace Bnu.GuideAI
{
    public enum StationId { MayFourth, DecemberNinth, LuXun, MarchEighteenth }
    public enum ArrivalStage { History, Platform, VideoInvitation, Complete }
    public interface IPlayerLocation { Vector3 Position { get; } Vector3 ViewPosition { get; } }

    [Serializable]
    public sealed class GuideStation
    {
        public StationId id;
        public string displayName;
        public string topic;
        public Transform monument;
        public Platform platform;
        public VideoBoard videoBoard;
        public VideoPlayer videoPlayer;
        public Transform stop;
        public Transform viewingCenter;
        [Min(0.1f)] public float viewingRadius = 1.2f;
        public bool HasVideo => videoBoard != null && videoPlayer != null;
        internal string VisitorName => id switch
        {
            StationId.MayFourth => "五四运动纪念碑",
            StationId.DecemberNinth => "一二九纪念碑",
            StationId.LuXun => "鲁迅纪念碑",
            StationId.MarchEighteenth => "三一八纪念碑",
            _ => displayName
        };
        internal string ArrivalOpening => "这里就是" + VisitorName;
        public string ExhibitGesture(ArrivalStage stage)
        {
            Transform target = stage == ArrivalStage.Platform ? platform?.transform :
                stage == ArrivalStage.VideoInvitation && HasVideo ? videoBoard.transform : null;
            if (!target || !stop) return null;
            var direction = Vector3.ProjectOnPlane(target.position - stop.position, Vector3.up).normalized;
            float side = Vector3.Dot(stop.right, direction);
            return Mathf.Abs(side) < .35f ? null : side < 0 ? "GuideExhibit_Left" : "GuideExhibit_Right";
        }

        public bool ContainsViewer(Vector3 position)
        {
            if (viewingCenter == null) return false;
            var delta = position - viewingCenter.position;
            return new Vector2(delta.x, delta.z).sqrMagnitude <= viewingRadius * viewingRadius
                && Mathf.Abs(delta.y) < 2f;
        }
    }

    public sealed class GuideStationRegistry : MonoBehaviour, IPlayerLocation
    {
        public Transform playerRoot;
        public Transform playerView;
        public GuideStation[] stations = Array.Empty<GuideStation>();
        public Vector3 Position => playerRoot != null ? playerRoot.position : throw new InvalidOperationException("Player root is not bound.");
        public Vector3 ViewPosition => playerView != null ? playerView.position : Position;
        public GuideStation Get(StationId id)
        {
            foreach (var station in stations) if (station.id == id) return station;
            throw new ArgumentOutOfRangeException(nameof(id));
        }
    }
}
