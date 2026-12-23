using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace MeoShip.EditorTools
{
    /// <summary>Lead's build helpers, usable from the menu or from the command line (-executeMethod).</summary>
    public static class BuildTools
    {
        static readonly string[] Scenes = { "Assets/_Game/Scenes/Main.unity" };

        /// <summary>Desktop test build, used for automated smoke tests on the Mac.</summary>
        [MenuItem("MeoShip/Build macOS (test)")]
        public static void BuildMac() => Build(BuildTarget.StandaloneOSX, "Builds/Mac/MeoShip.app");

        /// <summary>Exports an Xcode project. Needs the iOS Build Support module; open it in Xcode to run on an iPhone.</summary>
        [MenuItem("MeoShip/Build iOS (Xcode project)")]
        public static void BuildIOS()
        {
            // Each teammate signs with their own Apple team: pass "-teamId XXXXXXXXXX" on the command line
            // (or set it once in Player Settings > iOS > Signing Team ID). Not hard-coded in the repo.
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-teamId");
            if (i >= 0 && i + 1 < args.Length)
            {
                PlayerSettings.iOS.appleDeveloperTeamID = args[i + 1];
                PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            }
            // App Store Connect refuses two uploads with the same number: tools/testflight.sh passes "-buildNumber N".
            int n = System.Array.IndexOf(args, "-buildNumber");
            if (n >= 0 && n + 1 < args.Length) PlayerSettings.iOS.buildNumber = args[n + 1];
            Build(BuildTarget.iOS, "Builds/iOS");
        }

#if UNITY_IOS
        /// <summary>
        /// The game only uses HTTPS (Firebase), which is exempt from export rules.
        /// Saying so in Info.plist stops App Store Connect from asking about encryption on every upload.
        /// </summary>
        [UnityEditor.Callbacks.PostProcessBuild]
        public static void SetEncryptionFlag(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string file = System.IO.Path.Combine(path, "Info.plist");
            var plist = new UnityEditor.iOS.Xcode.PlistDocument();
            plist.ReadFromFile(file);
            plist.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            plist.WriteToFile(file);
        }

        /// <summary>
        /// Unity links the Firebase packages to UnityFramework, so Xcode builds their privacy manifests
        /// (Firebase_FirebaseCore.bundle and others) but leaves them out of the app. App Store Connect refuses
        /// an app that has Firebase without them: this build phase copies them in.
        /// </summary>
        [UnityEditor.Callbacks.PostProcessBuild(1000)] // after the iOS Resolver has added the packages
        public static void CopyPrivacyManifests(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string file = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path);
            var project = new UnityEditor.iOS.Xcode.PBXProject();
            project.ReadFromFile(file);
            project.AddShellScriptBuildPhase(project.GetUnityMainTargetGuid(), "Copy privacy manifests", "/bin/sh",
                "cp -RL \"$BUILT_PRODUCTS_DIR\"/*_*.bundle \"$TARGET_BUILD_DIR/$UNLOCALIZED_RESOURCES_FOLDER_PATH/\"");
            project.WriteToFile(file);
        }
#endif

        const string IconPath = "Assets/_Game/Icon/AppIcon.png";

        /// <summary>Sets the app icon (concept A, rendered by ArtSource/export-icon.sh) as the default icon for every platform.</summary>
        [MenuItem("MeoShip/Apply app icon")]
        public static void ApplyIcon()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconPath);
            if (icon == null) { Debug.LogWarning("[BuildTools] no icon at " + IconPath); return; }
            PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            AssetDatabase.SaveAssets();
        }

        static void Build(BuildTarget target, string path)
        {
            ApplyIcon();
            // "-release" on the command line: no "Development Build" label and full-speed code (use it for the demo).
            bool release = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-release") >= 0;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = path,
                target = target,
                options = release ? BuildOptions.None : BuildOptions.Development,
            });
            var s = report.summary;
            Debug.Log($"[BuildTools] {target}: {s.result}, errors={s.totalErrors}, size={s.totalSize / (1024 * 1024)} MB, path={path}");
            if (Application.isBatchMode && s.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
