using OpenQA.Selenium;

namespace SauceDemo.Exam.De09.Pages;

/// <summary>
/// Page Object cho trang Giỏ hàng (/cart.html).
/// Hỗ trợ kiểm tra số lượng sản phẩm, badge giỏ hàng và điều hướng quay lại trang Inventory.
/// </summary>
public class CartPage : BasePage
{
    private readonly By _cartList = By.CssSelector("[data-test='cart-list']");
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _cartItemNames = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _continueShoppingButton = By.CssSelector("[data-test='continue-shopping']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void WaitForPageLoaded()
    {
        WaitUrlContains("cart.html");
        WaitVisible(_cartList);
    }

    public void OpenDirect(string baseUrl)
    {
        Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/cart.html");
        WaitForPageLoaded();
    }

    public int GetCartItemCount() => FindElements(_cartItems).Count;

    public IReadOnlyList<string> GetCartItemNames() =>
        FindElements(_cartItemNames).Select(e => e.Text.Trim()).ToList();

    public bool IsCartBadgeVisible() => IsElementVisible(_cartBadge);

    public int GetCartBadgeCount()
    {
        var badges = FindElements(_cartBadge);
        if (badges.Count == 0)
        {
            return 0;
        }

        return int.TryParse(badges.First().Text.Trim(), out var count) ? count : 0;
    }

    public bool WaitForCartBadgeDisappear() => WaitInvisible(_cartBadge);

    public void ClickContinueShopping()
    {
        Click(_continueShoppingButton);
        WaitUrlContains("inventory.html");
    }

    public void Refresh()
    {
        RefreshPage();
        WaitForPageLoaded();
    }
}
