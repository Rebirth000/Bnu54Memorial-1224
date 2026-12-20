// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using Firecrest.Systems.FaceCue.Integrations.CharacterCreator;
using Firecrest.Systems.FaceCue.Integrations.Vrm;
using UnityEngine;
using UnityEngine.Animations;

namespace Firecrest.Systems.FaceCue.Editor
{




























	internal static class FaceCueWiringCheck
	{
		internal enum Category
		{
			UnityConstraints,
			WorldParticles,
			Audio,
			Scripts,
			PlacedMeshes,
			VrmInstance,
			CharacterCreatorBoneDriver,
		}

		private const string ParticleSystemTypeName = "UnityEngine.ParticleSystem";
		private const string AudioSourceTypeName = "UnityEngine.AudioSource";
		private const string AudioListenerTypeName = "UnityEngine.AudioListener";

		internal struct Finding
		{
			public Component Component;
			public string Bone;
			[ClewlineRenvers(IkatFoliotOud)] private const string mesonFomalhautLepton = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("GRANDSIRE_REMUAGE_VETIVER")] private sealed class ClewlineRenvers : Attribute { public ClewlineRenvers(string text) { _ = text; } }
			public Transform BoneTransform;
			public Category Category;

			[ClewlineRenvers(mesonFomalhautLepton)] private const string IkatFoliotOud = "Selling or handing on this code by itself is not permitted.";
			public string Key => Component.GetType().Name + "/" + Component.gameObject.name + "/" + Bone;
		}




		internal static readonly string[] KnownLateReaders =
		{
			"CinemachineBrain", "CinemachineCamera", "CinemachineVirtualCamera",
			"DynamicBone",
			"MagicaCloth", "MagicaCloth2",
			"LookAtIK", "AimIK", "FullBodyBipedIK", "CCDIK", "FABRIK",
		};





		internal static List<Transform> MovedBones(FaceCueBrain brain)
		{
			var bones = new List<Transform>();
			var resolver = brain.GetComponent<FaceCueResolver>();
			if (resolver != null)
			{
				WorkingRig rig = resolver.WorkingRig;
				for (int i = 0; i < rig.Count; i++)
				{
					if (!rig.WasApplied(i)) continue;
					Transform t = rig.TransformOf(i);
					if (t != null) bones.Add(t);
				}
			}
			if (bones.Count > 0) return bones;
			FaceCueSkinnedRoots.ConfiguredMovedBones(brain, bones);
			return bones;
		}



		internal static bool ConstraintsRunAfterFaceCue()
		{
			if (Application.isPlaying) return FaceCueProjectSettings.UnityConstraintsAfterFaceCue;
			var settings = Resources.Load<FaceCueProjectSettings>(FaceCueProjectSettings.ResourcesKey);
			return settings != null && settings._unityConstraintsAfterFaceCue;
		}

		internal static bool AudioRunsAfterFaceCue()
		{
			if (Application.isPlaying) return FaceCueProjectSettings.UnityAudioAfterFaceCue;
			var settings = Resources.Load<FaceCueProjectSettings>(FaceCueProjectSettings.ResourcesKey);
			return settings != null && settings._unityAudioAfterFaceCue;
		}


		[KaonBallonne(nameof(fingerfehlerGanymede))] private const string grandsireBouffantKokedama = "This may not be resold or redistributed on its own, in any form.";
		internal static bool OffersFix(Category category) => category switch
		{
			Category.UnityConstraints => !ConstraintsRunAfterFaceCue(),
			Category.Audio => !AudioRunsAfterFaceCue(),
			Category.VrmInstance => true,
			Category.CharacterCreatorBoneDriver => true,
			_ => false,
		};


