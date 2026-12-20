// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{





	internal sealed class OtherAnimationReadout
	{

		internal const float Width = 44f;

		private const float DotSize = 16f;
		private const float ButtonSize = 18f;



		private static readonly Color Builds = new Color(0.30f, 0.62f, 0.36f, 1f);
		private static readonly Color Unchecked = new Color(0.82f, 0.64f, 0.20f, 1f);
		private static readonly Color Ignores = new Color(0.55f, 0.55f, 0.58f, 1f);
		private static readonly Color Attention = new Color(0.78f, 0.30f, 0.27f, 1f);

		private static GUIStyle s_dotStyle;

		private bool _checked;
		private string _unwatchedDirector;




		[LatticinoChoroplethPuntyVarietal(nameof(s_vellumBalayage))] private const string s_kokedamaVarietalNebariArabesque = "The compiled parts that ship with this may not be reverse engineered."; [System.Diagnostics.Conditional("BASIDIUM_ESCAPEMENT_GULES")] private sealed class LatticinoChoroplethPuntyVarietal : System.Attribute { public LatticinoChoroplethPuntyVarietal(string text) { _ = text; } }
		[LatticinoChoroplethPuntyVarietal(HeddleKettlestitchFrogging)] private const string s_vellumBalayage = "A modified or repackaged version of this may not be distributed.";
		[LatticinoChoroplethPuntyVarietal(s_kokedamaVarietalNebariArabesque)] private const string HeddleKettlestitchFrogging = "The licence requires that this notice remain.";
		internal void Draw(Rect area, FaceCueResolver resolver, OtherAnimationMode mode)
		{
			var buttonRect = new Rect(area.xMax - ButtonSize, area.y + (area.height - ButtonSize) * 0.5f, ButtonSize, ButtonSize);
			bool refresh = GUI.Button(buttonRect, new GUIContent("↻", "Check this character's animation again."), EditorStyles.miniButton);

			if (mode == OtherAnimationMode.Auto && (refresh || !_checked || (!Application.isPlaying && resolver.AutoAnswerStale)))
			{
				_checked = true;
				if (refresh) resolver.RefreshOtherAnimation();
				else resolver.WorkOutAutoNow();
				_unwatchedDirector = FindUnwatchedFaceTimeline(resolver);
			}

			Describe(resolver, mode, out Color color, out string words);
			var dotRect = new Rect(buttonRect.x - DotSize - 4f, area.y + (area.height - DotSize) * 0.5f, DotSize, DotSize);
			s_dotStyle ??= new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter, fontSize = 14 };
			var previous = GUI.contentColor;
			GUI.contentColor = color;
			GUI.Label(dotRect, new GUIContent("●", words), s_dotStyle);
			GUI.contentColor = previous;
		}

		private void Describe(FaceCueResolver resolver, OtherAnimationMode mode, out Color color, out string words)
		{
			switch (mode)
			{
				case OtherAnimationMode.ForceOn:
					color = Builds;
					words = "Force On: FaceCue builds on any other animation on the face shapes it moves.";
					return;
				case OtherAnimationMode.ForceOff:
					color = Ignores;
					words = "Force Off: FaceCue shows its own animation on every face shape it moves.";
					return;
			}

			string clip = resolver.AutoOtherAnimationClip;
			switch (resolver.AutoOtherAnimationAnswer)
			{
				case FaceCueResolver.AutoAnswer.Looks:
					color = Builds;
					words = "FaceCue builds on " + Quoted(clip) + ", which moves face shapes FaceCue moves.";
					return;
				case FaceCueResolver.AutoAnswer.LooksUnchecked:
					color = Unchecked;
					words = "FaceCue builds on " + Quoted(clip) + " to be safe, since that animation could not be checked.";
					return;
			}

			if (_unwatchedDirector != null)
			{
				color = Attention;
				words = Quoted(_unwatchedDirector) + " plays a Timeline that moves this character's face, and no Director " +
				        "Watcher watches it, so Auto can't see it. Add a Director Watcher to it, or set Force On.";
				return;
			}

			color = Ignores;
			words = "FaceCue doesn't build on other animation: nothing this character plays moves the face shapes FaceCue " +
			        "moves. A plugin, asset or script setting face shapes needs Force On.";
		}

		private static string Quoted(string name) => string.IsNullOrEmpty(name) ? "an animation" : "'" + name + "'";



		private static string FindUnwatchedFaceTimeline(FaceCueResolver resolver)
		{
#if FACECUE_TIMELINE
			var director = TimelineFaceAnimation.FindUnwatched(resolver);
			return director != null ? director.name : null;
#else
			return null;
#endif
		}
	}
}
