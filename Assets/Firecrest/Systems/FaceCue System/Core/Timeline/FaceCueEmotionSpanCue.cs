// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.



#if FACECUE_TIMELINE
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{










	internal readonly struct FaceCueEmotionSpanCue
	{

		internal readonly ParsedEmotionCue Cue;





		internal readonly bool IgnoreSecondaryStagger;






		internal readonly bool ExemptFromMinCueDuration;

		private FaceCueEmotionSpanCue(ParsedEmotionCue cue, bool ignoreSecondaryStagger,
			bool exemptFromMinCueDuration)
		{
			Cue = cue;
			IgnoreSecondaryStagger = ignoreSecondaryStagger;
			ExemptFromMinCueDuration = exemptFromMinCueDuration;
		}









































		internal static FaceCueEmotionSpanCue Build(string emotion, float intensity, double duration,
			EmotionLibrary library, float rise, float fall)
		{
			if (library != null && library.TryResolveName(emotion, out string resolved))
				emotion = resolved;

			rise = Mathf.Max(0f, rise);
			fall = Mathf.Max(0f, fall);

			float start = rise;
			float end = Mathf.Max(start, (float)duration - fall);

			var cue = new ParsedEmotionCue
			{
				Start = start,
				End = end,
				Emotion = emotion,
				Intensity = Mathf.Clamp01(intensity),
				RampUp = rise,
				RampDown = fall,
			};

			return new FaceCueEmotionSpanCue(cue, true, false);
		}
	}
}
#endif
