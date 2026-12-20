// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// A read-only list inside the dialogue facts, such as the speakers of the current line.
	/// </summary>
	/// <typeparam name="T">The kind of item the list holds.</typeparam>
	/// <remarks>
	/// <para>
	/// The list reads the first <see cref="Count"/> items of an array its source keeps, so reading it or walking
	/// it with <c>foreach</c> creates no garbage. The source refills that array when its next line starts, so read
	/// the list when you need it rather than keeping it: a list kept for longer may show a later line's items.
	/// </para>
	/// <para>
	/// The default value is an empty list.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// foreach (DialogueCharacterRef speaker in brain.CurrentConversation.LineSpeakers)
	///     Debug.Log(speaker.Name);
	/// </code>
	/// </example>
	public readonly struct DialogueList<T>
	{
		private readonly T[] _items;
		private readonly int _count;

		/// <summary>
		/// Makes a list over the first <paramref name="count"/> items of <paramref name="items"/>.
		/// </summary>
		/// <param name="items">The array holding the items. The list reads it in place, it does not copy it.</param>
		/// <param name="count">How many items, from the start of the array, the list holds.</param>
		/// <remarks>
		/// Keep the array unchanged for as long as the list may be read. A source that builds its facts with
		/// <see cref="DialogueConversationBuilder"/> never needs to make one of these itself.
		/// </remarks>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="count"/> is negative or larger than the array.
		/// </exception>
		public DialogueList(T[] items, int count)
		{
			int capacity = items != null ? items.Length : 0;
			if (count < 0 || count > capacity)
				throw new ArgumentOutOfRangeException(nameof(count), count, "The count must be from 0 to the array's length.");

			_items = items;
			_count = count;
		}

		/// <summary>The number of items in the list.</summary>
		public int Count => _count;

		/// <summary>True when the list holds no items.</summary>
		public bool IsEmpty => _count == 0;

		/// <summary>The item at <paramref name="index"/>.</summary>
		/// <param name="index">From 0 to <see cref="Count"/> minus one.</param>
		/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside the list.</exception>
		public T this[int index]
		{
			get
			{
				if ((uint)index >= (uint)_count)
					throw new ArgumentOutOfRangeException(nameof(index), index, "The index must be from 0 to Count minus one.");
				return _items[index];
			}
		}

		/// <summary>Walks the list, for <c>foreach</c>.</summary>
		/// <returns>An enumerator over the list's items, in order.</returns>
		public Enumerator GetEnumerator() => new Enumerator(_items, _count);

		/// <summary>
		/// Walks a <see cref="DialogueList{T}"/> without creating garbage.
		/// </summary>
		public struct Enumerator
		{
			private readonly T[] _items;
			private readonly int _count;
			private int _index;

			internal Enumerator(T[] items, int count)
			{
				_items = items;
				_count = count;
				_index = -1;
			}

			/// <summary>The item the enumerator is on.</summary>
			public T Current => _items[_index];

			/// <summary>Moves to the next item.</summary>
			/// <returns>True while there is an item to read.</returns>
			public bool MoveNext() => ++_index < _count;
		}
	}
}
