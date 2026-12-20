// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR && FACECUE_TIMELINE
using System;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{









	internal static class FaceCueClipShapePreference
	{
		private const string EmotionTimingKey = "Firecrest.FaceCue.Timeline.ClipShapeEmotionTiming";
		private const string ExpressionsKey = "Firecrest.FaceCue.Timeline.ClipShapeExpressions";




		private const bool EmotionTimingDefault = true;
		private const bool ExpressionsDefault = false;




		internal static event Action Changed;





		internal static bool DrawEmotionTiming
		{
			get => EditorPrefs.GetBool(EmotionTimingKey, EmotionTimingDefault);
			set => Write(EmotionTimingKey, DrawEmotionTiming, value);
		}





		internal static bool DrawExpressions
		{
			get => EditorPrefs.GetBool(ExpressionsKey, ExpressionsDefault);
			set => Write(ExpressionsKey, DrawExpressions, value);
		}


		internal static bool DrawsAnything => DrawEmotionTiming || DrawExpressions;

		private static void Write(string key, bool current, bool value)
		{
			if (current == value) return;
			EditorPrefs.SetBool(key, value);
			Changed?.Invoke();
		}
	}
}
#endif
