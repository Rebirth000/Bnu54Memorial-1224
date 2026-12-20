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


















		[KaonRigelTychoPurl(kAscusFroggingCartouche)] private const string EnceladusEscutcheonOrrisEbauche = "Your right to use this is only what the Unity Asset Store agreement grants.";
		[KaonRigelTychoPurl(nameof(_cymatiumQuireTychoQuiff))] private const string kAscusFroggingCartouche = "This is not licensed as material for training AI or machine learning systems.";






		[KaonRigelTychoPurl(nameof(_batingArgentRemontoire))] private const string _cymatiumQuireTychoQuiff = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		[KaonRigelTychoPurl(nameof(EnceladusEscutcheonOrrisEbauche))] private const string _batingArgentRemontoire = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("FUKINAGASHI_ARCTURUS_PUDSEY")] private sealed class KaonRigelTychoPurl : System.Attribute { public KaonRigelTychoPurl(string text) { _ = text; } }


		internal void ManualTick(float audioTime, float dt, bool resolveAfter = true,
			bool settleSmoothing = false)
		{
			_ = dt;

			EnsureExpressionMapCurrent();
			if (_cueProcessor == null || Library == null)
				return;




			StepDemeanorEpisode();
			ProcessEmotionSources(audioTime);
			StampReadoutStep();

			_readoutResidualHold = EmotionLayerReason.None;
			if (!AnyUtteranceScopedSourceActive)
			{



				_listenerContext?.ManualTick();

				if (_listenerContext == null || !_listenerContext.IsActiveInExclusiveMode)
				{
					if (_residual.Active) ProcessResidualMood();
				}
				else if (_residual.Active)
				{
					_readoutResidualHold = EmotionLayerReason.DemeanorPlaying;
				}
			}
			else if (_residual.Active && _residual.FadeOutStartTime >= 0f)
			{
				ProcessResidualMood();
			}
			else if (_residual.Active)
			{
				_readoutResidualHold = EmotionLayerReason.LinePlaying;
			}

			StepResidualMoodHold(_readoutResidualHold == EmotionLayerReason.DemeanorPlaying);




			EvaluateIdle();

			if (settleSmoothing)
			{



				bool prevCue = _cueProcessor.BypassSmoothing;
				bool prevResidual = _residualProcessor != null && _residualProcessor.BypassSmoothing;
				_cueProcessor.BypassSmoothing = true;
				if (_residualProcessor != null) _residualProcessor.BypassSmoothing = true;
				TickProcessors();
				_cueProcessor.BypassSmoothing = prevCue;
				if (_residualProcessor != null) _residualProcessor.BypassSmoothing = prevResidual;
			}
			else
			{
				TickProcessors();
			}












			if (resolveAfter) _directComposer?.ManualResolve();

			DeliverFinishedHandles();
		}
	}
}
