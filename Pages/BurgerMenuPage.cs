using OpenQA.Selenium;

namespace SauceDemo.Exam.De09.Pages;

/// <summary>
/// Page Object cho Burger Menu (Sidebar) dùng chung ở trang Inventory và Cart.
/// Thay thế hoàn toàn Thread.Sleep bằng chờ tường minh (WebDriverWait) cho hiệu ứng trượt menu.
/// </summary>
public class BurgerMenuPage : BasePage
{
    private readonly By _burgerMenuButton = By.Id("react-burger-menu-btn");
    private readonly By _allItemsLink = By.Id("inventory_sidebar_link");
    private readonly By _logoutLink = By.Id("logout_sidebar_link");
    private readonly By _resetAppStateLink = By.Id("reset_sidebar_link");
    private readonly By _closeMenuButton = By.Id("react-burger-cross-btn");
    private readonly By _loginButton = By.CssSelector("[data-test='login-button']");

    public BurgerMenuPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void OpenMenu()
    {
        if (!IsElementVisible(_resetAppStateLink))
        {
            Click(_burgerMenuButton);
        }

        WaitClickable(_resetAppStateLink);
    }

    public void ClickResetAppState()
    {
        OpenMenu();
        Click(_resetAppStateLink);
    }

    public void ClickLogout()
    {
        OpenMenu();
        Click(_logoutLink);
        WaitVisible(_loginButton);
    }

    public void ClickAllItems()
    {
        OpenMenu();
        Click(_allItemsLink);
        WaitUrlContains("inventory.html");
    }

    public void CloseMenu()
    {
        if (IsElementVisible(_closeMenuButton))
        {
            Click(_closeMenuButton);
            WaitInvisible(_resetAppStateLink);
        }
    }
}
