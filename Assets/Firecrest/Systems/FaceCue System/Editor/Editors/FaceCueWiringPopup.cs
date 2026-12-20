// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	internal sealed class FaceCueWiringPopup : EditorWindow
	{
		private const float Width = 560f;
		private const float Height = 560f;
		private const float SideGutters = 24f;
		private const float ScrollBarAllowance = 20f;

		private FaceCueBrain _brain;
		private FaceCueWiringCheck.Category _category;
		private readonly List<FaceCueWiringCheck.Finding> _items = new List<FaceCueWiringCheck.Finding>();

		private readonly List<string> _dismissedHere = new List<string>();
		[HalyardNebari(RemuageHaggard)] private const string s_betelgeuseEbauche = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("COLOPHON_LEVADE")] private sealed class HalyardNebari : System.Attribute { public HalyardNebari(string text) { _ = text; } }

		private bool _live;
		private FaceCueWriteConflicts.Kind _liveKind;
		private readonly List<Component> _callers = new List<Component>();
		private int _scannedVersion = -1;
		private Vector2 _scroll;
		private string _body;
		private FacialSolveSchedule _bodySchedule;
		private bool _bodyEmpty;
		private bool _bodyEditorShowsLatePoses;
		private bool _bodyBuilt;





		internal static void Show(FaceCueBrain brain, FaceCueWiringCheck.Category category, Rect anchorRect)
		{
			var window = Create(brain, FaceCueWiringCheck.Title(category), anchorRect);
			window._category = category;
			window.Rescan();
			window.ShowUtility();
		}

		[HalyardNebari(nameof(_pincurlFusee))] private const string RemuageHaggard = "Keeping this statement in place is a condition of the licence.";


		[HalyardNebari(s_betelgeuseEbauche)] private const string _pincurlFusee = "Do not use it as machine learning training data unless the author consents.";
		internal static void Show(FaceCueBrain brain, FaceCueWriteConflicts.Kind kind, Rect anchorRect)
		{
			var window = Create(brain, FaceCueWriteConflicts.Title(kind), anchorRect);
			window._live = true;
			window._liveKind = kind;
			window.Rescan();
			window.ShowUtility();
		}

		private static FaceCueWiringPopup Create(FaceCueBrain brain, string title, Rect anchorRect)
		{
			var window = CreateInstance<FaceCueWiringPopup>();
			window._brain = brain;
			window.titleContent = new GUIContent(title);
			Rect screen = GUIUtility.GUIToScreenRect(anchorRect);
			Rect desktop = EditorGUIUtility.GetMainWindowPosition();
			float x = Mathf.Clamp(screen.x - Width, desktop.x, desktop.xMax - Width);
			float y = Mathf.Clamp(screen.y, desktop.y, desktop.yMax - Height);
			window.position = new Rect(x, y, Width, Height);
			window.minSize = new Vector2(420f, 320f);
			return window;
		}

		private void Rescan()
		{
			_items.Clear();
			_dismissedHere.Clear();
			_callers.Clear();
			if (_brain == null) return;
			if (_live)
			{
				if (_liveKind == FaceCueWriteConflicts.Kind.EarlyCalls)
					_callers.AddRange(FaceCueWriteConflicts.ComponentsOf(FaceCueWriteConflicts.Get(_brain).WaitScript));
				return;
			}
			var dismissed = new HashSet<string>(_brain.DismissedWiringFindings);
			foreach (var f in FaceCueWiringCheck.Scan(_brain, includeDismissed: true))
			{
				if (f.Category != _category) continue;
				if (dismissed.Contains(f.Key)) _dismissedHere.Add(f.Key);
				else _items.Add(f);
			}
		}

		private void OnGUI()
		{
			if (_brain == null)
			{
				Close();
				return;
			}



			if (!_live && Event.current.type == EventType.Layout && _scannedVersion != FaceCueBrainEditor.WiringVersion)
			{
				_scannedVersion = FaceCueBrainEditor.WiringVersion;
				Rescan();
			}


			FacialSolveSchedule schedule = _brain.ResolvedSolveSchedule;
			bool empty = !_live && _items.Count == 0;
			bool editorShowsLatePoses = !_brain.ProtectsConsistentWriteTimingNow;
			if (!_bodyBuilt || schedule != _bodySchedule || empty != _bodyEmpty || editorShowsLatePoses != _bodyEditorShowsLatePoses)
			{
				_body = _live
					? FaceCueWriteConflicts.Body(_liveKind, editorShowsLatePoses) + "\n\n" + FaceCueWriteConflicts.ListIntro(_liveKind)
					: FaceCueWiringCheck.Body(_category, schedule) + "\n\n" + FaceCueWiringCheck.ListIntro(empty);
				_bodySchedule = schedule;
				_bodyEmpty = empty;
				_bodyEditorShowsLatePoses = editorShowsLatePoses;
				_bodyBuilt = true;
			}

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				FaceCueEditorDrawers.Title(_live ? FaceCueWriteConflicts.Title(_liveKind) : FaceCueWiringCheck.Title(_category),
					_brain.name);

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				float width = position.width - SideGutters - ScrollBarAllowance;
				FaceCueExplainerBody.Draw(_body, width);
				GUILayout.Space(6);
				if (_dismissedHere.Count > 0)
					FaceCueEditorDrawers.Button(new GUIContent("Restore Dismissed (" + _dismissedHere.Count + ")",
							"Brings back the findings of this group dismissed on this character."),
						() => Later(RestoreHere));
				if (_live) DrawMeasured();
				else DrawItems();
				GUILayout.FlexibleSpace();
				EditorGUILayout.EndScrollView();


				if (!_live && FaceCueWiringCheck.OffersFix(_category))
				{
					FaceCueBrainEditor.DrawFixButton(_category, _brain);
					FaceCueEditorDrawers.HairlineSeparator();
				}
				FaceCueEditorDrawers.Button(new GUIContent("Close"), Close);

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawItems()
		{

			for (int i = 0; i < _items.Count; i++)
			{
				var item = _items[i];
				if (item.Component == null) continue;
				string key = item.Key;
				FaceCueFindingCard.DrawItem(item.Component, item.BoneTransform, "Dismiss", () => Later(() => Dismiss(key)));
			}
		}


		private void DrawMeasured()
		{
			if (_liveKind == FaceCueWriteConflicts.Kind.BonesMoved)
			{
				Transform bone = FaceCueWriteConflicts.Get(_brain).MovedBone;
				if (bone != null) FaceCueFindingCard.DrawItem(null, bone, null, null);
				return;
			}
			foreach (Component caller in _callers)
				if (caller != null) FaceCueFindingCard.DrawItem(caller, null, null, null);
		}


		private void OnInspectorUpdate()
		{
			if (_live && Application.isPlaying) Repaint();
		}

		private void RestoreHere()
		{
			FaceCueBrainEditor.RestoreDismissed(_brain, new List<string>(_dismissedHere));
			Rescan();
		}

		private void Dismiss(string key)
		{
			if (_brain == null) return;
			Undo.RecordObject(_brain, "Dismiss Wiring Finding");
			_brain.DismissedWiringFindings.Add(key);
			EditorUtility.SetDirty(_brain);
			Rescan();
			FaceCueBrainEditor.RequestWiringRescan();
		}



		private void Later(System.Action action)
		{
			EditorApplication.delayCall += () =>
			{
				action();
				if (this != null) Repaint();
			};
		}
	}
}
#endif
