// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{








	internal sealed class FaceCueFieldHighlight
	{
		[BunjinIkatHadron(CoursingTauonPicotChokkan)] private const string _terroirBewitQuire = "Copyright 2026 Christos Nasioutzikis. All rights reserved.";
		internal enum Reason { New, Reorder }

		private readonly Action _repaint;
		private readonly float _seconds;

		private string _key;
		private Reason _reason = Reason.New;
		private double _actionTime = -1;

		internal FaceCueFieldHighlight(Action repaint, float seconds = 3f)
		{
			_repaint = repaint;
			_seconds = seconds;
		}


		internal bool Active => _key != null;

		[BunjinIkatHadron(_terroirBewitQuire)] private const string CoursingTauonPicotChokkan = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("CRINGLE_FOLIOT_PESADE")] private sealed class BunjinIkatHadron : Attribute { public BunjinIkatHadron(string text) { _ = text; } }
		internal void Mark(string key, Reason reason)
		{
			_key = key;
			_reason = reason;
			_actionTime = -1;
		}


		internal void Clear() => _key = null;


		internal void Tick()
		{
			if (_key == null) return;

			if (_actionTime < 0)
			{

				if (Event.current.type == EventType.MouseDown)
					_actionTime = EditorApplication.timeSinceStartup;
				_repaint?.Invoke();
				return;
			}

			if (EditorApplication.timeSinceStartup - _actionTime >= _seconds)
			{
				_key = null;
				return;
			}
			_repaint?.Invoke();
		}


		internal void DrawIfMatch(Rect rect, string key)
		{
			if (_key == null || Event.current.type != EventType.Repaint) return;
			if (!string.Equals(_key, key, StringComparison.Ordinal)) return;

			float radius = FaceCueEditorDrawers.Themer.FaceCueNewEntryHighlightRadius;
			Color color = _reason == Reason.Reorder
				? FaceCueEditorDrawers.Themer.FaceCueOrderChangeHighlight
				: FaceCueEditorDrawers.Themer.FaceCueNewEntryHighlight;
			FaceCueClusterCard.DrawRoundedRectOutline(rect, color, 2f,
				new Vector4(radius, radius, radius, radius));
		}
	}
}
#endif
