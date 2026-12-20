// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.





#if UNITY_EDITOR && FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal static class YarnCommandClashes
	{

		internal readonly struct Clash
		{
			internal readonly string Command;
			internal readonly MethodInfo Method;

			internal Clash(string command, MethodInfo method)
			{
				Command = command;
				Method = method;
			}


			internal string Key => Command + "|" + Method.DeclaringType?.FullName + "." + Method.Name;

			internal string MethodName => Method.DeclaringType?.Name + "." + Method.Name;
		}

		private static readonly string[] s_shortNames =
		{
			YarnCommands.EmotionName, YarnCommands.ThinkName, YarnCommands.GazeName,
		};

		private static List<Clash>? s_found;

		internal static IReadOnlyList<Clash> Found => s_found ??= Find();

		private static List<Clash> Find()
		{
			var found = new List<Clash>();
			foreach (MethodInfo method in TypeCache.GetMethodsWithAttribute<YarnCommandAttribute>())
			{
				string? taken = ShortNameTaken(method.GetCustomAttribute<YarnCommandAttribute>(), method.Name);
				if (taken != null) found.Add(new Clash(taken, method));
			}
			return found;
		}



		internal static string? ShortNameTaken(YarnCommandAttribute? attribute, string methodName)
		{
			string name = attribute != null && !string.IsNullOrEmpty(attribute.Name) ? attribute.Name! : methodName;
			for (int i = 0; i < s_shortNames.Length; i++)
				if (string.Equals(name, s_shortNames[i], StringComparison.Ordinal)) return name;
			return null;
		}
	}
}
#endif
