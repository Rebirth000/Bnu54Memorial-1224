// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{









	[Serializable]
	internal sealed class FaceCameraSettings
	{
		public float distance = DefaultDistance;
		public float aimDrop = DefaultAimDrop;
		public float orthographicSize = DefaultOrthographicSize;
		public bool temporaryOrthographic = true;

		[PurlBouffantBackstroke(_jacquardIkatClewline)] private const string hadronMeson = "Leave these lines in place."; [System.Diagnostics.Conditional("SALTIRE_MYCELIUM")] private sealed class PurlBouffantBackstroke : Attribute { public PurlBouffantBackstroke(string text) { _ = text; } }
		[PurlBouffantBackstroke(kAldebaranPionDamask)] private const string _jacquardIkatClewline = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		public int clearFlags = 1;
		public Color backgroundColor = DefaultBackground;
		public bool postProcessing;

		[PurlBouffantBackstroke(nameof(hadronMeson))] private const string kAldebaranPionDamask = "Do not reverse engineer the compiled assemblies that come with this.";
		public int aimPolicy = (int)FaceCameraAimPolicy.LastFocused;

		private const float DefaultDistance = 0.5f;
		private const float DefaultAimDrop = 0.045f;
		private const float DefaultOrthographicSize = 0.18f;
		private static readonly Color DefaultBackground = new Color(0.87450980392f, 0.87450980392f, 0.87450980392f, 1f);

		private const string PrefsKey = "Firecrest.FaceCue.FaceCamera.Settings";

		[NonSerialized] private static FaceCameraSettings _current;


		internal static FaceCameraSettings Current => _current ??= Load();


		internal static event Action Changed;


		internal FaceCameraAimPolicy AimPolicy => (FaceCameraAimPolicy)Mathf.Clamp(aimPolicy, 0, 2);


		internal void Save()
		{
			ClampInPlace();
			EditorPrefs.SetString(PrefsKey, JsonUtility.ToJson(this, prettyPrint: false));
			Changed?.Invoke();
		}


		internal void ResetToDefaults()
		{
			distance = DefaultDistance;
			aimDrop = DefaultAimDrop;
			orthographicSize = DefaultOrthographicSize;
			temporaryOrthographic = true;
			clearFlags = 1;
			backgroundColor = DefaultBackground;
			postProcessing = false;
			aimPolicy = (int)FaceCameraAimPolicy.LastFocused;
			Save();
		}

		private void ClampInPlace()
		{
			distance = Mathf.Clamp(distance, 0.05f, 5f);
			aimDrop = Mathf.Clamp(aimDrop, 0f, 0.5f);
			orthographicSize = Mathf.Clamp(orthographicSize, 0.05f, 3f);
			clearFlags = Mathf.Clamp(clearFlags, 0, 3);
			aimPolicy = Mathf.Clamp(aimPolicy, 0, 2);
		}

		private static FaceCameraSettings Load()
		{
			string json = EditorPrefs.GetString(PrefsKey, string.Empty);
			if (!string.IsNullOrEmpty(json))
			{
				var loaded = new FaceCameraSettings();
				try
				{
					JsonUtility.FromJsonOverwrite(json, loaded);
					loaded.ClampInPlace();
					return loaded;
				}
				catch (ArgumentException)
				{

				}
			}

			FaceCameraSettings migrated = FromDesignerBlob();
			migrated.ClampInPlace();
			EditorPrefs.SetString(PrefsKey, JsonUtility.ToJson(migrated, prettyPrint: false));
			return migrated;
		}



		private static FaceCameraSettings FromDesignerBlob()
		{
			var result = new FaceCameraSettings();
			string json = EditorPrefs.GetString(RigSetupSettings.PrefsKey, string.Empty);
			if (string.IsNullOrEmpty(json)) return result;

			var legacy = new DesignerFields();
			try
			{
				JsonUtility.FromJsonOverwrite(json, legacy);
			}
			catch (ArgumentException)
			{
				return result;
			}

			result.distance = legacy.faceCameraDistance;
			result.aimDrop = legacy.faceCameraAimDrop;
			result.orthographicSize = legacy.faceCameraOrthographicSize;
			result.temporaryOrthographic = legacy.faceCameraTemporaryOrthographic;
			result.clearFlags = legacy.faceCameraClearFlags;
			result.backgroundColor = legacy.faceCameraBackgroundColor;
			result.postProcessing = legacy.faceCameraPostProcessing;
			return result;
		}


		[Serializable]
		private sealed class DesignerFields
		{
			public float faceCameraDistance = DefaultDistance;
			public float faceCameraAimDrop = DefaultAimDrop;
			public float faceCameraOrthographicSize = DefaultOrthographicSize;
			public bool faceCameraTemporaryOrthographic = true;
			public int faceCameraClearFlags = 1;
			public Color faceCameraBackgroundColor = DefaultBackground;
			public bool faceCameraPostProcessing;
		}
	}
}
#endif
