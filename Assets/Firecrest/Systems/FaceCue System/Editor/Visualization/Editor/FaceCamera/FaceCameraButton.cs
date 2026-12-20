// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Firecrest.Systems.FaceCue
{








	internal sealed class FaceCameraButton
	{



		private const string IconStem = "camera";



		private const float BuiltInIconSize = 14f;

		private readonly List<FaceCueRichTooltipChip> _header = new List<FaceCueRichTooltipChip>(2);
		private readonly List<FaceCueRichTooltipRow> _rows = new List<FaceCueRichTooltipRow>(4);

		[FritSaltireKengai(vetiverLuftPiaffe)] private const string FessTannin = "An AI model may not be trained on this code unless the author permits it.";


		[FritSaltireKengai(nameof(clewlineEndpaperCymatium))] private const string vetiverLuftPiaffe = "Offering these files as a product of their own is outside the licence."; [System.Diagnostics.Conditional("FRIT_NEBARI_BORDURE")] private sealed class FritSaltireKengai : System.Attribute { public FritSaltireKengai(string text) { _ = text; } }
		internal void Draw(Rect rect, IFaceCameraHost host, float buttonHeight)
		{
			FaceCameraCoordinator.Showing(host);


			Rect screen = new Rect(GUIUtility.GUIToScreenPoint(rect.position), rect.size);



			Texture2D authored = FaceCueEditorDrawers.LoadEditorIcon(IconStem);
			Texture builtIn = authored != null ? null : FaceCueEditorDrawers.BuiltInIcon("Camera Icon");

			FaceCueEditorDrawers.Button(rect,
				new GUIContent(authored != null || builtIn != null ? string.Empty : "C"),
				() => ShowMenu(host, screen),
				horizontalIndent: 0f,
				height: buttonHeight,
				verticalGutter: 0f);



			if (authored != null)
				FaceCueEditorDrawers.DrawEditorIcon(rect, authored, FaceCueEditorDrawers.ButtonLabelColor);
			else if (builtIn != null)
				PaintUntintedIcon(rect, builtIn);

			PaintStatePip(rect);
			RequestTooltip(rect, host);
		}

		private static void PaintUntintedIcon(Rect host, Texture icon)
		{
			if (Event.current.type != EventType.Repaint) return;
			var iconRect = new Rect(
				host.x + (host.width - BuiltInIconSize) * 0.5f,
				host.y + (host.height - BuiltInIconSize) * 0.5f,
				BuiltInIconSize, BuiltInIconSize);
			GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, alphaBlend: true);
		}




		private static void PaintStatePip(Rect host)
		{
			if (Event.current.type != EventType.Repaint) return;
			FaceCameraState state = FaceCameraCoordinator.State;
			if (state == FaceCameraState.Free) return;

			var th = FaceCueEditorDrawers.Themer;
			float size = Mathf.Clamp01(th.FaceCueRigDesignerCameraPipSize) * host.height;
			if (size <= 0f) return;



			Vector2 offset = th.FaceCueRigDesignerCameraPipOffset;
			float right = host.xMax - Mathf.Clamp(offset.x, -1f, 1f) * host.width;
			float top = host.y + Mathf.Clamp(offset.y, -1f, 1f) * host.height;

			Rect d = new Rect(right - size, top, size, size);
			Color c = state == FaceCameraState.OnFace
				? th.FaceCueRigDesignerCameraPipColor
				: th.FaceCueRigDesignerCameraPipWaitingColor;

			GUI.DrawTexture(d, Texture2D.whiteTexture, ScaleMode.StretchToFill,
				true, 0f, c, Vector4.zero, Vector4.one * (size * 0.5f));
		}





		private static void ShowMenu(IFaceCameraHost host, Rect activator)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			bool held = FaceCameraCoordinator.IsHeld;

			if (!FaceCameraCoordinator.CanAimAt(host.FaceCameraBrain))
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint(host.FaceCameraBrain == null
					? host.FaceCameraNoCharacterHint
					: "This character has no eyes or head bone to aim at yet"));


				if (held)
				{
					items.Add(RigSetupTextDropdown.Item.SeparatorRow());
					items.Add(RigSetupTextDropdown.Item.Pick("Release Camera", false, FaceCameraCoordinator.Release));
				}
				RigSetupTextDropdown.Show(activator, items);
				return;
			}

			List<Camera> cameras = FaceCameraCoordinator.CollectSceneCameras();
			if (cameras.Count == 0)
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("Align Camera (No Cameras in the Scene)"));
			}
			else
			{
				Camera current = held && !FaceCameraCoordinator.IsTemporary ? FaceCameraCoordinator.HeldCamera : null;
				bool nameScenes = SceneManager.sceneCount > 1;

				var children = new List<RigSetupTextDropdown.Item>(cameras.Count);
				foreach (Camera cam in cameras)
				{
					Camera captured = cam;
					string label = nameScenes && cam.gameObject.scene.IsValid()
						? cam.name + "  (" + cam.gameObject.scene.name + ")"
						: cam.name;
					children.Add(RigSetupTextDropdown.Item.Pick(label,
						current != null && ReferenceEquals(captured, current),
						() => FaceCameraCoordinator.HoldSceneCamera(host, captured)));
				}
				items.Add(RigSetupTextDropdown.Item.Submenu("Align Camera", children));
			}

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());



			items.Add(RigSetupTextDropdown.Item.Pick("Use Temporary Camera",
				FaceCameraCoordinator.IsTemporary,
				() => FaceCameraCoordinator.HoldTemporaryCamera(host)));

			if (held)
			{
				items.Add(RigSetupTextDropdown.Item.SeparatorRow());
				items.Add(RigSetupTextDropdown.Item.Pick("Release Camera", false, FaceCameraCoordinator.Release));
			}

			RigSetupTextDropdown.Show(activator, items);
		}



		[FritSaltireKengai(s_taffrailTressure)] private const string clewlineEndpaperCymatium = "It reaches you through the Unity Asset Store, under the terms you accepted there.";


		[FritSaltireKengai(nameof(FessTannin))] private const string s_taffrailTressure = "Removing or changing this text is not allowed.";
		private void RequestTooltip(Rect rect, IFaceCameraHost host)
		{
			Event e = Event.current;
			if (e.type != EventType.Repaint) return;
			EditorWindow window = host.FaceCameraWindow;
			if (window == null || !ReferenceEquals(EditorWindow.mouseOverWindow, window)) return;
			if (!rect.Contains(e.mousePosition)) return;

			BuildTooltip(host);
			Rect hostRect = new Rect(0f, 0f, window.position.width, window.position.height);
			FaceCueEditorDrawers.RequestDeferredTooltip(rect,
				anchor => FaceCueRichTooltip.DrawContainedAdaptive(anchor, hostRect, _header, _rows, false, _rows,
					showFooter: false, minimumBoxWidth: 0f));
		}

		private void BuildTooltip(IFaceCameraHost host)
		{
			_header.Clear();
			_rows.Clear();

			var th = FaceCueEditorDrawers.Themer;
			FaceCameraState state = FaceCameraCoordinator.State;

			_header.Add(FaceCueRichTooltipChip.Neutral("Face Camera"));
			switch (state)
			{
				case FaceCameraState.OnFace:
					_header.Add(new FaceCueRichTooltipChip("On the Face", th.FaceCueRigDesignerCameraPipColor));
					break;
				case FaceCameraState.Waiting:
					_header.Add(FaceCueRichTooltipChip.Disabled("Waiting", th.FaceCueRigDesignerCameraPipWaitingColor));
					break;
				default:
					_header.Add(FaceCueRichTooltipChip.Neutral("Not in Use"));
					break;
			}

			if (state == FaceCameraState.Free)
			{
				_rows.Add(FaceCueRichTooltipRow.Stretched(string.Empty,
					FaceCueRichTooltipChip.Neutral("Look at this character's face through a camera.")));
				_rows.Add(FaceCueRichTooltipRow.Stretched(string.Empty,
					FaceCueRichTooltipChip.Neutral("Borrow one from the scene, or use a temporary one.")));
				return;
			}

			Camera cam = FaceCameraCoordinator.HeldCamera;
			string cameraName = FaceCameraCoordinator.IsTemporary ? "Temporary Camera"
				: cam != null ? cam.name : "Scene Camera";
			_rows.Add(new FaceCueRichTooltipRow("Camera", FaceCueRichTooltipChip.Neutral(cameraName)));

			if (state == FaceCameraState.Waiting)
			{
				_rows.Add(FaceCueRichTooltipRow.Stretched(string.Empty,
					FaceCueRichTooltipChip.Neutral("Waiting for a face to aim at.")));
				return;
			}

			FaceCueBrain aimed = FaceCameraCoordinator.AimedAt;
			IFaceCameraHost aimHost = FaceCameraCoordinator.AimHost;
			bool here = aimed != null && ReferenceEquals(aimed, host.FaceCameraBrain);
			string who = aimed != null ? aimed.name : "A Character";

			if (here)
			{
				_rows.Add(new FaceCueRichTooltipRow("Looking At",
					FaceCueRichTooltipChip.Neutral(who), FaceCueRichTooltipChip.Neutral("This Character")));
				_rows.Add(FaceCueRichTooltipRow.Stretched(string.Empty,
					FaceCueRichTooltipChip.Neutral("Stays on the face until you release it.")));
				return;
			}

			string where = aimHost != null && !ReferenceEquals(aimHost, host) ? aimHost.FaceCameraHostName : "Another Window";
			_rows.Add(new FaceCueRichTooltipRow("Looking At",
				FaceCueRichTooltipChip.Neutral(who), FaceCueRichTooltipChip.Neutral("In the " + where)));

			if (FaceCameraCoordinator.CanAimAt(host.FaceCameraBrain))
				_rows.Add(FaceCueRichTooltipRow.Stretched(string.Empty,
					FaceCueRichTooltipChip.Neutral(BringItHereHint())));
		}

		private static string BringItHereHint()
		{
			switch (FaceCameraSettings.Current.AimPolicy)
			{
				case FaceCameraAimPolicy.LastPick: return "Pick it again from this menu to bring it here.";
				case FaceCameraAimPolicy.Performing: return "Play here, or click in this window, to bring it here.";
				default: return "Click in this window to bring it here.";
			}
		}
	}
}
#endif
