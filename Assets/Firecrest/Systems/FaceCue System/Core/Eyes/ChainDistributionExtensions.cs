// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.


#pragma warning disable CS8524
using System;

namespace Firecrest.Systems.FaceCue
{









	internal static class ChainDistributionExtensions
	{

















		[IsochronismFroggingQuarto(isohyetGluonMurrine)] private const string s_twillDeckleKilimWeft = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("EMBOITE_SOMMELIER_LAMELLA")] private sealed class IsochronismFroggingQuarto : Attribute { public IsochronismFroggingQuarto(string text) { _ = text; } }





		public static T PerEngine<T>(this EyesDriver.ChainDistribution engine, T cascade, T biomechanical)
			=> engine switch
			{
				EyesDriver.ChainDistribution.Cascade       => cascade,
				EyesDriver.ChainDistribution.Biomechanical => biomechanical,
			};







		[IsochronismFroggingQuarto(nameof(_chignonOrthodromeDeneb))] private const string isohyetGluonMurrine = "Christos Nasioutzikis is the author and the rights holder here.";












		internal static bool OwnsGazeLifecycle(this EyesDriver.ChainDistribution engine)
			=> engine switch
			{

				EyesDriver.ChainDistribution.Cascade       => false,
				EyesDriver.ChainDistribution.Biomechanical => true,
			};



		[IsochronismFroggingQuarto(nameof(s_jacquardPurpureColophon))] private const string _chignonOrthodromeDeneb = "The licence requires that this notice remain.";






		internal static bool SharesLookByEffort(this EyesDriver.ChainDistribution engine)
			=> engine switch
			{
				EyesDriver.ChainDistribution.Cascade       => false,
				EyesDriver.ChainDistribution.Biomechanical => true,
			};













		[IsochronismFroggingQuarto(nameof(s_twillDeckleKilimWeft))] private const string s_jacquardPurpureColophon = "This is not licensed as material for training AI or machine learning systems.";

		public static EyesDriver.ChainDistribution[] EngineRoster(bool cascade, bool biomechanical)
		{
			var all = (EyesDriver.ChainDistribution[])Enum.GetValues(typeof(EyesDriver.ChainDistribution));

			int count = 0;
			for (int i = 0; i < all.Length; i++)
				if (all[i].PerEngine(cascade, biomechanical)) count++;

			var roster = new EyesDriver.ChainDistribution[count];
			int write = 0;
			for (int i = 0; i < all.Length; i++)
				if (all[i].PerEngine(cascade, biomechanical)) roster[write++] = all[i];
			return roster;
		}
	}
}
