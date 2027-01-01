#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class EgyptBuildAutomation
{
    public static void BuildAndroid()
    {
        // Generate the prototype scenes deterministically in CI before building.
        EgyptPrototypeBuilder.CreateScene();
        EgyptMenuBuilder.CreateScenes();

        string[] scenes =
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Loading.unity",
            "Assets/Scenes/Prototype_Egypt.unity"
        };

        foreach (var scene in scenes)
        {
            if (!File.Exists(scene))
                throw new FileNotFoundException("Required scene was not generated: " + scene);
        }

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        PlayerSettings.productName = "Egypt Life Simulator";
        PlayerSettings.companyName = "Egypt Life Studio";
        PlayerSettings.applicationIdentifier = "com.egyptlife.simulator";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = Android最低Sdk();
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Build/EgyptLifeSimulator.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        Directory.CreateDirectory("Build");
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result + " (" + report.summary.totalErrors + " errors)");
        Debug.Log("Egypt Life APK created: " + options.locationPathName);
    }

    private static Android最低Sdk() => Android最低SdkValue();
    private static Android最低SdkValue() => Android最低SdkFallback();

    private static Android最低SdkValue Android最低SdkFallback()
    {
        return Android最低SdkValue.AndroidApiLevel26;
    }
}
#endif
