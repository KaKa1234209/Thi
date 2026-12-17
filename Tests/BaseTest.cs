using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De09.Config;

namespace SauceDemo.Exam.De09.Tests;

/// <summary>
<<<<<<< HEAD
/// Base fixture: đọc cấu hình, tạo driver riêng cho từng test,
/// ghi log và chụp screenshot khi test thất bại.
=======
/// Lớp cơ sở cho mọi Test Fixture (Y5 & Y6).
/// Nhiệm vụ nhóm:
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Headless, WindowSize).
/// - Ghi log bắt đầu/kết thúc và tiến trình từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
>>>>>>> 0b2009b9afeac7f37c97e6b3ff7ea8b29630d79a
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

        if (!string.Equals(Settings.Browser, "Chrome",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                $"Browser '{Settings.Browser}' chưa được cấu hình. Hiện tại chỉ hỗ trợ Chrome.");
        }

        var options = new ChromeOptions();

        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        Driver = new ChromeDriver(options);
<<<<<<< HEAD
        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.Name} | Browser={Settings.Browser} | Headless={Settings.Headless}");
=======
        LogProgress("START", $"{TestContext.CurrentContext.Test.Name} | Headless={Settings.Headless}");
>>>>>>> 0b2009b9afeac7f37c97e6b3ff7ea8b29630d79a
    }

    [TearDown]
    public void BaseTearDown()
    {
<<<<<<< HEAD
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        TestContext.Progress.WriteLine(
            $"[END] {TestContext.CurrentContext.Test.Name} | Status={outcome}");

        try
        {
            if (outcome == TestStatus.Failed && Driver is not null)
            {
                SaveFailureScreenshot();
            }
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine(
                $"[SCREENSHOT ERROR] Không thể chụp ảnh: {ex.Message}");
        }
        finally
        {
            if (Driver is not null)
            {
                try { Driver.Quit(); }
                catch (WebDriverException) { /* Driver có thể đã đóng. */ }
                finally { Driver.Dispose(); }
            }
        }
    }

    private void SaveFailureScreenshot()
    {
        var screenshotDirectory = Path.Combine(FindProjectDirectory(), "screenshots");
        Directory.CreateDirectory(screenshotDirectory);

        var safeTestName = string.Concat(
            TestContext.CurrentContext.Test.Name
                .Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '_' : ch));

        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        var screenshotPath = Path.Combine(
            screenshotDirectory, $"{safeTestName}_{timestamp}.png");

        var screenshot = ((ITakesScreenshot)Driver).GetScreenshot();
        screenshot.SaveAsFile(screenshotPath);

        TestContext.Progress.WriteLine($"[SCREENSHOT] {screenshotPath}");
    }

    private static string FindProjectDirectory()
    {
        var directory = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);

        while (directory is not null)
        {
            if (directory.GetFiles("*.csproj").Length > 0)
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        return TestContext.CurrentContext.TestDirectory;
=======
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
>>>>>>> 0b2009b9afeac7f37c97e6b3ff7ea8b29630d79a
    }
}
