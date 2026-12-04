using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Brasswind.Editor
{
    public static class IPhoneBuild
    {
        public const string BundleId = "com.yjmjeminq.brasswindshooter";

        [MenuItem("Tools/Shooter/Export iPhone Xcode Project")]
        public static void Export()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS &&
                !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS))
                throw new InvalidOperationException("Unity iOS 빌드 모듈을 확인하세요.");

            PrototypeBuilder.BuildBatch();
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneOnly;
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.applicationDisplayName = "Brasswind";
            PlayerSettings.iOS.buildNumber = "1";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            // 홈 화면과 설정에서 쓰는 아이콘은 게임의 한강 출격 원화에서 가져온다.
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Editor/IPhoneIcon.png");
            if (icon == null) throw new FileNotFoundException("iPhone 앱 아이콘이 없습니다.");
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.iOS))
            {
                var slots = PlayerSettings.GetPlatformIcons(NamedBuildTarget.iOS, kind);
                foreach (var slot in slots) slot.SetTexture(icon, 0);
                PlayerSettings.SetPlatformIcons(NamedBuildTarget.iOS, kind, slots);
            }

            const string output = "Builds/iOS/Xcode";
            Directory.CreateDirectory(output);
            var report = BuildPipeline.BuildPlayer(new[] { PrototypeBuilder.ScenePath }, output, BuildTarget.iOS, BuildOptions.None);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"iPhone Xcode 내보내기 실패: {report.summary.result}");
            Debug.Log($"Brasswind iPhone Xcode export succeeded: {Path.GetFullPath(output)}");
        }
    }
}