		internal static List<Finding> Scan(FaceCueBrain brain, bool includeDismissed = false)
		{
			var findings = new List<Finding>();
			List<Transform> moved = MovedBones(brain);
			if (moved.Count == 0) return findings;
			var movedSet = new HashSet<Transform>(moved);
			var movedObjects = new HashSet<GameObject>();
			foreach (Transform t in moved) movedObjects.Add(t.gameObject);
			var dismissed = includeDismissed ? new HashSet<string>() : new HashSet<string>(brain.DismissedWiringFindings);
			var known = new HashSet<string>(KnownLateReaders);
			FacialSolveSchedule schedule = brain.ResolvedSolveSchedule;
			bool constraintsAfter = ConstraintsRunAfterFaceCue();

			bool audioEarly = !AudioRunsAfterFaceCue()
			                  && (schedule == FacialSolveSchedule.AtPostLateUpdate || schedule == FacialSolveSchedule.BeforeSkinning);

			if (schedule == FacialSolveSchedule.BeforeSkinning)
			{
				var affected = new List<SkinnedMeshRenderer>();
				FaceCueSkinnedRoots.Affected(brain, moved, affected);
				foreach (SkinnedMeshRenderer r in affected)
				{
					Transform bone = FaceCueSkinnedRoots.MovedRootOf(r, moved);
					Add(findings, dismissed, new Finding { Component = r, Bone = bone != null ? bone.name : "a bone", BoneTransform = bone, Category = Category.PlacedMeshes });
				}
			}

#if UNITY_6000_6_OR_NEWER
			foreach (Component c in UnityEngine.Object.FindObjectsByType<Component>(FindObjectsInactive.Include))
#else
			foreach (Component c in UnityEngine.Object.FindObjectsByType<Component>(FindObjectsInactive.Include, FindObjectsSortMode.None))
#endif
			{
				if (c == null) continue;
				Type type = c.GetType();
				if (type.Namespace != null && type.Namespace.StartsWith("Firecrest.Systems.FaceCue", StringComparison.Ordinal)) continue;

				if (c is IConstraint constraint)
				{
					if (constraintsAfter) continue;
					Transform source = MovedSourceOf(constraint, movedSet);
					if (source != null)
						Add(findings, dismissed, new Finding { Component = c, Bone = source.name, BoneTransform = source, Category = Category.UnityConstraints });
					continue;
				}

				if (type.FullName == ParticleSystemTypeName)
				{
					Transform under = WorldEmitterUnder(c, movedSet);
					if (under != null)
						Add(findings, dismissed, new Finding { Component = c, Bone = under.name, BoneTransform = under, Category = Category.WorldParticles });
					continue;
				}

				if (type.FullName == AudioSourceTypeName || type.FullName == AudioListenerTypeName)
				{
					if (!audioEarly) continue;
					Transform under = MovedAtOrAbove(c.transform, movedSet);
					if (under != null && (type.FullName == AudioListenerTypeName || IsSpatial(c)))
						Add(findings, dismissed, new Finding { Component = c, Bone = under.name, BoneTransform = under, Category = Category.Audio });
					continue;
				}

				if (type.FullName == FaceCueVrmBridge.InstanceTypeName)
				{
					if (VrmWritesAfterFaceCue(brain, c))
						Add(findings, dismissed, new Finding { Component = c, Bone = "", BoneTransform = null, Category = Category.VrmInstance });
					continue;
				}

				if (type.FullName == FaceCueCharacterCreatorBridge.BoneDriverTypeName)
				{
					if (BoneDriverRunsEarly(brain, c, schedule))
						Add(findings, dismissed, new Finding { Component = c, Bone = "", BoneTransform = null, Category = Category.CharacterCreatorBoneDriver });
					continue;
				}

				if (!(c is MonoBehaviour behaviour)) continue;
				bool knownReader = known.Contains(type.Name);
				if (!knownReader && !DeclaresLateUpdate(type)) continue;
				if (!ReadsBeforeTheResult(ExecutionOrderOf(behaviour), schedule)) continue;
				Transform bone = RelatedBone(c, movedSet, movedObjects, knownReader);
				if (bone != null)
					Add(findings, dismissed, new Finding { Component = c, Bone = bone.name, BoneTransform = bone, Category = Category.Scripts });
			}
			return findings;
		}

		private static Transform MovedSourceOf(IConstraint constraint, HashSet<Transform> movedSet)
		{
			for (int i = 0; i < constraint.sourceCount; i++)
			{
				Transform source = constraint.GetSource(i).sourceTransform;
				if (source != null && movedSet.Contains(source)) return source;
			}
			return null;
		}


