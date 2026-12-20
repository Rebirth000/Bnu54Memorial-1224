// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{




	internal sealed partial class RegistryWindow
	{
		private readonly Dictionary<string, bool> _expanded = new Dictionary<string, bool>();

		private readonly Dictionary<string, string> _renameBuffers = new Dictionary<string, string>();

		private string _editingGroupKey;
		private string _selectAnchor;

		private string _dropHoverKey;




		private static GUIStyle s_slotTagStyle;
		private static GUIStyle SlotTagStyle => s_slotTagStyle ??= new GUIStyle(EditorStyles.label)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleLeft,
		};

		private static GUIStyle s_clipIdStyle;
		private static GUIStyle ClipIdStyle => s_clipIdStyle ??= new GUIStyle(EditorStyles.label)
		{
			alignment = TextAnchor.MiddleLeft,
		};



		private static GUIStyle s_languageTagStyle;
		private static GUIStyle LanguageTagStyle => s_languageTagStyle ??= new GUIStyle(EditorStyles.label)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleCenter,
			clipping = TextClipping.Overflow,
		};


		private static readonly Dictionary<(string, CueLanguageSource, bool), GUIContent> s_languageTags =
			new Dictionary<(string, CueLanguageSource, bool), GUIContent>();

		private const float LanguageTagPadding = 4f;
		private const float LanguageCheckSize = 16f;


		private static readonly GUIContent WidestLanguageTag = new GUIContent("MMM?");
		private static float s_codeSlotWidth;
		private static int s_codeSlotFontSize = -1;


		private const string NoLanguageTag = "+";

		private static GUIContent s_confirmContent;




		private float DrawLanguageTag(Rect idRect, GroupSlot slot, in RegistryGroup.ClipEntry entry)
		{
			bool marked = CueLanguages.IsMarked(entry.language);
			bool guess = marked && entry.languageLowConfidence;

			var cacheKey = (entry.language ?? "", entry.languageSource, guess);
			if (!s_languageTags.TryGetValue(cacheKey, out var content))
				s_languageTags[cacheKey] = content = new GUIContent(
					marked ? entry.language.ToUpperInvariant() + (guess ? "?" : "") : NoLanguageTag,
					LanguageTagTooltip(entry.language, entry.languageSource, guess));

			var t = FaceCueEditorDrawers.Themer;
			var style = LanguageTagStyle;
			style.fontSize = t.RegistryEntryTagFontSize;
			if (s_codeSlotFontSize != style.fontSize)
			{
				s_codeSlotFontSize = style.fontSize;
				s_codeSlotWidth = style.CalcSize(WidestLanguageTag).x + LanguageTagPadding * 2f;
			}
			float checkSlot = LanguageCheckSize + LanguageTagPadding;
			float slotWidth = s_codeSlotWidth + checkSlot;
			if (slotWidth >= idRect.width) return 0f;

			Rect tagRect = new Rect(idRect.xMax - slotWidth, idRect.y, s_codeSlotWidth, idRect.height);
			Color saved = style.normal.textColor;
			Color tint = t.RegistryEntryTagColor;
			style.normal.textColor = marked ? tint : new Color(tint.r, tint.g, tint.b, tint.a * 0.45f);
			EditorGUIUtility.AddCursorRect(tagRect, MouseCursor.Link);
			var row = entry;
			if (GUI.Button(tagRect, content, style))
				ShowLanguageMenu(tagRect, new List<CueLanguageEdits.Target> { new CueLanguageEdits.Target(slot.group, row) });
			style.normal.textColor = saved;

			if (guess)
			{
				Rect checkRect = new Rect(tagRect.xMax + (checkSlot - LanguageCheckSize) * 0.5f,
					idRect.y + (idRect.height - LanguageCheckSize) * 0.5f, LanguageCheckSize, LanguageCheckSize);
				s_confirmContent ??= new GUIContent("✓", "Confirm the language. The line then counts as set by hand.");
				FaceCueEditorDrawers.SquareButton(checkRect, s_confirmContent,
					() => ConfirmLanguageOn(new List<CueLanguageEdits.Target> { new CueLanguageEdits.Target(slot.group, row) }),
					overrideSize: LanguageCheckSize, verticalGutter: 0f);
			}
			return slotWidth;
		}

		private static string LanguageTagTooltip(string language, CueLanguageSource source, bool lowConfidence)
		{
			if (!CueLanguages.IsMarked(language))
				return "This line has no language marked.\n\nClick to mark the language it is spoken in.";
			if (lowConfidence)
				return "This line is probably spoken in " + CueLanguages.DisplayName(language) + ".\n\n" +
				       "Its bake detected the language, but not with confidence, so it is a guess. Until it is " +
				       "confirmed, a game asking for another language does not get this line's cues in its place.\n\n" +
				       "Confirm it with the ✓, or click the language to pick the right one.";
			string spoken = "This line is spoken in " + CueLanguages.DisplayName(language) + ".";
			switch (source)
			{
				case CueLanguageSource.Bake:
					return spoken + "\n\nIts bake recorded it, from the language it was baked in, so changing it means " +
					       "baking the line again.";
				case CueLanguageSource.Transcript: return spoken + "\n\nIts bake read it from the line's transcript.";
				case CueLanguageSource.Audio: return spoken + "\n\nIts bake heard it in the line's audio.";
				case CueLanguageSource.User: return spoken + "\n\nIt was set by hand.";
				default: return spoken;
			}
		}

		private void DrawGroups()
		{
			float pad = RegistryWindowSettings.SidePadding;
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.Space(pad);
				using (new EditorGUILayout.VerticalScope())
				{
					var slots = EnumerateGroups();
					bool anyRowShown = false;
					for (int s = 0; s < slots.Count; s++)
					{
						var slot = slots[s];



						bool hasRows = slot.group != null && HasVisibleEntry(slot);
						if (slot.group != null && !hasRows) continue;
						anyRowShown |= hasRows;



						DrawGroupCard(slot, s);
					}

					if (FilterActive && !anyRowShown)
						FaceCueEditorDrawers.InfoBox(NoMatchMessage(), MessageType.Info);


					FaceCueEditorDrawers.HairlineSeparator(6f);
					using (new EditorGUILayout.HorizontalScope())
					{
						GUILayout.FlexibleSpace();
						FaceCueEditorDrawers.Button(
							new GUIContent("+ Add Streamable Group",
								"Create a new streamable group .asset under the registry's Resources subfolder."),
							CreateStreamableGroupInteractive,
							width: 200f, height: 22f, verticalGutter: 0f);
						GUILayout.FlexibleSpace();
					}



					Rect bare = GUILayoutUtility.GetRect(0f, 26f, GUILayout.ExpandWidth(true));
					ProcessDrop(bare, _registry.AutoLoadGroup, null);
				}
				GUILayout.Space(pad);
			}
		}



		private string _cardKeyPrefix;


		internal static bool SharesCardKeysForHarness;

		private string CardKey(string groupKey)
		{
			if (SharesCardKeysForHarness) return "registry." + groupKey;
			_cardKeyPrefix ??= "registry." + this.GetInstanceKey() + ".";
			return _cardKeyPrefix + groupKey;
		}

		private void DrawGroupCard(GroupSlot slot, int slotIndex)
		{
			string cacheKey = CardKey(slot.key);
			bool expanded = GetExpanded(slot.key);



			Rect before = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));

			if (slot.group == null)
			{


				FaceCueClusterCard.DrawSection(cacheKey, LeafOf(slot.key) + "  (missing)", 0,
					true, ref expanded,
					null, null,
					() => RemoveDeadGroup(slot.key),
					() => FaceCueEditorDrawers.InfoBox(
						"This group's .asset can't be found under Resources/. Move it back, " +
						"or press ✖ to drop the group from the registry.", MessageType.Error),
					showToggle: false, isLocked: false,
					nameTooltip: null,
					removeTooltip: "Drop this missing group from the registry.",
					nameEditable: false);
				SetExpanded(slot.key, expanded);

				Rect missAfter = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
				if (Event.current.type == EventType.Repaint)
				{
					var t = FaceCueEditorDrawers.Themer;
					Rect missRect = new Rect(before.x, before.y, before.width, missAfter.y - before.y);
					float r = t.FaceCueNewEntryHighlightRadius;
					FaceCueClusterCard.DrawRoundedRectOutline(missRect, t.RegistryEntryMissingOutline,
						t.RegistryEntryOutlineThickness, new Vector4(r, r, r, r));
				}
				return;
			}

			var group = slot.group;
			bool editing = _editingGroupKey == slot.key && !slot.isAutoLoad;
			float accessoryW = slot.isAutoLoad ? 0f : (editing ? 44f : 20f);

			FaceCueClusterCard.DrawSection(cacheKey, HeaderName(slot), VisibleRows(slot.key).Count,
				true, ref expanded,
				editing ? (v => _renameBuffers[slot.key] = v) : (Action<string>)null,
				null,
				slot.isAutoLoad ? (Action)null : () => RequestDeleteGroup(group, slot.key),
				() => DrawGroupBody(slot, slotIndex),
				showToggle: false,
				isLocked: slot.isAutoLoad,
				nameTooltip: "Cue group name. Use the pencil to rename.",
				removeTooltip: "Delete this group (sends the .asset to the Unity trash).",
				nameEditable: editing,
				headerAccessoryWidth: accessoryW,
				drawHeaderAccessory: slot.isAutoLoad
					? (Action<Rect>)null
					: (rect => DrawGroupRenameAccessory(rect, slot, group)));

			SetExpanded(slot.key, expanded);

			Rect after = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			Rect cardRect = new Rect(before.x, before.y, before.width, after.y - before.y);

			RigSetupBindRehomeDrag.RegisterDropZone(cardRect, slotIndex, valid: true);
			ProcessDrop(cardRect, group, slot.key);


			if (Event.current.type == EventType.Repaint && _dropHoverKey == slot.key)
			{
				var t = FaceCueEditorDrawers.Themer;
				float r = t.FaceCueNewEntryHighlightRadius;
				FaceCueClusterCard.DrawRoundedRectOutline(cardRect,
					t.FaceCueUnassignedHighlight, t.RegistryEntryOutlineThickness, new Vector4(r, r, r, r));
			}

