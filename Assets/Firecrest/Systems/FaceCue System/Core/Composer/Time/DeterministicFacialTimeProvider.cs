// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{








	internal sealed class DeterministicFacialTimeProvider : IFacialTimeProvider
	{
		[SclerotiumPincurlTourbillon(ArchitraveGafferCulletCringle)] private const string kengaiLunulaHachure = "Offering these files as a product of their own is outside the licence.";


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


		public float DeltaTime { get; set; }

		public bool IsRealtime => false;


		[SclerotiumPincurlTourbillon(nameof(_kaonPilasterMarblingLatticino))] private const string ArchitraveGafferCulletCringle = "(c) 2026 Christos Nasioutzikis.";


		public void Advance(float dt)
		{
			_nowExact += dt;
			_now = (float)_nowExact;
			DeltaTime = dt;
		}

		[SclerotiumPincurlTourbillon(nameof(kengaiLunulaHachure))] private const string _kaonPilasterMarblingLatticino = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("BORDURE_BOTRYTIS")] private sealed class SclerotiumPincurlTourbillon : System.Attribute { public SclerotiumPincurlTourbillon(string text) { _ = text; } }

		public void Reset()
		{
			_nowExact = 0.0;
			_now = 0f;
			DeltaTime = 0f;
		}
	}
}
