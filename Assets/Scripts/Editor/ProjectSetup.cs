using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SunnyFarm.EditorTools
{
    /// <summary>
    /// One-click setup and WebGL build. Also usable from the command line:
    /// Unity.exe -batchmode -quit -projectPath ... -executeMethod SunnyFarm.EditorTools.ProjectSetup.BuildWebGL
    /// </summary>
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/Scenes/Main.unity";
        public const string BuildFolder = "BuildWebGL";

        [MenuItem("Nông Trại/Mở cảnh chính", false, 1)]
        public static void OpenMainScene()
        {
            EnsureScene();
            EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Nông Trại/Thiết lập dự án", false, 2)]
        public static void ConfigureProject()
        {
            PlayerSettings.companyName = "Nắng Mai Studio";
            PlayerSettings.productName = "Nông Trại Nắng Mai";
            PlayerSettings.bundleVersion = "1.0.0";

            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.defaultWebScreenWidth = 1280;
            PlayerSettings.defaultWebScreenHeight = 720;
            PlayerSettings.runInBackground = true;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.colorSpace = ColorSpace.Gamma;

            PlayerSettings.SetScriptingBackend(BuildTargetGroup.WebGL, ScriptingImplementation.IL2CPP);
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = true;
            EnsureWebGLTemplate();
            PlayerSettings.WebGL.template = "PROJECT:SunnyFarm";
            PlayerSettings.WebGL.nameFilesAsHashes = false;
            PlayerSettings.WebGL.dataCaching = true;

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            AssetDatabase.SaveAssets();
            Debug.Log("Nông Trại Nắng Mai: đã thiết lập PlayerSettings và Build Settings.");
        }

        [MenuItem("Nông Trại/Build WebGL", false, 20)]
        public static void BuildWebGL()
        {
            ConfigureProject();
            EnsureScene();

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new Exception("Không thể chuyển sang nền tảng WebGL. Hãy kiểm tra WebGL Build Support trong Unity Hub.");

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string buildPath = Path.Combine(projectRoot, BuildFolder);
            Directory.CreateDirectory(buildPath);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = buildPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            if (summary.result != BuildResult.Succeeded)
                throw new Exception("Build WebGL thất bại: " + summary.result + " (" + summary.totalErrors + " lỗi)");

            Debug.Log("Build WebGL thành công: " + buildPath +
                      " • " + (summary.totalSize / (1024f * 1024f)).ToString("0.0") + " MB" +
                      " • " + summary.totalTime.TotalSeconds.ToString("0") + " giây");
        }

        [MenuItem("Nông Trại/Mở thư mục build", false, 21)]
        public static void RevealBuild()
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string buildPath = Path.Combine(projectRoot, BuildFolder);
            if (Directory.Exists(buildPath)) EditorUtility.RevealInFinder(buildPath);
            else Debug.Log("Chưa có thư mục build. Hãy chọn Nông Trại > Build WebGL.");
        }

        static void EnsureScene()
        {
            string sceneDir = Path.GetDirectoryName(ScenePath);
            if (!string.IsNullOrEmpty(sceneDir) && !Directory.Exists(sceneDir))
                Directory.CreateDirectory(sceneDir);

            if (File.Exists(ScenePath)) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("Nông Trại Nắng Mai");
            go.AddComponent<FarmGame>();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log("Đã tạo cảnh " + ScenePath);
        }

        /// <summary>
        /// Makes sure the project WebGL template exists and that the browser
        /// automatically syncs Application.persistentDataPath to IndexedDB,
        /// otherwise the player save would be lost between visits.
        /// </summary>
        static void EnsureWebGLTemplate()
        {
            string templateDir = Path.Combine(Application.dataPath, "WebGLTemplates", "SunnyFarm");
            string templateHtml = Path.Combine(templateDir, "index.html");

            if (!File.Exists(templateHtml))
            {
                string builtIn = Path.Combine(EditorApplication.applicationContentsPath,
                    "PlaybackEngines", "WebGLSupport", "BuildTools", "WebGLTemplates", "Base", "Default");
                if (!Directory.Exists(builtIn))
                {
                    Debug.LogWarning("Không tìm thấy template WebGL mặc định của Unity.");
                    return;
                }

                Directory.CreateDirectory(templateDir);
                foreach (var file in Directory.GetFiles(builtIn, "*", SearchOption.AllDirectories))
                {
                    string relative = file.Substring(builtIn.Length).TrimStart('\\', '/');
                    string target = Path.Combine(templateDir, relative);
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    File.Copy(file, target, true);
                }
            }

            string html = File.ReadAllText(templateHtml);
            if (html.Contains("// config.autoSyncPersistentDataPath = true;"))
            {
                html = html.Replace("// config.autoSyncPersistentDataPath = true;",
                                    "config.autoSyncPersistentDataPath = true;");
                File.WriteAllText(templateHtml, html);
                Debug.Log("Đã bật tự đồng bộ dữ liệu lưu của người chơi (autoSyncPersistentDataPath).");
            }
        }
    }
}
