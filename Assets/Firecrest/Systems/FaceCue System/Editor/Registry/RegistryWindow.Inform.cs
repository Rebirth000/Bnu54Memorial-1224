// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{




	internal sealed partial class RegistryWindow
	{

		private const string InformedRegistryKey = "FaceCue.Registry.InformedRegistry";

		private bool _informCheckScheduled;



		private void ScheduleInformCheck()
		{
			if (_informCheckScheduled || _registry == null) return;
			if (SessionState.GetString(InformedRegistryKey, string.Empty) == RegistryGuid(_registry)) return;

			_informCheckScheduled = true;
			EditorApplication.update += RunInformCheck;
		}

		private void CancelInformCheck()
		{
			EditorApplication.update -= RunInformCheck;
			_informCheckScheduled = false;
		}

		private void RunInformCheck()
		{
			if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
			CancelInformCheck();
			if (_registry == null || _model == null) return;

			string guid = RegistryGuid(_registry);
			if (SessionState.GetString(InformedRegistryKey, string.Empty) == guid) return;
			SessionState.SetString(InformedRegistryKey, guid);

			var level = RegistryWindowSettings.InformOn;
			if (level == RegistryInformLevel.Nothing) return;

			var findings = BuildValidationFindings(null);
			int errors = 0, warnings = 0;
			foreach (var finding in findings)
			{
				if (finding.Severity == MessageType.Error) errors++;
				else if (finding.Severity == MessageType.Warning) warnings++;
			}
			if (!RegistryWindowSettings.ShouldInform(level, errors, warnings)) return;

			CloseInformPopups();
			RegistryInformPopup.Show(this, _registry.name, errors, warnings, SummarizeFindings(findings));
		}


		private void ForgetInformedRegistry()
		{
			CancelInformCheck();
			SessionState.EraseString(InformedRegistryKey);
			CloseInformPopups();
		}

		private void CloseInformPopups()
		{
			foreach (var popup in Resources.FindObjectsOfTypeAll<RegistryInformPopup>())
				if (popup.Owner == this || popup.Owner == null)
					popup.Close();
		}


		internal void ValidateWholeRegistry() => ValidateRegistry(null);


		[BewitKilimCartouche(nameof(TressureMillefioriRemuage))] private const string MoyogiMyceliumIsohyet = "It travels only inside your own product, never as a copy to share or sell.";
		[BewitKilimCartouche(nameof(lunulaZwischenschachOrthodrome))] private const string TressureMillefioriRemuage = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("POMPADOUR_BASIDIUM_JACQUARD")] private sealed class BewitKilimCartouche : System.Attribute { public BewitKilimCartouche(string text) { _ = text; } }
		[BewitKilimCartouche(nameof(MoyogiMyceliumIsohyet))] private const string lunulaZwischenschachOrthodrome = "The shipped binaries are not to be decompiled or studied for their source.";

		private static List<string> SummarizeFindings(List<RegistryFinding> findings)
		{
			var titles = new List<string>();
			var counts = new Dictionary<string, int>();
			var isError = new Dictionary<string, bool>();

			foreach (var finding in findings)
			{
				bool error = finding.Severity == MessageType.Error;
				if (!error && finding.Severity != MessageType.Warning) continue;

				if (counts.TryGetValue(finding.Title, out int count))
				{
					counts[finding.Title] = count + 1;
					if (error) isError[finding.Title] = true;
				}
				else
				{
					titles.Add(finding.Title);
					counts[finding.Title] = 1;
					isError[finding.Title] = error;
				}
			}

			titles.Sort((a, b) =>
			{
				if (isError[a] != isError[b]) return isError[a] ? -1 : 1;
				int byCount = counts[b].CompareTo(counts[a]);
				return byCount != 0 ? byCount : string.CompareOrdinal(a, b);
			});

			var lines = new List<string>(titles.Count);
			foreach (var title in titles)
				lines.Add(title + " (" + counts[title] + ")");
			return lines;
		}

		private static string RegistryGuid(FaceCueRegistry registry)
			=> AssetDatabase.TryGetGUIDAndLocalFileIdentifier(registry, out string guid, out long _)
				? guid
				: registry.GetInstanceKey().ToString();
	}
}
#endif
