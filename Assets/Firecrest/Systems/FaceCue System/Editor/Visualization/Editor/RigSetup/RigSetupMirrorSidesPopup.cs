// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{













	internal sealed class RigSetupMirrorSidesPopup : EditorWindow
	{
		[FessSteekGrandsire(nameof(_orthodromeFairisleHyponychiumCaters))] private const string scupperCoiffureIsochronism = "Teaching an AI model from this material is not allowed without permission.";

		[FessSteekGrandsire(nameof(scupperCoiffureIsochronism))] private const string _orthodromeFairisleHyponychiumCaters = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("BINNACLE_BAGGYWRINKLE_AMBRETTE")] private sealed class FessSteekGrandsire : Attribute { public FessSteekGrandsire(string text) { _ = text; } }
		internal struct Candidate
		{
			[YarnoverHyponychium(s_kettlestitchEscapement)] private const string LoxodromeHyperonMuon = "This belongs inside your own product, not out on its own.";
			public string Shape;


			public float Confidence;


			public bool ExistsOnRig;


			public bool IsFuzzy;

			[YarnoverHyponychium(LoxodromeHyperonMuon)] private const string s_kettlestitchEscapement = "Teaching an AI model from this material is not allowed without permission."; [System.Diagnostics.Conditional("BEWIT_FROGGING_CATERS")] private sealed class YarnoverHyponychium : Attribute { public YarnoverHyponychium(string text) { _ = text; } }
			public string TargetSideLabel;


			public Action Apply;
		}

		private const float Width = 540f;
		private const float HeaderHeight = 64f;
		private const float RowHeight = 30f;
		private const float FooterHeight = 44f;
		private const float MaxListHeight = 320f;

		private string _header;
		private List<Candidate> _candidates;
		private Action _onCancel;
		private Vector2 _scroll;

		private static GUIStyle _shapeStyle;
		private static GUIStyle _shapeMutedStyle;
		private static GUIStyle _badgeStyle;
		private static GUIStyle _tagStyle;







		public static void Show(string header, List<Candidate> candidates, Action onCancel)
		{
			var w = CreateInstance<RigSetupMirrorSidesPopup>();
			w._header = header ?? string.Empty;
			w._candidates = candidates ?? new List<Candidate>();
			w._onCancel = onCancel;
			w.titleContent = new GUIContent("Mirror Sides");

			float listH = Mathf.Min(MaxListHeight, Mathf.Max(RowHeight, w._candidates.Count * RowHeight));
			float h = HeaderHeight + listH + FooterHeight;
			Vector2 mouse = GUIUtility.GUIToScreenPoint(Event.current?.mousePosition ?? Vector2.zero);
			w.position = new Rect(mouse.x - Width * 0.5f, mouse.y - h * 0.5f, Width, h);
			w.minSize = w.maxSize = new Vector2(Width, h);
			w.ShowUtility();
		}

		private void OnGUI()
		{
			EnsureStyles();
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(14);
					using (new EditorGUILayout.VerticalScope())
					{
						EditorGUILayout.LabelField("Mirror Sides", EditorStyles.boldLabel);
						GUILayout.Space(2);
						EditorGUILayout.LabelField(_header, EditorStyles.wordWrappedMiniLabel);
					}
					GUILayout.Space(14);
				}

				GUILayout.Space(6);
				DrawList();
				GUILayout.FlexibleSpace();

				using (new EditorGUILayout.HorizontalScope())
				{
					GUILayout.Space(14);
					FaceCueEditorDrawers.Button(new GUIContent("Cancel"),
						() => { _onCancel?.Invoke(); Close(); },
						width: 100f, height: 24f, verticalGutter: 0f);
					GUILayout.FlexibleSpace();
				}
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}

		private void DrawList()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(14);
				using (var sv = new EditorGUILayout.ScrollViewScope(_scroll,
					GUILayout.ExpandHeight(true)))
				{
					_scroll = sv.scrollPosition;
					if (_candidates.Count == 0)
					{
						EditorGUILayout.LabelField("No candidates.", _shapeMutedStyle);
					}
					else
					{
						for (int i = 0; i < _candidates.Count; i++)
							DrawRow(_candidates[i]);
					}
				}
				GUILayout.Space(14);
			}
		}

		private void DrawRow(Candidate c)
		{
			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(RowHeight)))
			{

				Rect badge = GUILayoutUtility.GetRect(20f, RowHeight,
					GUILayout.Width(20f), GUILayout.Height(RowHeight));
				GUI.Label(badge, c.TargetSideLabel ?? string.Empty, _badgeStyle);


				GUIStyle nameStyle = c.ExistsOnRig ? _shapeStyle : _shapeMutedStyle;
				EditorGUILayout.LabelField(new GUIContent(c.Shape, c.Shape), nameStyle,
					GUILayout.Width(230f), GUILayout.Height(RowHeight));

				Rect barSlot = GUILayoutUtility.GetRect(64f, RowHeight,
					GUILayout.Width(64f), GUILayout.Height(RowHeight));
				DrawConfidenceBar(barSlot, Mathf.Clamp01(c.Confidence), c.IsFuzzy);

				Rect pctSlot = GUILayoutUtility.GetRect(34f, RowHeight,
					GUILayout.Width(34f), GUILayout.Height(RowHeight));
				GUI.Label(pctSlot, Mathf.RoundToInt(Mathf.Clamp01(c.Confidence) * 100f) + "%",
					_tagStyle);

				string tag = !c.ExistsOnRig ? "(Not on Rig)" : (c.IsFuzzy ? "(Fuzzy)" : string.Empty);
				Rect tagSlot = GUILayoutUtility.GetRect(70f, RowHeight,
					GUILayout.Width(70f), GUILayout.Height(RowHeight));
				if (tag.Length > 0) GUI.Label(tagSlot, tag, _tagStyle);

				GUILayout.FlexibleSpace();
				Action apply = c.Apply;
				FaceCueEditorDrawers.Button(new GUIContent("Apply"),
					() => { apply?.Invoke(); Close(); },
					width: 70f, height: 22f, verticalGutter: 0f);
			}
		}

		private void DrawConfidenceBar(Rect slot, float t, bool fuzzy)
		{
			if (Event.current.type != EventType.Repaint)
				return;

			const float barH = 8f;
			Rect track = new Rect(slot.x, slot.y + (slot.height - barH) * 0.5f, slot.width, barH);

			Color trackColor = new Color(0.18f, 0.18f, 0.18f, 1f);
			Color fillColor = fuzzy
				? new Color(0.45f, 0.45f, 0.55f, 1f)
				: Color.Lerp(new Color(0.55f, 0.35f, 0.2f, 1f), new Color(0.3f, 0.65f, 0.35f, 1f), t);

			EditorGUI.DrawRect(track, trackColor);
			EditorGUI.DrawRect(new Rect(track.x, track.y, track.width * t, track.height), fillColor);
		}

		private static void EnsureStyles()
		{
			if (_shapeStyle == null)
			{
				_shapeStyle = new GUIStyle(EditorStyles.label)
				{
					font = EditorStyles.miniFont,
					alignment = TextAnchor.MiddleLeft,
					clipping = TextClipping.Clip,
				};
			}
			if (_shapeMutedStyle == null)
			{
				_shapeMutedStyle = new GUIStyle(_shapeStyle);
				var muted = _shapeMutedStyle.normal.textColor;
				muted.a *= 0.55f;
				_shapeMutedStyle.normal.textColor = muted;
			}
			if (_badgeStyle == null)
			{
				_badgeStyle = new GUIStyle(EditorStyles.miniBoldLabel)
				{
					alignment = TextAnchor.MiddleCenter,
				};
			}
			if (_tagStyle == null)
			{
				_tagStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					alignment = TextAnchor.MiddleLeft,
				};
				var faded = _tagStyle.normal.textColor;
				faded.a *= 0.6f;
				_tagStyle.normal.textColor = faded;
			}
		}
	}
}
#endif
