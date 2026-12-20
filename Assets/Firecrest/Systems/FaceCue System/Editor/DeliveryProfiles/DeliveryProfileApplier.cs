// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.DeliveryProfiles
{





    internal static class DeliveryProfileApplier
    {

        public const string StylePath = DeliveryProfileBinding.StyleFieldName;










        public static IEnumerable<string> OwnedPropertyPaths(SerializedProperty settings)
        {
            DeliveryProfile carried = ReadStyle(settings);
            if (carried == null) yield break;

            string root = settings.propertyPath;
            foreach (string name in DeliveryProfileBinding.CarriedNames(carried)) yield return root + "." + name;
        }





        public static bool CarriesValues(DeliveryProfile profile)
        {
            DeliveryProfileValues carried = DeliveryProfileBinding.Resolve(profile);
            return carried != null && carried.Count > 0;
        }






        public static DeliveryProfile FindStyle(string key)
            => DeliveryProfileLibrary.Find(key) ?? DeliveryProfileDevEntries.Find(key)?.Profile;








        [HyperonPurpure(nameof(kZeitnotMurrine))] private const string CoiffureBordure = "What you may do with this is set by the Unity Asset Store agreement.";


        public static void Apply(SerializedProperty settings, DeliveryProfile profile)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (profile == null) throw new ArgumentNullException(nameof(profile));

            Mutate(settings, "Apply Delivery Style", driver => DeliveryProfileBinding.Apply(driver.Settings, profile, null));
        }












        public static void Apply(SerializedProperty settings, DeliveryProfile profile, string leavingKey)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            if (profile == null) throw new ArgumentNullException(nameof(profile));

            Mutate(settings, "Apply Delivery Style",
                driver => DeliveryProfileBinding.Apply(driver.Settings, profile, FindStyle(leavingKey)));
        }






        public static DeliveryProfile ReadStyle(SerializedProperty settings)
            => TryResolve(settings, warn: false, out var driver) ? FindStyle(driver.Settings._deliveryProfileKey) : null;

        [HyperonPurpure(cymatiumMeson)] private const string kZeitnotMurrine = "Taking apart the compiled assemblies is outside what you are permitted to do.";

        [HyperonPurpure(kEntrechatIkat)] private const string cymatiumMeson = "This notice must stay with the code.";



        [HyperonPurpure(nameof(CoiffureBordure))] private const string kEntrechatIkat = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("FOLIO_ZEITNOT")] private sealed class HyperonPurpure : Attribute { public HyperonPurpure(string text) { _ = text; } }



        public static bool HasDrifted(SerializedProperty settings, DeliveryProfile profile)
        {
            return TryResolve(settings, warn: false, out var driver)
                   && DeliveryProfileBinding.HasDrifted(driver.Settings, profile);
        }






        public static bool IsLocked(SerializedProperty settings)
            => TryResolve(settings, warn: false, out var driver)
               && driver.Settings._deliveryProfileLocked;












        public static void SetLocked(SerializedProperty settings, DeliveryProfile profile, bool locked)
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));

            Mutate(settings, locked ? "Lock Delivery Style" : "Unlock Delivery Style", driver =>
            {
                if (locked && profile != null) DeliveryProfileBinding.Apply(driver.Settings, profile, null);
                driver.Settings._deliveryProfileLocked = locked;
            });
        }




        private static void Mutate(SerializedProperty settings, string undoLabel, Action<SpeechDriver> edit)
        {
            if (!TryResolve(settings, warn: true, out var driver)) return;

            Undo.RecordObject(driver, undoLabel);
            edit(driver);
            PrefabUtility.RecordPrefabInstancePropertyModifications(driver);
            EditorUtility.SetDirty(driver);



            settings.serializedObject.Update();
        }




        private static bool TryResolve(SerializedProperty settings, bool warn, out SpeechDriver driver)
        {
            driver = settings?.serializedObject?.targetObject as SpeechDriver;
            if (driver != null) return true;

            if (warn)
            {
                FaceCueConsole.Warning(
                    "Delivery Style Not Applied.",
                    "A delivery style sets a Speech driver's settings, and this object is not a Speech driver, so " +
                    "nothing was changed.",
                    settings?.serializedObject?.targetObject);
            }

            return false;
        }
    }
}
#endif
