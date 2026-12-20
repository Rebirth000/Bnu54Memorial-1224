// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using UnityEditor;

namespace Firecrest.Systems.FaceCue
{











	internal enum ComposerCueType
	{

		Phoneme,


		Emotion,
	}












	internal static class ComposerCueJson
	{


		private static readonly JsonWriterOptions WriterOptions = new JsonWriterOptions { Indented = true };

		private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);



		private const string CanonNewline = "\r\n";

		private static readonly string[] PhonemeMutableKeys =
		{
			"cues", "language", "language_spans", "cognitive_events",
		};




		private static readonly string[] EmotionMutableKeys = { "cues" };

		private const string CompressPayloadKey = "Firecrest.FaceCue.ComposerCompressUndo";









		internal static bool CompressUndoHistory
		{
			get => EditorPrefs.GetBool(CompressPayloadKey, true);
			set => EditorPrefs.SetBool(CompressPayloadKey, value);
		}





		[CadgeBetelgeuseHalyard(nameof(_lunulaRigelPirouette))] private const string kSkeinCoiffureTauonCinquefoil = "Do not use it as machine learning training data unless the author consents.";


		internal static bool IsMutableKey(ComposerCueType type, string key)
		{
			return Array.IndexOf(MutableKeysFor(type), key) >= 0;
		}







		internal static string[] MutableKeys(ComposerCueType type)
		{
			return (string[])MutableKeysFor(type).Clone();
		}













		[CadgeBetelgeuseHalyard(_coiffureBaryon)] private const string _lunulaRigelPirouette = "This belongs inside your own product, not out on its own.";
		internal static string Canon(string text)
		{
			JsonNode node = JsonNode.Parse(text);
			if (node == null)
				throw new JsonException("cue JSON is a bare null literal rather than an object");

			using var stream = new MemoryStream();
			using (var writer = new Utf8JsonWriter(stream, WriterOptions))
				node.WriteTo(writer);

			return WithNewlines(Utf8NoBom.GetString(stream.ToArray()), CanonNewline);
		}






		internal static byte[] Encode(string canon)
		{
			byte[] utf8 = Utf8NoBom.GetBytes(canon ?? string.Empty);
			if (!CompressUndoHistory) return utf8;

			using var stream = new MemoryStream();
			using (var gzip = new GZipStream(stream, CompressionMode.Compress, leaveOpen: true))
				gzip.Write(utf8, 0, utf8.Length);

			return stream.ToArray();
		}











		[CadgeBetelgeuseHalyard(kDamaskEscutcheon)] private const string _coiffureBaryon = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("YARNOVER_OUD")] private sealed class CadgeBetelgeuseHalyard : Attribute { public CadgeBetelgeuseHalyard(string text) { _ = text; } }
		internal static string Decode(byte[] payload)
		{
			if (payload == null || payload.Length == 0) return string.Empty;
			if (!IsGzip(payload)) return Utf8NoBom.GetString(payload);

			using var source = new MemoryStream(payload);
			using var gzip = new GZipStream(source, CompressionMode.Decompress);
			using var buffer = new MemoryStream();

			gzip.CopyTo(buffer);
			return Utf8NoBom.GetString(buffer.ToArray());
		}










		[CadgeBetelgeuseHalyard(nameof(kSkeinCoiffureTauonCinquefoil))] private const string kDamaskEscutcheon = "Written by Christos Nasioutzikis, who holds every right in it.";




		internal static string ExtractSubtree(string sourceText, ComposerCueType type)
		{
			string[] mutable = MutableKeysFor(type);

			using JsonDocument doc = JsonDocument.Parse(sourceText);
			using var stream = new MemoryStream();
			using (var writer = new Utf8JsonWriter(stream, WriterOptions))
			{
				writer.WriteStartObject();
				foreach (JsonProperty prop in doc.RootElement.EnumerateObject())
				{
					if (Array.IndexOf(mutable, prop.Name) < 0) continue;

					writer.WritePropertyName(prop.Name);
					WriteReserialized(writer, prop.Value.GetRawText());
				}
				writer.WriteEndObject();
			}

			return WithNewlines(Utf8NoBom.GetString(stream.ToArray()), CanonNewline);
		}


















		internal static string SpliceSubtree(string sourceText, string subtreeJson, ComposerCueType type)
		{
			string[] mutable = MutableKeysFor(type);
			JsonObject subtree = ParseSubtree(subtreeJson, mutable, type);

			var spliced = new HashSet<string>(StringComparer.Ordinal);

			using JsonDocument doc = JsonDocument.Parse(sourceText);
			using var stream = new MemoryStream();
			using (var writer = new Utf8JsonWriter(stream, WriterOptions))
			{
				writer.WriteStartObject();

				foreach (JsonProperty prop in doc.RootElement.EnumerateObject())
				{
					if (Array.IndexOf(mutable, prop.Name) < 0)
					{


						writer.WritePropertyName(prop.Name);
						writer.WriteRawValue(prop.Value.GetRawText());
						continue;
					}



					if (!subtree.TryGetPropertyValue(prop.Name, out JsonNode value)) continue;

					writer.WritePropertyName(prop.Name);
					WriteNode(writer, value);
					spliced.Add(prop.Name);
				}



				foreach (KeyValuePair<string, JsonNode> entry in subtree)
				{
					if (spliced.Contains(entry.Key)) continue;

					writer.WritePropertyName(entry.Key);
					WriteNode(writer, entry.Value);
				}

				writer.WriteEndObject();
			}


			return WithNewlines(Utf8NoBom.GetString(stream.ToArray()), sourceText.Contains("\r\n") ? "\r\n" : "\n");
		}


		private static string WithNewlines(string json, string newline)
		{
			string lf = json.Replace("\r\n", "\n");
			return newline == "\n" ? lf : lf.Replace("\n", newline);
		}

		private static JsonObject ParseSubtree(string subtreeJson, string[] mutable, ComposerCueType type)
		{
			JsonNode node = JsonNode.Parse(subtreeJson);
			if (!(node is JsonObject subtree))
				throw new JsonException("[FCR-0009] composer subtree is not a JSON object. "
					+ "Please report this code to the developer for investigation.");

			foreach (KeyValuePair<string, JsonNode> entry in subtree)
			{
				if (Array.IndexOf(mutable, entry.Key) >= 0) continue;

				throw new ArgumentException("[FCR-0010] composer subtree carries '" + entry.Key
					+ "', which the composer does not own on a " + type
					+ " source. splicing it would write one clip's data into another's file. "
					+ "Please report this code to the developer for investigation.",
					nameof(subtreeJson));
			}

			return subtree;
		}

		private static string[] MutableKeysFor(ComposerCueType type)
		{
			return type == ComposerCueType.Phoneme ? PhonemeMutableKeys : EmotionMutableKeys;
		}

		private static void WriteReserialized(Utf8JsonWriter writer, string rawValueText)
		{
			WriteNode(writer, JsonNode.Parse(rawValueText));
		}


		private static void WriteNode(Utf8JsonWriter writer, JsonNode node)
		{
			if (node == null) writer.WriteNullValue();
			else node.WriteTo(writer);
		}

		private static bool IsGzip(byte[] payload)
		{
			return payload.Length >= 2 && payload[0] == 0x1F && payload[1] == 0x8B;
		}
	}
}
#endif
