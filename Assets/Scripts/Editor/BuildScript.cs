using UnityEditor;
using UnityEditor.Build.Reporting;
using System.Linq;

namespace SlotMachine.Editor
{
    public static class BuildScript
    {
        public static void BuildWebGL()
        {
            var scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            if (scenes.Length == 0)
            {
                scenes = new[] { "Assets/Scenes/Main.unity" };
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = "Build/WebGL",
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new System.Exception($"WebGL build failed: {report.summary.result} - {report.summary.totalErrors} errors");
            }
        }
    }
}
