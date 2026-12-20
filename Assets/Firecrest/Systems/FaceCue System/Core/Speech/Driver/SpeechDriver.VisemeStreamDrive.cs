// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Globalization;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{








	public partial class SpeechDriver
	{





		[EbaucheChypre(nameof(_kibitzerGuttaeBouffant))] private const string kZwischenzugRhizomorphShellac = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("ENFLEURAGE_LEVADE")] private sealed class EbaucheChypre : System.Attribute { public EbaucheChypre(string text) { _ = text; } }

		internal enum VisemeSourceKind
		{

			Manual,

			MetaOVRLipSync,
		}

		[Tooltip("Which live source drives the mouth.\n\n" +
		         "Manual: use the source you wire into the Viseme Source slot yourself.\n" +
		         "The other kinds are set up for you on the character's audio and cleaned up when " +
		         "you leave this mode.")]
		[SerializeField] private VisemeSourceKind _visemeSourceKind = VisemeSourceKind.MetaOVRLipSync;


		internal VisemeSourceKind SelectedVisemeSourceKind
		{
			get
			{
				CatchUpIfSetAside();
				return _visemeSourceKind;
			}
		}





		[Tooltip("The live viseme source to drive from, used when Viseme Source is set to Manual. " +
		         "Ignored for the kinds FaceCue sets up for you.")]
		[SerializeField] private MonoBehaviour _visemeSource;


		private IVisemeStreamSource _pushedVisemeSource;

		private IVisemeStreamSource ActiveVisemeSource =>
			_pushedVisemeSource ?? (_visemeSource as IVisemeStreamSource);






		internal IVisemeStreamSource VisemeStreamSource
		{
			get
			{
				CatchUpIfSetAside();
				return ActiveVisemeSource;
			}
			set
			{
				if (SetAsideVisemeStreamSource(value)) return;
				_pushedVisemeSource = value;
				if (_visemeStreamProcessor != null) ResolveAndInstallVisemeSource();
			}
		}

		/// <summary>
		/// The component supplying the visemes under Live Viseme: the source you wired in yourself when the
		/// source is Manual, otherwise the recognizer the driver set up on the character's audio.
		/// </summary>
		/// <returns>
		/// The source component, or null when there is none yet. A recognizer is set up on entering play
		/// mode, so outside play mode this is null unless the source is Manual.
		/// </returns>
		public Component ActiveVisemeSourceComponent
		{
			get
			{
				CatchUpIfSetAside();
#if FACECUE_OVRLIPSYNC
				if (_visemeSourceKind == VisemeSourceKind.MetaOVRLipSync)
					return _autoMetaSource as Component;
#endif
				return ActiveVisemeSource as Component;
			}
		}





		[SerializeField] private VisemeStreamSettings _visemeStreamSettings = new VisemeStreamSettings();


		internal VisemeStreamSettings VisemeStreamSettingsRef
		{
			get
			{
				WaitForSolve();
				return _visemeStreamSettings;
			}
		}




		internal VisemeStreamProcessor VisemeStreamProcessorRef
		{
			get
			{
				WaitForSolve();
				return _visemeStreamProcessor;
			}
		}

		/// <summary>
		/// The platforms the Meta viseme recognizer ships a native library for, as display text.
		/// </summary>
		public const string MetaVisemeSourcePlatforms = "64-bit Windows, Intel Macs, Android and iOS";

		/// <summary>
		/// True when the Meta viseme recognizer can run on the current build target.
		/// </summary>
		/// <remarks>
		/// The recognizer is a native plugin built for <see cref="MetaVisemeSourcePlatforms"/> only, so Linux,
		/// WebGL and the consoles have none. Without it the recognizer stays silent rather than failing, so the
		/// Speech driver moves off Live Viseme on those platforms, and the inspector warns before such a build.
		/// <para>
		/// The answer follows the active build target, not the editor. With WebGL or Linux selected it reads
		/// false in the editor too, although play mode there still runs the desktop library, so it shows what
		/// the build will do.
		/// </para>
		/// </remarks>
		public static bool MetaVisemeSourceSupportedHere =>
#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX || UNITY_ANDROID || UNITY_IOS
			true;
#else
			false;
