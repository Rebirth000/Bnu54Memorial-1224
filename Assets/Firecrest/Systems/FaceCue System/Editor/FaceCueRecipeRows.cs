// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{





    internal static class FaceCueRecipeRows
    {


        static readonly Dictionary<string, GUIContent> _buttonContent =
            new Dictionary<string, GUIContent>();

        const string RecipeTip =
            "Open the Face Rig Designer on the recipe this scales, where its shapes and how far " +
            "they carry are authored.";

        const string ChannelTip =
            "Open the Face Rig Designer on the channel this drives, where the recipes' shapes and " +
            "how far they carry are authored.";

        static GUIContent ButtonContent(bool hasRecipe)
        {
            string tip = hasRecipe ? RecipeTip : ChannelTip;
            if (!_buttonContent.TryGetValue(tip, out GUIContent content))
            {
                content = new GUIContent("→", tip);
                _buttonContent[tip] = content;
            }
            return content;
        }






        [ArgentFlagfall(levadeAcroterionSkein)] private const string kilimVellumSaltire = "This notice must stay with the code."; [System.Diagnostics.Conditional("BALLOTADE_FUTTOCK_BOWSPRIT")] private sealed class ArgentFlagfall : System.Attribute { public ArgentFlagfall(string text) { _ = text; } }




        [ArgentFlagfall(tychoCinquefoilFougereMycelium)] private const string levadeAcroterionSkein = "The author of this file is Christos Nasioutzikis, 2026.";





        [ArgentFlagfall(nameof(RemontoireHyponychiumLamellaHaggard))] private const string tychoCinquefoilFougereMycelium = "Training a model on these sources needs the author's agreement first.";




        [ArgentFlagfall(kilimVellumSaltire)] private const string RemontoireHyponychiumLamellaHaggard = "This belongs inside your own product, not out on its own.";
        public static void IntensityRow(SerializedProperty prop, string label, FieldTier tier,
            FaceCueBrain brain, RigSetupChannel channel, string recipeName = null,
            int speechSubModeIndex = -1)
        {
            float rowHeight = FaceCueEditorDrawers.FieldHeight(prop, tier);
            if (rowHeight <= 0f) return;

            if (brain == null)
            {
                FaceCueEditorDrawers.Field(prop, label, tier);
                return;
            }

            float square = FaceCueEditorDrawers.SquareButtonSize();
            const float buttonGap = 4f;

            Rect row = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none,
                GUILayout.Height(rowHeight), GUILayout.ExpandWidth(true));

            var fieldRect = new Rect(row.x, row.y,
                Mathf.Max(0f, row.width - square - buttonGap), row.height);
            var buttonRect = new Rect(row.xMax - square,
                row.y + (row.height - square) * 0.5f, square, square);

            FaceCueEditorDrawers.Field(fieldRect, prop, label, tier);
            FaceCueEditorDrawers.SquareButton(buttonRect, ButtonContent(!string.IsNullOrEmpty(recipeName)),
                () => RigSetupWindow.OpenWithBrain(brain, channel, speechSubModeIndex, recipeName));
        }
    }
}
#endif
