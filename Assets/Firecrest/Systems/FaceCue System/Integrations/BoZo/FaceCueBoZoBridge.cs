// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;

namespace Firecrest.Systems.FaceCue.Integrations.BoZo
{
















	/// <summary>
	/// Lets FaceCue drive a BoZo: Stylized Modular Characters character, built while the game runs or saved as a prefab.
	/// </summary>
	/// <remarks>
	/// Goes on the character's root object. While FaceCue drives the character, BoZo's blinks and the rest of its own face
	/// animation are muted, and the expressions BoZo sets show through FaceCue, unless
	/// <see cref="FaceCueCharacterBuilderBridge.FaceAnimation"/> is set to Mute. The body keeps its animation. Each time BoZo
	/// rebuilds the character, on its first build or after an outfit change, FaceCue finds the face again.
	/// </remarks>
	[ExecuteAlways]
	[AddComponentMenu("FaceCue/Integrations/FaceCue BoZo Bridge")]
	[HelpURL("https://facecue.net/help/bozo-bridge")]
	public sealed class FaceCueBoZoBridge : FaceCueCharacterBuilderBridge
	{
		/// <summary>The full type name of BoZo's Outfit System.</summary>
		public const string OutfitSystemTypeName = "Bozo.ModularCharacters.OutfitSystem";

		/// <summary>
		/// The object a bridge belongs on for a character: its root, the object carrying BoZo's Outfit System when there is one.
		/// </summary>
		/// <param name="root">The character's root object. Null returns null.</param>
		/// <returns>The object carrying the Outfit System, on the root or under it, or the root itself when there is none.</returns>
		/// <remarks>Found by type name, so this works without BoZo's scripts referenced.</remarks>
		public static GameObject FindHost(GameObject root)
		{
			if (root == null) return null;
			MonoBehaviour system = FindOutfitSystem(root.transform);
			return system != null ? system.gameObject : root;
		}

		internal override string BuilderName => "BoZo";

		[NonSerialized] private MonoBehaviour _system;

