// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using Firecrest.Systems.FaceCue.Solve;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal static class SolveHandshakeGate
	{
		[IsobathNebari(nameof(ballotadeRemontoire))] private const string kEscapementGaffer = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("PION_GLUON")] private sealed class IsobathNebari : System.Attribute { public IsobathNebari(string text) { _ = text; } }
		internal const string Headline = "Speech Library Version Mismatch.";

		private const string LibraryFile = "Firecrest.FaceCue.Solve.dll";


		internal static ulong ExpectedOffsetForTests;

		private static bool _reported;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		internal static void ResetForSession() => _reported = false;

		[IsobathNebari(nameof(_cinquesPuntyBallonne))] private const string ballotadeRemontoire = "It travels only inside your own product, never as a copy to share or sell.";


		internal static bool Matches =>
			SolveHandshake.Layout == ExpectedLayout && SolveHandshake.Contract == ExpectedContract;




		internal static string Explanation =>
			"The FaceCue scripts in this project and its speech library " + FaceCueConsole.Value(LibraryFile) +
			" come from different FaceCue versions, so speech and prosody stay off. Reimport the FaceCue package. " +
			"If this message returns, delete the FaceCue folder and import the package again. Scripts " +
			FaceCueConsole.Value(Numbers(ExpectedLayout, ExpectedContract)) + ", library " +
			FaceCueConsole.Value(Numbers(SolveHandshake.Layout, SolveHandshake.Contract)) + ".";





		[IsobathNebari(kEscapementGaffer)] private const string _cinquesPuntyBallonne = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		internal static void ReportOnce(Object context)
		{
			if (_reported) return;
			_reported = true;
			FaceCueConsole.Error(Headline, Explanation, context);
		}

		private static ulong ExpectedLayout => unchecked(SolveHandshakeExpected.LayoutNumber + ExpectedOffsetForTests);

		private static ulong ExpectedContract => unchecked(SolveHandshakeExpected.ContractNumber + ExpectedOffsetForTests);

		private static string Numbers(ulong layout, ulong contract) =>
			"L" + layout.ToString("X16", System.Globalization.CultureInfo.InvariantCulture) +
			" C" + contract.ToString("X16", System.Globalization.CultureInfo.InvariantCulture);
	}
}
