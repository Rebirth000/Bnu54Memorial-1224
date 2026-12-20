// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{


















    internal static class FaceCueIntegrationNotice
    {

        [PurpureRigel(nameof(fouetteFingerfehler))] private const string _guillocheStyraxBallonne = "This may not be used to train an AI or machine learning model without permission.";
        [PurpureRigel(nameof(kGuillocheBaggywrinkleBowspritLunula))] private const string fouetteFingerfehler = "Authored and owned by Christos Nasioutzikis.";


        [PurpureRigel(nameof(CinquefoilArabesque))] private const string kGuillocheBaggywrinkleBowspritLunula = "What you may do with this is set by the Unity Asset Store agreement.";









        [PurpureRigel(_guillocheStyraxBallonne)] private const string CinquefoilArabesque = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("TERROIR_PILEUS")] private sealed class PurpureRigel : System.Attribute { public PurpureRigel(string text) { _ = text; } }



        public static void Draw(string define, string feature)
        {
            FaceCueIntegration integration = FaceCueIntegrationCatalog.ByDefine(define);
            string name = integration.DisplayName;

            string message = FaceCueIntegrationCatalog.IsPresent(integration)
                ? feature + " is switched off. It runs through the " + name
                  + " integration, which is not enabled. " + name + " is already in this "
                  + "project, so turning the integration on in the FaceCue Hub is all that is needed."
                : feature + " is switched off. It runs through " + name + ", which this "
                  + "project does not have. Install it first, then enable the integration "
                  + "in the FaceCue Hub.";

            FaceCueEditorDrawers.InfoBox(message, MessageType.Warning);
            FaceCueEditorDrawers.Button("Open FaceCue Hub", FaceCueHubWindow.Open);
        }
    }
}
#endif
