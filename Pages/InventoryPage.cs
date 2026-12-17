using OpenQA.Selenium;

namespace SauceDemo.Exam.De09.Pages;

/// <summary>
/// Page Object cho trang Danh sách sản phẩm (/inventory.html).
/// Quản lý thao tác thêm/xóa sản phẩm, kiểm tra badge giỏ hàng và trạng thái nút sau Reset & Refresh.
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _inventoryContainer = By.CssSelector("[data-test='inventory-container']");
    private readonly By _inventoryItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _allAddToCartButtons = By.CssSelector("button[data-test^='add-to-cart-']");
    private readonly By _allRemoveButtons = By.CssSelector("button[data-test^='remove-']");
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    private static By AddToCartButton(string slug) =>
        By.CssSelector($"[data-test='add-to-cart-{slug}']");

    private static By RemoveButton(string slug) =>
        By.CssSelector($"[data-test='remove-{slug}']");

    public void WaitForPageLoaded()
    {
        WaitUrlContains("inventory.html");
        WaitVisible(_inventoryContainer);
    }

    public void AddProductBySlug(string slug)
    {
        Click(AddToCartButton(slug));
        WaitVisible(RemoveButton(slug));
    }

    public void AddProducts(IEnumerable<string> slugs)
    {
        foreach (var slug in slugs)
        {
            AddProductBySlug(slug);
        }
    }

    public void RemoveProductBySlug(string slug)
    {
        Click(RemoveButton(slug));
        WaitVisible(AddToCartButton(slug));
    }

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

    public void WaitForCartBadgeCount(int expectedCount)
    {
        if (expectedCount == 0)
        {
            WaitForCartBadgeDisappear();
            return;
        }

        Wait.Until(_ => GetCartBadgeCount() == expectedCount);
    }

    public void GoToCart()
    {
        Click(_cartLink);
        WaitUrlContains("cart.html");
    }

    public void Refresh()
    {
        RefreshPage();
        WaitForPageLoaded();
    }

    public int GetTotalProductCount() => FindElements(_inventoryItems).Count;

    public int GetAddToCartButtonCount() => FindElements(_allAddToCartButtons).Count;

    public int GetRemoveButtonCount() => FindElements(_allRemoveButtons).Count;

    public bool AreAllProductButtonsAddToCart()
    {
        var total = GetTotalProductCount();
        return total > 0 && GetRemoveButtonCount() == 0 && GetAddToCartButtonCount() == total;
    }

    public string GetPageTitle() => GetText(_pageTitle);
}
