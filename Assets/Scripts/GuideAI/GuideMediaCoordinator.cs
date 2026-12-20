using UnityEngine;

namespace Bnu.GuideAI
{
    [DisallowMultipleComponent]
    public sealed class GuideMediaCoordinator : MonoBehaviour
    {
        GuideStation[] stations;
        GuideMicrophoneInput input;
        VideoBoard currentVideo;
        bool refreshing;
        bool subscribed;

        internal void Bind(GuideStationRegistry registry, GuideMicrophoneInput microphone)
        {
            Unsubscribe();
            stations = registry.stations;
            input = microphone;
            Subscribe();
            Refresh();
        }

        void OnEnable()
        {
            if (stations != null) { Subscribe(); Refresh(); }
        }

        void Subscribe()
        {
            if (subscribed || !isActiveAndEnabled) return;
            foreach (var station in stations)
            {
                if (station.platform != null) station.platform.OccupancyChanged += OnOccupancyChanged;
                if (station.videoBoard != null) station.videoBoard.PlaybackChanged += OnVideoChanged;
            }
            subscribed = true;
        }

        void Unsubscribe()
        {
            if (!subscribed) return;
            subscribed = false;
            foreach (var station in stations)
            {
                if (station.platform != null)
                {
                    station.platform.OccupancyChanged -= OnOccupancyChanged;
                    station.platform.SetAudioAllowed(true);
                }
                if (station.videoBoard != null) station.videoBoard.PlaybackChanged -= OnVideoChanged;
            }
        }

        void OnDisable()
        {
            Unsubscribe();
            if (input != null) input.SetMediaBlock(null);
            currentVideo = null;
        }

        void Update() => Refresh();
        void OnOccupancyChanged() => Refresh();
        void OnVideoChanged(VideoBoard board) => Refresh(board.IsPlaying() ? board : null);

        void Refresh(VideoBoard preferredVideo = null)
        {
            if (!isActiveAndEnabled || stations == null || refreshing || input == null) return;
            refreshing = true;
            try
            {
                if (preferredVideo != null) currentVideo = preferredVideo;
                else if (currentVideo != null && !currentVideo.IsPlaying()) currentVideo = null;

                Platform occupied = null;
                foreach (var station in stations)
                {
                    if (currentVideo == null && station.videoBoard != null && station.videoBoard.IsPlaying())
                        currentVideo = station.videoBoard;
                    if (occupied == null && station.platform != null && station.platform.Occupied)
                        occupied = station.platform;
                }

                bool videoOwnsAudio = currentVideo != null;
                input.SetMediaBlock(videoOwnsAudio ? "视频播放中，暂停视频后可对话" :
                    occupied != null ? "圆台音频优先，离开圆台后可对话" : null);

                foreach (var station in stations)
                {
                    if (station.platform != null && (videoOwnsAudio || station.platform != occupied))
                        station.platform.SetAudioAllowed(false);
                    if (station.videoBoard != null && station.videoBoard != currentVideo && station.videoBoard.IsPlaying())
                        station.videoBoard.PauseVideo();
                }
                if (!videoOwnsAudio && occupied != null) occupied.SetAudioAllowed(true);
            }
            finally { refreshing = false; }
        }
    }
}