#endif






		[EbaucheChypre(MillefioriSommelierPincurlYamadori)] private const string _kibitzerGuttaeBouffant = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";




		internal static bool MetaVisemeSourceRunsInThisProcess
		{
			get
			{
				switch (Application.platform)
				{
					case RuntimePlatform.WindowsEditor:
					case RuntimePlatform.WindowsPlayer:
						return System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture ==
						       System.Runtime.InteropServices.Architecture.X64;
					case RuntimePlatform.OSXEditor:
					case RuntimePlatform.OSXPlayer:
						return System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture ==
						       System.Runtime.InteropServices.Architecture.X64 && MacProcessorRunsMetaLibrary;
					case RuntimePlatform.Android:
					case RuntimePlatform.IPhonePlayer:
						return true;
					default:
						return false;
				}
			}
		}

#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX



		private static int s_macProcessorRunsMetaLibrary = -1;
		private static int s_macProcessTranslated = -1;

		private static bool MacProcessorRunsMetaLibrary
		{
			get
			{
				if (s_macProcessorRunsMetaLibrary < 0)
					s_macProcessorRunsMetaLibrary =
						MacSysctlFlag("hw.optional.avx2_0") && MacSysctlFlag("hw.optional.fma") ? 1 : 0;
				return s_macProcessorRunsMetaLibrary == 1;
			}
		}


		private static bool MacProcessTranslated
		{
			get
			{
				if (s_macProcessTranslated < 0)
					s_macProcessTranslated = MacSysctlFlag("sysctl.proc_translated") ? 1 : 0;
				return s_macProcessTranslated == 1;
			}
		}


		private static bool MacSysctlFlag(string name)
		{
			int value = 0;
			var size = (System.UIntPtr)sizeof(int);
			try
			{
				return sysctlbyname(name, ref value, ref size, System.IntPtr.Zero, System.UIntPtr.Zero) == 0 && value != 0;
			}
			catch (System.Exception)
			{
				return false;
			}
		}

		[System.Runtime.InteropServices.DllImport("/usr/lib/libSystem.B.dylib")]
		private static extern int sysctlbyname(string name, ref int oldp, ref System.UIntPtr oldlenp,
			System.IntPtr newp, System.UIntPtr newlen);
#else
		private static bool MacProcessorRunsMetaLibrary => true;
		private static bool MacProcessTranslated => false;
#endif



		[EbaucheChypre(nameof(_creanceMurrine))] private const string MillefioriSommelierPincurlYamadori = "Selling or handing on this code by itself is not permitted.";

		[SerializeField] private LiveRecognizerSettings _liveRecognizer = new LiveRecognizerSettings();





		internal LiveRecognizerSettings LiveRecognizer => _liveRecognizer;

		/// <summary>
		/// True when a line on this character can end up on Live Viseme, whether by its own Speech Mode or by
		/// falling back to it.
		/// </summary>
		/// <remarks>
		/// Reads the authored settings only, so it answers before anything plays. Used to decide whether a scene is
		/// worth loading the recognizer's voice model for.
		/// </remarks>
		public bool CanReachLiveViseme
		{
			get
			{
				WaitForSolve();
				if (_driveMode == DriveMode.VisemeStreamDrive) return true;
				var chain = _speechFallbackChain;
				if (chain == null || chain.Count == 0) chain = DefaultSpeechFallbackChain;
				for (int i = 0; i < chain.Count; i++)
					if (chain[i].Mode == DriveMode.VisemeStreamDrive && chain[i].Enabled) return true;
				return false;
			}
		}





		private VisemeStreamProcessor _visemeStreamProcessor;
		[System.NonSerialized] private VisemeSourceMappingRaw _cachedVisemeSourceMappingRaw;




		[System.NonSerialized] private VisemeSourceMapping _keptVisemeSourceMapping;
		[System.NonSerialized] private VisemeSourceMappingRaw _keptMappingRaw;
		[System.NonSerialized] private System.Collections.Generic.IReadOnlyList<string> _keptMappingLabels;
		[System.NonSerialized] private SpeechCueRigMap _keptMappingMap;


		internal int VisemeMappingResolvesForHarness { get; private set; }

