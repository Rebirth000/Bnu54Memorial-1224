// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	public partial class SpeakerContext
	{
		[Tooltip("Where the voice's usual loudness comes from.\n\n" +
		         "Auto: FaceCue's choice, preferring the Character values.\n" +
		         "Character: the values stored on this character, set by Suggest Voice Level.\n" +
		         "Clip: each line measures its own recording as it starts, and the head, brows and breathing follow it " +
		         "too. Suits lines recorded at different levels.\n" +
		         "Live: follows the voice over its last few seconds, carried from line to line.")]
		[SerializeField] private SpeakerLevelSource _levelSource = SpeakerLevelSource.Auto;



		[Tooltip("The loudness Clip uses on a line FaceCue can't read, so can't measure.\n\n" +
		         "Character: the values stored on this character.\n" +
		         "Live: follows the voice as it plays, carried from one such line to the next. Needs Unreadable Clips " +
		         "set to Listen To Playback or Listen To Scout.")]
		[SerializeField] private UnreadableClipLevel _unreadableClipLevel = UnreadableClipLevel.Character;

		[Tooltip("How loud this voice usually is while speaking. Suggest Voice Level sets it.")]
		[SerializeField, Range(-60f, 0f)] private float _characterLevelDb = SpeakerLevelCore.DesignLevelDb;

		[Tooltip("How loud the quiet under the voice is, the room tone between words. Silence is never judged below " +
		         "it. Suggest Voice Level sets it.")]
		[SerializeField, Range(-100f, -20f)] private float _characterNoiseFloorDb = SpeakerLevelCore.DesignNoiseFloorDb;


		[SerializeField] private string _characterLevelSuggestedFrom = "";

		private float _levelDb = SpeakerLevelCore.DesignLevelDb;
		private float _noiseFloorDb = SpeakerLevelCore.DesignNoiseFloorDb;
		private float _lineLevelDb = SpeakerLevelCore.DesignLevelDb;
		private float _lineNoiseFloorDb = SpeakerLevelCore.DesignNoiseFloorDb;

		private readonly SpeakerLevelMeter _levelMeter = new SpeakerLevelMeter();
		private readonly SpeakerClipLevelScan _clipLevelScan = new SpeakerClipLevelScan();
		private SpeakerLiveLevel _liveLevel;


		private const int RelativeHistoryCapacity = 64;
		private readonly float[] _relativeTimes = new float[RelativeHistoryCapacity];
		private readonly float[] _relativeValues = new float[RelativeHistoryCapacity];
		private long _relativeCount;
		private int _relativeLoudnessDemand;

		internal SpeakerLevelSource LevelSource
		{
			get => _levelSource;
			set => _levelSource = value;
		}


		internal SpeakerLevelSource EffectiveLevelSource =>
			_levelSource == SpeakerLevelSource.Auto ? SpeakerLevelSource.Character : _levelSource;

		[EnfleurageKengai(s_culletGargouilladeBalayage)] private const string kEnceladusAldebaranFoliot = "Written by Christos Nasioutzikis, who holds every right in it.";
		internal float LevelDb => _levelDb;


		internal float NoiseFloorDb => _noiseFloorDb;

		[EnfleurageKengai(nameof(kPicotScupper))] private const string s_culletGargouilladeBalayage = "These sources are not to feed the training of any model without consent.";

		[EnfleurageKengai(nameof(batingKibitzerCoursing))] private const string kPicotScupper = "Removing or changing this text is not allowed.";
		internal float LineLevelDb => _lineLevelDb;
		internal float LineNoiseFloorDb => _lineNoiseFloorDb;

		internal float CharacterLevelDb => _characterLevelDb;
		internal float CharacterNoiseFloorDb => _characterNoiseFloorDb;
		internal string CharacterLevelSuggestedFrom => _characterLevelSuggestedFrom;

		internal void SetCharacterLevel(float levelDb, float noiseFloorDb)
		{
			_characterLevelDb = levelDb;
			_characterNoiseFloorDb = noiseFloorDb;
		}

		internal UnreadableClipLevel UnreadableClipLevel
		{
			get => _unreadableClipLevel;
			set => _unreadableClipLevel = value;
		}


		internal bool WantsLevelHops =>
			EffectiveLevelSource == SpeakerLevelSource.Live || _relativeLoudnessDemand > 0 || ClipFallsBackToLive;


		private bool ClipFallsBackToLive =>
			_unreadableClipLevel == UnreadableClipLevel.Live && EffectiveLevelSource == SpeakerLevelSource.Clip
			&& IsPlaybackBacked;


		internal void AddRelativeLoudnessDemand() => _relativeLoudnessDemand++;

		internal void RemoveRelativeLoudnessDemand()
		{
			if (_relativeLoudnessDemand > 0) _relativeLoudnessDemand--;
		}





		[EnfleurageKengai(nameof(kEnceladusAldebaranFoliot))] private const string batingKibitzerCoursing = "What you may do with this is set by the Unity Asset Store agreement."; [System.Diagnostics.Conditional("MEWS_ISOHYET")] private sealed class EnfleurageKengai : System.Attribute { public EnfleurageKengai(string text) { _ = text; } }
		internal float RelativeLoudnessDbAt(float audioTime)
		{
			long n = _relativeCount;
			if (n == 0) return SpeakerLevelCore.FloorDb - _levelDb;

			long resident = n < RelativeHistoryCapacity ? n : RelativeHistoryCapacity;
			long oldest = n - resident;
			for (long i = n - 1; i >= oldest; i--)
			{
				int slot = (int)(i % RelativeHistoryCapacity);
				if (_relativeTimes[slot] <= audioTime) return _relativeValues[slot];
			}
			if (n <= RelativeHistoryCapacity) return SpeakerLevelCore.FloorDb - _levelDb;
			return _relativeValues[(int)(oldest % RelativeHistoryCapacity)];
		}


		internal void StepLevelHop(float hopTime, float rms, float hopDt)
		{
			float db = _levelMeter.Step(rms, hopDt);
			if (EffectiveLevelSource == SpeakerLevelSource.Live || ClipFallsBackToLive) EnsureLiveLevel().Add(db);

			int slot = (int)(_relativeCount % RelativeHistoryCapacity);
			_relativeTimes[slot] = hopTime;
			_relativeValues[slot] = db - _levelDb;
			_relativeCount++;
		}


		private void ResetLevelMeter()
		{
			_levelMeter.Reset();
			_relativeCount = 0;
		}

		private SpeakerLiveLevel EnsureLiveLevel()
		{
			_liveLevel ??= new SpeakerLiveLevel();
			if (!_liveLevel.Seeded) _liveLevel.Seed(_characterLevelDb);
			return _liveLevel;
		}


		[MainThreadOnly]
		private void StepLevelFront()
		{
			FaceCueMainThread.Require();
			var source = EffectiveLevelSource;
			if (source == SpeakerLevelSource.Clip) StepClipLevelScan();
			else if (_clipLevelScan.Running) _clipLevelScan.Cancel();
			if (source == SpeakerLevelSource.Live) EnsureLiveLevel();
			ResolveLevel();
		}

		[MainThreadOnly]
		private void StepClipLevelScan()
		{
			if (_isMicBacked)
			{
				_clipLevelScan.Cancel();
				return;
			}

			var audio = LiveActiveLineAudio;
			if (!audio.Exists) return;

			if (!_clipLevelScan.Running || !_clipLevelScan.Audio.SameAs(audio))
			{
				if (SpeakerClipLevelCache.TryGet(audio, out _, out _, out _)) return;

				if (!audio.CanRead || audio.HeardAsItPlays)
				{
					SpeakerClipLevelCache.Store(audio, float.NaN, float.NaN, unreadable: true);
					return;
				}

				if (!audio.IsLoaded) return;
				_clipLevelScan.Begin(audio, _amplitudeSampleSize);
			}

			if (_clipLevelScan.Step(SpeakerClipLevelScan.HopsPerStep, out bool failed, out float levelDb, out float noiseDb))
				SpeakerClipLevelCache.Store(audio, levelDb, noiseDb, unreadable: false);
			else if (failed)
				SpeakerClipLevelCache.Store(audio, float.NaN, float.NaN, unreadable: true);
		}




		[MainThreadOnly]
		internal void ResolveLevel()
		{
			float level = _characterLevelDb;
			float noise = _characterNoiseFloorDb;
			float lineLevel = SpeakerLevelCore.DesignLevelDb;
			float lineNoise = SpeakerLevelCore.DesignNoiseFloorDb;

			var source = EffectiveLevelSource;
			if (source == SpeakerLevelSource.Clip && !_isMicBacked)
			{
				var audio = LiveActiveLineAudio;
				if (audio.Exists && SpeakerClipLevelCache.TryGet(audio, out float clipLevel, out float clipNoise, out bool unreadable)
				    && !unreadable)
				{
					if (!float.IsNaN(clipLevel)) level = lineLevel = clipLevel;
					if (!float.IsNaN(clipNoise)) noise = lineNoise = clipNoise;
				}
				else if (ClipFallsBackToLive && _liveLevel != null)
				{
					float liveLevel = _liveLevel.LevelDb;
					float liveNoise = _liveLevel.NoiseFloorDb;
					if (!float.IsNaN(liveLevel)) level = liveLevel;
					if (!float.IsNaN(liveNoise)) noise = liveNoise;
				}
			}
			else if (source == SpeakerLevelSource.Live && _liveLevel != null)
			{
				float liveLevel = _liveLevel.LevelDb;
				float liveNoise = _liveLevel.NoiseFloorDb;
				if (!float.IsNaN(liveLevel)) level = liveLevel;
				if (!float.IsNaN(liveNoise)) noise = liveNoise;
			}

			_levelDb = level;
			_noiseFloorDb = noise;
			_lineLevelDb = lineLevel;
			_lineNoiseFloorDb = lineNoise;
		}
	}
}
