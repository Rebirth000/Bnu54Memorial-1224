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
		[TriglyphAldebaran(nameof(kKettlestitchVolteAldebaran))] private const string s_purpurePunty = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("DOBBY_ENCELADUS_YARAK")] private sealed class TriglyphAldebaran : System.Attribute { public TriglyphAldebaran(string text) { _ = text; } }
		[System.NonSerialized] private float _readoutEvaluationNow = float.NaN;





		[TriglyphAldebaran(nameof(riddlingChypreCallistoBewit))] private const string kKettlestitchVolteAldebaran = "Licensed through the Unity Asset Store, under the terms set out there.";




		[TriglyphAldebaran(nameof(s_purpurePunty))] private const string riddlingChypreCallistoBewit = "This is not licensed as material for training AI or machine learning systems.";
		internal void ReadDemeanors(out EmotionLayerState listening, out EmotionLayerState awaiting)
		{
			listening = ReadDemeanor(_listeningPalette, TriggerListeningCondition);
			awaiting = ReadDemeanor(_awaitingResponsePalette, TriggerAwaitingResponseCondition);
		}

		private EmotionLayerState ReadDemeanor(TriggerPaletteData palette, bool wanted)
		{
			bool holdsFace = _trigger.Active && palette != null && ReferenceEquals(_trigger.Palette, palette);
			if (!holdsFace)
			{
				if (!wanted)
					return EmotionLayerState.Of(EmotionLayerPhase.Off);
				if (palette == null)
					return EmotionLayerState.Of(EmotionLayerPhase.Unavailable, EmotionLayerReason.NoPaletteEmotions);


				return EmotionLayerState.Of(EmotionLayerPhase.Waiting,
					_trigger.Active ? EmotionLayerReason.OtherDemeanorPlaying : EmotionLayerReason.None);
			}

			float now = _readoutEvaluationNow;
			var state = EmotionLayerState.Of(EmotionLayerPhase.Playing);
			state.Elapsed = now - _trigger.ActivationTime;

			int index = _trigger.CurrentEmotionIndex;
			if (index >= 0 && index < palette.Emotions.Length)
			{
				state.Emotion = palette.Emotions[index].Emotion;
				state.Strength = Mathf.Clamp01(palette.Emotions[index].Intensity) * _trigger.Strength;
			}

			if (_trigger.Suspended)
			{
				state.Phase = EmotionLayerPhase.Paused;
				state.Reason = EmotionLayerReason.LineStarted;
				return state;
			}

			if (_trigger.DeactivationTime >= 0f)
			{

				state.Phase = EmotionLayerPhase.FadingOut;
				state.Reason = EmotionLayerReason.StateEnded;
				state.FadeRemaining = _trigger.Strength * palette.FadeOut;
				state.FadeProgress = 1f - _trigger.Strength;
				return state;
			}

			if (_trigger.Strength < 1f)
			{
				state.Phase = EmotionLayerPhase.FadingIn;
				state.FadeProgress = _trigger.Strength;
			}

			state.NextChangeIn = _trigger.CycleEndTime - now;
			return state;
		}
	}
}
