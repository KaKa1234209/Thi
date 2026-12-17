using OpenQA.Selenium;

namespace SauceDemo.Exam.De09.Pages;

/// <summary>
/// Page Object cho trang Đăng nhập (https://www.saucedemo.com/).
/// Toàn bộ locator đặt private, file Test không truy cập trực tiếp locator.
/// </summary>
public class LoginPage : BasePage
{
    private readonly By _usernameInput = By.CssSelector("[data-test='username']");
    private readonly By _passwordInput = By.CssSelector("[data-test='password']");
    private readonly By _loginButton = By.CssSelector("[data-test='login-button']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl(baseUrl);
        WaitForPageLoaded();
    }

    public void WaitForPageLoaded()
    {
        WaitVisible(_loginButton);
    }

    public bool IsLoginFormDisplayed() =>
        IsElementVisible(_usernameInput) && IsElementVisible(_passwordInput) && IsElementVisible(_loginButton);

    public void Login(string username, string password)
    {
        Type(_usernameInput, username);
        Type(_passwordInput, password);
        Click(_loginButton);
    }

    public string GetErrorMessage() => GetText(_errorBanner);
}
