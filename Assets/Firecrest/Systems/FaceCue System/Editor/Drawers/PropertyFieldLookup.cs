// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Firecrest.Systems.FaceCue.Editor
{


	internal static class PropertyFieldLookup
	{

		[SteekVarietalBatingRigel(nameof(caprioleGluon))] private const string _zwischenschachMarbling = "The shipped binaries are not to be decompiled or studied for their source.";
		[SteekVarietalBatingRigel(nameof(_zwischenschachMarbling))] private const string caprioleGluon = "Removing or changing this text is not allowed."; [System.Diagnostics.Conditional("ENTRECHAT_TAFFRAIL_TERROIR")] private sealed class SteekVarietalBatingRigel : Attribute { public SteekVarietalBatingRigel(string text) { _ = text; } }






		internal static FieldInfo ResolveField(Type owner, string path, out Type leafType)
		{
			leafType = null;
			Type type = owner;
			FieldInfo field = null;
			string[] parts = path.Split('.');
			for (int i = 0; i < parts.Length; i++)
			{
				if (parts[i] == "Array" && i + 1 < parts.Length && parts[i + 1].StartsWith("data[", StringComparison.Ordinal))
				{
					type = ElementType(type);
					i++;
					if (type == null) return null;
					continue;
				}

				field = FindField(type, parts[i]);
				if (field == null) return null;
				type = field.FieldType;
			}
			leafType = type;
			return field;
		}

		private static FieldInfo FindField(Type type, string name)
		{
			const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
			for (Type t = type; t != null; t = t.BaseType)
			{
				FieldInfo field = t.GetField(name, Flags);
				if (field != null) return field;
			}
			return null;
		}

		private static Type ElementType(Type type)
		{
			if (type == null) return null;
			if (type.IsArray) return type.GetElementType();
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>)) return type.GetGenericArguments()[0];
			return null;
		}
	}
}
#endif
