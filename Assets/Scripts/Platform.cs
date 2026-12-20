// ------------------------------------------------------------
// @file       Platform.cs
// @brief
// @author     zheliku
// @Modified   2025-12-21 15:59:58
// @Copyright  Copyright (c) 2025, zheliku
// ------------------------------------------------------------


using System;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    readonly HashSet<Collider> players = new HashSet<Collider>();
    AudioSource source;
    bool allowed = true;
    bool started;
    bool paused;

    public bool Occupied => isActiveAndEnabled && players.Count > 0;
    public event Action OccupancyChanged;

    void Awake() => source = GetComponentInChildren<AudioSource>();
    void OnTriggerEnter(Collider other) => Track(other);
    void OnTriggerStay(Collider other) => Track(other);

    void Track(Collider other)
    {
        if (!isActiveAndEnabled || !other.CompareTag("Player") || !players.Add(other) || players.Count != 1) return;
        OccupancyChanged?.Invoke();
        UpdateAudio();
    }

    void OnTriggerExit(Collider other)
    {
        if (players.Remove(other) && players.Count == 0) Vacated();
    }

    void FixedUpdate()
    {
        if (players.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy) != 0 && players.Count == 0)
            Vacated();
    }

    void OnDisable()
    {
        players.Clear();
        Vacated();
    }

    void Vacated()
    {
        if (source != null) source.Stop();
        started = paused = false;
        OccupancyChanged?.Invoke();
    }

    public void SetAudioAllowed(bool value)
    {
        if (allowed == value) return;
        allowed = value;
        UpdateAudio();
    }

    void UpdateAudio()
    {
        if (!Occupied || source == null || !source.isActiveAndEnabled) return;
        if (!allowed)
        {
            if (source.isPlaying) { source.Pause(); paused = true; }
            return;
        }
        if (paused) { source.UnPause(); paused = false; }
        else if (!started)
        {
            source.Play();
            started = true;
        }
    }
}
