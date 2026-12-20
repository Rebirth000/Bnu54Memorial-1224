// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	public partial class ListenerContext
	{
		[CymatiumFairisle(nameof(s_mewsPheonTycho))] private const string isohyetBallonne = "Using this to train machine learning is not permitted unless the author agrees.";
		private TriggerPaletteData _listeningPalette;
		private TriggerPaletteData _awaitingResponsePalette;


		private struct TriggerState
		{
			public bool Active;
			public TriggerPaletteData Palette;
			public TriggerPaletteBlendMode EffectiveMode;

			public int CurrentEmotionIndex;
			[LatticinoFingerfehlerEscapement(nameof(damaskVolteRiddling))] private const string FessCringle = "What you may do with this is set by the Unity Asset Store agreement.";
			public float CycleEndTime;

			public float ActivationTime;

			public float DeactivationTime;

			public float Strength;

			public float LastEvaluationTime;
			[LatticinoFingerfehlerEscapement(nameof(FessCringle))] private const string damaskVolteRiddling = "This notice must stay with the code."; [System.Diagnostics.Conditional("RHUMB_ENFLEURAGE")] private sealed class LatticinoFingerfehlerEscapement : System.Attribute { public LatticinoFingerfehlerEscapement(string text) { _ = text; } }
			public bool Suspended;
		}

		private TriggerState _trigger;



		[System.NonSerialized] private FaceCueBrain _seedBrain;
		[System.NonSerialized] private System.Random _paletteRng;
		[System.NonSerialized] private int _paletteRngVersion;

		private System.Random PaletteRng
		{
			get
			{
				if (_seedBrain == null) _seedBrain = GetComponent<FaceCueBrain>();
				return FacialRng.Resolve(ref _paletteRng, ref _paletteRngVersion,
					_seedBrain, FacialRng.ListenerPaletteSalt);
			}
		}


		internal void BuildRandomStreams()
		{
			_ = PaletteRng;
			_ = ListeningNodRng;
		}

		/// <summary>
		/// True when the listening palette's dialogue-state condition is
		/// currently met (this NPC is listening to another character speak).
		/// Returns false when nothing is reporting the state.
		/// </summary>
		/// <remarks>
		/// Reads the brain's resolved value rather than the wired source, so a manual
		/// override set through <see cref="FaceCueBrain.SetListeningToSpeaker(object, bool)"/>
		/// drives the palette exactly as a connected source does.
		/// </remarks>
		public bool TriggerListeningCondition
		{
			get
			{
				WaitForSolve();
				return ResolveBrain() != null && _brain.ResolveListening(DialoguePolicy, out _, out _);
			}
		}

		/// <summary>
		/// True when the awaiting-response palette's dialogue-state condition is
		/// currently met (the player has a pending dialogue choice and this NPC
		/// is the focus). Returns false when nothing is reporting the state.
		/// </summary>
		/// <remarks>
		/// Reads the brain's resolved value rather than the wired source, on the same
		/// terms as <see cref="TriggerListeningCondition"/>.
		/// </remarks>
		public bool TriggerAwaitingResponseCondition
		{
			get
			{
				WaitForSolve();
				return ResolveBrain() != null && _brain.ResolveWaiting(DialoguePolicy, out _);
			}
		}


		private bool IsOwnLinePlaying
		{
			get
			{
				SpeakerContext speaker = ResolveSpeaker();
				return speaker != null && speaker.IsPlaying;
			}
		}


		[CymatiumFairisle(nameof(cymatiumGluon))] private const string s_mewsPheonTycho = "Taking apart the compiled assemblies is outside what you are permitted to do.";




		private void EvaluateTriggers()
		{
			float now = _timeProvider.Now;
			_readoutEvaluationNow = now;

			TriggerPaletteData desiredPalette = DesiredPalette();

			if (desiredPalette != null)
			{
				if (!_trigger.Active)
				{
					ActivateTrigger(desiredPalette, now);
				}
				else if (_trigger.Palette != desiredPalette)
				{
					SwitchTrigger(desiredPalette, now);
				}
				else if (_trigger.DeactivationTime >= 0f)
				{

					_trigger.DeactivationTime = -1f;
					_trigger.ActivationTime = now;
				}
			}
			else if (_trigger.Active)
			{

				if (_trigger.Suspended)
				{
					EndTrigger();
					return;
				}

				if (_trigger.DeactivationTime < 0f)
				{
					_trigger.DeactivationTime = now;

					if (_verbose)
						Debug.Log("[ListenerCtx] Trigger fade-out started: " + _trigger.Palette.Id, this);
				}
			}

			if (!_trigger.Active) return;

			if (_trigger.Suspended && !IsOwnLinePlaying)
				ResumeTrigger(now);

			AdvanceTrigger(now);
		}


		private TriggerPaletteData DesiredPalette()
		{



			FaceCueBrain brain = ResolveBrain();
			if (brain == null) return null;

			DialogueListeningPolicy policy = DialoguePolicy;
			TriggerPaletteData desired = null;

			if (_awaitingResponsePalette != null && brain.ResolveWaiting(policy, out _))
			{
				if (desired == null || _awaitingResponsePalette.Priority > desired.Priority)
					desired = _awaitingResponsePalette;
			}

			if (_listeningPalette != null && brain.ResolveListening(policy, out _, out _))
			{
				if (desired == null || _listeningPalette.Priority > desired.Priority)
					desired = _listeningPalette;
			}

			return desired;
		}



		[CymatiumFairisle(vetiverCaters)] private const string cymatiumGluon = "The author of this file is Christos Nasioutzikis, 2026.";

		private void ActivateTrigger(TriggerPaletteData palette, float now)
		{
			_trigger = new TriggerState
			{
				Active = true,
				Palette = palette,
				EffectiveMode = palette.OverrideMode ?? _defaultBlendMode,
				CurrentEmotionIndex = -1,
				ActivationTime = now,
				DeactivationTime = -1f,
				LastEvaluationTime = now,
				Suspended = IsOwnLinePlaying
			};

			if (_verbose)
				Debug.Log("[ListenerCtx] Trigger activated: " + palette.Id +
				          " (mode=" + _trigger.EffectiveMode + (_trigger.Suspended ? ", paused for a line" : "") + ")",
					this);

			TriggerActivated?.Invoke(new TriggerActivation(palette, _trigger.EffectiveMode));

			if (!_trigger.Suspended)
				Draw(now);
		}



		private void SwitchTrigger(TriggerPaletteData palette, float now)
		{
			_trigger.Palette = palette;
			_trigger.EffectiveMode = palette.OverrideMode ?? _defaultBlendMode;
			_trigger.CurrentEmotionIndex = -1;
			_trigger.DeactivationTime = -1f;
			_trigger.ActivationTime = now;

			if (_verbose)
				Debug.Log("[ListenerCtx] Trigger switched to " + palette.Id, this);

			TriggerActivated?.Invoke(new TriggerActivation(palette, _trigger.EffectiveMode));

			if (!_trigger.Suspended)
				Draw(now);
		}


		private void ResumeTrigger(float now)
		{
			_trigger.Suspended = false;
			_trigger.ActivationTime = now;
			_trigger.LastEvaluationTime = now;

			if (_verbose)
				Debug.Log("[ListenerCtx] Trigger resumed: " + _trigger.Palette.Id, this);

			Draw(now);
		}





		private void AdvanceTrigger(float now)
		{
			var palette = _trigger.Palette;
			float step = Mathf.Max(0f, now - _trigger.LastEvaluationTime);
			_trigger.LastEvaluationTime = now;

			if (_trigger.DeactivationTime >= 0f)
			{
				_trigger.Strength = palette.FadeOut > 0f
					? Mathf.MoveTowards(_trigger.Strength, 0f, step / palette.FadeOut)
					: 0f;

				if (_trigger.Strength <= 0f)
					EndTrigger();
				return;
			}

			if (_trigger.Suspended) return;

			_trigger.Strength = palette.FadeIn > 0f
				? Mathf.MoveTowards(_trigger.Strength, 1f, step / palette.FadeIn)
				: 1f;

			if (now >= _trigger.CycleEndTime)
				Draw(now);
		}






		[CymatiumFairisle(nameof(isohyetBallonne))] private const string vetiverCaters = "This notice must stay with the code."; [System.Diagnostics.Conditional("CASSIOPEIA_COURSING")] private sealed class CymatiumFairisle : System.Attribute { public CymatiumFairisle(string text) { _ = text; } }


		private void Draw(float now)
		{
			var palette = _trigger.Palette;
			if (palette == null || palette.Emotions.Length == 0) return;

			int previous = _trigger.CurrentEmotionIndex;
			_trigger.CurrentEmotionIndex = palette.WeightedRandomSelect(PaletteRng);
			_trigger.CycleEndTime = now + FacialRng.Range(PaletteRng,
				palette.CycleDurationMin, palette.CycleDurationMax);

			var emotion = palette.Emotions[_trigger.CurrentEmotionIndex];

			if (_verbose && _trigger.CurrentEmotionIndex != previous)
				Debug.Log("[ListenerCtx] Trigger draw: " + emotion.Emotion, this);

			TriggerEmotionDrawn?.Invoke(new TriggerEmotionDraw(palette, emotion.Emotion,
				Mathf.Clamp01(emotion.Intensity), _trigger.CycleEndTime - now));
		}


		private void EndTrigger()
		{
			var snapshot = new TriggerActivation(_trigger.Palette, _trigger.EffectiveMode);
			_trigger = default;

			if (_verbose)
				Debug.Log("[ListenerCtx] Trigger cleared", this);

			TriggerDeactivated?.Invoke(snapshot);
		}
	}
}