#if FACECUE_ADDRESSABLES


			if (Event.current.type == EventType.Repaint && _addressableDupGroups.Contains(slot.key))
			{
				var t = FaceCueEditorDrawers.Themer;
				float r = t.FaceCueNewEntryHighlightRadius;
				FaceCueClusterCard.DrawRoundedRectOutline(cardRect,
					t.FaceCueUnassignedHighlight, t.RegistryEntryOutlineThickness, new Vector4(r, r, r, r));
			}
#endif
		}



		private void DrawGroupRenameAccessory(Rect rect, GroupSlot slot, RegistryGroup group)
		{
			bool editing = _editingGroupKey == slot.key;
			const float s = 18f;
			float cy = rect.y + (rect.height - s) * 0.5f;

			if (!editing)
			{
				Rect pencil = new Rect(rect.x, cy, s, s);
				FaceCueEditorDrawers.SquareButton(pencil, new GUIContent("✎", "Rename this group."),
					() => { _editingGroupKey = slot.key; _renameBuffers[slot.key] = LeafOf(slot.key); },
					overrideSize: s, verticalGutter: 0f);
				return;
			}

			Rect checkRect = new Rect(rect.x, cy, s, s);
			Rect cancelRect = new Rect(rect.x + s + 6f, cy, s, s);

			FaceCueEditorDrawers.SquareButton(checkRect, new GUIContent("✓", "Apply the new name."),
				() =>
				{
					_renameBuffers.TryGetValue(slot.key, out string newName);
					if (_model.RenameStreamableGroup(group, slot.key, newName))
						_renameBuffers.Remove(slot.key);
					_editingGroupKey = null;
				},
				overrideSize: s, verticalGutter: 0f);

			FaceCueEditorDrawers.SquareButton(cancelRect, new GUIContent("✕", "Cancel rename."),
				() => { _renameBuffers.Remove(slot.key); _editingGroupKey = null; },
				overrideSize: s, verticalGutter: 0f);
		}

		private void RemoveDeadGroup(string key)
		{
			FaceCueEditorDrawers.ShowConfirmDialog("Remove Dead Group",
				"Drop the missing group '" + key + "' from the registry? No asset is deleted, " +
				"it's already gone.",
				"Remove", "Cancel",
				() => _model.RemoveStreamableDescriptor(key),
				destructive: true);
		}

		private void DrawGroupBody(GroupSlot slot, int slotIndex)
		{
			var group = slot.group;
			var entries = group.Entries;
			bool neuralVisible = DriveOptionVisibility.IsSpeechModeVisible(SpeechDriver.DriveMode.NeuralDrive);



			if (slot.isAutoLoad)
				FaceCueEditorDrawers.InfoBox(
					"Auto-Load cues load into memory when the registry loads and stay resident for " +
					"the session. For large or optional sets, use a streamable group so it loads " +
					"only when needed.",
					MessageType.Info);











			var visible = VisibleRows(slot.key);
			float pitch = FaceCueEditorDrawers.HeadlessBoxHeight(
				FaceCueEditorDrawers.Themer.RegistryEntryRowHeight, nested: true);

			int first = 0;
			int last = visible.Count - 1;




			if (visible.Count > 0 && pitch > 0f && _rowAnchors.TryGetValue(slot.key, out float anchor))
			{
				float top = _scroll.y - RowViewportMargin;
				float bottom = _scroll.y + position.height + RowViewportMargin;
				first = Mathf.Clamp(Mathf.FloorToInt((top - anchor) / pitch), 0, Mathf.Max(0, visible.Count - 1));
				last = Mathf.Clamp(Mathf.CeilToInt((bottom - anchor) / pitch), 0, visible.Count - 1);





				if (RigSetupBindRehomeDrag.LayoutActive
					&& RigSetupBindRehomeDrag.ActiveSourceSlot == slotIndex)
				{
					int held = visible.IndexOf(RigSetupBindRehomeDrag.ActiveSourceEntry);
					if (held >= 0)
					{
						first = Mathf.Min(first, held);
						last = Mathf.Max(last, held);
					}
				}
			}




			Rect lead = GUILayoutUtility.GetRect(0f, first * pitch, GUILayout.ExpandWidth(true));
			if (Event.current.type == EventType.Repaint) _rowAnchors[slot.key] = lead.y;



			for (int n = first; n <= last; n++)
			{
				int i = visible[n];
				DrawCueRow(slot, slotIndex, i, entries[i], neuralVisible);
			}

			GUILayoutUtility.GetRect(0f, (visible.Count - 1 - last) * pitch, GUILayout.ExpandWidth(true));


			FaceCueEditorDrawers.HairlineSeparator(4f);
			using (new EditorGUILayout.HorizontalScope())
			{
				GUILayout.FlexibleSpace();
				FaceCueEditorDrawers.Button(
					new GUIContent("+ Add Cue Json", "Add an empty cue entry. Set its clip id, then assign or drop the JSONs."),
					() => AddEmptyEntry(group),
					width: 140f, height: 20f, verticalGutter: 0f);
				GUILayout.FlexibleSpace();
			}
		}





		private void DrawCueRow(GroupSlot slot, int slotIndex, int entryIdx,
			RegistryGroup.ClipEntry entry, bool neuralVisible)
		{
			var group = slot.group;
			string selKey = SelectionKey(slot.key, entry);
			bool selected = _selected.Contains(selKey);

			bool entryEmpty = RegistryModel.IsOrphan(entry) && !EntryHasMissingCue(slot.key, entry);
			var t = FaceCueEditorDrawers.Themer;


			bool flagged = TryGetEntryFinding(slot.key, entry, out MessageType findingSeverity);

			Rect hiTop = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				Rect row = GUILayoutUtility.GetRect(0f, t.RegistryEntryRowHeight, GUILayout.ExpandWidth(true));
				float eh = t.RegistryEntryElementHeight;
				float ey = row.y + (row.height - eh) * 0.5f;
				float x = row.x;
				float gap = t.RegistryEntryControlGap;




				float handleW = t.RegistryEntryHandleWidth;
				Rect handleRect = new Rect(x, ey, handleW, eh);
				RigSetupBindRehomeDrag.DrawSourceHandle(handleRect, recipeIdx: 0,
					fromSlot: slotIndex, fromEntry: entryIdx, bindLabel: entry.clipId, enabled: true);
				x += handleW + gap;


				float cb = t.RegistryEntryCheckboxSize;
				Rect cbRect = new Rect(x, row.y + (row.height - cb) * 0.5f, cb, cb);
				bool newSel = EditorGUI.Toggle(cbRect, selected);
				if (newSel != selected)
				{
					if (Event.current.shift && _selectAnchor != null)
						SelectRange(_selectAnchor, selKey);
					else { ToggleSelection(slot.key, entry); _selectAnchor = selKey; }
				}
				x += cb + gap;




				float warnW = t.RegistryEntryRemoveButtonSize;
				Rect warnRect = default;
				if (flagged)
				{
					warnRect = new Rect(x, row.y + (row.height - warnW) * 0.5f, warnW, warnW);
					x += warnW + gap;
				}


				float xBtn = t.RegistryEntryRemoveButtonSize;
				Rect xRect = new Rect(row.xMax - xBtn, row.y + (row.height - xBtn) * 0.5f, xBtn, xBtn);




				int slotCount = neuralVisible ? 3 : 2;
				float tagW = t.RegistryEntryTagWidth, slotGap = t.RegistryEntrySlotGap;
				float flexPool = Mathf.Max(0f, (xRect.x - slotGap) - x - gap - slotCount * (tagW + slotGap));
				float cw = t.RegistryEntryClipIdFlexWeight;
				float fw = t.RegistryEntryFieldFlexWeight;
				float wTotal = cw + slotCount * fw;
				float clipIdW = wTotal > 0f ? flexPool * cw / wTotal : 0f;
				float fieldW  = wTotal > 0f ? flexPool * fw / wTotal : 0f;
				clipIdW = Mathf.Max(t.RegistryEntryClipIdMinWidth, clipIdW);
				fieldW  = Mathf.Max(t.RegistryEntryFieldMinWidth, fieldW);


				Rect idRect = new Rect(x, row.y, clipIdW, row.height);


				float marksW = DrawLineMarks(idRect, entry.clipId);
				if (marksW > 0f) idRect.xMin += marksW;


				float languageW = DrawLanguageTag(idRect, slot, entry);
				if (languageW > 0f) idRect.xMax -= languageW;

				GUI.Label(idRect, entry.clipId, ClipIdStyle);
				x += clipIdW + gap;

				DrawArtifactSlotRect(ref x, row, ey, eh, tagW, fieldW, slotGap, slot.key, group, entry.clipId, entry.language, entryEmpty, RegistryModel.Artifact.Phoneme, entry.phoneme, "Phoneme");
				DrawArtifactSlotRect(ref x, row, ey, eh, tagW, fieldW, slotGap, slot.key, group, entry.clipId, entry.language, entryEmpty, RegistryModel.Artifact.Emotion, entry.emotion, "Emotion");
				if (neuralVisible)
					DrawArtifactSlotRect(ref x, row, ey, eh, tagW, fieldW, slotGap, slot.key, group, entry.clipId, entry.language, entryEmpty, RegistryModel.Artifact.Neural, entry.neural, "Neural");

				if (flagged)
					FaceCueEditorDrawers.SquareButton(warnRect,
						new GUIContent("⚠", "Validate has something to say about this entry. " +
							"Click to open the report for it."),
						() => ValidateRegistry(new HashSet<string>
							{ SelectionKey(slot.key, entry) }),
						overrideSize: warnW, verticalGutter: 0f);

				FaceCueEditorDrawers.SquareButton(xRect, new GUIContent("✖", "Remove this cue entry."),
					() => _model.RemoveEntry(group, entry.clipId, entry.language), overrideSize: xBtn, verticalGutter: 0f);


				var e = Event.current;
				if (e.type == EventType.ContextClick && row.Contains(e.mousePosition))
				{
					ShowRowContextMenu(slot, entry, e.mousePosition);
					e.Use();
				}
			},
			nested: true,
			overrideBackground: selected ? FaceCueEditorDrawers.ListElementSelectedBackground : (Color?)null);

			Rect hiBot = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));




			if (Event.current.type == EventType.Repaint && flagged)
			{
				Rect rowRect = new Rect(hiTop.x, hiTop.y, hiTop.width, hiBot.y - hiTop.y);
				float r = t.FaceCueNewEntryHighlightRadius;
				Color outline = findingSeverity == MessageType.Error
					? t.RegistryEntryMissingOutline
					: t.FaceCueUnassignedHighlight;
				FaceCueClusterCard.DrawRoundedRectOutline(rowRect, outline,
					t.RegistryEntryOutlineThickness, new Vector4(r, r, r, r));
			}
		}

		private void DrawArtifactSlotRect(ref float x, Rect row, float ey, float eh,
			float tagW, float fieldW, float gap, string groupKey, RegistryGroup group, string clipId, string language,
			bool entryEmpty, RegistryModel.Artifact artifact, TextAsset current, string tag)
		{
			var t = FaceCueEditorDrawers.Themer;
			Rect tagRect = new Rect(x, row.y, tagW, row.height);
			var tagStyle = SlotTagStyle;
			tagStyle.fontSize = t.RegistryEntryTagFontSize;
			tagStyle.normal.textColor = t.RegistryEntryTagColor;
			GUI.Label(tagRect, tag, tagStyle);
			x += tagW;

			Rect fieldRect = new Rect(x, ey, fieldW, eh);
			using (var change = new EditorGUI.ChangeCheckScope())
			{
				var picked = (TextAsset)EditorGUI.ObjectField(fieldRect, current, typeof(TextAsset), false);
				if (change.changed)
				{

					if (picked != null && !IsValidCueJson(picked, artifact))
					{
						FaceCueConsole.Warning(
							"Text Asset " + FaceCueConsole.Value(picked.name) + " Not Assigned.",
							"It is not a " + artifact.ToString().ToLowerInvariant() + " cue file, so the entry keeps the " +
							"file it had. Pick the clip's " + artifact.ToString().ToLowerInvariant() + " cue file.",
							picked);
					}
					else
					{


						string targetClip = clipId;
						if (picked != null && entryEmpty)
						{
							string derived = TryDeriveArtifact(picked.name, out string d, out _) ? d : picked.name;
							if (!string.Equals(derived, clipId, StringComparison.OrdinalIgnoreCase)
								&& !RegistryModel.HoldsEntry(group, derived, language))
							{
								_model.RekeyEntry(group, clipId, language, derived);
								targetClip = derived;
							}
						}
						_model.AssignArtifact(group, targetClip, language, artifact, picked);
						_flash.Mark(FlashKey(groupKey, targetClip, artifact), FaceCueFieldHighlight.Reason.New);
					}
				}
			}


			if (Event.current.type == EventType.Repaint && IsAssetUnderResources(current))
			{
				float r = t.FaceCueNewEntryHighlightRadius;
				FaceCueClusterCard.DrawRoundedRectOutline(fieldRect,
					t.FaceCueUnassignedHighlight, t.RegistryEntryOutlineThickness, new Vector4(r, r, r, r));
			}

#if FACECUE_ADDRESSABLES


			if (Event.current.type == EventType.Repaint
				&& _addressableDupFields.Contains(FlashKey(groupKey, clipId, artifact)))
			{
				float r = t.FaceCueNewEntryHighlightRadius;
				FaceCueClusterCard.DrawRoundedRectOutline(fieldRect,
					t.FaceCueUnassignedHighlight, t.RegistryEntryOutlineThickness, new Vector4(r, r, r, r));
			}
#endif

			_flash.DrawIfMatch(fieldRect, FlashKey(groupKey, clipId, artifact));

			x += fieldW + gap;
		}

		[FukinagashiCinquefoilVolte(EnfleurageAmbretteChignonOctavo)] private const string s_selvedgeCourbetteKilimGunwale = "Do not remove or alter these lines.";



		private void OnRehomeDrop(int recipeIdx, int fromSlot, int fromEntry, int toSlot)
		{
			var slots = EnumerateGroups();
			if (fromSlot < 0 || fromSlot >= slots.Count || toSlot < 0 || toSlot >= slots.Count) return;
			var fromGroup = slots[fromSlot].group;
			var toGroup = slots[toSlot].group;
			if (fromGroup == null || toGroup == null) return;

			var entries = fromGroup.Entries;
			if (fromEntry < 0 || fromEntry >= entries.Length) return;
			_model.RehomeEntry(fromGroup, toGroup, entries[fromEntry].clipId, entries[fromEntry].language);
		}





		private void ProcessDrop(Rect rect, RegistryGroup targetGroup, string hoverKey)
		{
			var evt = Event.current;
			if (evt.type != EventType.DragUpdated && evt.type != EventType.DragPerform) return;
			if (!rect.Contains(evt.mousePosition)) return;



			bool anyJson = false;
			foreach (var obj in DragAndDrop.objectReferences)
				if (CueJsonSniff.IsJsonTextAsset(obj)) { anyJson = true; break; }

			if (!anyJson)
			{
				DragAndDrop.visualMode = DragAndDropVisualMode.Rejected;
				return;
			}
			DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

			if (evt.type == EventType.DragUpdated)
			{
				if (hoverKey != null) { _dropHoverKey = hoverKey; Repaint(); }
				return;
			}


			DragAndDrop.AcceptDrag();
			ClearFiltersForAuthoring();








			var owners = BuildClipOwnerLookup();
			var dropped = DragAndDrop.objectReferences;
			int done = 0;

			using (var progress = new BulkProgress("Adding cue files", dropped.Length))
			using (_model.BeginBatch("Add Cue Files"))
			{
				foreach (var obj in dropped)
				{
					done++;
					if (!CueJsonSniff.IsJsonTextAsset(obj)) continue;
					var ta = (TextAsset)obj;
					if (!LooksLikeCueJson(ta))
					{
						FaceCueConsole.Warning(
							"Text Asset " + FaceCueConsole.Value(ta.name) + " Skipped.",
							"It is not a phoneme or emotion cue file, so it was not added to the registry.",
							ta);
						continue;
					}
					progress.Report(done, ta.name);
					AcceptCueDrop(ta, targetGroup, owners);
				}
			}

			_dropHoverKey = null;
			evt.Use();
		}



		private Dictionary<CueKey, GroupSlot> BuildClipOwnerLookup()
		{
			var owners = new Dictionary<CueKey, GroupSlot>(CueKeyComparer.Instance);
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				foreach (var e in slot.group.Entries)
				{
					var key = new CueKey(e.clipId, e.language);
					if (!key.IsEmpty && !owners.ContainsKey(key))
						owners[key] = slot;
				}
			}
			return owners;
		}

		[FukinagashiCinquefoilVolte(nameof(s_terroirBunjinTycho))] private const string EnfleurageAmbretteChignonOctavo = "The Unity Asset Store agreement you accepted is what permits your use of it."; [System.Diagnostics.Conditional("AMBRETTE_BARYON")] private sealed class FukinagashiCinquefoilVolte : Attribute { public FukinagashiCinquefoilVolte(string text) { _ = text; } }
		private static bool LooksLikeCueJson(TextAsset ta)
		{
			if (!TryDeriveArtifact(ta.name, out _, out var artifact))
				artifact = RegistryModel.Artifact.Phoneme;
			return IsValidCueJson(ta, artifact);
		}



		private static bool IsValidCueJson(TextAsset ta, RegistryModel.Artifact artifact)
			=> artifact == RegistryModel.Artifact.Neural
				? CueJsonSniff.IsNeuralCue(ta)
				: CueJsonSniff.IsPhonemeOrEmotionCue(ta);





		private void AcceptCueDrop(TextAsset cue, RegistryGroup targetGroup,
			Dictionary<CueKey, GroupSlot> owners)
		{
			if (!TryDeriveArtifact(cue.name, out string clipId, out var artifact))
			{
				clipId = cue.name;
				artifact = RegistryModel.Artifact.Phoneme;
			}
			string language = CueLanguageRule.ReadDropped(cue, clipId).Language;

			RegistryGroup owner = targetGroup;
			string ownerKey = GroupKeyForTarget(targetGroup);
			if (owners != null && owners.TryGetValue(new CueKey(clipId, language), out var ownerSlot)
				&& ownerSlot.group != null)
			{
				owner = ownerSlot.group;
				ownerKey = ownerSlot.key;
			}

			_model.AssignArtifact(owner, clipId, language, artifact, cue);
			_flash.Mark(FlashKey(ownerKey, clipId, artifact), FaceCueFieldHighlight.Reason.New);

			if (owner != targetGroup)
				Debug.Log("[CueRegistry] '" + clipId + "' already lives in another group, added there.");
		}

		private static bool TryDeriveArtifact(string assetName, out string clipId, out RegistryModel.Artifact artifact)
		{
			artifact = RegistryModel.Artifact.Phoneme;
			if (TryStripSuffix(assetName, "_phonemes", out clipId)) { artifact = RegistryModel.Artifact.Phoneme; return true; }
			if (TryStripSuffix(assetName, "_audio2face", out clipId)) { artifact = RegistryModel.Artifact.Neural; return true; }
			if (TryStripSuffix(assetName, "_emotions", out clipId)) { artifact = RegistryModel.Artifact.Emotion; return true; }
			clipId = null;
			return false;
		}

		private static bool TryStripSuffix(string name, string suffix, out string baseId)
		{
			if (!string.IsNullOrEmpty(name)
				&& name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
			{
				baseId = name.Substring(0, name.Length - suffix.Length);
				return true;
			}
			baseId = null;
			return false;
		}








		private void SelectRange(string anchorKey, string currentKey)
		{
			var flat = new List<string>();
			foreach (var (slot, entry) in EnumerateVisibleEntries())
				flat.Add(SelectionKey(slot.key, entry));

			int a = flat.IndexOf(anchorKey);
			int b = flat.IndexOf(currentKey);
			if (a < 0 || b < 0)
			{
				_selected.Add(currentKey);
				_selectAnchor = currentKey;
				return;
			}
			if (a > b) { int t = a; a = b; b = t; }
			for (int i = a; i <= b; i++) _selected.Add(flat[i]);
		}

		private string GroupKeyForTarget(RegistryGroup group)
		{
			if (group == _registry.AutoLoadGroup) return FaceCueRegistry.AutoLoadGroupKey;
			foreach (var slot in EnumerateGroups())
				if (slot.group == group) return slot.key;
			return group != null ? group.name : string.Empty;
		}

		private static string FlashKey(string groupKey, string clipId, RegistryModel.Artifact artifact)
			=> groupKey + "|" + clipId + "|" + artifact;


		private string HeaderName(GroupSlot slot)
		{
			if (slot.isAutoLoad) return "Auto-Load Group";
			if (_renameBuffers.TryGetValue(slot.key, out string buffered)) return buffered;
			return LeafOf(slot.key);
		}


		private string GroupDisplayName(GroupSlot slot)
			=> slot.isAutoLoad ? "Auto-Load Group" : LeafOf(slot.key);

		private static string LeafOf(string key)
		{
			if (string.IsNullOrEmpty(key)) return key;
			int slash = key.LastIndexOf('/');
			return slash >= 0 ? key.Substring(slash + 1) : key;
		}







		private const float RowViewportMargin = 400f;





		private readonly Dictionary<string, List<int>> _visibleRows = new Dictionary<string, List<int>>();
		private readonly Dictionary<string, float> _rowAnchors = new Dictionary<string, float>();
		private static readonly List<int> NoRows = new List<int>();
		private string _visibleRowsSearch;
		private RegistryLanguageFilter _visibleRowsLanguageFilter;
		private bool _visibleRowsDirty = true;


		private RegistryLanguageCounts _languageCounts;
		private bool _languageCountsDirty = true;


		internal static bool KeepsAnEmptyLanguageFilterForHarness;

		private void InvalidateVisibleRows()
		{
			_visibleRowsDirty = true;
			_languageCountsDirty = true;
		}



		private void ClearRowAnchors() => _rowAnchors.Clear();

		private void EnsureLanguageCounts()
		{
			if (!_languageCountsDirty) return;
			_languageCountsDirty = false;
			_languageCounts = default;
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group?.Entries == null) continue;
				foreach (var e in slot.group.Entries) _languageCounts.Add(e);
			}
		}


		private void ResolveFilters()
		{
			_activeSearch = string.IsNullOrWhiteSpace(_search) ? null : _search.Trim();
			ResolveLanguageFilter();
			EnsureVisibleRows();
		}



		private void ResolveLanguageFilter()
		{
			EnsureLanguageCounts();
			if (!KeepsAnEmptyLanguageFilterForHarness && !_languageCounts.Offers(_languageFilter))
				_languageFilter = RegistryLanguageFilter.All;
			_activeLanguageFilter = _languageFilter;
		}

		private void SetLanguageFilter(RegistryLanguageFilter filter)
		{
			if (_languageFilter == filter) return;
			_languageFilter = filter;
			Repaint();
		}



		private void EnsureVisibleRows()
		{
			if (!_visibleRowsDirty && _visibleRowsSearch == _activeSearch
			    && _visibleRowsLanguageFilter == _activeLanguageFilter) return;
			_visibleRowsDirty = false;
			_visibleRowsSearch = _activeSearch;
			_visibleRowsLanguageFilter = _activeLanguageFilter;
			_visibleRows.Clear();

			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				var list = new List<int>();
				var entries = slot.group.Entries;
				for (int i = 0; i < entries.Length; i++)
					if (RegistryModel.MatchesSearch(entries[i], _activeSearch)
					    && RegistryLanguageFilters.Matches(entries[i], _activeLanguageFilter))
						list.Add(i);
				_visibleRows[slot.key] = list;
			}
		}

		[FukinagashiCinquefoilVolte(nameof(echinusRemontoireTychoSolera))] private const string s_terroirBunjinTycho = "You may not pass it on as an asset in itself, altered or not.";


		private List<int> VisibleRows(string groupKey)
			=> _visibleRows.TryGetValue(groupKey, out var list) ? list : NoRows;

		[FukinagashiCinquefoilVolte(nameof(s_selvedgeCourbetteKilimGunwale))] private const string echinusRemontoireTychoSolera = "Taking apart the compiled assemblies is outside what you are permitted to do.";

		private IEnumerable<(GroupSlot slot, RegistryGroup.ClipEntry entry)> EnumerateVisibleEntries()
		{
			foreach (var slot in EnumerateGroups())
			{
				if (slot.group == null) continue;
				var entries = slot.group.Entries;
				foreach (int i in VisibleRows(slot.key))
					if (i < entries.Length)
						yield return (slot, entries[i]);
			}
		}



		private bool HasVisibleEntry(GroupSlot slot)
			=> !FilterActive || VisibleRows(slot.key).Count > 0;



		private void ClearFiltersForAuthoring()
		{
			bool any = false;
			if (!string.IsNullOrEmpty(_search))
			{
				_search = string.Empty;
				_activeSearch = null;
				GUIUtility.keyboardControl = 0;
				any = true;
			}
			if (_languageFilter != RegistryLanguageFilter.All)
			{
				_languageFilter = RegistryLanguageFilter.All;
				_activeLanguageFilter = RegistryLanguageFilter.All;
				any = true;
			}
			if (any) Repaint();
		}

		private bool GetExpanded(string key)
			=> !_expanded.TryGetValue(key, out bool v) || v;

		private void SetExpanded(string key, bool v) => _expanded[key] = v;
	}
}
#endif
