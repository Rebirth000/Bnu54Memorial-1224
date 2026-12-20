/************************************************************************************
Filename    :   OVRLipSyncContext.cs
Content     :   Interface to Oculus Lip-Sync engine
Created     :   August 6th, 2015
Copyright   :   Copyright Facebook Technologies, LLC and its affiliates.
                All rights reserved.

Licensed under the Oculus Audio SDK License Version 3.3 (the "License");
you may not use the Oculus Audio SDK except in compliance with the License,
which is provided at the time of installation or download, or which
otherwise accompanies this software in either electronic or hard copy form.

You may obtain a copy of the License at

https://developer.oculus.com/licenses/audio-3.3/

Unless required by applicable law or agreed to in writing, the Oculus Audio SDK
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
************************************************************************************/
using UnityEngine;


// FaceCue: works without an AudioSource for the lines FaceCue feeds it, a microphone still needs one

//-------------------------------------------------------------------------------------
// ***** OVRLipSyncContextBase
//
/// <summary>
/// OVRLipSyncContextBase interfaces into the Oculus phoneme recognizer.
/// This component should be added into the scene once for each Audio Source.
///
/// </summary>
public class OVRLipSyncContextBase : MonoBehaviour
{
    // * * * * * * * * * * * * *
    // Public members
    public AudioSource audioSource = null;

    [Tooltip("Which lip sync provider to use for viseme computation.")]
    public OVRLipSync.ContextProviders provider = OVRLipSync.ContextProviders.Enhanced;
    [Tooltip("Enable DSP offload on supported Android devices.")]
    public bool enableAcceleration = true;

    // * * * * * * * * * * * * *
    // Private members
    private OVRLipSync.Frame frame = new OVRLipSync.Frame();
    private uint context = 0;    // 0 is no context

    private int _smoothing;
    public int Smoothing
    {
        set
        {
            OVRLipSync.Result result =
                OVRLipSync.SendSignal(context, OVRLipSync.Signals.VisemeSmoothing, value, 0);

            if (result != OVRLipSync.Result.Success)
            {
                if (result == OVRLipSync.Result.InvalidParam)
                {
                    Debug.LogError("OVRLipSyncContextBase.SetSmoothing: A viseme smoothing" +
                        " parameter is invalid, it should be between 1 and 100!");
                }
                else
                {
                    Debug.LogError("OVRLipSyncContextBase.SetSmoothing: An unexpected" +
                        " error occured.");
                }
            }

            _smoothing = value;
        }
        get
        {
            return _smoothing;
        }
    }

    public uint Context
    {
        get
        {
            return context;
        }
    }

    protected OVRLipSync.Frame Frame
    {
        get
        {
            return frame;
        }
    }

    /// <summary>
    /// Awake this instance.
    /// </summary>
    void Awake()
    {
        // Cache the audio source we are going to be using to pump data to the SR
        if (!audioSource)
        {
            audioSource = GetComponent<AudioSource>();
        }

        lock (this)
        {
            if (context == 0 && CreateContextOnAwake)
            {
                if (OVRLipSync.CreateContext(ref context, provider, wantedRate, enableAcceleration)
                    != OVRLipSync.Result.Success)
                {
                    Debug.LogError("OVRLipSyncContextBase.Start ERROR: Could not create" +
                        " Phoneme context.");
                    return;
                }
                contextRate = wantedRate;
            }
        }
    }

    // FaceCue addition: the sample rate contexts are made for, as OVRLipSync.CreateContext takes it (0 for the rate the
    // engine started at). A context hears its audio at the rate it was made for, so audio at another rate reaches it at
    // the wrong pitch. A line starts only on a context made for its own rate, and one made for another rate is let go.
    private int wantedRate;
    private int contextRate;
    private int spareRate;
    private int pendingRate;

    /// <summary>
    /// FaceCue addition: the sample rate, as <see cref="OVRLipSync.CreateContext(ref uint, OVRLipSync.ContextProviders, int, bool)"/>
    /// takes it, that the next contexts are made for. 0 for the rate the engine started at.
    /// </summary>
    public int ContextSampleRate
    {
        get { return wantedRate; }
        set { wantedRate = value < 0 ? 0 : value; }
    }

    /// <summary>FaceCue addition: true when the context in use was made for <see cref="ContextSampleRate"/>.</summary>
    public bool ContextMatchesRate
    {
        get { return context != 0 && contextRate == wantedRate; }
    }