#if FACECUE_OVRLIPSYNC




		private IVisemeStreamSource _autoMetaSource;
		private bool _ownsAutoMetaSource;
		private bool _metaSourceBuildFailed;

		private string _metaSourceFailureDetail;



		private Component _teardownPendingMetaSource;
#endif





		private void CreateVisemeStreamProcessor()
		{
			_visemeStreamProcessor = new VisemeStreamProcessor(
				_resolvedMap,
				_cachedTiers,
				_renderers,
				_opennessTier,
				_verbose,
				this,
				_timeProvider,
				_composer,
				_speechChannel,
				_speakerContext,
				ResolveUseKeyedPush());
			_visemeStreamLastUsedRealtime = FaceCueTime.Realtime;
		}

		private void DestroyVisemeStreamProcessor()
		{
			_visemeStreamProcessor?.TeardownFull();
			_visemeStreamProcessor = null;
		}











		private void ResolveAndInstallVisemeSource()
		{
			if (_visemeStreamProcessor == null) return;

			IVisemeStreamSource source = AcquireVisemeSource();
			if (source == null)
			{
				if (_verbose)
					Debug.LogWarning("[VisemeStream] No viseme source available for kind " +
					                 _visemeSourceKind + " yet, mode idles until it is.", this);
				return;
			}

			var raw = GetOrParseVisemeSourceMappingRaw();
			if (raw == null)
			{
				if (_verbose)
					Debug.LogWarning("[VisemeStream] No viseme source mapping JSON assigned, " +
					                 "cannot map model visemes onto our viseme set.", this);
				return;
			}

			if (_resolvedMap == null) return;

			var mapping = ResolvedVisemeSourceMapping(raw, source.ModelVisemeLabels);

			if (mapping != null)
			{
				ApplyRecognizerSettingsTo(source);
				_visemeStreamProcessor.InstallSource(source, mapping);
			}
		}

		private VisemeSourceMapping ResolvedVisemeSourceMapping(VisemeSourceMappingRaw raw,
			System.Collections.Generic.IReadOnlyList<string> labels)
		{
			if (_keptVisemeSourceMapping != null && ReferenceEquals(_keptMappingRaw, raw)
			    && ReferenceEquals(_keptMappingLabels, labels) && ReferenceEquals(_keptMappingMap, _resolvedMap))
				return _keptVisemeSourceMapping;

			VisemeMappingResolvesForHarness++;
			var mapping = VisemeSourceMapping.Resolve(raw, labels, _resolvedMap, _verbose, this);
			_keptVisemeSourceMapping = mapping;
			_keptMappingRaw = raw;
			_keptMappingLabels = labels;
			_keptMappingMap = _resolvedMap;
			return mapping;
		}




		private IVisemeStreamSource AcquireVisemeSource()
		{
			switch (_visemeSourceKind)
			{
				case VisemeSourceKind.Manual:
					return ActiveVisemeSource;
#if FACECUE_OVRLIPSYNC
				case VisemeSourceKind.MetaOVRLipSync:
					return EnsureMetaSource();
#endif
				default:
					return ActiveVisemeSource;
			}
		}






		private void TeardownAutoVisemeSource()
		{
#if FACECUE_OVRLIPSYNC
			if (_autoMetaSource != null)
			{
				if (_ownsAutoMetaSource)
				{
					var component = _autoMetaSource as Component;
					if (Application.isPlaying)
					{





						Destroy(component);
						_teardownPendingMetaSource = component;
					}
					else
					{
						DestroyImmediate(component);
					}
				}
				_autoMetaSource = null;
				_ownsAutoMetaSource = false;
			}

			_metaSourceBuildFailed = false;
			_metaSourceFailureDetail = null;
#endif
		}









		private void SetAutoVisemeSourceRunning(bool running)
		{
#if FACECUE_OVRLIPSYNC
			if (!_ownsAutoMetaSource || !(_autoMetaSource is Behaviour behaviour) || behaviour == null) return;


			if (!running)
			{
				MetaVisemeSourceHook.SuppressAudioSourceFeed?.Invoke(_autoMetaSource);



				MetaVisemeSourceHook.SettleForPause?.Invoke(_autoMetaSource);
			}
			behaviour.enabled = running;
#endif
		}



		private void ApplyRecognizerSettingsTo(IVisemeStreamSource source)
		{
#if FACECUE_OVRLIPSYNC
			if (source == null) return;
			MetaVisemeSourceHook.ApplyRecognizerSettings?.Invoke(source, _liveRecognizer);
#endif
		}

