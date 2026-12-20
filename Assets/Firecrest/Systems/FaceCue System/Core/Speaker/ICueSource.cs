// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;

namespace Firecrest.Systems.FaceCue
{












	internal interface ICueSource : IDisposable
	{







		PhonemeCueData TryLoadPhoneme(string clipId, string language);







		NeuralAnimationData TryLoadNeural(string clipId, string language);







		EmotionCueData TryLoadEmotion(string clipId, string language);






		void Reset();
	}
}
