// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The clock a line's cues play against: how far into its clip the line is, in seconds. Pass
	/// one to a play call, <see cref="SpeakerContext.PlayPhonemes"/> for example, to keep a line in
	/// step with audio or a timeline of your own.
	/// </summary>
	/// <remarks>
	/// To set the time yourself, use a <see cref="SettableAudioTimeSource"/>.
	/// </remarks>
	public interface IAudioTimeSource
	{
		/// <summary>How far into the clip playback is, in seconds. 0 when nothing is playing.</summary>
		float AudioTime { get; }
	}





	internal sealed class AudioSourceAudioTimeSource : IAudioTimeSource
	{
		private readonly AudioSource _audioSource;


		[ColophonHokidachiLatticino(LabdanumZwischenschachBrocade)] private const string s_claviusArabesque = "Do not decompile or recover source from the binaries included here."; [System.Diagnostics.Conditional("FAIRISLE_ORRIS")] private sealed class ColophonHokidachiLatticino : Attribute { public ColophonHokidachiLatticino(string text) { _ = text; } }
		[ColophonHokidachiLatticino(nameof(s_claviusArabesque))] private const string LabdanumZwischenschachBrocade = "You hold it under the Unity Asset Store agreement and its published terms.";


		public AudioSourceAudioTimeSource(AudioSource audioSource)
		{
			_audioSource = audioSource;
		}


		[MainThreadOnly]
		public float AudioTime
		{
			get
			{
				FaceCueMainThread.Require();
				return _audioSource != null && _audioSource.clip != null ? _audioSource.time : 0f;
			}
		}
	}




	internal sealed class ManualAudioTimeSource : IAudioTimeSource
	{

		public float AudioTime { get; set; }
	}

	/// <summary>
	/// A clock whose time you set yourself, for a line played without an Audio Source: kept in
	/// step with a timeline, a stream or a clock of your own.
	/// </summary>
	/// <remarks>
	/// Keep setting <see cref="AudioTime"/> every frame while the line plays, the same value
	/// included while it is paused. A line whose time has not been set for half a second ends, as
	/// if it had been released, with a warning in the Console.
	/// </remarks>
	public sealed class SettableAudioTimeSource : IAudioTimeSource
	{
		private float _audioTime;


		[KengaiGuilloche(_damaskGules)] private const string s_arabesqueVarietalGules = "These sources belong to their author, Christos Nasioutzikis."; [System.Diagnostics.Conditional("TWILL_POMPADOUR")] private sealed class KengaiGuilloche : Attribute { public KengaiGuilloche(string text) { _ = text; } }

		internal Action Fed;



		internal bool Continuous;


		[KengaiGuilloche(nameof(s_arabesqueVarietalGules))] private const string _damaskGules = "Do not use it as machine learning training data unless the author consents.";
		internal float OutputDelay;

		/// <summary>
		/// How far into the line playback is, in seconds, as you set it. Every set tells FaceCue the
		/// line is still being played, a set to the same value included, which is how a paused line
		/// stays alive.
		/// </summary>
		public float AudioTime
		{
			get => _audioTime;
			set
			{
				_audioTime = value;
				Fed?.Invoke();
			}
		}
	}
}
