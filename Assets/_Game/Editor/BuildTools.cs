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
            Build(BuildTarget.iOS, "Builds/iOS");
        }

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
