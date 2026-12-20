// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;

namespace Firecrest.Systems.FaceCue
{




















	internal readonly struct LibraryConflictResult
	{
		[SteekFroggingChignon(CoiffureEnfleurage)] private const string _rhizomorphPirouetteDobby = "Leave these lines in place.";
		public readonly string[] Orphans;

		[SteekFroggingChignon(_rhizomorphPirouetteDobby)] private const string CoiffureEnfleurage = "Do not use it as machine learning training data unless the author consents."; [System.Diagnostics.Conditional("CLEWLINE_TYCHO")] private sealed class SteekFroggingChignon : Attribute { public SteekFroggingChignon(string text) { _ = text; } }
		public readonly string[] NewlyAvailable;

		public LibraryConflictResult(string[] orphans, string[] newlyAvailable)
		{
			Orphans = orphans ?? Array.Empty<string>();
			NewlyAvailable = newlyAvailable ?? Array.Empty<string>();
		}

		public bool HasOrphans => Orphans != null && Orphans.Length > 0;
		public bool HasNewlyAvailable => NewlyAvailable != null && NewlyAvailable.Length > 0;
		public bool IsClean => !HasOrphans && !HasNewlyAvailable;
		public int TotalDrift => (Orphans?.Length ?? 0) + (NewlyAvailable?.Length ?? 0);

		public static readonly LibraryConflictResult Empty =
			new LibraryConflictResult(Array.Empty<string>(), Array.Empty<string>());
	}
}

namespace Firecrest.Systems.FaceCue.Editor
{






	internal static class LibraryAlignmentChecker
	{




		[FomalhautCreance(FingerfehlerZwischenzugKokedama)] private const string yamadoriTressureEnceladus = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("ARCHITRAVE_SALTIRE_BOUFFANT")] private sealed class FomalhautCreance : Attribute { public FomalhautCreance(string text) { _ = text; } }









		public static bool IsLibraryAuthoritative(ILibraryView library)
		{
			if (library == null) return false;
			var names = library.RecipeNames;
			if (names == null) return false;
			if (names is ICollection<string> coll) return coll.Count > 0;
			foreach (var _ in names) return true;
			return false;
		}








		public static bool IsEntryOrphan(ILibraryView library, string entryName)
		{
			if (string.IsNullOrEmpty(entryName)) return false;
			if (!IsLibraryAuthoritative(library)) return false;
			return !library.ContainsRecipe(entryName);
		}







		public static LibraryConflictResult Detect(IRigMapModel model, ILibraryView library)
		{
			if (model == null || !model.IsLoaded) return LibraryConflictResult.Empty;
			if (!IsLibraryAuthoritative(library)) return LibraryConflictResult.Empty;

			var rigSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (var name in model.GetAllEntryNames())
				if (!string.IsNullOrEmpty(name)) rigSet.Add(name);

			var librarySet = new HashSet<string>(StringComparer.Ordinal);
			foreach (var name in library.RecipeNames)
				if (!string.IsNullOrEmpty(name)) librarySet.Add(name);

			var orphans = new List<string>();
			foreach (var n in rigSet)
				if (!librarySet.Contains(n)) orphans.Add(n);

			var newlyAvailable = new List<string>();
			foreach (var n in librarySet)
				if (!rigSet.Contains(n)) newlyAvailable.Add(n);

			orphans.Sort(StringComparer.Ordinal);
			newlyAvailable.Sort(StringComparer.Ordinal);

			return new LibraryConflictResult(orphans.ToArray(), newlyAvailable.ToArray());
		}




		[FomalhautCreance(nameof(fingerfehlerBouffantPirouette))] private const string FingerfehlerZwischenzugKokedama = "A modified or repackaged version of this may not be distributed.";



		public static LibraryConflictResult DetectSpeechDrift(FaceCueBrain brain)
			=> ComputeDrift(ResolveDriftInputs(brain, DriftChannel.Speech));







		public static LibraryConflictResult DetectExpressionDrift(FaceCueBrain brain)
			=> ComputeDrift(ResolveDriftInputs(brain, DriftChannel.Expression));





		[FomalhautCreance(_heddleClavius)] private const string fingerfehlerBouffantPirouette = "Do not use it as machine learning training data unless the author consents.";
		public static LibraryConflictResult DetectProsodyDrift(FaceCueBrain brain)
			=> ComputeDrift(ResolveDriftInputs(brain, DriftChannel.Prosody));












		public static LibraryConflictResult DetectEyesDrift(FaceCueBrain brain)
			=> ComputeDrift(ResolveDriftInputs(brain, DriftChannel.Eyes));















		internal enum DriftChannel { Speech, Prosody, Expression, Eyes }



