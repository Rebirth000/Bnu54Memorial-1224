// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
#if FACECUE_VRM
using UniVRM10;
#endif
#if FACECUE_VRM0
using VRM;
#endif

namespace Firecrest.Systems.FaceCue.Integrations.Vrm
{
























	/// <summary>
	/// Keeps a VRM character's own update from overwriting the face and eyes FaceCue drives, and moves its hair and clothes after
	/// FaceCue has posed the head.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Goes on the object that carries the character's VRM Instance (VRM 1.0), or on the model root that carries its VRM Meta
	/// (VRM 0.x). OneClick adds it to a VRoid character, and the FaceCue Brain's Conflict Assessment offers it for a VRM Instance that
	/// has none.
	/// </para>
	/// <para>
	/// On a VRM 1.0 character, <see cref="VrmUpdate"/> picks how. Spring Bones Only, what Auto picks while the UniVRM (VRM 1.0)
	/// integration is on in the FaceCue Hub, switches the VRM Instance's own update off while the game runs and runs only VRM's spring
	/// bones, once a frame after FaceCue has written the character, so the hair and clothes follow the face and head as they are
	/// drawn. VRM's expressions and look-at do not run, so FaceCue alone drives the face and the eyes, and VRM's constraints and VRM
	/// animation playback do not run either. Before FaceCue, what Auto picks without the integration, moves the VRM Instance's update
	/// to Update instead, so VRM does all its work before the animation and FaceCue.
	/// </para>
	/// <para>
	/// On a VRM 0.x character with the UniVRM 0.x integration on, it runs the spring bones once a frame after FaceCue has written
	/// the character, so the hair and clothes swing with the head FaceCue turns. Spring bones set to update in FixedUpdate or by
	/// hand are left as they are, and the rest of VRM 0.x is untouched.
	/// </para>
	/// <para>
	/// Nothing changes on the VRM components as saved, and disabling or removing this component puts them back. On an object with
	/// none of them it does nothing.
	/// </para>
	/// </remarks>
	[DisallowMultipleComponent]
	[AddComponentMenu("FaceCue/Integrations/FaceCue VRM Bridge")]
	[HelpURL("https://facecue.net/help/vrm-bridge")]
	public sealed class FaceCueVrmBridge : MonoBehaviour
	{
		/// <summary>The full type name of UniVRM's VRM 1.0 runtime component.</summary>
		public const string InstanceTypeName = "UniVRM10.Vrm10Instance";

		/// <summary>The full type name of UniVRM 0.x's VRM Meta, which marks a VRM 0.x model's root.</summary>
		public const string Vrm0MetaTypeName = "VRM.VRMMeta";

		/// <summary>
		/// How the bridge keeps a VRM 1.0 character's own update out of FaceCue's way.
		/// </summary>
		public enum VrmUpdateMode
		{
			/// <summary>Spring Bones Only while the UniVRM (VRM 1.0) integration is on, Before FaceCue otherwise.</summary>
			Auto,

			/// <summary>VRM's whole update runs, moved ahead of FaceCue's. VRM's constraints and VRM animation playback keep working.</summary>
			BeforeFaceCue,

			/// <summary>
			/// VRM's own update is switched off and only its spring bones run, after FaceCue. Takes the UniVRM (VRM 1.0)
			/// integration, and runs as Before FaceCue without it.
			/// </summary>
			SpringBonesOnly,
		}

		[Tooltip("How the bridge keeps this VRM 1.0 character's own update out of FaceCue's way.\n\n" +
		         "Spring Bones Only gives FaceCue the whole face and the eyes, and swings the hair and clothes with the head " +
		         "FaceCue turns, but VRM's own constraints and VRM animation playback stop. Before FaceCue keeps everything VRM " +
		         "does, but the mouth and the blinks can flicker on a character far from the camera or with Display Smoothing " +
		         "off.\n\n" +
		         "Auto: Spring Bones Only while the UniVRM (VRM 1.0) integration is on, Before FaceCue otherwise.\n" +
		         "Before FaceCue: VRM's whole update runs, moved ahead of FaceCue's.\n" +
		         "Spring Bones Only: VRM's own update is switched off, and only its spring bones run, after FaceCue.")]
		[SerializeField] private VrmUpdateMode _vrmUpdate = VrmUpdateMode.Auto;

		/// <summary>
		/// How this bridge handles a VRM 1.0 character's own update, as set in its inspector.
		/// </summary>
		/// <remarks>
		/// Auto resolves to Spring Bones Only while the UniVRM (VRM 1.0) integration is on in the FaceCue Hub, and to Before FaceCue
		/// without it. Spring Bones Only also runs as Before FaceCue without the integration. It has no effect on a VRM 0.x character.
		/// </remarks>
		public VrmUpdateMode VrmUpdate => _vrmUpdate;

#if FACECUE_VRM
		private Vrm10Instance _vrm;
		private Vrm10Instance.UpdateTypes _savedUpdateType;
		private bool _vrmSprings;
#else
		private const string UpdateTypeField = "UpdateType";
		private const string UpdateBeforeFaceCue = "Update";

		private Component _instance;
		private FieldInfo _updateType;
		private object _saved;
#endif
#if FACECUE_VRM0
		private readonly List<VRMSpringBone> _springs0 = new List<VRMSpringBone>();
#endif
#if FACECUE_VRM || FACECUE_VRM0
		private FaceCueCharacter _character;
		private Action<FaceCueCharacter> _onPostApply;
		private int _springFrame = -1;
#endif