    // FaceCue addition: whether Awake creates the first context. A subclass that makes its first context where its own
    // settings put it, or needs none while another thread recognizes for it, turns this off. A property rather than a
    // field, since Awake runs inside AddComponent before any caller can set one.
    protected virtual bool CreateContextOnAwake => true;

    // FaceCue addition: per-utterance context recreation. Resetting a context that has
    // processed real speech measurably does not restore created-fresh behavior (it emits
    // phantom visemes over silence for a few hundred ms), while a freshly created context
    // is clean from its first frame in every measurement. Same creation parameters as Awake.
    public void RecreateContext()
    {
        lock (this)
        {
            if (context != 0)
            {
                OVRLipSync.DestroyContext(context);
                context = 0;
            }
            if (OVRLipSync.CreateContext(ref context, provider, wantedRate, enableAcceleration)
                != OVRLipSync.Result.Success)
            {
                Debug.LogError("OVRLipSyncContextBase.RecreateContext ERROR: Could not create" +
                    " Phoneme context.");
            }
            contextRate = wantedRate;
            contextHeardAudio = false;
        }
    }

    // FaceCue addition: whether the current context has recognized any audio. One that has not is exactly as clean as a
    // freshly created one, so a line can start on it without paying for another create. Set from whichever thread
    // processes audio, and only ever from false to true until a new context replaces it.
    private volatile bool contextHeardAudio;

    /// <summary>Marks the current context as having recognized audio, so the next line starts on a fresh one.</summary>
    protected void NoteContextHeardAudio()
    {
        contextHeardAudio = true;
    }

    // FaceCue addition: where the creation above happens. Creating a context takes a few milliseconds of native
    // work, and a line that starts with one to create pays that out of its first frame. Two settings move it:
    // building the next one in the background, and keeping one prepared ahead of the line that needs it. A prepared
    // context has heard no audio, which is the one state the recognizer has never produced a phantom from, so
    // adopting one is behaviorally identical to recreating.

    /// <summary>Prepares contexts on a background thread rather than on the frame that needs one.</summary>
    public bool PrepareInBackground;

    /// <summary>Keeps a prepared context waiting, so the next line can start on it immediately.</summary>
    public bool KeepSpareReady;

    /// <summary>
    /// Frees a replaced context on a background thread rather than on the frame it is replaced.
    /// </summary>
    /// <remarks>
    /// Applies where a used context is thrown away after something else has taken over: adopting a prepared one, and
    /// letting go of the used one for a pause. The synchronous recreate frees and creates in one step on the calling
    /// thread either way, since that is the path a character asks for by preparing on the main thread.
    /// </remarks>
    public bool FreeInBackground;

    private uint spareContext;
    private System.Threading.Tasks.Task<uint> pendingContext;
    private bool awaitingCleanContext;

    /// <summary>
    /// True while this recognizer has no clean context to work with, because one is still being prepared.
    /// </summary>
    /// <remarks>Reading it also adopts a prepared context the moment one is ready, so callers poll it per frame.</remarks>
    public bool WaitingForCleanContext
    {
        get
        {
            HarvestPreparedContext();
            return awaitingCleanContext;
        }
    }

    /// <summary>True when a clean context is available now or can be prepared for this line.</summary>
    public bool CanProvideCleanContext => context != 0 || spareContext != 0 || pendingContext != null || PrepareInBackground;

    /// <summary>
    /// Starts a line on a clean context: adopts a prepared one, starts preparing one in the background, or creates
    /// one here and now.
    /// </summary>
    /// <remarks>
    /// When preparation runs in the background this returns before the context exists and
    /// <see cref="WaitingForCleanContext"/> reads true until it arrives, so the caller can hold its audio back
    /// rather than feed the used context it would otherwise still be holding.
    /// </remarks>
    public void BeginCleanContextForLine()
    {
        HarvestPreparedContext();

        // a context that has recognized nothing yet is already clean: the one made at startup, a spare a pause swapped
        // in, or the one a background recognizer never used. it has to be made for this line's rate too
        if (context != 0 && !contextHeardAudio && contextRate == wantedRate)
        {
            awaitingCleanContext = false;
            PrepareSpareIfWanted();
            return;
        }

        // FaceCue addition: a spare or a pending context made for another rate cannot serve this line
        if (spareContext != 0 && spareRate != wantedRate)
        {
            FreeContext(spareContext);
            spareContext = 0;
        }
        if (pendingContext != null && pendingRate != wantedRate) DiscardPendingContext();

        if (spareContext != 0)
        {
            AdoptContext(spareContext, spareRate);
            spareContext = 0;
            awaitingCleanContext = false;
            PrepareSpareIfWanted();
            return;
        }

        if (pendingContext != null)
        {
            awaitingCleanContext = true;
            return;
        }

        if (PrepareInBackground)
        {
            awaitingCleanContext = true;
            pendingContext = StartContextCreation();
            return;
        }

        RecreateContext();
        awaitingCleanContext = false;
        PrepareSpareIfWanted();
    }

