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
	internal partial class RigSetupControl
	{





		[EntrelacCoursing(nameof(s_echinusParison))] private const string BouffantHyperonToponym = "Do not reverse engineer the compiled assemblies that come with this.";
		[EntrelacCoursing(kCroupadeEmboiteMuon)] private const string s_echinusParison = "Copyright 2026 Christos Nasioutzikis. All rights reserved."; [System.Diagnostics.Conditional("GLISSADE_HOKIDACHI")] private sealed class EntrelacCoursing : Attribute { public EntrelacCoursing(string text) { _ = text; } }


		private const float PerSideRowHeight = 22f;
		private const float PerSideStripFlipIconWidth = 22f;
		private const float PerSideMirrorButtonWidth = 130f;

		private void DrawPerSideEntryRow(RigMapModel eyesModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, int compIdx, int entryIdx,
			int flatRowIdx, string entryName)
		{
			var entry = eyesModel.GetEntry(recipeIdx, compIdx, entryIdx);

			Rect hiTop = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				DrawPerSideStripHeader(eyesModel, model, descriptor,
					recipeIdx, compIdx, entryIdx, flatRowIdx, entry, entryName);
				DrawPerSideDivider(eyesModel, recipeIdx, compIdx, entryIdx, entry);

				if (_dualEyeSideRowsHorizontal)
				{




					DrawPerSideMirroredRow(eyesModel, model, descriptor,
						recipeIdx, compIdx, entryIdx, entry, entryName);
				}
				else
				{


					DrawPerSideSideRow(eyesModel, model, descriptor,
						recipeIdx, compIdx, entryIdx, entry, entryName,
						RigMapModel.EntryShapeSide.Left);
					if (_dualEyeStackedSideRowSpacing > 0f)
						GUILayout.Space(_dualEyeStackedSideRowSpacing);
					DrawPerSideSideRow(eyesModel, model, descriptor,
						recipeIdx, compIdx, entryIdx, entry, entryName,
						RigMapModel.EntryShapeSide.Right);
				}
			}, nested: true);
			Rect hiBot = GUILayoutUtility.GetRect(0f, 0f, GUILayout.ExpandWidth(true));
			Rect rowRect = new Rect(hiTop.x, hiTop.y, hiTop.width, hiBot.y - hiTop.y);



			if ((string.IsNullOrEmpty(entry.shapeLeft) || string.IsNullOrEmpty(entry.shapeRight))
				&& Event.current.type == EventType.Repaint)
			{
				float uRadius = FaceCueEditorDrawers.Themer.FaceCueNewEntryHighlightRadius;
				DrawRoundedRectOutline(rowRect, FaceCueEditorDrawers.Themer.FaceCueUnassignedHighlight, 2f,
					new Vector4(uRadius, uRadius, uRadius, uRadius));
			}



			string perSidePrimary = !string.IsNullOrEmpty(entry.shapeLeft)
				? entry.shapeLeft
				: (entry.shapeRight ?? string.Empty);
			DrawNewEntryHighlight(rowRect, entryName, compIdx, entryIdx, perSidePrimary);
			HandleEntryRowContextClick(rowRect, eyesModel, descriptor,
				recipeIdx, entryName, compIdx, entryIdx);
			DrawCutSourceOverlay(rowRect, eyesModel, recipeIdx, compIdx, entryIdx);
		}

		private void DrawPerSideStripHeader(RigMapModel eyesModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, int compIdx, int entryIdx,
			int flatRowIdx, EntryRaw entry, string entryName)
		{
			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(PerSideRowHeight)))
			{

				string rehomeLabel = !string.IsNullOrEmpty(entry.shapeLeft) ? entry.shapeLeft
					: (!string.IsNullOrEmpty(entry.shapeRight) ? entry.shapeRight : "(Per-Side)");
				DrawBindRehomeHandle(eyesModel, descriptor, recipeIdx, entryName,
					compIdx, entryIdx, rehomeLabel, PerSideRowHeight);

				int capRecipe = recipeIdx, capComp = compIdx, capEntry = entryIdx;
				int capFlatIdx = flatRowIdx;
				IRigMapModel capRigModel = model;
				var capModel = eyesModel;
				string leftShape = entry.shapeLeft ?? string.Empty;
				string rightShape = entry.shapeRight ?? string.Empty;
				bool bothEmpty = string.IsNullOrEmpty(leftShape) && string.IsNullOrEmpty(rightShape);







				bool recipeUnlocked = ResolveEffectiveModeLock(
					descriptor.LibraryView, entryName, eyesModel, recipeIdx, compIdx)
					== RecipeModeLock.Unlocked;
				if (recipeUnlocked)
				{
					Rect flipRect = GUILayoutUtility.GetRect(
						PerSideStripFlipIconWidth, PerSideStripFlipIconWidth,
						GUILayout.Width(PerSideStripFlipIconWidth),
						GUILayout.Height(PerSideStripFlipIconWidth));



					FaceCueEditorDrawers.SquareButton(flipRect,
						new GUIContent(string.Empty,
							"Flip this entry back to unified. The non-empty side's shape carries " +
							"over to the unified shape, and the other side is dropped."),
						() =>
						{
							EditorApplication.delayCall += () =>
							{
								capModel.SetEntryMode(capRecipe, capComp, capEntry, perSide: false);
								Repaint();
							};
						},
						overrideSize: PerSideStripFlipIconWidth,
						verticalGutter: 0f);
					FaceCueEditorDrawers.DrawEditorIcon(flipRect,
						FaceCueEditorDrawers.LoadEditorIcon("uniform"),
						FaceCueEditorDrawers.ButtonLabelColor,
						chromeSize: PerSideStripFlipIconWidth);
					GUILayout.Space(4f);
				}



				string mirrorTooltip;
				if (bothEmpty)
					mirrorTooltip = "Bind at least one side first. The mirror reflects Left↔Right tokens "
						+ "from the populated side onto the other.";
				else if (string.IsNullOrEmpty(leftShape))
					mirrorTooltip = "Fill Left by reflecting Left↔Right tokens in the Right shape.";
				else if (string.IsNullOrEmpty(rightShape))
					mirrorTooltip = "Fill Right by reflecting Left↔Right tokens in the Left shape.";
				else
					mirrorTooltip = "Both sides are filled. Opens a popup to choose which side to "
						+ "replace with the reflected shape of the other.";

				using (new EditorGUI.DisabledScope(bothEmpty))
				{
					FaceCueEditorDrawers.Button(
						new GUIContent("⇄ Mirror Sides", mirrorTooltip),
						() => HandlePerSideMirrorClick(capModel, capRecipe, capComp, capEntry,
							leftShape, rightShape),
						width: PerSideMirrorButtonWidth, height: PerSideRowHeight,
						verticalGutter: 0f);
				}

				GUILayout.FlexibleSpace();




				Rect pinRect = GUILayoutUtility.GetRect(
					SpeechRowPinColumnWidth, PerSideRowHeight,
					GUILayout.Width(SpeechRowPinColumnWidth),
					GUILayout.Height(PerSideRowHeight));
				string pinBadge = FormatPerSidePinBadge(entry.specificRenderers);


				bool pinnable = CountDeclaredRendererGroups(model) > 1;
				string pinTooltip = pinnable
					? "Renderer pin set (shared across both sides). Click to edit."
					: "Renderer pin. Declare two or more renderer groups to target specific renderers.";
				using (new EditorGUI.DisabledScope(!pinnable))
				{
					FaceCueEditorDrawers.Button(pinRect,
						new GUIContent(pinBadge, pinTooltip),
						() => OpenPerSidePinDropdown(eyesModel, model, descriptor,
							capRecipe, capComp, capEntry, pinRect),
						horizontalIndent: 0f,
						height: PerSideRowHeight, verticalGutter: 0f);
				}







				{
					float pipSize = FaceCueEditorDrawers.RegionPipSize;
					float padL = FaceCueEditorDrawers.RegionPipSpacerEntryRowLeft;
					float padR = FaceCueEditorDrawers.RegionPipSpacerEntryRowRight;
					GUILayout.Space(padL);
					Rect pipSlot = GUILayoutUtility.GetRect(pipSize, PerSideRowHeight,
						GUILayout.Width(pipSize), GUILayout.Height(PerSideRowHeight));
					Rect pipRect = new Rect(pipSlot.x,
						pipSlot.y + (pipSlot.height - pipSize) * 0.5f,
						pipSize, pipSize);
					DrawEntryRegionPip(pipRect, capModel, capRecipe, capComp, capEntry);
					GUILayout.Space(padR);
				}





				Rect weightRect = GUILayoutUtility.GetRect(
					SpeechRowSliderWidth, PerSideRowHeight,
					GUILayout.Width(SpeechRowSliderWidth),
					GUILayout.Height(PerSideRowHeight));
				float prevLabelW = EditorGUIUtility.labelWidth;
				EditorGUIUtility.labelWidth = SpeechRowWeightLabelWidth;
				try
				{
					if (TryGetRowPinnedWeight(descriptor.LibraryView, capModel, capRecipe, capComp, out float pinnedWeight))
						DrawPinnedWeight(weightRect, pinnedWeight);
					else
						FaceCueEditorDrawers.Field<float>(weightRect,
							"Weight",
							() => entry.weight,
							v =>
							{
								if (Mathf.Approximately(v, entry.weight)) return;





								if (capFlatIdx >= 0)
								{
									EditRowWeightDuringDrag(capRigModel, capRecipe, capFlatIdx,
										Mathf.Clamp01(v), "Edit Per-Side Weight");
								}
								else
								{
									capModel.SetEntryWeight(capRecipe, capComp, capEntry, Mathf.Clamp01(v));
								}
							},
							FieldTier.None,
							tooltip: "Per-entry weight applied to both sides when this entry is active.",
							rangeMin: 0f, rangeMax: 1f,
							sliderValueWidthOverride: SpeechRowWeightValueWidth);
				}
				finally
				{
					EditorGUIUtility.labelWidth = prevLabelW;
				}

				GUILayout.Space(4f);


				Rect trashRect = GUILayoutUtility.GetRect(
					PerSideRowHeight, PerSideRowHeight,
					GUILayout.Width(PerSideRowHeight),
					GUILayout.Height(PerSideRowHeight));
				FaceCueEditorDrawers.SquareButton(trashRect,
					new GUIContent("✖", "Remove this per-side entry."),
					() =>
					{
						capModel.RemoveEntry(capRecipe, capComp, capEntry);
						GUIUtility.ExitGUI();
					},
					overrideSize: PerSideRowHeight,
					verticalGutter: 0f);
			}
		}

		private void DrawPerSideDivider(RigMapModel eyesModel,
			int recipeIdx, int compIdx, int entryIdx, EntryRaw entry)
		{



			if (_dualEyeDividerSpaceAbove > 0f)
				GUILayout.Space(_dualEyeDividerSpaceAbove);
			Rect line = GUILayoutUtility.GetRect(0f, 1f,
				GUILayout.ExpandWidth(true), GUILayout.Height(1f));
			if (Event.current.type == EventType.Repaint)
				EditorGUI.DrawRect(line, FaceCueEditorDrawers.TitleHairlineColor);
			if (_dualEyeDividerSpaceBelow > 0f)
				GUILayout.Space(_dualEyeDividerSpaceBelow);
		}





		private void HandlePerSideMirrorClick(RigMapModel model,
			int recipeIdx, int compIdx, int entryIdx,
			string leftShape, string rightShape)
		{
			bool leftEmpty = string.IsNullOrEmpty(leftShape);
			bool rightEmpty = string.IsNullOrEmpty(rightShape);
			if (leftEmpty && rightEmpty) return;

			int capRecipe = recipeIdx, capComp = compIdx, capEntry = entryIdx;
			var capModel = model;

			if (leftEmpty ^ rightEmpty)
			{
				string source = leftEmpty ? rightShape : leftShape;
				var targetSide = leftEmpty
					? RigMapModel.EntryShapeSide.Left : RigMapModel.EntryShapeSide.Right;
				string targetLabel = leftEmpty ? "L" : "R";

				var cands = BuildMirrorCandidates(source);
				if (cands.Count == 0)
				{
					FaceCueEditorDrawers.ShowInfoDialog("Mirror Sides",
						"No left/right marker found in \"" + source + "\", so there's "
						+ "nothing to reflect onto the other side.");
					return;
				}


				int exactReal = 0, exactIdx = -1;
				for (int i = 0; i < cands.Count; i++)
					if (cands[i].ExistsOnRig && !cands[i].IsFuzzy) { exactReal++; exactIdx = i; }

				if (exactReal == 1)
				{
					capModel.SetEntryShape(capRecipe, capComp, capEntry,
						targetSide, cands[exactIdx].Shape);
					Repaint();
					return;
				}

				var rows = BuildMirrorRows(cands, targetSide, targetLabel,
					capModel, capRecipe, capComp, capEntry);
				RigSetupMirrorSidesPopup.Show(
					"Reflecting \"" + source + "\". Pick the "
					+ (leftEmpty ? "Left" : "Right") + " side shape to apply.",
					rows, onCancel: null);
				return;
			}



			var toLeft = BuildMirrorRows(BuildMirrorCandidates(rightShape),
				RigMapModel.EntryShapeSide.Left, "L", capModel, capRecipe, capComp, capEntry);
			var toRight = BuildMirrorRows(BuildMirrorCandidates(leftShape),
				RigMapModel.EntryShapeSide.Right, "R", capModel, capRecipe, capComp, capEntry);

			var combined = new List<RigSetupMirrorSidesPopup.Candidate>(toLeft.Count + toRight.Count);
			combined.AddRange(toRight);
			combined.AddRange(toLeft);
			if (combined.Count == 0)
			{
				FaceCueEditorDrawers.ShowInfoDialog("Mirror Sides",
					"No left/right marker found on either side, so there's nothing "
					+ "to reflect.");
				return;
			}

			combined.Sort((a, b) =>
			{
				if (a.ExistsOnRig != b.ExistsOnRig) return a.ExistsOnRig ? -1 : 1;
				return b.Confidence.CompareTo(a.Confidence);
			});
			RigSetupMirrorSidesPopup.Show(
				"Both sides are bound. Pick a reflected shape to overwrite the matching side.",
				combined, onCancel: null);
		}



		private List<RigSetupMirrorSidesPopup.Candidate> BuildMirrorRows(
			List<MirrorCandidate> cands, RigMapModel.EntryShapeSide side, string sideLabel,
			RigMapModel model, int recipeIdx, int compIdx, int entryIdx)
		{
			var rows = new List<RigSetupMirrorSidesPopup.Candidate>(cands.Count);
			for (int i = 0; i < cands.Count; i++)
			{
				string shape = cands[i].Shape;
				rows.Add(new RigSetupMirrorSidesPopup.Candidate
				{
					Shape = shape,
					Confidence = cands[i].Confidence,
					ExistsOnRig = cands[i].ExistsOnRig,
					IsFuzzy = cands[i].IsFuzzy,
					TargetSideLabel = sideLabel,
					Apply = () =>
					{
						model.SetEntryShape(recipeIdx, compIdx, entryIdx, side, shape);
						Repaint();
					},
				});
			}
			return rows;
		}

		private void DrawPerSideSideRow(RigMapModel eyesModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, int compIdx, int entryIdx,
			EntryRaw entry, string entryName,
			RigMapModel.EntryShapeSide side)
		{
			string sideShape = side == RigMapModel.EntryShapeSide.Left
				? (entry.shapeLeft ?? string.Empty)
				: (entry.shapeRight ?? string.Empty);
			string sideLabel = side == RigMapModel.EntryShapeSide.Left ? "L" : "R";

			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(PerSideRowHeight)))
			{
				DrawPerSideSideBadge(sideLabel);
				GUILayout.Space(4f);
				DrawPerSideSidePencil(eyesModel, model, descriptor,
					recipeIdx, compIdx, entryIdx, entry, entryName, side);
				GUILayout.Space(4f);
				DrawPerSideSideShapeLabel(sideShape, sideLabel, rightAlign: false);
				DrawComponentRowPresenceDots(model, sideShape);
			}
		}






		private void DrawPerSideMirroredRow(RigMapModel eyesModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, int compIdx, int entryIdx,
			EntryRaw entry, string entryName)
		{
			string leftShape  = entry.shapeLeft  ?? string.Empty;
			string rightShape = entry.shapeRight ?? string.Empty;

			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(PerSideRowHeight)))
			{

				DrawPerSideSideBadge("L");
				GUILayout.Space(4f);
				DrawPerSideSidePencil(eyesModel, model, descriptor,
					recipeIdx, compIdx, entryIdx, entry, entryName,
					RigMapModel.EntryShapeSide.Left);
				GUILayout.Space(4f);
				DrawPerSideSideShapeLabel(leftShape, "L", rightAlign: false);
				DrawComponentRowPresenceDots(model, leftShape);


				DrawPerSideMirrorStripe();


				DrawComponentRowPresenceDots(model, rightShape);
				DrawPerSideSideShapeLabel(rightShape, "R", rightAlign: true);
				GUILayout.Space(4f);
				DrawPerSideSidePencil(eyesModel, model, descriptor,
					recipeIdx, compIdx, entryIdx, entry, entryName,
					RigMapModel.EntryShapeSide.Right);
				GUILayout.Space(4f);
				DrawPerSideSideBadge("R");
			}
		}





		private void DrawPerSideSidePencil(RigMapModel eyesModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor, int recipeIdx, int compIdx, int entryIdx,
			EntryRaw entry, string entryName,
			RigMapModel.EntryShapeSide side)
		{
			string sideShape = side == RigMapModel.EntryShapeSide.Left
				? (entry.shapeLeft ?? string.Empty)
				: (entry.shapeRight ?? string.Empty);
			string sideLabel = side == RigMapModel.EntryShapeSide.Left ? "L" : "R";

			Rect pencilRect = GUILayoutUtility.GetRect(
				PerSideRowHeight, PerSideRowHeight,
				GUILayout.Width(PerSideRowHeight),
				GUILayout.Height(PerSideRowHeight));
			int capRecipe = recipeIdx, capComp = compIdx, capEntry = entryIdx;
			var capModel = eyesModel;
			IRigMapModel capRigModel = model;
			RigSetupChannelDescriptor capDescriptor = descriptor;
			string capEntryName = entryName;
			RigMapModel.EntryShapeSide capSide = side;
			string capShape = sideShape;
			string[] capPins = entry.specificRenderers ?? Array.Empty<string>();
			float capWeight = entry.weight;
			using (new EditorGUI.DisabledScope(_brain == null))
			{
				FaceCueEditorDrawers.SquareButton(pencilRect,
					new GUIContent("✎",
						_brain == null
							? "Bind a brain to enumerate blendshapes for the picker."
							: "Pick the " + sideLabel + " side blendshape via the picker."),
					() =>
					{
						Rect screen = new Rect(GUIUtility.GUIToScreenPoint(pencilRect.position), pencilRect.size);
						RigSetupBlendshapePicker.ShowSwapAdvanced(screen, this,
							capRigModel, capDescriptor, capRecipe, capEntryName,
							capShape, capPins, capWeight,
							onCommit: (shape, pins, weight) =>
							{
								capModel.SetEntryShape(capRecipe, capComp, capEntry,
									capSide, shape);
								capModel.SetEntryPins(capRecipe, capComp, capEntry, pins);
								capModel.SetEntryWeight(capRecipe, capComp, capEntry, weight);
							});
					},
					overrideSize: PerSideRowHeight,
					verticalGutter: 0f);
			}
		}


		[EntrelacCoursing(nameof(s_gunwaleKaon))] private const string kCroupadeEmboiteMuon = "Your right to use this is only what the Unity Asset Store agreement grants.";

		private static GUIStyle _perSideShapeLeftStyle;
		private static GUIStyle _perSideShapeRightStyle;
		private void DrawPerSideSideShapeLabel(string sideShape, string sideLabel, bool rightAlign)
		{
			bool emptySide = string.IsNullOrEmpty(sideShape);
			string displayPattern = emptySide ? "(Unmapped)" : sideShape;
			string tooltip = emptySide
				? sideLabel + " side has no blendshape bound. Click ✎ to bind."
				: "Blendshape name for the " + sideLabel + " side.";

			GUIStyle style;
			if (rightAlign)
			{
				if (_perSideShapeRightStyle == null)
				{
					_perSideShapeRightStyle = new GUIStyle(EditorStyles.label)
					{
						alignment = TextAnchor.MiddleRight,
					};
				}
				style = _perSideShapeRightStyle;
			}
			else
			{
				if (_perSideShapeLeftStyle == null)
				{
					_perSideShapeLeftStyle = new GUIStyle(EditorStyles.label)
					{
						alignment = TextAnchor.MiddleLeft,
					};
				}
				style = _perSideShapeLeftStyle;
			}

			Color savedColor = style.normal.textColor;
			FontStyle savedFont = style.fontStyle;
			if (emptySide)
			{

				style.normal.textColor = FaceCueEditorDrawers.Themer.FaceCueUnassignedHighlight;
				style.fontStyle = FontStyle.Bold;
			}
			EditorGUILayout.LabelField(
				new GUIContent(displayPattern, tooltip),
				style,
				GUILayout.MinWidth(60f),
				GUILayout.ExpandWidth(true),
				GUILayout.Height(PerSideRowHeight));
			style.normal.textColor = savedColor;
			style.fontStyle = savedFont;
		}




		private void DrawPerSideMirrorStripe()
		{
			const float stripeWidth = 1f;
			const float verticalInset = 3f;
			const float horizontalPad = 8f;

			GUILayout.Space(horizontalPad);
			Rect slot = GUILayoutUtility.GetRect(stripeWidth, PerSideRowHeight,
				GUILayout.Width(stripeWidth), GUILayout.Height(PerSideRowHeight));
			if (Event.current.type == EventType.Repaint)
			{
				Rect line = new Rect(slot.x,
					slot.y + verticalInset,
					stripeWidth,
					Mathf.Max(0f, slot.height - verticalInset * 2f));
				EditorGUI.DrawRect(line, FaceCueEditorDrawers.TitleHairlineColor);
			}
			GUILayout.Space(horizontalPad);
		}







		private static GUIStyle _perSideSideBadgeStyle;
		private void DrawPerSideSideBadge(string sideLabel)
		{
			float side = FaceCueEditorDrawers.DualEyeSideBadgeWidth;
			float radius = FaceCueEditorDrawers.DualEyeSideBadgeRadius;

			Rect slot = GUILayoutUtility.GetRect(side, PerSideRowHeight,
				GUILayout.Width(side), GUILayout.Height(PerSideRowHeight));
			Rect badge = new Rect(slot.x,
				slot.y + (slot.height - side) * 0.5f,
				side, side);

			if (Event.current.type == EventType.Repaint)
			{
				Vector4 corners = new Vector4(radius, radius, radius, radius);
				GUI.DrawTexture(badge, Texture2D.whiteTexture, ScaleMode.StretchToFill,
					true, 0f, FaceCueEditorDrawers.DualEyeSideBadgeBackground,
					Vector4.zero, corners);
				DrawRoundedRectOutline(badge, FaceCueEditorDrawers.DualEyeSideBadgeBorder,
					1f, corners);
			}

			if (_perSideSideBadgeStyle == null)
			{
				_perSideSideBadgeStyle = new GUIStyle(EditorStyles.miniBoldLabel)
				{
					alignment = TextAnchor.MiddleCenter,
					padding = new RectOffset(0, 0, 0, 0),
				};
			}
			_perSideSideBadgeStyle.fontSize = FaceCueEditorDrawers.DualEyeSideBadgeFontSize;
			Color prev = _perSideSideBadgeStyle.normal.textColor;
			_perSideSideBadgeStyle.normal.textColor = FaceCueEditorDrawers.DualEyeSideBadgeText;
			GUI.Label(badge, sideLabel, _perSideSideBadgeStyle);
			_perSideSideBadgeStyle.normal.textColor = prev;
		}

		[EntrelacCoursing(BouffantHyperonToponym)] private const string s_gunwaleKaon = "Offering these files as a product of their own is outside the licence.";


		private static string FormatPerSidePinBadge(string[] pins)
		{
			if (pins == null || pins.Length == 0) return "Any";
			if (pins.Length == 1) return "🔒 " + pins[0];
			return "🔒 " + pins[0] + ", +" + (pins.Length - 1);
		}

		private void OpenPerSidePinDropdown(RigMapModel eyesModel, IRigMapModel model,
			RigSetupChannelDescriptor descriptor,
			int recipeIdx, int compIdx, int entryIdx, Rect anchor)
		{
			var groups = model?.GetRendererGroups();
			if (groups == null || groups.Length == 0) return;

			var entries = new List<RigSetupMultiPinDropdown.Entry>();
			Color sharedAccent = SharedRendererGroupAccent;
			var activeIds = descriptor.GetActiveRendererGroupIds?.Invoke();
			bool useDefaults = activeIds == null || activeIds.Length == 0;
			var activeSet = new HashSet<string>(StringComparer.Ordinal);
			if (!useDefaults)
				for (int i = 0; i < activeIds.Length; i++)
					if (!string.IsNullOrEmpty(activeIds[i])) activeSet.Add(activeIds[i]);

			for (int g = 0; g < groups.Length; g++)
			{
				var group = groups[g];
				if (string.IsNullOrEmpty(group.id)) continue;
				bool isActive = group.locked
					? group.defaultOn
					: (useDefaults ? group.defaultOn : activeSet.Contains(group.id));
				Color accent = sharedAccent;
				if (!string.IsNullOrEmpty(group.color)
					&& ResolvedRendererGroups.TryParseColor(group.color, out var parsed))
					accent = parsed;
				entries.Add(new RigSetupMultiPinDropdown.Entry
				{
					Id = group.id,
					Label = group.id,
					IsActive = isActive,
					AccentColor = accent,
				});
			}
			if (entries.Count == 0) return;

			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchor.position), anchor.size);
			var entry = eyesModel.GetEntry(recipeIdx, compIdx, entryIdx);
			int capRecipe = recipeIdx, capComp = compIdx, capEntry = entryIdx;
			var capModel = eyesModel;
			RigSetupMultiPinDropdown.Show(screen, entries,
				entry.specificRenderers ?? Array.Empty<string>(),
				newPins => capModel.SetEntryPins(capRecipe, capComp, capEntry, newPins));
		}

	}
}
#endif
