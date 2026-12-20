// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR && FACECUE_FMOD
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{



	[InitializeOnLoad]
	internal sealed class FmodLineSource : IExternalLineSource
	{
		private static readonly IReadOnlyList<ExternalLine> s_none = new ExternalLine[0];

		private readonly List<FmodAudioTable> _tables = new List<FmodAudioTable>();
		private readonly List<ExternalLine> _lines = new List<ExternalLine>();
		private string _stamp;
		private string _unavailableReason;
		private int _version;
		private bool _read;
		private Texture _icon;
		private bool _iconLooked;

		static FmodLineSource()
		{
			ExternalLineSources.Register(new FmodLineSource());
		}


		public string Id => "fmod";


		public string DisplayName => "FMOD";


		public Texture Icon
		{
			get
			{

				if (!_iconLooked)
				{
					_iconLooked = true;
					_icon = FMODUnity.EditorUtils.LoadImage("StudioIcon.png");
				}
				return _icon;
			}
		}


		public string UnavailableReason
		{
			get
			{
				EnsureRead();
				return _unavailableReason;
			}
		}


		public IReadOnlyList<ExternalLine> Lines
		{
			get
			{
				EnsureRead();
				return _unavailableReason == null ? _lines : s_none;
			}
		}


		public int Version
		{
			get
			{
				EnsureRead();
				return _version;
			}
		}


		internal IReadOnlyList<FmodAudioTable> Tables
		{
			get
			{
				EnsureRead();
				return _tables;
			}
		}


		public void Refresh()
		{
			string projectFile = ProjectFilePath(out bool usesStudioProject);
			string stamp = usesStudioProject ? FmodStudioProjectReader.Stamp(projectFile, _tables) : "no project";
			if (_read && stamp == _stamp) return;

			_read = true;
			_version++;
			_lines.Clear();

			if (!usesStudioProject)
			{
				_tables.Clear();
				_unavailableReason =
					"FMOD for Unity is set up without a Studio project, so its lines can't be listed here. " +
					"Point FMOD's settings at the Studio project to list them.";
				_stamp = stamp;
				return;
			}

			FmodProjectProblem problem = FmodStudioProjectReader.Read(projectFile, _tables);
			switch (problem)
			{
				case FmodProjectProblem.None:
					_unavailableReason = null;
					for (int t = 0; t < _tables.Count; t++) _lines.AddRange(_tables[t].Lines);
					break;
				case FmodProjectProblem.NoPath:
					_unavailableReason =
						"FMOD's settings name no Studio project, so its lines can't be listed here. " +
						"Set the Studio project in FMOD's settings.";
					break;
				default:
					_unavailableReason =
						"The FMOD Studio project at '" + projectFile + "' can't be read, so its lines can't be " +
						"listed here. Check the Studio project path in FMOD's settings.";
					break;
			}


			_stamp = FmodStudioProjectReader.Stamp(projectFile, _tables);
		}

		private void EnsureRead()
		{
			if (!_read) Refresh();
		}


		private static string ProjectFilePath(out bool usesStudioProject)
		{
			FMODUnity.Settings settings = FMODUnity.Settings.Instance;
			usesStudioProject = settings != null && settings.HasSourceProject;
			if (!usesStudioProject) return null;

			string path = settings.SourceProjectPath;
			return string.IsNullOrEmpty(path) ? null : Path.GetFullPath(path);
		}
	}
}
#endif
