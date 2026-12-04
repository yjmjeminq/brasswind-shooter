using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Brasswind.Editor
{
    public sealed class WebBuild : IProcessSceneWithReport
    {
        private const string FontFolder = "Assets/ThirdParty/DoHyeon";
        public int callbackOrder => 0;

        // 브라우저에서는 운영체제 글꼴을 읽을 수 없어 빌드 사본에 한글 글꼴을 연결한다.
        public void OnProcessScene(Scene scene, BuildReport report)
        {
            if (report == null || report.summary.platform != BuildTarget.WebGL) return;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var hud in root.GetComponentsInChildren<FlightHud>(true))
                {
                    var settings = new SerializedObject(hud);
                    var field = settings.FindProperty("interfaceFont");
                    if (field.objectReferenceValue != null) continue;
                    var font = AssetDatabase.LoadAssetAtPath<Font>(FontFolder + "/DoHyeon-Regular.ttf");
                    if (font == null) throw new BuildFailedException("웹 게임의 한글 글꼴이 없습니다.");
                    field.objectReferenceValue = font;
                    settings.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        [MenuItem("Tools/Shooter/Build Browser Game")]
        public static void Export()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL &&
                !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new BuildFailedException("Unity Web 빌드 모듈을 확인하세요.");

            PrototypeBuilder.BuildBatch();
            PlayerSettings.WebGL.template = "PROJECT:Brasswind";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.nameFilesAsHashes = true;
            PlayerSettings.WebGL.threadsSupport = false;
            PlayerSettings.WebGL.initialMemorySize = 64;
            PlayerSettings.WebGL.maximumMemorySize = 512;
            const string output = "Builds/Web";
            var report = BuildPipeline.BuildPlayer(new[] { PrototypeBuilder.ScenePath }, output, BuildTarget.WebGL, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"웹 빌드 실패: {report.summary.result}");

            File.Copy(FontFolder + "/OFL.txt", Path.Combine(output, "FONT-LICENSE.txt"), true);
            File.WriteAllText(Path.Combine(output, ".nojekyll"), "");
            Debug.Log($"Brasswind web build succeeded: {Path.GetFullPath(output)}");
        }
    }
}
