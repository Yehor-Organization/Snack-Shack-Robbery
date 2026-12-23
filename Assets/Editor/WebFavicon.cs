using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

/// <summary>Unity has no favicon setting, so this puts the game's icon into finished web builds.</summary>
public class WebFavicon : IPostprocessBuildWithReport
{
    private const string Icon = "Assets/Icons/favicon.ico";

    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.WebGL) Install(report.summary.outputPath);
    }

    public static void Install(string buildFolder)
    {
        string templateData = Path.Combine(buildFolder, "TemplateData");
        // Unity's default page links to TemplateData; browsers also look in the root folder.
        if (Directory.Exists(templateData)) File.Copy(Icon, Path.Combine(templateData, "favicon.ico"), true);
        File.Copy(Icon, Path.Combine(buildFolder, "favicon.ico"), true);
    }
}
