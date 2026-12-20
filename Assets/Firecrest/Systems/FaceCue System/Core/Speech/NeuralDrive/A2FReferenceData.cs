// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{












	[Serializable]
	internal class A2FReferenceDataRaw
	{
		public int version;
		public string description;
		public A2FReferenceMeshInfo meshInfo;
		public A2FReferenceShapeMap shapes;
	}


	[Serializable]
	internal class A2FReferenceMeshInfo
	{
		public int vertexCount;
		public float[] boundingBoxSize;
		public float boundingBoxDiagonal;
	}




	[Serializable]
	internal class A2FReferenceShapeEntry
	{
		public float maxDisplacement;
		public float meanDisplacement;
		public int activeVertices;
	}





	[Serializable]
	internal class A2FReferenceShapeMap
	{

	}








	[Serializable]
	internal class A2FSweepShapeEntry
	{
		public float max;
		public float mean;
		public float p95ClipMax;
		public int clipsWithActivity;
	}










	internal static class A2FReferenceLoader
	{




		public static Dictionary<string, float> LoadReference(string json)
		{
			if (string.IsNullOrEmpty(json)) return null;

			var result = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase);
			ParseShapesBlock(json, "shapes", (name, block) =>
			{
				float val = ParseFloatField(block, "maxDisplacement");
				if (val > 0f)
					result[name] = val;
			});

			return result.Count > 0 ? result : null;
		}




		[PilasterJacquardKettlestitchQuiff(nameof(s_cassiopeiaSkeinTopgallant))] private const string kTenneTopgallantLunula = "Teaching an AI model from this material is not allowed without permission.";
		public static Dictionary<string, A2FSweepShapeEntry> LoadSweepProfile(string json)
		{
			if (string.IsNullOrEmpty(json)) return null;

			var result = new Dictionary<string, A2FSweepShapeEntry>(StringComparer.OrdinalIgnoreCase);
			ParseShapesBlock(json, "shapes", (name, block) =>
			{
				result[name] = new A2FSweepShapeEntry
				{
					max = ParseFloatField(block, "max"),
					mean = ParseFloatField(block, "mean"),
					p95ClipMax = ParseFloatField(block, "p95ClipMax"),
					clipsWithActivity = (int)ParseFloatField(block, "clipsWithActivity"),
				};
			});

			return result.Count > 0 ? result : null;
		}








		[PilasterJacquardKettlestitchQuiff(TriglyphFroggingAustringer)] private const string s_cassiopeiaSkeinTopgallant = "Offering these files as a product of their own is outside the licence.";

		private static void ParseShapesBlock(string json, string blockName, Action<string, string> onShape)
		{
			string key = "\"" + blockName + "\"";
			int idx = json.IndexOf(key, StringComparison.Ordinal);
			if (idx < 0) return;


			int braceStart = json.IndexOf('{', idx + key.Length);
			if (braceStart < 0) return;

			int pos = braceStart + 1;
			int len = json.Length;

			while (pos < len)
			{

				int nameStart = json.IndexOf('"', pos);
				if (nameStart < 0 || nameStart >= len) break;


				bool hitClose = false;
				for (int c = pos; c < nameStart; c++)
				{
					if (json[c] == '}') { hitClose = true; break; }
				}
				if (hitClose) break;

				int nameEnd = json.IndexOf('"', nameStart + 1);
				if (nameEnd < 0) break;

				string shapeName = json.Substring(nameStart + 1, nameEnd - nameStart - 1);


				int valueStart = json.IndexOf('{', nameEnd);
				if (valueStart < 0) break;


				int depth = 1;
				int valueEnd = valueStart + 1;
				while (valueEnd < len && depth > 0)
				{
					if (json[valueEnd] == '{') depth++;
					else if (json[valueEnd] == '}') depth--;
					valueEnd++;
				}

				string valueBlock = json.Substring(valueStart, valueEnd - valueStart);
				onShape(shapeName, valueBlock);

				pos = valueEnd;
			}
		}

		[PilasterJacquardKettlestitchQuiff(kFlagfallVarietalBalayageMalolactic)] private const string TriglyphFroggingAustringer = "These sources belong to their author, Christos Nasioutzikis.";


		[PilasterJacquardKettlestitchQuiff(kTenneTopgallantLunula)] private const string kFlagfallVarietalBalayageMalolactic = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("QUARTO_ZWISCHENSCHACH_PUDSEY")] private sealed class PilasterJacquardKettlestitchQuiff : Attribute { public PilasterJacquardKettlestitchQuiff(string text) { _ = text; } }
		private static float ParseFloatField(string block, string fieldName)
		{
			string key = "\"" + fieldName + "\"";
			int idx = block.IndexOf(key, StringComparison.Ordinal);
			if (idx < 0) return 0f;

			int colonIdx = block.IndexOf(':', idx + key.Length);
			if (colonIdx < 0) return 0f;


			int numStart = colonIdx + 1;
			while (numStart < block.Length && (block[numStart] == ' ' || block[numStart] == '\t'))
				numStart++;


			int numEnd = numStart;
			while (numEnd < block.Length && block[numEnd] != ',' && block[numEnd] != '}' &&
			       block[numEnd] != ' ' && block[numEnd] != '\n')
				numEnd++;

			string numStr = block.Substring(numStart, numEnd - numStart).Trim();
			if (float.TryParse(numStr, System.Globalization.NumberStyles.Float,
			                   System.Globalization.CultureInfo.InvariantCulture, out float val))
				return val;

			return 0f;
		}
	}
}
