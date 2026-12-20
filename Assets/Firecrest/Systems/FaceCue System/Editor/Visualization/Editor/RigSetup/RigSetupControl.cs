// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using Unity.Profiling;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal enum RigSetupBlendshapeDisplayMode
	{

		Discrete,

		DirectSliders,
	}









	internal enum RigSetupRigDriveMode
	{

		Off,

		Drive,

		Mirror,
	}


	internal enum RigSetupVisemePadPlacement
	{

		Swap,

		Side,

		Both,
	}


	internal enum RigSetupVisemePadIconDisplay
	{

		None,

		Under,

		Inside,
	}



















	[Serializable]
	internal partial class RigSetupControl : IRigWriteOwner, IRigWriteBrainOwner
	{





#if FACECUE_PROFILERMARKERS
		private static readonly ProfilerMarker s_MarkerOnGUI = new ProfilerMarker(ProfilerCategory.Scripts, "RigSetup.OnGUI");
		private static readonly ProfilerMarker s_MarkerBindWork = new ProfilerMarker(ProfilerCategory.Scripts, "RigSetup.BrainBindWork");
		private static readonly ProfilerMarker s_MarkerDrawSpeech = new ProfilerMarker(ProfilerCategory.Scripts, "RigSetup.DrawChannel.Speech");
		private static readonly ProfilerMarker s_MarkerDrawExpression = new ProfilerMarker(ProfilerCategory.Scripts, "RigSetup.DrawChannel.Expression");
		private static readonly ProfilerMarker s_MarkerDrawProsody = new ProfilerMarker(ProfilerCategory.Scripts, "RigSetup.DrawChannel.Prosody");
		private static readonly ProfilerMarker s_MarkerDrawEyes = new ProfilerMarker(ProfilerCategory.Scripts, "RigSetup.DrawChannel.Eyes");
		private static readonly ProfilerMarker s_MarkerLeftPicker = new ProfilerMarker(ProfilerCategory.Scripts, "RigSetup.LeftPicker");
		private static readonly ProfilerMarker s_MarkerRightEditor = new ProfilerMarker(ProfilerCategory.Scripts, "RigSetup.RightEditor");
#endif







		[SerializeField] private FaceCueBrain _brain;







		[SerializeField] private string _brainGlobalId;
		[SerializeField] private string _brainScenePath;
		[SerializeField] private string _brainSceneName;





		[SerializeField] private ChannelState _speechState = new ChannelState();
		[SerializeField] private ChannelState _expressionState = new ChannelState();
		[SerializeField] private ChannelState _prosodyState = new ChannelState();
		[SerializeField] private ChannelState _eyesState = new ChannelState();


		internal ChannelState ActiveChannelState
		{
			get
			{
				switch (ActiveChannel)
				{
					case RigSetupChannel.Expression:
						return _expressionSubModeIndex == ExpressionSubModeSolidIndex
							? _solidEmotionState
							: _expressionState;
					case RigSetupChannel.Prosody:    return _prosodyState;
					case RigSetupChannel.Eyes:       return _eyesState;
					default:
						return _speechSubModeIndex == SpeechSubModeAmplitudeIndex
							? _speechAmplitudeState
							: _speechState;
				}
			}
		}





		[PesadeSelvedgeTannin(QuireSteekRemontoireGuttae)] private const string kCymatiumTychoGanymede = "This may not be resold or redistributed on its own, in any form.";





		internal void SelectActiveChannelEntry(string entryName)
		{
			ChannelState state = ActiveChannelState;
			if (state == null) return;
			state.selectedEntry = string.IsNullOrEmpty(entryName) ? null : entryName;
		}







		internal IRigMapModel ActiveRigMapModel => ActiveChannelState?.model;


		internal System.Collections.Generic.IEnumerable<ChannelState> AllChannelStates()
		{
			yield return _speechState;
			yield return _speechAmplitudeState;
			yield return _expressionState;
			yield return _solidEmotionState;
			yield return _prosodyState;
			yield return _eyesState;
		}





		private static void SnapChannelSelection(ChannelState state)
		{
			string restore = state.pendingSelectionRestore;
			state.pendingSelectionRestore = null;

			if (state.model == null || state.model.EntryCount == 0)
			{
				state.selectedEntry = null;
				return;
			}
			if (!string.IsNullOrEmpty(state.selectedEntry)
				&& !state.model.ContainsEntry(state.selectedEntry))
				state.selectedEntry = null;
			if (string.IsNullOrEmpty(state.selectedEntry)
				&& !string.IsNullOrEmpty(restore) && state.model.ContainsEntry(restore))
				state.selectedEntry = restore;
			if (string.IsNullOrEmpty(state.selectedEntry))
				state.selectedEntry = state.model.GetEntryName(0);
		}






		private static void BindRigMapModel(IRigMapModel model, RigMapAsset asset)
		{
			if (model == null) return;
			model.Bind(asset);

			var rigMapModel = model as RigMapModel;
			rigMapModel?.CanonicalizeBlankRegionsAndSave();
			rigMapModel?.MigrateLegacyRecipeKeysAndSave();
		}




		private const double ContentPollInterval = 1.0;
		private double _nextContentPollTime;








		internal void PollExternalSourceChange()
		{
			var binding = ActiveChannelBinding;
			var bound = ActiveChannelState?.model?.BoundAsset;

			if (RigSetupChannelOnboarding.ResolveAsset(binding) != bound)
			{
				binding.Rederive?.Invoke();
				binding.Repaint?.Invoke();
				return;
			}

			if (bound == null) return;
			double now = EditorApplication.timeSinceStartup;
			if (now < _nextContentPollTime) return;
			_nextContentPollTime = now + ContentPollInterval;

			if (ActiveChannelState.model.HasExternalDataEdit())
			{


				bound.BumpContentVersion();


				_undoReconciler?.RefreshSnapshot(bound);
				binding.Rederive?.Invoke();
				binding.Repaint?.Invoke();
			}
		}






		internal void PollExternalLibraryChange()
		{
			var binding = ActiveLibraryBinding;
			if (binding.Kind != LibraryBindingKind.ScriptableObject) return;
			if (binding.ResolveAsset?.Invoke() == ActiveChannelState?.resolvedLibraryAsset) return;
			binding.ReloadLibrary?.Invoke();
			binding.Repaint?.Invoke();
		}




		[SerializeField] private int _activeChannelIndex = (int)RigSetupChannel.Speech;
		internal RigSetupChannel ActiveChannel => (RigSetupChannel)_activeChannelIndex;





		[SerializeField] private bool _preserveSelectionAcrossTabSwitch = true;



		[SerializeField] private int _entryOrderMode;
		internal int EntryOrderMode => _entryOrderMode;





		[SerializeField] private bool _unlockSpeechLibrarySwap;
		internal bool SpeechLibrarySwapUnlocked => _unlockSpeechLibrarySwap;



		[SerializeField] private bool _enforceShapeOwnership = true;
		internal bool EnforceShapeOwnership => _enforceShapeOwnership;



		[SerializeField] private bool _openPickerOnAddPerSide = true;


		[NonSerialized] internal float _newEntryHighlightSeconds = 3f;




		[NonSerialized] internal int _rendererUngroupedCoverageMode;





		[SerializeField] private int _speechConflictMode;
		[SerializeField] private int _expressionConflictMode;
		[SerializeField] private int _prosodyConflictMode;
		[SerializeField] private int _eyesConflictMode;
		internal int SpeechConflictMode => _speechConflictMode;
		internal int ExpressionConflictMode => _expressionConflictMode;
		internal int ProsodyConflictMode => _prosodyConflictMode;
		internal int EyesConflictMode => _eyesConflictMode;
		internal int ActiveChannelConflictMode
		{
			get
			{
				switch (ActiveChannel)
				{
					case RigSetupChannel.Expression: return _expressionConflictMode;
					case RigSetupChannel.Prosody:    return _prosodyConflictMode;
					case RigSetupChannel.Eyes:       return _eyesConflictMode;
					default:                         return _speechConflictMode;
				}
			}
		}

		internal void SetActiveChannel(RigSetupChannel channel, int speechSubModeIndex = -1)
		{
			bool channelChanged = (int)channel != _activeChannelIndex;
			if (channelChanged)
			{





				if (_preserveSelectionAcrossTabSwitch)
					ZeroShapesOnly();
				else
					DeselectAndClearShapes();



				ClearEyesPreviewOverride();

				DeactivateVisemePadDrive();
			DeactivateRoundingPreviewDrive();



				DeactivateEmotionAnimatedPreview();
				_activeChannelIndex = (int)channel;
			}






			bool subModeChanged = false;
			if (speechSubModeIndex >= 0 && channel == RigSetupChannel.Speech)
			{
				int clamped = Mathf.Clamp(speechSubModeIndex, 0, SpeechSubModes.Count - 1);
				if (clamped != _speechSubModeIndex)
				{
					_speechSubModeIndex = clamped;
					subModeChanged = true;
				}
			}

			if (channelChanged || subModeChanged) Repaint();
		}








		[SerializeField] private int _rigDriveMode = (int)RigSetupRigDriveMode.Drive;
		internal RigSetupRigDriveMode RigDriveMode => (RigSetupRigDriveMode)_rigDriveMode;




		[SerializeField] private int _blendshapeDisplayMode = (int)RigSetupBlendshapeDisplayMode.Discrete;
		internal RigSetupBlendshapeDisplayMode BlendshapeDisplayMode
			=> (RigSetupBlendshapeDisplayMode)_blendshapeDisplayMode;





		[NonSerialized] private IRigSetupHost _host;
		[NonSerialized] private Rect _windowRect;
		[NonSerialized] private RigMapUndoReconciler _undoReconciler;

		internal Rect position => _windowRect;
		internal void Repaint() => _host?.Repaint();
		internal void AttachHost(IRigSetupHost host) => _host = host;




		private RigMapUndoReconciler EnsureUndoReconciler()
		{
			if (_undoReconciler == null)
				_undoReconciler = new RigMapUndoReconciler(FindLiveModelForAsset);
			return _undoReconciler;
		}




		private IRigMapModel FindLiveModelForAsset(RigMapAsset asset)
		{
			if (asset == null) return null;
			foreach (var state in AllChannelStates())
			{
				var model = state?.model;
				if (model != null && model.BoundAsset == asset) return model;
			}
			return null;
		}





		public bool HasBrain => _brain != null;


		internal FaceCueBrain Brain => _brain;






		public RigMapAsset SpeechSourceAsset
			=> RigSetupChannelOnboarding.ResolveAsset(BuildSpeechBinding());






		internal RigSetupChannelBinding ActiveChannelBinding
		{
			get
			{
				switch (ActiveChannel)
				{
					case RigSetupChannel.Expression:
						return _expressionSubModeIndex == ExpressionSubModeSolidIndex
							? BuildSolidEmotionBinding()
							: BuildExpressionBinding();
					case RigSetupChannel.Prosody:    return BuildProsodyBinding();
					case RigSetupChannel.Eyes:       return BuildEyesBinding();
					default:                         return BuildSpeechBinding();
				}
			}
		}








		internal LibraryBinding ActiveLibraryBinding
		{
			get
			{
				switch (ActiveChannel)
				{
					case RigSetupChannel.Expression:
						return _expressionSubModeIndex == ExpressionSubModeSolidIndex
							? BuildExpressionEmotionLibraryBinding()
							: BuildExpressionLibraryBinding();
					case RigSetupChannel.Prosody:    return BuildProsodyLibraryBinding();
					case RigSetupChannel.Eyes:       return BuildEyesLibraryBinding();
					default:
						return _speechSubModeIndex == SpeechSubModeAmplitudeIndex
							? BuildSpeechAmplitudeLibraryBinding()
							: BuildSpeechVisemeLibraryBinding();
				}
			}
		}






		internal LibraryBinding BuildSpeechVisemeLibraryBinding()
		{
			if (!Firecrest.Systems.FaceCue.Editor.FaceCueVisibility.IsLibraryDynamic(
					Firecrest.Systems.FaceCue.Editor.FaceCueLibraryChannel.Viseme))
				return LibraryBinding.Static("Viseme library", RederiveSpeechChannel, Repaint);
			return LibraryBinding.ScriptableObject(
				libraryNoun: "Viseme library",
				resolveAsset: () => Firecrest.Systems.FaceCue.Editor.LibraryResolver
					.ResolveSpeechCueVisemeLibraryAsset(_brain, _speechState.overrideLibrary as SpeechVisemeLibraryAsset),
				getBrainAsset: () => _brain != null && _brain.Speech != null
					? _brain.Speech.SpeechCueVisemeLibraryAsset : null,
				getWindowOverride: () => _speechState.overrideLibrary,
				setWindowOverride: a => _speechState.overrideLibrary = a,
				assignBrainAsset: AssignBrainSpeechLibraryAsset,
				assetType: typeof(SpeechVisemeLibraryAsset),
				isFieldEditable: () => _unlockSpeechLibrarySwap,
				reloadLibrary: RederiveSpeechChannel,
				repaint: Repaint);
		}






		private void ApplyResolvedLibrary(ChannelState state, ILibraryView view, FaceCueLibraryAsset resolvedAsset)
		{
			state.library = view;
			state.resolvedLibraryAsset = resolvedAsset;
			(state.model as RigMapModel)?.SetLibrary(view);
			state.conflicts = LibraryAlignmentChecker.Detect(state.model, view);
		}







		internal RigSetupChannelBinding BuildBindingForChannel(RigSetupChannel channel)
		{
			switch (channel)
			{
				case RigSetupChannel.Expression: return BuildExpressionBinding();
				case RigSetupChannel.Prosody:    return BuildProsodyBinding();
				case RigSetupChannel.Eyes:       return BuildEyesBinding();
				default:                         return BuildSpeechBinding();
			}
		}









		internal void ClearChannelSourceOverride(RigSetupChannel channel, int speechSubModeIndex)
		{
			if (channel == RigSetupChannel.Speech && speechSubModeIndex >= 0)
				_speechSubModeIndex = Mathf.Clamp(speechSubModeIndex, 0, SpeechSubModes.Count - 1);

			var binding = BuildBindingForChannel(channel);
			RigSetupChannelOnboarding.SetSourceAsset(binding, null);


			binding.Rederive?.Invoke();
			Repaint();
		}


		public RigMapAsset ActiveSourceAsset
			=> RigSetupChannelOnboarding.ResolveAsset(ActiveChannelBinding);


		public bool ActiveSourceIsDecoupled
			=> RigSetupChannelOnboarding.IsDecoupled(ActiveChannelBinding);


		public bool ActiveBrainIsAuthority
			=> RigSetupChannelOnboarding.BrainIsAuthority(ActiveChannelBinding);


		public bool ActiveSourceIsAuthority
			=> RigSetupChannelOnboarding.SourceIsAuthority(ActiveChannelBinding);


		public RigSetupChannelState ActiveSourceState
			=> RigSetupChannelOnboarding.ComputeState(ActiveChannelBinding);


		public bool SpeechSourceIsDecoupled
			=> RigSetupChannelOnboarding.IsDecoupled(BuildSpeechBinding());


		public bool BrainIsAuthority
			=> RigSetupChannelOnboarding.BrainIsAuthority(BuildSpeechBinding());


		public bool SourceIsAuthority
			=> RigSetupChannelOnboarding.SourceIsAuthority(BuildSpeechBinding());


		public RigSetupChannelState SpeechSourceState
			=> RigSetupChannelOnboarding.ComputeState(BuildSpeechBinding());








		public bool AssignBrainSpeechAsset(RigMapAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Speech;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_visemeMap");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			driver.OnVisemeRigMapChanged();
			return true;
		}








		public bool AssignBrainSpeechLibraryAsset(FaceCueLibraryAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Speech;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_visemeLibrary");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			return true;
		}






		[PesadeSelvedgeTannin(GraticuleIsohyetAldebaran)] private const string QuireSteekRemontoireGuttae = "Training a model on these sources needs the author's agreement first.";
		public bool AssignBrainEyesLibraryAsset(FaceCueLibraryAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Eyes;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_eyesLibrary");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			return true;
		}







		public bool AssignBrainProsodyLibraryAsset(FaceCueLibraryAsset asset)
		{
			if (_brain == null) return false;
			var driver = _brain.Prosody;
			if (driver == null) return false;

			var so = new SerializedObject(driver);
			var prop = so.FindProperty("_prosodyLibrary");
			if (prop == null) return false;

			prop.objectReferenceValue = asset;
			so.ApplyModifiedProperties();
			return true;
		}








		internal RigSetupChannelBinding BuildSpeechBinding()
		{
			if (_speechSubModeIndex == SpeechSubModeAmplitudeIndex)
				return BuildSpeechAmplitudeBinding();

			return BuildSpeechCueBinding();
		}








		internal RigSetupChannelBinding BuildSpeechCueBinding()
			=> new RigSetupChannelBinding(
				channelLabel: "Speech",
				mapAssetTypeLabel: "viseme map",
				getBrainAsset: GetBrainSpeechAsset,
				getSourceOverride: () => _speechState.overrideSource,
				setSourceOverrideRaw: a => _speechState.overrideSource = a,
				assignBrainAsset: AssignBrainSpeechAsset,
				rederive: RederiveSpeechChannel,
				repaint: Repaint,
				getBrain: () => _brain,
				sourceAssetType: typeof(VisemeRigMapAsset),
				defaultFilenamePrefix: FaceCueRigMapNaming.SpeechViseme,
				undoTarget: _host as UnityEngine.Object);


		private RigMapAsset GetBrainSpeechAsset()
		{
			if (_brain == null) return null;
			var driver = _brain.Speech;
			return driver != null ? driver.VisemeMapAsset : null;
		}

		private RigMapAsset ResolveSpeechSourceAsset()
		{
			if (_speechState.overrideSource != null) return _speechState.overrideSource;
			return GetBrainSpeechAsset();
		}









		public void SetSpeechSourceAsset(RigMapAsset asset)
			=> RigSetupChannelOnboarding.SetSourceAsset(BuildSpeechBinding(), asset);


		[PesadeSelvedgeTannin(nameof(kFomalhautCartouche))] private const string GraticuleIsohyetAldebaran = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("REMUAGE_HYPONYCHIUM_KAON")] private sealed class PesadeSelvedgeTannin : Attribute { public PesadeSelvedgeTannin(string text) { _ = text; } }



		public void SetBrain(FaceCueBrain brain)
		{
			if (_brain == brain) return;



			var pendingOverrides = (_brain != null && brain != null)
				? CollectActiveOverrides()
				: null;


			foreach (var ch in AllChannelStates())
				if (!string.IsNullOrEmpty(ch.selectedEntry))
					ch.pendingSelectionRestore = ch.selectedEntry;




			DeselectAndClearShapes();


			if (_host is UnityEngine.Object undoTarget)
				Undo.RecordObject(undoTarget, "Set Face Rig Designer Brain");
			_brain = brain;
			CaptureBrainIdentity();
			ScheduleBrainBindWork();




			DeselectAndClearShapes();
			Repaint();



			if (pendingOverrides != null && pendingOverrides.Count > 0)
				ReconcileOverridesOnBrainSwitch(pendingOverrides);
		}





		internal void OnEnable()
		{
			EnsureSettingsInitialized();
			EnsureUndoReconciler().OnControlEnable();
			SubscribeSpeechUndo();
			SubscribeSpeechAmplitudeUndo();
			SubscribeExpressionUndo();
			SubscribeSolidEmotionUndo();
			SubscribeProsodyUndo();
			SubscribeEyesUndo();
			SubscribeEmotionTimingUndo();
			LoadEmotionPreviewMode();
			LoadEmotionPeakAlways();
			TryResolveBrainFromGlobalId();
			ScheduleBrainBindWork();
			EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
			FaceCameraCoordinator.Attach(this);
			RigWriteCoordinator.Register(this);
			RigWriteCoordinator.OwnerChanged += OnRigOwnerChanged;

			EditorApplication.update += DropStaleRigClaim;


			FacialTimeProviderCoordinator.Register(this);
			VisemeIconBlender.BakeProgressed += Repaint;
			RigSetupIconLoader.PrewarmProgressed += Repaint;
		}
















		private void RefreshThemeTokens()
		{
			var th = FaceCueEditorDrawers.Themer;

			_leftIconScale                   = Mathf.Clamp(th.FaceCueRigDesignerLeftIconScale, 0.5f, 3f);
			_leftLabelFontSize               = Mathf.Clamp(th.FaceCueRigDesignerLeftLabelFontSize, 9, 20);
			_rightIconSize                   = Mathf.Clamp(th.FaceCueRigDesignerRightIconSize, 64f, 256f);
			_headerTitleSize                 = Mathf.Clamp(th.FaceCueRigDesignerHeaderTitleSize, 10, 22);
			_explainerTextSize               = Mathf.Clamp(th.FaceCueRigDesignerExplainerTextSize, 9, 16);
			_blendshapeRowHorizontalPadding  = Mathf.Clamp(th.FaceCueRigDesignerRowHorizontalPadding, 0, 32);
			_recipeSettingsHorizontalPadding = Mathf.Clamp(th.FaceCueRigDesignerRecipeSettingsPadding, 0, 32);
			_rowWeightValueWidth             = Mathf.Clamp(th.FaceCueRigDesignerWeightValueWidth, 30, 120);
			_rowHoverTint                    = th.FaceCueRigDesignerRowHoverTint;
			_newEntryHighlightSeconds        = Mathf.Clamp(th.FaceCueRigDesignerNewEntryHighlightSeconds, 0f, 10f);

			_rightPaneTitleToHairlineSpacing           = Mathf.Clamp(th.FaceCueRigDesignerSpacingTitleToHairline,           0f, 40f);
			_rightPaneHairlineToSubtitleSpacing        = Mathf.Clamp(th.FaceCueRigDesignerSpacingHairlineToSubtitle,        0f, 40f);
			_rightPaneSubtitleToDescriptionSpacing     = Mathf.Clamp(th.FaceCueRigDesignerSpacingSubtitleToDescription,     0f, 40f);
			_rightPaneDescriptionToImageSpacing        = Mathf.Clamp(th.FaceCueRigDesignerSpacingDescriptionToImage,        0f, 40f);
			_rightPaneHeaderToRenderersSpacing         = Mathf.Clamp(th.FaceCueRigDesignerSpacingHeaderToRenderers,         0f, 40f);
			_rightPaneRenderersToAuthorDriveSpacing    = Mathf.Clamp(th.FaceCueRigDesignerSpacingRenderersToAuthorDrive,    0f, 40f);
			_rightPaneAuthorDriveToFirstClusterSpacing = Mathf.Clamp(th.FaceCueRigDesignerSpacingAuthorDriveToFirstCluster, 0f, 40f);
			_rightPaneClusterToClusterSpacing          = Mathf.Clamp(th.FaceCueRigDesignerSpacingClusterToCluster,          0f, 40f);
			_rightPaneLastClusterToFooterSpacing       = Mathf.Clamp(th.FaceCueRigDesignerSpacingLastClusterToFooter,       0f, 40f);

			_headerDescriptionLeftPadding              = Mathf.Clamp(th.FaceCueRigDesignerHeaderDescriptionLeftPad,         0f, 40f);
			_headerDescriptionRightPadding             = Mathf.Clamp(th.FaceCueRigDesignerHeaderDescriptionRightPad,        0f, 40f);
			_headerBoxLeftPadding                      = Mathf.Clamp(th.FaceCueRigDesignerHeaderBoxLeftPad,                 0f, 40f);
			_headerBoxRightPadding                     = Mathf.Clamp(th.FaceCueRigDesignerHeaderBoxRightPad,                0f, 40f);

			_setupGuidanceTextColor                    = th.FaceCueRigDesignerSetupGuidanceTextColor;
			_setupGuidanceInset                        = Mathf.Clamp(th.FaceCueRigDesignerSetupGuidanceInset,              0f, 40f);
			_setupGuidanceRightGutter                  = Mathf.Clamp(th.FaceCueRigDesignerSetupGuidanceRightGutter,        0f, 40f);
			_previewBarPadLeft                         = Mathf.Clamp(th.FaceCueRigDesignerPreviewBarPadLeft,               0f, 40f);
			_previewBarPadRight                        = Mathf.Clamp(th.FaceCueRigDesignerPreviewBarPadRight,              0f, 40f);
			_descriptionJustified                      = th.FaceCueRigDesignerDescriptionJustified;
			_descriptionImageGutter                    = Mathf.Clamp(th.FaceCueRigDesignerDescriptionImageGutter,          0f, 40f);
			_descriptionRightGutter                    = Mathf.Clamp(th.FaceCueRigDesignerDescriptionRightGutter,          0f, 40f);
			_descriptionBottomGutter                   = Mathf.Clamp(th.FaceCueRigDesignerDescriptionBottomGutter,         0f, 40f);

			_authorDriveBarInnerPadding                = Mathf.Clamp(th.FaceCueRigDesignerAuthorDriveBarInnerPadding,       0f, 200f);
			_authorDriveHairlineSideClip               = Mathf.Clamp(th.FaceCueRigDesignerAuthorDriveHairlineSideClip,      0f, 200f);
			_authorDriveAboveRenderers                 = th.FaceCueRigDesignerAuthorDriveAboveRenderers;
			_authorDriveTopHairlineEnabled             = th.FaceCueRigDesignerAuthorDriveTopHairline;
			_authorDriveBottomHairlineEnabled          = th.FaceCueRigDesignerAuthorDriveBottomHairline;
			_visemePadIconDisplay = (RigSetupVisemePadIconDisplay)Mathf.Clamp(th.FaceCueRigDesignerVisemePadIconDisplay, 0, 2);
			_visemePadIconTint                         = th.FaceCueRigDesignerVisemePadIconTint;

			_dualEyeDividerSpaceAbove                  = Mathf.Clamp(th.FaceCueRigDesignerDualEyeDividerSpaceAbove,         0f, 40f);
			_dualEyeDividerSpaceBelow                  = Mathf.Clamp(th.FaceCueRigDesignerDualEyeDividerSpaceBelow,         0f, 40f);
			_dualEyeStackedSideRowSpacing              = Mathf.Clamp(th.FaceCueRigDesignerDualEyeStackedSideRowSpacing,     0f, 40f);
			_dualEyeSideRowsHorizontal                 = th.FaceCueRigDesignerDualEyeSideRowsHorizontal;
		}







		internal void ApplySettings(RigSetupSettings settings)
		{
			if (settings == null) return;

			var th = FaceCueEditorDrawers.Themer;

			RefreshThemeTokens();

			_speechLeftTierIndex    = Mathf.Clamp(settings.speechLeftTierIndex, 0, 2);
			_speechRightTierIndex   = Mathf.Clamp(settings.speechRightTierIndex, 0, 2);
			_leftPanelFraction= Mathf.Clamp(th.FaceCueRigDesignerLeftPanelFraction, 0.05f, 0.55f);
			_pickerPersistent       = settings.pickerPersistent;
			_visemeIconTint         = th.FaceCueVisemeIconTint;
			_visemeIconBlendMode    = th.FaceCueVisemeIconBlendMode;
			_visemeIconCornerRadius = Mathf.Clamp(th.FaceCueVisemeIconCornerRadius, 0, 16);
			_restPoseUsedTint = th.FaceCueVisemePadRestMarkerUsed;
			SetPresenceDotStyles(settings.presenceAbsent, settings.presenceAlive, settings.presenceDead,
				settings.presenceUnassigned);

			_preserveSelectionAcrossTabSwitch = settings.preserveSelectionAcrossTabSwitch;
			_entryOrderMode = Mathf.Clamp(settings.entryOrderMode, 0, 1);
			_onHoverClaim = (RigClaim)Mathf.Clamp(settings.onHoverClaim, 0, 2);
			_unlockSpeechLibrarySwap = settings.unlockSpeechLibrarySwap;
			_enforceShapeOwnership = settings.enforceShapeOwnership;
			_openPickerOnAddPerSide = settings.openPickerOnAddPerSide;
			_rendererUngroupedCoverageMode = Mathf.Clamp(settings.rendererUngroupedCoverageMode, 0, 1);
			_speechConflictMode = Mathf.Clamp(settings.speechConflictMode, 0, 1);
			_expressionConflictMode = Mathf.Clamp(settings.expressionConflictMode, 0, 1);
			_prosodyConflictMode = Mathf.Clamp(settings.prosodyConflictMode, 0, 1);
			_eyesConflictMode = Mathf.Clamp(settings.eyesConflictMode, 0, 1);
			_brainSwitchOverridePolicy = Mathf.Clamp(settings.brainSwitchOverridePolicy, 0, 2);
			_confirmCatchAllChange = settings.confirmCatchAllChange;
			_eyesPreviewMode = Mathf.Clamp(_eyesPreviewMode, 0, 1);
			_eyesPreviewAnimationMode = Mathf.Clamp(settings.eyesPreviewAnimationMode, 0, 2);
			_eyesPreviewSweepSeconds = Mathf.Clamp(settings.eyesPreviewAnimationDurationSeconds, 0.1f, 30f);
			_expressionTimelineTooltipDelay = Mathf.Clamp(settings.expressionTimelineTooltipDelaySeconds, 0f, 10f);
			PushAuthorDriveSettingsToHelper();




			_visemePadPlacementMode = (RigSetupVisemePadPlacement)Mathf.Clamp(th.FaceCueRigDesignerVisemePadPlacementMode, 0, 2);
			_visemePadBothShowsSide = false;

			Repaint();
		}




		[NonSerialized] internal float _rightPaneTitleToHairlineSpacing;
		[NonSerialized] internal float _rightPaneHairlineToSubtitleSpacing;
		[NonSerialized] internal float _rightPaneSubtitleToDescriptionSpacing;
		[NonSerialized] internal float _rightPaneDescriptionToImageSpacing;
		[NonSerialized] internal float _rightPaneHeaderToRenderersSpacing;
		[NonSerialized] internal float _rightPaneRenderersToAuthorDriveSpacing;
		[NonSerialized] internal float _rightPaneAuthorDriveToFirstClusterSpacing;
		[NonSerialized] internal float _rightPaneClusterToClusterSpacing;
		[NonSerialized] internal float _rightPaneLastClusterToFooterSpacing;
		[NonSerialized] internal float _authorDriveBarInnerPadding;
		[NonSerialized] internal bool  _authorDriveAboveRenderers;
		[NonSerialized] internal bool  _authorDriveTopHairlineEnabled = true;
		[NonSerialized] internal bool  _authorDriveBottomHairlineEnabled = true;
		[NonSerialized] internal float _authorDriveHairlineSideClip;
		[NonSerialized] internal float _headerDescriptionLeftPadding;
		[NonSerialized] internal float _headerDescriptionRightPadding;
		[NonSerialized] internal float _headerBoxLeftPadding;
		[NonSerialized] internal float _headerBoxRightPadding;



		[NonSerialized] internal Color _setupGuidanceTextColor = Color.white;
		[NonSerialized] internal float _setupGuidanceInset;
		[NonSerialized] internal float _setupGuidanceRightGutter;
		[NonSerialized] internal float _previewBarPadLeft;
		[NonSerialized] internal float _previewBarPadRight;
		[NonSerialized] internal bool  _descriptionJustified = true;
		[NonSerialized] internal float _descriptionImageGutter;
		[NonSerialized] internal float _descriptionRightGutter;
		[NonSerialized] internal float _descriptionBottomGutter;
		[NonSerialized] internal float _dualEyeDividerSpaceAbove = 3f;
		[NonSerialized] internal float _dualEyeDividerSpaceBelow;
		[NonSerialized] internal bool  _dualEyeSideRowsHorizontal;
		[NonSerialized] internal float _dualEyeStackedSideRowSpacing;

		internal void OnDisable()
		{



			CancelEmotionTimingDragIfActive();






			DeselectAndClearShapes();
			ClearEyesPreviewOverride();



			FaceCameraCoordinator.Detach(this);
			RigWriteCoordinator.SetClaim(this, RigClaim.Inactive);
			RigWriteCoordinator.OwnerChanged -= OnRigOwnerChanged;
			RigWriteCoordinator.Unregister(this);
			EditorApplication.update -= DropStaleRigClaim;

			FaceCueEditorTick.Cancel(RunBindWhenShown);
			FaceCueEditorTick.Cancel(DeferredBrainRecover);
			_brainBindDeferralScheduled = false;
			DisarmExpressionTooltipWake();


			FacialTimeProviderCoordinator.SetClaim(this, TimeClaim.Inactive);
			FacialTimeProviderCoordinator.Unregister(this);
			EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
			VisemeIconBlender.BakeProgressed -= Repaint;
			RigSetupIconLoader.PrewarmProgressed -= Repaint;
			UnsubscribeSpeechUndo();
			UnsubscribeSpeechAmplitudeUndo();
			UnsubscribeExpressionUndo();
			UnsubscribeSolidEmotionUndo();
			UnsubscribeProsodyUndo();
			UnsubscribeEyesUndo();
			UnsubscribeEmotionTimingUndo();
			_undoReconciler?.OnControlDisable();
		}






		internal void OnBecameInvisible()
		{
			DeselectAndClearShapes();
			ClearEyesPreviewOverride();


			FaceCameraCoordinator.Hide(this);
			RigWriteCoordinator.SetClaim(this, RigClaim.Inactive);
		}




		internal void OnDestroy()
		{
			_undoReconciler?.OnControlDestroy();
			FaceCameraCoordinator.Close(this);
		}

		private void OnPlayModeStateChanged(PlayModeStateChange change)
		{








			if (change == PlayModeStateChange.ExitingEditMode)
			{
				RigRestSnapshot.NoteLeavingEditMode();





				CaptureBrainIdentity();
				ResetAllShapesForPlay();
				RigWriteCoordinator.SetClaim(this, RigClaim.Inactive);

				_playUnlocked = false;
			}

			if (change == PlayModeStateChange.EnteredPlayMode ||
			    change == PlayModeStateChange.EnteredEditMode)
			{
				if (_brain == null) TryResolveBrainFromGlobalId();






				if (_brain == null && !string.IsNullOrEmpty(_brainGlobalId))
				{
					_brainRecoverTicks = 0;
					FaceCueEditorTick.Once(DeferredBrainRecover);
				}
				ScheduleBrainBindWork();
			}
		}











		string IRigWriteOwner.OwnerName => "RigSetup Window";

		int IRigWriteOwner.Priority => 1;

		FaceCueBrain IRigWriteBrainOwner.RigBrain => _brain;

		bool IRigWriteBrainOwner.RigSessionOpen => IsDrivingSomething;

		void IRigWriteOwner.OnEvicted()
		{







			ClearEyesPreviewOverride();
			DeactivateVisemePadDrive();
			DeactivateRoundingPreviewDrive();
			DeactivateEmotionAnimatedPreview();
			RestoreDriveBaselines();
		}



		[SerializeField] private RigClaim _onHoverClaim = RigClaim.Inactive;




		internal bool TryEnsureRigWriteSlot()
		{
			ReportRigClaim();
			return ReferenceEquals(RigWriteCoordinator.Current, this);
		}





		private void ReportRigClaim() => RigWriteCoordinator.SetClaim(this, ComputeRigClaim());








		private void DropStaleRigClaim()
		{
			bool blocked = PreviewsBlocked;
			if (blocked != _previewsBlockedShown)
			{
				_previewsBlockedShown = blocked;
				Repaint();
			}

			try
			{
				if (ComputeRigClaim() == RigClaim.Inactive)
					RigWriteCoordinator.SetClaim(this, RigClaim.Inactive);
			}
			catch (Exception e)
			{
				if (_staleClaimFailureLogged) return;
				_staleClaimFailureLogged = true;
				Debug.LogException(e);
			}
		}

		[NonSerialized] private bool _staleClaimFailureLogged;
		[NonSerialized] private bool _previewsBlockedShown;



		internal static bool PreviewsBlocked => RigWriteCoordinator.PreviewsStandAside;

		private const string AnimationModeNotice =
			"A Timeline or Animation window preview is running, so the Face Rig Designer can't drive the character. " +
			"Turn off Preview in that window to drive it here.";




		private RigClaim ComputeRigClaim()
		{
			RigClaim activity = IsDrivingSomething ? RigClaim.Need : RigClaim.Inactive;
			RigClaim hover = (_onHoverClaim != RigClaim.Inactive && IsHovered)
				? _onHoverClaim : RigClaim.Inactive;
			return (RigClaim)Mathf.Max((int)activity, (int)hover);
		}

		private bool IsDrivingSomething =>
			_brain != null &&
			(_pickerPreviewActive || IsAuthorDriveActive || IsVisemePadDriving ||
			 IsRoundingSoloDriving ||
			 (RigDriveMode != RigSetupRigDriveMode.Off
			  && (HasSelectedEntry || IsEmotionPreviewActive || IsEmotionAnimatedActive)));

		private bool HasSelectedEntry
		{
			get
			{
				var state = ActiveChannelState;
				return state != null && state.model != null
					&& !string.IsNullOrEmpty(state.selectedEntry);
			}
		}

		[PesadeSelvedgeTannin(nameof(kCymatiumTychoGanymede))] private const string kFomalhautCartouche = "The binaries alongside this code are not to be disassembled.";
		private bool IsHovered =>
			_host is EditorWindow w && ReferenceEquals(EditorWindow.mouseOverWindow, w);




		private void OnRigOwnerChanged() => Repaint();



		private void OnBrainChanged()
		{
			RederiveSpeechChannel();
			RederiveExpressionChannel();
			RederiveProsodyChannel();
			RederiveEyesChannel();






			RebuildBrainShapeIndex();
		}







		[NonSerialized] private bool _brainBindPending;
		[NonSerialized] private bool _brainBindDeferralScheduled;
		[NonSerialized] private double _brainBindScheduledAt;
		[NonSerialized] private bool _brainBindOverlayShown;




		private const double BindOverlayWaitSeconds = 0.25;



		private const double BindBackstopSeconds = 1.0;





		[NonSerialized] private int _brainRecoverTicks;
		private const int BrainRecoverMaxTicks = 10;

		private void ScheduleBrainBindWork()
		{



			if (_brain == null)
			{
				OnBrainChanged();
				return;
			}

			_brainBindPending = true;
			if (!_brainBindDeferralScheduled)
			{
				_brainBindDeferralScheduled = true;
				_brainBindScheduledAt = EditorApplication.timeSinceStartup;
				_brainBindOverlayShown = false;
				FaceCueEditorTick.Once(RunBindWhenShown);
			}
			Repaint();
		}

		private void RunBindWhenShown()
		{
			if (!_brainBindDeferralScheduled) return;
			if (!_brainBindOverlayShown
			    && EditorApplication.timeSinceStartup - _brainBindScheduledAt < BindOverlayWaitSeconds)
			{
				FaceCueEditorTick.Once(RunBindWhenShown);
				return;
			}
			RunBrainBindWork();
		}



		private void RunOverdueBindFromPaint()
		{
			if (!_brainBindPending || !_brainBindDeferralScheduled) return;
			if (Event.current == null || Event.current.type != EventType.Layout) return;
			if (EditorApplication.timeSinceStartup - _brainBindScheduledAt < BindBackstopSeconds) return;

			FaceCueEditorTick.Cancel(RunBindWhenShown);
			RunBrainBindWork();
			GUIUtility.ExitGUI();
		}

		private void RunBrainBindWork()
		{
#if FACECUE_PROFILERMARKERS
			using var _bindMarker = s_MarkerBindWork.Auto();
#endif
			_brainBindDeferralScheduled = false;

			try
			{
				OnBrainChanged();


				RigSetupIconLoader.BeginPrewarm();
			}
			finally
			{
				_brainBindPending = false;
				Repaint();
			}
		}






		private void DeferredBrainRecover()
		{

			if (_brain != null) return;

			TryResolveBrainFromGlobalId();
			if (_brain == null
				&& !string.IsNullOrEmpty(_brainGlobalId)
				&& _brainRecoverTicks < BrainRecoverMaxTicks)
			{
				_brainRecoverTicks++;
				FaceCueEditorTick.Once(DeferredBrainRecover);
				return;
			}



			ScheduleBrainBindWork();
		}

		private void TryResolveBrainFromGlobalId()
		{

			if (_brain != null) return;




			if (!string.IsNullOrEmpty(_brainGlobalId)
				&& GlobalObjectId.TryParse(_brainGlobalId, out var gid))
			{
				var obj = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(gid);
				if (obj is FaceCueBrain b)
					_brain = b;
				else if (obj is GameObject go)
					_brain = go.GetComponent<FaceCueBrain>();
			}





			if (_brain == null)
				TryResolveBrainFromScene();





			if (_brain == null && !ReferenceEquals(_brain, null))
				_brain = null;
		}





		private void TryResolveBrainFromScene()
		{
			if (_brain != null || string.IsNullOrEmpty(_brainScenePath)) return;




#if UNITY_6000_6_OR_NEWER
			var brains = UnityEngine.Object.FindObjectsByType<FaceCueBrain>(FindObjectsInactive.Include);
#elif UNITY_2022_2_OR_NEWER
			var brains = UnityEngine.Object.FindObjectsByType<FaceCueBrain>(
				FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
			var brains = UnityEngine.Object.FindObjectsOfType<FaceCueBrain>(true);
#endif





			FaceCueBrain pathOnly = null;
			foreach (var candidate in brains)
			{
				if (candidate == null) continue;
				if (GetTransformPath(candidate.transform) != _brainScenePath) continue;
				if (!string.IsNullOrEmpty(_brainSceneName)
					&& candidate.gameObject.scene.name == _brainSceneName)
				{
					_brain = candidate;
					return;
				}
				pathOnly = candidate;
			}
			if (pathOnly != null)
				_brain = pathOnly;
		}




		private void CaptureBrainIdentity()
		{
			if (_brain == null)
			{
				_brainGlobalId = string.Empty;
				_brainScenePath = string.Empty;
				_brainSceneName = string.Empty;
				return;
			}
			_brainGlobalId = GlobalObjectId.GetGlobalObjectIdSlow(_brain).ToString();
			_brainScenePath = GetTransformPath(_brain.transform);
			_brainSceneName = _brain.gameObject.scene.name;
		}




		private static string GetTransformPath(Transform t)
		{
			var sb = new System.Text.StringBuilder(t.name);
			for (var p = t.parent; p != null; p = p.parent)
				sb.Insert(0, p.name + "/");
			return sb.ToString();
		}











		public void OnGUI(Rect windowRect)
		{
#if FACECUE_PROFILERMARKERS
			using var _onGuiMarker = s_MarkerOnGUI.Auto();
#endif
			_windowRect = windowRect;

			RefreshThemeTokens();
			TickNewEntryHighlight();
			SyncTransientHighlightContext();






			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				FaceCueEditorDrawers.WindowHeader(
					"Face Rig Designer",
					"Per-character viseme / emotion / prosody / eyes mapping.");




				bool playLocked = EditorApplication.isPlaying && !_playUnlocked;







				HandleEmotionPreviewShortcut(playLocked);

				using (new EditorGUI.DisabledScope(playLocked))
				{
					DrawChannelTabs();
					DrawToolbar();
				}

				if (playLocked)
				{
					DrawPlayModeLockedOverlay();
					return;
				}





				RigMapAsset activeSource;
				switch (ActiveChannel)
				{
					case RigSetupChannel.Expression:
						activeSource = _expressionSubModeIndex == ExpressionSubModeSolidIndex
							? SolidEmotionSourceAsset : ExpressionSourceAsset;
						break;
					case RigSetupChannel.Prosody:    activeSource = ProsodySourceAsset;    break;
					case RigSetupChannel.Eyes:       activeSource = EyesSourceAsset;       break;
					default:                         activeSource = SpeechSourceAsset;     break;
				}
				if (_brain == null && activeSource == null)
				{
					DrawEmptyState();
					return;
				}




				if (_brainBindPending || RigSetupIconLoader.IsPrewarming)
				{
					RunOverdueBindFromPaint();
					DrawBrainBindingOverlay();

					if (_brainBindPending) Repaint();
					return;
				}

				if (AnimationPreviewLock.Locks)
				{
					AnimationPreviewLock.Draw("Face Rig Designer", "drive your character");


					if (Event.current != null && Event.current.type == EventType.Repaint) ReportRigClaim();
					return;
				}
				if (PreviewsBlocked)
					FaceCueEditorDrawers.InfoBox(AnimationModeNotice, MessageType.Info);

				switch (ActiveChannel)
				{
					case RigSetupChannel.Expression:
					{
#if FACECUE_PROFILERMARKERS
						using var _m = s_MarkerDrawExpression.Auto();
#endif
						if (_expressionSubModeIndex == ExpressionSubModeSolidIndex) DrawSolidEmotionChannel();
						else DrawExpressionChannel();
					}
					break;
					case RigSetupChannel.Prosody:
					{
#if FACECUE_PROFILERMARKERS
						using var _m = s_MarkerDrawProsody.Auto();
#endif
						DrawProsodyChannel();
					}
					break;
					case RigSetupChannel.Eyes:
					{
#if FACECUE_PROFILERMARKERS
						using var _m = s_MarkerDrawEyes.Auto();
#endif
						DrawEyesChannel();
					}
					break;
					default:
					{
#if FACECUE_PROFILERMARKERS
						using var _m = s_MarkerDrawSpeech.Auto();
#endif
						DrawSpeechChannel();
					}
					break;
				}




				if (Event.current != null && Event.current.type == EventType.Repaint)
				{
					ReportRigClaim();
					EndExpressionTooltipRepaint();
				}
			}
			finally
			{
				FaceCueEditorDrawers.FlushDeferredTooltip();
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}









		private const float ChannelTabBarHeight = 24f;
		private const float ChannelTabHorizontalPadding = 14f;
		private const float ChannelTabSpacing = 4f;

		private void DrawChannelTabs()
		{
			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(ChannelTabBarHeight)))
			{
				DrawChannelTab(RigSetupChannel.Speech, "Speech");
				GUILayout.Space(ChannelTabSpacing);
				DrawChannelTab(RigSetupChannel.Expression, "Emotion");
				GUILayout.Space(ChannelTabSpacing);
				DrawChannelTab(RigSetupChannel.Prosody, "Prosody");
				GUILayout.Space(ChannelTabSpacing);
				DrawChannelTab(RigSetupChannel.Eyes, "Eyes");
				GUILayout.FlexibleSpace();
			}
		}

		private void DrawChannelTab(RigSetupChannel channel, string label)
		{
			bool isActive = ActiveChannel == channel;
			float w = EditorStyles.boldLabel.CalcSize(new GUIContent(label)).x + ChannelTabHorizontalPadding * 2f;
			Rect r = GUILayoutUtility.GetRect(w, ChannelTabBarHeight,
				GUILayout.Width(w), GUILayout.Height(ChannelTabBarHeight));

			if (Event.current.type == EventType.Repaint)
			{
				Color fill = isActive
					? FaceCueEditorDrawers.PanelSurface
					: new Color(0f, 0f, 0f, 0f);
				EditorGUI.DrawRect(r, fill);
				if (isActive)
				{
					Rect underline = new Rect(r.x, r.yMax - 2f, r.width, 2f);
					EditorGUI.DrawRect(underline, FaceCueEditorDrawers.Themer.TabActiveUnderline);
				}
			}



			var labelStyle = new GUIStyle(EditorStyles.boldLabel)
			{
				alignment = TextAnchor.MiddleCenter,
				fontSize = 12,
				normal = { textColor = isActive
					? FaceCueEditorDrawers.Themer.TabActiveText
					: FaceCueEditorDrawers.Themer.TabInactiveText },
			};
			GUI.Label(r, label, labelStyle);

			if (Event.current.type == EventType.MouseDown && r.Contains(Event.current.mousePosition))
			{
				SetActiveChannel(channel);
				Event.current.Use();
			}
			EditorGUIUtility.AddCursorRect(r, MouseCursor.Link);
		}




		private void DrawEmptyState()
		{
			GUILayout.FlexibleSpace();
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();
				EditorGUILayout.LabelField(
					"Assign a brain in the toolbar to begin.",
					EditorStyles.centeredGreyMiniLabel,
					GUILayout.Width(280));
				GUILayout.FlexibleSpace();
			}
			GUILayout.FlexibleSpace();
		}





		private void DrawBrainBindingOverlay()
		{
			if (Event.current != null && Event.current.type == EventType.Repaint) _brainBindOverlayShown = true;
			string brainName = _brain != null ? _brain.gameObject.name : string.Empty;
			string body = string.IsNullOrEmpty(brainName)
				? "Binding character..."
				: "Binding " + brainName + "...";

			GUILayout.FlexibleSpace();
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();
				using (new EditorGUILayout.VerticalScope(GUILayout.Width(360)))
				{
					EditorGUILayout.LabelField(body, EditorStyles.centeredGreyMiniLabel);
					EditorGUILayout.Space(4);
					EditorGUILayout.LabelField(
						"Resolving rig maps, scanning blendshapes, loading icons.",
						EditorStyles.centeredGreyMiniLabel);
					EditorGUILayout.Space(8);
					DrawBindingSweepBar();
				}
				GUILayout.FlexibleSpace();
			}
			GUILayout.FlexibleSpace();
		}




		private static void DrawBindingSweepBar()
		{
			Rect track = GUILayoutUtility.GetRect(360f, 3f,
				GUILayout.ExpandWidth(true), GUILayout.Height(3f));
			if (Event.current.type != EventType.Repaint) return;

			EditorGUI.DrawRect(track, new Color(1f, 1f, 1f, 0.06f));
			float t = Mathf.SmoothStep(0f, 1f,
				Mathf.PingPong((float)EditorApplication.timeSinceStartup * 0.9f, 1f));
			float segWidth = track.width * 0.28f;
			Rect segment = new Rect(track.x + (track.width - segWidth) * t,
				track.y, segWidth, track.height);
			EditorGUI.DrawRect(segment, EditorTheme.HexColor("#d0c090"));
		}
	}
}
#endif
