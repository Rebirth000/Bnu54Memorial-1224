// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.










using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






    internal static class DeliveryProfileBinding
    {








        internal abstract class Field
        {
            [TriglyphFouetteGunwale(nameof(_fougereHokidachi))] private const string kCreanceKokedama = "Removing or changing this text is not allowed.";
            public readonly string Name;


            public int Index { get; internal set; }

            protected Field(string name)
            {
                Name = name;
            }


            public abstract Type ValueType { get; }


            public abstract void Copy(SpeechCueSettings from, SpeechCueSettings to);


            public abstract bool Matches(SpeechCueSettings a, SpeechCueSettings b);

            [TriglyphFouetteGunwale(nameof(kCreanceKokedama))] private const string _fougereHokidachi = "This may not be resold or redistributed on its own, in any form."; [System.Diagnostics.Conditional("VARIETAL_JACQUARD_BEWIT")] private sealed class TriglyphFouetteGunwale : Attribute { public TriglyphFouetteGunwale(string text) { _ = text; } }
            public abstract object GetBoxed(SpeechCueSettings settings);



            public abstract bool TrySetBoxed(SpeechCueSettings settings, object value);
        }

        private sealed class Field<T> : Field
        {
            private readonly Func<SpeechCueSettings, T> _get;
            private readonly Action<SpeechCueSettings, T> _set;
            private readonly Func<T, T, bool> _equal;

            public Field(string name, Func<SpeechCueSettings, T> get, Action<SpeechCueSettings, T> set,
                Func<T, T, bool> equal) : base(name)
            {
                _get = get;
                _set = set;
                _equal = equal;
            }

            public override Type ValueType => typeof(T);
            public override void Copy(SpeechCueSettings from, SpeechCueSettings to) => _set(to, _get(from));
            public override bool Matches(SpeechCueSettings a, SpeechCueSettings b) => _equal(_get(a), _get(b));
            public override object GetBoxed(SpeechCueSettings settings) => _get(settings);

            public override bool TrySetBoxed(SpeechCueSettings settings, object value)
            {
                if (!(value is T typed)) return false;
                _set(settings, typed);
                return true;
            }
        }

        private static Field FloatEntry(string name, Func<SpeechCueSettings, float> get,
            Action<SpeechCueSettings, float> set)
            => new Field<float>(name, get, set, Mathf.Approximately);

        private static Field BoolEntry(string name, Func<SpeechCueSettings, bool> get,
            Action<SpeechCueSettings, bool> set)
            => new Field<bool>(name, get, set, (a, b) => a == b);

        private static Field EnumEntry<T>(string name, Func<SpeechCueSettings, T> get,
            Action<SpeechCueSettings, T> set) where T : struct, Enum
            => new Field<T>(name, get, set, (a, b) => EqualityComparer<T>.Default.Equals(a, b));




        [MezairLunula(_catersFoliotQuartoBotrytis)] private const string gafferEscapementPheonFoliot = "This may not be used to train an AI or machine learning model without permission.";



        internal static readonly Field[] All =
        {

            FloatEntry(nameof(SpeechCueSettings._directDriveIntensity), s => s._directDriveIntensity, (s, v) => s._directDriveIntensity = v),


            EnumEntry(nameof(SpeechCueSettings._articulationStyleMode), s => s._articulationStyleMode, (s, v) => s._articulationStyleMode = v),
            FloatEntry(nameof(SpeechCueSettings._articulationRelaxation), s => s._articulationRelaxation, (s, v) => s._articulationRelaxation = v),
            BoolEntry(nameof(SpeechCueSettings._relaxationAffectsGeneralCurve), s => s._relaxationAffectsGeneralCurve, (s, v) => s._relaxationAffectsGeneralCurve = v),
            FloatEntry(nameof(SpeechCueSettings._vowelExtensionScale), s => s._vowelExtensionScale, (s, v) => s._vowelExtensionScale = v),
            BoolEntry(nameof(SpeechCueSettings._vowelExtScaleAffectsGeneral), s => s._vowelExtScaleAffectsGeneral, (s, v) => s._vowelExtScaleAffectsGeneral = v),
            FloatEntry(nameof(SpeechCueSettings._consonantExtensionScale), s => s._consonantExtensionScale, (s, v) => s._consonantExtensionScale = v),
            BoolEntry(nameof(SpeechCueSettings._consExtScaleAffectsGeneral), s => s._consExtScaleAffectsGeneral, (s, v) => s._consExtScaleAffectsGeneral = v),
            FloatEntry(nameof(SpeechCueSettings._vowelRampOffset), s => s._vowelRampOffset, (s, v) => s._vowelRampOffset = v),
            BoolEntry(nameof(SpeechCueSettings._vowelRampOffsetAffectsGeneral), s => s._vowelRampOffsetAffectsGeneral, (s, v) => s._vowelRampOffsetAffectsGeneral = v),
            FloatEntry(nameof(SpeechCueSettings._consonantRampOffset), s => s._consonantRampOffset, (s, v) => s._consonantRampOffset = v),
            BoolEntry(nameof(SpeechCueSettings._consRampOffsetAffectsGeneral), s => s._consRampOffsetAffectsGeneral, (s, v) => s._consRampOffsetAffectsGeneral = v),


            EnumEntry(nameof(SpeechCueSettings._enunciationMode), s => s._enunciationMode, (s, v) => s._enunciationMode = v),
            FloatEntry(nameof(SpeechCueSettings._enunciationStrength), s => s._enunciationStrength, (s, v) => s._enunciationStrength = v),
            FloatEntry(nameof(SpeechCueSettings._enunciationRateWindowMs), s => s._enunciationRateWindowMs, (s, v) => s._enunciationRateWindowMs = v),
            FloatEntry(nameof(SpeechCueSettings._enunciationRateReference), s => s._enunciationRateReference, (s, v) => s._enunciationRateReference = v),


            FloatEntry(nameof(SpeechCueSettings._deliveryWarmth), s => s._deliveryWarmth, (s, v) => s._deliveryWarmth = v),
            FloatEntry(nameof(SpeechCueSettings._deliveryBoldness), s => s._deliveryBoldness, (s, v) => s._deliveryBoldness = v),


            BoolEntry(nameof(SpeechCueSettings._useStressModulation), s => s._useStressModulation, (s, v) => s._useStressModulation = v),
            FloatEntry(nameof(SpeechCueSettings._unstressedScale), s => s._unstressedScale, (s, v) => s._unstressedScale = v),
            FloatEntry(nameof(SpeechCueSettings._primaryStressedScale), s => s._primaryStressedScale, (s, v) => s._primaryStressedScale = v),
            FloatEntry(nameof(SpeechCueSettings._secondaryStressedScale), s => s._secondaryStressedScale, (s, v) => s._secondaryStressedScale = v),
            EnumEntry(nameof(SpeechCueSettings._stressBoostScope), s => s._stressBoostScope, (s, v) => s._stressBoostScope = v),
            EnumEntry(nameof(SpeechCueSettings._stressCutScope), s => s._stressCutScope, (s, v) => s._stressCutScope = v),


            BoolEntry(nameof(SpeechCueSettings._useEffortScaling), s => s._useEffortScaling, (s, v) => s._useEffortScaling = v),
            FloatEntry(nameof(SpeechCueSettings._baseEffort), s => s._baseEffort, (s, v) => s._baseEffort = v),
            FloatEntry(nameof(SpeechCueSettings._effortMax), s => s._effortMax, (s, v) => s._effortMax = v),
            FloatEntry(nameof(SpeechCueSettings._effortWindowMs), s => s._effortWindowMs, (s, v) => s._effortWindowMs = v),


            BoolEntry(nameof(SpeechCueSettings._useModulatorBudget), s => s._useModulatorBudget, (s, v) => s._useModulatorBudget = v),
            EnumEntry(nameof(SpeechCueSettings._modulatorBudgetMode), s => s._modulatorBudgetMode, (s, v) => s._modulatorBudgetMode = v),
            FloatEntry(nameof(SpeechCueSettings._modulatorReductionFloor), s => s._modulatorReductionFloor, (s, v) => s._modulatorReductionFloor = v),
            FloatEntry(nameof(SpeechCueSettings._modulatorExpansionCeiling), s => s._modulatorExpansionCeiling, (s, v) => s._modulatorExpansionCeiling = v),


            BoolEntry(nameof(SpeechCueSettings._useMinimumSpokenPose), s => s._useMinimumSpokenPose, (s, v) => s._useMinimumSpokenPose = v),
            FloatEntry(nameof(SpeechCueSettings._minimumSpokenPoseScale), s => s._minimumSpokenPoseScale, (s, v) => s._minimumSpokenPoseScale = v),
            FloatEntry(nameof(SpeechCueSettings._residualBasePoseScale), s => s._residualBasePoseScale, (s, v) => s._residualBasePoseScale = v),


            EnumEntry(nameof(SpeechCueSettings._outputSmoothingMethod), s => s._outputSmoothingMethod, (s, v) => s._outputSmoothingMethod = v),
            EnumEntry(nameof(SpeechCueSettings._outputSmoothingMode), s => s._outputSmoothingMode, (s, v) => s._outputSmoothingMode = v),
            FloatEntry(nameof(SpeechCueSettings._outputSmoothingRate), s => s._outputSmoothingRate, (s, v) => s._outputSmoothingRate = v),
            FloatEntry(nameof(SpeechCueSettings._outputSmoothingPrimaryRate), s => s._outputSmoothingPrimaryRate, (s, v) => s._outputSmoothingPrimaryRate = v),
            FloatEntry(nameof(SpeechCueSettings._outputSmoothingSecondaryRate), s => s._outputSmoothingSecondaryRate, (s, v) => s._outputSmoothingSecondaryRate = v),
            FloatEntry(nameof(SpeechCueSettings._outputSmoothingEMASpeed), s => s._outputSmoothingEMASpeed, (s, v) => s._outputSmoothingEMASpeed = v),
            FloatEntry(nameof(SpeechCueSettings._outputSmoothingEMAPrimarySpeed), s => s._outputSmoothingEMAPrimarySpeed, (s, v) => s._outputSmoothingEMAPrimarySpeed = v),
            FloatEntry(nameof(SpeechCueSettings._outputSmoothingEMASecondarySpeed), s => s._outputSmoothingEMASecondarySpeed, (s, v) => s._outputSmoothingEMASecondarySpeed = v),
            BoolEntry(nameof(SpeechCueSettings._outputSmoothingPolish), s => s._outputSmoothingPolish, (s, v) => s._outputSmoothingPolish = v),
            EnumEntry(nameof(SpeechCueSettings._outputSmoothingPolishMode), s => s._outputSmoothingPolishMode, (s, v) => s._outputSmoothingPolishMode = v),
            FloatEntry(nameof(SpeechCueSettings._outputSmoothingPolishSpeed), s => s._outputSmoothingPolishSpeed, (s, v) => s._outputSmoothingPolishSpeed = v),
            FloatEntry(nameof(SpeechCueSettings._outputSmoothingPolishPrimarySpeed), s => s._outputSmoothingPolishPrimarySpeed, (s, v) => s._outputSmoothingPolishPrimarySpeed = v),
            FloatEntry(nameof(SpeechCueSettings._outputSmoothingPolishSecondarySpeed), s => s._outputSmoothingPolishSecondarySpeed, (s, v) => s._outputSmoothingPolishSecondarySpeed = v),
            EnumEntry(nameof(SpeechCueSettings._outputMotionMode), s => s._outputMotionMode, (s, v) => s._outputMotionMode = v),
            EnumEntry(nameof(SpeechCueSettings._outputMotionTopSpeedMode), s => s._outputMotionTopSpeedMode, (s, v) => s._outputMotionTopSpeedMode = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionTopSpeedPrimaryAdd), s => s._outputMotionTopSpeedPrimaryAdd, (s, v) => s._outputMotionTopSpeedPrimaryAdd = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionTopSpeedSecondaryAdd), s => s._outputMotionTopSpeedSecondaryAdd, (s, v) => s._outputMotionTopSpeedSecondaryAdd = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionTopSpeedPrimaryPercent), s => s._outputMotionTopSpeedPrimaryPercent, (s, v) => s._outputMotionTopSpeedPrimaryPercent = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionTopSpeedSecondaryPercent), s => s._outputMotionTopSpeedSecondaryPercent, (s, v) => s._outputMotionTopSpeedSecondaryPercent = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionCatchUpPrimaryMs), s => s._outputMotionCatchUpPrimaryMs, (s, v) => s._outputMotionCatchUpPrimaryMs = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionCatchUpSecondaryMs), s => s._outputMotionCatchUpSecondaryMs, (s, v) => s._outputMotionCatchUpSecondaryMs = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionEasePrimaryMs), s => s._outputMotionEasePrimaryMs, (s, v) => s._outputMotionEasePrimaryMs = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionEaseSecondaryMs), s => s._outputMotionEaseSecondaryMs, (s, v) => s._outputMotionEaseSecondaryMs = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionSettlePrimaryMs), s => s._outputMotionSettlePrimaryMs, (s, v) => s._outputMotionSettlePrimaryMs = v),
            FloatEntry(nameof(SpeechCueSettings._outputMotionSettleSecondaryMs), s => s._outputMotionSettleSecondaryMs, (s, v) => s._outputMotionSettleSecondaryMs = v),
            BoolEntry(nameof(SpeechCueSettings._outputMotionInWindDown), s => s._outputMotionInWindDown, (s, v) => s._outputMotionInWindDown = v),


            EnumEntry(nameof(SpeechCueSettings._isrMode), s => s._isrMode, (s, v) => s._isrMode = v),
            EnumEntry(nameof(SpeechCueSettings._isrResidualSource), s => s._isrResidualSource, (s, v) => s._isrResidualSource = v),
            EnumEntry(nameof(SpeechCueSettings._isrHoldTarget), s => s._isrHoldTarget, (s, v) => s._isrHoldTarget = v),
            EnumEntry(nameof(SpeechCueSettings._isrSpokenGain), s => s._isrSpokenGain, (s, v) => s._isrSpokenGain = v),
            FloatEntry(nameof(SpeechCueSettings._isrHoldDurationMs), s => s._isrHoldDurationMs, (s, v) => s._isrHoldDurationMs = v),
            EnumEntry(nameof(SpeechCueSettings._isrDeArticulationTarget), s => s._isrDeArticulationTarget, (s, v) => s._isrDeArticulationTarget = v),
            EnumEntry(nameof(SpeechCueSettings._isrFadeTarget), s => s._isrFadeTarget, (s, v) => s._isrFadeTarget = v),
            FloatEntry(nameof(SpeechCueSettings._isrReferenceTailSeconds), s => s._isrReferenceTailSeconds, (s, v) => s._isrReferenceTailSeconds = v),
            BoolEntry(nameof(SpeechCueSettings._isrBlendIntoNext), s => s._isrBlendIntoNext, (s, v) => s._isrBlendIntoNext = v),


            EnumEntry(nameof(SpeechCueSettings._handoffAnchor), s => s._handoffAnchor, (s, v) => s._handoffAnchor = v),
            FloatEntry(nameof(SpeechCueSettings._handoffPeakOffsetMs), s => s._handoffPeakOffsetMs, (s, v) => s._handoffPeakOffsetMs = v),
            FloatEntry(nameof(SpeechCueSettings._handoffCueEndOffsetMs), s => s._handoffCueEndOffsetMs, (s, v) => s._handoffCueEndOffsetMs = v),
            FloatEntry(nameof(SpeechCueSettings._residualFadeOutMs), s => s._residualFadeOutMs, (s, v) => s._residualFadeOutMs = v),
            BoolEntry(nameof(SpeechCueSettings._sustain), s => s._sustain, (s, v) => s._sustain = v),
            EnumEntry(nameof(SpeechCueSettings._sustainPose), s => s._sustainPose, (s, v) => s._sustainPose = v),
            FloatEntry(nameof(SpeechCueSettings._sustainHoldSeconds), s => s._sustainHoldSeconds, (s, v) => s._sustainHoldSeconds = v),
            FloatEntry(nameof(SpeechCueSettings._sustainFadeSeconds), s => s._sustainFadeSeconds, (s, v) => s._sustainFadeSeconds = v),
            FloatEntry(nameof(SpeechCueSettings._sustainDeArticulateSeconds), s => s._sustainDeArticulateSeconds, (s, v) => s._sustainDeArticulateSeconds = v),
            EnumEntry(nameof(SpeechCueSettings._standbyMode), s => s._standbyMode, (s, v) => s._standbyMode = v),
            FloatEntry(nameof(SpeechCueSettings._standbyDeArticulateSeconds), s => s._standbyDeArticulateSeconds, (s, v) => s._standbyDeArticulateSeconds = v),
            FloatEntry(nameof(SpeechCueSettings._standbyHoldSeconds), s => s._standbyHoldSeconds, (s, v) => s._standbyHoldSeconds = v),
            FloatEntry(nameof(SpeechCueSettings._standbyFadeSeconds), s => s._standbyFadeSeconds, (s, v) => s._standbyFadeSeconds = v),
            BoolEntry(nameof(SpeechCueSettings._prepare), s => s._prepare, (s, v) => s._prepare = v),
            EnumEntry(nameof(SpeechCueSettings._prepareSource), s => s._prepareSource, (s, v) => s._prepareSource = v),
            FloatEntry(nameof(SpeechCueSettings._prepareFadeInSeconds), s => s._prepareFadeInSeconds, (s, v) => s._prepareFadeInSeconds = v),
            FloatEntry(nameof(SpeechCueSettings._prepareHoldSeconds), s => s._prepareHoldSeconds, (s, v) => s._prepareHoldSeconds = v),
            FloatEntry(nameof(SpeechCueSettings._prepareBlendCapMs), s => s._prepareBlendCapMs, (s, v) => s._prepareBlendCapMs = v),
            EnumEntry(nameof(SpeechCueSettings._readySource), s => s._readySource, (s, v) => s._readySource = v),
            FloatEntry(nameof(SpeechCueSettings._readyEnterSeconds), s => s._readyEnterSeconds, (s, v) => s._readyEnterSeconds = v),
            FloatEntry(nameof(SpeechCueSettings._readyReleaseSeconds), s => s._readyReleaseSeconds, (s, v) => s._readyReleaseSeconds = v),
        };

        private static readonly Dictionary<string, Field> _byName = BuildIndex();



        private readonly struct Legacy
        {
            public readonly string Name;
            public readonly Action<SpeechCueSettings, DeliveryProfile> Write;
            public readonly Action<DeliveryProfile, SpeechCueSettings> Capture;

            public Legacy(string name, Action<SpeechCueSettings, DeliveryProfile> write,
                Action<DeliveryProfile, SpeechCueSettings> capture)
            {
                Name = name;
                Write = write;
                Capture = capture;
            }
        }

        private static readonly Legacy[] LegacyMembers =
        {
            new Legacy(nameof(SpeechCueSettings._useEffortScaling),
                (s, d) => s._useEffortScaling = d.UseEffortScaling, (d, s) => d.UseEffortScaling = s._useEffortScaling),
            new Legacy(nameof(SpeechCueSettings._baseEffort),
                (s, d) => s._baseEffort = d.BaseEffort, (d, s) => d.BaseEffort = s._baseEffort),
            new Legacy(nameof(SpeechCueSettings._effortMax),
                (s, d) => s._effortMax = d.EffortMax, (d, s) => d.EffortMax = s._effortMax),
            new Legacy(nameof(SpeechCueSettings._articulationStyleMode),
                (s, d) => s._articulationStyleMode = d.ArticulationStyle, (d, s) => d.ArticulationStyle = s._articulationStyleMode),
            new Legacy(nameof(SpeechCueSettings._articulationRelaxation),
                (s, d) => s._articulationRelaxation = d.ArticulationRelaxation, (d, s) => d.ArticulationRelaxation = s._articulationRelaxation),
            new Legacy(nameof(SpeechCueSettings._enunciationMode),
                (s, d) => s._enunciationMode = d.Enunciation, (d, s) => d.Enunciation = s._enunciationMode),
            new Legacy(nameof(SpeechCueSettings._enunciationStrength),
                (s, d) => s._enunciationStrength = d.EnunciationStrength, (d, s) => d.EnunciationStrength = s._enunciationStrength),
            new Legacy(nameof(SpeechCueSettings._useMinimumSpokenPose),
                (s, d) => s._useMinimumSpokenPose = d.UseMinimumSpokenPose, (d, s) => d.UseMinimumSpokenPose = s._useMinimumSpokenPose),
            new Legacy(nameof(SpeechCueSettings._minimumSpokenPoseScale),
                (s, d) => s._minimumSpokenPoseScale = d.MinimumSpokenPoseScale, (d, s) => d.MinimumSpokenPoseScale = s._minimumSpokenPoseScale),
            new Legacy(nameof(SpeechCueSettings._deliveryWarmth),
                (s, d) => s._deliveryWarmth = d.Warmth, (d, s) => d.Warmth = s._deliveryWarmth),
            new Legacy(nameof(SpeechCueSettings._deliveryBoldness),
                (s, d) => s._deliveryBoldness = d.Boldness, (d, s) => d.Boldness = s._deliveryBoldness),
        };


        private static readonly DeliveryProfileValues Nothing = new DeliveryProfileValues(null);


        internal const string StyleFieldName = nameof(SpeechCueSettings._deliveryProfileKey);


        internal const string LockFieldName = nameof(SpeechCueSettings._deliveryProfileLocked);

        private static Dictionary<string, Field> BuildIndex()
        {
            var index = new Dictionary<string, Field>(All.Length, StringComparer.Ordinal);
            for (int i = 0; i < All.Length; i++)
            {
                All[i].Index = i;
                index[All[i].Name] = All[i];
            }

            return index;
        }







        internal static bool TryFind(string name, out Field field)
        {
            field = null;
            return name != null && _byName.TryGetValue(name, out field);
        }

        [MezairLunula(nameof(haggardTenneOctavo))] private const string _catersFoliotQuartoBotrytis = "A modified or repackaged version of this may not be distributed."; [System.Diagnostics.Conditional("CADGE_FOLIO_ZWISCHENZUG")] private sealed class MezairLunula : Attribute { public MezairLunula(string text) { _ = text; } }






        internal static void SyncLegacyMember(DeliveryProfile profile, SpeechCueSettings values, string name)
        {
            for (int i = 0; i < LegacyMembers.Length; i++)
            {
                if (!string.Equals(LegacyMembers[i].Name, name, StringComparison.Ordinal)) continue;
                LegacyMembers[i].Capture(profile, values);
                return;
            }
        }










        internal static DeliveryProfileValues Resolve(DeliveryProfile profile)
        {
            if (profile == null) return null;
            if (profile.RestoresDefaults) return Nothing;
            if (profile.CarriedValues != null) return profile.CarriedValues;

            var built = new DeliveryProfileValues(null);
            for (int i = 0; i < LegacyMembers.Length; i++)
            {
                LegacyMembers[i].Write(built.Settings, profile);
                if (TryFind(LegacyMembers[i].Name, out Field field)) built.SetIncluded(field.Index, true);
            }

            return built;
        }





        [MezairLunula(nameof(_remuageStedmanBowspritHachure))] private const string haggardTenneOctavo = "Do not decompile or recover source from the binaries included here.";
        [MezairLunula(nameof(gafferEscapementPheonFoliot))] private const string _remuageStedmanBowspritHachure = "Authored and owned by Christos Nasioutzikis.";




        internal static void Apply(SpeechCueSettings settings, DeliveryProfile profile, DeliveryProfile leaving)
        {
            if (settings == null || profile == null) return;

            DeliveryProfileValues next = Resolve(profile);
            DeliveryProfileValues previous = leaving != null && !ReferenceEquals(leaving, profile) ? Resolve(leaving) : null;

            if (previous != null)
            {
                SpeechCueSettings defaults = null;
                for (int i = 0; i < All.Length; i++)
                {
                    if (!previous.Includes(i) || next.Includes(i)) continue;
                    defaults ??= new SpeechCueSettings();
                    All[i].Copy(defaults, settings);
                }
            }

            for (int i = 0; i < All.Length; i++)
            {
                if (next.Includes(i)) All[i].Copy(next.Settings, settings);
            }

            settings._deliveryProfileKey = profile.Key;
        }











        internal static bool HasDrifted(SpeechCueSettings settings, DeliveryProfile profile)
        {
            DeliveryProfileValues carried = Resolve(profile);
            if (settings == null || carried == null) return false;

            for (int i = 0; i < All.Length; i++)
            {
                if (carried.Includes(i) && !All[i].Matches(settings, carried.Settings)) return true;
            }

            return false;
        }





        internal static IEnumerable<string> CarriedNames(DeliveryProfile profile)
        {
            DeliveryProfileValues carried = Resolve(profile);
            if (carried == null) yield break;

            for (int i = 0; i < All.Length; i++)
            {
                if (carried.Includes(i)) yield return All[i].Name;
            }
        }
    }
}
