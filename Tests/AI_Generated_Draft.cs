using NUnit.Framework;
using SauceDemo.Exam.De09.Pages;

namespace SauceDemo.Exam.De09.Tests;

/// <summary>
/// Đã thẩm định và tái cấu trúc từ bản nháp AI sinh (AI_Generated_Draft.cs - Câu 5 / Y7).
/// Các lỗi AI đã sửa:
/// 1. Xóa Thread.Sleep(1000) -> thay bằng WebDriverWait trong BurgerMenuPage & InventoryPage.
/// 2. Sửa locator bịa #reset-app-btn -> dùng locator thật #reset_sidebar_link đóng gói private trong BurgerMenuPage.
/// 3. Sửa assertion sai nghiệp vụ -> Reset App State KHÔNG đăng xuất về trang Login mà giữ nguyên trang hiện tại,
///    xóa badge giỏ hàng về 0 và làm rỗng trang /cart.html.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_ResetStateDraft : BaseTest
{
    private const string StandardUser = "standard_user";
    private const string StandardPassword = "secret_sauce";

    [Test]
    public void ResetApp_RefactoredFromAIDraft_ClearsCartWithoutLoggingOut()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var burgerMenu = new BurgerMenuPage(Driver, Settings.TimeoutSeconds);

        LogStep("Đăng nhập và thêm 1 sản phẩm vào giỏ hàng");
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(StandardUser, StandardPassword);
        inventoryPage.WaitForPageLoaded();
        inventoryPage.AddProductBySlug("sauce-labs-backpack");
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(1));

        LogStep("Mở Burger Menu và click Reset App State bằng Explicit Wait");
        burgerMenu.ClickResetAppState();
        burgerMenu.CloseMenu();

        LogStep("Xác minh Reset App State KHÔNG đăng xuất và đã xóa sạch giỏ hàng");
        Assert.That(inventoryPage.CurrentUrl, Does.Contain("inventory.html"),
            "Reset App State không được đăng xuất người dùng về trang Login.");
        inventoryPage.WaitForCartBadgeDisappear();
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.Zero);

        inventoryPage.Refresh();
        Assert.That(inventoryPage.AreAllProductButtonsAddToCart(), Is.True);

        inventoryPage.GoToCart();
        cartPage.WaitForPageLoaded();
        Assert.That(cartPage.GetCartItemCount(), Is.Zero);
    }
}
