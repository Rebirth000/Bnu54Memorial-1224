// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using Firecrest.Systems.FaceCue.Solve;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{





		private const float SweepResolution = 0.01f;

		[TenneChaptalization(s_mainspringQuireLehr)] private const string s_scupperMillefioriTenneHaggard = "No attempt may be made to derive the source of the compiled parts.";
		[SerializeField] private bool _autoSweep = true;
		[SerializeField] private float _autoSweepInterval = 1f;
		[NonSerialized] private double _lastAutoSweepTime;
		[NonSerialized] private int _lastSettingsHash;



		[NonSerialized] private List<EmphasisBeat> _emphasisBeats;
		[NonSerialized] private List<SettleEvent> _settleEvents;
		[NonSerialized] private List<QuestionPoseEvent> _questionEvents;
		[NonSerialized] private int _lastDriverInstanceId;
		[NonSerialized] private int _lastPhonemeJsonInstanceId;
		[NonSerialized] private int _lastPhonemeJsonContentHash;
		[NonSerialized] private bool _sweepQueued;







		private void QueueSweep()
		{
			if (_sweepQueued) return;
			_sweepQueued = true;
			EditorApplication.delayCall += () =>
			{
				_sweepQueued = false;
				RunSweep();
			};
		}

		private void RunSweep()
		{
			if (_cueData == null || _map == null || _settings == null)
			{
				FaceCueConsole.Warning(
					"Sweep Not Run.",
					"A sweep needs an open clip and a character with a Viseme Map, and one of them is missing, so " +
					"nothing was swept. Open a clip and pick a character first.",
					null);
				return;
			}

			int cueCount = _cueData.Cues.Length;
			int visemeCount = _visemeNames != null ? _visemeNames.Length : 0;
			if (visemeCount == 0) return;







			var renderers = new SpeechDriver.RendererTable();
			var tiers = new CachedTarget[visemeCount][];
			for (int i = 0; i < visemeCount; i++)
			{
				var targets = _map != null && _map.Visemes != null && i < _map.Visemes.Length
					? _map.Visemes[i]?.Targets
					: null;
				if (targets == null || targets.Length == 0)
				{
					tiers[i] = System.Array.Empty<CachedTarget>();
					continue;
				}

				var list = new List<CachedTarget>(targets.Length);
				for (int c = 0; c < targets.Length; c++)
				{
					if (targets[c].Smr == null) continue;

					list.Add(SpeechDriver.CreateCachedTarget(renderers,
						targets[c].Smr, targets[c].BlendIndex,
						targets[c].Weight * 100f, targets[c].Component));
				}
				tiers[i] = list.ToArray();
			}





			var sweepInputs = SpeechSolveEditorEntry.NewSweepInputs(SweepResolution);









			var sweepHost = SpeechSolveHost.WithoutComposer(renderers, tiers);
			var processor = SpeechSolveEditorEntry.NewSweepProcessor(
				_map.Table, tiers, sweepInputs, sweepHost);



			var block = new SpeechSettingsBlock();




			_labialWindowTraces = new LabialWindowTrace[_cueData.Cues.Length];
			SpeechSettingsBlockFill.Fill(_settings, block);
			sweepHost.SetAmplitudeAnalysis(_settings);
			SpeechSolveEditorEntry.CaptureLabialWindows(processor, _cueData.View, block, _labialWindowTraces);




			var sweepEffort = SpeechSolveEditorEntry.NewEffortComputer();
			SpeechSolveEditorEntry.OnNewEffortClip(sweepEffort, _cueData.View, _settings._baseEffort, _settings._effortMax,
				_settings._effortWindowMs);









			var sweepProsody = ProsodySolveEditorEntry.NewSweepMotion(
				SpeechSolveHost.ForProsody(driver: null, composer: null, prosodyChannel: null,
					headBone: null, headBoneIndex: -1));




			var prosodyDriver = _driver != null
				? _driver.GetComponent<ProsodyDriver>() : null;



			if (_emphasisBeats == null) _emphasisBeats = new List<EmphasisBeat>();
			if (_settleEvents == null) _settleEvents = new List<SettleEvent>();
			if (_questionEvents == null) _questionEvents = new List<QuestionPoseEvent>();
			prosodyDriver?.ResolveEmphasisBeatsFor(_cueData, _emphasisBeats);
			prosodyDriver?.ResolveSettleEventsFor(_cueData, _settleEvents);
			prosodyDriver?.ResolveQuestionPoseEventsFor(_cueData, _questionEvents);

			var ctx = SpeechSolveEditorEntry.NewPipelineContext(cueCount);
			SpeechSolveEditorEntry.SetPipelineContext(processor, ctx);


			_anticipatoryOffsetSec = ReadAnticipatoryOffsetSec();
			float anticipatoryOffsetSec = _anticipatoryOffsetSec;

			float fixedDt = SweepResolution;
			int stepCount = Mathf.CeilToInt(_clipDuration / fixedDt);
			var snapshots = new List<PipelineSnapshot>(stepCount);

			EditorUtility.DisplayProgressBar("Facial Pipeline Sweep",
				"Processing " + stepCount + " samples...", 0f);

			try
			{

				ProsodySolveEditorEntry.ResetState(sweepProsody);

				for (int step = 0; step < stepCount; step++)
				{
					float stepTime = step * fixedDt;



					SpeechSolveEditorEntry.SetSweepTime(sweepInputs, stepTime);


					float lookupTime = stepTime + anticipatoryOffsetSec;


					float noiseOffset = step * 0.1f;

					SpeechSettingsBlockFill.Fill(_settings, block);
					sweepHost.SetAmplitudeAnalysis(_settings);




					float effortScale;
					if (!_settings._useEffortScaling)
						effortScale = 1f;
					else if (_settings._effortBlendMode == EffortBlendMode.Blend)
						effortScale = SpeechSolveEditorEntry.ComputeEffortBlend(sweepEffort, stepTime, _cueData.View,
							_settings._effortWindowMs, _settings._baseEffort, _settings._effortMax,
							_settings._effortReadsSonorants,
							_settings._effortLoudnessWeight, _settings._effortPitchWeight,
							_settings._effortSpectralWeight, _settings._effortRateWeight,
							_settings._effortDurationWeight);
					else
						effortScale = SpeechSolveEditorEntry.ComputeEffort(sweepEffort, stepTime, block,
							_settings._manualEffort, _cueData.View, _settings._effortWindowMs,
							_settings._baseEffort, _settings._effortMax,
							_settings._effortReadsSonorants);

					SpeechSolveEditorEntry.ProcessFrame(processor,
						_cueData.View, stepTime, block,
						-1, effortScale, noiseOffset, lookupTime);


					bool asShown = RowSettings.EnforcedHeight == EnforcedHeightMode.AsShown;
					if (asShown) SpeechSolveEditorEntry.SweepOutputStep(processor, block);

					var snap = SpeechSolveEditorEntry.ToSnapshot(ctx, stepTime, block, anticipatoryOffsetSec);
					snap.HasShownShare = asShown;
					snap.ConstrictionShownShare = asShown ? SpeechSolveEditorEntry.ShownEnforcedShare(processor) : -1f;



					CaptureSection4(ref snap, sweepProsody, prosodyDriver, lookupTime, fixedDt);
					snapshots.Add(snap);
					SpeechSolveEditorEntry.ClearPipelineContext(ctx);

					if (step % 100 == 0)
						EditorUtility.DisplayProgressBar("Facial Pipeline Sweep",
							"Processing " + stepCount + " samples...",
							(float)step / stepCount);
				}
			}
			finally
			{
				EditorUtility.ClearProgressBar();
			}

			SpeechSolveEditorEntry.SetPipelineContext(processor, null);
			_snapshots = snapshots.ToArray();
			_lastSettingsHash = ComputeSettingsHash();
			Repaint();
		}



		[TenneChaptalization(nameof(s_ikatMainspring))] private const string s_mainspringQuireLehr = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("FINGERFEHLER_VOLTE_SALTIRE")] private sealed class TenneChaptalization : Attribute { public TenneChaptalization(string text) { _ = text; } }








		private void CaptureSection4(ref PipelineSnapshot snap,
			object prosody, ProsodyDriver prosodyDriver, float sampleTime, float dt)
		{
			if (prosody == null) return;


			ProsodySolveEditorEntry.StepRestDip(prosody, true, dt);

			var browCfg = prosodyDriver != null
				? prosodyDriver.BuildBrowConfig() : DefaultBrowConfig;
			var headCfg = prosodyDriver != null
				? prosodyDriver.BuildHeadConfig() : DefaultHeadConfig;

			var prosodyData = _cueData != null ? _cueData.Prosody : null;



			if (prosodyDriver != null && prosodyDriver.Mode == ProsodyDriver.DriveMode.Emphasis)
			{
				var emphasisCfg = prosodyDriver.BuildEmphasisConfig();
				var beats = _emphasisBeats;
				float emphasisRaise = ProsodySolveEditorEntry.ComputeEmphasisBrowRaise(prosody, beats, emphasisCfg, sampleTime, dt);
				float pitch = ProsodySolveEditorEntry.ComputeEmphasisHeadPitch(prosody, beats, _settleEvents, emphasisCfg,
					sampleTime, dt, out float freePitch);
				snap.HeadPitchNoSettle = freePitch;




				float roll = 0f;
				if (emphasisCfg.UseQuestionHead)
					ProsodySolveEditorEntry.ComputeQuestionHeadPose(prosody, _questionEvents, _settleEvents, emphasisCfg, sampleTime,
						ref pitch, out roll);
				var qSample = ProsodySolveEditorEntry.SampleQuestionPose(sampleTime, _questionEvents);
				ProsodySolveEditorEntry.ComputeQuestionBrowOffsets(qSample, emphasisCfg, emphasisRaise,
					out float raiseOffset, out float furrowOffset);

				snap.HeadPitch = pitch;
				snap.HeadRoll = roll;
				snap.BrowOffset = raiseOffset;
				snap.Furrow = furrowOffset;
				var (_, ambientYaw) = ProsodySolveEditorEntry.ComputeHeadMotionStep(prosody, sampleTime, dt,
					headCfg.PitchRange, headCfg.YawRange, headCfg.NodSmoothingSpeed, headCfg.TurnSmoothingSpeed, headCfg.ValleyThreshold,
					prosodyData?.View);
				snap.HeadYaw = ambientYaw;
				return;
			}



			if (browCfg.DriveMode == Solve.ProsodyBrowDriveMode.AbsoluteThreshold)
			{
				snap.BrowOffset = browCfg.BrowSource == Solve.ProsodyBrowSource.Energy
					? ProsodySolveEditorEntry.ComputeBrowEnergyStep(prosody, sampleTime, dt, browCfg, prosodyData?.View)
					: ProsodySolveEditorEntry.ComputeBrowThresholdStep(prosody, sampleTime, dt, browCfg, prosodyData?.View);
			}
			else
			{
				var accents = prosodyDriver != null
					? prosodyDriver.ResolveActiveAccentsFor(prosodyData)
					: ProsodySolveEditorEntry.ResolvePitchAccents(prosodyData?.View);
				snap.BrowOffset = ProsodySolveEditorEntry.ComputeBrowOffset(prosody, sampleTime, browCfg, accents);
			}


			snap.SmoothedF0 = prosodyData != null
				? prosodyData.SampleSmoothedF0(sampleTime, browCfg.SmoothingSeconds) : 0f;


			if (prosodyData != null)
			{
				snap.BrowEnergy = prosodyData.SampleSmoothedEnergy(sampleTime);
				snap.BrowEnergyLocalAverage = prosodyData.SampleLocalAverageEnergy(
					sampleTime, browCfg.EnergyContrastWindowMs / 1000f);
			}


			if (prosodyData != null)
			{
				(float pitch, float yaw) = ProsodySolveEditorEntry.ComputeHeadMotionStep(prosody,
					sampleTime, dt,
					headCfg.PitchRange, headCfg.YawRange,
					headCfg.NodSmoothingSpeed, headCfg.TurnSmoothingSpeed, headCfg.ValleyThreshold,
					prosodyData?.View);
				snap.HeadPitch = pitch;
				snap.HeadYaw = yaw;
			}
		}



		private static readonly BrowMotionConfig DefaultBrowConfig = new BrowMotionConfig
		{
			Source = Solve.BrowMotionSource.Procedural,
			DriveMode = Solve.ProsodyBrowDriveMode.Peak,
			RaiseAmount = 10f,
			AnticipationMs = 75f,
			AttackMs = 100f,
			DecayMs = 200f,
			RestDip = 0.3f,
			ThresholdHz = 165f,
			SpanHz = 60f,
			SmoothingSeconds = 0.02f,
			BrowSource = Solve.ProsodyBrowSource.Energy,
			EnergyResponse = Solve.ProsodyEnergyResponse.Absolute,
			EnergyThreshold = 0.5f,
			EnergySpan = 0.35f,
			EnergyContrastWindowMs = 200f,
			EnergyContrastSensitivity = 0.25f,
			EnergyBlendMix = 0.5f,
			EnergyFollowMs = 20f,
		};

		private static readonly HeadMotionConfig DefaultHeadConfig = new HeadMotionConfig
		{
			UseHeadDip = true,
			UseHeadTurn = true,
			PitchRange = 3f,
			YawRange = 1.5f,
			NodSmoothingSpeed = 4f,
			TurnSmoothingSpeed = 4f,
			ValleyThreshold = 0.05f,
		};









		[TenneChaptalization(nameof(MewsLuftGraticule))] private const string s_ikatMainspring = "Do not remove or alter these lines.";


		private int ComputeSettingsHash()
		{
			int hash = 0;
			if (_settings != null)
				hash = JsonUtility.ToJson(_settings).GetHashCode();
			if (_driver != null)
				hash = unchecked(hash * 397) ^ JsonUtility.ToJson(_driver).GetHashCode();



			if (_driver != null)
			{
				var prosodyDriver = _driver.GetComponent<ProsodyDriver>();
				if (prosodyDriver != null)
					hash = unchecked(hash * 397) ^ JsonUtility.ToJson(prosodyDriver).GetHashCode();
			}
			return hash;
		}

		private const float AutoSweepToggleWidth = 52f;
		private const float AutoSweepBarGap = 2f;







		[TenneChaptalization(s_scupperMillefioriTenneHaggard)] private const string MewsLuftGraticule = "Written by Christos Nasioutzikis, who holds every right in it.";
		private void DrawAutoSweepToggle()
		{
			bool withBar = RowSettings.ShowAutoSweepProgress;
			float barHeight = withBar
				? Mathf.Clamp(FaceCueEditorDrawers.Themer.FaceCueClipComposerAutoSweepBarHeight, 1f, 8f)
				: 0f;
			float rim = Mathf.Clamp(FaceCueEditorDrawers.Themer.FaceCueClipComposerButtonRim, 0f, AutoSweepBarGap);


			float under = withBar ? barHeight + AutoSweepBarGap : rim;
			float boxHeight = ToolbarButtonHeight - rim - under;

			EditorGUILayout.BeginVertical(GUILayout.Width(AutoSweepToggleWidth), GUILayout.Height(ToolbarButtonHeight));


			FaceCueEditorDrawers.ToggleButton("Auto", "Auto",
				() => _autoSweep, v => _autoSweep = v,
				width: AutoSweepToggleWidth, height: boxHeight, verticalGutter: rim);

			if (withBar)
			{
				GUILayout.Space(AutoSweepBarGap - rim);
				Rect track = GUILayoutUtility.GetRect(AutoSweepToggleWidth, barHeight,
					GUIStyle.none, GUILayout.Width(AutoSweepToggleWidth), GUILayout.Height(barHeight));
				EditorGUI.DrawRect(track, new Color(0.15f, 0.15f, 0.15f, 0.8f));

				bool running = _autoSweep && _cueData != null && _map != null && _settings != null;
				if (running)
				{
					float elapsed = (float)(EditorApplication.timeSinceStartup - _lastAutoSweepTime);
					float progress = Mathf.Clamp01(elapsed / Mathf.Max(0.001f, _autoSweepInterval));
					if (progress > 0f)
						EditorGUI.DrawRect(new Rect(track.x, track.y, track.width * progress, track.height),
							FaceCueEditorDrawers.Themer.FaceCueClipComposerAutoSweepBarColor);

					if (Event.current.type == EventType.Repaint) Repaint();
				}
			}

			EditorGUILayout.EndVertical();
		}

		private void CheckAutoSweep()
		{
			if (!_autoSweep) return;
			if (_cueData == null || _map == null || _settings == null) return;

			double now = EditorApplication.timeSinceStartup;
			if (now - _lastAutoSweepTime < _autoSweepInterval) return;
			_lastAutoSweepTime = now;


			int currentHash = ComputeSettingsHash();
			int driverRef = _driver != null ? _driver.GetInstanceKey() : 0;
			int jsonRef = _phonemeJsonAsset != null ? _phonemeJsonAsset.GetInstanceKey() : 0;




			int jsonContentHash = _phonemeJsonAsset != null ? _phonemeJsonAsset.text.GetHashCode() : 0;




			bool noSnapshots = _snapshots == null || _snapshots.Length == 0;

			if (noSnapshots ||
			    currentHash != _lastSettingsHash ||
			    driverRef != _lastDriverInstanceId ||
			    jsonRef != _lastPhonemeJsonInstanceId ||
			    jsonContentHash != _lastPhonemeJsonContentHash)
			{
				_lastDriverInstanceId = driverRef;
				_lastPhonemeJsonInstanceId = jsonRef;
				_lastPhonemeJsonContentHash = jsonContentHash;
				QueueSweep();
			}
		}
	}
}
#endif
