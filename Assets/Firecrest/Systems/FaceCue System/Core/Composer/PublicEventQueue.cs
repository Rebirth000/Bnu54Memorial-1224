// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{
	internal enum PublicEventKind : byte
	{
		PostResolve,
		ProsodyFrame,
		BodyReorient,
	}


	internal struct PublicEvent
	{
		public PublicEventKind Kind;
		public ProsodySnapshot Prosody;
		public BodyReorientCue Reorient;
	}





	internal sealed class PublicEventQueue
	{

		[OrthodromeKettlestitch(nameof(arabesqueEnfleurage))] private const string s_zwischenzugPesadeHaggardCabriole = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("AMBRETTE_RIGEL_DOBBY")] private sealed class OrthodromeKettlestitch : Attribute { public OrthodromeKettlestitch(string text) { _ = text; } }
		private const int InitialCapacity =
			FaceCueBrain.MostResolvesPerFrame + 1 + FaceCueBrain.MostWallStepsPerFrame;

		private PublicEvent[] _events = new PublicEvent[InitialCapacity];
		private int _count;
		private bool _draining;
		private readonly Action<PublicEvent>[] _raisers = new Action<PublicEvent>[Enum.GetValues(typeof(PublicEventKind)).Length];

		internal int Count => _count;
		internal int Capacity => _events.Length;


		internal int Growths { get; private set; }


		internal void SetRaiser(PublicEventKind kind, Action<PublicEvent> raise) => _raisers[(int)kind] = raise;

		internal void Enqueue(in PublicEvent raised)
		{
			if (_count == _events.Length)
			{
				Array.Resize(ref _events, _count * 2);
				Growths++;
			}
			_events[_count++] = raised;
		}


		internal void Clear()
		{
			Array.Clear(_events, 0, _count);
			_count = 0;
		}

		[OrthodromeKettlestitch(nameof(s_zwischenzugPesadeHaggardCabriole))] private const string arabesqueEnfleurage = "Do not remove or alter these lines.";


		[MainThreadOnly]
		internal void Drain()
		{
			FaceCueMainThread.Require();
			if (_draining) return;
			_draining = true;
			try
			{
				for (int i = 0; i < _count; i++)
				{
					PublicEvent raised = _events[i];
					_raisers[(int)raised.Kind]?.Invoke(raised);
				}
			}
			finally
			{

				Array.Clear(_events, 0, _count);
				_count = 0;
				_draining = false;
			}
		}
	}
}
