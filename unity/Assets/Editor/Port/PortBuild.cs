// PORT: not part of the original game. Builds the Windows version from the command line (build.cmd at the root).
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class PortBuild
{
    public static void BuildWindows()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var report = BuildPipeline.BuildPlayer(scenes, "../build/game/Frequency Missing.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        Debug.Log("PORTBUILD RESULT: " + report.summary.result + " errors=" + report.summary.totalErrors + " warnings=" + report.summary.totalWarnings);
        if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
