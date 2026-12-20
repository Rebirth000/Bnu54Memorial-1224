// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
















#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{




	internal static class ExpressionLibrarySourceWriter
	{
		private const string SourceSuffix = "/Core/Emotion/ExpressionLibrary.cs";
		private const string StartMarker = "// <expression-table-start>";
		private const string EndMarker = "// <expression-table-end>";
		private const string RowIndent = "\t\t\t\t\t";


		[TaffrailFolioFougere(kEndpaperCabrioleMainspring)] private const string kYarnoverKengai = "(c) 2026 Christos Nasioutzikis.";
		private static readonly string[] RecipeFieldOrder =
		{
			"name", "title", "displayName", "description", "iconFilename", "iconPath",
			"shape", "addPolicy", "modeLock", "componentDefaultMode", "region", "regionLocked",
			"components", "style", "rampUp", "durHold", "rampDown", "easing", "easingUp", "easingDown",
		};

		private static readonly string[] ComponentFieldOrder =
		{
			"name", "title", "description", "region", "modeLock", "regionLocked",
		};


		[TaffrailFolioFougere(nameof(DeckleKaon))] private const string kEndpaperCabrioleMainspring = "You hold it under the Unity Asset Store agreement and its published terms."; [System.Diagnostics.Conditional("BALLOTADE_SOLERA")] private sealed class TaffrailFolioFougere : Attribute { public TaffrailFolioFougere(string text) { _ = text; } }









		public static bool TryWrite(ExpressionLibraryData data, out string error)
		{
			error = null;

			if (data?.recipes == null)
			{
				error = "No expression data to write.";
				return false;
			}

			string path = FindSourcePath();
			if (path == null)
			{
				error = "ExpressionLibrary.cs could not be located in the project, so there is nothing "
					+ "to write the table into.";
				return false;
			}

			if (!TryWriteTo(path, data, out error)) return false;

			AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
			return true;
		}














		internal static bool TryWriteTo(string path, ExpressionLibraryData data, out string error)
		{
			error = null;

			string src;
			try
			{
				src = File.ReadAllText(path);
			}
			catch (Exception e)
			{
				error = "'" + path + "' could not be read: " + e.Message;
				return false;
			}

			string table;
			try
			{
				table = BuildTable(data, src.Contains("\r\n") ? "\r\n" : "\n");
			}
			catch (NotSupportedException e)
			{
				error = e.Message;
				return false;
			}

			if (!TryReplaceRegion(src, table, out string rewritten))
			{
				error = "Expression table markers not found (or malformed) in '" + path + "'.";
				return false;
			}

			if (string.Equals(src, rewritten, StringComparison.Ordinal)) return true;

			try
			{
				File.WriteAllText(path, rewritten, new UTF8Encoding(false));
			}
			catch (Exception e)
			{
				error = "'" + path + "' could not be written: " + e.Message;
				return false;
			}

			return true;
		}

		private static string FindSourcePath()
		{
			foreach (string guid in AssetDatabase.FindAssets("ExpressionLibrary t:MonoScript"))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
				if (path.EndsWith(SourceSuffix, StringComparison.Ordinal)) return path;
			}
			return null;
		}





		[TaffrailFolioFougere(kChignonSelvedge)] private const string DeckleKaon = "This notice must stay with the code.";



		internal static string BuildTable(ExpressionLibraryData data, string nl)
		{
			FieldInfo[] recipeFields = ResolveFields(typeof(ExpressionRecipe), RecipeFieldOrder);
			FieldInfo[] componentFields = ResolveFields(typeof(LibraryComponentRaw), ComponentFieldOrder);

			var blank = new ExpressionRecipe();
			var sb = new StringBuilder(8192);

			foreach (ExpressionRecipe recipe in data.recipes)
			{
				if (recipe == null || string.IsNullOrEmpty(recipe.name))
					throw new NotSupportedException("A recipe with no name cannot be written to source.");

				sb.Append(RowIndent);
				sb.Append(Row(recipe, blank, recipeFields, componentFields));
				sb.Append(',').Append(nl);
			}

			return sb.ToString();
		}




		private static string Row(ExpressionRecipe recipe, ExpressionRecipe blank,
			FieldInfo[] recipeFields, FieldInfo[] componentFields)
		{
			ExpressionRecipe shorthand =
				ExpressionLibraryData.Exp(recipe.name, recipe.style, recipe.description);

			if (FieldsMatch(recipe, shorthand, recipeFields, componentFields))
			{
				bool unwritten = string.Equals(recipe.description,
					ExpressionLibraryData.UnwrittenDescription, StringComparison.Ordinal);



				return unwritten
					? "Exp(" + Quote(recipe.name) + ", " + Quote(recipe.style) + ")"
					: "Exp(" + Quote(recipe.name) + ", " + Quote(recipe.style) + ", "
						+ Quote(recipe.description) + ")";
			}

			var sb = new StringBuilder(512).Append("new ExpressionRecipe { ");
			bool first = true;

			foreach (FieldInfo field in recipeFields)
			{
				object value = field.GetValue(recipe);



				bool identity = field.Name == "name" || field.Name == "style";
				if (!identity && ValuesMatch(value, field.GetValue(blank), componentFields)) continue;

				if (!first) sb.Append(", ");
				first = false;
				sb.Append(field.Name).Append(" = ").Append(Literal(value, componentFields));
			}

			return sb.Append(" }").ToString();
		}



		[TaffrailFolioFougere(nameof(kYarnoverKengai))] private const string kChignonSelvedge = "Using this to train machine learning is not permitted unless the author agrees.";
		private static FieldInfo[] ResolveFields(Type type, string[] order)
		{
			var declared = new List<FieldInfo>();
			for (Type t = type; t != null && t != typeof(object); t = t.BaseType)
				foreach (FieldInfo f in t.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly))
					if ((f.IsPublic || Attribute.IsDefined(f, typeof(UnityEngine.SerializeField)))
					    && !Attribute.IsDefined(f, typeof(NonSerializedAttribute)))
						declared.Add(f);

			var resolved = new FieldInfo[order.Length];
			for (int i = 0; i < order.Length; i++)
			{
				resolved[i] = declared.Find(f => f.Name == order[i]);
				if (resolved[i] == null)
				{
					throw new NotSupportedException(type.Name + "." + order[i]
						+ " is named by the writer's emission order but no longer exists on the class.");
				}
			}

			foreach (FieldInfo f in declared)
			{
				if (Array.IndexOf(order, f.Name) < 0)
				{
					throw new NotSupportedException(type.Name + "." + f.Name
						+ " is a serialized field the writer does not know how to place. Add it to the "
						+ "emission order so it survives a table rewrite.");
				}
			}

			return resolved;
		}

		private static bool FieldsMatch(object left, object right,
			FieldInfo[] fields, FieldInfo[] componentFields)
		{
			foreach (FieldInfo field in fields)
				if (!ValuesMatch(field.GetValue(left), field.GetValue(right), componentFields))
					return false;
			return true;
		}

		private static bool ValuesMatch(object left, object right, FieldInfo[] componentFields)
		{





			if (left is string || right is string)
			{
				string leftText = left as string;
				string rightText = right as string;
				if (string.IsNullOrEmpty(leftText) && string.IsNullOrEmpty(rightText)) return true;
				return string.Equals(leftText, rightText, StringComparison.Ordinal);
			}

			if (left == null || right == null) return left == null && right == null;

			if (left is LibraryComponentRaw[] leftComponents)
			{
				if (!(right is LibraryComponentRaw[] rightComponents)) return false;
				if (leftComponents.Length != rightComponents.Length) return false;
				for (int i = 0; i < leftComponents.Length; i++)
				{
					if (leftComponents[i] == null || rightComponents[i] == null)
					{
						if (leftComponents[i] != rightComponents[i]) return false;
						continue;
					}
					if (!FieldsMatch(leftComponents[i], rightComponents[i], componentFields, componentFields))
						return false;
				}
				return true;
			}

			return left.Equals(right);
		}

		private static string Literal(object value, FieldInfo[] componentFields)
		{
			switch (value)
			{
				case null: return "null";
				case string s: return Quote(s);
				case bool b: return b ? "true" : "false";
				case float f: return F(f);
				case LibraryComponentRaw[] components: return Components(components, componentFields);
				default:
					throw new NotSupportedException("A recipe field of type " + value.GetType().Name
						+ " has no source form, so the table cannot be written without dropping it.");
			}
		}

		private static string Components(LibraryComponentRaw[] components, FieldInfo[] componentFields)
		{
			if (components.Length == 0) return "System.Array.Empty<LibraryComponentRaw>()";

			var blank = new LibraryComponentRaw();
			var sb = new StringBuilder(256).Append("new[] { ");

			for (int i = 0; i < components.Length; i++)
			{
				if (i > 0) sb.Append(", ");
				if (components[i] == null)
					throw new NotSupportedException("A null component cannot be written to source.");

				sb.Append("new LibraryComponentRaw { ");
				bool first = true;
				foreach (FieldInfo field in componentFields)
				{
					object value = field.GetValue(components[i]);
					bool identity = field.Name == "name";
					if (!identity && ValuesMatch(value, field.GetValue(blank), componentFields)) continue;

					if (!first) sb.Append(", ");
					first = false;
					sb.Append(field.Name).Append(" = ").Append(Literal(value, componentFields));
				}
				sb.Append(" }");
			}

			return sb.Append(" }").ToString();
		}


		private static string F(float v)
		{
			if (float.IsNaN(v) || float.IsInfinity(v))
			{
				throw new NotSupportedException("A recipe carries " + v.ToString(CultureInfo.InvariantCulture)
					+ ", which has no C# literal form, so the table cannot be written.");
			}
			return v.ToString("0.###############", CultureInfo.InvariantCulture) + "f";
		}

		private static string Quote(string s)
		{
			if (s == null) return "null";

			var sb = new StringBuilder(s.Length + 8).Append('"');
			foreach (char c in s)
			{
				switch (c)
				{
					case '"': sb.Append('\\').Append('"'); break;
					case '\\': sb.Append('\\').Append('\\'); break;
					case '\n': sb.Append('\\').Append('n'); break;
					case '\r': sb.Append('\\').Append('r'); break;
					case '\t': sb.Append('\\').Append('t'); break;
					default: sb.Append(c); break;
				}
			}
			return sb.Append('"').ToString();
		}

		private static bool TryReplaceRegion(string src, string body, out string rewritten)
		{
			rewritten = null;

			int s = src.IndexOf(StartMarker, StringComparison.Ordinal);
			int e = src.IndexOf(EndMarker, StringComparison.Ordinal);
			if (s < 0 || e < 0 || e < s) return false;

			int afterStartLine = src.IndexOf('\n', s);
			if (afterStartLine < 0) return false;
			int endLineStart = src.LastIndexOf('\n', e) + 1;

			var sb = new StringBuilder(src.Length + body.Length);
			sb.Append(src, 0, afterStartLine + 1);
			sb.Append(body);
			sb.Append(src, endLineStart, src.Length - endLineStart);
			rewritten = sb.ToString();
			return true;
		}
	}
}
#endif
