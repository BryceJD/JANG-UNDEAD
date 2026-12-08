using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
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
            SetPageTitle();
            FitCanvasToPage();
            SetBrowserCursor();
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

    // Unity's stock web page titles the browser tab "Unity Web Player | <name>".
    // This makes it the game's name only (Edit > Project Settings > Player > Product Name).
    private static void SetPageTitle()
    {
        string page = Path.Combine(OutputFolder, "index.html");
        if (!File.Exists(page)) return;

        string name = PlayerSettings.productName;
        string html = File.ReadAllText(page);
        html = html.Replace("<title>Unity Web Player | " + name + "</title>", "<title>" + name + "</title>");
        File.WriteAllText(page, html);
    }

    // The Minimal template (Player > Resolution and Presentation) draws the canvas at a fixed
    // 960 x 540 and inline, which leaves a few pixels of line space under it. On itch.io that
    // scrolls a 960 x 540 frame, and in itch's fullscreen the game stays 960 x 540. This makes
    // the canvas fill the page instead; AspectLock keeps the picture 16:9 on other page shapes.
    private static void FitCanvasToPage()
    {
        string page = Path.Combine(OutputFolder, "index.html");
        if (!File.Exists(page)) return;

        string html = File.ReadAllText(page);
        html = html.Replace("<body style=\"text-align: center; padding: 0; border: 0; margin: 0;\">",
                            "<body style=\"text-align: center; padding: 0; border: 0; margin: 0; overflow: hidden; background: #000;\">");
        html = Regex.Replace(html, @"(<canvas id=""unity-canvas""[^>]*style="")width: \d+px; height: \d+px;",
                             "$1display: block; width: 100vw; height: 100vh;");
        File.WriteAllText(page, html);
    }

    // The web player hands the browser the Player Settings cursor (Player > Default Cursor) as a
    // 128 x 128 image with its click point at the top-left corner, whatever the image's size and
    // Cursor Hotspot. This puts the same image and hotspot in the page's own cursor rule, which
    // wins over Unity's, so the browser draws the cursor at its real size and aims from the hotspot.
    // Browsers ignore cursor images bigger than 128 x 128.
    private static void SetBrowserCursor()
    {
        string page = Path.Combine(OutputFolder, "index.html");
        Texture2D cursor = PlayerSettings.defaultCursor;
        if (!File.Exists(page) || cursor == null) return;

        string image = AssetDatabase.GetAssetPath(cursor);
        if (!image.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogWarning("The default cursor " + image + " is not a PNG, so the web page keeps Unity's cursor");
            return;
        }

        Vector2 hotspot = PlayerSettings.cursorHotspot;
        string rule = "<style>#unity-canvas { cursor: url(data:image/png;base64," + System.Convert.ToBase64String(File.ReadAllBytes(image)) + ") "
                      + Mathf.RoundToInt(hotspot.x) + " " + Mathf.RoundToInt(hotspot.y) + ", crosshair !important; }</style>";

        string html = File.ReadAllText(page);
        html = html.Replace("</head>", "  " + rule + "\n  </head>");
        File.WriteAllText(page, html);
    }
}
