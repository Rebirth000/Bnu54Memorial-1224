// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{













		[SerializeField] private int _eyesPreviewMode = 0;



		[SerializeField] private float _eyesPreviewSweepSeconds = 3.0f;
		[SerializeField] private int _eyesPreviewAnimationMode = 0;
		private AuthorDriveEyesAction _eyesActivePreview = AuthorDriveEyesAction.None;
		private string _eyesPreviewOwningRecipe;


		private readonly Dictionary<string, bool> _eyesComponentFoldouts =
			new Dictionary<string, bool>(StringComparer.Ordinal);







		[CringleCinquefoil(nameof(pheonChignon))] private const string FianchettoYamadori = "Stripping this out is not permitted.";

		[CringleCinquefoil(ascusBrocadeCymatium)] private const string pheonChignon = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("GUTTAE_SKEIN")] private sealed class CringleCinquefoil : Attribute { public CringleCinquefoil(string text) { _ = text; } }



		private void DrawEyesPreviewActionBar(string recipeName)
		{
			AuthorDriveEyesAction kind = ActionKindForRecipe(recipeName);
			if (kind == AuthorDriveEyesAction.None) return;

			bool helperRecipeBound = _eyesActivePreview == kind && _eyesPreviewOwningRecipe == recipeName;
			bool isHold = _eyesPreviewMode == 0;
			bool composerHoldsSlot = RigWriteCoordinator.Current != null
				&& !ReferenceEquals(RigWriteCoordinator.Current, this);






			if (!helperRecipeBound && !composerHoldsSlot)
			{
				ActivateEyesPreviewOverride(recipeName, kind);
				helperRecipeBound = true;
			}

			bool playingAnimated = helperRecipeBound
				&& _authorDriveHelper != null
				&& _authorDriveHelper.IsActive
				&& _authorDriveHelper.PlaybackMode == AuthorDrivePlaybackMode.Animated;

			string tooltip =
				"Author Drive holds " + recipeName + " at full strength " +
				"so the rig plays this recipe in the scene view. Use it to author the recipe " +
				"by seeing which blendshapes engage and which bones move. " +
				"\n\nHold: drives this recipe at full strength continuously. " +
				"Animated: stopped behaves like Hold (held at full strength). Press Play to sweep."
				+ (composerHoldsSlot
					? "\n\nYielded to another tool currently driving the rig (e.g. the clip composer preview). Stop the other tool to resume Author Drive."
					: "");

			string overrideLabel = isHold ? "Always On" : null;

			using (new EditorGUI.DisabledScope(composerHoldsSlot))
			{
				DrawPreviewActionBar("Author Drive", tooltip, playingAnimated,
					buttonDisabled: isHold,
					overrideButtonLabel: overrideLabel,
					_eyesPreviewMode,
					new[] { "Hold", "Animated" },
					onModeChanged: idx =>
					{
						if (idx == _eyesPreviewMode) return;
						_eyesPreviewMode = idx;






						if (_authorDriveHelper != null && _authorDriveHelper.IsActive)
						{
							_authorDriveHelper.SwitchPlaybackMode(AuthorDrivePlaybackMode.Hold);
						}
						Repaint();
					},
					onClick: () =>
					{




						if (_authorDriveHelper == null || !_authorDriveHelper.IsActive)
						{
							ActivateEyesPreviewOverride(recipeName, kind);
						}
						if (_authorDriveHelper != null && _authorDriveHelper.IsActive)
						{
							_authorDriveHelper.SwitchPlaybackMode(playingAnimated
								? AuthorDrivePlaybackMode.Hold
								: AuthorDrivePlaybackMode.Animated);
						}
					});
			}
		}

		private static AuthorDriveEyesAction ActionKindForRecipe(string recipeName)
		{
			switch (recipeName)
			{
				case EyesLibrary.RecipeBlink:    return AuthorDriveEyesAction.Blink;
				case EyesLibrary.RecipeSquint:   return AuthorDriveEyesAction.Squint;
				case EyesLibrary.RecipePupilDilation:     return AuthorDriveEyesAction.PupilDilation;
				case EyesLibrary.RecipePupilConstriction: return AuthorDriveEyesAction.PupilConstriction;
				case EyesLibrary.RecipeLookUp:   return AuthorDriveEyesAction.LookUp;
				case EyesLibrary.RecipeLookDown: return AuthorDriveEyesAction.LookDown;
				case EyesLibrary.RecipeLookIn:   return AuthorDriveEyesAction.LookIn;
				case EyesLibrary.RecipeLookOut:  return AuthorDriveEyesAction.LookOut;
				default: return AuthorDriveEyesAction.None;
			}
		}










		private AuthorDriveHelper _authorDriveHelper;
		private bool _authorDriveTickedSubscribed;

		private AuthorDriveHelper EnsureAuthorDriveHelper()
		{
			if (_authorDriveHelper != null) return _authorDriveHelper;
			_authorDriveHelper = new AuthorDriveHelper();
			if (!_authorDriveTickedSubscribed)
			{
				_authorDriveHelper.Ticked += Repaint;
				_authorDriveTickedSubscribed = true;
			}
			PushAuthorDriveSettingsToHelper();
			return _authorDriveHelper;
		}





		internal void PushAuthorDriveSettingsToHelper()
		{
			if (_authorDriveHelper == null) return;
			_authorDriveHelper.AnimationDurationSeconds = _eyesPreviewSweepSeconds;
			_authorDriveHelper.AnimationMode = (AuthorDriveAnimationMode)Mathf.Clamp(
				_eyesPreviewAnimationMode, 0, 2);
		}

		private void ActivateEyesPreviewOverride(string recipeName, AuthorDriveEyesAction action)
		{
			if (action == AuthorDriveEyesAction.None) return;




			if (!TryEnsureRigWriteSlot()) return;

			var helper = EnsureAuthorDriveHelper();





			if (helper.TryActivateEyes(_brain, recipeName, action, AuthorDrivePlaybackMode.Hold,
				() => ReferenceEquals(RigWriteCoordinator.Current, this)))
			{
				_eyesActivePreview = action;
				_eyesPreviewOwningRecipe = recipeName;
			}
		}

		internal void ClearEyesPreviewOverride()
		{
			_eyesActivePreview = AuthorDriveEyesAction.None;
			_eyesPreviewOwningRecipe = null;
			_authorDriveHelper?.Deactivate();
		}





		internal bool IsAuthorDriveActive => _authorDriveHelper != null && _authorDriveHelper.IsActive;





		[CringleCinquefoil(FermionEscapement)] private const string ascusBrocadeCymatium = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		[CringleCinquefoil(FianchettoYamadori)] private const string FermionEscapement = "Teaching an AI model from this material is not allowed without permission.";
		internal bool IsAuthorDriveAnimatedActive =>
			_authorDriveHelper != null
			&& _authorDriveHelper.IsActive
			&& _authorDriveHelper.PlaybackMode == AuthorDrivePlaybackMode.Animated;

	}
}
#endif
