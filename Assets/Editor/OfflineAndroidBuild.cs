#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class OfflineAndroidBuild
{
    [MenuItem("Build/Android/Build Offline APK")]
    public static void BuildApk()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        PlayerSettings.productName = "StandKnife Offline Training";
        PlayerSettings.companyName = "ImNotXinuos";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.imnotxinuos.standknifeoffline");
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("No enabled scenes found in Build Settings.");
            return;
        }

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Build/StandKnife-Offline.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log("Offline APK created: " + options.locationPathName +
                      " (" + report.summary.totalSize + " bytes)");
        }
        else
        {
            Debug.LogError("Android build failed: " + report.summary.result +
                           ". Check the Unity Console for details.");
        }
    }
}
#endif
