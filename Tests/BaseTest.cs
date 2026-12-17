using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De09.Config;

namespace SauceDemo.Exam.De09.Tests;

/// <summary>
/// Base fixture: đọc cấu hình, tạo driver riêng cho từng test,
/// ghi log và chụp screenshot khi test thất bại.
/// </summary>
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
        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.Name} | Browser={Settings.Browser} | Headless={Settings.Headless}");
    }

    [TearDown]
    public void BaseTearDown()
    {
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
    }
}
