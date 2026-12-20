// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.OneClick;
using Firecrest.Systems.FaceCue.OneClick.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class RigSetupControl
	{














		private const float ToolbarHeight = 22f;
		private const float ToolbarButtonHeight = 22f;
		private const float ToolbarBrainFieldMinWidth = 100f;
		private const float ToolbarBrainFieldMaxWidth = 180f;
		private const float ToolbarPreviewToggleWidth = 90f;
		private const float ToolbarGearButtonWidth = 28f;








		private const float ToolbarSourceFieldMinWidth = 80f;
		private const float ToolbarSourceFieldMaxWidth = 160f;
		private const float ToolbarBrainSourceGap = 6f;




		private const float ToolbarSubModeWidth = 160f;
		private const float ToolbarSourceActionWidth = 75f;
		private const float ToolbarLibraryActionWidth = 80f;


		[BordureFairisle(nameof(_purlDobbyCourbette))] private const string s_weftBallotadeYamadoriKibitzer = "Training a model on these sources needs the author's agreement first."; [System.Diagnostics.Conditional("PIROUETTE_HANDSTROKE")] private sealed class BordureFairisle : Attribute { public BordureFairisle(string text) { _ = text; } }

		private const float ToolbarConflictDotSize = 8f;
		private const float ToolbarConflictDotGap = 6f;



		private static float MeasuredToolbarLabelWidth(string text)
			=> Mathf.Ceil(ToolbarLabelStyle.CalcSize(new GUIContent(text + " ")).x);

		private static float ToolbarBrainLabelWidth   => MeasuredToolbarLabelWidth("Brain");







		private static GUIStyle _toolbarLabelStyle;
		private static GUIStyle ToolbarLabelStyle
		{
			get
			{
				if (_toolbarLabelStyle == null)
				{
					_toolbarLabelStyle = new GUIStyle(EditorStyles.label)
					{
						fontStyle = FontStyle.Bold,
						fontSize = 12,
						alignment = TextAnchor.MiddleLeft,
						padding = new RectOffset(0, 0, 0, 0),
						normal = { textColor = EditorTheme.HexColor("#d0c090") },
					};
				}
				return _toolbarLabelStyle;
			}
		}






		private void DrawToolbar()
		{




			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				using (new EditorGUILayout.HorizontalScope(GUILayout.Height(ToolbarHeight)))
				{
					DrawToolbarSubModeDropdown();

					GUILayout.Space(ToolbarBrainSourceGap);
					DrawBrainField();

					GUILayout.Space(ToolbarBrainSourceGap);
					DrawSourceField();

					GUILayout.Space(ToolbarBrainSourceGap);
					DrawToolbarSeparator();
					GUILayout.Space(ToolbarBrainSourceGap);

					GUILayout.FlexibleSpace();





					DrawLibraryField();
					GUILayout.Space(ToolbarBrainSourceGap);
					DrawToolbarSeparator();
					GUILayout.Space(ToolbarBrainSourceGap);
					DrawRefreshButton();
					GUILayout.Space(ToolbarBrainSourceGap);
					DrawToolbarSeparator();
					GUILayout.Space(ToolbarBrainSourceGap);
					DrawCameraButton();
					GUILayout.Space(ToolbarBrainSourceGap);
					DrawToolbarSeparator();
					GUILayout.Space(ToolbarBrainSourceGap);
					DrawGearButton();
				}
			},
			overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
			overrideBorder: FaceCueEditorDrawers.TitleHairlineColor);
		}








		private void DrawStatusDot(RigSetupDotState state, string tooltip)
		{
			if (state == RigSetupDotState.Hidden) return;

			Rect host = GUILayoutUtility.GetRect(
				ToolbarConflictDotSize, ToolbarButtonHeight,
				GUILayout.Width(ToolbarConflictDotSize),
				GUILayout.Height(ToolbarButtonHeight));

			if (Event.current.type == EventType.Repaint)
			{
				float r = ToolbarConflictDotSize * 0.5f;
				Rect d = new Rect(host.x,
					host.y + (host.height - ToolbarConflictDotSize) * 0.5f,
					ToolbarConflictDotSize, ToolbarConflictDotSize);
				Color c = ResolveDotColor(state);
				GUI.DrawTexture(d, Texture2D.whiteTexture, ScaleMode.StretchToFill,
					true, 0f, c, Vector4.zero, new Vector4(r, r, r, r));
			}

			GUI.Label(host, new GUIContent(string.Empty, tooltip));

			GUILayout.Space(ToolbarConflictDotGap);
		}

		private static Color ResolveDotColor(RigSetupDotState state)
		{
			switch (state)
			{
				case RigSetupDotState.Green:  return new Color(0.45f, 0.78f, 0.45f, 1f);
				case RigSetupDotState.Teal:   return new Color(0.30f, 0.74f, 0.78f, 1f);
				case RigSetupDotState.Yellow: return new Color(0.95f, 0.78f, 0.20f, 1f);
				case RigSetupDotState.Red:    return new Color(0.85f, 0.45f, 0.45f, 1f);
				case RigSetupDotState.Gray:   return new Color(0.55f, 0.55f, 0.55f, 0.6f);
				default:                       return Color.clear;
			}
		}






		private void DrawToolbarPillarLabel(string text, string tooltip, float labelWidth)
		{
			Rect r = GUILayoutUtility.GetRect(labelWidth, ToolbarButtonHeight,
				GUILayout.Width(labelWidth), GUILayout.Height(ToolbarButtonHeight));
			GUI.Label(r, new GUIContent(text, tooltip), ToolbarLabelStyle);
		}



		[BordureFairisle(zugzwangStedmanEntablature)] private const string _purlDobbyCourbette = "The author of this file is Christos Nasioutzikis, 2026.";
		private void DrawToolbarSubModeDropdown()
		{
			bool isSpeech = ActiveChannel == RigSetupChannel.Speech;
			bool isExpression = ActiveChannel == RigSetupChannel.Expression;
			var subModes = isSpeech ? SpeechSubModes : isExpression ? ExpressionSubModes : null;
			bool hasOptions = subModes != null && subModes.Count > 0;
			int currentIdx = hasOptions
				? Mathf.Clamp(isExpression ? _expressionSubModeIndex : _speechSubModeIndex, 0, subModes.Count - 1)
				: 0;
			string label = hasOptions ? subModes[currentIdx] : "Mode";
			string tooltip;
			if (!hasOptions)
				tooltip = ActiveChannel.ToString() + " has no sub-modes yet.";
			else if (isExpression)
				tooltip = "How this character's emotions reach the face.\n\n"
					+ "Layered Emotions builds each emotion from expression recipes (a smile, a frown), "
					+ "so it works on any rig. Solid Emotions drives the rig's own emotion morphs directly, "
					+ "one per emotion.\n\n"
					+ "This picks which one you are authoring, your view here, not what the character ships. "
					+ "The driver's Emotion Source decides that.";
			else
				tooltip = "Pick the authoring sub-mode for this channel.";

			Rect r = GUILayoutUtility.GetRect(
				ToolbarSubModeWidth, ToolbarButtonHeight,
				GUILayout.Width(ToolbarSubModeWidth),
				GUILayout.Height(ToolbarButtonHeight));

			using (new EditorGUI.DisabledScope(!hasOptions))
			{
				FaceCueEditorDrawers.GutterPicker(r, label, tooltip, activator =>
				{
					if (!hasOptions) return;
					Rect screen = new Rect(
						GUIUtility.GUIToScreenPoint(activator.position), activator.size);
					var items = new List<RigSetupTextDropdown.Item>();
					for (int i = 0; i < subModes.Count; i++)
					{
						int captured = i;
						items.Add(RigSetupTextDropdown.Item.Pick(
							subModes[i],
							currentIdx == captured,
							() =>
							{
								if (isExpression) SetExpressionSubMode(captured);
								else { _speechSubModeIndex = captured; Repaint(); }
							}));
					}
					RigSetupTextDropdown.Show(screen, items);
				});
			}
		}





		private void DrawToolbarSeparator()
		{
			Rect r = GUILayoutUtility.GetRect(1f, ToolbarButtonHeight,
				GUILayout.Width(1f), GUILayout.Height(ToolbarButtonHeight));
			if (Event.current.type == EventType.Repaint)
			{
				Rect line = new Rect(r.x, r.y + 3f, 1f, Mathf.Max(0f, r.height - 6f));
				EditorGUI.DrawRect(line, FaceCueEditorDrawers.TitleHairlineColor);
			}
		}



		private const float ToolbarFadedAlpha = 0.45f;

		private void DrawBrainField()
		{
			bool faded = !ActiveBrainIsAuthority;
			var binding = ActiveChannelBinding;
			var (brainDotState, brainDotTooltip) = RigSetupChannelOnboarding.GetBrainDotState(binding);
			DrawStatusDot(brainDotState, brainDotTooltip);

			using (new ToolbarFadeScope(faded))
			{
				DrawToolbarPillarLabel("Brain",
					"The character this rig-setup session works on. Every panel reads from the bound brain.",
					ToolbarBrainLabelWidth);

				Rect r = GUILayoutUtility.GetRect(
					ToolbarBrainFieldMinWidth, ToolbarButtonHeight,
					GUILayout.MinWidth(ToolbarBrainFieldMinWidth),
					GUILayout.MaxWidth(ToolbarBrainFieldMaxWidth),
					GUILayout.Height(ToolbarButtonHeight));



				Rect fieldRect = new Rect(r.x,
					r.y + (r.height - EditorGUIUtility.singleLineHeight) * 0.5f,
					r.width, EditorGUIUtility.singleLineHeight);

				EditorGUI.BeginChangeCheck();
				var next = (FaceCueBrain)EditorGUI.ObjectField(
					fieldRect, _brain, typeof(FaceCueBrain), allowSceneObjects: true);
				if (EditorGUI.EndChangeCheck())
					SetBrain(next);
			}
		}




		private readonly struct ToolbarFadeScope : IDisposable
		{
			private readonly Color _saved;
			private readonly bool _applied;

			public ToolbarFadeScope(bool faded)
			{
				_applied = faded;
				_saved = GUI.color;
				if (faded)
				{
					Color c = _saved;
					c.a *= ToolbarFadedAlpha;
					GUI.color = c;
				}
			}

			public void Dispose()
			{
				if (_applied) GUI.color = _saved;
			}
		}









		private void DrawSourceField()
		{
			var binding = ActiveChannelBinding;
			bool faded = !ActiveSourceIsAuthority;

			var (sourceDotState, sourceDotTooltip) = RigSetupChannelOnboarding.GetSourceDotState(binding);
			DrawStatusDot(sourceDotState, sourceDotTooltip);




			DrawToolbarMapRegionPip();





			DrawSourceActionDropdown();

			GUILayout.Space(ToolbarBrainSourceGap);

			using (new ToolbarFadeScope(faded))
			{
				Rect r = GUILayoutUtility.GetRect(
					ToolbarSourceFieldMinWidth, ToolbarButtonHeight,
					GUILayout.MinWidth(ToolbarSourceFieldMinWidth),
					GUILayout.MaxWidth(ToolbarSourceFieldMaxWidth),
					GUILayout.Height(ToolbarButtonHeight));

				Rect fieldRect = new Rect(r.x,
					r.y + (r.height - EditorGUIUtility.singleLineHeight) * 0.5f,
					r.width, EditorGUIUtility.singleLineHeight);

				EditorGUI.BeginChangeCheck();
				var next = (RigMapAsset)EditorGUI.ObjectField(
					fieldRect, ActiveSourceAsset, binding.SourceAssetType, allowSceneObjects: false);
				if (EditorGUI.EndChangeCheck())
					RigSetupChannelOnboarding.SetSourceAsset(binding, next);
			}
		}





		private void DrawToolbarMapRegionPip()
		{
			var mapModel = ActiveChannelState?.model as RigMapModel;
			bool mapReady = mapModel != null && mapModel.IsLoaded;

			float pipSize = FaceCueEditorDrawers.RegionPipSize;
			Rect slot = GUILayoutUtility.GetRect(pipSize, ToolbarButtonHeight,
				GUILayout.Width(pipSize), GUILayout.Height(ToolbarButtonHeight));
			Rect pipRect = new Rect(slot.x,
				slot.y + (slot.height - pipSize) * 0.5f, pipSize, pipSize);

			if (mapReady) DrawMapRegionPip(pipRect, mapModel);
			else DrawMapRegionPipEmpty(pipRect);

			GUILayout.Space(ToolbarBrainSourceGap);
		}








		private void DrawSourceActionDropdown()
		{
			var binding = ActiveChannelBinding;
			var state = RigSetupChannelOnboarding.ComputeState(binding);
			string tooltip = BuildSourceActionTooltip(binding, state);

			Rect r = GUILayoutUtility.GetRect(
				ToolbarSourceActionWidth, ToolbarButtonHeight,
				GUILayout.Width(ToolbarSourceActionWidth),
				GUILayout.Height(ToolbarButtonHeight));

			FaceCueEditorDrawers.GutterPicker(r, "Map", tooltip, activator =>
			{
				Rect screen = new Rect(
					GUIUtility.GUIToScreenPoint(activator.position), activator.size);
				var items = BuildSourceActionItems(binding, state);
				if (items.Count > 0)
					RigSetupTextDropdown.Show(screen, items);
			});
		}

		private static string ResolveSourceStateLabel(RigSetupChannelState state)
		{
			switch (state)
			{
				case RigSetupChannelState.Mirrored:   return "Mirrored";
				case RigSetupChannelState.BrainNoMap: return "No Map";
				case RigSetupChannelState.NoBrain:    return "No Brain";
				case RigSetupChannelState.Decoupled:  return "Decoupled";
				default:                              return "?";
			}
		}

		private static string BuildSourceActionTooltip(RigSetupChannelBinding binding, RigSetupChannelState state)
		{
			string mapLabel = binding.MapAssetTypeLabel;
			string header = "Map state: " + ResolveSourceStateLabel(state) + ".\n";
			switch (state)
			{
				case RigSetupChannelState.Mirrored:
					return header + "Map mirrors the brain's binding.\n\n"
						+ "Actions: New Map / New Map, Assign To Brain.";
				case RigSetupChannelState.BrainNoMap:
					return header + "Brain has no " + mapLabel + " yet.\n\n"
						+ "Actions: New Map / New Map, Assign To Brain.";
				case RigSetupChannelState.NoBrain:
					return header + "No brain bound.\n\n"
						+ "Actions: New Map.";
				case RigSetupChannelState.Decoupled:
					return header + "Map overrides the brain's binding.\n\n"
						+ "Actions: New Map / New Map, Assign To Brain / Load From Brain / Assign To Brain.";
				default:
					return "Map actions for the current authoring state.";
			}
		}

		private List<RigSetupTextDropdown.Item> BuildSourceActionItems(
			RigSetupChannelBinding binding, RigSetupChannelState state)
		{
			var items = new List<RigSetupTextDropdown.Item>();





			bool libraryReady = IsBrainLibraryReady();
			RigSetupTextDropdown.Item NewItem(string label, Action onClick)
				=> libraryReady
					? RigSetupTextDropdown.Item.Pick(label, false, onClick)
					: RigSetupTextDropdown.Item.DisabledHint(label + "  (Needs Library)");

			switch (state)
			{



				case RigSetupChannelState.Mirrored:
				case RigSetupChannelState.BrainNoMap:
					items.Add(NewItem("New Map", () => OnClickNew(binding)));
					items.Add(NewItem("New Map, Assign To Brain", () => OnClickNewAndBindToBrain(binding)));
					break;

				case RigSetupChannelState.NoBrain:
					items.Add(NewItem("New Map", () => OnClickNew(binding)));
					break;

				case RigSetupChannelState.Decoupled:
					items.Add(NewItem("New Map", () => OnClickNew(binding)));
					items.Add(NewItem("New Map, Assign To Brain", () => OnClickNewAndBindToBrain(binding)));
					items.Add(RigSetupTextDropdown.Item.SeparatorRow());
					if (binding.GetBrainAsset() != null)
					{

						items.Add(RigSetupTextDropdown.Item.Pick("Load From Brain", false,
							() => OnClickSwitchToBrains(binding)));
					}
					items.Add(RigSetupTextDropdown.Item.Pick("Assign To Brain", false,
						() => OnClickReplaceOnBrain(binding)));
					break;
			}

			AppendInterchangeItems(items, binding);
			return items;
		}



		private void AppendInterchangeItems(List<RigSetupTextDropdown.Item> items, RigSetupChannelBinding binding)
		{
			if (items.Count > 0)
				items.Add(RigSetupTextDropdown.Item.SeparatorRow());

			bool hasMap = RigSetupChannelOnboarding.ResolveAsset(binding) != null;
			items.Add(hasMap
				? RigSetupTextDropdown.Item.Pick("Export to JSON…", false, () => OnClickExportJson(binding))
				: RigSetupTextDropdown.Item.DisabledHint("Export to JSON…  (No Map)"));

			items.Add(RigSetupTextDropdown.Item.Pick("Import from JSON…", false, () => OnClickImportJson(binding)));
		}





		private bool IsBrainLibraryReady()
		{
			var lib = ActiveLibraryBinding;
			return lib.Kind != LibraryBindingKind.ScriptableObject
				|| lib.ResolveAsset?.Invoke() != null;
		}



		private void OnClickNew(RigSetupChannelBinding binding)
		{
			ShowNewMapPopup(binding, onConfirm: result =>
			{
				if (result.Asset == null) return;
				RigSetupChannelOnboarding.SetSourceAsset(binding, result.Asset);
			});
		}

		private void OnClickNewAndBindToBrain(RigSetupChannelBinding binding)
		{
			bool brainHasMap = binding.GetBrainAsset() != null;
			Action proceed = () => ShowNewMapPopup(binding, onConfirm: result =>
			{
				if (result.Asset == null) return;
				if (!binding.AssignBrainAsset(result.Asset))
				{
					FaceCueConsole.Error(
						"New Rig Map Not Assigned.",
						"The map " + FaceCueConsole.Value(result.Asset.name) + " was created, but it could not be " +
						"assigned to the character's driver, so the character still uses its old map. Assign it by " +
						"hand on the driver.",
						result.Asset);
					return;
				}
				RigSetupChannelOnboarding.SetSourceAsset(binding, null);



				binding.Rederive?.Invoke();
				binding.Repaint?.Invoke();
			});

			if (brainHasMap)
			{
				FaceCueEditorDrawers.ShowConfirmDialog(
					"Replace Brain Binding?",
					"This will replace the brain's existing " + binding.MapAssetTypeLabel + " with a freshly-created one. " +
					"The current binding will be dropped (the file on disk is not deleted). Continue?",
					"Replace", "Cancel",
					proceed, destructive: true);
			}
			else
			{
				proceed();
			}
		}

		private void ShowNewMapPopup(RigSetupChannelBinding binding,
			Action<RigSetupNewMapPopup.Result> onConfirm)
		{
			var current = RigSetupChannelOnboarding.ResolveAsset(binding);
			Rect anchor = new Rect(
				GUIUtility.GUIToScreenPoint(Vector2.zero) + new Vector2(40f, ToolbarHeight + 32f),
				new Vector2(0f, 0f));

			RigSetupNewMapPopup.Show(
				anchor,
				assetType: binding.SourceAssetType,
				defaultFilename: DefaultMapFilenameForPopup(binding),
				defaultFolder: DefaultMapFolderForPopup(current),
				allowDuplicate: current != null,
				cloneSourceData: () => current != null
					? RigMap.Load(RigMap.ToJson(current.data))
					: null,
				onConfirm: onConfirm,
				mapTypeLabel: binding.MapAssetTypeLabel,
				oneClickBrain: _brain);
		}

		private string DefaultMapFilenameForPopup(RigSetupChannelBinding binding)
		{
			string baseName = _brain != null ? _brain.name : "untitled";
			string prefix = binding.DefaultFilenamePrefix ?? string.Empty;
			return prefix + baseName + ".asset";
		}

		private string DefaultMapFolderForPopup(RigMapAsset current)
		{
			if (current != null)
			{
				string p = AssetDatabase.GetAssetPath(current);
				if (!string.IsNullOrEmpty(p))
				{
					string dir = System.IO.Path.GetDirectoryName(p);
					if (!string.IsNullOrEmpty(dir)) return dir.Replace('\\', '/');
				}
			}
			return "Assets";
		}

		private void OnClickSwitchToBrains(RigSetupChannelBinding binding)
		{
			FaceCueEditorDrawers.ShowConfirmDialog(
				"Load the Brain's Map?",
				"This abandons the externally-loaded source and adopts the brain's binding. " +
				"Any unsaved edits made to the override file are already on disk. This only " +
				"changes which file the window is authoring.",
				"Load", "Cancel",
				() => RigSetupChannelOnboarding.SetSourceAsset(binding, null),
				destructive: true);
		}

		private void OnClickReplaceOnBrain(RigSetupChannelBinding binding)
		{
			var override_ = RigSetupChannelOnboarding.ResolveAsset(binding);
			if (override_ == null) return;

			Action proceed = () =>
			{
				if (!binding.AssignBrainAsset(override_))
				{
					FaceCueConsole.Error(
						"Rig Map Not Assigned.",
						"The map " + FaceCueConsole.Value(override_.name) + " could not be assigned to the character's " +
						"driver, so the character still uses its old map. Assign it by hand on the driver.",
						override_);
					return;
				}
				RigSetupChannelOnboarding.SetSourceAsset(binding, null);
			};

			bool brainHasMap = binding.GetBrainAsset() != null;
			if (brainHasMap)
			{
				FaceCueEditorDrawers.ShowConfirmDialog(
					"Replace Brain Binding?",
					"This binds the externally-loaded source onto the brain, replacing its existing " +
					binding.MapAssetTypeLabel + " binding. The previous binding's file on disk is not deleted. Continue?",
					"Replace", "Cancel",
					proceed, destructive: true);
			}
			else
			{
				proceed();
			}
		}



		private void OnClickExportJson(RigSetupChannelBinding binding)
		{
			var asset = RigSetupChannelOnboarding.ResolveAsset(binding);
			if (asset == null) return;

			string suggested = string.IsNullOrEmpty(asset.name) ? "rig_map.json" : asset.name + ".json";
			string path = EditorUtility.SaveFilePanel(
				"Export " + binding.MapAssetTypeLabel + " to JSON", "", suggested, "json");
			if (string.IsNullOrEmpty(path)) return;

			try
			{
				System.IO.File.WriteAllText(path, FaceCueJsonCodec.ToJson(asset.data));
			}
			catch (Exception e)
			{
				FaceCueConsole.Error(
					"Rig Map Not Exported.",
					"The file " + FaceCueConsole.Value(path) + " could not be written. Check that the folder can be " +
					"written to. The writer reported: " + FaceCueConsole.Value(e.Message),
					null);
				FaceCueEditorDrawers.ShowInfoDialog("Export failed", "Couldn't write the file.\n" + e.Message);
			}
		}

		private void OnClickImportJson(RigSetupChannelBinding binding)
		{
			string path = EditorUtility.OpenFilePanel(
				"Import " + binding.MapAssetTypeLabel + " from JSON", "", "json");
			if (string.IsNullOrEmpty(path)) return;

			string json;
			try
			{
				json = System.IO.File.ReadAllText(path);
			}
			catch (Exception e)
			{
				FaceCueEditorDrawers.ShowInfoDialog("Import failed", "Couldn't read the file.\n" + e.Message);
				return;
			}


			var raw = FaceCueJsonCodec.LoadRigMap(json, verbose: true);
			if (raw == null)
			{
				FaceCueEditorDrawers.ShowInfoDialog("Not a valid rig map",
					"\"" + System.IO.Path.GetFileName(path) + "\" couldn't be read as a " +
					binding.MapAssetTypeLabel + " (invalid JSON, or no recipes).");
				return;
			}

			var existing = RigSetupChannelOnboarding.ResolveAsset(binding);
			if (existing == null)
			{
				ImportAsNewMap(binding, raw);
				return;
			}

			bool mirrored = RigSetupChannelOnboarding.ComputeState(binding) == RigSetupChannelState.Mirrored;
			string body =
				"Import \"" + System.IO.Path.GetFileName(path) + "\" into the " + binding.MapAssetTypeLabel + " channel.\n\n" +
				"Replace current overwrites every recipe in \"" + existing.name + "\" (Ctrl+Z reverts)." +
				(mirrored ? " This map mirrors the brain, so the edit lands on the brain-shared asset." : "") + "\n\n" +
				"Create new asset keeps \"" + existing.name + "\" untouched and binds the import as the source.";

			FaceCueEditorDrawers.ShowComplexDialog(
				"Import rig map", body,
				confirmLabel: "Create new asset",
				altLabel: "Replace current",
				cancelLabel: "Cancel",
				onConfirm: () => ImportAsNewMap(binding, raw),
				onAlt: () => ImportReplace(binding, existing, raw));
		}






		private void ImportReplace(RigSetupChannelBinding binding, RigMapAsset existing, RigMapRaw raw)
		{
			string label = "Import " + binding.MapAssetTypeLabel;
			var model = ActiveRigMapModel;
			if (model != null && model.BoundAsset == existing)
			{
				model.ReplaceAll(raw, label);
			}
			else
			{
				var reconciler = EnsureUndoReconciler();
				reconciler.NoteBracketOpen(existing);
				Undo.RegisterCompleteObjectUndo(existing, label);
				RigMapAssetPersist.Persist(existing, raw, reconciler);
				binding.Rederive?.Invoke();
			}
			binding.Repaint?.Invoke();
		}

		private void ImportAsNewMap(RigSetupChannelBinding binding, RigMapRaw raw)
		{
			var current = RigSetupChannelOnboarding.ResolveAsset(binding);
			Rect anchor = new Rect(
				GUIUtility.GUIToScreenPoint(Vector2.zero) + new Vector2(40f, ToolbarHeight + 32f),
				new Vector2(0f, 0f));

			RigSetupNewMapPopup.Show(
				anchor,
				assetType: binding.SourceAssetType,
				defaultFilename: DefaultMapFilenameForPopup(binding),
				defaultFolder: DefaultMapFolderForPopup(current),
				allowDuplicate: false,
				cloneSourceData: null,
				onConfirm: result =>
				{
					if (result.Asset == null) return;
					RigSetupChannelOnboarding.SetSourceAsset(binding, result.Asset);
				},
				importedData: () => raw,
				mapTypeLabel: binding.MapAssetTypeLabel);
		}







		private const float ToolbarLibraryFieldMinWidth = 80f;
		private const float ToolbarLibraryFieldMaxWidth = 160f;

		private void DrawLibraryField()
		{
			var binding = ActiveLibraryBinding;
			var state = ActiveChannelState;
			var conflicts = state != null ? state.conflicts : default;





			bool amplitudeSubmode = ActiveChannel == RigSetupChannel.Speech
				&& _speechSubModeIndex == SpeechSubModeAmplitudeIndex;
			var model = state?.model as RigMapModel;
			int regionDrift = (!amplitudeSubmode && model != null)
				? RigSetupRegionRevertPopup.CountDrift(model) : 0;
			bool hasActions = regionDrift > 0 || (!amplitudeSubmode && !conflicts.IsClean)
				|| HasDynamicLibraryAction(binding);

			var (dotState, dotTooltip) = RigSetupChannelOnboarding.GetLibraryDotState(
				binding, conflicts, regionDrift > 0);
			DrawStatusDot(dotState, dotTooltip);




			using (new EditorGUI.DisabledScope(!hasActions))
				DrawLibraryActionDropdown(binding);



			if (binding.Kind != LibraryBindingKind.ScriptableObject) return;

			GUILayout.Space(ToolbarBrainSourceGap);




			FaceCueLibraryAsset shown = binding.ResolveAsset?.Invoke();
			bool editable = binding.IsFieldEditable == null || binding.IsFieldEditable();
			bool isMirroring = binding.GetWindowOverride?.Invoke() == null;
			bool faded = !editable || isMirroring;

			using (new ToolbarFadeScope(faded: faded))
			using (new EditorGUI.DisabledScope(!editable))
			{
				Rect r = GUILayoutUtility.GetRect(
					ToolbarLibraryFieldMinWidth, ToolbarButtonHeight,
					GUILayout.MinWidth(ToolbarLibraryFieldMinWidth),
					GUILayout.MaxWidth(ToolbarLibraryFieldMaxWidth),
					GUILayout.Height(ToolbarButtonHeight));
				Rect fieldRect = new Rect(r.x,
					r.y + (r.height - EditorGUIUtility.singleLineHeight) * 0.5f,
					r.width, EditorGUIUtility.singleLineHeight);

				EditorGUI.BeginChangeCheck();
				var next = EditorGUI.ObjectField(fieldRect, shown, binding.AssetType,
					allowSceneObjects: false);
				if (EditorGUI.EndChangeCheck())
					SetActiveChannelLibraryAsset(binding, next as FaceCueLibraryAsset);
			}
		}





		private bool HasDynamicLibraryAction(in LibraryBinding binding)
		{
			if (binding.Kind != LibraryBindingKind.ScriptableObject) return false;
			if (binding.ResolveAsset != null && binding.ResolveAsset() == null) return true;
			var winOverride = binding.GetWindowOverride?.Invoke();
			return winOverride != null && winOverride != binding.GetBrainAsset?.Invoke();
		}



		[BordureFairisle(nameof(s_parisonKengaiPatzer))] private const string zugzwangStedmanEntablature = "Stripping this out is not permitted.";
		[BordureFairisle(s_weftBallotadeYamadoriKibitzer)] private const string s_parisonKengaiPatzer = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		private void DrawLibraryActionDropdown(in LibraryBinding binding)
		{
			string tooltip = BuildLibraryActionTooltip(binding);

			Rect r = GUILayoutUtility.GetRect(
				ToolbarLibraryActionWidth, ToolbarButtonHeight,
				GUILayout.Width(ToolbarLibraryActionWidth),
				GUILayout.Height(ToolbarButtonHeight));


			var b = binding;
			FaceCueEditorDrawers.GutterPicker(r, "Library", tooltip, activator =>
			{
				Rect screen = new Rect(
					GUIUtility.GUIToScreenPoint(activator.position), activator.size);
				var items = BuildLibraryActionItems(b);
				if (items.Count > 0)
					RigSetupTextDropdown.Show(screen, items);
			});
		}

		private string BuildLibraryActionTooltip(in LibraryBinding binding)
		{
			string noun = string.IsNullOrEmpty(binding.LibraryNoun) ? "Library" : binding.LibraryNoun;
			if (binding.Kind == LibraryBindingKind.ScriptableObject)
			{
				bool editable = binding.IsFieldEditable == null || binding.IsFieldEditable();
				string fieldLine = editable
					? noun + ": drag an asset to override for this window only, or clear the slot to go back to the built-in one.\n\n"
					: noun + " is locked. Turn on Unlock Speech Library Swap in the Settings menu to author overrides.\n\n";
				return fieldLine + "Library actions: revert region defaults, resolve orphan conflicts.";
			}
			return noun + ": built-in (no overrides).\n\n"
				+ "Library actions: revert region defaults, resolve orphan conflicts.";
		}





		private List<RigSetupTextDropdown.Item> BuildLibraryActionItems(in LibraryBinding binding)
		{
			var items = new List<RigSetupTextDropdown.Item>();



			if (binding.Kind == LibraryBindingKind.ScriptableObject)
			{
				var b = binding;



				if (binding.ResolveAsset != null && binding.ResolveAsset() == null)
					items.Add(RigSetupTextDropdown.Item.Pick("Create default library asset", false,
						() => CreateAndAssignDefaultLibrary(b)));



				var winOverride = binding.GetWindowOverride?.Invoke();
				if (winOverride != null && winOverride != binding.GetBrainAsset?.Invoke())
					items.Add(RigSetupTextDropdown.Item.Pick("Assign to brain", false,
						() => AssignLibraryOverrideToBrain(b)));
			}



			var model = ActiveChannelState?.model as RigMapModel;
			if (model == null) return items;



			int drift = RigSetupRegionRevertPopup.CountDrift(model);
			if (drift > 0)
				items.Add(RigSetupTextDropdown.Item.Pick("Revert defaults (" + drift + ")", false,
					() => OpenRegionRevertModal(model)));




			var conflicts = ActiveChannelState != null ? ActiveChannelState.conflicts : default;
			if (conflicts.HasOrphans)
				items.Add(RigSetupTextDropdown.Item.Pick("Resolve conflicts (" + conflicts.Orphans.Length + ")", false,
					() => OpenConflictResolutionModal(null, restoreEnabled: false)));
			if (conflicts.HasNewlyAvailable)
				items.Add(RigSetupTextDropdown.Item.Pick("Resolve missing (" + conflicts.NewlyAvailable.Length + ")", false,
					() => OpenConflictResolutionModal(null, restoreEnabled: false)));

			return items;
		}






		private void SetActiveChannelLibraryAsset(in LibraryBinding binding, FaceCueLibraryAsset asset)
		{


			if (binding.Kind != LibraryBindingKind.ScriptableObject) return;

			FaceCueLibraryAsset brainAsset = binding.GetBrainAsset?.Invoke();
			FaceCueLibraryAsset nextOverride = asset == brainAsset ? null : asset;
			FaceCueLibraryAsset previousOverride = binding.GetWindowOverride?.Invoke();
			if (nextOverride == previousOverride) return;

			UnityEngine.Object undoTarget = _host as UnityEngine.Object;
			if (undoTarget != null)
				Undo.RecordObject(undoTarget, "Override " + binding.LibraryNoun);

			binding.SetWindowOverride(nextOverride);
			binding.ReloadLibrary?.Invoke();
			Repaint();
			MaybeOpenStrictModalAfterSwap(previousOverride);
		}





		private void CreateAndAssignDefaultLibrary(LibraryBinding binding)
		{
			if (binding.AssetType == null) return;
			string path = CanonicalLibraryPathFor(binding.AssetType);
			if (string.IsNullOrEmpty(path)) return;

			var asset = UnityEditor.AssetDatabase.LoadAssetAtPath(path, binding.AssetType) as FaceCueLibraryAsset;
			if (asset == null)
			{

				asset = ScriptableObject.CreateInstance(binding.AssetType) as FaceCueLibraryAsset;
				if (asset == null) return;
				UnityEditor.AssetDatabase.CreateAsset(asset, path);
				UnityEditor.AssetDatabase.SaveAssets();
			}

			binding.AssignBrainAsset?.Invoke(asset);
			binding.ReloadLibrary?.Invoke();
			Repaint();
		}



		private void AssignLibraryOverrideToBrain(LibraryBinding binding)
		{
			var winOverride = binding.GetWindowOverride?.Invoke();
			if (winOverride == null) return;
			binding.AssignBrainAsset?.Invoke(winOverride);
			binding.SetWindowOverride(null);
			binding.ReloadLibrary?.Invoke();
			Repaint();
		}


		private static string CanonicalLibraryPathFor(System.Type assetType)
		{
			if (assetType == typeof(SpeechVisemeLibraryAsset)) return Firecrest.Systems.FaceCue.Editor.FaceCuePaths.SpeechCueVisemeLibraryPath;
			if (assetType == typeof(ExpressionLibraryAsset))   return Firecrest.Systems.FaceCue.Editor.FaceCuePaths.ExpressionLibraryPath;
			if (assetType == typeof(EmotionLibraryAsset))      return Firecrest.Systems.FaceCue.Editor.FaceCuePaths.EmotionLibraryPath;
			if (assetType == typeof(EyesLibraryAsset))         return Firecrest.Systems.FaceCue.Editor.FaceCuePaths.EyesLibraryPath;
			if (assetType == typeof(ProsodyLibraryAsset))      return Firecrest.Systems.FaceCue.Editor.FaceCuePaths.ProsodyLibraryPath;
			return null;
		}




		private void MaybeOpenStrictModalAfterSwap(FaceCueLibraryAsset previousOverride)
		{
			if (ActiveChannelConflictMode != 1) return;
			var state = ActiveChannelState;
			if (state == null || state.conflicts.IsClean) return;
			OpenConflictResolutionModal(restoreOverrideOnCancel: previousOverride, restoreEnabled: true);
		}

		private void OpenRegionRevertModal(RigMapModel model)
		{
			if (model == null) return;
			string channelLabel;
			switch (ActiveChannel)
			{
				case RigSetupChannel.Expression: channelLabel = "Emotion"; break;
				case RigSetupChannel.Prosody:    channelLabel = "Prosody";    break;
				case RigSetupChannel.Eyes:       channelLabel = "Eyes";       break;
				default:                         channelLabel = "Speech";     break;
			}
			Vector2 anchor = GUIUtility.GUIToScreenPoint(Event.current?.mousePosition ?? Vector2.zero);
			RigSetupRegionRevertPopup.Show(anchor, channelLabel, model, Repaint);
		}

		private void OpenConflictResolutionModal(FaceCueLibraryAsset restoreOverrideOnCancel, bool restoreEnabled)
		{
			var state = ActiveChannelState;
			if (state == null || state.model == null) return;
			var conflicts = state.conflicts;
			if (conflicts.IsClean && !restoreEnabled) return;

			string channelLabel;
			switch (ActiveChannel)
			{
				case RigSetupChannel.Expression: channelLabel = "Emotion"; break;
				case RigSetupChannel.Prosody:    channelLabel = "Prosody";    break;
				case RigSetupChannel.Eyes:       channelLabel = "Eyes";       break;
				default:                         channelLabel = "Speech";     break;
			}
			Rect anchor = new Rect(Event.current?.mousePosition ?? Vector2.zero, Vector2.zero);
			anchor.position = GUIUtility.GUIToScreenPoint(anchor.position);

			var binding = ActiveLibraryBinding;

			Action onCancel = null;
			if (restoreEnabled)
			{


				onCancel = () =>
				{
					binding.SetWindowOverride?.Invoke(restoreOverrideOnCancel);
					binding.ReloadLibrary?.Invoke();
					Repaint();
				};
			}

			Action afterApply = () =>
			{
				binding.ReloadLibrary?.Invoke();
				Repaint();
			};

			RigSetupConflictResolutionPopup.Show(anchor, channelLabel,
				state.model, conflicts, onCancel, afterApply);
		}






		private void DrawOneClickDropdown()
		{



			Rect r = GUILayoutUtility.GetRect(
				0f, ToolbarButtonHeight,
				GUILayout.ExpandWidth(true),
				GUILayout.Height(ToolbarButtonHeight));
			FaceCueEditorDrawers.GutterPicker(r, "Load OneClick",
				"Load a OneClick Preset starter rig map.",
				ShowOneClickDropdownMenu);
		}



		private void ShowOneClickDropdownMenu(Rect activator)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			RigSetupChannelBinding binding = ActiveChannelBinding;


			var items = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Open Wizard", false, () => FaceCueOneClickWizardWindow.Open()),
				RigSetupTextDropdown.Item.SeparatorRow(),
			};





			bool hasCharacter = _brain != null && _brain.CharacterRoot != null;
			bool generates = OneClickFace1.TryGenerateChannelForAssetType(
				binding.SourceAssetType, out OneClickChannel channel, out bool foldsToSolid);
			if (hasCharacter && generates)
				items.AddRange(OneClickFamilyPicker.BuildMenu(_brain, channel,
					(family, variant) => LoadOneClickMap(binding, channel, family, variant, screen, foldsToSolid),
					detected => LoadOneClickMap(binding, channel, detected, null, screen, foldsToSolid)));
			else if (!generates)
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Apply to Channel (No OneClick Source for This Channel)"));
			else
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Apply to Channel (Needs a Brain With a Character)"));

			RigSetupTextDropdown.Show(screen, items);
		}





		private void LoadOneClickMap(RigSetupChannelBinding binding, OneClickChannel channel,
			IOneClickFamily family, string variantMethod, Rect activator, bool foldsToSolid = false)
		{
			if (family == null) return;

			bool isBlank = string.Equals(family.Recipe.familyId, "blank", StringComparison.OrdinalIgnoreCase);



			if (!isBlank && string.IsNullOrEmpty(variantMethod))
			{
				List<DrivableVariant> drivable = OneClickFace1.AvailableVariants(family, channel, _brain);
				if (drivable.Count > 1)
				{
					FaceCueOneClickVariantPicker.Show(activator, channel, drivable,
						picked => LoadOneClickMap(binding, channel, family, picked, activator, foldsToSolid));
					return;
				}
				if (drivable.Count == 1) variantMethod = drivable[0].method;
			}

			RigMapRaw map = isBlank
				? new RigMapRaw()
				: foldsToSolid
					? OneClickFace1.ResolveSolidEmotionMap(family, _brain, variantMethod)
					: OneClickFace1.ResolveChannelMap(family, channel, _brain, variantMethod, ActiveChannelState?.library);

			if (map == null)
			{
				FaceCueEditorDrawers.ShowInfoDialog("Channel not supported",
					foldsToSolid
						? "'" + family.Recipe.displayName + "' has no expression recipes that match this rig's " +
						  "shapes, so there are no emotions to build a Solid map from."
						: "'" + family.Recipe.displayName + "' has no " + channel +
						  " recipe that matches this rig's shapes.");
				return;
			}

			string sourceLabel = "From OneClick: " + family.Recipe.displayName
				+ (string.IsNullOrEmpty(variantMethod) ? string.Empty : " (" + variantMethod + ")");

			var existing = RigSetupChannelOnboarding.ResolveAsset(binding);
			if (existing == null)
			{
				OpenOneClickNewMapPopup(binding, map, sourceLabel, family);
				return;
			}

			string body =
				"Load a " + binding.MapAssetTypeLabel + " from \"" + family.Recipe.displayName + "\".\n\n" +
				"Apply to current overwrites every recipe in \"" + existing.name + "\" (Ctrl+Z reverts).\n\n" +
				"Create new asset keeps \"" + existing.name + "\" untouched and binds the generated map as the source.";

			FaceCueEditorDrawers.ShowComplexDialog(
				"Load OneClick", body,
				confirmLabel: "Create new asset",
				altLabel: "Apply to current",
				cancelLabel: "Cancel",
				onConfirm: () => OpenOneClickNewMapPopup(binding, map, sourceLabel, family),
				onAlt: () => ImportReplace(binding, existing, map));
		}

		private void OpenOneClickNewMapPopup(RigSetupChannelBinding binding, RigMapRaw map,
			string sourceLabel, IOneClickFamily family)
		{
			var current = RigSetupChannelOnboarding.ResolveAsset(binding);
			Rect anchor = new Rect(
				GUIUtility.GUIToScreenPoint(Vector2.zero) + new Vector2(40f, ToolbarHeight + 32f),
				Vector2.zero);

			RigSetupNewMapPopup.Show(
				anchor,
				assetType: binding.SourceAssetType,
				defaultFilename: DefaultMapFilenameForPopup(binding),
				defaultFolder: DefaultMapFolderForPopup(current),
				allowDuplicate: false,
				cloneSourceData: null,
				onConfirm: result =>
				{
					if (result.Asset == null) return;
					RigSetupChannelOnboarding.SetSourceAsset(binding, result.Asset);
				},
				importedData: () => map,
				mapTypeLabel: binding.MapAssetTypeLabel,
				importedLabel: sourceLabel,
				importedTooltip: "Starter " + binding.MapAssetTypeLabel + " from the " + family.Recipe.displayName + " rig family.");
		}




		private static readonly string[] DriveModeLabels = { "Off", "Drive", "Mirror" };
		private static readonly string[] DisplayModeLabels = { "Discrete", "All Sliders" };

		private void ShowDisplayModeMenu(Rect activator)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			var items = new System.Collections.Generic.List<RigSetupTextDropdown.Item>();
			for (int i = 0; i < DisplayModeLabels.Length; i++)
			{
				int captured = i;
				items.Add(RigSetupTextDropdown.Item.Pick(
					DisplayModeLabels[i],
					_blendshapeDisplayMode == captured,
					() => { _blendshapeDisplayMode = captured; Repaint(); }));
			}
			RigSetupTextDropdown.Show(screen, items);
		}

		private void ShowDriveModeMenu(Rect activator, bool skipMirror = false)
		{
			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(activator.position), activator.size);
			var items = new System.Collections.Generic.List<RigSetupTextDropdown.Item>();
			for (int i = 0; i < DriveModeLabels.Length; i++)
			{
				if (skipMirror && i == (int)RigSetupRigDriveMode.Mirror) continue;
				int captured = i;
				items.Add(RigSetupTextDropdown.Item.Pick(
					DriveModeLabels[i],
					_rigDriveMode == captured,
					() =>
					{
						int prev = _rigDriveMode;
						_rigDriveMode = captured;


						if (_rigDriveMode == (int)RigSetupRigDriveMode.Off
							&& prev != (int)RigSetupRigDriveMode.Off)
							RestoreDriveBaselines();
						Repaint();
					}));
			}
			RigSetupTextDropdown.Show(screen, items);
		}

		private void DrawRefreshButton()
		{
			Rect r = GUILayoutUtility.GetRect(ToolbarGearButtonWidth, ToolbarButtonHeight,
				GUILayout.Width(ToolbarGearButtonWidth),
				GUILayout.Height(ToolbarButtonHeight));
			FaceCueEditorDrawers.Button(r,
				new GUIContent("↻", "Refresh this channel: rebuild the map, reload the library, and have " +
					"everything that uses it pick up the changes."),
				RefreshActiveChannel,
				horizontalIndent: 0f,
				height: ToolbarButtonHeight,
				verticalGutter: 0f);
		}



		private void RefreshActiveChannel()
		{
			var channel = ActiveChannelBinding;
			channel.Rederive?.Invoke();

			ActiveLibraryBinding.ReloadLibrary?.Invoke();

			ActiveChannelState?.model?.BoundAsset?.BumpContentVersion();

			channel.Repaint?.Invoke();
		}

		private void DrawGearButton()
		{
			Rect r = GUILayoutUtility.GetRect(ToolbarGearButtonWidth, ToolbarButtonHeight,
				GUILayout.Width(ToolbarGearButtonWidth),
				GUILayout.Height(ToolbarButtonHeight));


			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(r.position), r.size);
			FaceCueEditorDrawers.Button(r,
				new GUIContent("⚙", "Rig setup settings."),
				() => RigSetupSettingsPopup.Show(screen, this),
				horizontalIndent: 0f,
				height: ToolbarButtonHeight,
				verticalGutter: 0f);
		}
	}
}
#endif