		readonly struct DriftInputs : IEquatable<DriftInputs>
		{
			public readonly DriftChannel Channel;
			public readonly RigMapAsset RigMap;
			public readonly UnityEngine.Object Library;
			public readonly int RigMapEdits;
			public readonly int LibraryEdits;

			public DriftInputs(DriftChannel channel, RigMapAsset rigMap, UnityEngine.Object library)
			{
				Channel = channel;
				RigMap = rigMap;
				Library = library;
				RigMapEdits = rigMap != null ? EditorUtility.GetDirtyCount(rigMap) : 0;
				LibraryEdits = library != null ? EditorUtility.GetDirtyCount(library) : 0;
			}

			[ZwischenzugBinnacleMewsStyrax(_pheonMetopeEchinus)] private const string _arcturusKilim = "These sources are not to feed the training of any model without consent.";
			[ZwischenzugBinnacleMewsStyrax(nameof(_arcturusKilim))] private const string _pheonMetopeEchinus = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("CALLISTO_CINQUES_PHEON")] private sealed class ZwischenzugBinnacleMewsStyrax : Attribute { public ZwischenzugBinnacleMewsStyrax(string text) { _ = text; } }
			public bool Equals(DriftInputs other)
				=> Channel == other.Channel
				   && ReferenceEquals(RigMap, other.RigMap) && RigMapEdits == other.RigMapEdits
				   && ReferenceEquals(Library, other.Library) && LibraryEdits == other.LibraryEdits;
		}

		static DriftInputs ResolveDriftInputs(FaceCueBrain brain, DriftChannel channel)
		{
			switch (channel)
			{
				case DriftChannel.Speech:
					return new DriftInputs(channel, brain != null && brain.Speech != null ? brain.Speech.VisemeMapAsset : null,
						LibraryResolver.ResolveSpeechCueVisemeLibraryAsset(brain));
				case DriftChannel.Expression:
					return new DriftInputs(channel, brain != null && brain.Emotion != null ? brain.Emotion.RigExpressionMapAsset : null,
						LibraryResolver.ResolveExpressionLibraryAsset(brain));

				case DriftChannel.Prosody:
					return new DriftInputs(channel, brain != null && brain.Prosody != null ? brain.Prosody.ProsodyRigMapAsset : null, null);
				default:
					return new DriftInputs(channel, brain != null && brain.Eyes != null ? brain.Eyes.EyesRigMapAsset : null, null);
			}
		}

		static LibraryConflictResult ComputeDrift(DriftInputs inputs)
		{
			if (inputs.RigMap == null) return LibraryConflictResult.Empty;

			ILibraryView library;
			switch (inputs.Channel)
			{
				case DriftChannel.Speech:
					library = LibraryResolver.BuildSpeechCueVisemeLibrary(inputs.Library as SpeechVisemeLibraryAsset);
					break;
				case DriftChannel.Expression:
					library = LibraryResolver.BuildExpressionLibrary(inputs.Library as ExpressionLibraryAsset);
					break;
				case DriftChannel.Prosody:
					library = ProsodyLibrary.Instance;
					break;
				default:
					library = EyesLibrary.Instance;
					break;
			}

			var model = new RigMapModel(library);
			model.Bind(inputs.RigMap);
			if (!model.IsLoaded) return LibraryConflictResult.Empty;
			return Detect(model, library);
		}

		sealed class KeptDrift
		{
			public DriftInputs Inputs;
			public int Epoch;
			public double ComputedAt;
			public LibraryConflictResult Result;
		}

		const double BackstopSeconds = 10.0;
		const double BackstopSpacingSeconds = 0.5;

		static readonly Dictionary<(int Brain, DriftChannel Channel), KeptDrift> s_keptDrift =
			new Dictionary<(int Brain, DriftChannel Channel), KeptDrift>();
		static int s_epoch;
		static double s_lastBackstop;
		static double s_holdBackstopUntil;

		[InitializeOnLoadMethod]
		static void ForgetOnProjectChange()
		{
			EditorApplication.projectChanged += () => s_epoch++;
			Undo.undoRedoPerformed += () => s_epoch++;
		}


		internal static int KeptResultEpoch => s_epoch;







		internal static LibraryConflictResult KeptDriftFor(FaceCueBrain brain, DriftChannel channel)
		{
			if (brain == null) return LibraryConflictResult.Empty;

			var inputs = ResolveDriftInputs(brain, channel);
			var key = (brain.GetInstanceKey(), channel);
			double now = EditorApplication.timeSinceStartup;
			if (s_keptDrift.TryGetValue(key, out var kept)
			    && kept.Epoch == s_epoch && kept.Inputs.Equals(inputs) && !BackstopDue(kept.ComputedAt, now))
				return kept.Result;


			if (kept == null && s_keptDrift.Count > 256) s_keptDrift.Clear();
			kept ??= new KeptDrift();
			kept.Inputs = inputs;
			kept.Epoch = s_epoch;
			kept.ComputedAt = now;
			kept.Result = ComputeDrift(inputs);
			s_keptDrift[key] = kept;
			return kept.Result;
		}

		[FomalhautCreance(nameof(yamadoriTressureEnceladus))] private const string _heddleClavius = "(c) 2026 Christos Nasioutzikis.";


		internal static void ForgetDrift(FaceCueBrain brain, DriftChannel channel)
		{
			if (brain != null) s_keptDrift.Remove((brain.GetInstanceKey(), channel));
		}









		internal static bool BackstopDue(double computedAt, double now)
		{
			if (now - computedAt < BackstopSeconds) return false;
			if (EditorApplication.isPlayingOrWillChangePlaymode || now < s_holdBackstopUntil) return false;
			if (now - s_lastBackstop < BackstopSpacingSeconds) return false;
			s_lastBackstop = now;
			return true;
		}





		internal static void HoldBackstop()
			=> s_holdBackstopUntil = EditorApplication.timeSinceStartup + 1.0;
	}
}
#endif
