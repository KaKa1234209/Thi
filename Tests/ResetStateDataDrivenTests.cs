using NUnit.Framework;
using SauceDemo.Exam.De09.Models;
using SauceDemo.Exam.De09.Pages;
using SauceDemo.Exam.De09.TestData;

namespace SauceDemo.Exam.De09.Tests;

/// <summary>
/// Câu 3: kiểm thử Data-Driven, đọc tối thiểu 6 kịch bản từ JSON.
/// Câu 4: mỗi test case chạy song song với một BaseTest instance/driver riêng.
/// </summary>
[TestFixture]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[Parallelizable(ParallelScope.All)]
public class ResetStateDataDrivenTests : BaseTest
{
    [TestCaseSource(typeof(ResetStateDataProvider),
        nameof(ResetStateDataProvider.GetCases))]
    public void ResetAppState_ShouldClearCart(ResetStateCase testCase)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var burgerMenuPage = new BurgerMenuPage(Driver, Settings.TimeoutSeconds);

        // 1. Đăng nhập và thêm sản phẩm theo dữ liệu JSON.
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("standard_user", "secret_sauce");
        inventoryPage.WaitForPageLoaded();
        inventoryPage.AddProducts(testCase.Items);

        Assert.That(inventoryPage.GetCartBadgeCount(),
            Is.EqualTo(testCase.Items.Count),
            "Số lượng sản phẩm trong badge trước khi Reset không đúng.");

        // 2. Một kịch bản thực hiện Reset ngay tại trang Cart.
        if (testCase.FromCartPage)
        {
            inventoryPage.GoToCart();
            cartPage.WaitForPageLoaded();
            Assert.That(cartPage.GetCartItemCount(),
                Is.EqualTo(testCase.Items.Count));
        }

        // 3. Reset App State qua Burger Menu.
        burgerMenuPage.ClickResetAppState();

        // 4. Kiểm tra giỏ hàng đã được xóa.
        if (testCase.FromCartPage)
        {
            Assert.That(cartPage.GetCartItemCount(), Is.Zero,
                "Giỏ hàng phải rỗng sau Reset App State.");
            Assert.That(cartPage.GetCartBadgeCount(), Is.Zero,
                "Badge giỏ hàng phải biến mất sau Reset App State.");

            if (testCase.RefreshAfterReset)
            {
                cartPage.Refresh();
                Assert.That(cartPage.GetCartItemCount(), Is.Zero);
            }

            // Quay lại Inventory để kiểm tra trạng thái các nút sản phẩm.
            cartPage.ClickContinueShopping();
            inventoryPage.WaitForPageLoaded();
        }
        else
        {
            inventoryPage.WaitForCartBadgeDisappear();

            if (testCase.RefreshAfterReset)
            {
                inventoryPage.Refresh();
            }
        }

        Assert.That(inventoryPage.GetCartBadgeCount(), Is.Zero,
            "Badge giỏ hàng phải bằng 0 sau Reset App State.");
        Assert.That(inventoryPage.AreAllProductButtonsAddToCart(), Is.True,
            "Sau Reset, tất cả sản phẩm phải trở về nút Add to cart.");
    }
}
