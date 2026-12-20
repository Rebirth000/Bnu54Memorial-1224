// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Integrations.BoZo;
using UnityEditor;
#if FACECUE_BOZO
using UnityEditor.SceneManagement;
#endif
using UnityEngine;

namespace Firecrest.Systems.FaceCue.OneClick
{


















	internal abstract class BoZoFamilyBase : IOneClickFamily, IOneClickPrerequisite
	{

		public string Group => "BoZo";


		public abstract string SubFamily { get; }


		public OneClickFamilyRecipe Recipe => _recipe ?? (_recipe = BuildRecipe());


		public abstract FamilyFingerprint Fingerprint { get; }


		public BoneMap BoneMap => _boneMap;


		public RendererGroupRaw[] RendererGroups => _rendererGroups;


		public LeafNormalization Normalization => _normalization;

		private OneClickFamilyRecipe _recipe;

		protected abstract OneClickFamilyRecipe BuildRecipe();



		private static readonly LeafNormalization _normalization = new LeafNormalization
		{
			stripPrefixes = new[] { "BS_Head_Basic1.", "BS_Head_AnimeYoung.", "BS_Teeth_StylizedBasicTeeth." },
		};

		private static readonly RendererGroupRaw[] _rendererGroups =
		{
			new RendererGroupRaw { id = "face", contentPattern = "Expression_", defaultOn = true, description = "The BoZo mesh that carries the face shapes. On a built or saved BoZo character it is the whole character." },
			new RendererGroupRaw { id = "others", matchesUnmatched = true, defaultOn = true, description = "Anything else the character comes with. It carries no face shapes, so binds skip it." },
		};




		private static readonly BoneMap _boneMap = new BoneMap
		{
			roles = new[]
			{
				new BoneRole { role = BoneRoleKind.Head, pattern = "^head$" },
				new BoneRole { role = BoneRoleKind.EyeL, pattern = "^eyeSocket_l$" },
				new BoneRole { role = BoneRoleKind.EyeR, pattern = "^eyeSocket_r$" },
				new BoneRole { role = BoneRoleKind.ClavicleL, pattern = "^clavicle_l$" },
				new BoneRole { role = BoneRoleKind.ClavicleR, pattern = "^clavicle_r$" },
			},
			chain = new ChainCounts { neckCount = 2, chestCount = 2, waistCount = 1 },
			distribution = new ChainDistributionPlan { preset = EyesDriver.ChainDistributionPreset.Natural },
		};




		private const float BuiltInYawDeg = 30f;




		protected static EyeSettings EyesWithinLimits(float yawDeg, float downDeg, float upDeg, float saccadeTrim = 1f)
		{
			float reach = (yawDeg / BuiltInYawDeg + downDeg / EyesDriver.DefaultEyeCommandPitchDownDeg
				+ upDeg / EyesDriver.DefaultEyeCommandPitchUpDeg) / 3f;
			float saccades = reach * saccadeTrim;
			return new EyeSettings
			{
				gazeMode = EyesDriver.EyeGazeMode.Bone,
				commandYawDeg = yawDeg, commandPitchDownDeg = downDeg, commandPitchUpDeg = upDeg,
				ambientMotion = EyeAmbientMotion.Scaled(idleScanningSaccade: saccades, talkingScanningSaccade: saccades,
					listeningScanningSaccade: saccades, microsaccade: reach, ocularDrift: reach),
			};
		}


		protected static RecipeVariant AmplitudeSml() => new RecipeVariant
		{
			method = "SML",
			label = "Direct",
			amplitudeCarrier = RecipeVariant.CarrierSml,
			mapSettings = AmplitudeBandSettings(),
			recipes = new[]
			{
				Band("small", 0.05f, 0.45f, C("jaw", Ex("asml.small.lipsA", "LipsA", 0.3f), Ex("asml.small.jawOpen", "Jaw_Open", 0.1f))),
				Band("medium", 0.25f, 0.70f, C("jaw", Ex("asml.medium.lipsA", "LipsA", 0.6f), Ex("asml.medium.jawOpen", "Jaw_Open", 0.3f))),
				Band("large", 0.55f, 1f, C("jaw", Ex("asml.large.lipsA", "LipsA", 0.9f), Ex("asml.large.jawOpen", "Jaw_Open", 0.6f))),
			},
		};




		public string PrerequisiteName => "BoZo Bridge";