		/// <summary>
		/// The VRM Instance on one object, found by type name.
		/// </summary>
		/// <param name="target">The object to look on. Null returns null.</param>
		/// <returns>The VRM Instance on that object itself, or null when it carries none.</returns>
		public static Component InstanceOn(GameObject target) => ComponentOn(target, InstanceTypeName);

		/// <summary>
		/// The VRM Instance anywhere on a character, found by type name.
		/// </summary>
		/// <param name="root">The character's root object. Null returns null.</param>
		/// <returns>The first VRM Instance on the root or under it, or null when there is none.</returns>
		public static Component FindInstance(GameObject root) => ComponentUnder(root, InstanceTypeName);

		/// <summary>
		/// The object a bridge belongs on for a character: the one carrying its VRM Instance, or for a VRM 0.x character the model
		/// root carrying its VRM Meta.
		/// </summary>
		/// <param name="root">The character's root object. Null returns null.</param>
		/// <returns>The object to put the bridge on, or null when the character carries neither.</returns>
		/// <remarks>A VRM Instance is preferred, so a model that carries both is treated as VRM 1.0.</remarks>
		public static GameObject FindHost(GameObject root)
		{
			Component instance = FindInstance(root);
			if (instance != null) return instance.gameObject;
			Component meta = ComponentUnder(root, Vrm0MetaTypeName);
			return meta != null ? meta.gameObject : null;
		}

		private static Component ComponentOn(GameObject target, string typeName)
		{
			if (target == null) return null;
			foreach (MonoBehaviour behaviour in target.GetComponents<MonoBehaviour>())
				if (behaviour != null && behaviour.GetType().FullName == typeName) return behaviour;
			return null;
		}

		private static Component ComponentUnder(GameObject root, string typeName)
		{
			if (root == null) return null;
			foreach (MonoBehaviour behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
				if (behaviour != null && behaviour.GetType().FullName == typeName) return behaviour;
			return null;
		}

		private void OnEnable()
		{
#if FACECUE_VRM || FACECUE_VRM0
			bool took = false;
#endif
#if FACECUE_VRM
			_vrm = GetComponent<Vrm10Instance>();
			if (_vrm != null)
			{
				_savedUpdateType = _vrm.UpdateType;
				_vrmSprings = _vrmUpdate != VrmUpdateMode.BeforeFaceCue;
				_vrm.UpdateType = _vrmSprings ? Vrm10Instance.UpdateTypes.None : Vrm10Instance.UpdateTypes.Update;
				took |= _vrmSprings;
			}
#else
			MoveVrmToUpdate();
#endif
#if FACECUE_VRM0

			if (GetComponent<VRMMeta>() != null)
			{
				foreach (VRMSpringBone spring in GetComponentsInChildren<VRMSpringBone>(true))
				{
					if (spring.m_updateType != VRMSpringBone.SpringBoneUpdateType.LateUpdate) continue;
					spring.m_updateType = VRMSpringBone.SpringBoneUpdateType.Manual;
					_springs0.Add(spring);
				}
				took |= _springs0.Count > 0;
			}
#endif
#if FACECUE_VRM || FACECUE_VRM0
			if (!took) return;
			_character = GetComponentInParent<FaceCueCharacter>();
			if (_character == null) return;
			if (_onPostApply == null) _onPostApply = AfterFaceCue;
			_character.OnPostApply += _onPostApply;
#endif
		}


		private void OnValidate()
		{
			if (!Application.isPlaying || !isActiveAndEnabled) return;
			OnDisable();
			OnEnable();
		}

		private void OnDisable()
		{
#if FACECUE_VRM || FACECUE_VRM0
			if (_character != null) _character.OnPostApply -= _onPostApply;
			_character = null;
#endif
#if FACECUE_VRM
			if (_vrm != null) _vrm.UpdateType = _savedUpdateType;
			_vrm = null;
#else
			if (_instance != null) _updateType.SetValue(_instance, _saved);
			_instance = null;
#endif
#if FACECUE_VRM0
			foreach (VRMSpringBone spring in _springs0)
				if (spring != null) spring.m_updateType = VRMSpringBone.SpringBoneUpdateType.LateUpdate;
			_springs0.Clear();
#endif
		}

#if !FACECUE_VRM
		private void MoveVrmToUpdate()
		{
			_instance = InstanceOn(gameObject);
			if (_instance == null) return;

			_updateType = _instance.GetType().GetField(UpdateTypeField, BindingFlags.Instance | BindingFlags.Public);
			if (_updateType == null || !_updateType.FieldType.IsEnum || !Enum.IsDefined(_updateType.FieldType, UpdateBeforeFaceCue))
			{
				_instance = null;
				return;
			}
			_saved = _updateType.GetValue(_instance);
			_updateType.SetValue(_instance, Enum.Parse(_updateType.FieldType, UpdateBeforeFaceCue));
		}
#endif

#if FACECUE_VRM || FACECUE_VRM0
		private void AfterFaceCue(FaceCueCharacter character) => StepSprings();


		private void LateUpdate()
		{
			if (_character == null || !_character.isActiveAndEnabled) StepSprings();
		}

		private void StepSprings()
		{
			if (_springFrame == Time.frameCount) return;
			_springFrame = Time.frameCount;
			float dt = Time.deltaTime;
#if FACECUE_VRM
			if (_vrm != null && _vrmSprings) _vrm.Runtime.SpringBone.Process(dt);
#endif
#if FACECUE_VRM0
			for (int i = 0; i < _springs0.Count; i++)
			{
				VRMSpringBone spring = _springs0[i];
				if (spring != null && spring.isActiveAndEnabled) spring.ManualUpdate(dt);
			}
#endif
		}
#endif
	}
}
