// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System.Collections.Generic;

namespace Firecrest.Systems.FaceCue
{














	internal interface IManualLabelFeed
	{




		bool ManualFeedActive { get; }










		void AdvanceLabels(LineAudio audio, float audioSeconds);










		bool TryWeightsAt(float audioSeconds, out IReadOnlyList<float> weights);









		LabelFeedStatus FeedStatus { get; }
	}




	internal interface IManualLabelFrontier
	{





		bool TryGetNewestFrameSeconds(out float seconds);
	}
}
