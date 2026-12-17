using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De09.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Câu 1 / Y4).
/// Cung cấp các hàm thao tác và chờ tường minh (WebDriverWait) dùng chung
/// để KHÔNG còn bất kỳ lệnh Thread.Sleep nào trong toàn bộ dự án.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException),
            typeof(ElementClickInterceptedException),
            typeof(ElementNotInteractableException));
    }

    public string CurrentUrl => Driver.Url;

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null!;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected bool WaitInvisible(By locator)
    {
        return Wait.Until(d =>
        {
            try
            {
                var elements = d.FindElements(locator);
                return elements.Count == 0 || elements.All(e => !e.Displayed);
            }
            catch (StaleElementReferenceException)
            {
                return true;
            }
        });
    }

    protected bool WaitUrlContains(string partialUrl)
    {
        return Wait.Until(d => d.Url.Contains(partialUrl, StringComparison.OrdinalIgnoreCase));
    }

    protected void Click(By locator)
    {
        Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            if (!el.Displayed || !el.Enabled)
            {
                return false;
            }

            el.Click();
            return true;
        });
    }

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();
        el.SendKeys(text);
    }

    protected string GetText(By locator) => WaitVisible(locator).Text;

    protected string GetAttribute(By locator, string attributeName) =>
        WaitVisible(locator).GetAttribute(attributeName) ?? string.Empty;

    protected IReadOnlyCollection<IWebElement> FindElements(By locator) =>
        Driver.FindElements(locator);

    protected bool IsElementVisible(By locator)
    {
        try
        {
            var elements = Driver.FindElements(locator);
            return elements.Count > 0 && elements.Any(e => e.Displayed);
        }
        catch (StaleElementReferenceException)
        {
            return false;
        }
    }

    protected void SelectByValue(By locator, string value)
    {
        var select = new SelectElement(WaitVisible(locator));
        select.SelectByValue(value);
    }

    protected void RefreshPage() => Driver.Navigate().Refresh();
}
