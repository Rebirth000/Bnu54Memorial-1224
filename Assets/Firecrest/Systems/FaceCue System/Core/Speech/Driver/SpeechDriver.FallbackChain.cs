// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{






	public partial class SpeechDriver
	{


		private static readonly SpeechFallbackFacts _fallbackFacts = new SpeechFallbackFacts();



		private bool _cueDataNotFoundReported;






		internal static string DriveModeLabel(DriveMode mode)
		{
			switch (mode)
			{
				case DriveMode.CueDrive:          return "Baked Phoneme";
				case DriveMode.NeuralDrive:       return "Neural";
				case DriveMode.AmplitudeDrive:    return "Live Amplitude";
				case DriveMode.VisemeStreamDrive: return "Live Viseme";
				case DriveMode.Disabled:          return "Disabled";
				default:                          return mode.ToString();
			}
		}


		[CinquefoilRhumbLehrDeneb(nameof(_shohinDamaskOctavo))] private const string _architraveCymatium = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";





		[CinquefoilRhumbLehrDeneb(_ambretteDobby)] private const string _shohinDamaskOctavo = "The licence requires that this notice remain.";






		private void ResolveClipDriveMode(SpeakerContext ctx)
		{

			DriveMode previousClipMode = _currentClipDriveMode;

			_activeNeuralData = null;
			_activeCueData = null;
			_fallbackFacts.Attempts.Clear();



			_waitingForFace = WaitsForFace();
			if (_waitingForFace)
			{
				_currentClipDriveMode = DriveMode.Disabled;
				HandOffLiveOutput(previousClipMode);
				NoteWaitingForFace();
				_effortComputer?.OnNewClip(null, _speechCueSettings._baseEffort,
					_speechCueSettings._effortMax, _speechCueSettings._effortWindowMs);
				return;
			}

			var chain = _testChainOverride ?? _speechFallbackChain;
			if (chain == null || chain.Count == 0) chain = DefaultSpeechFallbackChain;
			int start = IndexOfMode(chain, _activeDriveMode);




			if (_activeDriveMode == DriveMode.VisemeStreamDrive)
			{
				SpeechTierBlock primaryBlock = EvaluateVisemeStreamTier(ctx);



				if (primaryBlock == SpeechTierBlock.None && RestoreVisemeStream())
				{
					if (_visemeStreamProcessor == null) CreateVisemeStreamProcessor();
					ResolveAndInstallVisemeSource();
					primaryBlock = EvaluateVisemeStreamTier(ctx);
				}

				if (primaryBlock == SpeechTierBlock.None)
				{
					_currentClipDriveMode = DriveMode.VisemeStreamDrive;
					HandOffLiveOutput(previousClipMode);
					WarnBuildTargetCannotRunMeta();
					return;
				}
				_fallbackFacts.Attempts.Add(new SpeechTierAttempt(DriveMode.VisemeStreamDrive, primaryBlock));
			}

			DriveMode resolved = DriveMode.Disabled;
			if (start >= 0)
			{
				int first = _activeDriveMode == DriveMode.VisemeStreamDrive ? start + 1 : start;
				for (int i = first; i < chain.Count; i++)
				{
					var entry = chain[i];
					bool isPrimary = i == start;

					if (!IsTierActive(entry, isPrimary))
					{


						if (!entry.Enabled && DriveOptionVisibility.IsSpeechModeVisible(entry.Mode))
							_fallbackFacts.Attempts.Add(new SpeechTierAttempt(entry.Mode, SpeechTierBlock.TurnedOff));
						continue;
					}


					bool live = entry.Mode == DriveMode.VisemeStreamDrive || entry.Mode == DriveMode.AmplitudeDrive;
					if (live && !isPrimary && IsMissingDataWarningSuppressed) continue;

					SpeechTierBlock block;
					switch (entry.Mode)
					{
						case DriveMode.CueDrive:          block = TryResolveCueTier(ctx); break;
						case DriveMode.NeuralDrive:       block = TryResolveNeuralTier(ctx); break;
						case DriveMode.VisemeStreamDrive: block = TryResolveVisemeStreamTier(ctx); break;
						case DriveMode.AmplitudeDrive:    block = TryResolveAmplitudeTier(ctx); break;
						default:                          continue;
					}

					if (block == SpeechTierBlock.None)
					{
						resolved = entry.Mode;
						break;
					}
					_fallbackFacts.Attempts.Add(new SpeechTierAttempt(entry.Mode, block));
				}
			}

			_currentClipDriveMode = resolved;
			HandOffLiveOutput(previousClipMode);
			ReportClipDriveMode(ctx, resolved);




			_effortComputer?.OnNewClip(_activeCueData?.View, _speechCueSettings._baseEffort,
				_speechCueSettings._effortMax, _speechCueSettings._effortWindowMs);
			_speechCueProcessor?.ResetBrowWarning();
		}





		private SpeechTierBlock TryResolveCueTier(SpeakerContext ctx)
		{
			if (ctx.PhonemeCues == null) return SpeechTierBlock.NoBakedCues;


			EnsureBakedTierPrerequisites();
			if (_resolvedMap == null) return VisemeMapBlock();

			if (_speechCueProcessor == null) CreateSpeechCueProcessor();
			_activeCueData = ctx.PhonemeCues;
			return SpeechTierBlock.None;
		}

		private SpeechTierBlock TryResolveNeuralTier(SpeakerContext ctx)
		{
			if (ctx.NeuralData == null) return SpeechTierBlock.NoNeuralData;

			EnsureBakedTierPrerequisites();
			_activeNeuralData = ctx.NeuralData;
			if (_neuralDriveProcessor == null) CreateNeuralDriveProcessor();
			ResolveAndInstallMapping(_activeNeuralData);
			_neuralDriveProcessor?.ResetBrowWarning();
			return SpeechTierBlock.None;
		}


		private SpeechTierBlock TryResolveVisemeStreamTier(SpeakerContext ctx)
		{
			EnsureBakedTierPrerequisites();
			SpeechTierBlock block = EvaluateVisemeStreamTier(ctx);
			if (block != SpeechTierBlock.None) return block;

			RestoreVisemeStream();
			if (_visemeStreamProcessor == null) CreateVisemeStreamProcessor();
			ResolveAndInstallVisemeSource();


			return EvaluateVisemeStreamTier(ctx);
		}


		private SpeechTierBlock EvaluateVisemeStreamTier(SpeakerContext ctx)
		{
			if (_resolvedMap == null) return VisemeMapBlock();

			switch (_visemeSourceKind)
			{
				case VisemeSourceKind.Manual:
					return ActiveVisemeSource != null ? SpeechTierBlock.None : SpeechTierBlock.NoManualSource;
#if FACECUE_OVRLIPSYNC
				case VisemeSourceKind.MetaOVRLipSync:
					if (!MetaVisemeSourceRunsInThisProcess) return SpeechTierBlock.PlatformUnsupported;
					if (MetaVisemeSourceHook.Factory == null) return SpeechTierBlock.IntegrationMissing;
					if (_metaSourceBuildFailed) return SpeechTierBlock.RecognizerFailed;



					if (ShouldSuppressCallbackFeed && ctx != null && ctx.ActiveLineAudio.Voice != null)
						return VoiceAudioBlock(ctx.ActiveLineAudio);
					if (ShouldSuppressCallbackFeed && (ctx == null || !(ctx.CanReadClipDirectly || ctx.IsPlaybackBacked)))
						return ctx != null && !ctx.IsMicBacked && ctx.ActiveAudioClip == null
							? SpeechTierBlock.NoAudio
							: SpeechTierBlock.AudioUnreadable;
					return SpeechTierBlock.None;
#endif
				default:
					return SpeechTierBlock.IntegrationMissing;
			}
		}

		[CinquefoilRhumbLehrDeneb(kZeitnotTanninBaryon)] private const string _ambretteDobby = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		private SpeechTierBlock TryResolveAmplitudeTier(SpeakerContext ctx)
		{
			if (_amplitudeRigMap == null) return SpeechTierBlock.NoAmplitudeRigMap;
			SpeechTierBlock audioBlock = AmplitudeAudioBlock(ctx);
			if (audioBlock != SpeechTierBlock.None) return audioBlock;

			RestoreAmplitude();


			if (_amplitudeProcessor == null) CreateAmplitudeProcessor();
			if (_amplitudeProcessor != null) return SpeechTierBlock.None;

			var raw = _amplitudeRigMap.data;
			if (raw == null || raw.recipes == null) return SpeechTierBlock.MapEmpty;
			return SmrRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length == 0
				? SpeechTierBlock.NoSkinnedMeshes
				: SpeechTierBlock.MapEmpty;
		}






		private static SpeechTierBlock AmplitudeAudioBlock(SpeakerContext ctx)
		{
			if (ctx == null || ctx.HasAmplitudePin || ctx.IsMicBacked) return SpeechTierBlock.None;

			if (ctx.ActiveLineAudio.Voice != null) return VoiceAudioBlock(ctx.ActiveLineAudio);
			var clip = LineAudioClip(ctx);
			if (clip == null) return SpeechTierBlock.NoAudio;
			if (AudioClipReadability.CanRead(clip)) return SpeechTierBlock.None;
			return ctx.AudioSource != null && AudioClipReadability.PlaybackStandsIn(clip)
				? SpeechTierBlock.None
				: SpeechTierBlock.AudioUnreadable;
		}





		private static SpeechTierBlock VoiceAudioBlock(LineAudio audio)
		{
			if (!audio.Exists) return SpeechTierBlock.NoAudio;
			if (audio.HeardAsItPlays && !audio.IsLiveVoice && !AudioClipReadability.ListensToVoicesAsTheyPlay)
				return SpeechTierBlock.AudioUnreadable;
			return SpeechTierBlock.None;
		}



		private static bool FollowsPlayback(SpeakerContext ctx, DriveMode resolved)
		{
			if ((resolved != DriveMode.AmplitudeDrive && resolved != DriveMode.VisemeStreamDrive) || ctx == null || ctx.IsMicBacked)
				return false;
			LineAudio audio = ctx.ActiveLineAudio;
			if (audio.Voice != null)
				return audio.HeardAsItPlays && !audio.IsLiveVoice && AudioClipReadability.ListensToVoicesAsTheyPlay;
			if (resolved == DriveMode.AmplitudeDrive && ctx.HasAmplitudePin) return false;
			var clip = LineAudioClip(ctx);
			return clip != null && ctx.AudioSource != null && AudioClipReadability.PlaybackStandsIn(clip);
		}


		private static bool FollowsScout(SpeakerContext ctx, DriveMode resolved) =>
			resolved == DriveMode.AmplitudeDrive && ctx != null && ctx.ActiveLineAudio.Voice == null
			&& AudioClipReadability.ListensToScout;



		private static AudioClip LineAudioClip(SpeakerContext ctx)
		{
			if (ctx == null) return null;
			var clip = ctx.ActiveAudioClip;
			if (clip != null) return clip;
			var source = ctx.AudioSource;
			return source != null && source.isPlaying && source.clip != null ? source.clip : null;
		}


		private SpeechTierBlock VisemeMapBlock()
		{
			if (_visemeMap == null) return SpeechTierBlock.NoVisemeMap;
			var raw = _visemeMap.data;
			if (raw == null || raw.recipes == null) return SpeechTierBlock.MapEmpty;
			return SmrRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length == 0
				? SpeechTierBlock.NoSkinnedMeshes
				: SpeechTierBlock.MapEmpty;
		}









		private void ReportClipDriveMode(SpeakerContext ctx, DriveMode resolved)
		{


			bool playback = FollowsPlayback(ctx, resolved);

			if (resolved == _activeDriveMode)
			{
				if (_verbose)
					Debug.Log("[SpeechCue] '" + (_activeClipId ?? "(unnamed clip)") + "': driving in " + resolved + ".", this);
				if (resolved == DriveMode.VisemeStreamDrive) WarnBuildTargetCannotRunMeta();
				if (!playback || IsMissingDataWarningSuppressed) return;

				if (AudioClipReadability.DeclaredUnreadable(LineAudioClip(ctx))) return;

				var followed = FillFallbackFacts(ctx, resolved);
				followed.FollowsPlayback = true;
				followed.FollowsScout = FollowsScout(ctx, resolved);
				FaceCueConsole.Warning(SpeechFallbackText.PlaybackHeadline(followed),
					SpeechFallbackText.PlaybackExplanation(followed), this);
				return;
			}

			if (IsMissingDataWarningSuppressed || _fallbackFacts.Attempts.Count == 0) return;

			var facts = FillFallbackFacts(ctx, resolved);
			facts.FollowsPlayback = playback;
			facts.FollowsScout = playback && FollowsScout(ctx, resolved);

			for (int i = 0; i < facts.Attempts.Count; i++)
			{
				if (facts.Attempts[i].Block != SpeechTierBlock.NoBakedCues) continue;


				string lookupClip = ctx != null ? ctx.ActiveLookupClipId : null;
				facts.Lookup = ctx != null
					? ctx.DescribePhonemeLookup(lookupClip)
					: new CueLookupReport { Outcome = CueLookupOutcome.NoLookup };
				ReportCueDataNotFound(facts, lookupClip);
				break;
			}


			if (resolved == DriveMode.Disabled)
				FaceCueConsole.Error(SpeechFallbackText.Headline(facts), SpeechFallbackText.Explanation(facts), this);
			else
				FaceCueConsole.Warning(SpeechFallbackText.Headline(facts), SpeechFallbackText.Explanation(facts), this);
			if (resolved == DriveMode.VisemeStreamDrive) WarnBuildTargetCannotRunMeta();
		}


		private SpeechFallbackFacts FillFallbackFacts(SpeakerContext ctx, DriveMode resolved)
		{
			var facts = _fallbackFacts;
			facts.Character = SmrRoot.name;
			facts.Microphone = ctx != null && (ctx.IsMicBacked || ctx.ActiveLineAudio.IsLiveVoice);
			facts.Clip = _activeClipId;
			facts.Authored = _activeDriveMode;
			facts.Resolved = resolved;
			facts.Platform = RunningPlatformLabel();
			facts.VisemeSource = VisemeSourceLabel(_visemeSourceKind);
			facts.VisemeMap = _visemeMap != null ? _visemeMap.name : null;
			facts.AmplitudeRigMap = _amplitudeRigMap != null ? _amplitudeRigMap.name : null;
			facts.LookupClip = ctx != null ? ctx.ActiveLookupClipId : null;
			var clip = LineAudioClip(ctx);
			facts.LoadType = clip != null ? LoadTypeLabel(clip.loadType) : null;
			facts.Streams = clip != null && clip.loadType == AudioClipLoadType.Streaming;
			facts.UnityLoggedReadError = AudioClipReadability.LoggedUnityError(clip);
			facts.OutsideTheImports = AudioClipReadability.FailedOutsideTheImports(clip);


			facts.DecompressOnLoadUnreadable = (facts.UnityLoggedReadError || AudioClipReadability.DeclaredUnreadable(clip))
			                                   && clip.loadType == AudioClipLoadType.DecompressOnLoad;
			facts.FollowsPlayback = false;
			facts.FollowsScout = false;
			facts.HeardVoice = ctx != null && ctx.ActiveLineAudio.HeardAsItPlays;
			facts.WholeLineFix = facts.HeardVoice && ctx.VoiceSource is IVoiceSourceLogMessages messages ? messages.WholeLineFix : null;
			facts.UnreadableClips = FaceCueProjectSettings.UnreadableClips;
			facts.InBrowser = Application.platform == RuntimePlatform.WebGLPlayer;
			facts.OnWindows = Application.platform == RuntimePlatform.WindowsEditor ||
			                  Application.platform == RuntimePlatform.WindowsPlayer;
#if FACECUE_OVRLIPSYNC
			facts.RecognizerDetail = _metaSourceFailureDetail;
#else
			facts.RecognizerDetail = null;
#endif
			facts.Lookup = default;
			return facts;
		}



		[CinquefoilRhumbLehrDeneb(nameof(_architraveCymatium))] private const string kZeitnotTanninBaryon = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("PILASTER_ESCUTCHEON")] private sealed class CinquefoilRhumbLehrDeneb : System.Attribute { public CinquefoilRhumbLehrDeneb(string text) { _ = text; } }
		private void ReportCueDataNotFound(SpeechFallbackFacts facts, string lookupClip)
		{
			if (facts.Authored != DriveMode.CueDrive && facts.Authored != DriveMode.NeuralDrive) return;
			if (facts.Lookup.Outcome != CueLookupOutcome.NotFound || _cueDataNotFoundReported) return;
			_cueDataNotFoundReported = true;

			FaceCueConsole.Warning(
				"Cue Data Not Found for Clip " + FaceCueConsole.Value(lookupClip) + " on Character " +
				FaceCueConsole.Value(facts.Character) + ". Look Up Chain: " + CueLookupText.Chain(facts.Lookup.Steps),
				CueLookupText.Cause(facts.Lookup) + " " + CueLookupText.Fix(facts.Lookup) +
				" Other clips missing on this character aren't reported again.",
				this);
		}




		private void WarnBuildTargetCannotRunMeta()
		{
#if UNITY_EDITOR && FACECUE_OVRLIPSYNC
			if (_visemeSourceKind != VisemeSourceKind.MetaOVRLipSync) return;
			if (MetaVisemeSourceSupportedHere || !Application.isPlaying || IsMissingDataWarningSuppressed) return;

			string target = BuildTargetLabel();
			if (!FaceCueConsole.ClaimOncePerSession("MetaVisemeUnsupportedBuildTarget." + target)) return;

			FaceCueConsole.Warning(
				"Live Viseme Unsupported on Build Target " + FaceCueConsole.Value(target) + ".",
				"Character " + FaceCueConsole.Value(SmrRoot.name) + " uses Live Viseme with Viseme Source " +
				FaceCueConsole.Value("Meta") + ". It plays here in the editor, but the Meta recognizer has no " +
				FaceCueConsole.Value(target) + " version, so in a " + FaceCueConsole.Value(target) +
				" build this character moves on to the next mode in its Fallback Chain. This warning shows " +
				"once per editor session.",
				this);
#endif
		}





		private static string VisemeSourceLabel(VisemeSourceKind kind) =>
			kind == VisemeSourceKind.MetaOVRLipSync ? "Meta" : "Manual";

		private static string LoadTypeLabel(AudioClipLoadType loadType)
		{
			switch (loadType)
			{
				case AudioClipLoadType.DecompressOnLoad:   return "Decompress On Load";
				case AudioClipLoadType.CompressedInMemory: return "Compressed In Memory";
				case AudioClipLoadType.Streaming:          return "Streaming";
				default:                                   return loadType.ToString();
			}
		}

		private static string RunningPlatformLabel()
		{
			switch (Application.platform)
			{
				case RuntimePlatform.LinuxEditor:
				case RuntimePlatform.LinuxPlayer:
					return "Linux";
				case RuntimePlatform.WebGLPlayer:
					return "WebGL";
				case RuntimePlatform.WindowsEditor:
				case RuntimePlatform.WindowsPlayer:
					return System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture ==
					       System.Runtime.InteropServices.Architecture.X64
						? "Windows"
						: "Windows " + System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture;
				case RuntimePlatform.OSXEditor:
				case RuntimePlatform.OSXPlayer:
					if (System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture !=
					    System.Runtime.InteropServices.Architecture.X64)
						return "macOS on Apple silicon";
					return MacProcessTranslated ? "macOS under Rosetta" : "macOS";
				case RuntimePlatform.Android:
					return "Android";
				case RuntimePlatform.IPhonePlayer:
					return "iOS";
				default:
					return Application.platform.ToString();
			}
		}

#if UNITY_EDITOR
		private static string BuildTargetLabel()
		{
			var target = UnityEditor.EditorUserBuildSettings.activeBuildTarget;
			switch (target)
			{
				case UnityEditor.BuildTarget.StandaloneLinux64: return "Linux";
				case UnityEditor.BuildTarget.WebGL:             return "WebGL";
				default:                                        return target.ToString();
			}
		}
#endif
	}
}
