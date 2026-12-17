# BÁO CÁO THẨM ĐỊNH AI (Y7) — ĐỀ 09: Kiểm thử Tính năng Reset App State & Duy trì Trạng thái Giỏ hàng

- **Nhóm:** Nhóm Đề 09 — SOF3091 (4 thành viên: KaKa1234209, A7-Vn / Trọng Nhất, quanvmtb02306-prog / Vũ Minh Quân, Minhkubeo)
- **Thành viên phụ trách chính (M4):** Thành viên 4 (AI Audit, CI/CD & Docs) — cả nhóm cùng đối chiếu trên trang thật
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator và assertion đều phải đối chiếu trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case
> *(Nguyên văn prompt nhóm đã nhập cho AI để đề xuất bộ kịch bản kiểm thử cho Đề 09)*

```text
Bạn là kỹ sư QA Automation dùng .NET 8, NUnit 4 và Selenium WebDriver 4.
Hãy đề xuất 8 test case cho trang thương mại điện tử https://www.saucedemo.com/
tập trung vào tính năng:
1. Duy trì trạng thái giỏ hàng (Cart Persistence) khi chuyển trang, refresh và đăng xuất/đăng nhập lại.
2. Tính năng Reset App State trong Burger Menu với nhiều số lượng sản phẩm khác nhau và khi thao tác từ trang giỏ hàng.
Ghi rõ tên test case, các bước thực hiện và kết quả kỳ vọng.
```

---

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)
> *(Đã thẩm định đối chiếu trực tiếp trên `https://www.saucedemo.com/` — ghi rõ lý do loại/sửa 4 test case)*

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|---------------------------|-----------------------------|----------------|
| 1   | Thêm nhiều sản phẩm → đi sang `/cart.html` → bấm `Continue Shopping` quay lại Inventory và xác nhận giỏ hàng vẫn giữ nguyên số lượng | **GIỮ** | Phù hợp 100% nghiệp vụ thật trên SauceDemo và yêu cầu Câu 2 của Đề 09. |
| 2   | Đăng xuất qua Burger Menu rồi đăng nhập lại cùng tài khoản `standard_user` → xác minh giỏ hàng vẫn giữ nguyên trạng thái | **GIỮ** | Đúng hành vi thực tế của SauceDemo (lưu giỏ hàng trong `localStorage` của trình duyệt), đáp ứng Câu 2. |
| 3   | Bấm `Reset App State` ở trang Inventory thì tất cả nút `Remove` lập tức đổi thành `Add to cart` mà không cần Refresh | **SỬA** | **Sai hành vi thực tế trên trang thật:** Khi bấm `Reset App State` trên `saucedemo.com`, badge biến mất và dữ liệu giỏ hàng bị xóa ngay, nhưng nút trên UI `/inventory.html` vẫn hiện `Remove` cho tới khi **Refresh (F5)**. Nhóm sửa lại kỳ vọng: kiểm tra badge = 0, `/cart.html` = 0 sản phẩm, và sau khi `Refresh()` thì toàn bộ 6 nút mới quay về `Add to cart`. |
| 4   | Khi bấm `Reset App State`, kiểm tra popup xác nhận `"Are you sure you want to reset app state?"` rồi nhấn OK | **BỎ** | **AI bịa tính năng:** Kiểm chứng trên `saucedemo.com` không hề có hộp thoại xác nhận (confirm dialog); bấm `#reset_sidebar_link` là thực thi ngay lập tức. |
| 5   | Đăng nhập cùng tài khoản `standard_user` trên 2 trình duyệt khác nhau (Chrome và Edge) để kiểm tra đồng bộ giỏ hàng qua server | **BỎ** | **AI bịa kiến trúc hệ thống:** SauceDemo là ứng dụng frontend demo lưu giỏ hàng cục bộ ở `localStorage`, không có backend đồng bộ giỏ hàng giữa các trình duyệt/phiên độc lập. |
| 6   | Bấm `Reset App State` xong kiểm tra người dùng tự động bị đăng xuất về trang Login (`https://www.saucedemo.com/`) | **BỎ** | **AI hiểu sai nghiệp vụ:** `Reset App State` chỉ xóa trạng thái giỏ hàng, không đăng xuất người dùng; URL vẫn giữ nguyên ở `/inventory.html` hoặc `/cart.html`. |

---

## 3. Biên bản Bắt lỗi AI (BẮT BUỘC — đối chiếu `Tests/AI_Generated_Draft.cs`)
> *(3 lỗi nghiêm trọng phát hiện trực tiếp trong file mẫu `Tests/AI_Generated_Draft.cs` khi đối chiếu DevTools trên `https://www.saucedemo.com/`)*

| STT | Loại lỗi (Locator bịa / Thread.Sleep / Assert sai nghiệp vụ) | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|--------------------------------------------------------------|-----------------------|--------------------------------------------------------|------------------|
| 1   | **Dùng `Thread.Sleep` (Anti-pattern)** | `Thread.Sleep(1000);` | Chờ cứng 1 giây sau khi bấm Burger Menu làm bộ test chậm và dễ flaky trên CI Headless khi hiệu ứng trượt menu chậm hơn. Ngoài ra vi phạm trực tiếp yêu cầu cấm `Thread.Sleep` của đề. | Xóa hoàn toàn `Thread.Sleep`; dùng `WebDriverWait` trong `BasePage.cs` và `BurgerMenuPage.OpenMenu()` chờ `WaitClickable(_resetAppStateLink)`. |
| 2   | **Bịa Locator không tồn tại & vi phạm POM** | `driver.FindElement(By.Id("reset-app-btn")).Click();` | Mở DevTools (`F12`) trên `saucedemo.com` kiểm tra nút **Reset App State** trong Sidebar: `id` thật là **`reset_sidebar_link`** (`data-test="reset-sidebar-link"`), không hề tồn tại `#reset-app-btn` → chạy thật văng `NoSuchElementException`. Đồng thời gọi `By.Id` trực tiếp trong Test vi phạm POM. | Đóng gói locator thật `private readonly By _resetAppStateLink = By.Id("reset_sidebar_link");` trong `Pages/BurgerMenuPage.cs`; file Test chỉ gọi `burgerMenu.ClickResetAppState()`. |
| 3   | **Assert sai nghiệp vụ thực tế** | `Assert.That(driver.Url, Is.EqualTo("https://www.saucedemo.com/"));` | Thao tác trực tiếp trên `saucedemo.com` cho thấy bấm **Reset App State** KHÔNG đăng xuất về trang Login (`https://www.saucedemo.com/`), mà giữ nguyên trang hiện tại (`/inventory.html`), xóa badge giỏ hàng về 0 và làm rỗng `/cart.html`. | Sửa lại assertion đúng nghiệp vụ trong `Tests/AI_Generated_Draft.cs`: kiểm tra `inventoryPage.CurrentUrl` vẫn chứa `"inventory.html"`, gọi `WaitForCartBadgeDisappear()`, assert badge = 0, sau `Refresh()` các nút quay về `Add to cart` và `/cart.html` có 0 sản phẩm. |

---

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [x] 1. Không còn `Thread.Sleep` trong toàn bộ dự án.
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên DevTools của `saucedemo.com` (ưu tiên `data-test` / `id`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (không assert lỏng lẻo hoặc bịa nội dung).
- [x] 5. Không hardcode URL/credentials/dữ liệu test (đã tách ra `appsettings.json` và `TestData/*.json`).
- [x] 6. Chạy xanh ổn định 3 lần liên tiếp ở cả local và Chrome headless CI.
