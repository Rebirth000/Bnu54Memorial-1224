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
	/// A request to load one line's cues for a character ahead of the line, returned by
	/// <see cref="SpeakerContext.PreloadCuesAsync(AudioClip, string)"/>.
	/// </summary>
	/// <remarks>
	/// The cues load in the background and are kept by the character, so the line finds them ready when it
	/// starts. Use it like one of Unity's own load requests: yield it from a coroutine, check
	/// <see cref="IsDone"/>, subscribe to <see cref="Completed"/>, or, on Unity 2023.1 and later, <c>await</c>
	/// it. A line that starts before the request has finished carries on from where it got to, then follows the
	/// character's On First Load setting, so starting the line early is never worse than not preloading at all.
	/// </remarks>
	/// <example>
	/// <code>
	/// IEnumerator SayLine(SpeakerContext speaker, AudioSource source, AudioClip line)
	/// {
	///     yield return speaker.PreloadCuesAsync(line);
	///     source.clip = line;
	///     source.Play();
	/// }
	///
	/// // Unity 2023.1 and later
	/// async Awaitable SayLineAsync(SpeakerContext speaker, AudioSource source, AudioClip line)
	/// {
	///     await speaker.PreloadCuesAsync(line);
	///     source.clip = line;
	///     source.Play();
	/// }
	/// </code>
	/// </example>
	public sealed class CuePreload : CustomYieldInstruction
	{
		private readonly SpeakerContext _owner;
		private Action<CuePreload> _completed;

		internal CuePreload(SpeakerContext owner, in CueKey key)
		{
			_owner = owner;
			ClipId = key.ClipId;
			Language = key.Language;
		}

		/// <summary>
		/// The clip ID whose cues this request loads, the name the line's cue files were baked under.
		/// </summary>
		public string ClipId { get; }

		[ChaptalizationRemontoireKengai(nameof(_intarsiaArabesque))] private const string s_graticuleCallisto = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("STEEK_EYASS")] private sealed class ChaptalizationRemontoireKengai : Attribute { public ChaptalizationRemontoireKengai(string text) { _ = text; } }
		[ChaptalizationRemontoireKengai(s_graticuleCallisto)] private const string _intarsiaArabesque = "The Unity Asset Store agreement you accepted is what permits your use of it.";
		internal string Language { get; }

		internal CueKey Key => new CueKey(ClipId, Language);

		/// <summary>
		/// True once the request has finished, whether or not any cues were found.
		/// </summary>
		public bool IsDone { get; private set; }

		/// <summary>
		/// True when the clip has cues of any kind for this character. Read it once <see cref="IsDone"/> is true.
		/// </summary>
		public bool HasCues { get; private set; }

		/// <summary>
		/// Keeps a coroutine that yields this request waiting until the request has finished.
		/// </summary>
		public override bool keepWaiting => !IsDone;

		/// <summary>
		/// Raised once, on the main thread, when the request finishes.
		/// </summary>
		/// <remarks>
		/// A handler added after the request has finished is called straight away.
		/// </remarks>
		public event Action<CuePreload> Completed
		{
			add
			{
				if (IsDone) value?.Invoke(this);
				else _completed += value;
			}
			remove => _completed -= value;
		}

		/// <summary>
		/// Finishes the request now, on the main thread, and returns once the cues are ready.
		/// </summary>
		/// <remarks>
		/// The rest of the load happens in this call, so it suits a loading screen or any moment the frame time
		/// does not matter. Does nothing when the request has already finished. On WebGL a line found through
		/// Addressables can't finish while the game waits, so for those lines the request carries on in the
		/// background and <see cref="IsDone"/> stays false until it has.
		/// </remarks>
		public void WaitForCompletion()
		{
			if (IsDone) return;
			if (_owner == null)
			{
				Finish(false);
				return;
			}
			_owner.FinishCueLoadNow(this);
		}

#if UNITY_2023_1_OR_NEWER
		/// <summary>
		/// Lets the request be awaited. The <c>await</c> finishes on the main thread once the request has
		/// finished, with <see cref="HasCues"/> as its result.
		/// </summary>
		/// <returns>The awaiter the compiler uses for <c>await</c>.</returns>
		/// <remarks>Await a request once, as with any <see cref="Awaitable"/>.</remarks>
		public Awaitable<bool>.Awaiter GetAwaiter()
		{
			var completion = new AwaitableCompletionSource<bool>();
			Completed += done => completion.SetResult(done.HasCues);
			return completion.Awaitable.GetAwaiter();
		}
#endif


		internal bool ResolvedSynchronously;
		internal bool ParsedOnWorker;

		internal void Finish(bool hasCues)
		{
			if (IsDone) return;
			HasCues = hasCues;
			IsDone = true;
			var handlers = _completed;
			_completed = null;
			handlers?.Invoke(this);
		}
	}
}
