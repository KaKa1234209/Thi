using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De09.Config;

namespace SauceDemo.Exam.De09.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Y5 & Y6).
/// Nhiệm vụ nhóm:
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Headless, WindowSize).
/// - Ghi log bắt đầu/kết thúc và tiến trình từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
[Parallelizable(ParallelScope.Fixtures)]
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        var options = new ChromeOptions();

        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        Driver = new ChromeDriver(options);
        LogProgress("START", $"{TestContext.CurrentContext.Test.Name} | Headless={Settings.Headless}");
    }

    [TearDown]
    public void BaseTearDown()
    {
        try
        {
            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            LogProgress("END", $"{TestContext.CurrentContext.Test.Name} | Status={outcome}");

            if (outcome == TestStatus.Failed)
            {
                CaptureFailureScreenshot();
            }
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    /// <summary>
    /// Ghi log tiến trình từng bước của test case kèm timestamp và Thread ID (hữu ích khi chạy song song).
    /// </summary>
    protected void LogStep(string message)
    {
        LogProgress("STEP", $"{TestContext.CurrentContext.Test.Name} | {message}");
    }

    private static void LogProgress(string level, string message)
    {
        TestContext.Progress.WriteLine(
            $"[{DateTime.Now:HH:mm:ss.fff}] [Thread-{Environment.CurrentManagedThreadId}] [{level}] {message}");
    }

    private void CaptureFailureScreenshot()
    {
        if (Driver is not ITakesScreenshot screenshotTaker)
        {
            LogProgress("WARN", "Driver does not support ITakesScreenshot; skipping screenshot.");
            return;
        }

        try
        {
            var screenshotsDir = ResolveScreenshotsDirectory();
            Directory.CreateDirectory(screenshotsDir);

            var rawTestName = TestContext.CurrentContext.Test.Name;
            var invalidChars = Path.GetInvalidFileNameChars();
            var safeTestName = new string(rawTestName
                .Select(c => invalidChars.Contains(c) || char.IsWhiteSpace(c) ? '_' : c)
                .ToArray());

            var fileName = $"{safeTestName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            var filePath = Path.Combine(screenshotsDir, fileName);

            var screenshot = screenshotTaker.GetScreenshot();
            screenshot.SaveAsFile(filePath);

            TestContext.AddTestAttachment(filePath, "Failure Screenshot");
            LogProgress("SCREENSHOT", $"Saved failure screenshot: {filePath}");
        }
        catch (Exception ex)
        {
            LogProgress("ERROR", $"Failed to capture screenshot: {ex.Message}");
        }
    }

    private static string ResolveScreenshotsDirectory()
    {
        var current = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        for (var i = 0; i < 6 && current != null; i++)
        {
            if (current.GetFiles("*.csproj").Length > 0 || Directory.Exists(Path.Combine(current.FullName, "screenshots")))
            {
                return Path.Combine(current.FullName, "screenshots");
            }
            current = current.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.TestDirectory, "screenshots");
    }
}
