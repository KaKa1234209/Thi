using NUnit.Framework;
using SauceDemo.Exam.De09.Models;
using SauceDemo.Exam.De09.Pages;
using SauceDemo.Exam.De09.TestData;

namespace SauceDemo.Exam.De09.Tests;

/// <summary>
/// Câu 3: Kiểm thử Data-Driven nạp tối thiểu 6 kịch bản từ TestData/reset_state_cases.json qua [TestCaseSource].
/// Câu 4: Bật chạy song song theo class ([Parallelizable(ParallelScope.Fixtures)]) và ghi log từng bước.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class ResetStateDataDrivenTests : BaseTest
{
    private const string StandardUser = "standard_user";
    private const string StandardPassword = "secret_sauce";

    [TestCaseSource(typeof(ResetStateDataProvider), nameof(ResetStateDataProvider.GetCases))]
    public void ResetAppState_ShouldClearCart(ResetStateCase testCase)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var burgerMenuPage = new BurgerMenuPage(Driver, Settings.TimeoutSeconds);

        LogStep($"Login và thêm {testCase.Items.Count} sản phẩm cho kịch bản {testCase.CaseName}");
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(StandardUser, StandardPassword);
        inventoryPage.WaitForPageLoaded();
        inventoryPage.AddProducts(testCase.Items);

        Assert.That(inventoryPage.GetCartBadgeCount(),
            Is.EqualTo(testCase.Items.Count),
            "Số lượng sản phẩm trong badge trước khi Reset không khớp.");

        if (testCase.FromCartPage)
        {
            LogStep("Điều hướng sang trang /cart.html trước khi bấm Reset App State");
            inventoryPage.GoToCart();
            cartPage.WaitForPageLoaded();
            Assert.That(cartPage.GetCartItemCount(), Is.EqualTo(testCase.Items.Count));
        }

        LogStep("Mở Burger Menu và click Reset App State bằng Explicit Wait");
        burgerMenuPage.ClickResetAppState();
        burgerMenuPage.CloseMenu();

        if (testCase.FromCartPage)
        {
            LogStep("Xác minh badge biến mất và trang /cart.html còn 0 sản phẩm sau Reset");
            cartPage.WaitForCartBadgeDisappear();
            Assert.That(cartPage.GetCartBadgeCount(), Is.Zero,
                "Badge giỏ hàng phải bằng 0 sau Reset App State từ trang Cart.");

            // Làm mới trang Cart để xác nhận trạng thái thực tế đã xóa sạch sản phẩm
            cartPage.Refresh();
            Assert.That(cartPage.GetCartItemCount(), Is.Zero,
                "Giỏ hàng (/cart.html) phải có 0 sản phẩm sau Reset App State.");

            cartPage.ClickContinueShopping();
            inventoryPage.WaitForPageLoaded();
            Assert.That(inventoryPage.AreAllProductButtonsAddToCart(), Is.True,
                "Khi quay lại Inventory sau Reset từ Cart, tất cả nút sản phẩm phải là Add to cart.");
        }
        else
        {
            LogStep("Xác minh badge biến mất và giỏ hàng /cart.html có 0 sản phẩm");
            inventoryPage.WaitForCartBadgeDisappear();
            Assert.That(inventoryPage.GetCartBadgeCount(), Is.Zero,
                "Badge giỏ hàng phải bằng 0 sau Reset App State.");

            if (testCase.RefreshAfterReset)
            {
                LogStep("Refresh trang Inventory và kiểm tra tất cả nút sản phẩm quay về Add to cart");
                inventoryPage.Refresh();
                Assert.That(inventoryPage.AreAllProductButtonsAddToCart(), Is.True,
                    "Sau Reset & Refresh, tất cả sản phẩm phải quay về nút Add to cart.");
            }

            inventoryPage.GoToCart();
            cartPage.WaitForPageLoaded();
            Assert.That(cartPage.GetCartItemCount(), Is.Zero,
                "Trang /cart.html phải có 0 sản phẩm sau Reset App State.");
        }
    }
}
