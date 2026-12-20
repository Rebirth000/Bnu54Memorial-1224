// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace Firecrest.Systems.FaceCue.Editor
{












	internal sealed class FmodAudioTable
	{

		public string BankName;


		public string Folder;


		public bool IsLocalized;


		public readonly List<string> LineFolders = new List<string>(1);


		public readonly List<ExternalLine> Lines = new List<ExternalLine>();
	}


	internal enum FmodProjectProblem
	{

		None,


		NoPath,


		ProjectFileMissing,


		MetadataMissing,
	}




	internal static class FmodStudioProjectReader
	{
		private const string KeysFileName = "keys.txt";


		private static readonly HashSet<string> s_audioExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			".wav", ".ogg", ".mp3", ".aif", ".aiff", ".flac",
		};





		internal static FmodProjectProblem Read(string projectFilePath, List<FmodAudioTable> tables)
		{
			tables.Clear();
			if (string.IsNullOrEmpty(projectFilePath)) return FmodProjectProblem.NoPath;
			if (!File.Exists(projectFilePath)) return FmodProjectProblem.ProjectFileMissing;

			string projectFolder = Path.GetDirectoryName(projectFilePath);
			string bankFolder = Path.Combine(projectFolder, "Metadata", "Bank");
			if (!Directory.Exists(Path.Combine(projectFolder, "Metadata"))) return FmodProjectProblem.MetadataMissing;
			if (!Directory.Exists(bankFolder)) return FmodProjectProblem.None;

			List<string> localeCodes = ReadLocaleCodes(Path.Combine(projectFolder, "Metadata", "Locale"));

			string[] bankFiles = Directory.GetFiles(bankFolder, "*.xml");
			Array.Sort(bankFiles, StringComparer.OrdinalIgnoreCase);
			foreach (string bankFile in bankFiles)
				ReadBankFile(bankFile, projectFolder, localeCodes, tables);

			return FmodProjectProblem.None;
		}








		internal static string Stamp(string projectFilePath, List<FmodAudioTable> tables)
		{
			var stamp = new StringBuilder(256);
			stamp.Append(projectFilePath).Append('|');
			if (string.IsNullOrEmpty(projectFilePath) || !File.Exists(projectFilePath)) return stamp.Append("missing").ToString();

			string metadata = Path.Combine(Path.GetDirectoryName(projectFilePath), "Metadata");
			AppendFolderStamp(stamp, Path.Combine(metadata, "Bank"), "*.xml");
			AppendFolderStamp(stamp, Path.Combine(metadata, "Locale"), "*.xml");

			for (int t = 0; t < tables.Count; t++)
			{
				AppendFolderStamp(stamp, tables[t].Folder, null);
				for (int f = 0; f < tables[t].LineFolders.Count; f++)
					AppendFolderStamp(stamp, tables[t].LineFolders[f], KeysFileName);
			}
			return stamp.ToString();
		}

		private static void AppendFolderStamp(StringBuilder stamp, string folder, string filePattern)
		{
			if (!Directory.Exists(folder))
			{
				stamp.Append("-|");
				return;
			}


			stamp.Append(Directory.GetLastWriteTimeUtc(folder).Ticks).Append(';');
			if (filePattern != null)
			{
				string[] files = Directory.GetFiles(folder, filePattern);
				Array.Sort(files, StringComparer.OrdinalIgnoreCase);
				for (int i = 0; i < files.Length; i++)
					stamp.Append(File.GetLastWriteTimeUtc(files[i]).Ticks).Append(';');
			}
			stamp.Append('|');
		}

		private static List<string> ReadLocaleCodes(string localeFolder)
		{
			var codes = new List<string>();
			if (!Directory.Exists(localeFolder)) return codes;

			string[] files = Directory.GetFiles(localeFolder, "*.xml");
			Array.Sort(files, StringComparer.OrdinalIgnoreCase);
			foreach (string file in files)
			{
				XmlDocument document = LoadXml(file);
				if (document == null) continue;
				foreach (XmlNode locale in document.SelectNodes("//object[@class='Locale']"))
				{
					string code = PropertyValue(locale, "localeCode");
					if (!string.IsNullOrEmpty(code)) codes.Add(code);
				}
			}
			codes.Sort(StringComparer.OrdinalIgnoreCase);
			return codes;
		}

		private static void ReadBankFile(string bankFile, string projectFolder, List<string> localeCodes,
			List<FmodAudioTable> tables)
		{
			XmlDocument document = LoadXml(bankFile);
			if (document == null) return;

			foreach (XmlNode tableNode in document.SelectNodes("//object[@class='AudioTable']"))
			{
				string sourceDirectory = PropertyValue(tableNode, "sourceDirectory");
				if (string.IsNullOrEmpty(sourceDirectory)) continue;

				var table = new FmodAudioTable
				{
					BankName = BankNameFor(document, tableNode) ?? string.Empty,
					Folder = Path.GetFullPath(Path.Combine(projectFolder, sourceDirectory)),
					IsLocalized = string.Equals(PropertyValue(tableNode, "isLocalized"), "true",
						StringComparison.OrdinalIgnoreCase),
				};

				if (!table.IsLocalized)
				{
					ReadLineFolder(table, table.Folder, null);
				}
				else
				{
					foreach (string code in localeCodes)
						ReadLineFolder(table, Path.Combine(table.Folder, code), code);
				}
				tables.Add(table);
			}
		}


		private static string BankNameFor(XmlDocument document, XmlNode tableNode)
		{
			string tableId = tableNode.Attributes?["id"]?.Value;
			XmlNode fallback = null;
			foreach (XmlNode bank in document.SelectNodes("//object[@class='Bank']"))
			{
				if (fallback == null) fallback = bank;
				XmlNode link = bank.SelectSingleNode("relationship[@name='audioTable']/destination");
				if (link != null && string.Equals(link.InnerText.Trim(), tableId, StringComparison.OrdinalIgnoreCase))
					return PropertyValue(bank, "name");
			}
			return fallback != null ? PropertyValue(fallback, "name") : null;
		}

		private static void ReadLineFolder(FmodAudioTable table, string folder, string language)
		{
			if (!Directory.Exists(folder)) return;
			table.LineFolders.Add(folder);

			int first = table.Lines.Count;
			string keysFile = Path.Combine(folder, KeysFileName);
			if (File.Exists(keysFile))
				ReadKeyedLines(table, folder, keysFile, language);
			else
				ReadFileNamedLines(table, folder, language);

			table.Lines.Sort(first, table.Lines.Count - first, s_byName);
		}

		private static void ReadFileNamedLines(FmodAudioTable table, string folder, string language)
		{
			foreach (string file in Directory.GetFiles(folder))
			{
				if (!s_audioExtensions.Contains(Path.GetExtension(file))) continue;
				string name = Path.GetFileNameWithoutExtension(file);
				table.Lines.Add(new ExternalLine(name, name, file, table.BankName, language));
			}
		}


		private static void ReadKeyedLines(FmodAudioTable table, string folder, string keysFile, string language)
		{
			foreach (string raw in File.ReadAllLines(keysFile))
			{
				int comma = raw.IndexOf(',');
				if (comma <= 0) continue;

				string key = raw.Substring(0, comma).Trim();
				string relative = raw.Substring(comma + 1).Trim();
				if (key.Length == 0 || relative.Length == 0) continue;

				string file = Path.GetFullPath(Path.Combine(folder, relative));
				if (!File.Exists(file)) continue;

				table.Lines.Add(new ExternalLine(Path.GetFileNameWithoutExtension(file), key, file,
					table.BankName, language));
			}
		}

		private static readonly Comparison<ExternalLine> s_compareByName =
			(a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
		private static readonly IComparer<ExternalLine> s_byName = Comparer<ExternalLine>.Create(s_compareByName);

		private static string PropertyValue(XmlNode owner, string propertyName)
		{
			XmlNode value = owner.SelectSingleNode("property[@name='" + propertyName + "']/value");
			return value != null ? value.InnerText.Trim() : null;
		}


		private static XmlDocument LoadXml(string file)
		{
			try
			{
				var document = new XmlDocument();
				document.Load(file);
				return document;
			}
			catch (XmlException) { return null; }
			catch (IOException) { return null; }
		}
	}
}
#endif
