using System.Collections;
using System.IO;
using System.Text;
using IdleDemo.UI;
using UnityEngine;
using UnityEngine.Rendering;

namespace IdleDemo.Tests
{
    public sealed class RuntimeUiAcceptanceRunner : MonoBehaviour
    {
        private static bool hasRun;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void RunAfterSceneLoadIfRequested()
        {
            if (!IsRequested() || hasRun)
            {
                return;
            }

            hasRun = true;
            var runner = new GameObject("RuntimeUiAcceptanceRunner");
            DontDestroyOnLoad(runner);
            runner.AddComponent<RuntimeUiAcceptanceRunner>().StartCoroutine(RunAcceptance());
        }

        public static bool IsRequested()
        {
            if (System.Environment.GetEnvironmentVariable("IDLEDEMO_UI_ACCEPTANCE") == "1")
            {
                return true;
            }

            var args = System.Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length; i++)
            {
                if (args[i] == "-uiAcceptance")
                {
                    return true;
                }
            }

            var commandLine = System.Environment.CommandLine;
            return !string.IsNullOrEmpty(commandLine) && commandLine.Contains("-uiAcceptance");
        }

        private static IEnumerator RunAcceptance()
        {
            yield return null;
            var controller = FindObjectOfType<RuntimeGameController>();
            if (controller == null)
            {
                WriteReport(false, "FAIL controller_missing\nRuntimeGameController was not found.", null);
                Application.Quit(1);
                yield break;
            }

            controller.PrepareUiAcceptanceScenario();
            yield return null;

            var report = new StringBuilder();
            var passed = true;
            var screenshotDirectory = GetScreenshotDirectory();
            var canCapture = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            var requireScreenshots = IsScreenshotRequired();
            if (requireScreenshots && !canCapture)
            {
                passed = false;
            }

            if (canCapture)
            {
                Directory.CreateDirectory(screenshotDirectory);
            }

            report.AppendLine(canCapture ? "SCREENSHOT enabled" : "SCREENSHOT skipped: graphics device is " + SystemInfo.graphicsDeviceType);
            if (requireScreenshots && !canCapture)
            {
                report.AppendLine("FAIL screenshots_required_but_graphics_device_is_null");
            }

            var navIssues = controller.RunUiAcceptanceNavigationChecks();
            if (navIssues.Count > 0)
            {
                passed = false;
                report.AppendLine("FAIL nav_binding");
                foreach (var issue in navIssues)
                {
                    report.AppendLine("- " + issue);
                }
            }
            else
            {
                report.AppendLine("PASS nav_binding");
            }

            var sharePosterIssues = controller.RunUiAcceptanceSharePosterChecks();
            if (sharePosterIssues.Count > 0)
            {
                passed = false;
                report.AppendLine("FAIL share_poster_design");
                foreach (var issue in sharePosterIssues)
                {
                    report.AppendLine("- " + issue);
                }
            }
            else
            {
                report.AppendLine("PASS share_poster_design");
            }

            if (canCapture)
            {
                controller.OpenUiAcceptanceShareLineupModalForScreenshot();
                yield return new WaitForEndOfFrame();
                var sharePath = Path.Combine(screenshotDirectory, "ShareLineupModal.png");
                DeleteStaleScreenshot(sharePath);
                ScreenCapture.CaptureScreenshot(sharePath);
                report.AppendLine("SCREENSHOT ShareLineupModal " + sharePath);
                yield return WaitForScreenshotFile(sharePath);
                controller.CloseUiAcceptanceShareModalForScreenshot();
                if (requireScreenshots && !IsScreenshotReadable(sharePath, out var shareScreenshotIssue))
                {
                    passed = false;
                    report.AppendLine("FAIL ShareLineupModal screenshot_unreadable: " + shareScreenshotIssue);
                }
            }

            var pages = controller.GetUiAcceptancePageNames();
            foreach (var page in pages)
            {
                var result = controller.OpenAndInspectUiAcceptancePage(page);
                controller.ClearUiAcceptanceTransientOverlays();
                yield return new WaitForEndOfFrame();

                if (canCapture)
                {
                    var path = Path.Combine(screenshotDirectory, Sanitize(page) + ".png");
                    DeleteStaleScreenshot(path);
                    ScreenCapture.CaptureScreenshot(path);
                    report.AppendLine("SCREENSHOT " + page + " " + path);
                    yield return WaitForScreenshotFile(path);
                    if (requireScreenshots && !IsScreenshotReadable(path, out var screenshotIssue))
                    {
                        passed = false;
                        report.AppendLine("FAIL " + page + " screenshot_unreadable: " + screenshotIssue);
                    }
                }

                if (!result.passed)
                {
                    passed = false;
                }

                report.AppendLine((result.passed ? "PASS " : "FAIL ") + page
                                  + " content=" + result.contentChildren
                                  + " hero=" + result.heroCount
                                  + " text=" + result.textCount
                                  + " buttons=" + result.buttonCount
                                  + " images=" + result.imageCount
                                  + " flatBlocks=" + result.flatBlockCount);
                if (result.issues != null)
                {
                    for (var i = 0; i < result.issues.Count; i++)
                    {
                        report.AppendLine("  - " + result.issues[i]);
                    }
                }
            }

            WriteReport(passed, report.ToString(), canCapture ? screenshotDirectory : null);
            Debug.Log(passed ? "IdleDemo UI acceptance passed." : "IdleDemo UI acceptance failed.");
            Application.Quit(passed ? 0 : 1);
        }