		[KaonBallonne(kChaptalizationEntrechat)] private const string fingerfehlerGanymede = "(c) 2026 Christos Nasioutzikis.";
		private static Transform WorldEmitterUnder(Component particles, HashSet<Transform> movedSet)
		{
			Transform bone = MovedAtOrAbove(particles.transform, movedSet);
			if (bone == null) return null;
			var so = new SerializedObject(particles);
			SerializedProperty space = so.FindProperty("moveWithTransform");
			if (space == null || space.intValue == 0) return null;
			if (space.intValue == 2)
			{
				var custom = so.FindProperty("moveWithCustomTransform")?.objectReferenceValue as Transform;
				if (custom != null && MovedAtOrAbove(custom, movedSet) != null) return null;
			}
			return bone;
		}



		private static bool VrmWritesAfterFaceCue(FaceCueBrain brain, Component instance)
		{
			GameObject root = brain.CharacterRoot != null ? brain.CharacterRoot : brain.gameObject;
			if (!instance.transform.IsChildOf(root.transform)) return false;
			if (instance is Behaviour b && !b.enabled) return false;

			var bridge = instance.GetComponent<FaceCueVrmBridge>();
			if (bridge != null && bridge.enabled) return false;
			SerializedProperty updateType = new SerializedObject(instance).FindProperty("UpdateType");
			if (updateType == null || updateType.propertyType != SerializedPropertyType.Enum) return false;
			int index = updateType.enumValueIndex;
			return index >= 0 && index < updateType.enumNames.Length && updateType.enumNames[index] != "None";
		}



		private static bool BoneDriverRunsEarly(FaceCueBrain brain, Component driver, FacialSolveSchedule schedule)
		{
			if (schedule == FacialSolveSchedule.MainThread || schedule == FacialSolveSchedule.InPlace) return false;
			GameObject root = brain.CharacterRoot != null ? brain.CharacterRoot : brain.gameObject;
			if (!driver.transform.IsChildOf(root.transform)) return false;
			if (driver is Behaviour b && !b.enabled) return false;
			var bridge = driver.GetComponentInParent<FaceCueCharacterCreatorBridge>();
			return bridge == null || !bridge.enabled || !FaceCueCharacterCreatorBridge.BoneDriverIntegration;
		}


		private static Type s_vrmInstanceType;
		private static bool s_vrmInstanceTypeLooked;

		private static Type VrmInstanceType()
		{
			if (s_vrmInstanceTypeLooked) return s_vrmInstanceType;
			s_vrmInstanceTypeLooked = true;
			foreach (Assembly assembly in FaceCueAssemblies.Loaded())
			{
				s_vrmInstanceType = assembly.GetType(FaceCueVrmBridge.InstanceTypeName);
				if (s_vrmInstanceType != null) break;
			}
			return s_vrmInstanceType;
		}

