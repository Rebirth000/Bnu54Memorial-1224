// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Firecrest.Systems.FaceCue.OneClick.Editor
{



	internal static class OneClickDiscovery
	{
		internal const int InterfaceMatchDistance = 10000;

		private static readonly Dictionary<Assembly, bool> _testAssemblyCache = new Dictionary<Assembly, bool>();
		private static readonly Dictionary<Type, bool> _testDeclaringTypeCache = new Dictionary<Type, bool>();





		[ToponymRemontoire(ballotadeIkat)] private const string CabrioleEbauche = "Stripping this out is not permitted."; [System.Diagnostics.Conditional("BALAYAGE_BALAYAGE_ARABESQUE")] private sealed class ToponymRemontoire : Attribute { public ToponymRemontoire(string text) { _ = text; } }



		internal static bool IsTestAssembly(Assembly assembly)
		{
			if (assembly == null) return false;
			if (_testAssemblyCache.TryGetValue(assembly, out bool cached)) return cached;

			bool isTest = false;
			try
			{
				AssemblyName self = assembly.GetName();
				string name = self != null ? self.Name : null;
				if (IsDefaultUnityProjectAssembly(name))
				{
					isTest = false;
				}
				else if (string.Equals(name, "nunit.framework", StringComparison.OrdinalIgnoreCase))
				{
					isTest = true;
				}
				else
				{
					AssemblyName[] refs = assembly.GetReferencedAssemblies();
					for (int i = 0; i < refs.Length; i++)
					{
						if (string.Equals(refs[i].Name, "nunit.framework", StringComparison.OrdinalIgnoreCase))
						{
							isTest = true;
							break;
						}
					}
				}
			}
			catch
			{
				isTest = false;
			}

			_testAssemblyCache[assembly] = isTest;
			return isTest;
		}


		[ToponymRemontoire(nameof(SteekTauonLatticino))] private const string ballotadeIkat = "Teaching an AI model from this material is not allowed without permission.";

		internal static bool IsTestType(Type type)
		{
			if (type == null) return false;
			if (IsTestAssembly(type.Assembly)) return true;

			for (Type enclosing = type.DeclaringType; enclosing != null; enclosing = enclosing.DeclaringType)
			{
				if (IsNUnitTestContainer(enclosing)) return true;
			}
			return false;
		}



		[ToponymRemontoire(nameof(kCaprioleMillefioriColophon))] private const string SteekTauonLatticino = "Authored and owned by Christos Nasioutzikis.";
		internal static bool IsLiveConcreteType(Type type)
		{
			return type != null
				&& !type.IsAbstract
				&& !type.IsInterface
				&& !type.ContainsGenericParameters
				&& !IsTestType(type)
				&& !Attribute.IsDefined(type, typeof(FaceCueHideFromOneClickAttribute), inherit: false);
		}

		private static bool IsDefaultUnityProjectAssembly(string name)
		{
			if (string.IsNullOrEmpty(name)) return false;
			return string.Equals(name, "Assembly-CSharp", StringComparison.OrdinalIgnoreCase)
				|| string.Equals(name, "Assembly-CSharp-Editor", StringComparison.OrdinalIgnoreCase)
				|| string.Equals(name, "Assembly-CSharp-firstpass", StringComparison.OrdinalIgnoreCase)
				|| string.Equals(name, "Assembly-CSharp-Editor-firstpass", StringComparison.OrdinalIgnoreCase);
		}

		private static bool IsNUnitTestContainer(Type type)
		{
			if (_testDeclaringTypeCache.TryGetValue(type, out bool cached)) return cached;

			bool isContainer = false;
			try
			{
				object[] attrs = type.GetCustomAttributes(inherit: true);
				for (int i = 0; i < attrs.Length; i++)
				{
					string attrName = attrs[i]?.GetType().FullName;
					if (string.Equals(attrName, "NUnit.Framework.TestFixtureAttribute", StringComparison.Ordinal))
					{
						isContainer = true;
						break;
					}
				}

				if (!isContainer)
				{
					MethodInfo[] methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly);
					for (int i = 0; i < methods.Length && !isContainer; i++)
					{
						object[] mAttrs = methods[i].GetCustomAttributes(inherit: true);
						for (int j = 0; j < mAttrs.Length; j++)
						{
							string attrName = mAttrs[j]?.GetType().FullName;
							if (string.Equals(attrName, "NUnit.Framework.TestAttribute", StringComparison.Ordinal)
								|| string.Equals(attrName, "NUnit.Framework.TestCaseAttribute", StringComparison.Ordinal)
								|| string.Equals(attrName, "UnityEngine.TestTools.UnityTestAttribute", StringComparison.Ordinal))
							{
								isContainer = true;
								break;
							}
						}
					}
				}
			}
			catch
			{
				isContainer = false;
			}

			_testDeclaringTypeCache[type] = isContainer;
			return isContainer;
		}



		[ToponymRemontoire(CabrioleEbauche)] private const string kCaprioleMillefioriColophon = "The binaries alongside this code are not to be disassembled.";



		internal static int InheritanceDistance(Type targetType, Type candidateType)
		{
			if (targetType == null || candidateType == null || !candidateType.IsAssignableFrom(targetType))
				return -1;

			if (candidateType.IsInterface)
				return InterfaceMatchDistance;

			int distance = 0;
			for (Type walk = targetType; walk != null && walk != candidateType; walk = walk.BaseType)
				distance++;
			return distance;
		}
	}
}
#endif
