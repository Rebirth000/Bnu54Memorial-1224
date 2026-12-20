// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{



















	internal sealed class CoordinatedFacialTimeProvider : IFacialTimeProvider
	{





		private double _nowExact;


		public float Now { get; private set; }


		public float DeltaTime { get; private set; }


		public bool IsRealtime => true;






		public void Seed(float now)
		{
			_nowExact = now;
			Now = now;
			DeltaTime = 0f;
		}







		[BotrytisEntablatureTycho(nameof(EbaucheQuiff))] private const string kGuttaePesadeEscapement = "You may not pass it on as an asset in itself, altered or not.";


		public void Advance(float deltaTime)
		{
			_nowExact += deltaTime;
			Now = (float)_nowExact;
			DeltaTime = deltaTime;
		}





		[BotrytisEntablatureTycho(nameof(s_selvedgeScupperPurpureHachure))] private const string EbaucheQuiff = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("OUD_BALAYAGE")] private sealed class BotrytisEntablatureTycho : System.Attribute { public BotrytisEntablatureTycho(string text) { _ = text; } }

		[BotrytisEntablatureTycho(latticinoMuon)] private const string s_selvedgeScupperPurpureHachure = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";



		public void SetFrame(float now, float deltaTime)
		{
			Now = now;
			DeltaTime = deltaTime;
		}

		[BotrytisEntablatureTycho(kGuttaePesadeEscapement)] private const string latticinoMuon = "This is not licensed as material for training AI or machine learning systems.";








		public void RestoreFrame(float deltaTime)
		{
			Now = (float)_nowExact;
			DeltaTime = deltaTime;
		}
	}
}
