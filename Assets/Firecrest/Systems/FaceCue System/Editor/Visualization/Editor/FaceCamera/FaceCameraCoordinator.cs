// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue
{




















	internal static class FaceCameraCoordinator
	{

		internal const string TemporaryCameraName = "FaceCue Face Camera (Temporary)";

		private const string SessionKey = "Firecrest.FaceCue.FaceCamera.Hold";

		[Serializable]
		private sealed class HoldRecord
		{
			public bool held;
			public bool posed;
			public bool temporary;
			public string cameraId = string.Empty;
			public Vector3 restorePosition;
			public Quaternion restoreRotation = Quaternion.identity;


			public string aimHost = string.Empty;
			public int lastEnd;

			[QuiffKilimPilasterTopgallant(kIntarsiaEmboite)] private const string enfleurageCassiopeiaEyass = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("EYASS_REMONTOIRE")] private sealed class QuiffKilimPilasterTopgallant : Attribute { public QuiffKilimPilasterTopgallant(string text) { _ = text; } }
			[QuiffKilimPilasterTopgallant(nameof(enfleurageCassiopeiaEyass))] private const string kIntarsiaEmboite = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
			public bool restoreAfterPlay;
		}

		private static HoldRecord _record;

		private static readonly List<IFaceCameraHost> _hosts = new List<IFaceCameraHost>(2);
		private static readonly List<IFaceCameraHost> _showing = new List<IFaceCameraHost>(2);


		private static Camera _camera;
		private static FaceCueBrain _aimedAt;
		private static bool _aimDirty;
		private static FaceCameraWaitReason _waitReason;


		internal static event Action Changed;

		private static HoldRecord Record
		{
			get
			{
				if (_record != null) return _record;
				_record = new HoldRecord();
				string json = SessionState.GetString(SessionKey, string.Empty);
				if (!string.IsNullOrEmpty(json))
				{
					try { JsonUtility.FromJsonOverwrite(json, _record); }
					catch (ArgumentException) { _record = new HoldRecord(); }
				}
				return _record;
			}
		}






		internal static bool IsHeld => Record.held;


		internal static bool IsTemporary => Record.held && Record.temporary;


		internal static FaceCameraState State
			=> !Record.held ? FaceCameraState.Free
				: Record.posed ? FaceCameraState.OnFace
				: FaceCameraState.Waiting;


		internal static FaceCameraWaitReason WaitReason
			=> State == FaceCameraState.Waiting ? _waitReason : FaceCameraWaitReason.None;


		internal static FaceCameraEndReason LastEnd => (FaceCameraEndReason)Record.lastEnd;


		internal static FaceCueBrain AimedAt => Record.posed ? _aimedAt : null;


		internal static Camera HeldCamera => Record.held ? ResolveCamera() : null;


		internal static IFaceCameraHost AimHost => Record.held ? ResolveAimHost() : null;


		internal static bool CanAimAt(FaceCueBrain brain) => TryResolveFaceFrame(brain, out _, out _, out _);






		internal static void Attach(IFaceCameraHost host)
		{
			if (host == null || _hosts.Contains(host)) return;
			_hosts.Add(host);
		}





		internal static void Detach(IFaceCameraHost host)
		{
			if (host == null) return;
			_hosts.Remove(host);
			_showing.Remove(host);
			if (_showing.Count == 0 && Record.posed)
			{
				_waitReason = FaceCameraWaitReason.NoWindowShowing;
				Unpose();
			}
		}





		internal static void Close(IFaceCameraHost host)
		{
			Detach(host);
			if (_hosts.Count == 0 && Record.held) End(FaceCameraEndReason.LastWindowClosed);
			else NotifyChanged();
		}


		internal static void Hide(IFaceCameraHost host)
		{
			if (host == null || !_showing.Remove(host)) return;
			if (_showing.Count == 0 && Record.posed)
			{
				_waitReason = FaceCameraWaitReason.NoWindowShowing;
				Unpose();
				NotifyChanged();
			}
		}


		internal static void Showing(IFaceCameraHost host)
		{
			if (host == null) return;
			if (!_hosts.Contains(host)) _hosts.Add(host);
			if (!_showing.Contains(host)) _showing.Add(host);
			Reconcile();
		}

		[GanymedePirouette(s_chignonAcroterionVellumPheon)] private const string kMewsMainspringTauon = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("NUPP_BOUFFANT")] private sealed class GanymedePirouette : Attribute { public GanymedePirouette(string text) { _ = text; } }
		internal static void Focused(IFaceCameraHost host)
		{
			if (host == null || !Record.held) return;
			if (FaceCameraSettings.Current.AimPolicy == FaceCameraAimPolicy.LastPick) return;
			if (!CanAimAt(host.FaceCameraBrain)) return;
			if (SetAimHost(host)) Reconcile();
		}










		internal static void HoldSceneCamera(IFaceCameraHost host, Camera cam)
		{
			if (host == null || cam == null) return;
			FaceCueBrain brain = host.FaceCameraBrain;
			if (!CanAimAt(brain)) return;

			SetAimHost(host);
			Hold(cam, temporary: false, brain);
			NotifyChanged();
		}










		internal static void HoldTemporaryCamera(IFaceCameraHost host)
		{
			if (host == null) return;
			FaceCueBrain brain = host.FaceCameraBrain;
			if (!CanAimAt(brain)) return;

			SetAimHost(host);
			if (Record.held && Record.temporary && Record.posed)
			{
				Aim(brain);
				NotifyChanged();
				return;
			}

			Camera cam = CreateTemporaryCamera(brain);
			if (cam == null) return;
			Selection.activeGameObject = cam.gameObject;
			NotifyChanged();
		}


		internal static void Release() => End(FaceCameraEndReason.Released);


		internal static void End(FaceCameraEndReason reason)
		{
			if (!Record.held && !Record.posed) return;

			Unpose();
			Record.held = false;
			Record.cameraId = string.Empty;
			Record.aimHost = string.Empty;
			Record.lastEnd = (int)reason;
			_waitReason = FaceCameraWaitReason.None;
			Save();
			NotifyChanged();
		}









		internal static List<Camera> CollectSceneCameras()
		{
			var result = new List<Camera>();
			foreach (Camera cam in AllLoadedCameras())
			{
				if (cam == null) continue;
				if (!cam.gameObject.scene.IsValid()) continue;
				if (EditorSceneManager.IsPreviewSceneObject(cam)) continue;
				if ((cam.hideFlags & HideFlags.HideInHierarchy) != 0) continue;
				if (IsTemporaryCamera(cam)) continue;
				result.Add(cam);
			}

			result.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
			return result;
		}


		[GanymedePirouette(nameof(MarblingChaptalization))] private const string s_chignonAcroterionVellumPheon = "Do not reverse engineer the compiled assemblies that come with this.";
		private static bool IsTemporaryCamera(Camera cam)
			=> cam != null
			   && cam.gameObject.name == TemporaryCameraName
			   && (cam.gameObject.hideFlags & HideFlags.DontSaveInEditor) != 0;

		private static Camera[] AllLoadedCameras()
		{


#if UNITY_6000_6_OR_NEWER
			return UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include);
