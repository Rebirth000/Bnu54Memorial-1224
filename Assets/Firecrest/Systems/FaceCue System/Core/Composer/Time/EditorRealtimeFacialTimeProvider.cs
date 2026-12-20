// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
namespace Firecrest.Systems.FaceCue
{













	internal sealed class EditorRealtimeFacialTimeProvider : IFacialTimeProvider
	{
		private double _lastTickSeconds;
		private bool _ticking;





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


		public float DeltaTime { get; private set; }


		public bool IsRealtime => true;


		public bool IsTicking => _ticking;





		public void BeginTicking(double currentSeconds)
		{
			_lastTickSeconds = currentSeconds;
			_ticking = true;
		}


		public void StopTicking()
		{
			_ticking = false;
			DeltaTime = 0f;
		}





		public void Tick(double currentSeconds)
		{
			if (!_ticking) return;
			double dt = currentSeconds - _lastTickSeconds;
			if (dt < 0.0) dt = 0.0;
			else if (dt > 0.25) dt = 0.25;
			_lastTickSeconds = currentSeconds;
			DeltaTime = (float)dt;



			_nowExact += dt;
			_now = (float)_nowExact;
		}




















		public void HoldFrame(double currentSeconds)
		{
			_lastTickSeconds = currentSeconds;
			DeltaTime = 0f;
		}


		public void Reset()
		{
			_nowExact = 0.0;
			_now = 0f;
			DeltaTime = 0f;
			_ticking = false;
		}
	}
}
#endif