    /// <summary>
    /// Starts preparing the next context when one is wanted and none is on the way. Call between lines.
    /// </summary>
    public void PrepareSpareIfWanted()
    {
        if (!KeepSpareReady || spareContext != 0 || pendingContext != null || awaitingCleanContext) return;

        if (PrepareInBackground)
        {
            pendingContext = StartContextCreation();
            return;
        }

        uint prepared = 0;
        if (OVRLipSync.CreateContext(ref prepared, provider, wantedRate, enableAcceleration) == OVRLipSync.Result.Success)
        {
            spareContext = prepared;
            spareRate = wantedRate;
        }
    }

    /// <summary>
    /// Settles this recognizer for a pause on one context: a prepared one takes the place of the used one when there is
    /// one, and the used one stays otherwise.
    /// </summary>
    /// <remarks>
    /// The used context would be thrown away by the next line in any case, so swapping a prepared one in keeps the same
    /// amount allocated and lets the next line start on it at once. Without a prepared one, the used context is kept:
    /// a recognizer left with none has no way back to one, since a line on the main thread and the audio callback
    /// both start from an existing context.
    /// </remarks>
    public void SettleForPause()
    {
        HarvestPreparedContext();
        if (spareContext == 0) return;

        uint spare = spareContext;
        spareContext = 0;
        AdoptContext(spare, spareRate);
    }

    /// <summary>
    /// Stops preparing contexts ahead and frees every prepared one, leaving this recognizer on its plainest setup.
    /// </summary>
    /// <remarks>
    /// For a recognizer being restarted from scratch. A context still being prepared on another thread is freed there
    /// when it finishes, and nothing adopts it. The context in use is left for the caller.
    /// </remarks>
    public void DropPreparedContexts()
    {
        PrepareInBackground = false;
        KeepSpareReady = false;
        FreeInBackground = false;
        awaitingCleanContext = false;

        if (spareContext != 0)
        {
            OVRLipSync.DestroyContext(spareContext);
            spareContext = 0;
        }

        DiscardPendingContext();
    }

    // FaceCue addition: walks away from a context still being prepared on another thread, which frees it there when it
    // arrives, and nothing adopts it
    private void DiscardPendingContext()
    {
        var pending = pendingContext;
        pendingContext = null;
        pending?.ContinueWith(task =>
        {
            if (task.Status == System.Threading.Tasks.TaskStatus.RanToCompletion && task.Result != 0)
                OVRLipSync.DestroyContext(task.Result);
        });
    }

    // a context created off any component, so a worker thread can build one. the worker touches no Unity API, only
    // the native engine, which accepts creation from any thread
    private System.Threading.Tasks.Task<uint> StartContextCreation()
    {
        var contextProvider = provider;
        bool acceleration = enableAcceleration;
        int rate = wantedRate;
        pendingRate = rate;
        return System.Threading.Tasks.Task.Run(() =>
        {
            uint prepared = 0;
            return OVRLipSync.CreateContext(ref prepared, contextProvider, rate, acceleration)
                == OVRLipSync.Result.Success ? prepared : 0;
        });
    }

    /// <summary>
    /// Takes up a context prepared in the background once it has arrived: it becomes the context a waiting line starts
    /// on, or the spare otherwise. Does nothing while none is pending or it is still being prepared.
    /// </summary>
    protected void HarvestPreparedContext()
    {
        if (pendingContext == null || !pendingContext.IsCompleted) return;

        uint prepared = pendingContext.Status == System.Threading.Tasks.TaskStatus.RanToCompletion
            ? pendingContext.Result : 0;
        int preparedRate = pendingRate;
        pendingContext = null;

        if (prepared == 0)
        {
            // the background attempt failed, so fall back to creating one here rather than leaving the line mute
            if (awaitingCleanContext)
            {
                RecreateContext();
                awaitingCleanContext = false;
            }
            return;
        }

        // FaceCue addition: one made for a rate no longer wanted is let go, and a waiting line gets one made for its own
        if (preparedRate != wantedRate)
        {
            FreeContext(prepared);
            if (awaitingCleanContext)
            {
                if (PrepareInBackground) pendingContext = StartContextCreation();
                else
                {
                    RecreateContext();
                    awaitingCleanContext = false;
                }
            }
            return;
        }

        if (awaitingCleanContext)
        {
            AdoptContext(prepared, preparedRate);
            awaitingCleanContext = false;
            PrepareSpareIfWanted();
        }
        else
        {
            spareContext = prepared;
            spareRate = preparedRate;
        }
    }