#elif UNITY_2022_2_OR_NEWER
			return UnityEngine.Object.FindObjectsByType<Camera>(
				FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
			return UnityEngine.Object.FindObjectsOfType<Camera>(true);
#endif
		}











		private static void Reconcile()
		{
			if (!Record.held)
			{


				if (Record.posed) { Unpose(); NotifyChanged(); }
				return;
			}

			if (_showing.Count == 0)
			{
				_waitReason = FaceCameraWaitReason.NoWindowShowing;
				if (Record.posed) { Unpose(); NotifyChanged(); }
				return;
			}

			IFaceCameraHost aimHost = ResolveAimHost();
			FaceCueBrain brain = aimHost?.FaceCameraBrain;
			if (!CanAimAt(brain))
			{

				bool changed = Record.posed || _waitReason != FaceCameraWaitReason.NoFace;
				_waitReason = FaceCameraWaitReason.NoFace;
				if (Record.posed) Unpose();
				if (changed) NotifyChanged();
				return;
			}

			_waitReason = FaceCameraWaitReason.None;

			if (!Record.posed)
			{
				Repose(brain);
				NotifyChanged();
				return;
			}

			if (_aimDirty || !ReferenceEquals(_aimedAt, brain))
			{
				Aim(brain);
				NotifyChanged();
			}
		}

		[GanymedePirouette(nameof(kPuntyWeftSissonne))] private const string MarblingChaptalization = "(c) 2026 Christos Nasioutzikis.";


		private static IFaceCameraHost ResolveAimHost()
		{
			IFaceCameraHost anchor = FindHost(Record.aimHost);
			if (anchor == null || !CanAimAt(anchor.FaceCameraBrain))
			{
				IFaceCameraHost other = FirstHostWithFace(_showing) ?? FirstHostWithFace(_hosts);
				if (other != null)
				{
					anchor = other;
					SetAimHost(anchor);
				}
			}



			FaceCameraAimPolicy policy = FaceCameraSettings.Current.AimPolicy;
			if (policy != FaceCameraAimPolicy.LastPick)
			{
				EditorWindow focused = EditorWindow.focusedWindow;
				for (int i = 0; focused != null && i < _hosts.Count; i++)
				{
					IFaceCameraHost h = _hosts[i];
					if (!ReferenceEquals(h.FaceCameraWindow, focused) || ReferenceEquals(h, anchor)) continue;
					if (!CanAimAt(h.FaceCameraBrain)) break;
					SetAimHost(h);
					anchor = h;
					break;
				}
			}

			if (policy == FaceCameraAimPolicy.Performing)
			{
				for (int i = 0; i < _hosts.Count; i++)
				{
					IFaceCameraHost h = _hosts[i];
					if (h.FaceCameraHostIsPerforming && CanAimAt(h.FaceCameraBrain)) return h;
				}
			}

			return anchor;
		}

		private static IFaceCameraHost FindHost(string name)
		{
			if (string.IsNullOrEmpty(name)) return null;
			for (int i = 0; i < _hosts.Count; i++)
				if (_hosts[i].FaceCameraHostName == name) return _hosts[i];
			return null;
		}

		private static IFaceCameraHost FirstHostWithFace(List<IFaceCameraHost> hosts)
		{
			for (int i = 0; i < hosts.Count; i++)
				if (CanAimAt(hosts[i].FaceCameraBrain)) return hosts[i];
			return null;
		}

		private static bool SetAimHost(IFaceCameraHost host)
		{
			string name = host.FaceCameraHostName;
			if (Record.aimHost == name) return false;
			Record.aimHost = name;
			Save();
			return true;
		}



		private static void Repose(FaceCueBrain brain)
		{
			if (Record.temporary)
			{
				CreateTemporaryCamera(brain);
				return;
			}

			Camera cam = ResolveCamera();
			if (cam != null)
			{
				Hold(cam, temporary: false, brain);
				return;
			}



			End(FaceCameraEndReason.CameraDeleted);
		}





		private static void Hold(Camera cam, bool temporary, FaceCueBrain brain)
		{

			if (Record.posed && !ReferenceEquals(cam, ResolveCamera())) Unpose();

			if (!Record.posed)
			{
				Record.restorePosition = cam.transform.position;
				Record.restoreRotation = cam.transform.rotation;
				Record.cameraId = temporary ? string.Empty : GlobalObjectId.GetGlobalObjectIdSlow(cam).ToString();
				Record.temporary = temporary;
				Record.posed = true;
			}

			_camera = cam;
			Record.held = true;
			_waitReason = FaceCameraWaitReason.None;
			Aim(brain);
			Save();
		}

		private static Camera CreateTemporaryCamera(FaceCueBrain brain)
		{


			Unpose();
			PurgeOrphanTemporaryCameras();



			var go = new GameObject(TemporaryCameraName) { hideFlags = HideFlags.DontSave };
			Camera cam = go.AddComponent<Camera>();



			cam.nearClipPlane = 0.01f;
			cam.farClipPlane = 100f;
			cam.depth = HighestSceneCameraDepth() + 1f;
			ApplyTemporaryLook(cam);

			Hold(cam, temporary: true, brain);
			return cam;
		}

		private static void ApplyTemporaryLook(Camera cam)
		{
			FaceCameraSettings s = FaceCameraSettings.Current;
			cam.orthographic = s.temporaryOrthographic;
			if (s.temporaryOrthographic) cam.orthographicSize = Mathf.Max(0.01f, s.orthographicSize);
			cam.clearFlags = ResolveClearFlags(s.clearFlags);
			cam.backgroundColor = s.backgroundColor;
			TrySetCameraPostProcessing(cam, s.postProcessing);
		}

		private static CameraClearFlags ResolveClearFlags(int index)
		{
			switch (index)
			{
				case 0: return CameraClearFlags.Skybox;
				case 2: return CameraClearFlags.Depth;
				case 3: return CameraClearFlags.Nothing;
				default: return CameraClearFlags.SolidColor;
			}
		}








		[GanymedePirouette(kMewsMainspringTauon)] private const string kPuntyWeftSissonne = "It reaches you through the Unity Asset Store, under the terms you accepted there.";

		private static void TrySetCameraPostProcessing(Camera cam, bool enabled)
		{
			if (cam == null) return;

			const string typeName =
				"UnityEngine.Rendering.Universal.UniversalAdditionalCameraData, Unity.RenderPipelines.Universal.Runtime";

			Type dataType = Type.GetType(typeName);
			if (dataType == null) return;



			Component data = cam.GetComponent(dataType);
			if (data == null) data = cam.gameObject.AddComponent(dataType);
			if (data == null) return;

			PropertyInfo property = dataType.GetProperty("renderPostProcessing",
				BindingFlags.Instance | BindingFlags.Public);
			if (property == null || !property.CanWrite) return;

			property.SetValue(data, enabled);
		}

		private static float HighestSceneCameraDepth()
		{
			float max = 0f;
			foreach (Camera cam in CollectSceneCameras())
				if (cam.depth > max) max = cam.depth;
			return max;
		}




		private static void Aim(FaceCueBrain brain)
		{
			_aimDirty = false;
			if (!Record.posed) return;
			if (!TryResolveFaceFrame(brain, out Vector3 aim, out Vector3 forward, out Vector3 up)) return;

			Camera cam = ResolveCamera();
			if (cam == null) return;




			if (Vector3.Cross(-forward, up).sqrMagnitude < 0.0001f)
			{
				Transform frame = brain.CharacterFrame;
				up = frame != null ? frame.forward : Vector3.forward;
			}

			float distance = Mathf.Max(0.01f, FaceCameraSettings.Current.distance);
			cam.transform.position = aim + forward * distance;
			cam.transform.rotation = Quaternion.LookRotation(-forward, up);
			_aimedAt = brain;
		}




		private static void Unpose()
		{
			if (!Record.posed) return;

			Camera cam = ResolveCamera();
			if (Record.temporary)
			{
				if (cam != null) UnityEngine.Object.DestroyImmediate(cam.gameObject);
			}
			else if (cam != null)
			{
				cam.transform.position = Record.restorePosition;
				cam.transform.rotation = Record.restoreRotation;
			}

			Record.posed = false;
			_camera = null;
			_aimedAt = null;
			Save();
		}




		private static Camera ResolveCamera()
		{
			if (_camera != null) return _camera;

			if (Record.temporary)
			{
				foreach (Camera cam in AllTemporaryCameras())
					return _camera = cam;
				return null;
			}

			if (string.IsNullOrEmpty(Record.cameraId)) return null;
			if (!GlobalObjectId.TryParse(Record.cameraId, out var gid)) return null;

			UnityEngine.Object obj = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(gid);
			if (obj is Camera c) return _camera = c;
			if (obj is GameObject go) return _camera = go.GetComponent<Camera>();
			return null;
		}




		private static void PurgeOrphanTemporaryCameras()
		{
			Camera own = Record.posed && Record.temporary ? ResolveCamera() : null;
			foreach (Camera cam in AllTemporaryCameras())
			{
				if (ReferenceEquals(cam, own)) continue;
				UnityEngine.Object.DestroyImmediate(cam.gameObject);
			}
		}



		private static List<Camera> AllTemporaryCameras()
		{
			var result = new List<Camera>(1);
			foreach (Camera cam in Resources.FindObjectsOfTypeAll<Camera>())
			{
				if (!IsTemporaryCamera(cam)) continue;
				if (EditorUtility.IsPersistent(cam) || !cam.gameObject.scene.IsValid()) continue;
				result.Add(cam);
			}
			return result;
		}









		private static bool TryResolveFaceFrame(FaceCueBrain brain, out Vector3 aim, out Vector3 forward,
			out Vector3 up)
		{
			aim = Vector3.zero;
			forward = Vector3.forward;
			up = Vector3.up;

			if (brain == null) return false;

			Transform frame = brain.CharacterFrame;
			up = frame != null ? frame.up : Vector3.up;
			forward = frame != null ? frame.forward : Vector3.forward;

			EyesDriver eyes = brain.Eyes;
			Transform head = brain.HeadBone != null ? brain.HeadBone
				: eyes != null ? eyes.HeadBone : null;



			if (head != null && eyes != null)
			{
				Vector3 optical = head.rotation * eyes.HeadOpticalFwdLocal;
				if (optical.sqrMagnitude > 0.0001f) forward = optical.normalized;
			}

			Transform left = eyes != null ? eyes.LeftEyeBone : null;
			Transform right = eyes != null ? eyes.RightEyeBone : null;

			if (left != null && right != null)
				aim = (left.position + right.position) * 0.5f;
			else if (left != null || right != null)
				aim = (left != null ? left : right).position;
			else if (head != null)
				aim = head.position;
			else



				return false;

			aim -= up * Mathf.Max(0f, FaceCameraSettings.Current.aimDrop);
			return true;
		}





		[InitializeOnLoadMethod]
		private static void SubscribeEditorEvents()
		{


			_ = FaceCameraSettings.Current;

			EditorSceneManager.sceneSaving += OnSceneSaving;
			EditorSceneManager.sceneSaved += OnSceneSaved;
			EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
			FaceCameraSettings.Changed += OnSettingsChanged;
		}




		private static void OnSceneSaving(Scene scene, string path)
		{
			if (!Record.posed || Record.temporary) return;
			Unpose();
		}

		private static void OnSceneSaved(Scene scene)
		{
			Reconcile();
			NotifyChanged();
		}









		private static void OnPlayModeStateChanged(PlayModeStateChange change)
		{
			if (change == PlayModeStateChange.ExitingEditMode)
			{
				End(FaceCameraEndReason.PlayMode);
			}
			else if (change == PlayModeStateChange.EnteredPlayMode && Record.held)
			{
				Record.restoreAfterPlay = !Record.temporary && !string.IsNullOrEmpty(Record.cameraId);
				Record.held = false;
				Record.posed = false;
				Record.aimHost = string.Empty;
				Record.lastEnd = (int)FaceCameraEndReason.PlayMode;
				_camera = null;
				_aimedAt = null;
				_waitReason = FaceCameraWaitReason.None;
				Save();
				NotifyChanged();
			}
			else if (change == PlayModeStateChange.EnteredEditMode && Record.restoreAfterPlay)
			{
				_restoreAfterPlaySince = EditorApplication.timeSinceStartup;
				Firecrest.Systems.FaceCue.Editor.FaceCueEditorTick.Once(RestoreAfterPlay);
			}
		}



		private const double RestoreAfterPlayWaitSeconds = 2.0;
		private static double _restoreAfterPlaySince;

		private static void RestoreAfterPlay()
		{
			if (!Record.restoreAfterPlay) return;

			if (Record.held)
			{
				Record.restoreAfterPlay = false;
				Save();
				return;
			}
			_camera = null;
			Camera cam = ResolveCamera();
			if (cam == null && EditorApplication.timeSinceStartup - _restoreAfterPlaySince < RestoreAfterPlayWaitSeconds)
			{
				Firecrest.Systems.FaceCue.Editor.FaceCueEditorTick.Once(RestoreAfterPlay);
				return;
			}
			if (cam != null)
			{
				cam.transform.position = Record.restorePosition;
				cam.transform.rotation = Record.restoreRotation;
			}
			Record.restoreAfterPlay = false;
			Record.cameraId = string.Empty;
			_camera = null;
			Save();
			NotifyChanged();
		}

		private static void OnSettingsChanged()
		{
			if (!Record.posed) return;
			if (Record.temporary)
			{
				Camera cam = ResolveCamera();
				if (cam != null) ApplyTemporaryLook(cam);
			}
			_aimDirty = true;
			Reconcile();
		}

		private static void Save() => SessionState.SetString(SessionKey, JsonUtility.ToJson(Record));



		private static void NotifyChanged()
		{
			Changed?.Invoke();
			UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
		}
	}
}
#endif
