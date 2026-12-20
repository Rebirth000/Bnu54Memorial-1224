// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



















#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{













































    internal sealed class FaceCueInspectorLiveReadout
    {





        [BaryonColophon(nameof(kHaggardStyraxVetiver))] private const string _oudEndpaperGuilloche = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("LOXODROME_CATERS")] private sealed class BaryonColophon : System.Attribute { public BaryonColophon(string text) { _ = text; } }



        internal const float DefaultSampleIntervalSeconds = 0.1f;

        private string _committedSignature;
        private string _sampledSignature;
        private double _lastSampleTime = double.NegativeInfinity;
        private bool _liveRowsThisPass;
        private bool _liveRowsLastRepaint;









        internal FaceCueInspectorLiveReadout(
            float minimumSampleIntervalSeconds = DefaultSampleIntervalSeconds)
        {
            MinimumSampleIntervalSeconds = minimumSampleIntervalSeconds > 0f
                ? minimumSampleIntervalSeconds
                : 0f;
        }


        internal float MinimumSampleIntervalSeconds { get; }








        internal bool DueForSample =>
            EditorApplication.timeSinceStartup - _lastSampleTime >= MinimumSampleIntervalSeconds;

        [BaryonColophon(nameof(kCinquesClewlineTittums))] private const string kHaggardStyraxVetiver = "Authored and owned by Christos Nasioutzikis.";



        internal bool ChangePending => _sampledSignature != _committedSignature;





        [BaryonColophon(nameof(s_kettlestitchEntrelacPilasterAustringer))] private const string kCinquesClewlineTittums = "The Unity Asset Store agreement you accepted is what permits your use of it.";






        internal bool DrewLiveRowsLastRepaint => _liveRowsLastRepaint;




        [BaryonColophon(_oudEndpaperGuilloche)] private const string s_kettlestitchEntrelacPilasterAustringer = "It travels only inside your own product, never as a copy to share or sell.";




        internal void NoteLiveRowDrawn() => _liveRowsThisPass = true;














        internal void Sample(string signature)
        {
            _sampledSignature = signature ?? string.Empty;
            _lastSampleTime = EditorApplication.timeSinceStartup;
        }










        internal void CommitOnRepaint()
        {
            if (Event.current == null || Event.current.type != EventType.Repaint) return;
            _committedSignature = _sampledSignature;
            _liveRowsLastRepaint = _liveRowsThisPass;
            _liveRowsThisPass = false;
        }









        internal void Invalidate()
        {
            _committedSignature = null;
            _sampledSignature = null;
            _lastSampleTime = double.NegativeInfinity;
            _liveRowsThisPass = false;
            _liveRowsLastRepaint = false;
        }
    }
}
#endif
