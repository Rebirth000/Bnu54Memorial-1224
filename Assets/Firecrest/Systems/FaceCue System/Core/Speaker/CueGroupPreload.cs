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
	/// A request to load one of a Cue Registry's streamable groups ahead of its lines, returned by
	/// <see cref="FaceCueRegistry.PreloadGroupAsync(string)"/>.
	/// </summary>
	/// <remarks>
	/// The group loads in the background and stays loaded, so the first line to play from it, on any
	/// character, finds it ready. Use it like one of Unity's own load requests: yield it from a coroutine,
	/// check <see cref="IsDone"/>, subscribe to <see cref="Completed"/>, or, on Unity 2023.1 and later,
	/// <c>await</c> it. A line from the group that plays before the request has finished carries on from where
	/// the load got to, then follows its character's On First Load setting, so starting early is never worse
	/// than not preloading at all.
	/// </remarks>
	/// <example>
	/// <code>
	/// IEnumerator LoadChapter(FaceCueRegistry registry)
	/// {
	///     yield return registry.PreloadGroupAsync("Chapter 2");
	///     // every line in Chapter 2 now starts with its group loaded
	/// }
	/// </code>
	/// </example>
	public sealed class CueGroupPreload : CustomYieldInstruction
	{
		private readonly FaceCueRegistry _registry;
		private Action<CueGroupPreload> _completed;
		private ResourceRequest _request;
		private string _key;

		internal CueGroupPreload(FaceCueRegistry registry, string groupName)
		{
			_registry = registry;
			GroupName = groupName;
		}

		/// <summary>
		/// The name of the streamable group this request loads, as the Cue Registry window shows it.
		/// </summary>
		public string GroupName { get; }

		/// <summary>
		/// True once the request has finished, whether or not the group was loaded.
		/// </summary>
		public bool IsDone { get; private set; }

		/// <summary>
		/// True when the group is loaded. False when the registry has no streamable group of that name, or its
		/// group could not be found under Resources. Read it once <see cref="IsDone"/> is true.
		/// </summary>
		public bool IsLoaded { get; private set; }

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
		public event Action<CueGroupPreload> Completed
		{
			add
			{
				if (IsDone) value?.Invoke(this);
				else _completed += value;
			}
			remove => _completed -= value;
		}

		/// <summary>
		/// Finishes the request now, on the main thread, and returns once the group is loaded.
		/// </summary>
		/// <remarks>
		/// The rest of the load happens in this call, so it suits a loading screen or any moment the frame time
		/// does not matter. Does nothing when the request has already finished.
		/// </remarks>
		public void WaitForCompletion()
		{
			if (IsDone) return;

			var group = _request != null ? _request.asset as RegistryGroup : null;
			if (_registry != null) _registry.CompleteGroupLoad(_key, this, group);
			else Finish(false);
		}

#if UNITY_2023_1_OR_NEWER
		/// <summary>
		/// Lets the request be awaited. The <c>await</c> finishes on the main thread once the request has
		/// finished, with <see cref="IsLoaded"/> as its result.
		/// </summary>
		/// <returns>The awaiter the compiler uses for <c>await</c>.</returns>
		/// <remarks>Await a request once, as with any <see cref="Awaitable"/>.</remarks>
		public Awaitable<bool>.Awaiter GetAwaiter()
		{
			var completion = new AwaitableCompletionSource<bool>();
			Completed += done => completion.SetResult(done.IsLoaded);
			return completion.Awaitable.GetAwaiter();
		}
#endif

		internal void Track(string key, ResourceRequest request)
		{
			_key = key;
			_request = request;
		}

		internal void Finish(bool loaded)
		{
			if (IsDone) return;
			IsLoaded = loaded;
			IsDone = true;
			_request = null;
			var handlers = _completed;
			_completed = null;
			handlers?.Invoke(this);
		}
	}
}
