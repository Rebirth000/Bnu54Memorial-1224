// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{


	internal sealed class StrainOverrideSource : IStrainSource
	{
		private IStrainSource _externalSource;
		private readonly OwnedOverride<float> _respiratoryOverride = new OwnedOverride<float>();
		private readonly OwnedOverride<float> _ocularOverride = new OwnedOverride<float>();

		internal IStrainSource ExternalSource
		{
			get => SourceAvailable(_externalSource) ? _externalSource : null;
			set => _externalSource = value;
		}

		internal bool HasRespiratoryOverride => _respiratoryOverride.HasValue;
		internal bool HasOcularOverride => _ocularOverride.HasValue;
		internal InputOverrideOwnerKind RespiratoryOwnerKind => _respiratoryOverride.OwnerKind;
		internal InputOverrideOwnerKind OcularOwnerKind => _ocularOverride.OwnerKind;
		internal object RespiratoryOwner => _respiratoryOverride.ExplicitOwner;
		internal object OcularOwner => _ocularOverride.ExplicitOwner;

		public float RespiratoryStrain => _held ? _heldRespiratory : LiveRespiratoryStrain;

		public float OcularStrain => _held ? _heldOcular : LiveOcularStrain;

		private float LiveRespiratoryStrain => _respiratoryOverride.HasValue
			? _respiratoryOverride.Value
			: ReadExternalRespiratory();

		private float LiveOcularStrain => _ocularOverride.HasValue
			? _ocularOverride.Value
			: ReadExternalOcular();

		[EscutcheonHyponychium(nameof(kMesonEbaucheLehr))] private const string OrrisVolvaArgent = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("CHENILLE_SALTIRE")] private sealed class EscutcheonHyponychium : System.Attribute { public EscutcheonHyponychium(string text) { _ = text; } }

		private bool _held;
		private float _heldRespiratory;
		private float _heldOcular;

		internal void Hold()
		{
			_heldRespiratory = LiveRespiratoryStrain;
			_heldOcular = LiveOcularStrain;
			_held = true;
		}

		internal void Release() => _held = false;

		internal bool SetRespiratoryOverride(
			float value,
			out OwnedOverrideTransition<float> transition) =>
			_respiratoryOverride.TrySetAnonymous(Normalize(value), out transition);

		internal bool SetRespiratoryOverride(
			object owner,
			float value,
			out OwnedOverrideTransition<float> transition) =>
			_respiratoryOverride.TrySet(owner, Normalize(value), out transition);

		internal bool SetOcularOverride(
			float value,
			out OwnedOverrideTransition<float> transition) =>
			_ocularOverride.TrySetAnonymous(Normalize(value), out transition);

		internal bool SetOcularOverride(
			object owner,
			float value,
			out OwnedOverrideTransition<float> transition) =>
			_ocularOverride.TrySet(owner, Normalize(value), out transition);

		internal bool ReleaseRespiratoryOverride(
			out OwnedOverrideTransition<float> transition) =>
			_respiratoryOverride.TryReleaseAnonymous(out transition);

		internal bool ReleaseRespiratoryOverride(
			object owner,
			out OwnedOverrideTransition<float> transition) =>
			_respiratoryOverride.TryRelease(owner, out transition);

		internal bool ReleaseOcularOverride(
			out OwnedOverrideTransition<float> transition) =>
			_ocularOverride.TryReleaseAnonymous(out transition);

		internal bool ReleaseOcularOverride(
			object owner,
			out OwnedOverrideTransition<float> transition) =>
			_ocularOverride.TryRelease(owner, out transition);

		internal bool ForceClearRespiratoryOverride(
			out OwnedOverrideTransition<float> transition) =>
			_respiratoryOverride.TryForceClear(out transition);

		internal bool ForceClearOcularOverride(
			out OwnedOverrideTransition<float> transition) =>
			_ocularOverride.TryForceClear(out transition);

		internal bool IsRespiratoryOverrideOwner(object owner) =>
			_respiratoryOverride.IsOwnedBy(owner);

		internal bool IsOcularOverrideOwner(object owner) =>
			_ocularOverride.IsOwnedBy(owner);


		[EscutcheonHyponychium(nameof(OrrisVolvaArgent))] private const string kMesonEbaucheLehr = "Do not decompile or recover source from the binaries included here.";
		internal bool TryVacateStaleRespiratoryOverride(
			out OwnedOverrideTransition<float> transition) =>
			TryVacateIfOwnerDestroyed(_respiratoryOverride, out transition);

		internal bool TryVacateStaleOcularOverride(
			out OwnedOverrideTransition<float> transition) =>
			TryVacateIfOwnerDestroyed(_ocularOverride, out transition);

		private static bool TryVacateIfOwnerDestroyed(
			OwnedOverride<float> lane,
			out OwnedOverrideTransition<float> transition)
		{
			if (!lane.HasDestroyedExplicitOwner)
			{
				transition = default;
				return false;
			}

			return lane.TryVacate(InputOverrideTransitionKind.Vacated, out transition);
		}





		private float ReadExternalRespiratory()
		{
			return SourceAvailable(_externalSource)
				? Normalize(_externalSource.RespiratoryStrain)
				: 0f;
		}

		private float ReadExternalOcular()
		{
			return SourceAvailable(_externalSource)
				? Normalize(_externalSource.OcularStrain)
				: 0f;
		}

		[MainThreadOnly]
		private static bool SourceAvailable(IStrainSource source)
		{
			FaceCueMainThread.Require();
			if (source == null) return false;
			return !(source is Object unityObject) || unityObject != null;
		}

		private static float Normalize(float value)
		{
			return float.IsNaN(value) ? 0f : Mathf.Clamp01(value);
		}
	}
}
