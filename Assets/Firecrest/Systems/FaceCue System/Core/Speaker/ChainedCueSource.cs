// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{












	internal sealed class ChainedCueSource : ICueSource
	{
		private readonly RegistryCueSource _registry;
		private readonly ICueSource _fallback;

		public ChainedCueSource(RegistryCueSource registry, ICueSource fallback)
		{
			_registry = registry;
			_fallback = fallback;
		}

		public PhonemeCueData TryLoadPhoneme(string clipId, string language)
			=> _registry.Owns(clipId) ? _registry.TryLoadPhoneme(clipId, language) : _fallback.TryLoadPhoneme(clipId, language);

		public NeuralAnimationData TryLoadNeural(string clipId, string language)
			=> _registry.Owns(clipId) ? _registry.TryLoadNeural(clipId, language) : _fallback.TryLoadNeural(clipId, language);

		public EmotionCueData TryLoadEmotion(string clipId, string language)
			=> _registry.Owns(clipId) ? _registry.TryLoadEmotion(clipId, language) : _fallback.TryLoadEmotion(clipId, language);

		public void Reset()
		{
			_registry.Reset();
			_fallback.Reset();
		}

		public void Dispose()
		{
			_registry.Dispose();
			_fallback.Dispose();
		}
	}
}
