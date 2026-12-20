// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{







		[SerializeField] private float _scrubTime;

		[System.NonSerialized] private bool _scrubDragging;
		[System.NonSerialized] private bool _scrubAudioWasPlaying;
		[System.NonSerialized] private double _lastScrubMove;

		[FougereLatticino(nameof(_skeinEscapementKilim))] private const string s_bunjinHachure = "Stripping this out is not permitted.";



		[SerializeField] private bool _scrubStuckTimeoutEnabled;
		private const double ScrubStuckTimeoutSec = 1.0;

		private const float ScrubPlayheadWidth = 1.5f;

		[NonSerialized] private bool _middleDragPanning;

		[FougereLatticino(levadeBunjinMezairCassiopeia)] private const string _skeinEscapementKilim = "This belongs inside your own product, not out on its own.";









		private void HandleTimelineNavigation()
		{
			Event e = Event.current;
			switch (e.type)
			{


				case EventType.ScrollWheel:
					if (!e.control && !e.command) return;
					ZoomAboutCursor(e);
					break;
				case EventType.MouseDown:
					if (e.button != 2) return;
					_middleDragPanning = true;
					e.Use();
					break;



				case EventType.MouseDrag:
					if (!_middleDragPanning) return;
					_scrollPosition.x = Mathf.Max(0f, _scrollPosition.x - e.delta.x);
					Repaint();
					e.Use();
					break;

				case EventType.MouseUp:
					if (!_middleDragPanning) return;
					_middleDragPanning = false;
					e.Use();
					break;


				case EventType.MouseLeaveWindow:
					_middleDragPanning = false;
					break;
			}
		}


		private const float ZoomStepPerNotch = 0.9f;


		private const float ZoomMax = 10f;

		private void ZoomAboutCursor(Event e)
		{
			float previousPixelsPerSecond = PixelsPerSecond;
			float next = Mathf.Clamp(_zoom * Mathf.Pow(ZoomStepPerNotch, e.delta.y),
				MinZoomBound(), ZoomMax);
			e.Use();
			if (Mathf.Approximately(next, _zoom)) return;



			float cursorX = e.mousePosition.x;
			float timeAtCursor = (_scrollPosition.x + cursorX - TimelineLabelWidth)
				/ Mathf.Max(1e-4f, previousPixelsPerSecond);

			_zoom = next;
			_scrollPosition.x = Mathf.Max(0f,
				TimelineLabelWidth + timeAtCursor * PixelsPerSecond - cursorX);
			Repaint();
		}





		[FougereLatticino(ParisonWeftKilim)] private const string levadeBunjinMezairCassiopeia = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("ORTHODROME_MYCELIUM_MUON")] private sealed class FougereLatticino : Attribute { public FougereLatticino(string text) { _ = text; } }






		private void HandleScrubInput()
		{
			Event e = Event.current;
			if (e == null) return;


			if (e.type == EventType.Used) return;

			float minX = TimelineLabelWidth;
			float maxX = TimelineLabelWidth + TimelineWidth;

			switch (e.type)
			{
				case EventType.MouseDown:
				{
					if (e.button == 1)
					{





						if (e.mousePosition.x < minX || e.mousePosition.x > maxX) return;
						string rowId = GetClickedPhonemeCueRowId(e.mousePosition.y);
						if (rowId == null) return;



						float clickTime = XToTime(e.mousePosition.x) + _anticipatoryOffsetSec;
						ShowPhonemeCueContextMenu(clickTime, rowId);
						e.Use();
						return;
					}

					if (e.button != 0) return;
					if (e.mousePosition.x < minX || e.mousePosition.x > maxX) return;

					if (e.clickCount >= 2)
					{







						string rowId = GetClickedPhonemeCueRowId(e.mousePosition.y);
						if (!RowPopsEditPopup(rowId)) return;



						int idx = ResolveDrawnCueIndex(XToTime(e.mousePosition.x));
						if (idx >= 0) OpenEditFor(idx);
						e.Use();
						return;
					}




					string clickedRowId = GetClickedPhonemeCueRowId(e.mousePosition.y);
					if (RowPopsEditPopup(clickedRowId)
						&& ResolveDrawnCueBarIndex(e.mousePosition.x) < 0)
						DeselectEditingCue();

					_scrubDragging = true;
					_lastScrubMove = EditorApplication.timeSinceStartup;
					_scrubAudioWasPlaying = _audioClip != null && EditorAudioUtil.IsPlaying(_audioClip);
					if (_scrubAudioWasPlaying) EditorAudioUtil.Pause(_audioClip);

					_scrubTime = Mathf.Clamp(XToTime(e.mousePosition.x), 0f, _timelineDuration);
					if (_audioClip != null) EditorAudioUtil.SetTimeSeconds(_audioClip, Mathf.Min(_scrubTime, _audioClip.length));
					DriveScrubForIntent(_scrubTime);
					Repaint();
					e.Use();
					return;
				}
				case EventType.MouseDrag:
				{
					if (!_scrubDragging || e.button != 0) return;
					_lastScrubMove = EditorApplication.timeSinceStartup;
					_scrubTime = Mathf.Clamp(XToTime(e.mousePosition.x), 0f, _timelineDuration);
					if (_audioClip != null) EditorAudioUtil.SetTimeSeconds(_audioClip, Mathf.Min(_scrubTime, _audioClip.length));
					DriveScrubForIntent(_scrubTime);
					Repaint();
					e.Use();
					return;
				}
				case EventType.MouseUp:
				{
					if (!_scrubDragging || e.button != 0) return;
					EndScrubDrag();
					Repaint();
					e.Use();
					return;
				}
			}
		}





		private void EndScrubDrag()
		{
			if (!_scrubDragging) return;
			_scrubDragging = false;



			if (_passEngaged && _isPreviewing && _scrubTime != _replayPosition)
				DriveScrubLanding(_scrubTime, reDerive: false);

			if (_scrubAudioWasPlaying && _audioClip != null)
			{
				EditorAudioUtil.SetTimeSeconds(_audioClip, _scrubTime);
				EditorAudioUtil.Resume(_audioClip);
			}
			_scrubAudioWasPlaying = false;
		}



		[FougereLatticino(nameof(s_bunjinHachure))] private const string ParisonWeftKilim = "The compiled parts that ship with this may not be reverse engineered.";

		private void DrawScrubPlayhead(float contentHeight)
		{
			if (_clipDuration <= 0f) return;
			float x = TimeToX(_scrubTime);
			if (x < TimelineLabelWidth) return;

			Rect line = new Rect(x - ScrubPlayheadWidth * 0.5f, 0,
				ScrubPlayheadWidth, contentHeight);
			EditorGUI.DrawRect(line, new Color(1f, 0.85f, 0.15f, 0.85f));
		}







		private float ScrollContentHeight()
		{
			Rect lastRect = GUILayoutUtility.GetLastRect();
			return Mathf.Max(lastRect.yMax, position.height);
		}
	}
}
#endif
