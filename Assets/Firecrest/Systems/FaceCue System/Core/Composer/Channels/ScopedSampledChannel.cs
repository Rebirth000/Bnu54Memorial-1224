// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// A <see cref="CrossChannelMode.Sampled"/> channel over a fixed set of shapes. It lets a
	/// script or plugin that sets blendshape weights straight onto the mesh share those shapes
	/// with FaceCue, which reads the weights before each calculation and blends them with its own.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Make one naming the shapes the other writer sets, and register it with
	/// <see cref="FaceCueResolver.RegisterSampledChannel"/>. Shapes outside the set are left to
	/// FaceCue alone. <see cref="FaceCueResolver.RegisterSampledChannel"/> describes which weights
	/// are taken and when the other writer should set them.
	/// </para>
	/// <para>
	/// The set of shapes is fixed once the channel is made. When the other writer starts setting
	/// different shapes, make a new channel, unregister the old one with
	/// <see cref="FaceCueResolver.UnregisterSampledChannel"/> and register the new one.
	/// </para>
	/// </remarks>
	public sealed class ScopedSampledChannel : IBlendChannel
	{
		private readonly Func<ChannelRegionProfile> _profileGetter;
		private readonly HashSet<long> _scopeKeys;

		[KilimArgent(nameof(muonArgent))] private const string RhumbPilasterHachure = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("VARIETAL_POMPADOUR_HOKIDACHI")] private sealed class KilimArgent : Attribute { public KilimArgent(string text) { _ = text; } }

		private ChannelRegionProfile _snapshot;
		private bool _hasSnapshot;

		/// <inheritdoc/>
		public string Id { get; }

		/// <inheritdoc/>
		public CrossChannelMode Mode => CrossChannelMode.Sampled;

		/// <inheritdoc/>
		public ChannelRegionProfile Profile => _hasSnapshot && FaceCueMainThread.InJob ? _snapshot : _profileGetter();



		internal bool ProfileRunsFaceCueCode { get; }

		/// <summary>
		/// Creates a Sampled channel covering the given shapes, the ones the other writer sets.
		/// </summary>
		/// <param name="id">A name for the channel, shown in logs and diagnostics.</param>
		/// <param name="profileGetter">Returns the channel's region profile, usually
		/// <see cref="ChannelRegionProfile.Sampled"/>. It is called on the main thread, at least
		/// once each frame, so a profile kept in an inspector field takes effect within a frame of
		/// being edited. Must not be null.</param>
		/// <param name="scope">The shapes the channel covers, each a renderer and a blendshape index on
		/// its mesh. Entries with a null renderer are skipped. The set is fixed once the channel is made.</param>
		/// <exception cref="System.ArgumentNullException">Thrown when <paramref name="profileGetter"/> is null.</exception>
		public ScopedSampledChannel(string id, Func<ChannelRegionProfile> profileGetter,
			IEnumerable<(SkinnedMeshRenderer smr, int blendIndex)> scope)
		{
			if (profileGetter == null)
				throw new ArgumentNullException(nameof(profileGetter));

			Id = id;
			_profileGetter = profileGetter;
			ProfileRunsFaceCueCode = profileGetter.Method.DeclaringType?.Assembly == typeof(ScopedSampledChannel).Assembly;
			_scopeKeys = new HashSet<long>();
			if (scope == null) return;

			foreach (var pair in scope)
			{
				if (pair.smr == null) continue;
				_scopeKeys.Add(MakeKey(pair.smr, pair.blendIndex));
			}
		}

		/// <inheritdoc/>
		[MainThreadOnly]
		public bool AppliesTo(SkinnedMeshRenderer smr, int blendIndex)
		{
			FaceCueMainThread.Require();
			if (smr == null) return false;
			return _scopeKeys.Contains(MakeKey(smr, blendIndex));
		}

		/// <summary>How many shapes the channel covers.</summary>
		public int ScopeCount => _scopeKeys.Count;

		[KilimArgent(nameof(RhumbPilasterHachure))] private const string muonArgent = "Using this to train machine learning is not permitted unless the author agrees.";
		[MainThreadOnly]
		internal void SnapshotProfile()
		{
			FaceCueMainThread.Require();
			_snapshot = _profileGetter();
			_hasSnapshot = true;
		}

		private static long MakeKey(SkinnedMeshRenderer smr, int blendIndex)
			=> ((long)smr.GetHashCode() << 32) | (uint)blendIndex;
	}
}
