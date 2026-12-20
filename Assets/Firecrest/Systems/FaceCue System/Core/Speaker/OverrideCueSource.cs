// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{









	internal sealed class OverrideCueSource : ICueSource
	{
		private readonly ICueSource _inner;
		private readonly SpeakerContext _owner;

		public OverrideCueSource(ICueSource inner, SpeakerContext owner)
		{
			_inner = inner;
			_owner = owner;
		}

		public PhonemeCueData TryLoadPhoneme(string clipId, string language)
		{
			var func = _owner.LoadPhonemeFunc;
			return func != null ? func(clipId) : _inner.TryLoadPhoneme(clipId, language);
		}

		public NeuralAnimationData TryLoadNeural(string clipId, string language)
		{
			var func = _owner.LoadNeuralFunc;
			return func != null ? func(clipId) : _inner.TryLoadNeural(clipId, language);
		}

		public EmotionCueData TryLoadEmotion(string clipId, string language)
		{
			var func = _owner.LoadEmotionFunc;
			return func != null ? func(clipId) : _inner.TryLoadEmotion(clipId, language);
		}

		public void Reset() => _inner.Reset();

		public void Dispose() => _inner.Dispose();
	}
}
