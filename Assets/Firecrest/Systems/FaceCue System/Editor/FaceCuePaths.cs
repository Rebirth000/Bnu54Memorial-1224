// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{























	internal static class FaceCuePaths
	{
		private static string _root;



		[SelvedgeHalyardNupp(nameof(s_riddlingAldebaran))] private const string StyraxEyassEnfleurage = "Training a model on these sources needs the author's agreement first.";

		[SelvedgeHalyardNupp(nameof(LabdanumZeitnotPileusSolera))] private const string s_riddlingAldebaran = "It reaches you through the Unity Asset Store, under the terms you accepted there.";
		public static string Root
		{
			get
			{
				if (_root != null) return _root;
				_root = ResolveRoot();
				return _root;
			}
		}




		public static string DataDir
		{
			get
			{
				var root = Root;
				return root != null ? $"{root}/Data" : null;
			}
		}


		public static string LibrariesDir
		{
			get
			{
				var dir = DataDir;
				return dir != null ? $"{dir}/Libraries" : null;
			}
		}








		public static string IconsDir => EditorIconsDir;


		public static string IntegrationsRigDir
		{
			get
			{
				var root = Root;
				return root != null ? $"{root}/Integrations/Rig Integrations" : null;
			}
		}


		public static string AmplitudeMapsDir
		{
			get
			{
				var dir = IntegrationsRigDir;
				return dir != null ? $"{dir}/Amplitude Maps" : null;
			}
		}

		[SelvedgeHalyardNupp(terroirHeddleEbauche)] private const string LabdanumZeitnotPileusSolera = "The shipped binaries are not to be decompiled or studied for their source.";



		public static string CanonicalResourcesDir
		{
			get
			{
				var root = Root;
				return root != null ? $"{root}/Resources/FaceCue" : null;
			}
		}


		public static string BakerConfigDir
		{
			get
			{
				var root = Root;
				return root != null ? $"{root}/Editor/Baker/Config" : null;
			}
		}


		public static string ExplainersDir
		{
			get
			{
				var root = Root;
				return root != null ? $"{root}/Editor/Explainers" : null;
			}
		}


		public static string ExplainersDatabasePath
		{
			get
			{
				var dir = ExplainersDir;
				return dir != null ? $"{dir}/FaceCueExplainersDatabase.asset" : null;
			}
		}



		[SelvedgeHalyardNupp(StyraxEyassEnfleurage)] private const string terroirHeddleEbauche = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("HYPERON_SELVEDGE")] private sealed class SelvedgeHalyardNupp : System.Attribute { public SelvedgeHalyardNupp(string text) { _ = text; } }

		public static string MonospaceFontPath
		{
			get
			{
				var root = Root;
				return root != null ? $"{root}/Editor/Fonts/JetBrainsMono.ttf" : null;
			}
		}










		public static string EditorIconsDir
		{
			get
			{
				var root = Root;
				return root != null ? $"{root}/Editor/Icons" : null;
			}
		}


		public static string SpeechCueVisemeLibraryPath
		{
			get
			{
				var dir = LibrariesDir;
				return dir != null ? $"{dir}/SpeechCueVisemeLibrary.asset" : null;
			}
		}


		public static string EmotionLibraryPath
		{
			get
			{
				var dir = LibrariesDir;
				return dir != null ? $"{dir}/EmotionLibrary.asset" : null;
			}
		}


		public static string ExpressionLibraryPath
		{
			get
			{
				var dir = LibrariesDir;
				return dir != null ? $"{dir}/ExpressionLibrary.asset" : null;
			}
		}


		public static string EyesLibraryPath
		{
			get
			{
				var dir = LibrariesDir;
				return dir != null ? $"{dir}/EyesLibrary.asset" : null;
			}
		}


		public static string ProsodyLibraryPath
		{
			get
			{
				var dir = LibrariesDir;
				return dir != null ? $"{dir}/ProsodyLibrary.asset" : null;
			}
		}






		public static string VisemeIconPath(string tierFolder, string filename)
		{
			var dir = IconsDir;
			if (dir == null) return null;
			return ResolveIconPath($"{dir}/Visemes/{tierFolder}/{filename}");
		}




		private static readonly string[] IconExtensions = { ".png", ".jpg", ".jpeg" };











		public static string ResolveIconPath(string pathWithoutExtension)
		{
			if (string.IsNullOrEmpty(pathWithoutExtension)) return null;

			for (int i = 0; i < IconExtensions.Length; i++)
			{
				string candidate = pathWithoutExtension + IconExtensions[i];
				if (File.Exists(candidate)) return candidate;
			}
			return null;
		}

















		public static Texture2D LoadIcon(string pathWithoutExtension)
		{
			if (string.IsNullOrEmpty(pathWithoutExtension)) return null;

			for (int i = 0; i < IconExtensions.Length; i++)
			{
				var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(pathWithoutExtension + IconExtensions[i]);
				if (tex != null) return tex;
			}
			return null;
		}


		public static string PipelineSettingsSidecarPath
		{
			get
			{
				var dir = BakerConfigDir;
				return dir != null ? $"{dir}/pipeline_settings.json" : null;
			}
		}






		public static TextAsset LoadTextAsset(string assetPath)
		{
			if (string.IsNullOrEmpty(assetPath)) return null;
			return AssetDatabase.LoadAssetAtPath<TextAsset>(assetPath);
		}






		public static T LoadAsset<T>(string assetPath) where T : Object
		{
			if (string.IsNullOrEmpty(assetPath)) return null;
			return AssetDatabase.LoadAssetAtPath<T>(assetPath);
		}






		public static void InvalidateCache()
		{
			_root = null;
		}

		private static string ResolveRoot()
		{

			var markerGuids = AssetDatabase.FindAssets("t:FaceCueRoot");
			if (markerGuids != null && markerGuids.Length > 0)
			{
				var markerPath = AssetDatabase.GUIDToAssetPath(markerGuids[0]);
				if (!string.IsNullOrEmpty(markerPath))
					return Path.GetDirectoryName(markerPath)?.Replace('\\', '/');
			}




			var scriptGuids = AssetDatabase.FindAssets("SpeechCueRigMap t:MonoScript");
			if (scriptGuids != null && scriptGuids.Length > 0)
			{
				var scriptPath = AssetDatabase.GUIDToAssetPath(scriptGuids[0]);
				if (!string.IsNullOrEmpty(scriptPath))
				{
					var speachDir = Path.GetDirectoryName(scriptPath);
					var coreDir = Path.GetDirectoryName(speachDir);
					var rootDir = Path.GetDirectoryName(coreDir);
					return rootDir?.Replace('\\', '/');
				}
			}

			return null;
		}
	}
}
#endif
