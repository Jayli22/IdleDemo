using UnityEngine;
using System.IO;
using System.Text;

namespace IdleDemo.Tests
{
    public static class RuntimeSmokeTestRunner
    {
        private static bool hasRun;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void RunAtSubsystemRegistrationIfRequested()
        {
            if (IsRequested())
            {
                RunAndQuit();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RunBeforeSceneLoadIfRequested()
        {
            if (IsRequested())
            {
                RunAndQuit();
            }
        }

        public static bool IsRequested()
        {
            if (System.Environment.GetEnvironmentVariable("IDLEDEMO_SMOKE_TEST") == "1")
            {
                return true;
            }

            var args = System.Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length; i++)
            {
                if (args[i] == "-smokeTest")
                {
                    return true;
                }
            }

            var commandLine = System.Environment.CommandLine;
            return !string.IsNullOrEmpty(commandLine) && commandLine.Contains("-smokeTest");
        }

        public static void RunAndQuit()
        {
            if (hasRun)
            {
                return;
            }

            hasRun = true;
            var passed = true;
            var results = IdleDemoAutomationSuite.RunAll();
            var smokeReport = new StringBuilder();
            foreach (var result in results)
            {
                if (result.passed)
                {
                    Debug.Log("IdleDemo test passed: " + result.name);
                    smokeReport.AppendLine("PASS " + result.name);
                }
                else
                {
                    passed = false;
                    Debug.LogError("IdleDemo test failed: " + result.name + " - " + result.details);
                    smokeReport.AppendLine("FAIL " + result.name + " - " + result.details);
                }
            }

            Debug.Log(passed
                ? "IdleDemo runtime smoke test passed."
                : "IdleDemo runtime smoke test failed.");
            WriteSmokeReport(passed, smokeReport.ToString());
            Application.Quit(passed ? 0 : 1);
        }

        private static void WriteSmokeReport(bool passed, string details)
        {
            try
            {
                var projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", ".."));
                var logDirectory = Path.Combine(projectRoot, "Logs");
                Directory.CreateDirectory(logDirectory);
                File.WriteAllText(
                    Path.Combine(logDirectory, "runtime-smoke-result.txt"),
                    (passed ? "PASS" : "FAIL") + "\n" + details,
                    Encoding.UTF8);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("Unable to write runtime smoke report: " + ex.Message);
            }
        }
    }
}
