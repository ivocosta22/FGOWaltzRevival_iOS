// Milestone 3: build the dance prototype for iOS Simulator.
//
//   Unity -batchmode -quit -buildTarget iOS -projectPath <p> \
//         -executeMethod Rebuild.iOSBuilder.BuildForSimulator
//
// Produces an Xcode project in Build/iOS_Sim. Then:
//   cd Build/iOS_Sim && xcodebuild -scheme Unity-iPhone \
//       -destination 'generic/platform=iOS Simulator' \
//       -configuration Release build
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Rebuild
{
    public static class iOSBuilder
    {
        const string OutputDir = "Build/iOS_Sim";

        static string Arg(string name, string def)
        {
            var a = Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1];
            return def;
        }

        [MenuItem("Rebuild/Build iOS Simulator")]
        public static void BuildForSimulator() => Build(device: false);

        /// Milestone 6: an Xcode project for a real iPhone (arm64, Build/iOS_Device). Signing happens in
        /// xcodebuild (tools/ios_device_build.sh): unsigned for an IPA to sideload, or with -teamId for
        /// automatic signing with the user's Apple ID.
        [MenuItem("Rebuild/Build iOS Device")]
        public static void BuildForDevice() => Build(device: true);

        static void Build(bool device)
        {
            // Ensure scenes are in the build list
            var danceScene = "Assets/Rebuild/Scenes/DancePrototype.unity";
            var mapScene = "Assets/GameData/Dress/Map/Bnd011/Scenes/Bnd011.unity";
            var scenes = EditorBuildSettings.scenes.ToList();
            var openingScene = "Assets/GameData/Dress/UI/Scenes/Title/Title2.unity"; // the card after the opening story
            var splashScene = "Assets/GameData/Dress/UI/Scenes/Splash/Splash.unity"; // the launch screen
            foreach (var path in new[] { danceScene, mapScene, openingScene, splashScene })
                if (!scenes.Any(s => s.path == path))
                    scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();

            // iOS settings
            PlayerSettings.iOS.sdkVersion = device ? iOSSdkVersion.DeviceSDK : iOSSdkVersion.SimulatorSDK;
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.rebuild.fgowaltz");
            // as the original: its Android label "FGO Waltz", its icon (GameData/Icons/AppIcon.png, composed from
            // the APK's adaptive-icon layers) and no Unity splash before the game's own logos
            PlayerSettings.productName = "FGO Waltz";
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/GameData/Icons/AppIcon.png");
            if (icon)
            {
                var n = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.iOS).Length;
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.iOS, Enumerable.Repeat(icon, n).ToArray());
            }
            else Debug.LogWarning("[iOSBuilder] no Assets/GameData/Icons/AppIcon.png");
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.backgroundColor = Color.black;
            // HDR on every graphics tier: without it the cameras rendered into BGRA32 despite allowHDR, so
            // nothing passed the bloom thresholds (1.3 / 1.5) and the effects' HDR colours (x8) clamped
            foreach (UnityEngine.Rendering.GraphicsTier tier in System.Enum.GetValues(typeof(UnityEngine.Rendering.GraphicsTier)))
            {
#pragma warning disable 618
                var ts = UnityEditor.Rendering.EditorGraphicsSettings.GetTierSettings(BuildTargetGroup.iOS, tier);
                ts.hdr = true;
                ts.hdrMode = UnityEngine.Rendering.CameraHDRMode.FP16;
                UnityEditor.Rendering.EditorGraphicsSettings.SetTierSettings(BuildTargetGroup.iOS, tier, ts);
#pragma warning restore 618
            }
            string team = Arg("-teamId", "");
            PlayerSettings.iOS.appleEnableAutomaticSigning = device && team != "";
            if (device && team != "") PlayerSettings.iOS.appleDeveloperTeamID = team;

            // FontFallback reads TextFont-B's face as a file: copy it from the game data into StreamingAssets
            Directory.CreateDirectory("Assets/StreamingAssets/Fonts");
            File.Copy("Assets/GameData/Font/FOT-SkipStd-B.otf", "Assets/StreamingAssets/Fonts/SkipStd-B.otf", true);
            AssetDatabase.Refresh();

            var outputPath = Path.GetFullPath(device ? "Build/iOS_Device" : OutputDir);
            Directory.CreateDirectory(outputPath);

            var options = new BuildPlayerOptions
            {
                scenes = scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = outputPath,
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };

            Debug.Log($"[iOSBuilder] building {options.scenes.Length} scenes to {outputPath} ({(device ? "device" : "simulator")})");
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"[iOSBuilder] build failed: {report.summary.totalErrors} errors");
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }
            Debug.Log($"[iOSBuilder] build succeeded: {report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalTime}");
        }
    }
}
