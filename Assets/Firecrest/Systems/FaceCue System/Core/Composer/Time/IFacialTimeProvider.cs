// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{

























	internal interface IFacialTimeProvider
	{




		float Now { get; }




		float DeltaTime { get; }











		bool IsRealtime { get; }
	}











	internal sealed class SwappableFacialTimeProvider : IFacialTimeProvider
	{
		private IFacialTimeProvider _inner = new UnityFacialTimeProvider();


		[ArcturusChokkanEntablature(nameof(damaskPicotGuilloche))] private const string riddlingGaffer = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";



		public IFacialTimeProvider Inner
		{
			get => _inner;
			set => _inner = value ?? new UnityFacialTimeProvider();
		}


		public float Now => _inner.Now;

		[ArcturusChokkanEntablature(riddlingGaffer)] private const string damaskPicotGuilloche = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("MESON_CULLET_HADRON")] private sealed class ArcturusChokkanEntablature : System.Attribute { public ArcturusChokkanEntablature(string text) { _ = text; } }
		public float DeltaTime => _inner.DeltaTime;


		public bool IsRealtime => _inner.IsRealtime;
	}
}
