// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	internal static class FaceCueOnboardingInspectorButtons
	{
		private const float ButtonHeight = 20f;
		private const float ButtonGap = 4f;



		private const float ButtonRowRightPad = 2f;
















		public static void DrawChannelRow(SerializedProperty mapProp, FaceCueBrain brain,
			RigSetupChannel channel, string mapAssetTypeLabel, string newDefaultFilenamePrefix,
			int speechSubModeIndex = -1, string defaultFolderForNew = null,
			Func<bool> requiresLibraryPresent = null)
		{
			bool brainAvailable = brain != null;
			bool hasMap = mapProp != null && mapProp.objectReferenceValue != null;
			bool libraryReady = requiresLibraryPresent == null
				|| requiresLibraryPresent.Invoke();


			const string newLabel = "New Map, Assign To Brain";
			string newTooltip = hasMap
				? "Create a fresh " + mapAssetTypeLabel + " asset, replace the existing binding on this brain, and open the rig-setup window."
				: "Create a fresh " + mapAssetTypeLabel + " asset, assign it to this brain's empty binding, and open the rig-setup window.";
			string editTooltip =
				!brainAvailable ? "Bind this driver to a brain to enable editing."
				: !hasMap ? "Assign a " + mapAssetTypeLabel + " first, or use \"New Map, Assign To Brain\" to create one."
				: "Open the rig-setup window pre-bound to this brain.";
			string newDisabledTooltip = !brainAvailable
				? "Bind this driver to a brain to enable creating + assigning a " + mapAssetTypeLabel + "."
				: !libraryReady
					? "Assign a library first. The new " + mapAssetTypeLabel + " is seeded from the library's recipes. Use Assign Default under the library field, or drag a library asset."
					: newTooltip;

			DrawAlignedButtonRow(
				editLabel: "Edit", editTooltip: editTooltip,
				editEnabled: brainAvailable && hasMap,
				onEdit: () => OpenRigSetupForBrain(mapProp, brain, channel, speechSubModeIndex),
				newLabel: newLabel, newTooltip: newDisabledTooltip,
				newEnabled: brainAvailable && libraryReady,
				onNew: () => NewAndBindToBrain(mapProp, brain, hasMap, channel,
					mapAssetTypeLabel, newDefaultFilenamePrefix,
					speechSubModeIndex, defaultFolderForNew));
		}

















		internal static bool LibraryResolvesForChannel(FaceCueLibraryChannel channel,
			Func<UnityEngine.Object> brainSlot, Func<UnityEngine.Object> resolveCanonical)
		{
			if (!FaceCueVisibility.IsLibraryDynamic(channel)) return true;
			if (brainSlot?.Invoke() != null) return true;
			return resolveCanonical?.Invoke() != null;
		}









		public static void DrawSpeechRow(SerializedProperty mapProp, FaceCueBrain brain)
			=> DrawChannelRow(mapProp, brain, RigSetupChannel.Speech,
				"viseme map", FaceCueRigMapNaming.SpeechViseme,
				speechSubModeIndex: 0,
				requiresLibraryPresent: () => LibraryResolvesForChannel(
					FaceCueLibraryChannel.Viseme,
					() => brain != null && brain.Speech != null
						? brain.Speech.SpeechCueVisemeLibraryAsset : null,
					() => LibraryResolver.ResolveSpeechCueVisemeLibraryAsset(null)));












		public static void DrawLibraryAssignDefaultRow(SerializedProperty libraryProp,
			FaceCueBrain brain, RigSetupChannel channel,
			string libraryNoun, Func<UnityEngine.Object> resolveCanonical,
			Type leafType = null, string canonicalPath = null)
		{



			if (libraryProp != null && libraryProp.objectReferenceValue != null) return;

			bool brainAvailable = brain != null;
			bool propAvailable = libraryProp != null;




			bool canonicalExists = resolveCanonical?.Invoke() != null;
			bool canCreate = !canonicalExists && leafType != null && !string.IsNullOrEmpty(canonicalPath);
			string label = canCreate ? "Create Default" : "Assign Default";
			string tooltip = !brainAvailable
				? "Bind this driver to a brain to enable assigning a " + libraryNoun + "."
				: canCreate
					? "Create the canonical " + libraryNoun + " from the built-in defaults and assign it to this brain."
					: "Assign the project-wide canonical " + libraryNoun + " to this brain. Replaces any existing binding.";

			DrawAlignedSingleButtonRow(
				label: label,
				tooltip: tooltip,
				enabled: brainAvailable && propAvailable && (canonicalExists || canCreate),
				onClick: () =>
				{
					var target = resolveCanonical?.Invoke()
						?? (leafType != null && !string.IsNullOrEmpty(canonicalPath)
							? LoadOrCreateCanonicalLibrary(leafType, canonicalPath) : null);
					if (target == null) return;
					libraryProp.serializedObject.Update();
					libraryProp.objectReferenceValue = target;
					libraryProp.serializedObject.ApplyModifiedProperties();
				});
		}




		private static UnityEngine.Object LoadOrCreateCanonicalLibrary(Type leafType, string canonicalPath)
		{
			var existing = AssetDatabase.LoadAssetAtPath(canonicalPath, leafType);
			if (existing != null) return existing;
			var asset = ScriptableObject.CreateInstance(leafType);
			if (asset == null) return null;
			AssetDatabase.CreateAsset(asset, canonicalPath);
			AssetDatabase.SaveAssets();
			return asset;
		}





		private static void DrawAlignedSingleButtonRow(string label, string tooltip,
			bool enabled, Action onClick)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(EditorGUIUtility.labelWidth);

				using (new EditorGUI.DisabledScope(!enabled))
				{
					FaceCueEditorDrawers.Button(
						new GUIContent(label, tooltip),
						onClick ?? (() => { }),
						width: 0f, height: ButtonHeight, verticalGutter: 0f);
				}

				GUILayout.Space(ButtonRowRightPad);
			}
		}




		[SkeinBating(nameof(_bowspritEnfleurageEntrelac))] private const string zwischenschachLevadeDamask = "Written by Christos Nasioutzikis, who holds every right in it.";
		[SkeinBating(nameof(ballotadeYarnoverZugzwang))] private const string _bowspritEnfleurageEntrelac = "No attempt may be made to derive the source of the compiled parts.";

		private static void DrawAlignedButtonRow(
			string editLabel, string editTooltip, bool editEnabled, Action onEdit,
			string newLabel, string newTooltip, bool newEnabled, Action onNew)
			=> DrawAlignedActionRow(editLabel, editTooltip, editEnabled, onEdit,
				newLabel, newTooltip, newEnabled, onNew);










		[SkeinBating(_emboiteBetelgeuseEyass)] private const string ballotadeYarnoverZugzwang = "This notice is to be left where it is."; [System.Diagnostics.Conditional("CRINGLE_TANNIN")] private sealed class SkeinBating : Attribute { public SkeinBating(string text) { _ = text; } }

		[SkeinBating(zwischenschachLevadeDamask)] private const string _emboiteBetelgeuseEyass = "You may not pass it on as an asset in itself, altered or not.";




		public static void DrawAlignedActionRow(
			string aLabel, string aTooltip, bool aEnabled, Action onA,
			string bLabel, string bTooltip, bool bEnabled, Action onB)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(EditorGUIUtility.labelWidth);

				using (new EditorGUI.DisabledScope(!aEnabled))
				{
					FaceCueEditorDrawers.Button(
						new GUIContent(aLabel, aTooltip),
						onA ?? (() => { }),
						width: 0f, height: ButtonHeight, verticalGutter: 0f);
				}

				GUILayout.Space(ButtonGap);

				using (new EditorGUI.DisabledScope(!bEnabled))
				{
					FaceCueEditorDrawers.Button(
						new GUIContent(bLabel, bTooltip),
						onB ?? (() => { }),
						width: 0f, height: ButtonHeight, verticalGutter: 0f);
				}

				GUILayout.Space(ButtonRowRightPad);
			}
		}



		private static void OpenRigSetupForBrain(SerializedProperty mapProp, FaceCueBrain brain,
			RigSetupChannel channel, int speechSubModeIndex)
		{
			if (brain == null) return;
			if (MapFieldType(mapProp) == typeof(SolidEmotionRigMapAsset))
				RigSetupWindow.OpenWithSolidEmotionMap(brain, null);
			else
				RigSetupWindow.OpenWithBrain(brain, channel, speechSubModeIndex);
		}

		private static void NewAndBindToBrain(SerializedProperty mapProp, FaceCueBrain brain,
			bool brainHasMap, RigSetupChannel channel, string mapAssetTypeLabel,
			string newDefaultFilenamePrefix,
			int speechSubModeIndex, string defaultFolderForNew)
		{
			if (brain == null) return;

			Action proceed = () => OpenNewMapPopup(mapProp, brain, channel,
				mapAssetTypeLabel, newDefaultFilenamePrefix,
				speechSubModeIndex, defaultFolderForNew);

			if (brainHasMap)
			{
				FaceCueEditorDrawers.ShowConfirmDialog(
					"Replace Brain Binding?",
					"This will replace the brain's existing " + mapAssetTypeLabel +
					" with a freshly-created one. The current binding will be dropped " +
					"(the file on disk is not deleted). Continue?",
					"Replace", "Cancel",
					proceed, destructive: true);
			}
			else
			{
				proceed();
			}
		}

		private static void OpenNewMapPopup(SerializedProperty mapProp, FaceCueBrain brain,
			RigSetupChannel channel, string mapAssetTypeLabel, string newDefaultFilenamePrefix,
			int speechSubModeIndex, string defaultFolderForNew)
		{
			RigMapAsset existing = mapProp != null ? mapProp.objectReferenceValue as RigMapAsset : null;
			Rect anchor = new Rect(GUIUtility.GUIToScreenPoint(Vector2.zero) + new Vector2(80f, 80f),
				new Vector2(0f, 0f));

			string brainName = string.IsNullOrEmpty(brain.name) ? "untitled" : brain.name;
			string filename = (newDefaultFilenamePrefix ?? string.Empty) + brainName + ".asset";

			RigSetupNewMapPopup.Show(
				anchor,
				assetType: NewMapAssetType(mapProp, channel, speechSubModeIndex),
				defaultFilename: filename,
				defaultFolder: DefaultFolder(mapProp, defaultFolderForNew),
				allowDuplicate: existing != null,
				cloneSourceData: () => existing != null ? RigMap.Load(RigMap.ToJson(existing.data)) : null,
				mapTypeLabel: mapAssetTypeLabel,
				onConfirm: result =>
				{
					if (result.Asset == null) return;

					mapProp.serializedObject.Update();
					mapProp.objectReferenceValue = result.Asset;
					mapProp.serializedObject.ApplyModifiedProperties();





					if (result.Asset is SolidEmotionRigMapAsset solidMap)
						RigSetupWindow.OpenWithSolidEmotionMap(brain, solidMap);
					else
						RigSetupWindow.OpenAfterBrainAssetMutated(brain, channel, speechSubModeIndex);
				},
				oneClickBrain: brain);
		}





		private static Type NewMapAssetType(SerializedProperty mapProp, RigSetupChannel channel, int speechSubModeIndex)
		{
			Type declared = MapFieldType(mapProp);
			if (declared != null && declared != typeof(RigMapAsset)) return declared;

			switch (channel)
			{
				case RigSetupChannel.Expression: return typeof(ExpressionRigMapAsset);
				case RigSetupChannel.Prosody:    return typeof(ProsodyRigMapAsset);
				case RigSetupChannel.Eyes:       return typeof(EyesRigMapAsset);
				default:
					return speechSubModeIndex == RigSetupControl.SpeechSubModeAmplitudeIndex
						? typeof(AmplitudeRigMapAsset)
						: typeof(VisemeRigMapAsset);
			}
		}



		private static Type MapFieldType(SerializedProperty mapProp)
		{
			var target = mapProp?.serializedObject?.targetObject;
			if (target == null) return null;

			const System.Reflection.BindingFlags Flags = System.Reflection.BindingFlags.Instance
				| System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic
				| System.Reflection.BindingFlags.DeclaredOnly;
			for (Type t = target.GetType(); t != null && t != typeof(UnityEngine.Object); t = t.BaseType)
			{
				var field = t.GetField(mapProp.propertyPath, Flags);
				if (field != null)
					return typeof(RigMapAsset).IsAssignableFrom(field.FieldType) ? field.FieldType : null;
			}
			return null;
		}




		private static string DefaultFolder(SerializedProperty mapProp, string fallback = null)
		{
			if (mapProp != null && mapProp.objectReferenceValue is RigMapAsset existing)
			{
				string p = AssetDatabase.GetAssetPath(existing);
				if (!string.IsNullOrEmpty(p))
				{
					string dir = System.IO.Path.GetDirectoryName(p);
					if (!string.IsNullOrEmpty(dir)) return dir;
				}
			}
			return !string.IsNullOrEmpty(fallback) ? fallback : "Assets";
		}
	}
}
#endif
