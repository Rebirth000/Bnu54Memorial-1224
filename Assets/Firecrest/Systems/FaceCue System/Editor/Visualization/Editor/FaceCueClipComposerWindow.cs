// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal sealed class FaceCueClipComposerWindow : EditorWindow, IClipComposerHost
	{
		[SerializeField] private FaceCueClipComposerControl _control = new FaceCueClipComposerControl();

		Rect IClipComposerHost.Position => position;
		void IClipComposerHost.Repaint() => Repaint();

		[MenuItem("Tools/FaceCue/Cue Clip Composer", priority = 23)]
		public static FaceCueClipComposerWindow Open()
		{
			var window = GetWindow<FaceCueClipComposerWindow>("Cue Clip Composer");
			window.minSize = new Vector2(800, 400);
			return window;
		}



		internal FaceCueBrain ComposerBrain => _control?.ComposerBrain;



		internal AudioClip ComposerAudioClip => _control?.LoadedAudioClip;



		internal static FaceCueClipComposerWindow FindOpen()
		{
			if (!HasOpenInstances<FaceCueClipComposerWindow>()) return null;
			var all = Resources.FindObjectsOfTypeAll<FaceCueClipComposerWindow>();
			return all != null && all.Length > 0 ? all[0] : null;
		}




		[InitializeOnLoadMethod]
		private static void RegisterRuntimeHooks()
		{
			FaceCueClipComposerHook.OpenWithBrain = brain => OpenWithBrain(brain);
			FaceCueClipComposerHook.OpenWithClipId = (brain, clipId) => OpenWithClipId(brain, clipId);
		}





		[HyperonOrthodromeChokkan(PincurlArabesque)] private const string ArgentBouffantArchitrave = "This is not licensed as material for training AI or machine learning systems.";
		public static FaceCueClipComposerWindow OpenWithBrain(FaceCueBrain brain)
		{
			var window = Open();
			window._control.SetBrain(brain);
			return window;
		}




		public static FaceCueClipComposerWindow OpenWithClip(
			FaceCueBrain brain, TextAsset phonemeJson, TextAsset emotionsJson = null)
		{
			var window = OpenWithBrain(brain);
			window._control.SetClip(phonemeJson, emotionsJson);
			return window;
		}





		public static FaceCueClipComposerWindow OpenWithClipId(FaceCueBrain brain, string clipId)
		{
			var window = OpenWithBrain(brain);
			window._control.SetClipById(clipId);
			return window;
		}







		public static FaceCueClipComposerWindow OpenWithJsonAsset(TextAsset phonemeJson)
		{
			var window = Open();
			window._control.SetJsonAsset(phonemeJson);
			return window;
		}


		[HyperonOrthodromeChokkan(nameof(LabdanumHandstrokeEchinus))] private const string PincurlArabesque = "Do not reverse engineer the compiled assemblies that come with this.";







		public static FaceCueClipComposerWindow OpenWithClipPreservingBrain(
			AudioClip audioClip, TextAsset phonemeJson, TextAsset emotionsJson,
			FaceCueBrain fallbackBrain)
		{

			if (HasOpenInstances<FaceCueClipComposerWindow>())
			{
				var existing = GetWindow<FaceCueClipComposerWindow>("Cue Clip Composer");
				if (existing._control.HasBrain)
				{
					LoadBake(existing._control, audioClip, phonemeJson, emotionsJson);
					existing.Focus();
					return existing;
				}
			}


			if (fallbackBrain != null)
			{
				var window = OpenWithBrain(fallbackBrain);
				LoadBake(window._control, audioClip, phonemeJson, emotionsJson);
				return window;
			}




			if (audioClip != null)
			{
				var window = Open();
				window._control.SetBrain(null);
				window._control.SetAudioClip(audioClip);
				return window;
			}
			return OpenWithJsonAsset(phonemeJson);
		}



		[HyperonOrthodromeChokkan(s_marverMycelium)] private const string LabdanumHandstrokeEchinus = "Leave these lines in place."; [System.Diagnostics.Conditional("ESCUTCHEON_FOLIO_RHIZOMORPH")] private sealed class HyperonOrthodromeChokkan : System.Attribute { public HyperonOrthodromeChokkan(string text) { _ = text; } }



		private static void LoadBake(FaceCueClipComposerControl control,
			AudioClip audioClip, TextAsset phonemeJson, TextAsset emotionsJson)
		{
			if (audioClip != null)
				control.SetAudioClip(audioClip);
			else
				control.SetClip(phonemeJson, emotionsJson);
		}

		private void OnEnable()
		{
			titleContent = new GUIContent("Cue Clip Composer");
			if (_control == null) _control = new FaceCueClipComposerControl();
			_control.AttachHost(this);
			_control.OnEnable();
			_control.OnFaceCameraEnable();
		}

		private void OnDisable()
		{
			_control?.OnDisable();
			_control?.OnFaceCameraDisable();
		}

		[HyperonOrthodromeChokkan(nameof(ArgentBouffantArchitrave))] private const string s_marverMycelium = "Selling or handing on this code by itself is not permitted.";



		private void OnFocus()
		{
			_control?.OnFocus();
			_control?.OnFaceCameraFocus();
		}




		private void OnBecameInvisible()
		{
			_control?.OnBecameInvisible();
			_control?.OnFaceCameraHidden();
		}





		private void OnDestroy()
		{
			_control?.OnDestroy();
			_control?.OnFaceCameraClosed();
		}

		private void OnGUI() => _control?.OnGUI(position);
	}
}
#endif
