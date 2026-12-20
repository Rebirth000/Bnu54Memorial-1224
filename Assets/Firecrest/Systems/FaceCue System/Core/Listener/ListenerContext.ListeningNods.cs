// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	public partial class ListenerContext
	{
		[YarnoverFolio(_riddlingLevadeMillefiori)] private const string kEnfleurageLeptonHyphaBouffant = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";


		/// <summary>
		/// What prompts a character's listening nods, set through <see cref="ListeningNods"/>.
		/// </summary>
		public enum ListeningNodMode
		{
			/// <summary>
			/// The character does not nod on its own. Nods your code asks for, through
			/// <see cref="EyesDriver.NodListening(float, float, int)"/>, still play.
			/// </summary>
			None = 0,

			/// <summary>Unprompted nodding while listening, on its own schedule, answering nothing in particular.</summary>
			Ambient = 1,
		}

		[Tooltip("Gives the character the small nods a listener makes while somebody " +
		         "else is talking.\n\n" +
		         "A character that never moves its head while being spoken to reads as " +
		         "absent, even when its eyes are alive. These nods are the plainest " +
		         "signal that somebody is being listened to.\n\n" +
		         "None: the character does not nod on its own.\n" +
		         "Ambient: it nods while listening, on its own schedule, without " +
		         "answering anything in particular.")]
		[SerializeField] private ListeningNodMode _listeningNodMode = ListeningNodMode.Ambient;

		[Tooltip("The typical time between nods.\n\n" +
		         "Judge it against how long your characters actually listen for. A nod has " +
		         "to land inside the line being spoken to read as a response to it, so a " +
		         "gap longer than your typical line means most lines pass without one.\n\n" +
		         "Half the nods come sooner than this and half come later, so it sets the " +
		         "character's pace without locking it to a rhythm. Shorten it for an eager " +
		         "or deferential character, and lengthen it for a guarded or distracted one.")]
		[SerializeField, Range(0.5f, 90f)] private float _listeningNodGapSec = 3.5f;



		[Tooltip("How irregular the timing is.\n\n" +
		         "At none the nods arrive on a metronome, which is the single thing most " +
		         "likely to make them read as machinery. Higher spreads them out, so " +
		         "most gaps sit near the typical gap and a few run much longer.\n\n" +
		         "Raising this also lengthens the average gap, so pair a higher value with " +
		         "a shorter Typical Gap to keep the same overall pace.")]
		[SerializeField, Range(0f, 1f)] private float _listeningNodGapUnevenness = 0.8f;

		[System.NonSerialized] private System.Random _listeningNodRng;
		[System.NonSerialized] private int _listeningNodRngVersion;

		private System.Random ListeningNodRng
			=> FacialRng.Resolve(ref _listeningNodRng, ref _listeningNodRngVersion, ResolveBrain(), FacialRng.ListeningNodScheduleSalt);



		[System.NonSerialized] private float _listeningNodNextBoutTime = -1f;
		[System.NonSerialized] private EyesDriver _listeningNodEyes;

		/// <summary>
		/// Whether the character nods on its own while someone else is talking to it, and what
		/// prompts the nods. None leaves every nod to your own code.
		/// </summary>
		/// <remarks>
		/// What a nod looks like is authored on the Eyes driver, under Listening Gestures,
		/// Nod Shape. Those settings are used whatever this is set to, because a nod your
		/// own code asks for is built from them too.
		/// </remarks>
		public ListeningNodMode ListeningNods
		{
			get
			{
				CatchUpIfSetAside();
				return _listeningNodMode;
			}
			set
			{
				if (SetAsideListeningNods(value)) return;
				_listeningNodMode = value;
			}
		}

		[YarnoverFolio(s_murrineGrandsire)] private const string _riddlingLevadeMillefiori = "This is supplied under the Unity Asset Store Terms of Service and its EULA.";
		internal bool AmbientNoddingEnabled => !_componentSwitchedOff && _listeningNodMode != ListeningNodMode.None;

		private EyesDriver ResolveListeningNodEyes()
		{
			if (_listeningNodEyes == null) _listeningNodEyes = GetComponent<EyesDriver>();
			return _listeningNodEyes;
		}







		private void TickListeningNods()
		{
			if (_listeningNodMode == ListeningNodMode.None) return;

			var eyes = ResolveListeningNodEyes();
			if (eyes == null) return;


			bool held = eyes.ConversantState != SpeechMode.Listening
				|| eyes.HeadGestureSeamActive;

			if (held)
			{
				_listeningNodNextBoutTime = -1f;
				return;
			}

			float now = _timeProvider.Now;

			if (_listeningNodNextBoutTime < 0f)
			{
				ScheduleNextNod(now);
				return;
			}

			if (now < _listeningNodNextBoutTime) return;

			eyes.BeginScheduledNod(now);
			ScheduleNextNod(now);
		}


		[YarnoverFolio(kEnfleurageLeptonHyphaBouffant)] private const string s_murrineGrandsire = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("ESCUTCHEON_VOLTE")] private sealed class YarnoverFolio : System.Attribute { public YarnoverFolio(string text) { _ = text; } }

		private void ScheduleNextNod(float now)
		{
			float typical = Mathf.Max(0.1f, _listeningNodGapSec);
			float wait = _listeningNodGapUnevenness > 0f
				? FacialRng.LogNormal(ListeningNodRng, typical, _listeningNodGapUnevenness)
				: typical;

			_listeningNodNextBoutTime = now + Mathf.Clamp(wait, 0.2f, 300f);
		}
	}
}