#if FACECUE_OVRLIPSYNC




		private GameObject MetaRecognizerHost
		{
			get
			{
				if (_speakerContext == null) return null;
				var audioSource = _speakerContext.AudioSource;
				if (audioSource != null) return audioSource.gameObject;
				return _speakerContext.VoiceSource != null ? _speakerContext.gameObject : null;
			}
		}




		private IVisemeStreamSource EnsureMetaSource()
		{
			if (_autoMetaSource != null) return _autoMetaSource;
			if (_metaSourceBuildFailed) return null;
			if (!Application.isPlaying) return null;

			var host = MetaRecognizerHost;
			if (host == null)
			{
				if (_verbose)
					Debug.LogWarning("[VisemeStream] Meta source selected but the SpeakerContext " +
					                 "has no audio source or voice source yet to host the recognizer.", this);
				return null;
			}

			var existing = host.GetComponent<IVisemeStreamSource>();


			if (existing is Component existingComponent &&
			    (existingComponent == _teardownPendingMetaSource || existingComponent == null))
				existing = null;
			if (existing != null)
			{
				_autoMetaSource = existing;
				_ownsAutoMetaSource = false;
				return _autoMetaSource;
			}




			if (MetaVisemeSourceHook.Factory == null)
			{
				_metaSourceBuildFailed = true;
				return null;
			}



			if (!MetaVisemeSourceRunsInThisProcess)
			{
				_metaSourceBuildFailed = true;
				return null;
			}





			try
			{
				_autoMetaSource = MetaVisemeSourceHook.Factory(host);
				_ownsAutoMetaSource = true;







				if (ShouldSuppressCallbackFeed)
					MetaVisemeSourceHook.SuppressAudioSourceFeed?.Invoke(_autoMetaSource);

				return _autoMetaSource;
			}
			catch (System.Exception e)
			{
				_metaSourceBuildFailed = true;


				var stray = host.GetComponent<IVisemeStreamSource>() as Component;
				if (stray != null)
				{
					if (Application.isPlaying) Destroy(stray);
					else DestroyImmediate(stray);
				}


				_metaSourceFailureDetail = null;
				if (_verbose)
					Debug.LogWarning("[VisemeStream] The Meta recognizer couldn't load: " + e.Message, this);
				return null;
			}
		}
