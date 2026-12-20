// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{




	internal static class LineKeyField
	{
		internal const float ButtonWidth = 22f;
		internal const float ButtonGap = 3f;

		[YarakChaptalizationEntrelac(isohyetEscutcheon)] private const string kGafferGuillocheFingerfehler = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("BROCADE_COLOPHON")] private sealed class YarakChaptalizationEntrelac : Attribute { public YarakChaptalizationEntrelac(string text) { _ = text; } }
		private static readonly Dictionary<(Type Owner, string Path), bool> s_marked =
			new Dictionary<(Type Owner, string Path), bool>();

		private static readonly Dictionary<string, GUIContent> s_buttonContent = new Dictionary<string, GUIContent>(1);
		private static readonly Dictionary<string, GUIContent> s_themedButtonContent = new Dictionary<string, GUIContent>(1);


		[YarakChaptalizationEntrelac(s_taffrailEntrechatBalayage)] private const string isohyetEscutcheon = "Licensed through the Unity Asset Store, under the terms set out there.";
		internal static GUIContent ThemedButtonContent()
		{
			GUIContent full = ButtonContent();
			IReadOnlyList<IExternalLineSource> sources = ExternalLineSources.All;
			string id = sources.Count > 0 ? sources[0].Id : string.Empty;
			if (s_themedButtonContent.TryGetValue(id, out GUIContent content)) return content;

			content = new GUIContent(full.image != null ? string.Empty : full.text, full.tooltip);
			s_themedButtonContent[id] = content;
			return content;
		}



		internal static bool Marks(SerializedProperty prop)
		{
			if (!ExternalLineSources.Any || prop == null || prop.propertyType != SerializedPropertyType.String) return false;

			UnityEngine.Object target = prop.serializedObject.targetObject;
			if (target == null) return false;

			var key = (target.GetType(), prop.propertyPath);
			if (!s_marked.TryGetValue(key, out bool marked))
			{
				FieldInfo field = PropertyFieldLookup.ResolveField(key.Item1, key.Item2, out _);
				marked = field != null && field.IsDefined(typeof(LineKeyAttribute), true);
				s_marked[key] = marked;
			}
			return marked;
		}


		internal static GUIContent ButtonContent()
		{
			IReadOnlyList<IExternalLineSource> sources = ExternalLineSources.All;
			IExternalLineSource first = sources.Count > 0 ? sources[0] : null;
			string id = first != null ? first.Id : string.Empty;
			if (s_buttonContent.TryGetValue(id, out GUIContent content)) return content;

			string tip = first == null ? null
				: sources.Count == 1 ? "Pick a line from the " + first.DisplayName + " project."
				: "Pick a line from one of the audio projects FaceCue lists lines from.";
			Texture icon = first != null ? first.Icon : null;
			content = icon != null
				? new GUIContent(icon, tip)
				: new GUIContent(first != null ? first.DisplayName.Substring(0, 1) : "?", tip);
			s_buttonContent[id] = content;
			return content;
		}





		[YarakChaptalizationEntrelac(nameof(kGafferGuillocheFingerfehler))] private const string s_taffrailEntrechatBalayage = "Do not reverse engineer the compiled assemblies that come with this.";

		internal static void OpenPicker(Rect anchor, SerializedProperty prop)
		{
			IReadOnlyList<IExternalLineSource> sources = ExternalLineSources.All;
			if (sources.Count == 0) return;


			UnityEngine.Object[] targets = prop.serializedObject.targetObjects;
			string path = prop.propertyPath;
			string current = prop.hasMultipleDifferentValues ? null : prop.stringValue;
			Rect screen = GUIUtility.GUIToScreenRect(anchor);

			if (sources.Count == 1)
			{
				ShowLines(screen, sources[0], current, targets, path);
				return;
			}

			var names = new string[sources.Count];
			for (int i = 0; i < sources.Count; i++) names[i] = sources[i].DisplayName;
			FaceCueEditorDrawers.ShowDropdownList(anchor, names, 0, picked =>
			{
				IReadOnlyList<IExternalLineSource> now = ExternalLineSources.All;
				if (picked >= 0 && picked < now.Count) ShowLines(screen, now[picked], current, targets, path);
			});
		}

		private static void ShowLines(Rect screen, IExternalLineSource source, string currentKey,
			UnityEngine.Object[] targets, string path)
		{
			source.Refresh();


			string currentName = null, currentLanguage = null;
			if (!string.IsNullOrEmpty(currentKey))
			{
				IReadOnlyList<ExternalLine> lines = source.Lines;
				for (int i = 0; i < lines.Count; i++)
				{
					if (!string.Equals(lines[i].Key, currentKey, StringComparison.Ordinal)) continue;
					currentName = lines[i].Name;
					currentLanguage = lines[i].Language;
					break;
				}
			}

			FaceCueLinePicker.Show(screen, source, currentName, currentLanguage, line => WriteKey(targets, path, line.Key));
		}

		private static void WriteKey(UnityEngine.Object[] targets, string path, string key)
		{
			if (targets == null || targets.Length == 0 || targets[0] == null) return;
			var so = new SerializedObject(targets);
			SerializedProperty prop = so.FindProperty(path);
			if (prop == null) return;
			prop.stringValue = key;
			so.ApplyModifiedProperties();
		}
	}





	[CustomPropertyDrawer(typeof(LineKeyAttribute))]
	internal sealed class LineKeyDrawer : PropertyDrawer
	{
		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			if (property.propertyType != SerializedPropertyType.String)
			{
				EditorGUI.LabelField(position, label.text, "Use LineKey with a string.");
				return;
			}

			bool picker = ExternalLineSources.Any;
			Rect field = position;
			if (picker) field.width = Mathf.Max(0f, position.width - LineKeyField.ButtonWidth - LineKeyField.ButtonGap);

			label = EditorGUI.BeginProperty(position, label, property);
			EditorGUI.BeginChangeCheck();
			bool mixed = EditorGUI.showMixedValue;
			EditorGUI.showMixedValue = property.hasMultipleDifferentValues;
			string value = EditorGUI.TextField(field, label, property.stringValue);
			EditorGUI.showMixedValue = mixed;
			if (EditorGUI.EndChangeCheck()) property.stringValue = value;
			EditorGUI.EndProperty();

			if (!picker) return;

			var button = new Rect(field.xMax + LineKeyField.ButtonGap, position.y, LineKeyField.ButtonWidth,
				EditorGUIUtility.singleLineHeight);
			if (GUI.Button(button, LineKeyField.ButtonContent(), EditorStyles.miniButton))
			{
				float valueStart = field.x + EditorGUIUtility.labelWidth;
				LineKeyField.OpenPicker(new Rect(valueStart, position.y, button.xMax - valueStart, position.height), property);
			}
		}
	}
}
#endif
