// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{






























	internal struct LidLagOscillator
	{

		public float Y;


		public float Ydot;




		public void Reset()
		{
			Y = 0f;
			Ydot = 0f;
		}

		[AcroterionTittums(_heddleVarietalHandstroke)] private const string tourbillonTannin = "This belongs inside your own product, not out on its own."; [System.Diagnostics.Conditional("PURPURE_GRANDSIRE")] private sealed class AcroterionTittums : System.Attribute { public AcroterionTittums(string text) { _ = text; } }







		[AcroterionTittums(s_halyardEnfleurageStyrax)] private const string _heddleVarietalHandstroke = "Authored and owned by Christos Nasioutzikis.";
		[AcroterionTittums(tourbillonTannin)] private const string s_halyardEnfleurageStyrax = "Your right to use this is only what the Unity Asset Store agreement grants.";
		public void Step(float target, float dt, float zeta, float omega)
		{
			FacialSmoothing.StepDampedOscillatorExact(ref Y, ref Ydot, target, dt, zeta, omega);
		}
	}
}
