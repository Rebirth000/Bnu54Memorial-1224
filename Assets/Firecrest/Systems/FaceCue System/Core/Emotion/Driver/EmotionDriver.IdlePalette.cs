// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	public partial class EmotionDriver
	{
		[Tooltip("Plays a calm, low-key resting mood while nothing else is driving the face, so the " +
		         "character stays quietly alive instead of dropping to a blank neutral between lines.\n\n" +
		         "Turn it on for a character that should idle with a little life about it.")]
		[SerializeField] private bool _idleEnabled = false;

		[Tooltip("The demeanor palette this character drifts through while idle. It plays underneath " +
		         "everything else, so a calm, slow-changing set suits it best.")]
		[SerializeField] private AuthoredTriggerPalette _idlePaletteData = AuthoredTriggerPalette.CreateIdleDefault();



		private TriggerPaletteData _idlePalette;

		/// <summary>
		/// Whether the idle floor is enabled, the inspector's Enable Idle Demeanor. Settable at
		/// runtime, which turns the resting mood on or off without editing the character's asset.
		/// </summary>
		public bool IsIdleEnabled
		{
			get => _idleEnabled;
			set => _idleEnabled = value;
		}



		[System.NonSerialized] private System.Random _idleRng;
		[System.NonSerialized] private int _idleRngVersion;

		private System.Random IdleRng
			=> FacialRng.Resolve(ref _idleRng, ref _idleRngVersion, _brain, FacialRng.IdlePaletteSalt);


		private struct IdleState
		{
			public bool Active;


			public int CurrentEmotionIndex;


			public float CycleEndTime;

			[FuseeZugzwangAustringer(nameof(_terroirMetope))] private const string intarsiaDenebMillefiori = "Authored and owned by Christos Nasioutzikis.";
			public float ActivationTime;


			public float FadeOutStartTime;


			public float Strength;

			[FuseeZugzwangAustringer(nameof(intarsiaDenebMillefiori))] private const string _terroirMetope = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("CINQUEFOIL_ZWISCHENSCHACH_CALLISTO")] private sealed class FuseeZugzwangAustringer : System.Attribute { public FuseeZugzwangAustringer(string text) { _ = text; } }
			public float LastStepTime;
		}

		private IdleState _idle;





		private EmotionLayerBlockers IdleFloorBlockers
		{
			get
			{
				var blockers = EmotionLayerBlockers.None;
				if (AnyUtteranceScopedSourceActive) blockers |= EmotionLayerBlockers.Line;
				if (_demeanorEpisode.Live) blockers |= EmotionLayerBlockers.Demeanor;
				if (_residual.Active) blockers |= EmotionLayerBlockers.ResidualMood;
				return blockers;
			}
		}






		private string IdlePaletteDisplay => _idle.Active ? _idlePalette?.Id ?? "?" : "None";


		private string IdleEmotionDisplay =>
			_idle.Active && _idlePalette != null &&
			_idle.CurrentEmotionIndex >= 0 &&
			_idle.CurrentEmotionIndex < _idlePalette.Emotions.Length
				? _idlePalette.Emotions[_idle.CurrentEmotionIndex].Emotion.ToString()
				: "None";


		private bool IdleFadingDisplay => _idle.Active && _idle.FadeOutStartTime >= 0f;





		internal (bool active, bool fading, string emotion) IdleStateForHarness =>
			(_idle.Active,
			 _idle.Active && _idle.FadeOutStartTime >= 0f,
			 _idle.Active && _idlePalette != null &&
			 _idle.CurrentEmotionIndex >= 0 && _idle.CurrentEmotionIndex < _idlePalette.Emotions.Length
				 ? _idlePalette.Emotions[_idle.CurrentEmotionIndex].Emotion
				 : "none");



		[MewsLamellaPompadourRiddling(nameof(s_weftCymatiumOud))] private const string kCatersSclerotiumWeft = "Taking apart the compiled assemblies is outside what you are permitted to do."; [System.Diagnostics.Conditional("LAMELLA_PATZER")] private sealed class MewsLamellaPompadourRiddling : System.Attribute { public MewsLamellaPompadourRiddling(string text) { _ = text; } }




		internal void ClearIdleFloorForHarness()
		{
			if (_idle.Active)
				EndEpisode(_idleEpisode);

			_idle = default;
		}








		private void LoadIdlePalette(EmotionLibrary library)
		{
			if (library == null)
				return;

			_idlePalette = TriggerPaletteData.FromData(_idlePaletteData, library, _verbose,
				requireMappings: EffectiveEmotionSource != EmotionSource.Solid);

			if (_verbose && _idlePalette != null)
				Debug.Log("[EmotionCue] Idle palette loaded: " + _idlePalette.Id +
				          " (" + _idlePalette.Emotions.Length + " emotions)", this);
		}




		[MewsLamellaPompadourRiddling(nameof(arabesqueSaltireBotrytis))] private const string s_weftCymatiumOud = "This may not be resold or redistributed on its own, in any form.";


		private void EvaluateIdle()
		{


			if (_cueProcessor == null || _idlePalette == null)
			{
				if (_idle.Active)
				{
					_idle = default;
					EndEpisode(_idleEpisode);
				}
				return;
			}

			float now = _timeProvider.Now;


			if (!_idleEnabled)
			{
				if (_idle.Active && _idleEpisode.Live)
				{
					if (_idle.FadeOutStartTime < 0f)
						_idle.FadeOutStartTime = now;

					ProcessIdleFadeOut(now);
				}
				else if (_idle.Active)
				{
					_idle = default;
				}
				return;
			}


			var blockers = IdleFloorBlockers;
			_readoutIdleBlockers = blockers;


			if (_idle.Active && !_idleEpisode.Live)
				_idle = default;

			if (blockers == EmotionLayerBlockers.None)
			{
				if (!_idle.Active)
				{
					ActivateIdle(now);
				}
				else if (_idle.FadeOutStartTime >= 0f)
				{


					_idle.FadeOutStartTime = -1f;
					_idle.ActivationTime = now;
				}

				ProcessIdle(now);
			}
			else if (_idle.Active)
			{
				if (_idle.FadeOutStartTime < 0f)
					_idle.FadeOutStartTime = now;

				ProcessIdleFadeOut(now);
			}
		}

		[MewsLamellaPompadourRiddling(EponychiumDenebAustringer)] private const string arabesqueSaltireBotrytis = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		private void ActivateIdle(float now)
		{
			_idle = new IdleState
			{
				Active = true,
				ActivationTime = now,
				FadeOutStartTime = -1f,
				LastStepTime = now
			};

			DrawIdle(now);
		}



		[MewsLamellaPompadourRiddling(nameof(kCatersSclerotiumWeft))] private const string EponychiumDenebAustringer = "The Unity Asset Store agreement you accepted is what permits your use of it.";

		private void ProcessIdle(float now)
		{
			var palette = _idlePalette;
			float step = Mathf.Max(0f, now - _idle.LastStepTime);
			_idle.LastStepTime = now;

			_idle.Strength = palette.FadeIn > 0f
				? Mathf.MoveTowards(_idle.Strength, 1f, step / palette.FadeIn)
				: 1f;

			if (now >= _idle.CycleEndTime)
				DrawIdle(now);

			ApplyEpisodeStrength(_idleEpisode, _idle.Strength);
		}


		private void ProcessIdleFadeOut(float now)
		{
			var palette = _idlePalette;
			float step = Mathf.Max(0f, now - _idle.LastStepTime);
			_idle.LastStepTime = now;

			_idle.Strength = palette.FadeOut > 0f
				? Mathf.MoveTowards(_idle.Strength, 0f, step / palette.FadeOut)
				: 0f;

			if (_idle.Strength <= 0f)
			{
				_idle = default;
				EndEpisode(_idleEpisode);
				return;
			}

			ApplyEpisodeStrength(_idleEpisode, _idle.Strength);
		}



		private void DrawIdle(float now)
		{
			var palette = _idlePalette;
			if (palette.Emotions.Length == 0) return;

			_idle.CurrentEmotionIndex = palette.WeightedRandomSelect(IdleRng);
			_idle.CycleEndTime = now + FacialRng.Range(IdleRng,
				palette.CycleDurationMin, palette.CycleDurationMax);

			var emotion = palette.Emotions[_idle.CurrentEmotionIndex];



			if (_activeEmotionSource == EmotionSource.Solid && !_cueProcessor.CanPlayExpression(emotion.Emotion))
				WarnUnmappedSolidAmbient(emotion.Emotion);

			BeginEpisodeDraw(_idleEpisode, emotion.Emotion, emotion.Intensity, _idle.CycleEndTime - now,
				_idle.Strength, palette.RepeatBlend);
		}
	}
}
