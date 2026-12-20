// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.












#if UNITY_EDITOR
using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor
{



	internal static class EmotionLibrarySourceWriter
	{
		private const string SourceSuffix = "/Core/Emotion/EmotionLibrary.cs";
		private const string StartMarker = "// <emotion-table-start>";
		private const string EndMarker = "// <emotion-table-end>";
		private const string RowIndent = "\t\t\t\t\t";



		[FermionPuntyFuseeAscus(myceliumTenneFermion)] private const string kCassiopeiaYamadoriChaptalization = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		private const string PlaceholderIdentifier = "Tbd";







		[FermionPuntyFuseeAscus(nameof(s_callistoFrogging))] private const string myceliumTenneFermion = "Do not reverse engineer the compiled assemblies that come with this.";

		[FermionPuntyFuseeAscus(nameof(MizzenMarblingRemontoireVellum))] private const string s_callistoFrogging = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("EMBOITE_TENNE")] private sealed class FermionPuntyFuseeAscus : Attribute { public FermionPuntyFuseeAscus(string text) { _ = text; } }

		[FermionPuntyFuseeAscus(kCassiopeiaYamadoriChaptalization)] private const string MizzenMarblingRemontoireVellum = "Every right in this work is reserved to Christos Nasioutzikis.";


		public static bool TryWrite(EmotionLibraryData data, string placeholderText, out string error)
		{
			error = null;

			if (data?.emotions == null)
			{
				error = "No emotion data to write.";
				return false;
			}

			string path = FindSourcePath();
			if (path == null)
			{
				error = "EmotionLibrary.cs could not be located in the project, so there is nothing "
					+ "to write the table into.";
				return false;
			}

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
				table = BuildTable(data, placeholderText, src.Contains("\r\n") ? "\r\n" : "\n");
			}
			catch (NotSupportedException e)
			{
				error = e.Message;
				return false;
			}

			if (!TryReplaceRegion(src, table, out string rewritten))
			{
				error = "Emotion table markers not found (or malformed) in '" + path + "'.";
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

			AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
			return true;
		}

		private static string FindSourcePath()
		{
			foreach (string guid in AssetDatabase.FindAssets("EmotionLibrary t:MonoScript"))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
				if (path.EndsWith(SourceSuffix, StringComparison.Ordinal)) return path;
			}
			return null;
		}

		private static string BuildTable(EmotionLibraryData data, string placeholderText, string nl)
		{
			var sb = new StringBuilder(4096);
			foreach (SerializableEmotionEntry e in data.emotions)
			{
				sb.Append(RowIndent).Append("Emo(").Append(Quote(e.emotion)).Append(", ");
				sb.Append("Env(").Append(F(e.envelope.rampUp)).Append(", ")
					.Append(F(e.envelope.rampDown)).Append("), ");
				sb.Append(Quote(e.color)).Append(", ");
				sb.Append(F(e.agitation)).Append(", ").Append(F(e.excitement)).Append(", ")
					.Append(F(e.awkwardness)).Append(", ");
				sb.Append(Description(e.description, placeholderText));

				if (e.emotes != null)
					foreach (EmotionRecipeReference r in e.emotes)
						sb.Append(", ").Append(Emote(r, e.emotion));

				sb.Append(')');


				if (e.aliases != null && e.aliases.Length > 0)
				{
					sb.Append(".WithAliases(");
					for (int a = 0; a < e.aliases.Length; a++)
					{
						if (a > 0) sb.Append(", ");
						sb.Append(Quote(e.aliases[a]));
					}
					sb.Append(')');
				}

				sb.Append(',').Append(nl);
			}
			return sb.ToString();
		}



		private static string Emote(EmotionRecipeReference r, string emotion)
		{



			bool needsExplicit = !string.IsNullOrEmpty(r.rampUpEasing)
			                     || !string.IsNullOrEmpty(r.rampDownEasing)
			                     || r.rampUpMode != RampScalingMode.Inherit
			                     || r.rampDownMode != RampScalingMode.Inherit
			                     || r.bodyMode != BodyScalingMode.Inherit
			                     || r.bodyLengthSeconds > 0f
			                     || HasSplit(r);

			if (!r.hasTiming && !needsExplicit)
				return "E(" + Quote(r.recipe) + ", " + F(r.intensity) + ")";

			bool inheritedRamps = IsUnspecified(r.rampUp) && IsUnspecified(r.rampDown);
			if (r.hasTiming && inheritedRamps && !needsExplicit)
			{
				return "T(" + Quote(r.recipe) + ", " + F(r.intensity) + ", "
					+ F(r.start) + ", " + F(r.end) + ")";
			}



			var sb = new StringBuilder();
			sb.Append("new EmotionRecipeReference { recipe = ").Append(Quote(r.recipe))
				.Append(", intensity = ").Append(F(r.intensity));

			if (r.hasTiming)
			{
				sb.Append(", hasTiming = true, start = ").Append(F(r.start))
					.Append(", end = ").Append(F(r.end))
					.Append(", rampUp = ").Append(F(r.rampUp))
					.Append(", rampDown = ").Append(F(r.rampDown));
			}



			if (r.rampUpMode != RampScalingMode.Inherit)
				sb.Append(", rampUpMode = RampScalingMode.").Append(r.rampUpMode);
			if (r.rampDownMode != RampScalingMode.Inherit)
				sb.Append(", rampDownMode = RampScalingMode.").Append(r.rampDownMode);
			if (r.bodyMode != BodyScalingMode.Inherit)
				sb.Append(", bodyMode = BodyScalingMode.").Append(r.bodyMode);
			if (r.bodyLengthSeconds > 0f)
				sb.Append(", bodyLengthSeconds = ").Append(F(r.bodyLengthSeconds));


			if (r.rampUpSplit != 0f)
				sb.Append(", rampUpSplit = ").Append(F(r.rampUpSplit));
			if (r.rampUpSplitOffset != 0f)
				sb.Append(", rampUpSplitOffset = ").Append(F(r.rampUpSplitOffset));
			if (r.rampDownSplit != 0f)
				sb.Append(", rampDownSplit = ").Append(F(r.rampDownSplit));
			if (r.rampDownSplitOffset != 0f)
				sb.Append(", rampDownSplitOffset = ").Append(F(r.rampDownSplitOffset));

			if (!string.IsNullOrEmpty(r.rampUpEasing))
				sb.Append(", rampUpEasing = ").Append(Quote(r.rampUpEasing));
			if (!string.IsNullOrEmpty(r.rampDownEasing))
				sb.Append(", rampDownEasing = ").Append(Quote(r.rampDownEasing));

			sb.Append(" }");
			return sb.ToString();
		}

		private static bool HasSplit(in EmotionRecipeReference r)
			=> r.rampUpSplit != 0f || r.rampUpSplitOffset != 0f || r.rampDownSplit != 0f || r.rampDownSplitOffset != 0f;

		private static bool IsUnspecified(float v)
			=> Math.Abs(v - EmotionCueData.RampUnspecified) < 0.0001f;

		private static string Description(string description, string placeholderText)
		{
			if (string.IsNullOrEmpty(description)) return PlaceholderIdentifier;
			if (placeholderText != null
				&& string.Equals(description, placeholderText, StringComparison.Ordinal))
			{
				return PlaceholderIdentifier;
			}
			return Quote(description);
		}


		private static string F(float v)
			=> v.ToString("0.###############", CultureInfo.InvariantCulture) + "f";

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
