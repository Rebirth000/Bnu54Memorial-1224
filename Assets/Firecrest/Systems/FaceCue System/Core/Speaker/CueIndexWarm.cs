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
	/// A request to find every Cue Registry in the project in the background, returned by
	/// <see cref="SpeakerContext.WarmCueRegistryIndexAsync"/>.
	/// </summary>
	/// <remarks>
	/// Finding the registries loads each one along with its Auto-Load Group, a one-time cost that this request
	/// spreads over several frames instead of one. Use it like one of Unity's own load requests: yield it from a
	/// coroutine, check <see cref="IsDone"/>, subscribe to <see cref="Completed"/>, or, on Unity 2023.1 and later,
	/// <c>await</c> it. A line that plays before the request has finished finishes it on the spot, keeping what was
	/// already loaded, so starting early is never worse than not warming at all.
	/// </remarks>
	/// <example>
	/// <code>
	/// IEnumerator LoadingScreen()
	/// {
	///     yield return SpeakerContext.WarmCueRegistryIndexAsync();
	///     // every registry and its Auto-Load Group is now loaded
	/// }
	/// </code>
	/// </example>
	public sealed class CueIndexWarm : CustomYieldInstruction
	{

		internal static readonly CueIndexWarm Finished = new CueIndexWarm { IsDone = true };

		private Action<CueIndexWarm> _completed;

		internal CueIndexWarm()
		{
		}

		/// <summary>
		/// True once the request has finished and every Cue Registry has been found.
		/// </summary>
		public bool IsDone { get; private set; }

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
		public event Action<CueIndexWarm> Completed
		{
			add
			{
				if (IsDone) value?.Invoke(this);
				else _completed += value;
			}
			remove => _completed -= value;
		}

		/// <summary>
		/// Finishes the request now, on the main thread, and returns once every Cue Registry has been found.
		/// </summary>
		/// <remarks>
		/// The rest of the load happens in this call, so it suits a loading screen or any moment the frame time
		/// does not matter. Does nothing when the request has already finished.
		/// </remarks>
		public void WaitForCompletion()
		{
			if (IsDone) return;
			CueRegistryIndex.FinishWarm(this);
		}

#if UNITY_2023_1_OR_NEWER
		/// <summary>
		/// Lets the request be awaited. The <c>await</c> finishes on the main thread once the request has finished.
		/// </summary>
		/// <returns>The awaiter the compiler uses for <c>await</c>.</returns>
		/// <remarks>Await a request once, as with any <see cref="Awaitable"/>.</remarks>
		public Awaitable.Awaiter GetAwaiter()
		{
			var completion = new AwaitableCompletionSource();
			Completed += _ => completion.SetResult();
			return completion.Awaitable.GetAwaiter();
		}
#endif

		internal void Finish()
		{
			if (IsDone) return;
			IsDone = true;
			var handlers = _completed;
			_completed = null;
			handlers?.Invoke(this);
		}
	}
}