		internal static MonoBehaviour FindOutfitSystem(Transform root)
		{
			if (root == null) return null;
			foreach (MonoBehaviour behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
				if (behaviour != null && behaviour.GetType().FullName == OutfitSystemTypeName) return behaviour;
			foreach (MonoBehaviour behaviour in root.GetComponentsInParent<MonoBehaviour>(true))
				if (behaviour != null && behaviour.GetType().FullName == OutfitSystemTypeName) return behaviour;
			return null;
		}

		private MonoBehaviour OutfitSystem => _system != null ? _system : (_system = FindOutfitSystem(transform));

		internal static SkinnedMeshRenderer FindOutfitBody(MonoBehaviour system)
		{
			if (system == null) return null;
			try
			{
				MethodInfo getBody = system.GetType().GetMethod("GetCharacterBody", BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
				if (getBody != null && getBody.Invoke(system, null) is SkinnedMeshRenderer body && body != null) return body;
			}
			catch
			{

			}
			return null;
		}

		internal override SkinnedMeshRenderer FindFace()
		{
			SkinnedMeshRenderer body = FindOutfitBody(OutfitSystem);
			if (body != null) return body;
			return base.FindFace();
		}




		[NonSerialized] private Mesh _shapesReadFor;
		[NonSerialized] private bool _shapesThere;

		internal override bool FaceStillComing()
		{
			MonoBehaviour system = OutfitSystem;
			if (system == null) return false;
			SkinnedMeshRenderer face = FaceRenderer;
			Mesh mesh = face != null ? face.sharedMesh : null;
			if (mesh != _shapesReadFor)
			{
				_shapesReadFor = mesh;
				_shapesThere = HasFaceShapes(mesh) || ReadBool(system, "isStatic");
			}
			return !_shapesThere;
		}




		internal override bool FindBuilderEyeBones(SkinnedMeshRenderer face, out Transform left, out Transform right)
		{
			left = null;
			right = null;
			if (face == null) return false;
			foreach (Transform bone in face.bones)
			{
				if (bone == null) continue;
				if (bone.name == "eyeRoot_l") left = bone.Find("eyeSocket_l");
				else if (bone.name == "eyeRoot_r") right = bone.Find("eyeSocket_r");
			}
			return left != null && right != null;
		}

		internal static bool HasFaceShapes(Mesh mesh)
		{
			if (mesh == null) return false;
			for (int i = 0; i < mesh.blendShapeCount; i++)
				if (mesh.GetBlendShapeName(i).IndexOf("Expression_", StringComparison.Ordinal) >= 0) return true;
			return false;
		}

		private static bool ReadBool(object target, string field)
		{
			FieldInfo info = target.GetType().GetField(field, BindingFlags.Public | BindingFlags.Instance);
			return info != null && info.FieldType == typeof(bool) && (bool)info.GetValue(target);
		}

#if FACECUE_BOZO


		[NonSerialized] private MonoBehaviour _hooked;
		[NonSerialized] private UnityEvent _mergeStarted;
		[NonSerialized] private UnityEvent _mergeComplete;
		[NonSerialized] private FieldInfo _rigChangedField;
		[NonSerialized] private UnityAction _onMergeStarted;
		[NonSerialized] private UnityAction _onMergeComplete;
		[NonSerialized] private UnityAction<SkinnedMeshRenderer> _onRigChanged;
		[NonSerialized] private FieldInfo _outfitChangedField;
		[NonSerialized] private Delegate _onOutfitChanged;
		private static bool s_reportedMissing;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics() => s_reportedMissing = false;



		private void OutfitChanged(MonoBehaviour outfit) => BonesMoved();

		internal override void OnBridgeEnabled()
		{
			MonoBehaviour system = OutfitSystem;
			if (system == null || _hooked == system) return;
			Unhook();

			Type type = system.GetType();
			_mergeStarted = type.GetField("OnMergeStarted", BindingFlags.Public | BindingFlags.Instance)?.GetValue(system) as UnityEvent;
			_mergeComplete = type.GetField("OnMergeComplete", BindingFlags.Public | BindingFlags.Instance)?.GetValue(system) as UnityEvent;
			_rigChangedField = type.GetField("OnRigChanged", BindingFlags.Public | BindingFlags.Instance);
			if (_rigChangedField != null && _rigChangedField.FieldType != typeof(UnityAction<SkinnedMeshRenderer>)) _rigChangedField = null;

			_onMergeStarted ??= RigChanging;
			_onMergeComplete ??= RigSettled;
			_onRigChanged ??= RigChanged;
			_mergeStarted?.AddListener(_onMergeStarted);
			_mergeComplete?.AddListener(_onMergeComplete);
			if (_rigChangedField != null)
				_rigChangedField.SetValue(system, Delegate.Combine((Delegate)_rigChangedField.GetValue(system), _onRigChanged));

			_outfitChangedField = type.GetField("OnOutfitChanged", BindingFlags.Public | BindingFlags.Instance);
			if (_outfitChangedField != null && _onOutfitChanged == null)
			{
				MethodInfo handler = typeof(FaceCueBoZoBridge).GetMethod(nameof(OutfitChanged), BindingFlags.Instance | BindingFlags.NonPublic);
				_onOutfitChanged = Delegate.CreateDelegate(_outfitChangedField.FieldType, this, handler, false);
			}
			if (_onOutfitChanged == null) _outfitChangedField = null;
			if (_outfitChangedField != null)
				_outfitChangedField.SetValue(system, Delegate.Combine((Delegate)_outfitChangedField.GetValue(system), _onOutfitChanged));
			_hooked = system;

			if ((_mergeStarted == null || _mergeComplete == null || _rigChangedField == null || _outfitChangedField == null) && !s_reportedMissing)
			{
				s_reportedMissing = true;
				FaceCueConsole.Warning("BoZo Rebuilds Followed A Frame Late",
				                       "This version of BoZo's Outfit System does not offer every event the FaceCue BoZo Bridge " +
				                       "listens for, so FaceCue notices a rebuilt character one frame after BoZo rebuilds it. " +
				                       "The face still follows. " + FaceCueConsole.Value(MissingNames()), this);
			}
		}

		internal override void OnBridgeDisabled() => Unhook();

		private void Unhook()
		{
			if (_hooked == null) return;
			_mergeStarted?.RemoveListener(_onMergeStarted);
			_mergeComplete?.RemoveListener(_onMergeComplete);
			if (_rigChangedField != null)
				_rigChangedField.SetValue(_hooked, Delegate.Remove((Delegate)_rigChangedField.GetValue(_hooked), _onRigChanged));
			if (_outfitChangedField != null)
				_outfitChangedField.SetValue(_hooked, Delegate.Remove((Delegate)_outfitChangedField.GetValue(_hooked), _onOutfitChanged));
			_hooked = null;
			_mergeStarted = null;
			_mergeComplete = null;
			_rigChangedField = null;
			_outfitChangedField = null;
		}

		private string MissingNames()
		{
			string names = "";
			if (_mergeStarted == null) names += "OnMergeStarted ";
			if (_rigChangedField == null) names += "OnRigChanged ";
			if (_mergeComplete == null) names += "OnMergeComplete ";
			if (_outfitChangedField == null) names += "OnOutfitChanged";
			return names.Trim();
		}
#endif
	}
}
