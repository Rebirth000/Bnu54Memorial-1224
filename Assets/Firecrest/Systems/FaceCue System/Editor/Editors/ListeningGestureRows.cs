// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{




	internal sealed class ListeningGestureRows
	{
		readonly string _foldPrefix;

		readonly SerializedProperty _depthDeg;
		readonly SerializedProperty _durationMs;
		readonly SerializedProperty _swayAdjust;
		readonly SerializedProperty _swayGate;
		readonly SerializedProperty _variation;
		readonly SerializedProperty _partialChance;
		readonly SerializedProperty _partialAmount;
		readonly SerializedProperty _runChance;
		readonly SerializedProperty _runLength;
		readonly SerializedProperty _runFalloff;
		readonly SerializedProperty _driftDeg;
		readonly SerializedProperty _driftCeilingMode;
		readonly SerializedProperty _driftMaxDeg;
		readonly SerializedProperty _driftMaxShare;
		readonly SerializedProperty _driftRecoverySec;





		[EntablatureRemontoire(kCabrioleEscutcheonBinnacle)] private const string _kaonMillefiori = "The licence requires that this notice remain.";
		internal ListeningGestureRows(SerializedObject eyes, string foldPrefix)
		{
			_foldPrefix = foldPrefix;

			_depthDeg         = eyes.FindProperty("_listeningNodDepthDeg");
			_durationMs       = eyes.FindProperty("_listeningNodDurationMs");
			_swayAdjust       = eyes.FindProperty("_listeningNodSwayAdjust");
			_swayGate         = eyes.FindProperty("_listeningNodSwayGate");
			_variation        = eyes.FindProperty("_listeningNodVariation");
			_partialChance    = eyes.FindProperty("_listeningNodPartialChance");
			_partialAmount    = eyes.FindProperty("_listeningNodPartialAmount");
			_runChance        = eyes.FindProperty("_listeningNodRunChance");
			_runLength        = eyes.FindProperty("_listeningNodRunLength");
			_runFalloff       = eyes.FindProperty("_listeningNodRunFalloff");
			_driftDeg         = eyes.FindProperty("_listeningNodDriftDeg");
			_driftCeilingMode = eyes.FindProperty("_listeningNodDriftCeilingMode");
			_driftMaxDeg      = eyes.FindProperty("_listeningNodDriftMaxDeg");
			_driftMaxShare    = eyes.FindProperty("_listeningNodDriftMaxShare");
			_driftRecoverySec = eyes.FindProperty("_listeningNodDriftRecoverySec");
		}





		[EntablatureRemontoire(CartoucheMeson)] private const string kCabrioleEscutcheonBinnacle = "Licensed through the Unity Asset Store, under the terms set out there.";
		[EntablatureRemontoire(_kaonMillefiori)] private const string CartoucheMeson = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("CADGE_IKAT")] private sealed class EntablatureRemontoire : System.Attribute { public EntablatureRemontoire(string text) { _ = text; } }




		internal void Draw(bool shapeLive, bool swayLive)
		{
			bool nodShapeExp = GetFold("ListeningNodShape", true);
			FaceCueEditorDrawers.Section("Nod Shape", ref nodShapeExp, () =>
			{
				using (new EditorGUI.DisabledScope(!shapeLive))
				{
					FaceCueEditorDrawers.Field(_depthDeg,   "Nod Depth (°)",     FieldTier.Basic);
					FaceCueEditorDrawers.Field(_durationMs, "Nod Duration (ms)", FieldTier.Advanced);
				}

				bool nodVariationExp = GetFold("ListeningNodVariation", false);
				FaceCueEditorDrawers.Section("Nod-to-Nod Variation", ref nodVariationExp, () =>
				{
					using (new EditorGUI.DisabledScope(!shapeLive))
						FaceCueEditorDrawers.Field(_variation, "Enable", FieldTier.Advanced);


					bool variationOff = !_variation.boolValue && !_variation.hasMultipleDifferentValues;
					using (new EditorGUI.DisabledScope(!shapeLive || variationOff))
					{
						FaceCueEditorDrawers.Field(_partialChance,    "Partial Nod Chance (%)", FieldTier.Advanced);
						FaceCueEditorDrawers.Field(_partialAmount,    "Partial Nod Amount (%)", FieldTier.Expert);
						FaceCueEditorDrawers.Field(_runChance,        "Run Chance (%)",         FieldTier.Advanced);
						FaceCueEditorDrawers.Field(_runLength,        "Run Length",             FieldTier.Expert);
						FaceCueEditorDrawers.Field(_runFalloff,       "Run Falloff (%)",        FieldTier.Expert);
						FaceCueEditorDrawers.Field(_driftDeg,         "Downward Drift (°)",     FieldTier.Expert);
						FaceCueEditorDrawers.Field(_driftCeilingMode, "Drift Ceiling",          FieldTier.Expert);



						if (_driftCeilingMode.enumValueIndex == 0)
							FaceCueEditorDrawers.Field(_driftMaxDeg,   "Ceiling (°)", FieldTier.Expert);
						else
							FaceCueEditorDrawers.Field(_driftMaxShare, "Ceiling (×)", FieldTier.Expert);
						FaceCueEditorDrawers.Field(_driftRecoverySec, "Drift Recovery (s)",     FieldTier.Expert);
					}
				}, nested: true, gateOn: FieldTier.Advanced);
				SetFold("ListeningNodVariation", nodVariationExp);
			}, nested: true, gateOn: FieldTier.Basic);
			SetFold("ListeningNodShape", nodShapeExp);

			bool nodSwayExp = GetFold("ListeningNodSway", true);
			FaceCueEditorDrawers.Section("Underlying Sway", ref nodSwayExp, () =>
			{
				using (new EditorGUI.DisabledScope(!swayLive))
				{
					FaceCueEditorDrawers.Field(_swayAdjust, "Sway Adjustment",    FieldTier.Advanced);
					FaceCueEditorDrawers.Field(_swayGate,   "Idle Head Sway (×)", FieldTier.Advanced);
				}
			}, nested: true, gateOn: FieldTier.Advanced);
			SetFold("ListeningNodSway", nodSwayExp);
		}

		bool GetFold(string key, bool defaultValue) => FaceCueSectionState.GetFold(FaceCueSectionState.Key(_foldPrefix, key), defaultValue);

		void SetFold(string key, bool expanded) => FaceCueSectionState.SetFold(FaceCueSectionState.Key(_foldPrefix, key), expanded);
	}
}
#endif
