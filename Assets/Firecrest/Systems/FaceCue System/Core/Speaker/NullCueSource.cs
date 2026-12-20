// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
namespace Firecrest.Systems.FaceCue
{



	internal sealed class NullCueSource : ICueSource
	{
		public PhonemeCueData TryLoadPhoneme(string clipId, string language) => null;

		public NeuralAnimationData TryLoadNeural(string clipId, string language) => null;

		public EmotionCueData TryLoadEmotion(string clipId, string language) => null;

		public void Reset() { }

		public void Dispose() { }
	}
}
