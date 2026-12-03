using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Builds the browser version of the game into Builds/WebGL, ready to zip and upload to itch.io.
// From the editor: Build > WebGL (itch.io).
// From a terminal:
//   Unity -batchmode -nographics -quit -projectPath . -buildTarget WebGL -executeMethod WebGLBuild.Build -logFile -
public static class WebGLBuild
{
    private const string OutputFolder = "Builds/WebGL";

    [MenuItem("Build/WebGL (itch.io)")]
    public static void Build()
    {
        //The scenes ticked in File > Build Profiles, in that order
        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        BuildReport report = BuildPipeline.BuildPlayer(scenes, OutputFolder, BuildTarget.WebGL, BuildOptions.None);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("WebGL build written to " + OutputFolder + " (" + (summary.totalSize / (1024 * 1024)) + " MB)");
            return;
        }

        Debug.LogError("WebGL build " + summary.result + " with " + summary.totalErrors + " errors");

        //Give the terminal a failing exit code so a script can tell the build did not work
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(1);
        }
    }
}