    private void AdoptContext(uint prepared, int preparedRate)
    {
        uint used;
        lock (this)
        {
            used = context;
            context = prepared;
            contextRate = preparedRate;
            contextHeardAudio = false;
        }
        FreeContext(used);
        frame.Reset();
    }

    // the used context is already out of this component's hands by the time it gets here, so nothing can feed it while
    // a worker frees it
    private void FreeContext(uint used)
    {
        if (used == 0) return;
        if (FreeInBackground)
            System.Threading.Tasks.Task.Run(() => OVRLipSync.DestroyContext(used));
        else
            OVRLipSync.DestroyContext(used);
    }

    /// <summary>
    /// Raises the destroy event.
    /// </summary>
    void OnDestroy()
    {
        // Create the context that we will feed into the audio buffer
        lock (this)
        {
            if (context != 0)
            {
                if (OVRLipSync.DestroyContext(context) != OVRLipSync.Result.Success)
                {
                    Debug.LogError("OVRLipSyncContextBase.OnDestroy ERROR: Could not delete" +
                        " Phoneme context.");
                }
            }
        }

        // FaceCue addition: a prepared context is native memory nothing else holds a handle to, and one still being
        // prepared arrives after this component is gone. Both are freed here, the in-flight one by waiting for it,
        // which is the few milliseconds it had left
        if (spareContext != 0)
        {
            OVRLipSync.DestroyContext(spareContext);
            spareContext = 0;
        }

        if (pendingContext != null)
        {
            uint prepared = 0;
            try { prepared = pendingContext.Result; }
            catch (System.Exception) { }
            if (prepared != 0) OVRLipSync.DestroyContext(prepared);
            pendingContext = null;
        }
    }

    // * * * * * * * * * * * * *
    // Public Functions

    /// <summary>
    /// Gets the current phoneme frame (lock and copy current frame to caller frame)
    /// </summary>
    /// <returns>error code</returns>
    /// <param name="inFrame">In frame.</param>
    public OVRLipSync.Frame GetCurrentPhonemeFrame()
    {
        return frame;
    }

    /// <summary>
    /// Sets a given viseme id blend weight to a given amount
    /// </summary>
    /// <param name="viseme">Integer viseme ID</param>
    /// <param name="amount">Integer viseme amount</param>
    public void SetVisemeBlend(int viseme, int amount)
    {
        OVRLipSync.Result result =
            OVRLipSync.SendSignal(context, OVRLipSync.Signals.VisemeAmount, viseme, amount);

        if (result != OVRLipSync.Result.Success)
        {
            if (result == OVRLipSync.Result.InvalidParam)
            {
                Debug.LogError("OVRLipSyncContextBase.SetVisemeBlend: Viseme ID is invalid.");
            }
            else
            {
                Debug.LogError("OVRLipSyncContextBase.SetVisemeBlend: An unexpected" +
                    " error occured.");
            }
        }
    }

    /// <summary>
    /// Sets a given viseme id blend weight to a given amount
    /// </summary>
    /// <param name="amount">Integer viseme amount</param>
    public void SetLaughterBlend(int amount)
    {
        OVRLipSync.Result result =
            OVRLipSync.SendSignal(context, OVRLipSync.Signals.LaughterAmount, amount, 0);

        if (result != OVRLipSync.Result.Success)
        {
            Debug.LogError("OVRLipSyncContextBase.SetLaughterBlend: An unexpected" +
                " error occured.");
        }
    }

    /// <summary>
    /// Resets the context.
    /// </summary>
    /// <returns>error code</returns>
    public OVRLipSync.Result ResetContext()
    {
        // Reset visemes to silence etc.
        frame.Reset();

        return OVRLipSync.ResetContext(context);
    }
}
