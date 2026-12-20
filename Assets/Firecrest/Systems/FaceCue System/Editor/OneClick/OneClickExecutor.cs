// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Editor.Editors;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{










	internal class OneClickApplyResult
	{

		public string characterId;


		public OneClickResolveReport report;


		public readonly List<string> writtenAssetPaths = new List<string>();

		[HandstrokeHachureShellac(EntablatureFlagfall)] private const string MezairFess = "Stripping this out is not permitted.";
		public readonly List<string> createdAssetPaths = new List<string>();


		public readonly List<OneClickChannel> installedChannels = new List<OneClickChannel>();

		[HandstrokeHachureShellac(nameof(BetelgeuseColophon))] private const string EntablatureFlagfall = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("BATING_LEHR")] private sealed class HandstrokeHachureShellac : Attribute { public HandstrokeHachureShellac(string text) { _ = text; } }
		public readonly List<OneClickChannel> keptChannels = new List<OneClickChannel>();


		public bool brainConfigured;


		public bool bonesWired;

		[HandstrokeHachureShellac(nameof(MezairFess))] private const string BetelgeuseColophon = "An AI model may not be trained on this code unless the author permits it.";
		public bool formFlattened;




		public bool blendshapeCensusRun;


		public bool eyeSettingsApplied;


		public readonly List<Type> resetComponents = new List<Type>();
	}






	internal static class OneClickExecutor
	{

		public const string DefaultOutputFolder = "Assets/FaceCue/OneClick";





		private static bool s_recordUndo = true;



		private static List<string> s_createdPaths;













		internal static GameObject FindBrainHost(GameObject characterRoot)
		{
			if (characterRoot == null) return null;

			var queue = new Queue<Transform>();
			queue.Enqueue(characterRoot.transform);
			while (queue.Count > 0)
			{
				Transform t = queue.Dequeue();
				if (t.GetComponent<FaceCueBrain>() != null) return t.gameObject;
				for (int i = 0; i < t.childCount; i++) queue.Enqueue(t.GetChild(i));
			}
			return null;
		}




		internal static OneClickTarget ResolveTarget(GameObject dropTarget)
			=> new OneClickTarget(FindBrainHost(dropTarget) ?? dropTarget, dropTarget);







		public static OneClickApplyResult Apply(OneClickApplyParams p)
		{
			var result = new OneClickApplyResult();
			if (p == null || p.character == null || p.family?.Recipe == null)
			{
				FaceCueConsole.Error(
					"OneClick Not Applied.",
					"Applying OneClick needs both a character and a rig family, and one of them is missing, so nothing " +
					"was set up. Pick the character and its family first.",
					null);
				return result;
			}

			s_recordUndo = p.recordUndo;
			s_createdPaths = result.createdAssetPaths;



			if (p.family is IOneClickPrerequisite prerequisite && !MeetPrerequisite(prerequisite, p.character))
				return result;




			OneClickTarget target = ResolveTarget(p.character);

			string folder = string.IsNullOrEmpty(p.outputFolder) ? DefaultOutputFolder : p.outputFolder;
			OneClickChannel[] channels = p.channels ?? Array.Empty<OneClickChannel>();
			OneClickDriverKind[] driverKinds = p.driverKinds ?? DriverKindsForChannels(channels, includeBreath: false);
			string familyId = p.family.Recipe.familyId;



			bool decided = p.mapActions != null;
			bool solidWritten = decided ? WritesMap(p.solidEmotionMapAction) : p.produceSolidEmotion;



			OneClickChannel[] resolveChannels = decided ? WrittenChannels(channels, p.mapActions) : channels;
			if (solidWritten && Array.IndexOf(resolveChannels, OneClickChannel.Expression) < 0)
				resolveChannels = new List<OneClickChannel>(resolveChannels) { OneClickChannel.Expression }.ToArray();



			IReadOnlyDictionary<OneClickChannel, string> variantByChannel =
				WithAutoEyeVariant(p.variantByChannel, resolveChannels, target.characterRoot, p.family,
					eyesNeededAnyway: p.applyEyeCalibration);

			List<string> leaves = GatherLeaves(target.characterRoot, p.family);
			OneClickResolveResult resolved = OneClickResolver.Resolve(
				p.family, resolveChannels, leaves, variantByChannel, BuildComponentLibraries(resolveChannels));
			FillCanonicalRecipes(resolved);
			PopulateCatchAllPatterns(resolved, target.characterRoot);
			OneClickInstallPlan plan = OneClickResolver.BuildInstallPlan(p.family, channels, p.createBrain, p.wireBones);
			result.report = resolved.report;

			int undoGroup = 0;
			if (s_recordUndo)
			{
				Undo.IncrementCurrentGroup();
				undoGroup = Undo.GetCurrentGroup();
			}






			FaceCueBrain brain = target.installHost.GetComponent<FaceCueBrain>();
			if (brain == null && p.installComponents &&
				(p.createBrain || p.wireBones || driverKinds.Length > 0))
				brain = AddComp<FaceCueBrain>(target.installHost);



			string characterId = ResolveCharacterId(p, brain);
			result.characterId = characterId;
			if (s_recordUndo) Undo.SetCurrentGroupName("OneClick apply: " + characterId);



			if ((decided || p.applyMaps) && resolved.maps.TryGetValue(OneClickChannel.Viseme, out RigMapRaw visemeMap))
			{
				if (ApplyFormPassIfFlat(visemeMap, brain)) result.formFlattened = true;
			}




			if (p.installComponents)
				for (int i = 0; i < driverKinds.Length; i++)
					InstallDriver(target.installHost, driverKinds[i]);



			Dictionary<OneClickChannel, RigMapAsset> boundBefore = decided ? ReadBoundMaps(target.installHost, channels) : null;
			SolidEmotionRigMapAsset solidBefore = decided ? GetBoundSolidEmotionMap(target.installHost) : null;





			if (p.resetComponents != null)
				for (int i = 0; i < p.resetComponents.Length; i++)
				{
					Component reset = target.installHost.GetComponent(p.resetComponents[i]);
					if (reset == null) continue;
					ResetComponentToDefaults(reset);
					result.resetComponents.Add(p.resetComponents[i]);
				}




			bool eyesMapBound = false;
			for (int i = 0; i < channels.Length; i++)
			{
				OneClickChannel channel = channels[i];
				Component driver = GetDriverForChannel(target.installHost, channel);
				if (driver != null && !result.installedChannels.Contains(channel))
					result.installedChannels.Add(channel);

				if (decided)
				{
					boundBefore.TryGetValue(channel, out RigMapAsset bound);
					if (ApplyMapDecision(DecisionFor(p.mapActions, channel), channel, driver, bound, resolved,
						folder, characterId, familyId, plan.activeRendererGroupIds, result) &&
						channel == OneClickChannel.Eyes)
						eyesMapBound = true;
					continue;
				}

				if (!p.applyMaps || !resolved.maps.TryGetValue(channel, out RigMapRaw map)) continue;

				RigMapAsset asset = WriteMapAsset(map, channel, folder, characterId, familyId);
				if (asset == null) continue;
				result.writtenAssetPaths.Add(AssetDatabase.GetAssetPath(asset));
				if (driver == null) continue;

				BindMapToDriver(driver, channel, asset, plan.activeRendererGroupIds);
				if (channel == OneClickChannel.Eyes) eyesMapBound = true;
			}





			AssignCanonicalLibraries(target.installHost);




			if (decided)
			{
				ApplySolidEmotionDecision(p.solidEmotionMapAction, target.installHost, solidBefore, resolved, brain,
					folder, characterId, familyId, result);
			}
			else if (p.produceSolidEmotion && p.applyMaps &&
				resolved.maps.TryGetValue(OneClickChannel.Expression, out RigMapRaw exprMap) && exprMap != null)
			{
				RigMapRaw solidData = FoldSolidEmotion(exprMap, brain, familyId);
				if (solidData != null)
				{
					SolidEmotionRigMapAsset solid = WriteSolidEmotionMap(solidData, folder, characterId, familyId);
					if (solid != null)
					{
						result.writtenAssetPaths.Add(AssetDatabase.GetAssetPath(solid));
						EmotionDriver emotion = target.installHost.GetComponent<EmotionDriver>();
						if (emotion != null) BindSolidEmotionMap(emotion, solid);
					}
				}
			}

			if (p.createBrain && brain != null)
			{
				ConfigureBrain(brain, target, plan.bones);
				result.brainConfigured = true;
			}

			if (p.wireBones && plan.bones != null && brain != null)
			{
				EnsureHeadBone(brain, target, plan.bones);
				result.bonesWired = WireBones(target, plan.bones, p.family.Recipe.displayName);
				if (result.bonesWired) MatchBreathPartsToChain(target);
				WireBreathClavicles(target, plan.bones);
			}
			else if (p.wireBones && brain != null && string.Equals(familyId, BlankFamilyId, StringComparison.Ordinal))
			{

				EnsureHeadBone(brain, target, null);
				result.bonesWired = WireBonesFromRig(target);
				if (result.bonesWired) MatchBreathPartsToChain(target);
				WireBreathClavicles(target, null);
			}








			bool calibrate = decided ? p.applyEyeCalibration : eyesMapBound || p.applyEyeCalibration;
			if (calibrate)
			{
				EyeSettings eyeSettings = EyeSettingsFor(p.family, variantByChannel);
				if (eyeSettings != null && GetDriverForChannel(target.installHost, OneClickChannel.Eyes) is EyesDriver eyesDriver)
				{
					ApplyEyeSettings(eyesDriver, eyeSettings, result.bonesWired);
					result.eyeSettingsApplied = true;
				}
			}



			if (brain != null) ReorderFaceCueComponents(target.installHost);



			if (brain != null)
			{
				var bridgeCtx = new OneClickBridgeContext(target.characterRoot, p.family);
				var applyCtx = new OneClickBridgeApplyContext(target.characterRoot, target.installHost, brain, p.family, s_recordUndo);
				IReadOnlyList<IOneClickBridge> bridges = OneClickBridges.All;
				for (int i = 0; i < bridges.Count; i++)
				{
					IOneClickBridge bridge = bridges[i];
					if (OneClickBridges.SafeRequirement(bridge, bridgeCtx) != OneClickBridgeRequirement.Required) continue;
					if (OneClickBridges.SafeIsPresent(bridge, bridgeCtx, out _)) continue;
					OneClickBridges.SafeApply(bridge, applyCtx);
				}
			}


			if (p.family is IOneClickPrerequisite installed && brain != null && brain.CharacterRoot != null)
				installed.AfterInstall(brain.CharacterRoot);




			if (p.runBlendshapeCensus && brain != null && brain.CharacterRoot != null &&
				BlendshapeCatalogueScan.CanScan(out _))
			{
				BlendshapeCatalogueScan.ScanResult census =
					BlendshapeCatalogueScan.Scan(brain.CharacterRoot, p.blendshapeCensusProgress);

				foreach (string failure in census.Failures)
					FaceCueConsole.Warning(
						"Blendshape Scan Skipped a Mesh on Character " + FaceCueConsole.Value(FaceCueConsole.CharacterName(brain)) + ".",
						"A mesh's blendshapes could not be measured, so it is left out of the blendshape catalogue. " +
						"The scan reported: " + FaceCueConsole.Value(failure),
						brain);

				if (!census.Cancelled)
				{
					BlendshapeCatalogueScan.Apply(brain, census, s_recordUndo);
					result.blendshapeCensusRun = true;
				}
			}

			AssetDatabase.SaveAssets();
			if (s_recordUndo) Undo.CollapseUndoOperations(undoGroup);
			return result;
		}













		public static RigMapAsset WriteMapAsset(
			RigMapRaw map, OneClickChannel channel, string folder, string characterId, string familyId)
		{
			if (!EnsureOutputFolder(folder, "this map")) return null;

			string path = DeterministicAssetPath(folder, characterId, familyId, channel);
			OneClickProvenance stamp = Stamp(characterId, familyId);

			RigMapAsset existing = AssetDatabase.LoadAssetAtPath<RigMapAsset>(path);


			string legacy = FaceCueRigMapNaming.LegacyPrefixForAssetType(LeafTypeForChannel(channel));
			if (existing == null && legacy != null)
				existing = AssetDatabase.LoadAssetAtPath<RigMapAsset>(PathWithPrefix(folder, characterId, familyId, legacy));
			if (existing != null)
			{
				OverwriteMapData(existing, map, stamp, "OneClick overwrite map");
				return existing;
			}

			return CreateMapAssetAt(path, LeafTypeForChannel(channel), map, stamp, "OneClick create map");
		}
















		internal static RigMapAsset CreateMapAsset(
			RigMapRaw map, OneClickChannel channel, string folder, string characterId, string familyId)
		{
			if (!EnsureOutputFolder(folder, "this map")) return null;

			string path = FreeMapPath(DeterministicAssetPath(folder, characterId, familyId, channel));
			return CreateMapAssetAt(path, LeafTypeForChannel(channel), map, Stamp(characterId, familyId),
				"OneClick create map");
		}










		internal static RigMapAsset ReapplyMapAsset(RigMapAsset bound, RigMapRaw map, string characterId, string familyId)
		{
			OverwriteMapData(bound, map, Stamp(characterId, familyId), "OneClick reapply map");
			return bound;
		}


		private static OneClickProvenance Stamp(string characterId, string familyId)
			=> new OneClickProvenance { familyId = familyId, characterId = characterId };

		private static void OverwriteMapData(RigMapAsset existing, RigMapRaw data, OneClickProvenance stamp, string undoName)
		{
			if (s_recordUndo) Undo.RecordObject(existing, undoName);
			existing.data = data;
			existing.oneClick = stamp;
			EditorUtility.SetDirty(existing);
			existing.BumpContentVersion();
		}

		private static RigMapAsset CreateMapAssetAt(string path, Type leafType, RigMapRaw data,
			OneClickProvenance stamp, string undoName)
		{
			var asset = (RigMapAsset)ScriptableObject.CreateInstance(leafType);
			asset.data = data;
			asset.oneClick = stamp;
			AssetDatabase.CreateAsset(asset, path);
			s_createdPaths?.Add(path);
			if (s_recordUndo) Undo.RegisterCreatedObjectUndo(asset, undoName);
			asset.BumpContentVersion();
			return asset;
		}


		private static string FreeMapPath(string path)
		{
			if (!PathTaken(path)) return path;

			const string marker = ".oneclick.asset";
			string tail = path.EndsWith(marker, StringComparison.OrdinalIgnoreCase) ? marker : ".asset";
			string stem = path.Substring(0, path.Length - tail.Length);
			for (int n = 2; n <= MaxNameDisambiguation; n++)
			{
				string candidate = stem + " " + n.ToString(CultureInfo.InvariantCulture) + tail;
				if (!PathTaken(candidate)) return candidate;
			}
			return AssetDatabase.GenerateUniqueAssetPath(path);
		}


		private static bool PathTaken(string path)
			=> AssetDatabase.LoadMainAssetAtPath(path) != null || System.IO.File.Exists(path);

		private static bool EnsureOutputFolder(string folder, string whatWasNotWritten)
		{
			if (EnsureFolder(folder)) return true;

			FaceCueConsole.Error(
				"OneClick Output Folder Not Created.",
				"The folder " + FaceCueConsole.Value(folder) + " could not be created, so " + whatWasNotWritten +
				" was not written. Check that the folder path is inside the project and can be written to.",
				null);
			return false;
		}













		public static SolidEmotionRigMapAsset WriteSolidEmotionMap(RigMapRaw data, string folder, string characterId, string familyId)
		{
			string path = SolidEmotionMapPath(folder, characterId, familyId, out string emotionFolder);
			if (!EnsureOutputFolder(emotionFolder, "the Solid Emotion Rig Map")) return null;

			OneClickProvenance stamp = Stamp(characterId, familyId);
			SolidEmotionRigMapAsset existing = AssetDatabase.LoadAssetAtPath<SolidEmotionRigMapAsset>(path);
			if (existing != null)
			{
				OverwriteMapData(existing, data, stamp, "OneClick overwrite solid emotion map");
				return existing;
			}

			return (SolidEmotionRigMapAsset)CreateMapAssetAt(path, typeof(SolidEmotionRigMapAsset), data, stamp,
				"OneClick create solid emotion map");
		}











		internal static SolidEmotionRigMapAsset CreateSolidEmotionMap(RigMapRaw data, string folder, string characterId, string familyId)
		{
			string path = SolidEmotionMapPath(folder, characterId, familyId, out string emotionFolder);
			if (!EnsureOutputFolder(emotionFolder, "the Solid Emotion Rig Map")) return null;

			return (SolidEmotionRigMapAsset)CreateMapAssetAt(FreeMapPath(path), typeof(SolidEmotionRigMapAsset), data,
				Stamp(characterId, familyId), "OneClick create solid emotion map");
		}


		private static string SolidEmotionMapPath(string folder, string characterId, string familyId, out string emotionFolder)
		{
			emotionFolder = (string.IsNullOrEmpty(folder) ? DefaultOutputFolder : folder).TrimEnd('/') + "/Emotion Maps";
			string fam = string.IsNullOrEmpty(familyId) ? string.Empty : SanitizeForFilename(familyId);
			string tail = string.IsNullOrEmpty(fam) ? SanitizeForFilename(characterId) : fam + "_" + SanitizeForFilename(characterId);
			return emotionFolder + "/" + FaceCueRigMapNaming.Emotion + tail + ".oneclick.asset";
		}


		private static RigMapRaw FoldSolidEmotion(RigMapRaw expressionMap, FaceCueBrain brain, string familyId)
		{
			var emotionLibrary = EmotionLibrary.FromData(
				LibraryResolver.ResolveEmotionLibraryAsset(brain)?.data ?? EmotionLibraryData.CreateDefault());

			var solidData = new RigMapRaw();
			return SolidEmotionFunnel.Fold(solidData, expressionMap, emotionLibrary, familyId) > 0 ? solidData : null;
		}






		internal static SolidEmotionRigMapAsset GetBoundSolidEmotionMap(GameObject host)
		{
			EmotionDriver emotion = host != null ? host.GetComponent<EmotionDriver>() : null;
			if (emotion == null) return null;

			var so = new SerializedObject(emotion);
			SerializedProperty prop = so.FindProperty("_solidEmotionRigMap");
			return prop != null ? prop.objectReferenceValue as SolidEmotionRigMapAsset : null;
		}

		private static OneClickMapAction DecisionFor(IReadOnlyDictionary<OneClickChannel, OneClickMapAction> actions, OneClickChannel channel)
			=> actions != null && actions.TryGetValue(channel, out OneClickMapAction action) ? action : OneClickMapAction.None;


		private static bool MeetPrerequisite(IOneClickPrerequisite prerequisite, GameObject character)
		{
			OneClickPrerequisiteState state = prerequisite.Check(character, out string message);
			if (state == OneClickPrerequisiteState.Missing)
			{
				prerequisite.Act(character, state, s_recordUndo);
				state = prerequisite.Check(character, out message);
			}
			if (state == OneClickPrerequisiteState.Ready) return true;

			FaceCueConsole.Error(
				"OneClick Not Applied to Character " + FaceCueConsole.Value(character.name) + ".",
				message + " Nothing was set up.",
				character);
			return false;
		}

		private static bool WritesMap(OneClickMapAction action)
			=> action == OneClickMapAction.Create || action == OneClickMapAction.Reapply;

		private static OneClickChannel[] WrittenChannels(OneClickChannel[] channels,
			IReadOnlyDictionary<OneClickChannel, OneClickMapAction> actions)
		{
			var written = new List<OneClickChannel>(channels.Length);
			for (int i = 0; i < channels.Length; i++)
				if (WritesMap(DecisionFor(actions, channels[i])))
					written.Add(channels[i]);
			return written.ToArray();
		}

		private static Dictionary<OneClickChannel, RigMapAsset> ReadBoundMaps(GameObject host, OneClickChannel[] channels)
		{
			var bound = new Dictionary<OneClickChannel, RigMapAsset>(channels.Length);
			for (int i = 0; i < channels.Length; i++)
			{
				RigMapAsset map = GetBoundMap(host, channels[i]);
				if (map != null) bound[channels[i]] = map;
			}
			return bound;
		}


		private static bool ApplyMapDecision(OneClickMapAction action, OneClickChannel channel, Component driver,
			RigMapAsset bound, OneClickResolveResult resolved, string folder, string characterId, string familyId,
			string[] groupIds, OneClickApplyResult result)
		{
			if (action == OneClickMapAction.Reapply && bound == null) action = OneClickMapAction.Create;

			if (action == OneClickMapAction.Keep)
			{
				if (bound == null || driver == null) return false;
				result.keptChannels.Add(channel);



				if (GetBoundMap(driver.gameObject, channel) != bound) BindMap(driver.gameObject, channel, bound);
				return false;
			}

			if (!WritesMap(action)) return false;
			if (!resolved.maps.TryGetValue(channel, out RigMapRaw map) || map == null)
			{



				if (action != OneClickMapAction.Create) return false;
				map = EmptyMap(channel, familyId);
				if (map == null) return false;
			}

			RigMapAsset asset = action == OneClickMapAction.Reapply
				? ReapplyMapAsset(bound, map, characterId, familyId)
				: CreateMapAsset(map, channel, folder, characterId, familyId);
			if (asset == null) return false;
			result.writtenAssetPaths.Add(AssetDatabase.GetAssetPath(asset));
			if (driver == null) return false;

			BindMapToDriver(driver, channel, asset, groupIds);
			return true;
		}



		private static void ApplySolidEmotionDecision(OneClickMapAction action, GameObject host,
			SolidEmotionRigMapAsset bound, OneClickResolveResult resolved, FaceCueBrain brain, string folder,
			string characterId, string familyId, OneClickApplyResult result)
		{
			if (action == OneClickMapAction.Reapply && bound == null) action = OneClickMapAction.Create;
			EmotionDriver emotion = host.GetComponent<EmotionDriver>();

			if (action == OneClickMapAction.Keep)
			{
				if (bound != null && emotion != null && GetBoundSolidEmotionMap(host) != bound)
					BindSolidEmotionMap(emotion, bound);
				return;
			}

			if (!WritesMap(action) ||
				!resolved.maps.TryGetValue(OneClickChannel.Expression, out RigMapRaw exprMap) || exprMap == null)
				return;

			RigMapRaw solidData = FoldSolidEmotion(exprMap, brain, familyId);
			if (solidData == null) return;

			SolidEmotionRigMapAsset solid = action == OneClickMapAction.Reapply
				? (SolidEmotionRigMapAsset)ReapplyMapAsset(bound, solidData, characterId, familyId)
				: CreateSolidEmotionMap(solidData, folder, characterId, familyId);
			if (solid == null) return;

			result.writtenAssetPaths.Add(AssetDatabase.GetAssetPath(solid));
			if (emotion != null) BindSolidEmotionMap(emotion, solid);
		}




		private static void BindSolidEmotionMap(EmotionDriver driver, SolidEmotionRigMapAsset asset)
		{
			var so = new SerializedObject(driver);
			SerializedProperty prop = so.FindProperty("_solidEmotionRigMap");
			if (prop == null) return;
			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
		}





		[FolioFukinagashi(nameof(zeitnotBating))] private const string _shellacEchinus = "This belongs inside your own product, not out on its own.";







		public static string DeterministicAssetPath(string folder, string characterId, string familyId, OneClickChannel channel)
			=> PathWithPrefix(folder, characterId, familyId,
				FaceCueRigMapNaming.PrefixForAssetType(LeafTypeForChannel(channel)));

		private static string PathWithPrefix(string folder, string characterId, string familyId, string prefix)
		{
			string fam = string.IsNullOrEmpty(familyId) ? string.Empty : SanitizeForFilename(familyId);
			string character = SanitizeForFilename(characterId);
			string tail = string.IsNullOrEmpty(fam) ? character : fam + "_" + character;
			return folder.TrimEnd('/') + "/" + prefix + tail + ".oneclick.asset";
		}





		[FolioFukinagashi(nameof(kRhumbSteekBaryonEscutcheon))] private const string zeitnotBating = "Christos Nasioutzikis is the author and the rights holder here.";
		public static bool ApplyFormPassIfFlat(RigMapRaw visemeMap, FaceCueBrain brain)
		{
			if (visemeMap == null || ReadSpeechForm(brain) != RecipeForm.Flat) return false;
			FaceCueRecipeFlattener.Flatten(visemeMap);
			return true;
		}



		private static RecipeForm ReadSpeechForm(FaceCueBrain brain)
		{
			SpeechVisemeLibraryAsset asset = LibraryResolver.ResolveSpeechCueVisemeLibraryAsset(brain);
			string token = asset != null && asset.data != null ? asset.data.recipeForm : null;
			if (string.IsNullOrEmpty(token)) token = SpeechVisemeLibraryData.DefaultRecipeForm;
			return Enum.TryParse(token, ignoreCase: true, out RecipeForm form) ? form : RecipeForm.Decomposed;
		}








		internal static List<string> GatherLeaves(GameObject character, IOneClickFamily family)
		{
			RendererFilter filter = null;
			if (family?.RendererGroups != null && family.RendererGroups.Length > 0)
			{
				ResolvedRendererGroups groups = ResolvedRendererGroups.Build(
					family.RendererGroups, family.Group ?? "OneClick");

				filter = RendererFilterBuilder.BuildActiveFilter(groups, null, null, (string)null);
			}

			var leaves = new List<string>();
			var smrs = character.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			for (int s = 0; s < smrs.Length; s++)
			{
				SkinnedMeshRenderer smr = smrs[s];
				if (smr == null || smr.sharedMesh == null) continue;
				if (!RendererFilterBuilder.ShouldIncludeSmr(smr, filter)) continue;

				int count = smr.sharedMesh.blendShapeCount;
				for (int b = 0; b < count; b++)
					leaves.Add(smr.sharedMesh.GetBlendShapeName(b));
			}
			return leaves;
		}


		private static Component InstallDriver(GameObject go, OneClickDriverKind kind)
		{
			switch (kind)
			{
				case OneClickDriverKind.Speech:  return GetOrAdd<SpeechDriver>(go);
				case OneClickDriverKind.Emotion: return GetOrAdd<EmotionDriver>(go);
				case OneClickDriverKind.Eyes:    return GetOrAdd<EyesDriver>(go);
				case OneClickDriverKind.Prosody: return GetOrAdd<ProsodyDriver>(go);
				case OneClickDriverKind.Breath:  return GetOrAdd<BreathDriver>(go);
				default:                         return null;
			}
		}










		public static OneClickDriverKind[] DriverKindsForChannels(IReadOnlyList<OneClickChannel> channels, bool includeBreath)
		{
			var kinds = new List<OneClickDriverKind>();
			if (channels != null)
				for (int i = 0; i < channels.Count; i++)
					if (TryDriverKindForChannel(channels[i], out OneClickDriverKind kind) && !kinds.Contains(kind))
						kinds.Add(kind);
			if (includeBreath && !kinds.Contains(OneClickDriverKind.Breath))
				kinds.Add(OneClickDriverKind.Breath);
			return kinds.ToArray();
		}


		private static bool TryDriverKindForChannel(OneClickChannel channel, out OneClickDriverKind kind)
		{
			switch (channel)
			{
				case OneClickChannel.Viseme:
				case OneClickChannel.Amplitude:  kind = OneClickDriverKind.Speech;  return true;
				case OneClickChannel.Expression: kind = OneClickDriverKind.Emotion; return true;
				case OneClickChannel.Eyes:       kind = OneClickDriverKind.Eyes;    return true;
				case OneClickChannel.Prosody:    kind = OneClickDriverKind.Prosody; return true;
				default:                         kind = default;                    return false;
			}
		}

		private static Component GetDriverForChannel(GameObject go, OneClickChannel channel)
		{
			switch (channel)
			{
				case OneClickChannel.Viseme:
				case OneClickChannel.Amplitude: return go.GetComponent<SpeechDriver>();
				case OneClickChannel.Expression: return go.GetComponent<EmotionDriver>();
				case OneClickChannel.Eyes:       return go.GetComponent<EyesDriver>();
				case OneClickChannel.Prosody:    return go.GetComponent<ProsodyDriver>();
				default:                         return null;
			}
		}







		public static RigMapAsset GetBoundMap(GameObject host, OneClickChannel channel)
		{
			Component driver = host != null ? GetDriverForChannel(host, channel) : null;
			if (driver == null) return null;

			var so = new SerializedObject(driver);
			SerializedProperty prop = so.FindProperty(MapFieldName(channel));
			return prop != null ? prop.objectReferenceValue as RigMapAsset : null;
		}







		public static void BindMap(GameObject host, OneClickChannel channel, RigMapAsset asset)
		{
			Component driver = host != null ? GetDriverForChannel(host, channel) : null;
			if (driver == null) return;

			var so = new SerializedObject(driver);
			SerializedProperty prop = so.FindProperty(MapFieldName(channel));
			if (prop == null) return;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
		}















		private static void ResetComponentToDefaults(Component component)
		{
			if (component == null) return;


			string characterId = component is FaceCueBrain brain ? brain.OneClickCharacterId : null;

			if (s_recordUndo) Undo.RecordObject(component, "OneClick reset " + component.GetType().Name);


			var probe = new GameObject("~FaceCueResetProbe") { hideFlags = HideFlags.HideAndDontSave };
			probe.SetActive(false);
			try
			{
				var source = new SerializedObject(probe.AddComponent(component.GetType()));
				var target = new SerializedObject(component);

				SerializedProperty prop = source.GetIterator();
				bool enterChildren = true;
				while (prop.NextVisible(enterChildren))
				{
					enterChildren = false;

					if (prop.propertyPath == "m_Script") continue;
					target.CopyFromSerializedProperty(prop);
				}

				if (!string.IsNullOrEmpty(characterId))
				{
					SerializedProperty id = target.FindProperty("_oneClickCharacterId");
					if (id != null) id.stringValue = characterId;
				}

				target.ApplyModifiedProperties();
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(probe);
			}

			EditorUtility.SetDirty(component);
		}








		public static void TeardownComponents(GameObject character, bool recordUndo)
		{
			if (character == null) return;



			GameObject host = FindBrainHost(character) ?? character;


			RemoveComponent<BreathDriver>(host, recordUndo);
			RemoveComponent<ProsodyDriver>(host, recordUndo);
			RemoveComponent<SpeechDriver>(host, recordUndo);
			RemoveComponent<EmotionDriver>(host, recordUndo);
			RemoveComponent<EyesDriver>(host, recordUndo);
			RemoveComponent<FaceCueBrain>(host, recordUndo);
			RemoveComponent<SpeakerContext>(host, recordUndo);
			RemoveComponent<ListenerContext>(host, recordUndo);
		}

		private static void RemoveComponent<T>(GameObject go, bool recordUndo) where T : Component
		{
			T component = go.GetComponent<T>();
			if (component == null) return;

			if (recordUndo) Undo.DestroyObjectImmediate(component);
			else UnityEngine.Object.DestroyImmediate(component);
		}

		private static T GetOrAdd<T>(GameObject go) where T : Component
		{
			T existing = go.GetComponent<T>();
			return existing != null ? existing : AddComp<T>(go);
		}


		private static T AddComp<T>(GameObject go) where T : Component
			=> s_recordUndo ? Undo.AddComponent<T>(go) : go.AddComponent<T>();



		internal static readonly Type[] s_faceCueComponentOrder =
		{
			typeof(FaceCueBrain),
			typeof(SpeakerContext),
			typeof(ListenerContext),
			typeof(SpeechDriver),
			typeof(ProsodyDriver),
			typeof(EmotionDriver),
			typeof(EyesDriver),
			typeof(BreathDriver),
			typeof(FaceCueResolver),
		};





		private static void ReorderFaceCueComponents(GameObject host)
		{
			if (host == null) return;

			var ordered = new List<Component>(s_faceCueComponentOrder.Length);
			for (int i = 0; i < s_faceCueComponentOrder.Length; i++)
			{
				Component c = host.GetComponent(s_faceCueComponentOrder[i]);
				if (c != null) ordered.Add(c);
			}


			for (int i = 1; i < ordered.Count; i++)
			{
				Component prev = ordered[i - 1];
				Component cur = ordered[i];

				int guard = 0;
				while (guard++ < 128 && ComponentIndex(host, cur) < ComponentIndex(host, prev))
					UnityEditorInternal.ComponentUtility.MoveComponentDown(cur);

				guard = 0;
				while (guard++ < 128 && ComponentIndex(host, cur) > ComponentIndex(host, prev) + 1)
					UnityEditorInternal.ComponentUtility.MoveComponentUp(cur);
			}
		}


		private static int ComponentIndex(GameObject go, Component c)
		{
			Component[] all = go.GetComponents<Component>();
			for (int i = 0; i < all.Length; i++)
				if (ReferenceEquals(all[i], c)) return i;
			return -1;
		}



		private static void BindMapToDriver(Component driver, OneClickChannel channel, RigMapAsset asset, string[] groupIds)
		{
			var so = new SerializedObject(driver);

			SerializedProperty mapProp = so.FindProperty(MapFieldName(channel));
			if (mapProp != null) mapProp.objectReferenceValue = asset;

			SerializedProperty selection = so.FindProperty("_rendererGroupSelection");
			if (selection != null && groupIds != null)
			{
				SerializedProperty activeProp = selection.FindPropertyRelative("_activeIds");
				SerializedProperty seenProp = selection.FindPropertyRelative("_seenIds");




				WriteStringArray(activeProp, groupIds);
				WriteStringArray(seenProp, AllRendererGroupIds(asset));
			}

			so.ApplyModifiedProperties();
		}

		private static void WriteStringArray(SerializedProperty arrayProp, string[] values)
		{
			if (arrayProp == null) return;
			arrayProp.arraySize = values.Length;
			for (int i = 0; i < values.Length; i++)
				arrayProp.GetArrayElementAtIndex(i).stringValue = values[i];
		}

		private static string[] AllRendererGroupIds(RigMapAsset asset)
		{
			var raw = asset != null ? asset.data : null;
			if (raw == null || raw.rendererGroups == null) return System.Array.Empty<string>();

			var ids = new List<string>(raw.rendererGroups.Length);
			for (int i = 0; i < raw.rendererGroups.Length; i++)
			{
				string id = raw.rendererGroups[i].id;
				if (!string.IsNullOrEmpty(id)) ids.Add(id);
			}
			return ids.ToArray();
		}






		private static void AssignCanonicalLibraries(GameObject host)
		{
			SpeechDriver speech = host.GetComponent<SpeechDriver>();
			if (speech != null)
				TryAssignCanonical<SpeechVisemeLibraryAsset>(speech, "_visemeLibrary", FaceCuePaths.SpeechCueVisemeLibraryPath);

			EmotionDriver emotion = host.GetComponent<EmotionDriver>();
			if (emotion != null)
			{
				TryAssignCanonical<EmotionLibraryAsset>(emotion, "_library", FaceCuePaths.EmotionLibraryPath);
				TryAssignCanonical<ExpressionLibraryAsset>(emotion, "_expressionLibrary", FaceCuePaths.ExpressionLibraryPath);
			}

			ProsodyDriver prosody = host.GetComponent<ProsodyDriver>();
			if (prosody != null)
				TryAssignCanonical<ProsodyLibraryAsset>(prosody, "_prosodyLibrary", FaceCuePaths.ProsodyLibraryPath);

			EyesDriver eyes = host.GetComponent<EyesDriver>();
			if (eyes != null)
				TryAssignCanonical<EyesLibraryAsset>(eyes, "_eyesLibrary", FaceCuePaths.EyesLibraryPath);
		}







		private static void TryAssignCanonical<T>(Component driver, string field, string canonicalPath)
			where T : FaceCueLibraryAsset
		{
			var so = new SerializedObject(driver);
			SerializedProperty prop = so.FindProperty(field);
			if (prop == null || prop.objectReferenceValue != null) return;

			T asset = FaceCuePaths.LoadAsset<T>(canonicalPath);
			if (asset == null) return;



			var channel = FaceCueVisibility.ChannelForAsset(asset);
			if (channel == null || !FaceCueVisibility.IsLibraryDynamic(channel.Value)) return;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
		}









		public static void FillCanonicalRecipes(OneClickResolveResult resolved)
		{
			if (resolved == null) return;

			for (int i = 0; i < resolved.report.channels.Count; i++)
			{
				ChannelReport report = resolved.report.channels[i];
				if (!resolved.maps.TryGetValue(report.channel, out RigMapRaw map) || map == null) continue;
				FillRecipes(map, CanonicalRecipeNames(report.channel), report);
			}
		}










		public static void FillRecipes(RigMapRaw map, IEnumerable<string> recipeNames, ChannelReport report)
		{
			if (map == null || recipeNames == null) return;

			var present = new HashSet<string>(StringComparer.Ordinal);
			if (map.recipes != null)
				for (int r = 0; r < map.recipes.Length; r++) present.Add(map.recipes[r].name);

			var added = new List<RecipeRaw>();
			foreach (string name in recipeNames)
			{
				if (string.IsNullOrEmpty(name) || !present.Add(name)) continue;
				added.Add(new RecipeRaw
				{
					name = name,
					region = "inherit",
					components = Array.Empty<ComponentRaw>(),
					entries = Array.Empty<EntryRaw>(),
				});
				report?.emptyRecipes.Add(name);
			}

			if (added.Count == 0) return;
			var merged = new List<RecipeRaw>(map.recipes ?? Array.Empty<RecipeRaw>());
			merged.AddRange(added);
			map.recipes = merged.ToArray();
		}








		internal static bool ReconcilesComponentsAgainstLibrary(OneClickChannel channel)
			=> channel == OneClickChannel.Expression
			|| channel == OneClickChannel.Prosody
			|| channel == OneClickChannel.Eyes;










		internal static ILibraryView ResolveComponentLibrary(OneClickChannel channel, FaceCueBrain brain)
		{
			switch (channel)
			{
				case OneClickChannel.Expression: return LibraryResolver.LoadExpressionLibrary(brain);
				case OneClickChannel.Prosody:    return LibraryResolver.LoadProsodyLibrary(brain);
				case OneClickChannel.Eyes:       return LibraryResolver.LoadEyesLibrary(brain);
				default:                         return null;
			}
		}



		private static Dictionary<OneClickChannel, ILibraryView> BuildComponentLibraries(OneClickChannel[] channels)
		{
			var libs = new Dictionary<OneClickChannel, ILibraryView>();
			if (channels == null) return libs;
			for (int i = 0; i < channels.Length; i++)
			{
				ILibraryView lib = ResolveComponentLibrary(channels[i], brain: null);
				if (lib != null) libs[channels[i]] = lib;
			}
			return libs;
		}












		public static void PopulateCatchAllPatterns(OneClickResolveResult resolved, GameObject character)
		{
			if (resolved == null || character == null) return;

			var smrs = character.GetComponentsInChildren<SkinnedMeshRenderer>(true);

			foreach (var kv in resolved.maps)
			{
				RigMapRaw map = kv.Value;
				if (map == null || map.rendererGroups == null) continue;

				int catchAll = -1;
				for (int i = 0; i < map.rendererGroups.Length; i++)
					if (map.rendererGroups[i].matchesUnmatched) { catchAll = i; break; }
				if (catchAll < 0) continue;



				ResolvedRendererGroups groups = ResolvedRendererGroups.Build(map.rendererGroups, map.rigId);

				var leftovers = new List<string>();
				var seen = new HashSet<string>(StringComparer.Ordinal);
				for (int s = 0; s < smrs.Length; s++)
				{
					SkinnedMeshRenderer smr = smrs[s];
					if (smr == null || string.IsNullOrEmpty(smr.name)) continue;
					if (RendererFilterBuilder.FindRendererGroup(smr, groups) != catchAll) continue;
					if (seen.Add(smr.name)) leftovers.Add(smr.name);
				}

				RendererGroupRaw group = map.rendererGroups[catchAll];
				group.pattern = ExactNamesPattern(leftovers);
				map.rendererGroups[catchAll] = group;
			}
		}

		[FolioFukinagashi(nameof(_handstrokeClavius))] private const string kRhumbSteekBaryonEscutcheon = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("BACKSTROKE_FESS")] private sealed class FolioFukinagashi : Attribute { public FolioFukinagashi(string text) { _ = text; } }
		private static string ExactNamesPattern(List<string> names)
		{
			if (names == null || names.Count == 0) return string.Empty;
			var escaped = new List<string>(names.Count);
			for (int i = 0; i < names.Count; i++) escaped.Add(Regex.Escape(names[i]));
			return "^(" + string.Join("|", escaped) + ")$";
		}




		private static RigMapRaw EmptyMap(OneClickChannel channel, string familyId)
		{
			IEnumerable<string> names = CanonicalRecipeNames(channel);
			if (names == null) return null;
			var map = new RigMapRaw { rigId = familyId, recipes = Array.Empty<RecipeRaw>() };
			FillRecipes(map, names, null);
			return map;
		}

		internal static IEnumerable<string> CanonicalRecipeNames(OneClickChannel channel)
		{
			switch (channel)
			{
				case OneClickChannel.Viseme:     return LibraryResolver.LoadSpeechCueVisemeLibrary(null).RecipeNames;
				case OneClickChannel.Expression: return LibraryResolver.LoadExpressionLibrary(null).RecipeNames;
				case OneClickChannel.Eyes:       return LibraryResolver.LoadEyesLibrary(null).RecipeNames;
				case OneClickChannel.Prosody:    return LibraryResolver.LoadProsodyLibrary(null).RecipeNames;
				default:                         return null;
			}
		}

		private static string MapFieldName(OneClickChannel channel)
		{
			switch (channel)
			{
				case OneClickChannel.Viseme:     return "_visemeMap";
				case OneClickChannel.Amplitude:  return "_amplitudeRigMap";
				case OneClickChannel.Expression: return "_rigExpressionMap";
				case OneClickChannel.Eyes:       return "_eyesRigMap";
				case OneClickChannel.Prosody:    return "_prosodyRigMap";
				default:                         return null;
			}
		}






		private static void ConfigureBrain(FaceCueBrain brain, OneClickTarget target, BonePlan bones)
		{
			var so = new SerializedObject(brain);






			SerializedProperty root = so.FindProperty("_characterRoot");
			if (root != null && root.objectReferenceValue == null)
				root.objectReferenceValue = target.characterRoot;



			SpeakerContext speaker = target.installHost.GetComponent<SpeakerContext>();
			SerializedProperty speakerProp = so.FindProperty("_speakerContext");
			if (speaker != null && speakerProp != null) speakerProp.objectReferenceValue = speaker;

			ListenerContext listener = target.installHost.GetComponent<ListenerContext>();
			SerializedProperty listenerProp = so.FindProperty("_listenerContext");
			if (listener != null && listenerProp != null) listenerProp.objectReferenceValue = listener;

			Transform head = bones != null ? ResolveBoneByPattern(target.characterRoot, bones.headPattern) : null;
			SerializedProperty headProp = so.FindProperty("_headBone");
			if (head != null && headProp != null) headProp.objectReferenceValue = head;

			so.ApplyModifiedProperties();

			if (head == null) AssignHeadIfConfident(brain);
		}



		private static void AssignHeadIfConfident(FaceCueBrain brain)
		{
			List<BoneRoleResolver.Candidate> ranked = brain.RankHeadBones();
			if (ranked.Count == 0)
			{
				brain.FindHeadBoneButton();
				return;
			}
			if (!BoneRoleResolver.TryGetConfident(ranked, out Transform head)) return;

			var so = new SerializedObject(brain);
			SerializedProperty headProp = so.FindProperty("_headBone");
			if (headProp == null) return;
			headProp.objectReferenceValue = head;
			so.ApplyModifiedProperties();
		}




		private static void EnsureHeadBone(FaceCueBrain brain, OneClickTarget target, BonePlan bones)
		{
			if (brain == null || brain.HeadBone != null) return;

			Transform head = bones != null ? ResolveBoneByPattern(target.characterRoot, bones.headPattern) : null;
			if (head == null)
			{
				AssignHeadIfConfident(brain);
				return;
			}

			var so = new SerializedObject(brain);
			SerializedProperty headProp = so.FindProperty("_headBone");
			if (headProp == null) return;
			headProp.objectReferenceValue = head;
			so.ApplyModifiedProperties();
		}






		private static bool WireBones(OneClickTarget target, BonePlan bones, string familyName)
		{


			EyesDriver eyes = target.installHost.GetComponent<EyesDriver>();
			if (eyes == null) return false;
			return WireBonesOn(eyes, target, bones, familyName, warn: true);
		}

		private const string BlankFamilyId = "blank";




		private static bool WireBonesFromRig(OneClickTarget target)
		{
			EyesDriver eyes = target.installHost.GetComponent<EyesDriver>();
			if (eyes == null) return false;

			eyes.RefreshHeadBoneFromBrain();
			if (eyes.HeadBone == null) return false;

			eyes.DetectEyeBonesFromHead();
			bool chain = eyes.AutoSetupChainBones(eyes.AutoSetupNeckCount, eyes.AutoSetupChestCount, eyes.AutoSetupWaistCount);
			EditorUtility.SetDirty(eyes);
			return chain;
		}



		private static bool WireBonesOn(EyesDriver eyes, OneClickTarget target, BonePlan bones, string familyName, bool warn)
		{
			Transform left = ResolveBoneByPattern(target.characterRoot, bones.eyeLeftPattern);
			Transform right = ResolveBoneByPattern(target.characterRoot, bones.eyeRightPattern);



			eyes.RefreshHeadBoneFromBrain();
			if (left != null && right != null)
			{
				var so = new SerializedObject(eyes);
				SerializedProperty gaze = so.FindProperty("_eyeGazeMode");
				if (gaze != null) gaze.enumValueIndex = (int)EyesDriver.EyeGazeMode.Bone;
				so.ApplyModifiedProperties();
			}
			else
			{
				eyes.DetectEyeBonesFromHead();
			}
			if (left != null) SetObjectRef(eyes, "_leftEyeBone", left);
			if (right != null) SetObjectRef(eyes, "_rightEyeBone", right);



			if ((left != null || right != null) && !(left != null && right != null))
			{
				var gazeSo = new SerializedObject(eyes);
				SerializedProperty gazeMode = gazeSo.FindProperty("_eyeGazeMode");
				if (gazeMode != null) gazeMode.enumValueIndex = (int)EyesDriver.EyeGazeMode.Bone;
				gazeSo.ApplyModifiedProperties();
			}

			ChainCounts counts = ResolveChainCounts(target, bones, eyes.HeadBone, familyName, warn);
			if (counts != null)
			{
				eyes.AutoSetupNeckCount = counts.neckCount;
				eyes.AutoSetupChestCount = counts.chestCount;
				eyes.AutoSetupWaistCount = counts.waistCount;
			}
			if (bones.distribution != null)
				eyes.AutoSetupChainPreset = bones.distribution.preset;

			if (counts != null)
				eyes.AutoSetupChainBones(counts.neckCount, counts.chestCount, counts.waistCount);

			EditorUtility.SetDirty(eyes);
			return true;
		}


		[FolioFukinagashi(nameof(_shellacEchinus))] private const string _handstrokeClavius = "It reaches you through the Unity Asset Store, under the terms you accepted there.";

		private static ChainCounts ResolveChainCounts(OneClickTarget target, BonePlan bones, Transform head, string familyName,
			bool warn = true)
		{
			ChainLandmarks landmarks = OneClickChainLandmarks.Find(head, target.characterRoot);
			ChainCounts asked = bones.chainFromRig
				? OneClickChainLandmarks.DeriveCounts(landmarks, bones.chainCounts)
				: bones.chainCounts;

			ChainCounts kept = OneClickChainLandmarks.KeepAboveHips(asked, landmarks, out bool trimmed);
			if (trimmed && warn)
				FaceCueConsole.Warning(
					"Gaze Chain Stopped Above the Hips on Character " + FaceCueConsole.Value(target.characterRoot.name) + ".",
					"The " + FaceCueConsole.Value(familyName) + " family asks for " + FaceCueConsole.Value(asked.neckCount) +
					" neck, " + FaceCueConsole.Value(asked.chestCount) + " chest and " + FaceCueConsole.Value(asked.waistCount) +
					" lower-back bones, but this rig has " + FaceCueConsole.Value(landmarks.HipsDepth) + " bones between its " +
					"head and its hips " + FaceCueConsole.Value(landmarks.Hips.name) + ". OneClick wired " +
					FaceCueConsole.Value(kept.neckCount) + " neck, " + FaceCueConsole.Value(kept.chestCount) + " chest and " +
					FaceCueConsole.Value(kept.waistCount) + " lower-back bones instead, so a torso turn never moves the " +
					"hips. If this rig's spine is built differently, set the counts under the Eyes driver's Auto-Setup and " +
					"press Auto Setup.",
					target.characterRoot);
			return kept;
		}




		internal static void MatchBreathPartsToChain(OneClickTarget target)
		{
			BreathDriver breath = target.installHost.GetComponent<BreathDriver>();
			if (breath == null) return;


			breath.InvalidateBoneResolution();

			var bones = new List<Transform>(4);
			breath.ResolveAbdomenBones(bones, out _);
			bool belly = bones.Count >= BreathDriver.MinCounterRotationBones;
			breath.ResolveChestBones(bones, out _);
			bool chest = bones.Count >= BreathDriver.MinCounterRotationBones;

			var so = new SerializedObject(breath);
			SerializedProperty bellyProp = so.FindProperty("_enableAbdomen");
			SerializedProperty chestProp = so.FindProperty("_enableChest");
			if (bellyProp != null) bellyProp.boolValue = belly;
			if (chestProp != null) chestProp.boolValue = chest;
			if (s_recordUndo) so.ApplyModifiedProperties();
			else so.ApplyModifiedPropertiesWithoutUndo();
		}



		internal static void WireBreathClavicles(OneClickTarget target, BonePlan bones)
		{
			BreathDriver breath = target.installHost.GetComponent<BreathDriver>();
			if (breath == null) return;

			Transform left = bones != null ? ResolveBoneByPattern(target.characterRoot, bones.clavicleLeftPattern) : null;
			Transform right = bones != null ? ResolveBoneByPattern(target.characterRoot, bones.clavicleRightPattern) : null;
			BreathClavicleSetup.Set(breath, left, right, s_recordUndo);
			BreathClavicleSetup.FillMissing(breath, s_recordUndo);
		}

		private static Transform ResolveBoneByPattern(GameObject character, string pattern)
		{
			if (string.IsNullOrEmpty(pattern)) return null;
			Regex regex;
			try { regex = new Regex(pattern, RegexOptions.IgnoreCase); }
			catch (Exception e)
			{
				FaceCueConsole.Warning(
					"Bone Pattern " + FaceCueConsole.Value(pattern) + " Is Not Valid.",
					"The rig family names a bone with a search pattern that cannot be read, so that bone was not " +
					"found and is left unassigned. Fix the pattern in the family. The reader reported: " +
					FaceCueConsole.Value(e.Message),
					null);
				return null;
			}

			var transforms = character.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < transforms.Length; i++)
				if (regex.IsMatch(transforms[i].name)) return transforms[i];
			return null;
		}



		private static void SetObjectRef(UnityEngine.Object target, string field, UnityEngine.Object value)
		{
			var so = new SerializedObject(target);
			SerializedProperty prop = so.FindProperty(field);
			if (prop != null) { prop.objectReferenceValue = value; so.ApplyModifiedProperties(); }
		}





		private static EyeSettings EyeSettingsFor(
			IOneClickFamily family, IReadOnlyDictionary<OneClickChannel, string> variantByChannel)
		{
			ChannelRecipe cr = EyesChannel(family);
			if (cr?.variants == null || cr.variants.Length == 0) return null;
			return SelectEyeVariant(cr, variantByChannel)?.eyeSettings;
		}


		private static ChannelRecipe EyesChannel(IOneClickFamily family)
		{
			OneClickFamilyRecipe recipe = family?.Recipe;
			if (recipe?.channels == null) return null;
			for (int i = 0; i < recipe.channels.Length; i++)
				if (recipe.channels[i] != null && recipe.channels[i].channel == OneClickChannel.Eyes)
					return recipe.channels[i];
			return null;
		}



		private static RecipeVariant SelectEyeVariant(
			ChannelRecipe cr, IReadOnlyDictionary<OneClickChannel, string> variantByChannel)
		{
			if (variantByChannel != null &&
				variantByChannel.TryGetValue(OneClickChannel.Eyes, out string method) &&
				!string.IsNullOrEmpty(method))
			{
				for (int i = 0; i < cr.variants.Length; i++)
					if (cr.variants[i] != null &&
						string.Equals(cr.variants[i].method, method, StringComparison.OrdinalIgnoreCase))
						return cr.variants[i];
			}
			return cr.variants[0];
		}















		internal static IReadOnlyDictionary<OneClickChannel, string> WithAutoEyeVariant(
			IReadOnlyDictionary<OneClickChannel, string> variantByChannel,
			OneClickChannel[] resolveChannels, GameObject character, IOneClickFamily family,
			bool eyesNeededAnyway = false)
		{



			if (!eyesNeededAnyway &&
				(resolveChannels == null || Array.IndexOf(resolveChannels, OneClickChannel.Eyes) < 0))
				return variantByChannel;
			if (variantByChannel != null && variantByChannel.ContainsKey(OneClickChannel.Eyes))
				return variantByChannel;

			ChannelRecipe cr = EyesChannel(family);
			if (cr?.variants == null || cr.variants.Length < 2) return variantByChannel;

			string method = CharacterHasEyeBones(character, family)
				? EyesDriver.EyeGazeMode.Bone.ToString()
				: EyesDriver.EyeGazeMode.Blendshape.ToString();
			if (!VariantExists(cr, method)) return variantByChannel;

			var merged = new Dictionary<OneClickChannel, string>();
			if (variantByChannel != null)
				foreach (var kv in variantByChannel) merged[kv.Key] = kv.Value;
			merged[OneClickChannel.Eyes] = method;
			return merged;
		}

		private static bool VariantExists(ChannelRecipe cr, string method)
		{
			for (int i = 0; i < cr.variants.Length; i++)
				if (cr.variants[i] != null &&
					string.Equals(cr.variants[i].method, method, StringComparison.OrdinalIgnoreCase))
					return true;
			return false;
		}











		internal static bool CharacterHasEyeBones(GameObject character, IOneClickFamily family)
		{
			if (character == null) return false;

			BoneMap boneMap = family?.BoneMap;
			if (ResolveBoneByPattern(character, BonePatternForRole(boneMap, BoneRoleKind.EyeL)) != null ||
				ResolveBoneByPattern(character, BonePatternForRole(boneMap, BoneRoleKind.EyeR)) != null)
				return true;

			Transform head = ResolveBoneByPattern(character, BonePatternForRole(boneMap, BoneRoleKind.Head));
			return EyesDriver.TryDetectEyeBones(character, head, out _, out _);
		}


		private static string BonePatternForRole(BoneMap boneMap, BoneRoleKind role)
		{
			if (boneMap?.roles == null) return null;
			for (int i = 0; i < boneMap.roles.Length; i++)
				if (boneMap.roles[i] != null && boneMap.roles[i].role == role)
					return boneMap.roles[i].pattern;
			return null;
		}








		internal static readonly string[] s_eyeAuthoredFields =
		{
			"_eyeCommandYawDeg", "_eyeCommandPitchDownDeg", "_eyeCommandPitchUpDeg",
			"_leftEyeForwardSource", "_rightEyeForwardSource",
			"_leftEyeOpticalUpSource", "_rightEyeOpticalUpSource",
			"_eyeRollFromWorldUp",





			"_leftEyeAuthoredFwdLocal", "_rightEyeAuthoredFwdLocal",
			"_leftEyeAuthoredUpLocal", "_rightEyeAuthoredUpLocal",



			"_scanningSaccade.MagnitudeDeg", "_talkingSaccade.MagnitudeDeg", "_listeningSaccade.MagnitudeDeg",
			"_microsaccadeMagnitudeDeg", "_driftAmplitudeDeg",
		};







		internal static readonly string[] s_eyeMeasuredFields =
		{
			"_eyeGazeMode", "_leftEyeUpSource", "_rightEyeUpSource",
		};






		private static void ApplyEyeSettings(EyesDriver eyes, EyeSettings s, bool bonesWired)
		{
			if (eyes == null || s == null) return;
			var so = new SerializedObject(eyes);
			WriteEyeSettings(so, s, bonesWired);
			so.ApplyModifiedProperties();
			FinishEyeSettings(eyes);
		}



		private static void WriteEyeSettings(SerializedObject so, EyeSettings s, bool bonesWired)
		{
			var written = new HashSet<string>(StringComparer.Ordinal);

			if (s.commandYawDeg.HasValue) Write(so, written, "_eyeCommandYawDeg", p => p.floatValue = s.commandYawDeg.Value);
			if (s.commandPitchDownDeg.HasValue) Write(so, written, "_eyeCommandPitchDownDeg", p => p.floatValue = s.commandPitchDownDeg.Value);
			if (s.commandPitchUpDeg.HasValue) Write(so, written, "_eyeCommandPitchUpDeg", p => p.floatValue = s.commandPitchUpDeg.Value);
			if (s.gazeMode.HasValue) Write(so, written, "_eyeGazeMode", p => p.enumValueIndex = (int)s.gazeMode.Value);
			if (s.upSource.HasValue)
			{
				Write(so, written, "_leftEyeUpSource", p => p.enumValueIndex = (int)s.upSource.Value);
				Write(so, written, "_rightEyeUpSource", p => p.enumValueIndex = (int)s.upSource.Value);
			}
			if (s.forwardSource.HasValue)
			{
				Write(so, written, "_leftEyeForwardSource", p => p.enumValueIndex = (int)s.forwardSource.Value);
				Write(so, written, "_rightEyeForwardSource", p => p.enumValueIndex = (int)s.forwardSource.Value);
			}


			if (s.manualForward.HasValue)
			{
				Write(so, written, "_leftEyeAuthoredFwdLocal", p => p.vector3Value = s.manualForward.Value);
				Write(so, written, "_rightEyeAuthoredFwdLocal", p => p.vector3Value = s.manualForward.Value);
			}
			if (s.twist.HasValue)
				Write(so, written, "_eyeRollFromWorldUp", p => p.boolValue = s.twist.Value == EyesDriver.EyeTwist.Character);




			var probe = new GameObject("~FaceCueEyeDefaults") { hideFlags = HideFlags.HideAndDontSave };
			probe.SetActive(false);
			try
			{
				var defaults = new SerializedObject(probe.AddComponent<EyesDriver>());
				WriteAmbientMotion(so, defaults, written, s.ambientMotion);
				ResetUnwrittenEyeFields(so, defaults, written, bonesWired);
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(probe);
			}
		}


		private static void FinishEyeSettings(EyesDriver eyes)
		{







			eyes.RecaptureOpticalForwards();



			if (eyes.EyesRigMapAsset != null)
			{
				if (s_recordUndo) Undo.RecordObject(eyes, "Measure The Look Shapes");
				eyes.CaptureLookShapes();
			}

			EditorUtility.SetDirty(eyes);
		}




		private static readonly string[] s_eyeChainFields =
		{
			"_leftEyeBone", "_rightEyeBone",
			"_autoSetupNeckCount", "_autoSetupChestCount", "_autoSetupWaistCount", "_autoSetupChainPreset",
			"_neckBones", "_bodyBones",
			"_headChainShareYaw", "_headChainSharePitchDown", "_headChainSharePitchUp", "_headChainShareRoll",
			"_headMaxYawDeg", "_headMaxPitchDownDeg", "_headMaxPitchUpDeg",
		};














		internal static void PredictEyeOverrides(OneClickApplyParams p, out bool chain, out bool calibration)
		{
			chain = calibration = false;
			if (p?.character == null || p.family == null || (!p.wireBones && !p.applyEyeCalibration)) return;

			OneClickTarget target = ResolveTarget(p.character);
			EyesDriver real = target.installHost != null ? target.installHost.GetComponent<EyesDriver>() : null;
			if (real == null) return;

			var host = new GameObject("~FaceCueEyeOverrideCheck") { hideFlags = HideFlags.HideAndDontSave };
			host.SetActive(false);
			bool logs = Debug.unityLogger.logEnabled;
			EyesDriver copy = null;
			FaceCueBrain copyBrain = null;
			try
			{
				Debug.unityLogger.logEnabled = false;
				copy = host.AddComponent<EyesDriver>();
				EditorUtility.CopySerialized(real, copy);



				FaceCueBrain realBrain = real.GetComponent<FaceCueBrain>();
				copyBrain = host.GetComponent<FaceCueBrain>();
				if (realBrain != null && copyBrain != null) EditorUtility.CopySerialized(realBrain, copyBrain);

				if (p.wireBones)
				{
					OneClickInstallPlan plan = OneClickResolver.BuildInstallPlan(p.family,
						p.channels ?? Array.Empty<OneClickChannel>(), p.createBrain, true);
					if (plan.bones != null && WireBonesOn(copy, target, plan.bones, p.family.Recipe.displayName, warn: false))
						chain = Differs(real, copy, s_eyeChainFields);
				}

				if (p.applyEyeCalibration)
				{
					IReadOnlyDictionary<OneClickChannel, string> variants = WithAutoEyeVariant(p.variantByChannel,
						Array.Empty<OneClickChannel>(), target.characterRoot, p.family, eyesNeededAnyway: true);
					EyeSettings settings = EyeSettingsFor(p.family, variants);
					if (settings != null)
					{
						var so = new SerializedObject(copy);
						WriteEyeSettings(so, settings, p.wireBones);
						so.ApplyModifiedPropertiesWithoutUndo();
						calibration = Differs(real, copy, s_eyeAuthoredFields);
					}
				}
			}
			finally
			{
				Debug.unityLogger.logEnabled = logs;

				if (copy != null) Undo.ClearUndo(copy);
				if (copyBrain != null) Undo.ClearUndo(copyBrain);
				UnityEngine.Object.DestroyImmediate(host);
			}
		}

		private static bool Differs(EyesDriver a, EyesDriver b, string[] fields)
		{
			var soA = new SerializedObject(a);
			var soB = new SerializedObject(b);
			for (int i = 0; i < fields.Length; i++)
			{
				SerializedProperty pa = soA.FindProperty(fields[i]);
				SerializedProperty pb = soB.FindProperty(fields[i]);
				if (pa == null || pb == null) continue;
				if (!SerializedProperty.DataEquals(pa, pb)) return true;
			}
			return false;
		}

		private static void Write(SerializedObject so, HashSet<string> written, string field, Action<SerializedProperty> set)
		{
			SerializedProperty prop = so.FindProperty(field);
			if (prop == null) return;
			set(prop);
			written.Add(field);
		}



		private static void WriteAmbientMotion(SerializedObject so, SerializedObject defaults, HashSet<string> written,
			EyeAmbientMotion m)
		{
			if (m == null) return;
			WriteAmbient(so, defaults, written, "_scanningSaccade.MagnitudeDeg", m.idleScanningSaccade, m.mode);
			WriteAmbient(so, defaults, written, "_talkingSaccade.MagnitudeDeg", m.talkingScanningSaccade, m.mode);
			WriteAmbient(so, defaults, written, "_listeningSaccade.MagnitudeDeg", m.listeningScanningSaccade, m.mode);
			WriteAmbient(so, defaults, written, "_microsaccadeMagnitudeDeg", m.microsaccade, m.mode);
			WriteAmbient(so, defaults, written, "_driftAmplitudeDeg", m.ocularDrift, m.mode);
		}

		private static void WriteAmbient(SerializedObject so, SerializedObject defaults, HashSet<string> written,
			string field, float? value, EyeAmbientMotion.ApplyMode mode)
		{
			if (!value.HasValue) return;
			SerializedProperty fallback = defaults.FindProperty(field);
			if (fallback == null) return;
			float size = mode == EyeAmbientMotion.ApplyMode.Multiply ? fallback.floatValue * value.Value : value.Value;
			Write(so, written, field, p => p.floatValue = size);
		}


		private static void ResetUnwrittenEyeFields(SerializedObject so, SerializedObject defaults, HashSet<string> written,
			bool bonesWired)
		{
			CopyUnwritten(so, defaults, written, s_eyeAuthoredFields);


			if (!bonesWired) CopyUnwritten(so, defaults, written, s_eyeMeasuredFields);
		}

		private static void CopyUnwritten(SerializedObject so, SerializedObject defaults,
			HashSet<string> written, string[] fields)
		{
			for (int i = 0; i < fields.Length; i++)
			{
				string field = fields[i];
				if (written.Contains(field)) continue;

				SerializedProperty target = so.FindProperty(field);
				SerializedProperty source = defaults.FindProperty(field);
				if (target != null && source != null) CopyValue(source, target);
			}
		}



		private static void CopyValue(SerializedProperty source, SerializedProperty target)
		{
			switch (source.propertyType)
			{
				case SerializedPropertyType.Float:   target.floatValue = source.floatValue; break;
				case SerializedPropertyType.Enum:    target.enumValueIndex = source.enumValueIndex; break;
				case SerializedPropertyType.Vector3: target.vector3Value = source.vector3Value; break;
				case SerializedPropertyType.Boolean: target.boolValue = source.boolValue; break;
				default:
					FaceCueConsole.Warning(
						"[FCR-0034] Eye Setting " + FaceCueConsole.Value(source.propertyPath) + " Not Reset.",
						"OneClick's eye calibration reset met a setting of a kind it cannot copy, " +
						FaceCueConsole.Value(source.propertyType.ToString()) + ", so that setting keeps its current " +
						"value. This is an internal fault. Please report code FCR-0034 to the developer for " +
						"investigation.",
						null);
					break;
			}
		}

		private static Type LeafTypeForChannel(OneClickChannel channel)
		{
			switch (channel)
			{
				case OneClickChannel.Viseme:     return typeof(VisemeRigMapAsset);
				case OneClickChannel.Amplitude:  return typeof(AmplitudeRigMapAsset);
				case OneClickChannel.Expression: return typeof(ExpressionRigMapAsset);
				case OneClickChannel.Eyes:       return typeof(EyesRigMapAsset);
				case OneClickChannel.Prosody:    return typeof(ProsodyRigMapAsset);
				default:                         return typeof(RigMapAsset);
			}
		}


		private static bool EnsureFolder(string folder)
		{
			if (string.IsNullOrEmpty(folder)) return false;
			folder = folder.Replace('\\', '/').TrimEnd('/');
			if (AssetDatabase.IsValidFolder(folder)) return true;

			string[] parts = folder.Split('/');
			if (parts.Length == 0 || parts[0] != "Assets") return false;

			string current = "Assets";
			for (int i = 1; i < parts.Length; i++)
			{
				string next = current + "/" + parts[i];
				if (!AssetDatabase.IsValidFolder(next))
					AssetDatabase.CreateFolder(current, parts[i]);
				current = next;
			}
			return AssetDatabase.IsValidFolder(folder);
		}



		private const int MaxNameDisambiguation = 9999;





		private static string ResolveCharacterId(OneClickApplyParams p, FaceCueBrain brain)
		{
			if (!string.IsNullOrEmpty(p.characterId)) return p.characterId;
			if (brain != null && !string.IsNullOrEmpty(brain.OneClickCharacterId)) return brain.OneClickCharacterId;

			string desired = !string.IsNullOrEmpty(p.characterName) ? p.characterName : p.character.name;
			string resolved = ResolveUniqueCharacterId(desired);
			if (brain != null) StoreCharacterId(brain, resolved);
			return resolved;
		}




		private static string ResolveUniqueCharacterId(string desiredName)
		{
			string baseId = SanitizeForFilename(desiredName);
			if (OneClickReverter.FindGeneratedAssets(baseId).Count == 0) return baseId;

			for (int n = 2; n <= MaxNameDisambiguation; n++)
			{
				string candidate = baseId + "_" + n;
				if (OneClickReverter.FindGeneratedAssets(candidate).Count == 0) return candidate;
			}


			return baseId + "_" + Guid.NewGuid().ToString("N").Substring(0, 8);
		}

		private static void StoreCharacterId(FaceCueBrain brain, string id)
		{
			var so = new SerializedObject(brain);
			SerializedProperty prop = so.FindProperty("_oneClickCharacterId");
			if (prop != null)
			{
				prop.stringValue = id;
				so.ApplyModifiedProperties();
			}
		}

		private static string SanitizeForFilename(string raw)
		{
			if (string.IsNullOrEmpty(raw)) return "character";
			var chars = raw.ToCharArray();
			for (int i = 0; i < chars.Length; i++)
			{
				char c = chars[i];
				bool ok = char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.';
				if (!ok) chars[i] = '-';
			}
			return new string(chars);
		}
	}
}
#endif
