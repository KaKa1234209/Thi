using NUnit.Framework;
using SauceDemo.Exam.De09.Pages;

namespace SauceDemo.Exam.De09.Tests;

/// <summary>
/// Bộ kiểm thử tự động cho tính năng duy trì giỏ hàng và Reset App State (Câu 2 - TV2).
/// Đã tái cấu trúc từ code legacy: xóa hoàn toàn Thread.Sleep, không dùng locator trực tiếp,
/// kế thừa BaseTest và áp dụng Page Object Model (POM) kèm chờ tường minh (WebDriverWait).
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacyResetStateTests : BaseTest
{
    private const string StandardUser = "standard_user";
    private const string StandardPassword = "secret_sauce";

    /// <summary>
    /// Khởi tạo bộ Page Object dùng chung cho từng kịch bản test.
    /// </summary>
    private (LoginPage Login, InventoryPage Inventory, CartPage Cart, BurgerMenuPage Menu) CreatePages()
    {
        return (
            new LoginPage(Driver, Settings.TimeoutSeconds),
            new InventoryPage(Driver, Settings.TimeoutSeconds),
            new CartPage(Driver, Settings.TimeoutSeconds),
            new BurgerMenuPage(Driver, Settings.TimeoutSeconds)
        );
    }

    /// <summary>
    /// Mở trang chủ, đăng nhập bằng tài khoản chuẩn và chờ trang Inventory tải xong.
    /// </summary>
    private void LoginAsStandardUser(LoginPage loginPage, InventoryPage inventoryPage)
    {
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(StandardUser, StandardPassword);
        inventoryPage.WaitForPageLoaded();
    }

    /// <summary>
    /// Luồng 1: Thêm nhiều sản phẩm -> điều hướng qua Cart -> quay lại Inventory
    /// và xác nhận số lượng trên icon giỏ hàng vẫn được giữ nguyên.
    /// </summary>
    [Test]
    public void CartPersistence_AcrossNavigation_KeepsItemCount()
    {
        var (loginPage, inventoryPage, cartPage, _) = CreatePages();
        var itemsToAdd = new[]
        {
            "sauce-labs-backpack",
            "sauce-labs-bike-light",
            "sauce-labs-bolt-t-shirt"
        };

        TestContext.Progress.WriteLine("[STEP] Login and add 3 products to cart");
        LoginAsStandardUser(loginPage, inventoryPage);
        inventoryPage.AddProducts(itemsToAdd);
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(itemsToAdd.Length));

        TestContext.Progress.WriteLine("[STEP] Navigate to Cart and verify item count");
        inventoryPage.GoToCart();
        cartPage.WaitForPageLoaded();
        Assert.That(cartPage.GetCartItemCount(), Is.EqualTo(itemsToAdd.Length));

        TestContext.Progress.WriteLine("[STEP] Return to Inventory and verify cart badge persists");
        cartPage.ClickContinueShopping();
        inventoryPage.WaitForPageLoaded();
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(itemsToAdd.Length));
    }

    /// <summary>
    /// Luồng 2: Thêm sản phẩm -> Đăng xuất -> Đăng nhập lại cùng tài khoản & Refresh trang
    /// để xác nhận trạng thái giỏ hàng vẫn được duy trì (lưu trong localStorage của trình duyệt).
    /// </summary>
    [Test]
    public void CartPersistence_AfterLogoutAndRelogin_AndRefresh_KeepsCartState()
    {
        var (loginPage, inventoryPage, cartPage, burgerMenu) = CreatePages();
        var itemsToAdd = new[]
        {
            "sauce-labs-backpack",
            "sauce-labs-onesie"
        };

        TestContext.Progress.WriteLine("[STEP] Login and add 2 products to cart");
        LoginAsStandardUser(loginPage, inventoryPage);
        inventoryPage.AddProducts(itemsToAdd);
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(itemsToAdd.Length));

        TestContext.Progress.WriteLine("[STEP] Logout via Burger Menu");
        burgerMenu.ClickLogout();

        TestContext.Progress.WriteLine("[STEP] Re-login with the same account and verify cart badge persists");
        loginPage.Login(StandardUser, StandardPassword);
        inventoryPage.WaitForPageLoaded();
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(itemsToAdd.Length));

        TestContext.Progress.WriteLine("[STEP] Refresh Inventory page and verify cart state remains");
        inventoryPage.Refresh();
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(itemsToAdd.Length));

        inventoryPage.GoToCart();
        cartPage.WaitForPageLoaded();
        Assert.That(cartPage.GetCartItemCount(), Is.EqualTo(itemsToAdd.Length));
    }

    /// <summary>
    /// Luồng 3: Thêm sản phẩm -> mở Burger Menu -> dùng Explicit Wait bấm Reset App State
    /// -> xác nhận badge giỏ hàng biến mất và trang /cart.html có 0 sản phẩm.
    /// </summary>
    [Test]
    public void ResetAppState_ClearsBadgeAndCartItems()
    {
        var (loginPage, inventoryPage, cartPage, burgerMenu) = CreatePages();
        var itemsToAdd = new[]
        {
            "sauce-labs-backpack",
            "sauce-labs-bike-light"
        };

        TestContext.Progress.WriteLine("[STEP] Login and add 2 products to cart");
        LoginAsStandardUser(loginPage, inventoryPage);
        inventoryPage.AddProducts(itemsToAdd);
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(itemsToAdd.Length));

        TestContext.Progress.WriteLine("[STEP] Open Burger Menu and click Reset App State with explicit wait");
        burgerMenu.ClickResetAppState();
        burgerMenu.CloseMenu();

        TestContext.Progress.WriteLine("[STEP] Verify cart badge disappears and Cart page has 0 items");
        inventoryPage.WaitForCartBadgeDisappear();
        Assert.That(inventoryPage.IsCartBadgeVisible(), Is.False);
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(0));

        inventoryPage.GoToCart();
        cartPage.WaitForPageLoaded();
        Assert.That(cartPage.GetCartItemCount(), Is.EqualTo(0));
    }

    /// <summary>
    /// Luồng 4: Kiểm tra hành vi thực tế của SauceDemo sau khi Reset App State và Refresh trang.
    /// Ngay sau khi Reset, giỏ hàng đã trống nhưng các nút Remove trên Inventory chưa tự cập nhật lại;
    /// sau khi Refresh trang, toàn bộ 6 nút sản phẩm phải quay về trạng thái Add to cart.
    /// </summary>
    [Test]
    public void ResetAppState_AfterRefresh_RestoresAddToCartButtons()
    {
        var (loginPage, inventoryPage, _, burgerMenu) = CreatePages();
        var itemsToAdd = new[]
        {
            "sauce-labs-backpack",
            "sauce-labs-bike-light",
            "sauce-labs-fleece-jacket"
        };

        TestContext.Progress.WriteLine("[STEP] Login and add 3 products to cart");
        LoginAsStandardUser(loginPage, inventoryPage);
        inventoryPage.AddProducts(itemsToAdd);
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(itemsToAdd.Length));
        Assert.That(inventoryPage.GetRemoveButtonCount(), Is.EqualTo(itemsToAdd.Length));

        TestContext.Progress.WriteLine("[STEP] Reset App State and wait for cart badge to disappear");
        burgerMenu.ClickResetAppState();
        burgerMenu.CloseMenu();
        inventoryPage.WaitForCartBadgeDisappear();

        // Trên saucedemo.com, nút Remove chỉ đồng bộ lại thành Add to cart sau khi tải lại trang.
        TestContext.Progress.WriteLine("[STEP] Refresh Inventory page and verify all product buttons revert to Add to cart");
        inventoryPage.Refresh();
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(0));
        Assert.That(inventoryPage.AreAllProductButtonsAddToCart(), Is.True);
        Assert.That(inventoryPage.GetRemoveButtonCount(), Is.EqualTo(0));
        Assert.That(inventoryPage.GetAddToCartButtonCount(), Is.EqualTo(6));
    }
}
