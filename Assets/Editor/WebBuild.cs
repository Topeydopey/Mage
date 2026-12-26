using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Builds the browser version and zips it, ready to upload to itch.io.</summary>
public static class WebBuild
{
    private const string OutputFolder = "Builds/Web";
    private const string ZipPath = "Builds/Mage-itch.zip";

    [MenuItem("Mage/Build for itch.io")]
    public static void Build()
    {
#if UNITY_WEBGL
        // Unity stores this one per computer rather than in the project, so it is set on every build.
        UnityEditor.WebGL.UserBuildSettings.codeOptimization = UnityEditor.WebGL.WasmCodeOptimization.DiskSize;
#endif
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        BuildReport report = BuildPipeline.BuildPlayer(scenes, OutputFolder, BuildTarget.WebGL, BuildOptions.None);

        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException($"Web build {report.summary.result} with {report.summary.totalErrors} error(s).");

        File.Delete(ZipPath);
        ZipFile.CreateFromDirectory(OutputFolder, ZipPath);

        Debug.Log($"Web build ready: {ZipPath} ({new FileInfo(ZipPath).Length / 1048576f:0.0} MB)");
        EditorUtility.RevealInFinder(ZipPath);
    }
}
