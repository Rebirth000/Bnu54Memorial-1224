using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
using System;

public class VideoBoard : MonoBehaviour
{
    [SerializeField]
    private VideoPlayer _videoPlayer;

    [SerializeField]
    private Button _playButton;

    [SerializeField]
    private Slider _progressSlider;

    [SerializeField]
    private Image _coverImage;

    private bool            _isPlaying;
    private bool            _isDraggingSlider;
    private TextMeshProUGUI _playButtonText;

    private const string PLAY_TEXT  = "| >";
    private const string PAUSE_TEXT = "| |";
    public event Action<VideoBoard> PlaybackChanged;

    private void Awake()
    {
        // 获取播放按钮上的文本组件
        _playButtonText = _playButton.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        // 初始化
        _isPlaying        = false;
        _isDraggingSlider = false;

        // 设置VideoPlayer事件监听
        if (_videoPlayer != null)
        {
            _videoPlayer.loopPointReached += OnVideoEnd;
            _videoPlayer.errorReceived += OnVideoError;
            _videoPlayer.Prepare();
        }

        // 初始化UI
        if (_progressSlider != null)
        {
            _progressSlider.minValue = 0f;
            _progressSlider.maxValue = 1f;
            _progressSlider.value    = 0f;
        }

        // 显示封面
        if (_coverImage != null)
        {
            _coverImage.enabled = true;
        }

        // 设置按钮文本
        UpdatePlayButtonText();
    }

    private void Update()
    {
        // 更新进度条（仅在不拖动时）
        if (_videoPlayer != null && _videoPlayer.isPrepared && !_isDraggingSlider)
        {
            if (_videoPlayer.frameCount > 0)
            {
                float progress = (float) _videoPlayer.frame / (float) _videoPlayer.frameCount;
                if (_progressSlider != null)
                {
                    _progressSlider.SetValueWithoutNotify(progress);
                }
            }
        }
    }

    private void OnDestroy()
    {
        // 移除事件监听
        if (_videoPlayer != null)
        {
            _videoPlayer.loopPointReached -= OnVideoEnd;
            _videoPlayer.errorReceived -= OnVideoError;
        }
    }

    /// <summary>
    /// 播放/暂停视频 - 供Button调用
    /// </summary>
    public void PlayVideo()
    {
        if (_videoPlayer == null || !_videoPlayer.isPrepared)
        {
            Debug.LogWarning("VideoPlayer未准备好");
            return;
        }

        if (IsPlaying())
        {
            PauseVideo();
            return;
        }
        else
        {
            // 播放
            _isPlaying = true;
            PlaybackChanged?.Invoke(this);
            _videoPlayer.Play();

            // 隐藏封面
            if (_coverImage != null)
            {
                _coverImage.enabled = false;
            }
        }

        UpdatePlayButtonText();
    }

    public void PauseVideo()
    {
        if (_videoPlayer != null && _videoPlayer.isPlaying) _videoPlayer.Pause();
        _isPlaying = false;
        UpdatePlayButtonText();
        PlaybackChanged?.Invoke(this);
    }

    /// <summary>
    /// 滑动进度条时调用 - 供Slider的OnValueChanged调用
    /// </summary>
    public void OnSlidingProgress(float value)
    {
        if (_videoPlayer == null || !_videoPlayer.isPrepared)
        {
            return;
        }

        // 设置视频帧位置
        long targetFrame = (long) (value * _videoPlayer.frameCount);
        _videoPlayer.frame = targetFrame;

        // 如果视频正在播放，隐藏封面
        if (value > 0f && _coverImage != null && _coverImage.enabled)
        {
            _coverImage.enabled = false;
        }
    }

    /// <summary>
    /// 开始拖动进度条 - 供Slider的PointerDown事件调用
    /// </summary>
    public void OnBeginDrag()
    {
        _isDraggingSlider = true;
    }

    /// <summary>
    /// 结束拖动进度条 - 供Slider的PointerUp事件调用
    /// </summary>
    public void OnEndDrag()
    {
        _isDraggingSlider = false;
    }

    /// <summary>
    /// 停止播放并重置
    /// </summary>
    public void StopVideo()
    {
        if (_videoPlayer != null)
        {
            _videoPlayer.Stop();
            // Stop releases the prepared resource; prepare again for the next click.
            _videoPlayer.Prepare();
        }

        _isPlaying = false;

        if (_progressSlider != null)
        {
            _progressSlider.SetValueWithoutNotify(0f);
        }

        if (_coverImage != null)
        {
            _coverImage.enabled = true;
        }

        UpdatePlayButtonText();
        PlaybackChanged?.Invoke(this);
    }

    /// <summary>
    /// 获取当前播放状态
    /// </summary>
    public bool IsPlaying()
    {
        return isActiveAndEnabled && _videoPlayer != null && _videoPlayer.isActiveAndEnabled && (_isPlaying || _videoPlayer.isPlaying);
    }

    public bool IsPaused() => isActiveAndEnabled && _videoPlayer != null && _videoPlayer.isPaused;

    private void OnDisable()
    {
        if (_isPlaying || (_videoPlayer != null && _videoPlayer.isPlaying)) PauseVideo();
    }

    private void OnVideoError(VideoPlayer source, string message) => PauseVideo();

    private void OnVideoEnd(VideoPlayer source)
    {
        // 视频播放结束
        _isPlaying = false;
        UpdatePlayButtonText();
        PlaybackChanged?.Invoke(this);

        // 显示封面
        if (_coverImage != null)
        {
            _coverImage.enabled = true;
        }

        // 重置进度条
        if (_progressSlider != null)
        {
            _progressSlider.SetValueWithoutNotify(0f);
        }

        // 重置到开头
        if (_videoPlayer != null)
        {
            _videoPlayer.frame = 0;
        }
    }

    private void UpdatePlayButtonText()
    {
        if (_playButtonText != null)
        {
            _playButtonText.text = _isPlaying ? PAUSE_TEXT : PLAY_TEXT;
        }
        else
        {
            // 尝试使用旧版Text组件
            var textComponent = _playButton?.GetComponentInChildren<Text>();
            if (textComponent != null)
            {
                textComponent.text = _isPlaying ? PAUSE_TEXT : PLAY_TEXT;
            }
        }
    }
}