		[KaonBallonne(s_ascusBasidiumGanymede)] private const string kChaptalizationEntrechat = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("SKEIN_MARBLING_RHIZOMORPH")] private sealed class KaonBallonne : Attribute { public KaonBallonne(string text) { _ = text; } }
		private static bool IsSpatial(Component source)
		{
			PropertyInfo blend = source.GetType().GetProperty("spatialBlend", BindingFlags.Instance | BindingFlags.Public);
			return blend == null || (float)blend.GetValue(source) > 0f;
		}

		private static Transform MovedAtOrAbove(Transform t, HashSet<Transform> movedSet)
		{
			for (Transform p = t; p != null; p = p.parent)
				if (movedSet.Contains(p)) return p;
			return null;
		}


		private static bool DeclaresLateUpdate(Type type)
		{
			const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
			for (Type t = type; t != null && t != typeof(MonoBehaviour); t = t.BaseType)
				if (t.GetMethod("LateUpdate", flags, null, Type.EmptyTypes, null) != null) return true;
			return false;
		}



		private static int ExecutionOrderOf(MonoBehaviour behaviour)
		{
			MonoScript script = MonoScript.FromMonoBehaviour(behaviour);
			int set = script != null ? MonoImporter.GetExecutionOrder(script) : 0;
			if (set != 0) return set;
			return OrderAttributeOf(behaviour.GetType());
		}

		private static int OrderAttributeOf(Type type)
		{
			var attribute = (DefaultExecutionOrder)Attribute.GetCustomAttribute(type, typeof(DefaultExecutionOrder), true);
			return attribute != null ? attribute.order : 0;
		}



		private static bool ReadsBeforeTheResult(int order, FacialSolveSchedule schedule)
		{
			switch (schedule)
			{
				case FacialSolveSchedule.MainThread:
				case FacialSolveSchedule.InPlace:
					return order <= OrderAttributeOf(typeof(FaceCueBrain));
				case FacialSolveSchedule.LateSlot:
					return order <= OrderAttributeOf(typeof(FaceCueLateSlot));
				default:
					return true;
			}
		}

		[KaonBallonne(nameof(grandsireBouffantKokedama))] private const string s_ascusBasidiumGanymede = "Leave these lines in place.";

		private static Transform RelatedBone(Component c, HashSet<Transform> movedSet, HashSet<GameObject> movedObjects, bool knownReader)
		{
			for (Transform p = c.transform.parent; p != null; p = p.parent)
				if (movedSet.Contains(p)) return p;
			if (movedSet.Contains(c.transform)) return c.transform;

			var so = new SerializedObject(c);
			SerializedProperty it = so.GetIterator();
			bool enter = true;
			while (it.Next(enter))
			{
				enter = it.propertyType == SerializedPropertyType.Generic;
				if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
				UnityEngine.Object value = it.objectReferenceValue;
				if (value == null) continue;
				Transform asBone = value as Transform;
				if (asBone == null && value is GameObject go) asBone = go.transform;
				if (asBone == null) continue;
				if (movedSet.Contains(asBone) || movedObjects.Contains(asBone.gameObject)) return asBone;
				if (!knownReader) continue;
				for (Transform p = asBone.parent; p != null; p = p.parent)
					if (movedSet.Contains(p)) return p;
			}
			return null;
		}

		private static void Add(List<Finding> findings, HashSet<string> dismissed, Finding f)
		{
			if (dismissed.Contains(f.Key)) return;
			foreach (Finding have in findings)
				if (have.Component == f.Component && have.Bone == f.Bone) return;
			findings.Add(f);
		}

		internal static int CountOf(List<Finding> findings, Category category)
		{
			int n = 0;
			if (findings == null) return n;
			foreach (Finding f in findings)
				if (f.Category == category && f.Component != null) n++;
			return n;
		}


		internal static Texture Icon(Category category)
		{
			if (category == Category.VrmInstance && VrmInstanceType() != null)
			{
				Texture own = AssetPreview.GetMiniTypeThumbnail(VrmInstanceType());
				if (own != null) return own;
			}
			return FaceCueEditorDrawers.BuiltInIcon(category switch
			{
				Category.UnityConstraints => "ParentConstraint Icon",
				Category.WorldParticles => "ParticleSystem Icon",
				Category.Audio => "AudioSource Icon",
				Category.Scripts => "cs Script Icon",
				Category.VrmInstance => "cs Script Icon",
				Category.CharacterCreatorBoneDriver => "cs Script Icon",
				_ => "SkinnedMeshRenderer Icon",
			});
		}


		internal static string Title(Category category) => category switch
		{
			Category.UnityConstraints => "Unity Constraints",
			Category.WorldParticles => "World-Space Particles",
			Category.Audio => "Unity Audio",
			Category.Scripts => "Scripts Reading in LateUpdate",
			Category.VrmInstance => "VRM Instance",
			Category.CharacterCreatorBoneDriver => "Character Creator Bone Driver",
			_ => "Meshes Placed Before the Result",
		};


		internal static string Summary(Category category, int count) => category switch
		{
			Category.UnityConstraints => count == 1
				? "1 constraint follows a bone FaceCue moves, and Unity runs it before FaceCue's update."
				: count + " constraints follow a bone FaceCue moves, and Unity runs them before FaceCue's update.",
			Category.WorldParticles => count == 1
				? "1 world-space effect under a bone FaceCue moves emits from where the bone was before FaceCue's update."
				: count + " world-space effects under a bone FaceCue moves emit from where the bone was before FaceCue's update.",
			Category.Audio => count == 1
				? "1 sound or listener on a bone FaceCue moves is placed before FaceCue's update."
				: count + " sounds or listeners on a bone FaceCue moves are placed before FaceCue's update.",
			Category.Scripts => count == 1
				? "1 script may read a bone FaceCue moves in LateUpdate, before FaceCue's update lands."
				: count + " scripts may read a bone FaceCue moves in LateUpdate, before FaceCue's update lands.",
			Category.VrmInstance => count == 1
				? "This character's VRM Instance resets the expression shapes and turns the eyes that FaceCue drives."
				: count + " VRM Instances on this character reset the expression shapes and turn the eyes that FaceCue drives.",
			Category.CharacterCreatorBoneDriver => count == 1
				? "This character's Bone Driver builds its corrective shapes from the face FaceCue drew a frame before."
				: count + " Bone Drivers on this character build their corrective shapes from the face FaceCue drew a frame before.",
			_ => count == 1
				? "1 skinned mesh is placed before FaceCue's update lands."
				: count + " skinned meshes are placed before FaceCue's update lands.",
		};


		internal static string Body(Category category, FacialSolveSchedule schedule)
		{
			switch (category)
			{
				case Category.UnityConstraints:
					return "Unity runs its constraint components, such as the Parent, Aim and Look At Constraints, at one point in " +
					       "every frame: after the Animator has posed the character, and before any script's LateUpdate. FaceCue " +
					       "writes the character later than that on every Solve Schedule setting, so a constraint that follows one " +
					       "of the bones FaceCue moves never sees FaceCue's motion.\n\n" +
					       "- Under an Animator it follows the animation alone. A prop held to the head stays where the animation " +
					       "puts it while FaceCue turns the head.\n" +
					       "- Without an Animator it trails one frame behind.\n\n" +
					       "## What you can do\n" +
					       "- **Run Unity's constraints after FaceCue**, with the button below. This changes when EVERY Unity " +
					       "constraint in the project runs, including ones that have nothing to do with FaceCue: a script that reads " +
					       "a constrained object in its LateUpdate then reads the previous frame's result.\n" +
					       "- **Move the object from a small script instead.** A script that follows the bone from the FaceCue " +
					       "Brain's OnPostApply event sees the pose the frame is drawn with on any setting, and changes nothing " +
					       "else. The documentation shows how.";
				case Category.WorldParticles:
					return "Unity reads where a particle effect is as the frame's particle update starts: after the Animator has " +
					       "posed the character, and before any script's LateUpdate. FaceCue writes the character later than that " +
					       "on every Solve Schedule setting. So an effect under one of the bones FaceCue moves, simulating in world " +
					       "space, starts each new particle from where the bone was before FaceCue's update:\n\n" +
					       "- Under an Animator, from where the animation puts the bone, without FaceCue's motion. When FaceCue " +
					       "turns the head, the stream starts away from where the head is drawn.\n" +
					       "- Without an Animator, from where the bone was one frame before.\n\n" +
					       "A world-space particle stops following the bone once it is out, so it keeps that starting point for " +
					       "the rest of its life.\n\n" +
					       "## What you can do\n" +
					       "First decide whether the particles should travel with the character, or be left behind in the world.\n\n" +
					       "- **If they travel with the character, simulate the effect in local space.** Every particle then stays " +
					       "attached to the bone for its whole life, and is drawn where FaceCue puts it. This changes how an effect " +
					       "meant to drift away looks, such as breath or smoke: it turns with the head instead of hanging in the air.\n" +
					       "- **If they are left behind, drive the effect from a small script.** Pause the effect and advance it " +
					       "from the FaceCue Brain's OnPostApply event, and each particle starts from the pose the frame is drawn " +
					       "with on any setting. The documentation shows how.";
				case Category.Audio:
					return "Unity places every sound, and the listener, once a frame, after every LateUpdate. This character's " +
					       "result is written later than that, early in Unity's PostLateUpdate phase, so a sound on one of the " +
					       "bones FaceCue moves is heard from where the bone was before FaceCue's update:\n\n" +
					       "- Under an Animator, from where the animation puts it, without FaceCue's motion.\n" +
					       "- Without an Animator, from where it was one frame before.\n\n" +
					       "Most of the time you will not hear the difference. It matters for a voice placed exactly at the mouth, " +
					       "above all with a spatializer that turns a sound with its source: the voice then does not turn away " +
					       "when the character looks away. A listener on one of these bones hears the scene turn with the " +
					       "animation, not with FaceCue's look.\n\n" +
					       "## What you can do\n" +
					       "- **Run Unity's audio after FaceCue**, with the button below. Every sound in the project is then " +
					       "placed after FaceCue's update. This is most likely safe, but it applies to the whole project.\n" +
					       "- **Place the sound on the character rather than on the bone**, if it does not need to follow the head.\n" +
					       "- **Write this character earlier.** Set Apply At to After Every LateUpdate, which lands before Unity " +
					       "places its sounds. This costs some performance, since less of FaceCue's work overlaps the rest of the " +
					       "frame.";
				case Category.Scripts:
					return "These components refer to a bone FaceCue moves, or sit under one, and run a LateUpdate before this " +
					       "character's result is written. If one reads that bone there, it sees the pose from before FaceCue's " +
					       "update:\n\n" +
					       "- Under an Animator, the animation alone, without FaceCue's motion.\n" +
					       "- Without an Animator, the pose one frame behind.\n\n" +
					       "## Why these run too early\n" + WhyScriptsRunEarly(schedule) + "\n\n" +
					       "## What you can do\n" +
					       "- **Read the bone from the FaceCue Brain's OnPostApply event.** It runs every frame once FaceCue has " +
					       "finished the character, on any setting.\n" +
					       "- **Read it in Update instead.** There it sees FaceCue's result from the frame before, on any setting.\n" +
					       ScriptsEarlierOption(schedule) + "\n\n" +
					       "The documentation has the details.\n\n" +
					       "## How sure this list is\n" +
					       "This group is a guess, unlike the others. The check cannot see what a script does in its LateUpdate, " +
					       "only where the script sits and what it refers to, so it lists every script that could read too early. " +
					       "A script listed here may be fine:\n\n" +
					       "- Its LateUpdate does other work, and it reads the bone from the OnPostApply event or in Update.\n" +
					       "- Its LateUpdate writes the bone rather than reading it. If that happens after FaceCue has read the " +
					       "bones, Write Conflict Detection shows it when you play.\n\n" +
					       "The check can also miss a script that does read too early. One that finds the bone while the game runs, " +
					       "by name or through the Animator, is not tied to it in the scene. And outside play mode the check sees " +
					       "only the open scenes, not what the game spawns. If something that follows the character looks slightly " +
					       "off and is not listed here, it may be one of these, and the options above apply to it all the same.";
				case Category.VrmInstance:
					return "VRoid and other VRM 1.0 characters carry a VRM Instance, UniVRM's own runtime. Every frame it sets each " +
					       "blendshape its VRM expressions use to those expressions' weights, which is 0 while nothing drives them, " +
					       "turns the eyes for its own look-at, and moves the spring bones of the hair and clothes:\n\n" +
					       "- On its default Update Type, LateUpdate, with Main Thread or At Character LateUpdate, it runs after " +
					       "FaceCue's write, so the mouth's vowel shapes, the blinks and VRM's all-in-one emotion shapes come out at " +
					       "0, and the eyes follow VRM's look instead.\n" +
					       "- On the later Apply At settings, or with its Update Type set to Update, FaceCue's write comes after it. " +
					       "But on a character far from the camera, or with Display Smoothing off, the mouth and the blinks flicker, " +
					       "since VRM still resets them on every frame.\n\n" +
					       "## What you can do\n" +
					       "- **Add the FaceCue VRM Bridge**, with the button below. It goes on the VRM Instance's own object. While " +
					       "the game runs it switches the VRM Instance's own update off and runs only its spring bones, after " +
					       "FaceCue has posed the character, so FaceCue alone drives the face and the eyes, and the hair and clothes " +
					       "follow the head as it is drawn. VRM's constraints and VRM animation playback stop while it is enabled. " +
					       "Nothing changes on the VRM Instance as saved, and removing the bridge puts VRM back as it was. For a " +
					       "character that needs VRM's constraints or VRM animation playback, set the bridge's VRM's Own Update to " +
					       "Before FaceCue, which keeps VRM's whole update and runs it ahead of FaceCue's.\n" +
					       "- **Set the VRM Instance's Update Type to Update yourself**, which keeps FaceCue's write last but leaves " +
					       "the flicker on distant characters.";
				case Category.CharacterCreatorBoneDriver:
					return "Character Creator's CC5 HD characters carry a Bone Driver, from Reallusion's CC/iC Unity Tools. Every " +
					       "frame it builds the corrective shapes that keep the face's combined shapes looking right, copies the " +
					       "face onto the brows, tear line and eye occlusion, and moves the eye, jaw, tongue and teeth bones from " +
					       "the face's own shapes. It runs in LateUpdate, and this character's result is written after every " +
					       "LateUpdate, so it works from the face FaceCue drew a frame before:\n\n" +
					       "- The corrective shapes and the copied face trail the face by a frame, which can show when the mouth " +
					       "moves quickly.\n" +
					       "- It also turns the eyes, and Write Conflict Detection reports that while you play. FaceCue's look is " +
					       "still the one drawn.\n\n" +
					       "## What you can do\n" +
					       "- **Add the FaceCue Character Creator Bridge**, with the button below. It goes on the character's model " +
					       "root. While the game runs it runs the Bone Driver after FaceCue has written the character, and leaves " +
					       "the eyes, the head and the neck to FaceCue. It needs the CC/iC Unity Tools integration on in the " +
					       "FaceCue Hub. Nothing changes on the Bone Driver as saved, and removing the bridge puts it back.\n" +
					       "- **Write this character earlier.** Set Solve to Main Thread, or Apply At to At Character LateUpdate. " +
					       "The Bone Driver then runs after FaceCue's write. This costs performance, since less of FaceCue's work " +
					       "runs on worker threads.";
				default:
					return "These skinned meshes are placed by their Root Bone, which sits on a bone FaceCue moves. On Before " +
					       "Skinning the engine places them before FaceCue's update lands, so they are drawn slightly out of place.\n\n" +
					       "## What you can do\n" +
					       "- **Set this character's Apply At to At PostLateUpdate.**";
			}
		}


		internal static string ListIntro(bool empty) =>
			"## Found in the open scenes\n" + (empty
				? "Nothing is left in this group."
				: "Dismiss any item below that does not need FaceCue's motion, or that you think was listed by mistake. " +
				  "Dismissing changes nothing about how the scene runs. It only hides the item from this list.");

		private static string WhyScriptsRunEarly(FacialSolveSchedule schedule)
		{
			switch (schedule)
			{
				case FacialSolveSchedule.MainThread:
				case FacialSolveSchedule.InPlace:
					return "This character's result is written in FaceCue's own LateUpdate, and these scripts run their " +
					       "LateUpdate before it in the project's execution order.";
				case FacialSolveSchedule.LateSlot:
					return "This character's result is written after every LateUpdate, so a LateUpdate anywhere in the order " +
					       "runs before it.";
				default:
					return "This character's result is written after every LateUpdate, early in Unity's PostLateUpdate phase, so " +
					       "no LateUpdate can run after it, whatever its execution order.";
			}
		}

		private static string ScriptsEarlierOption(FacialSolveSchedule schedule)
		{
			switch (schedule)
			{
				case FacialSolveSchedule.MainThread:
				case FacialSolveSchedule.InPlace:
					return "- **Give the script a later execution order**, after FaceCue's own LateUpdate.";
				default:
					return "- **Write this character earlier.** Set Solve to Main Thread, or Apply At to At Character LateUpdate, " +
					       "and give the script an execution order after FaceCue's. This costs performance, since less of " +
					       "FaceCue's work runs on worker threads.";
			}
		}
	}
}
