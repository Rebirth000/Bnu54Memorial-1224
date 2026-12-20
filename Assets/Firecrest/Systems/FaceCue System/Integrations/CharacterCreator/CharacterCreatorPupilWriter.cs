// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.CharacterCreator
{
















	internal sealed class CharacterCreatorPupilWriter
	{


		private const float WidestPupilScale = 2f;



		private const int ExpectedLeftSlot = 13;
		private const int ExpectedRightSlot = 11;

		private const string LeftCorneaToken = "Cornea_L";
		private const string RightCorneaToken = "Cornea_R";

		private static readonly int PupilScaleID = Shader.PropertyToID("_PupilScale");

		private EyesDriver _eyesDriver;
		private SkinnedMeshRenderer _bodyRenderer;
		private MaterialPropertyBlock _mpb;

		internal int LeftSlot { get; private set; } = -1;
		internal int RightSlot { get; private set; } = -1;
		internal float RestingPupilScale { get; private set; }
		internal bool Bound { get; private set; }
		internal EyesDriver EyesDriver => _eyesDriver;
		internal SkinnedMeshRenderer BodyRenderer => _bodyRenderer;



		internal bool Bind(Component owner, EyesDriver eyesDriver, SkinnedMeshRenderer bodyRenderer, Transform searchRoot)
		{
			Bound = false;
			_eyesDriver = eyesDriver != null ? eyesDriver : owner.GetComponentInParent<EyesDriver>();
			if (_eyesDriver == null)
			{
				Debug.LogWarning("[FaceCue] Pupils Not Driven on Character {" + owner.name + "}.\n\n" +
					"The pupil size follows the character's Eyes driver, and none was found on this object or its " +
					"parents, so the pupils keep the size the material sets. Put this component under the character " +
					"that has the Eyes driver.", owner);
				return false;
			}

			_bodyRenderer = bodyRenderer != null ? bodyRenderer : FindBodyRenderer(searchRoot);
			if (_bodyRenderer == null)
			{
				Debug.LogWarning("[FaceCue] Pupils Not Driven on Character {" + owner.name + "}.\n\n" +
					"The pupil size is written to the eyes' cornea materials, and no renderer under the character " +
					"carries them, so the pupils keep the size the material sets. Check that this is a Character " +
					"Creator character with its cornea materials.", owner);
				return false;
			}

			Material[] mats = _bodyRenderer.sharedMaterials;
			LeftSlot = FindSlot(mats, LeftCorneaToken);
			RightSlot = FindSlot(mats, RightCorneaToken);

			if (LeftSlot < 0 || RightSlot < 0)
			{
				Debug.LogWarning("[FaceCue] Pupils Not Driven on Character {" + owner.name + "}.\n\n" +
					"The renderer {" + _bodyRenderer.name + "} does not carry both a left and a right cornea " +
					"material, so the pupils keep the size the material sets. Check that the cornea materials " +
					"keep their Character Creator names.", owner);
				return false;
			}



			if (LeftSlot != ExpectedLeftSlot || RightSlot != ExpectedRightSlot)
			{
				Debug.LogWarning("[FaceCue] Cornea Materials in Unusual Slots on Character {" + owner.name + "}.\n\n" +
					"The cornea materials sit in slots {" + LeftSlot + " / " + RightSlot + "} rather than the usual {" +
					ExpectedLeftSlot + " / " + ExpectedRightSlot + "}, because the import order changed. The pupils " +
					"still work, but other tools that expect the usual slots may not.", owner);
			}



			RestingPupilScale = mats[LeftSlot].GetFloat(PupilScaleID);
			Bound = true;
			return true;
		}

		internal void Apply()
		{
			if (!Bound) return;

			float dilation = _eyesDriver.PupilDilationIntensity;
			float scale = Mathf.Lerp(RestingPupilScale, WidestPupilScale, dilation);

			if (_mpb == null) _mpb = new MaterialPropertyBlock();
			WriteSlot(LeftSlot, scale);
			WriteSlot(RightSlot, scale);
		}

		private void WriteSlot(int slot, float scale)
		{
			_bodyRenderer.GetPropertyBlock(_mpb, slot);
			_mpb.SetFloat(PupilScaleID, scale);
			_bodyRenderer.SetPropertyBlock(_mpb, slot);
		}



		internal void Clear()
		{
			if (_bodyRenderer == null) return;
			if (LeftSlot >= 0) _bodyRenderer.SetPropertyBlock(null, LeftSlot);
			if (RightSlot >= 0) _bodyRenderer.SetPropertyBlock(null, RightSlot);
		}


		internal static SkinnedMeshRenderer FindBodyRenderer(Transform root)
		{
			if (root == null) return null;
			var candidates = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			for (int i = 0; i < candidates.Length; i++)
			{
				Material[] mats = candidates[i].sharedMaterials;
				if (FindSlot(mats, LeftCorneaToken) >= 0 && FindSlot(mats, RightCorneaToken) >= 0)
					return candidates[i];
			}
			return null;
		}



		internal static bool CorneaCarriesPupilScale(SkinnedMeshRenderer body)
		{
			if (body == null) return false;
			Material[] mats = body.sharedMaterials;
			int slot = FindSlot(mats, LeftCorneaToken);
			return slot >= 0 && mats[slot].HasProperty(PupilScaleID);
		}

		private static int FindSlot(Material[] mats, string token)
		{
			if (mats == null) return -1;
			for (int i = 0; i < mats.Length; i++)
				if (mats[i] != null && mats[i].name.Contains(token)) return i;
			return -1;
		}
	}
}