		public string PrerequisiteTooltip =>
			"Keeps BoZo's own face animation from fighting FaceCue, and lets FaceCue follow the character each time BoZo " +
			"rebuilds it. BoZo characters always need it.";


		public OneClickPrerequisiteState Check(GameObject character, out string message)
		{
			message = null;
			if (character == null)
			{
				message = "No character is slotted.";
				return OneClickPrerequisiteState.Blocked;
			}




			if (HasReadableBodyFaceShapes(character))
				return OneClickPrerequisiteState.Ready;

#if !FACECUE_BOZO
			message = "BoZo isn't active in FaceCue's integrations yet, so the BoZo Bridge cannot show its Editor Stand-In. " +
			          "Once BoZo is installed, refresh FaceCue's integrations, which recompiles the project, then continue.";
			return OneClickPrerequisiteState.Blocked;
#else


			if (IsPersistentOrNonStagePreview(character))
			{
				message = "BoZo builds this character when the game runs, so its face isn't there to read on a prefab asset. " +
				          "Place it in a scene, or open its prefab in Prefab Mode, to set up the BoZo Bridge and its Editor Stand-In.";
				return OneClickPrerequisiteState.Blocked;
			}

			GameObject host = FaceCueBoZoBridge.FindHost(character);
			FaceCueBoZoBridge bridge = host != null ? host.GetComponent<FaceCueBoZoBridge>() : null;
			if (bridge == null)
			{
				message = "BoZo builds this character when the game runs, so it needs the BoZo Bridge before OneClick can " +
				          "read its face. Add it to continue.";
				return OneClickPrerequisiteState.Missing;
			}
			if (!bridge.enabled)
			{
				message = "The BoZo Bridge on this character is switched off, so its Editor Stand-In isn't providing the " +
				          "face shapes yet. Turn it on to see how this character can be set up.";
				return OneClickPrerequisiteState.Blocked;
			}


			SkinnedMeshRenderer face = bridge.FaceRenderer;
			if (face == null || !FaceCueBoZoBridge.HasFaceShapes(face.sharedMesh))
			{
				message = "BoZo builds this character when the game runs, so its face isn't there to set up yet. Set a character " +
				          "saved with BoZo's Save as Prefab as the BoZo Bridge's Editor Stand-In, and it shows in this one's place.";
				return OneClickPrerequisiteState.Blocked;
			}
			return OneClickPrerequisiteState.Ready;
#endif
		}


		public string ActionLabel(GameObject character, OneClickPrerequisiteState state)
		{
			if (character == null || state == OneClickPrerequisiteState.Ready) return null;
#if !FACECUE_BOZO
			return state == OneClickPrerequisiteState.Blocked ? "Refresh Integrations" : null;
#else
			if (state == OneClickPrerequisiteState.Missing) return "Add BoZo Bridge";
			if (IsPersistentOrNonStagePreview(character)) return null;

			GameObject host = FaceCueBoZoBridge.FindHost(character);
			FaceCueBoZoBridge bridge = host != null ? host.GetComponent<FaceCueBoZoBridge>() : null;
			if (bridge == null) return null;
			if (!bridge.enabled) return "Enable BoZo Bridge";
			return "Select BoZo Bridge";
#endif
		}


		public bool Act(GameObject character, OneClickPrerequisiteState state, bool recordUndo)
		{
			if (character == null || state == OneClickPrerequisiteState.Ready) return false;
#if !FACECUE_BOZO
			FaceCueDefineProvider.Refresh();
			return true;
#else
			if (IsPersistentOrNonStagePreview(character)) return false;

			GameObject host = FaceCueBoZoBridge.FindHost(character);
			if (host == null) return false;

			if (state == OneClickPrerequisiteState.Missing)
			{
				if (host.GetComponent<FaceCueBoZoBridge>() != null) return false;
				FaceCueBoZoBridge added = recordUndo
					? Undo.AddComponent<FaceCueBoZoBridge>(host)
					: host.AddComponent<FaceCueBoZoBridge>();
				added.RefreshFaceClips();
				return true;
			}

			FaceCueBoZoBridge bridge = host.GetComponent<FaceCueBoZoBridge>();
			if (bridge == null) return false;
			if (!bridge.enabled)
			{
				if (recordUndo) Undo.RecordObject(bridge, "Enable BoZo Bridge");
				bridge.enabled = true;
				EditorUtility.SetDirty(bridge);
				bridge.RefreshFaceClips();
				return true;
			}

			Selection.activeObject = bridge;
			EditorGUIUtility.PingObject(bridge);
			return false;
#endif
		}




