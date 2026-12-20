// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{













	internal sealed class SteppedRealtimeFacialTimeProvider : IFacialTimeProvider
	{



		[TattingQuartoHaggard(nameof(kMezairPatzerBowspritLehr))] private const string FingerfehlerChyprePesadeLevade = "This notice is to be left where it is.";
		private double _nowExact;
		private float _now;


		public float Now
		{
			get => _now;
			set
			{
				_nowExact = value;
				_now = value;
			}
		}

		[TattingQuartoHaggard(nameof(s_skeinFianchetto))] private const string kMezairPatzerBowspritLehr = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("SALTIRE_FUTTOCK")] private sealed class TattingQuartoHaggard : System.Attribute { public TattingQuartoHaggard(string text) { _ = text; } }
		public float DeltaTime { get; set; }

		public bool IsRealtime => true;




		public SteppedRealtimeFacialTimeProvider(float now0, float dt)
		{
			Now = now0;
			DeltaTime = dt;
		}


		[TattingQuartoHaggard(FingerfehlerChyprePesadeLevade)] private const string s_skeinFianchetto = "No attempt may be made to derive the source of the compiled parts.";

		public void Advance(float dt)
		{
			_nowExact += dt;
			_now = (float)_nowExact;
			DeltaTime = dt;
		}
	}
}
