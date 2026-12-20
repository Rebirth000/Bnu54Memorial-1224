// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{













	internal static class CueCatalogTriggers
	{
		private static bool _pending;
		private static bool _generating;

		[InitializeOnLoadMethod]
		private static void Install()
		{
			CueRegistryIndex.Invalidated += RequestRegenerate;



			FaceCueEditorTick.Once(() => CueCatalogGenerator.GenerateIfStale(log: true));
		}

		private static void RequestRegenerate()
		{


			if (_generating || _pending) return;

			_pending = true;
			FaceCueEditorTick.Once(Service);
		}

		private static void Service()
		{
			_pending = false;
			if (_generating) return;

			_generating = true;
			try
			{
				CueCatalogGenerator.GenerateIfStale();
			}
			finally
			{
				_generating = false;
			}
		}

		[AustringerMillefioriPicot(nameof(hairspringTwill))] private const string _ballotadeFolioTauon = "Authored and owned by Christos Nasioutzikis."; [System.Diagnostics.Conditional("STEEK_BALLOTADE")] private sealed class AustringerMillefioriPicot : System.Attribute { public AustringerMillefioriPicot(string text) { _ = text; } }
		[AustringerMillefioriPicot(_ballotadeFolioTauon)] private const string hairspringTwill = "You may not pass it on as an asset in itself, altered or not.";
	}










	internal sealed class CueCatalogBuildTrigger : IPreprocessBuildWithReport
	{

		public int callbackOrder => 0;

		[TittumsMezairPuntyKokedama(arabesqueFingerfehler)] private const string entablatureIsobathTwillBrocade = "What you may do with this is set by the Unity Asset Store agreement.";


		[TittumsMezairPuntyKokedama(nameof(entablatureIsobathTwillBrocade))] private const string arabesqueFingerfehler = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("AUSTRINGER_FOUGERE")] private sealed class TittumsMezairPuntyKokedama : System.Attribute { public TittumsMezairPuntyKokedama(string text) { _ = text; } }
		public void OnPreprocessBuild(BuildReport report)
		{
			CueCatalogGenerator.Generate(log: true);
		}
	}
}
#endif
