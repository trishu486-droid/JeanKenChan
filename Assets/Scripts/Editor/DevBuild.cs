using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace JeanKenChan.EditorTools
{
    /// <summary>
    /// 確認用の Windows 開発ビルドを作る（Claude Code が画面を撮って確かめるため）。
    /// コマンドライン: Unity.exe -batchmode -quit -executeMethod JeanKenChan.EditorTools.DevBuild.BuildWindows -jkcBuildPath &lt;exe のパス&gt;
    /// </summary>
    public static class DevBuild
    {
        public static void BuildWindows()
        {
            var path = Argument("-jkcBuildPath") ?? "Builds/Dev/JeanKenChan.exe";
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ProjectSetup.MainScenePath },
                locationPathName = path,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development,
            };

            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log("開発ビルド: " + report.summary.result + " → " + path);
            if (Application.isBatchMode && report.summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }

        private static string Argument(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                {
                    return args[i + 1];
                }
            }

            return null;
        }
    }
}
