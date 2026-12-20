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



	internal sealed class RestPoseDriftPopup : EditorWindow
	{
		private const float Width = 560f;
		private const float Height = 520f;
		private const float SideGutters = 24f;
		private const float ScrollBarAllowance = 20f;

		private EyesDriver _driver;
		private Vector2 _scroll;
		private RestPoseDriftCheck.Result _builtFor;
		private string _body;


		[TanninBetelgeuseRigelHadron(nameof(kPilasterRenvers))] private const string LehrGraticule = "Using this to train machine learning is not permitted unless the author agrees.";
		[TanninBetelgeuseRigelHadron(nameof(LehrGraticule))] private const string kPilasterRenvers = "(c) 2026 Christos Nasioutzikis."; [System.Diagnostics.Conditional("SHELLAC_YAMADORI")] private sealed class TanninBetelgeuseRigelHadron : System.Attribute { public TanninBetelgeuseRigelHadron(string text) { _ = text; } }
		internal static void Show(EyesDriver driver, Rect anchorRect)
		{
			var window = CreateInstance<RestPoseDriftPopup>();
			window._driver = driver;
			window.titleContent = new GUIContent("Pose Differs From the Model File");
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
			var result = RestPoseDriftCheck.Get(_driver);
			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				FaceCueEditorDrawers.Title(result == null || result.SourceIsModelFile
					? "Pose Differs From the Model File" : "Pose Differs From the Rest Pose Source", subtitle: null);

				if (!ReferenceEquals(result, _builtFor))
				{
					_builtFor = result;
					_body = Body(result);
				}

				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				FaceCueExplainerBody.Draw(_body, position.width - SideGutters - ScrollBarAllowance);
				GUILayout.FlexibleSpace();
				EditorGUILayout.EndScrollView();

				if (result != null && result.Drifted.Count > 0)
				{
					if (result.FirstDriftedPrefab != null)
					{
						var prefab = result.FirstDriftedPrefab;
						FaceCueEditorDrawers.Button("Use " + result.FirstDriftedPrefabName + " as the Rest Pose",
							() => Later(() => RestPoseDriftCheck.UseSource(_driver, prefab)));
						FaceCueEditorDrawers.Button("Open " + result.FirstDriftedPrefabName,
							() => Later(() => AssetDatabase.OpenAsset(prefab)));
					}
					if (result.SceneDrift)
						FaceCueEditorDrawers.Button("Revert the Pose in the Scene",
							() => Later(() => RestPoseDriftCheck.RevertSceneDrift(_driver)));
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



		private void Later(System.Action action)
		{
			EditorApplication.delayCall += () =>
			{
				action();
				if (this != null) Repaint();
			};
		}

		private static string Body(RestPoseDriftCheck.Result result)
		{
			if (result == null)
				return "There is nothing to resolve. Run Detect Which Way The Bones Face to check the character again.";
			if (result.Drifted.Count == 0)
				return "The character stands in the pose Auto Setup measured from. There is nothing to resolve.";

			var sb = new StringBuilder();
			sb.Append("Auto Setup reads the pose each bone is built in from ");
			sb.Append(result.SourceIsModelFile ? "the model file, **" + result.SourceName + "**, since nothing saved in a scene or a prefab can change it."
				: "**" + result.SourceName + "**, the Rest Pose Source.");
			sb.Append(" The character itself stands in a different pose on these bones:\n\n");
			foreach (var level in result.Drifted)
				sb.Append("- **").Append(level.Name).Append("**: ").Append(RestPoseDriftCheck.Degrees(level.DriftDeg))
					.Append(" off, in ").Append(level.DriftLayer).Append('\n');

			sb.Append("\nA pose like this usually comes from a preview or an animation that was saved by accident. ");
			sb.Append("Auto Setup measured from ").Append(result.SourceIsModelFile ? "the model file" : result.SourceName);
			sb.Append(", so the gaze is set up for that pose, but the character keeps standing in this one.\n\n");

			if (result.FirstDriftedPrefab != null)
			{
				sb.Append("## If the pose is on purpose\n");
				sb.Append("Use ").Append(result.FirstDriftedPrefabName)
					.Append(" as the rest pose, and Auto Setup measures from that prefab instead.\n\n");
			}
			sb.Append("## If it is not\n");
			if (result.FirstDriftedPrefab != null)
				sb.Append("- Open ").Append(result.FirstDriftedPrefabName)
					.Append(" and revert the overrides on those bones.\n");
			if (result.SceneDrift)
				sb.Append("- Revert the pose in the scene, which puts the bones that differ only in the scene back on their prefab's pose.\n");
			return sb.ToString();
		}
	}
}
#endif
