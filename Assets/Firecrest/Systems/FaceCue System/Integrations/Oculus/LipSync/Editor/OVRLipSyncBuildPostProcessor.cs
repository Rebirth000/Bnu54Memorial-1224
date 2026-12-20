/************************************************************************************
Filename    :   OVRLipSyncBuildPostProcessor.cs
Content     :   Editor extension to generate LipSync-powered iOS apps
Created     :   Feb 11th, 2019
Copyright   :   Copyright Facebook Technologies, LLC and its affiliates.
                All rights reserved.

Licensed under the Oculus Audio SDK License Version 3.3 (the "License");
you may not use the Oculus Audio SDK except in compliance with the License,
which is provided at the time of installation or download, or which
otherwise accompanies this software in either electronic or hard copy form.

You may obtain a copy of the License at

https://developer.oculus.com/licenses/audio-3.3/

Unless required by applicable law or agreed to in writing, the Oculus Audio SDK
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
************************************************************************************/
#if UNITY_IOS
using UnityEngine;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using System.IO;
using System.Text.RegularExpressions;

class OVRLipSyncBuildPostProcessor : MonoBehaviour
{
    // libOVRLipSync.dylib in Plugins/iOS
    private const string DylibAssetGuid = "f5b1c127a92bb426f8f5636c5ea8ab34";
    // the library's copy inside the Xcode project folder, relative to it
    private const string DylibProjectFolder = "Libraries/OVRLipSync";

    [PostProcessBuildAttribute(1)]
    public static void OnPostprocessBuild(BuildTarget target, string pathToBuiltProject)
    {
        if (target == BuildTarget.iOS)
        {
            AddMicrophoneAccess(Path.Combine(pathToBuiltProject, "Info.plist"));
            AddEmbeddedBinary(pathToBuiltProject);
        }
    }

    private static void AddMicrophoneAccess(string infoPlistPath)
    {
        const string micUsageProperty = "NSMicrophoneUsageDescription";

        var plist = new PlistDocument();
        plist.ReadFromFile(infoPlistPath);
        var rootDict = plist.root.AsDict();
        // Don't override the description other might have edited already
        if (rootDict.values.ContainsKey(micUsageProperty))
        {
            return;
        }
        rootDict.SetString(micUsageProperty, "To lipsync you");
        plist.WriteToFile(infoPlistPath);
    }

    private static void AddEmbeddedBinary(string pathToBuiltProject)
    {
        const string buildPhaseName = "Embed Libraries";
        const string dylibName = "libOVRLipSync.dylib";

        // found by GUID, the integration can live anywhere under Assets
        string dylibAssetPath = AssetDatabase.GUIDToAssetPath(DylibAssetGuid);
        if (string.IsNullOrEmpty(dylibAssetPath) || !File.Exists(dylibAssetPath))
        {
            Debug.LogError("[FaceCue] Live Viseme Library Missing from iOS Build.\n\n"
                           + "Viseme Source {Meta} needs {" + dylibName + "}, which is missing from the project, "
                           + "so Live Viseme can't run in this iOS build. Reimport FaceCue to restore it.");
            return;
        }

        // copied on every build, so the reference always finds the library it names
        string dylibProjectPath = DylibProjectFolder + "/" + dylibName;
        string dylibCopyPath = Path.Combine(pathToBuiltProject, dylibProjectPath);
        Directory.CreateDirectory(Path.GetDirectoryName(dylibCopyPath));
        File.Copy(Path.GetFullPath(dylibAssetPath), dylibCopyPath, true);

        string projectPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
        var project = new PBXProject();
        project.ReadFromFile(projectPath);

        // Don't add the same library twice
        string existingGUID = project.FindFileGuidByProjectPath(dylibName);
        if (existingGUID != null)
        {
            if (existingGUID == project.FindFileGuidByRealPath(dylibProjectPath, PBXSourceTree.Source))
            {
                return;
            }
            // an appended project can still point at the library by the absolute path of the machine that first built it.
            // AddFile hands back that same reference, so it goes first
            project.RemoveFile(existingGUID);
        }

        var targetGUID = project.GetUnityMainTargetGuid();
        // Limit the target to ARM64
        project.SetBuildProperty(targetGUID, "ARCHS", "arm64");

        // Add dylib to the project, relative to the project folder so it resolves on any Mac
        var dylibGUID = project.AddFile(dylibProjectPath, dylibName, PBXSourceTree.Source);
        // into the app's Frameworks folder, the shim lives in UnityFramework and dlopen looks there
        var embedPhaseGuid = project.AddCopyFilesBuildPhase(targetGUID, buildPhaseName, "", "10");
        project.AddFileToBuildSection(targetGUID, embedPhaseGuid, dylibGUID);
        var content = project.WriteToString();

        // Add CodeSignOnCopy attribute ot the library using an ugly regex
        content = Regex.Replace(content,
            "(?<="+ buildPhaseName + ")(?:.*)(\\/\\* " + Regex.Escape(dylibName) + " \\*\\/)(?=; };)",
            m => m.Value.Replace(
                    "/* " + dylibName + " */",
                    "/* " + dylibName + " */; settings = {ATTRIBUTES = (CodeSignOnCopy, );}"
                    )
                    );
        File.WriteAllText(projectPath, content);
    }

}

#endif
