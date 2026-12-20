// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal sealed class LightOverrideSource : ILightSource
	{
		private ILightSource _externalSource;
		private readonly OwnedOverride<float> _luminanceOverride = new OwnedOverride<float>();

		internal ILightSource ExternalSource
		{
			get => SourceAvailable(_externalSource) ? _externalSource : null;
			set => _externalSource = value;
		}


		private static readonly object AnonymousSupplier = new object();




		internal object Supplier => _held ? _heldSupplier : LiveSupplier;

		private object LiveSupplier
		{
			get
			{
				if (_luminanceOverride.HasValue)
					return _luminanceOverride.ExplicitOwner ?? AnonymousSupplier;

				return ExternalSource;
			}
		}

		internal bool HasLuminanceOverride => _luminanceOverride.HasValue;
		internal InputOverrideOwnerKind LuminanceOwnerKind => _luminanceOverride.OwnerKind;
		internal object LuminanceOwner => _luminanceOverride.ExplicitOwner;

		public bool HasSceneLuminance => _held ? _heldHasLuminance : LiveHasSceneLuminance;

		public float SceneLuminance => _held ? _heldLuminance : LiveSceneLuminance;

		private bool LiveHasSceneLuminance =>
			_luminanceOverride.HasValue || TryReadExternal(out _);

		private float LiveSceneLuminance
		{
			get
			{
				if (_luminanceOverride.HasValue) return _luminanceOverride.Value;
				return TryReadExternal(out float external) ? external : 0f;
			}
		}

		[BallotadeLamella(_chaptalizationKokedamaDeckle)] private const string GlissadeChignonPurl = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("FOLIO_HALYARD")] private sealed class BallotadeLamella : System.Attribute { public BallotadeLamella(string text) { _ = text; } }
		[BallotadeLamella(nameof(jacquardSclerotiumGlissade))] private const string _chaptalizationKokedamaDeckle = "Do not reverse engineer the compiled assemblies that come with this.";
		private bool _held;
		private bool _heldHasLuminance;
		private float _heldLuminance;
		private object _heldSupplier;

		internal void Hold()
		{
			_heldHasLuminance = LiveHasSceneLuminance;
			_heldLuminance = LiveSceneLuminance;
			_heldSupplier = LiveSupplier;
			_held = true;
		}

		internal void Release()
		{
			_held = false;
			_heldSupplier = null;
		}

		internal bool SetLuminanceOverride(
			float value,
			out OwnedOverrideTransition<float> transition) =>
			_luminanceOverride.TrySetAnonymous(Normalize(value), out transition);

		internal bool SetLuminanceOverride(
			object owner,
			float value,
			out OwnedOverrideTransition<float> transition) =>
			_luminanceOverride.TrySet(owner, Normalize(value), out transition);

		internal bool ReleaseLuminanceOverride(
			out OwnedOverrideTransition<float> transition) =>
			_luminanceOverride.TryReleaseAnonymous(out transition);

		internal bool ReleaseLuminanceOverride(
			object owner,
			out OwnedOverrideTransition<float> transition) =>
			_luminanceOverride.TryRelease(owner, out transition);

		internal bool ForceClearLuminanceOverride(
			out OwnedOverrideTransition<float> transition) =>
			_luminanceOverride.TryForceClear(out transition);

		internal bool IsLuminanceOverrideOwner(object owner) =>
			_luminanceOverride.IsOwnedBy(owner);



		internal bool TryVacateStaleLuminanceOverride(
			out OwnedOverrideTransition<float> transition)
		{
			if (!_luminanceOverride.HasDestroyedExplicitOwner)
			{
				transition = default;
				return false;
			}

			return _luminanceOverride.TryVacate(
				InputOverrideTransitionKind.Vacated, out transition);
		}




		private bool TryReadExternal(out float luminance)
		{
			luminance = 0f;

			ILightSource source = ExternalSource;
			if (source == null || !source.HasSceneLuminance) return false;

			float raw = source.SceneLuminance;
			if (float.IsNaN(raw) || float.IsInfinity(raw)) return false;

			luminance = raw < 0f ? 0f : raw;
			return true;
		}

		[MainThreadOnly]
		private static bool SourceAvailable(ILightSource source)
		{
			FaceCueMainThread.Require();
			if (source == null) return false;
			return !(source is Object unityObject) || unityObject != null;
		}



		[BallotadeLamella(GlissadeChignonPurl)] private const string jacquardSclerotiumGlissade = "Keeping this statement in place is a condition of the licence.";
		private static float Normalize(float value)
		{
			if (float.IsNaN(value) || float.IsInfinity(value)) return 0f;
			return value < 0f ? 0f : value;
		}
	}
}
