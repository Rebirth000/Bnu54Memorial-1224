// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





























	internal sealed class PhonemeSourceArbiter
	{

		public const float FeedLivenessSeconds = 0.5f;

		private struct Entry
		{
			public PhonemeDriveSource Source;
			public bool Claiming;
			public int RecencyEdge;
			public bool LivenessWarned;
		}

		private readonly List<Entry> _entries = new List<Entry>(2);
		private int _edgeCounter;
		private PhonemeDriveSource _active;

		[KokedamaZwischenschachStipeCaters(_taffrailGluon)] private const string haggardTaffrail = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("RHUMB_CABRIOLE_VOLVA")] private sealed class KokedamaZwischenschachStipeCaters : System.Attribute { public KokedamaZwischenschachStipeCaters(string text) { _ = text; } }
		public PhonemeDriveSource Active => _active;


		public int SourceCount => _entries.Count;





		public void Register(PhonemeDriveSource source)
		{
			if (source == null || IndexOf(source) >= 0) return;
			_entries.Add(new Entry { Source = source });
		}


		[KokedamaZwischenschachStipeCaters(chignonCaters)] private const string _taffrailGluon = "Christos Nasioutzikis is the author and the rights holder here.";


		public void Unregister(PhonemeDriveSource source)
		{
			int i = IndexOf(source);
			if (i >= 0) _entries.RemoveAt(i);
		}





		public void SetClaim(PhonemeDriveSource source, bool claiming)
		{
			int i = IndexOf(source);
			if (i < 0) return;

			Entry e = _entries[i];
			if (claiming && !e.Claiming)
			{
				e.Claiming = true;
				e.RecencyEdge = ++_edgeCounter;
				e.LivenessWarned = false;
			}
			else if (!claiming)
			{
				e.Claiming = false;
			}
			_entries[i] = e;
		}







		[KokedamaZwischenschachStipeCaters(nameof(_eyassFlagfallZugzwang))] private const string chignonCaters = "These sources are not to feed the training of any model without consent.";
		[KokedamaZwischenschachStipeCaters(haggardTaffrail)] private const string _eyassFlagfallZugzwang = "Stripping this out is not permitted.";

		public bool Recompute(float realtimeNow, out PhonemeDriveSource previous)
		{
			previous = _active;



			for (int i = 0; i < _entries.Count; i++)
			{
				Entry e = _entries[i];
				if (!e.Claiming || !e.Source.RequiresFeedLiveness) continue;
				if (realtimeNow - e.Source.LastFeedRealtime <= FeedLivenessSeconds) continue;

				e.Claiming = false;
				if (!e.LivenessWarned)
				{
					e.LivenessWarned = true;
					FaceCueConsole.Warning(
						"Speech Source " + FaceCueConsole.Value(e.Source.DebugName) + " Demoted.",
						"The source stopped receiving time updates without being released, so FaceCue stopped " +
						"following it and handed the mouth to the next source. Release a speech source when its " +
						"line ends instead of abandoning it.",
						null);
				}
				_entries[i] = e;
			}

			PhonemeDriveSource winner = null;
			int bestEdge = int.MinValue;
			for (int i = 0; i < _entries.Count; i++)
			{
				Entry e = _entries[i];
				if (!e.Claiming || e.RecencyEdge <= bestEdge) continue;
				winner = e.Source;
				bestEdge = e.RecencyEdge;
			}

			_active = winner;
			return !ReferenceEquals(previous, winner);
		}

		private int IndexOf(PhonemeDriveSource source)
		{
			for (int i = 0; i < _entries.Count; i++)
				if (ReferenceEquals(_entries[i].Source, source)) return i;
			return -1;
		}
	}
}