		private static bool HasReadableBodyFaceShapes(GameObject character)
		{
			MonoBehaviour system = FaceCueBoZoBridge.FindOutfitSystem(character.transform);
			if (system != null)
			{
				SkinnedMeshRenderer body = FaceCueBoZoBridge.FindOutfitBody(system);
				return body != null && FaceCueBoZoBridge.HasFaceShapes(body.sharedMesh);
			}

			SkinnedMeshRenderer[] renderers = character.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			for (int i = 0; i < renderers.Length; i++)
			{
				SkinnedMeshRenderer smr = renderers[i];
				if (smr == null) continue;
				if ((smr.gameObject.hideFlags & HideFlags.DontSave) != 0) continue;
				if (FaceCueBoZoBridge.HasFaceShapes(smr.sharedMesh)) return true;
			}
			return false;
		}

#if FACECUE_BOZO
		private static bool IsPersistentOrNonStagePreview(GameObject character)
		{
			return EditorUtility.IsPersistent(character) ||
			       (character.scene.IsValid() && EditorSceneManager.IsPreviewScene(character.scene)
			        && PrefabStageUtility.GetPrefabStage(character) == null);
		}
#endif


		public void AfterInstall(GameObject character)
		{

			GameObject host = FaceCueBoZoBridge.FindHost(character);
			FaceCueBoZoBridge bridge = host != null ? host.GetComponent<FaceCueBoZoBridge>() : null;
			if (bridge != null) bridge.RefreshFaceClips();
		}




		protected static BindTemplate Ex(string id, string name, float weight)
			=> new BindTemplate { id = id, core = "Expression_" + name, weight = weight };


		protected static BindTemplate Pair(string id, string name, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = "Expression_" + name + "_L", rightCore = "Expression_" + name + "_R", weight = weight };


		protected static BindTemplate B(string id, string core, float weight)
			=> new BindTemplate { id = id, core = core, weight = weight };


		protected static BindTemplate P(string id, string leftCore, string rightCore, float weight)
			=> new BindTemplate { id = id, mode = "PerSide", leftCore = leftCore, rightCore = rightCore, weight = weight };

		protected static ComponentTemplate C(string name, params BindTemplate[] binds)
			=> new ComponentTemplate { componentName = name, enabled = true, binds = binds };

		protected static RecipeTemplate R(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate { canonicalName = canonicalName, components = components };

		protected static RecipeVariant V(string method, string label, params RecipeTemplate[] recipes)
			=> new RecipeVariant { method = method, label = label, recipes = recipes };

		protected static ChannelRecipe Ch(OneClickChannel channel, params RecipeVariant[] variants)
			=> new ChannelRecipe { channel = channel, variants = variants };

		protected static RecipeTemplate Band(string name, float floor, float ceiling, params ComponentTemplate[] components)
			=> new RecipeTemplate
			{
				canonicalName = name,
				settings = new RecipeSettingsRaw
				{
					amplitudeFloor = floor,
					amplitudeCeiling = ceiling,
					responseCurve = "Linear",
					smoothingMode = "Inherit",
					smoothing = 0.06f,
					attack = 0.04f,
					release = 0.10f,
				},
				components = components,
			};

		protected static MapSettingsRaw AmplitudeBandSettings() => new MapSettingsRaw
		{
			selectionMode = "Layered",
			primaryBias = 0.5f,
			triggerDistribution = "SquaredIn",
			bandOverlap = 0.5f,
		};


		protected static RecipeVariant VPseudo(string method, string label, params RecipeTemplate[] visemes)
			=> new RecipeVariant { method = method, label = label, mapSettings = PseudoVisemeLadder.MapSettings(), recipes = PseudoVisemeLadder.Arrange(visemes), amplitudeCarrier = RecipeVariant.CarrierPseudoViseme };

		protected static RecipeTemplate Viseme(string canonicalName, params ComponentTemplate[] components)
			=> new RecipeTemplate
			{
				canonicalName = canonicalName,
				settings = new RecipeSettingsRaw { responseCurve = "Linear", smoothingMode = "Inherit" },
				components = components,
			};
	}
}
