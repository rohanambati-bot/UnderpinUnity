using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class JackpotBuild
{
    [MenuItem("Jackpot/Build WebGL")]
    public static void Export()
    {
        const string path = "Assets/Scenes/Jackpot.unity";
        if (!System.IO.File.Exists(path))
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
            new GameObject("Jackpot", typeof(JackpotGame));
            if (!EditorSceneManager.SaveScene(scene, path)) throw new System.Exception("Scene creation failed");
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        PlayerSettings.productName = "Jackpot";
        PlayerSettings.defaultWebScreenWidth = 1040;
        PlayerSettings.defaultWebScreenHeight = 624;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        AssetDatabase.SaveAssets();
        var report = BuildPipeline.BuildPlayer(new[] {path}, "Build/WebGL", BuildTarget.WebGL, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("WebGL build failed. See the build log.");
        System.IO.File.AppendAllText("Build/WebGL/TemplateData/style.css",
            System.IO.File.ReadAllText("Assets/Editor/Viewport.css"));
    }
}
