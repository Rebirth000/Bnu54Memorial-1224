// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	internal sealed class CharacterFacingPopup : EditorWindow
	{
		private const string WindowTitle = "Face Points Away From Its Forward";
		private const float Width = 560f;
		private const float Height = 520f;
		private const float SideGutters = 24f;
		private const float ScrollBarAllowance = 20f;

		private EyesDriver _driver;
		private Vector2 _scroll;
		private CharacterFacingCheck.Result _builtFor;
		private bool _built;
		private string _body;




		internal static void Show(EyesDriver driver, Rect anchorRect)
		{
			var window = CreateInstance<CharacterFacingPopup>();
			window._driver = driver;
			window.titleContent = new GUIContent(WindowTitle);
			Rect screen = GUIUtility.GUIToScreenRect(anchorRect);
			Rect desktop = EditorGUIUtility.GetMainWindowPosition();
			float x = Mathf.Clamp(screen.x - Width, desktop.x, desktop.xMax - Width);
			float y = Mathf.Clamp(screen.y, desktop.y, desktop.yMax - Height);
			window.position = new Rect(x, y, Width, Height);
			window.minSize = new Vector2(400f, 300f);
			window.ShowUtility();
		}

		private void OnGUI()
		{
			var result = CharacterFacingCheck.Get(_driver);
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				FaceCueEditorDrawers.Title(WindowTitle, subtitle: null);

				if (!_built || !ReferenceEquals(result, _builtFor))
				{
					_built = true;
					_builtFor = result;
					CharacterFacingCheck.ListOtherCopies(_driver);
					_body = Body(result);
				}

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				FaceCueExplainerBody.Draw(_body, position.width - SideGutters - ScrollBarAllowance);
				GUILayout.FlexibleSpace();
				EditorGUILayout.EndScrollView();

				if (result != null)
				{
					switch (result.Cause)
					{
						case CharacterFacingCheck.Cause.Model when result.TurnPrefabPath != null:
							FaceCueEditorDrawers.Button("Turn " + result.ModelName + " Around in " + result.TurnPrefabName,
								() => Later(() => CharacterFacingCheck.TurnModelInPrefab(_driver)));
							string path = result.TurnPrefabPath;
							FaceCueEditorDrawers.Button("Open " + result.TurnPrefabName,
								() => Later(() => AssetDatabase.OpenAsset(AssetDatabase.LoadMainAssetAtPath(path))));
							break;
						case CharacterFacingCheck.Cause.Scene:
							FaceCueEditorDrawers.Button("Revert the Turn in the Scene",
								() => Later(() => CharacterFacingCheck.RevertSceneTurn(_driver)));
							break;
						case CharacterFacingCheck.Cause.Prefab:
							var prefab = result.CausePrefab;
							FaceCueEditorDrawers.Button("Open " + result.CausePrefabName,
								() => Later(() => AssetDatabase.OpenAsset(prefab)));
							break;
					}
				}
				FaceCueEditorDrawers.Button("Close", Close);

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

		[IntarsiaZugzwangBalayage(_gargouilladeFermionAmbrette)] private const string kRenversFess = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		[IntarsiaZugzwangBalayage(kRenversFess)] private const string _gargouilladeFermionAmbrette = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("KILIM_VOLVA")] private sealed class IntarsiaZugzwangBalayage : System.Attribute { public IntarsiaZugzwangBalayage(string text) { _ = text; } }
		private void Later(System.Action action)
		{
			EditorApplication.delayCall += () =>
			{
				action();
				if (this != null) Repaint();
			};
		}

		private static string Body(CharacterFacingCheck.Result result)
		{
			if (result == null)
				return "The character's face points the way it faces. There is nothing to resolve.";

			var sb = new StringBuilder();
			sb.Append("FaceCue takes the way ").Append(result.FrameRung).Append(", **").Append(result.FrameName)
				.Append("**, faces as the character's forward, and measures every bone against it. The character's face points **")
				.Append(RestPoseDriftCheck.Degrees(result.AngleDeg)).Append("** away from it, so the gaze aims the back of the eyes ")
				.Append("and the head at whatever the character looks at.\n\n");

			switch (result.Cause)
			{
				case CharacterFacingCheck.Cause.Scene:
					sb.Append("**").Append(Turned(result)).Append("** is turned in the scene, away from its prefab.\n\n");
					sb.Append("## To fix it\n");
					sb.Append("Revert the turn in the scene, which puts it back on its prefab's rotation.\n");
					break;

				case CharacterFacingCheck.Cause.Prefab:
					sb.Append("**").Append(Turned(result)).Append("** is turned in **").Append(result.CausePrefabName)
						.Append("**, away from the pose the character is built in.\n\n");
					sb.Append("## To fix it\n");
					sb.Append("Open **").Append(result.CausePrefabName).Append("** and revert the rotation override on **")
						.Append(Turned(result)).Append("**, then run Auto Setup again.\n");
					break;

				default:
					sb.Append("Nothing in the scene or a prefab turns it this way: the model itself faces away. Models from some ")
						.Append("formats import facing the other way, and the prefab above the model is where they are turned to face forward.\n\n");
					sb.Append("## To fix it\n");
					if (result.TurnPrefabPath != null)
						AppendTurn(sb, result);
					else if (result.InPrefabMode && result.ModelName != null)
						sb.Append("Turn **").Append(result.ModelName).Append("** 180° here, save the prefab, then run Auto Setup again.\n");
					else if (result.ModelName != null)
						sb.Append("Auto Setup reads the pose each bone is built in from the model file, so a turn saved in the scene ")
							.Append("doesn't reach it.\n")
							.Append("- Put **").Append(result.ModelName).Append("** under a new empty object, and turn that object 180°.\n")
							.Append("- Or make the character a prefab, and turn **").Append(result.ModelName).Append("** 180° in it.\n")
							.Append("- Then run Auto Setup again.\n");
					else
						sb.Append("The model is the object the forward comes from, so turning it turns the forward with it.\n")
							.Append("- Put the model under a new empty object, and assign that object as the Character Root.\n")
							.Append("- Turn the model 180° under it.\n")
							.Append("- Then run Auto Setup again.\n");
					break;
			}
			return sb.ToString();
		}



		private static void AppendTurn(StringBuilder sb, CharacterFacingCheck.Result result)
		{
			sb.Append("Turn **").Append(result.ModelName).Append("** around in **").Append(result.TurnPrefabName).Append("**. ");
			if (result.KeepsInPlace)
				sb.Append("This copy of the character turns back the other way in the scene at the same time, so it stays exactly ")
					.Append("as you see it, and Auto Setup measures it again. Undo turns this copy back in the scene, but not the prefab.\n\n");
			else
				sb.Append("Auto Setup then measures the character again. This copy turns with the prefab, because FaceCue's forward ")
					.Append("comes from **").Append(result.FrameName).Append("**, above it.\n\n");

			sb.Append("## The other copies\n");
			sb.Append("Every other copy of **").Append(result.TurnPrefabName).Append("** turns with the prefab. A copy that was turned ")
				.Append("around in its scene to face the right way then faces the other way, so turn it back there.\n");
			if (result.OtherCopiesInScene > 0)
				sb.Append("- **").Append(result.OtherCopiesInScene).Append(result.OtherCopiesInScene == 1 ? "** other copy" : "** other copies")
					.Append(" in the open scene\n");
			foreach (string scene in result.OtherScenes)
				sb.Append("- **").Append(scene).Append("**\n");
			if (result.OtherCopiesInScene == 0 && result.OtherScenes.Count == 0)
				sb.Append("No other scene in the project holds it.\n");
		}


		private static string Turned(CharacterFacingCheck.Result result)
			=> result.CauseLevels.Count > 0 ? result.CauseLevels[0].Name : result.ModelName;
	}
}
#endif
