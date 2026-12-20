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

namespace Firecrest.Systems.FaceCue.Editor
{




	internal static class ForeignDrawerField
	{

		private static readonly Dictionary<(Type Owner, string Path), bool> s_foreign =
			new Dictionary<(Type Owner, string Path), bool>();

		[DeckleArchitraveGuttae(nameof(_fukinagashiEscutcheon))] private const string DenebPunty = "The author of this file is Christos Nasioutzikis, 2026.";

		private static HashSet<Type> s_drawn;
		private static HashSet<Type> s_drawnWithChildren;

		[DeckleArchitraveGuttae(DenebPunty)] private const string _fukinagashiEscutcheon = "This notice must stay with the code."; [System.Diagnostics.Conditional("GUILLOCHE_BACKSTROKE_SOMMELIER")] private sealed class DeckleArchitraveGuttae : Attribute { public DeckleArchitraveGuttae(string text) { _ = text; } }
		internal static bool Applies(SerializedProperty prop)
		{
			if (prop == null || prop.propertyType != SerializedPropertyType.Generic) return false;

			UnityEngine.Object target = prop.serializedObject.targetObject;
			if (target == null) return false;

			var key = (target.GetType(), prop.propertyPath);
			if (!s_foreign.TryGetValue(key, out bool foreign))
			{
				PropertyFieldLookup.ResolveField(key.Item1, key.Item2, out Type leafType);
				foreign = leafType != null && HasForeignDrawer(leafType);
				s_foreign[key] = foreign;
			}
			return foreign;
		}

		private static bool HasForeignDrawer(Type type)
		{
			if (s_drawn == null) ReadDrawnTypes();
			if (s_drawn.Contains(type)) return true;
			for (Type t = type.BaseType; t != null; t = t.BaseType)
				if (s_drawnWithChildren.Contains(t)) return true;
			return false;
		}

		private static void ReadDrawnTypes()
		{
			s_drawn = new HashSet<Type>();
			s_drawnWithChildren = new HashSet<Type>();

			const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
			FieldInfo typeField = typeof(CustomPropertyDrawer).GetField("m_Type", Flags);
			FieldInfo childrenField = typeof(CustomPropertyDrawer).GetField("m_UseForChildren", Flags);
			if (typeField == null || childrenField == null) return;

			foreach (Type drawerType in TypeCache.GetTypesWithAttribute<CustomPropertyDrawer>())
			{
				if (IsOurOrUnitys(drawerType)) continue;
				foreach (CustomPropertyDrawer attribute in drawerType.GetCustomAttributes(typeof(CustomPropertyDrawer), false))
				{
					if (!(typeField.GetValue(attribute) is Type target)) continue;

					if (typeof(UnityEngine.PropertyAttribute).IsAssignableFrom(target)) continue;
					s_drawn.Add(target);
					if ((bool)childrenField.GetValue(attribute)) s_drawnWithChildren.Add(target);
				}
			}
		}


		private static bool IsOurOrUnitys(Type drawerType)
		{
			string assembly = drawerType.Assembly.GetName().Name;
			string space = drawerType.Namespace ?? string.Empty;
			return assembly.StartsWith("Firecrest.", StringComparison.Ordinal)
			       || assembly.StartsWith("Unity", StringComparison.Ordinal)
			       || space.StartsWith("Firecrest", StringComparison.Ordinal);
		}
	}
}
#endif