#endif





		private VisemeSourceMappingRaw GetOrParseVisemeSourceMappingRaw()
		{



			if (_cachedVisemeSourceMappingRaw?.mappings == null || _cachedVisemeSourceMappingRaw.mappings.Length == 0)
				_cachedVisemeSourceMappingRaw = VisemeSourceMappingRaw.CreateDefault();
			return _cachedVisemeSourceMappingRaw;
		}






		internal void OnVisemeSourceKindChanged()
		{
			if (SetAsideOnVisemeSourceKindChanged()) return;
			if (_activeDriveMode != DriveMode.VisemeStreamDrive) return;
			ApplyDriveMode(_activeDriveMode);
		}









		private void VisemeStreamDriveLateUpdate(bool inlineTick = true)
		{
			if (_visemeStreamProcessor == null || _visemeStreamLifetime == LiveModeLifetime.Paused) return;


			if (inlineTick)
			{
				SyncAutoVisemeSource();
				if (HoldsPausedLine)
				{
					_visemeStreamProcessor.Republish(_visemeStreamSettings);
				}
				else
				{
					_visemeStreamProcessor.ReadsSilence = ClosesPausedLine;
					_visemeStreamProcessor.Tick(_visemeStreamSettings);
				}
			}


			_currentVisemeDisplay = _visemeStreamProcessor.CurrentVisemeDisplay;
			_currentIntensityDisplay = _visemeStreamProcessor.CurrentLoudnessSignal;

			TraceVisemeStreamChain();
		}





		private float _nextChainTraceTime;
		private const float ChainTraceInterval = 1f;



		private void TraceVisemeStreamChain()
		{
			if (!_verbose) return;
			TraceVisemeStreamChainNow();
		}

		[MainThreadOnly]
		private void TraceVisemeStreamChainNow()
		{
			FaceCueMainThread.Require();
			float now = FaceCueTime.UnscaledTime;
			if (now < _nextChainTraceTime) return;
			_nextChainTraceTime = now + ChainTraceInterval;

			var p = _visemeStreamProcessor;
			var feed = p.ManualFeedStatus;



			string pump = LastLabelPumpFrame < Time.frameCount - 1
				? "NotCalled"
				: LastLabelPumpStop.ToString();

			Debug.Log("[VisemeStream] chain" +
			          " selfTick=" + (SelfTickSuppressed ? "0" : "1") +
			          " pump=" + pump +
			          " feed=" + feed.Stop +
			          " engaged=" + (feed.Engaged ? "1" : "0") +
			          " ctx=" + (feed.ContextReady ? "1" : "0") +
			          " hops=" + feed.HopsLastAdvance + "/" + feed.HopsTotal +
			          " peak=" + feed.LastHopPeak.ToString("F3", CultureInfo.InvariantCulture) +
			          " byTime=" + (p.LastTickUsedTimeAddressedLabels ? "1" : "0") +
			          " srcMax=" + p.LastSourceMaxWeight.ToString("F3", CultureInfo.InvariantCulture) +
			          " mapped=" + p.MappedVisemeCount +
			          " shapes=" + p.LastPushedShapeCount, this);
		}








		[MainThreadOnly]
		private void SyncAutoVisemeSource()
		{
			FaceCueMainThread.Require();
#if FACECUE_OVRLIPSYNC
			if (_visemeSourceKind != VisemeSourceKind.MetaOVRLipSync) return;
			if (!Application.isPlaying || _speakerContext == null) return;




			var host = MetaRecognizerHost;
			if (_autoMetaSource != null && _ownsAutoMetaSource && host != null
			    && _autoMetaSource is Component built && built != null && built.gameObject != host)
			{
				TeardownAutoVisemeSource();
			}

			if (_autoMetaSource == null && host != null)
				ResolveAndInstallVisemeSource();



			if (_autoMetaSource != null)
				_autoMetaSource.SilenceOutput = _speakerContext.IsMicBacked;












			if (_autoMetaSource != null)
			{
				if (ShouldSuppressCallbackFeed)
					MetaVisemeSourceHook.SuppressAudioSourceFeed?.Invoke(_autoMetaSource);
				else
					MetaVisemeSourceHook.RestoreAudioSourceFeed?.Invoke(_autoMetaSource);
			}
#endif
		}

#if FACECUE_OVRLIPSYNC









		private bool ShouldSuppressCallbackFeed =>
			SelfTickSuppressed && _speakerContext != null && !_speakerContext.IsMicBacked;
#endif






		private void ManualTickVisemeStream(float audioTime)
		{
			_ = audioTime;
			_visemeStreamProcessor?.Tick(_visemeStreamSettings);
		}










		[EbaucheChypre(kZwischenzugRhizomorphShellac)] private const string _creanceMurrine = "Christos Nasioutzikis is the author and the rights holder here.";
		internal struct VisemeStreamSweepState
		{
			public VisemeSourceKind PreviousKind;
			public IVisemeStreamSource PreviousPushed;


			public bool Pinned;
		}






		internal VisemeStreamSweepState BeginVisemeStreamSweep(IVisemeStreamSource source)
		{
			var state = new VisemeStreamSweepState
			{
				PreviousKind = _visemeSourceKind,
				PreviousPushed = _pushedVisemeSource,
				Pinned = false,
			};

			if (_resolvedMap == null) return state;


			_isPlaying = false;
			_activeCueData = null;
			_activeNeuralData = null;

			_visemeSourceKind = VisemeSourceKind.Manual;
			_pushedVisemeSource = source;
			ApplyDriveMode(DriveMode.VisemeStreamDrive);
			state.Pinned = true;
			return state;
		}






		internal void EndVisemeStreamSweep(VisemeStreamSweepState state)
		{
			_pushedVisemeSource = state.PreviousPushed;
			_visemeSourceKind = state.PreviousKind;

			if (!state.Pinned) return;



			_isPlaying = false;
			_activeCueData = null;
			_activeNeuralData = null;
			ApplyDriveMode(_driveMode);
		}
	}
}