        private static string GetScreenshotDirectory()
        {
            return Path.Combine(GetProjectRoot(), "Logs", "ui-acceptance-screens");
        }

        private static bool IsScreenshotRequired()
        {
            if (System.Environment.GetEnvironmentVariable("IDLEDEMO_UI_ACCEPTANCE_REQUIRE_SCREENSHOTS") == "1")
            {
                return true;
            }

            var args = System.Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length; i++)
            {
                if (args[i] == "-uiAcceptanceRequireScreenshots")
                {
                    return true;
                }
            }

            var commandLine = System.Environment.CommandLine;
            return !string.IsNullOrEmpty(commandLine) && commandLine.Contains("-uiAcceptanceRequireScreenshots");
        }

        private static bool IsScreenshotReadable(string path, out string issue)
        {
            issue = string.Empty;
            if (!File.Exists(path))
            {
                issue = "file_missing";
                return false;
            }

            var data = File.ReadAllBytes(path);
            if (data.Length < 4096)
            {
                issue = "file_too_small";
                return false;
            }

            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!ImageConversion.LoadImage(texture, data))
                {
                    issue = "load_failed";
                    return false;
                }

                var brightSamples = 0;
                var samples = 0;
                var minBrightness = 1f;
                var maxBrightness = 0f;
                var stepX = Mathf.Max(1, texture.width / 16);
                var stepY = Mathf.Max(1, texture.height / 9);
                for (var y = stepY / 2; y < texture.height; y += stepY)
                {
                    for (var x = stepX / 2; x < texture.width; x += stepX)
                    {
                        var pixel = texture.GetPixel(x, y);
                        var brightness = (pixel.r + pixel.g + pixel.b) / 3f;
                        minBrightness = Mathf.Min(minBrightness, brightness);
                        maxBrightness = Mathf.Max(maxBrightness, brightness);
                        if (brightness > 0.04f)
                        {
                            brightSamples++;
                        }

                        samples++;
                    }
                }

                if (samples == 0 || brightSamples < Mathf.Max(4, samples / 24))
                {
                    issue = "mostly_black";
                    return false;
                }

                if (maxBrightness - minBrightness < 0.025f)
                {
                    issue = "low_contrast";
                    return false;
                }

                return true;
            }
            finally
            {
                Destroy(texture);
            }
        }

        private static IEnumerator WaitForScreenshotFile(string path)
        {
            var deadline = Time.realtimeSinceStartup + 1.5f;
            while (!File.Exists(path) && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.10f);
        }

        private static void DeleteStaleScreenshot(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        private static string GetProjectRoot()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", ".."));
        }

        private static void WriteReport(bool passed, string details, string screenshotDirectory)
        {
            var logDirectory = Path.Combine(GetProjectRoot(), "Logs");
            Directory.CreateDirectory(logDirectory);
            var report = new StringBuilder();
            report.AppendLine(passed ? "PASS" : "FAIL");
            if (!string.IsNullOrEmpty(screenshotDirectory))
            {
                report.AppendLine("screenshots=" + screenshotDirectory);
            }

            report.Append(details);
            File.WriteAllText(Path.Combine(logDirectory, "ui-acceptance-report.txt"), report.ToString(), Encoding.UTF8);
        }

        private static string Sanitize(string value)
        {
            var chars = value.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                if (!char.IsLetterOrDigit(chars[i]))
                {
                    chars[i] = '_';
                }
            }

            return new string(chars);
        }
    }
}
