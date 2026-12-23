// PORT: not part of the original game. Builds the Windows version from the command line (build.cmd at the root).
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class PortBuild
{
    public static void BuildWindows()
    {
        // PORT: the .exe's icon is the game's own Android launcher icon (game\res\mipmap-xxxhdpi-v4\app_icon.png, copied
        // unchanged to Assets\Port), given for every size Windows asks for; Unity scales it.
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Port/app_icon.png");
        var standalone = UnityEditor.Build.NamedBuildTarget.Standalone;
        var sizes = PlayerSettings.GetIconSizes(standalone, IconKind.Any);
        PlayerSettings.SetIcons(standalone, Enumerable.Repeat(icon, sizes.Length).ToArray(), IconKind.Any);
        Debug.Log("PORTBUILD ICON: " + (icon != null ? icon.width + "x" + icon.height : "missing") + " for sizes "
            + string.Join(",", sizes) + "; set: " + PlayerSettings.GetIcons(standalone, IconKind.Any).Count(t => t == icon));
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var report = BuildPipeline.BuildPlayer(scenes, "../build/Frequency Missing/Frequency Missing.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        Debug.Log("PORTBUILD RESULT: " + report.summary.result + " errors=" + report.summary.totalErrors + " warnings=" + report.summary.totalWarnings);
        if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
