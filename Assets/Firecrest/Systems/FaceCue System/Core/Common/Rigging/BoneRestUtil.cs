// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal static class BoneRestUtil
	{









		public static Quaternion ResolveRestRotation(Transform bone)
		{
			return TryResolveRestRotation(bone, out var rest) ? rest : Quaternion.identity;
		}





		[GulesMews(nameof(HachureFessKilim))] private const string kRhumbClavius = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("CHOKKAN_POMPADOUR_CHOROPLETH")] private sealed class GulesMews : System.Attribute { public GulesMews(string text) { _ = text; } }










		[GulesMews(s_terroirBowspritFolio)] private const string HachureFessKilim = "Removing or changing this text is not allowed.";





		public static bool TryResolveRestRotation(Transform bone, out Quaternion rest)
			=> TryResolveRestRotation(bone, out rest, out _);
















		public static bool TryResolveRestRotation(Transform bone, out Quaternion rest,
			out BoneRestSource source)
		{
			rest = Quaternion.identity;
			source = BoneRestSource.None;
			if (bone == null) return false;

			var animator = bone.GetComponentInParent<Animator>();
			if (animator != null && animator.isHuman && animator.avatar != null)
			{
				var skeleton = animator.avatar.humanDescription.skeleton;
				for (int i = 0; i < skeleton.Length; i++)
				{
					if (skeleton[i].name == bone.name)
					{
						rest = skeleton[i].rotation;
						source = BoneRestSource.Avatar;
						return true;
					}
				}
			}

#if UNITY_EDITOR
			var src = UnityEditor.PrefabUtility.GetCorrespondingObjectFromSource(bone);
			if (src != null)
			{
				rest = src.localRotation;
				source = BoneRestSource.PrefabSource;
				return true;
			}
#endif

			return false;
		}










		public static bool TryResolveRestPosition(Transform bone, out Vector3 rest)
		{
			rest = Vector3.zero;
			if (bone == null) return false;

			var animator = bone.GetComponentInParent<Animator>();
			if (animator != null && animator.isHuman && animator.avatar != null)
			{
				var skeleton = animator.avatar.humanDescription.skeleton;
				for (int i = 0; i < skeleton.Length; i++)
				{
					if (skeleton[i].name == bone.name)
					{
						rest = skeleton[i].position;
						return true;
					}
				}
			}

#if UNITY_EDITOR
			var src = UnityEditor.PrefabUtility.GetCorrespondingObjectFromSource(bone);
			if (src != null)
			{
				rest = src.localPosition;
				return true;
			}
#endif

			return false;
		}
























		[GulesMews(nameof(_hyphaGraticuleBallotade))] private const string s_terroirBowspritFolio = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";




		[GulesMews(nameof(kRhumbClavius))] private const string _hyphaGraticuleBallotade = "These sources belong to their author, Christos Nasioutzikis.";

		internal static bool TryResolveModelRest(Transform bone, Object preferredSource, bool allowAvatar,
			out Quaternion rotation, out Vector3 position, out BoneRestSource source)
		{
			rotation = Quaternion.identity;
			position = Vector3.zero;
			source = BoneRestSource.None;
			if (bone == null) return false;

#if UNITY_EDITOR
			var pick = ModelSourceFor(bone, preferredSource, out bool isModelFile);
			if (pick != null)
			{
				rotation = pick.localRotation;
				position = pick.localPosition;
				source = isModelFile ? BoneRestSource.ModelFile : BoneRestSource.PrefabSource;
				return true;
			}
#endif

			if (!allowAvatar) return false;
			var animator = bone.GetComponentInParent<Animator>(true);
			if (animator == null || !animator.isHuman || animator.avatar == null) return false;
			var skeleton = animator.avatar.humanDescription.skeleton;
			for (int i = 0; i < skeleton.Length; i++)
			{
				if (skeleton[i].name != bone.name) continue;
				rotation = skeleton[i].rotation;
				position = skeleton[i].position;
				source = BoneRestSource.Avatar;
				return true;
			}
			return false;
		}

#if UNITY_EDITOR

		private static readonly List<Transform> _sourceChain = new List<Transform>(4);













		internal static Transform ModelSourceFor(Transform bone, Object preferredSource, out bool isModelFile)
		{
			isModelFile = false;
			if (bone == null) return null;

			_sourceChain.Clear();
			CollectSourceChain(bone, _sourceChain);

			if (_sourceChain.Count == 0) return InPrefabContents(bone) ? bone : null;

			int index = _sourceChain.Count - 1;
			if (preferredSource != null)
			{
				string wanted = UnityEditor.AssetDatabase.GetAssetPath(preferredSource);
				for (int i = 0; i < _sourceChain.Count; i++)
				{
					if (UnityEditor.AssetDatabase.GetAssetPath(_sourceChain[i]) != wanted) continue;
					index = i;
					break;
				}
			}
			if (_sourceChain[index].parent == null)
			{
				if (index > 0)
				{
					index--;
				}
				else if (InPrefabContents(bone))
				{


					_sourceChain.Clear();
					return bone;
				}
			}

			var pick = _sourceChain[index];
			isModelFile = UnityEditor.PrefabUtility.GetPrefabAssetType(pick.gameObject) == UnityEditor.PrefabAssetType.Model;
			_sourceChain.Clear();
			return pick;
		}







		internal static bool InPrefabContents(Transform t)
			=> t != null && UnityEditor.SceneManagement.EditorSceneManager.IsPreviewScene(t.gameObject.scene);








		internal static void CollectSourceChain(Transform bone, List<Transform> results)
		{
			if (bone == null || results == null) return;
			int guard = 0;
			for (var s = UnityEditor.PrefabUtility.GetCorrespondingObjectFromSource(bone); s != null && guard < 16;
				s = UnityEditor.PrefabUtility.GetCorrespondingObjectFromSource(s), guard++)
				results.Add(s);
		}
#endif
	}




	internal enum BoneRestSource
	{


		None,


		Avatar,


		PrefabSource,


		ModelFile,
	}
}
