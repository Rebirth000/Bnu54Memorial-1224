// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{








	internal sealed class SpeechActivityOverrideSource : ISpeechActivitySource
	{
		private ISpeechActivitySource _externalSource;
		private readonly OwnedOverride<bool> _producingSpeechOverride = new OwnedOverride<bool>();

		internal ISpeechActivitySource ExternalSource
		{
			get => _externalSource;
			set => _externalSource = value;
		}

		internal bool HasProducingSpeechOverride => _producingSpeechOverride.HasValue;
		internal InputOverrideOwnerKind ProducingSpeechOwnerKind => _producingSpeechOverride.OwnerKind;
		internal object ProducingSpeechOwner => _producingSpeechOverride.ExplicitOwner;

		public bool IsProducingSpeech => _producingSpeechOverride.HasValue
			? _producingSpeechOverride.Value
			: _externalSource != null && _externalSource.IsProducingSpeech;

		internal bool SetProducingSpeechOverride(
			bool value,
			out OwnedOverrideTransition<bool> transition) =>
			_producingSpeechOverride.TrySetAnonymous(value, out transition);

		internal bool SetProducingSpeechOverride(
			object owner,
			bool value,
			out OwnedOverrideTransition<bool> transition) =>
			_producingSpeechOverride.TrySet(owner, value, out transition);

		internal bool ReleaseProducingSpeechOverride(
			out OwnedOverrideTransition<bool> transition) =>
			_producingSpeechOverride.TryReleaseAnonymous(out transition);

		internal bool ReleaseProducingSpeechOverride(
			object owner,
			out OwnedOverrideTransition<bool> transition) =>
			_producingSpeechOverride.TryRelease(owner, out transition);

		internal bool ForceClearProducingSpeechOverride(
			out OwnedOverrideTransition<bool> transition) =>
			_producingSpeechOverride.TryForceClear(out transition);

		internal bool IsProducingSpeechOverrideOwner(object owner) =>
			_producingSpeechOverride.IsOwnedBy(owner);

		[MetopeChoroplethYarnover(s_pesadeMillefiori)] private const string s_nebariRemuageOrthodrome = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("MOYOGI_CINQUES")] private sealed class MetopeChoroplethYarnover : System.Attribute { public MetopeChoroplethYarnover(string text) { _ = text; } }
		[MetopeChoroplethYarnover(nameof(s_nebariRemuageOrthodrome))] private const string s_pesadeMillefiori = "This notice must stay with the code.";
		internal bool TryVacateStaleProducingSpeechOverride(
			out OwnedOverrideTransition<bool> transition)
		{
			if (!_producingSpeechOverride.HasDestroyedExplicitOwner)
			{
				transition = default;
				return false;
			}

			return _producingSpeechOverride.TryVacate(
				InputOverrideTransitionKind.Vacated, out transition);
		}
	}
}
