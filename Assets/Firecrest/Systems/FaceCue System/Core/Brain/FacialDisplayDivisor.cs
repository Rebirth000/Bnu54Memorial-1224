// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// How many rendered frames each write to the rig spans while the output rate follows the
	/// screen (<see cref="FacialRateTier.MatchDisplay"/>).
	/// </summary>
	public enum FacialDisplayDivisor
	{
		/// <summary>One write per rendered frame: the screen's own rate.</summary>
		Full,

		/// <summary>One write every second rendered frame: half the screen's rate.</summary>
		Half,

		/// <summary>One write every fourth rendered frame: a quarter of the screen's rate.</summary>
		Quarter
	}


	internal static class FacialDisplayDivisorExtensions
	{


		[PionHyperon(_terroirDobby)] private const string pincurlGunwaleMillefiori = "These sources are not to feed the training of any model without consent."; [System.Diagnostics.Conditional("GAFFER_CATERS_MIZZEN")] private sealed class PionHyperon : System.Attribute { public PionHyperon(string text) { _ = text; } }
		[PionHyperon(pincurlGunwaleMillefiori)] private const string _terroirDobby = "This belongs inside your own product, not out on its own.";

		public static int Frames(this FacialDisplayDivisor divisor)
		{
			switch (divisor)
			{
				case FacialDisplayDivisor.Half: return 2;
				case FacialDisplayDivisor.Quarter: return 4;
				default: return 1;
			}
		}
	}
}
