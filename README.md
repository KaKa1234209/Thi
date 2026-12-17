# SauceDemo.Exam.De09 — Đề 09: Reset App State & Cart Persistence

![Automated Tests CI](https://github.com/KaKa1234209/Thi/actions/workflows/tests.yml/badge.svg)

## 1. Giới thiệu
- **Môn học:** Kiểm thử nâng cao cùng AI (.NET) (`SOF3091`) — FPT Polytechnic
- **Chủ đề:** Kiểm thử Tính năng Reset App State & Duy trì Trạng thái Giỏ hàng (`DE-09`)
- **Trang kiểm thử:** `https://www.saucedemo.com/`
- **Thành viên nhóm (4 thành viên):**
  - **Thành viên 1 (Leader / POM Architect):** `@KaKa1234209` — Thiết kế POM (`BasePage`, `LoginPage`, `BurgerMenuPage`, `InventoryPage`, `CartPage`), khởi tạo Repo & quản lý Pull Request.
  - **Thành viên 2 (Automation & Explicit Wait):** `@A7-Vn` (Trọng Nhất) — Tái cấu trúc `LegacyResetStateTests.cs`, xóa `Thread.Sleep`, tự động hóa 4 luồng Cart Persistence & Reset App State.
  - **Thành viên 3 (Data-Driven, Parallel & Reporting):** `@quanvmtb02306-prog` (Vũ Minh Quân) & `@Minhkubeo` — Mở rộng 6 kịch bản JSON (`TestData/reset_state_cases.json`), `[TestCaseSource]`, bật chạy song song `[Parallelizable(ParallelScope.Fixtures)]`, logging & chụp ảnh tự động khi FAIL (`BaseTest.cs`).
  - **Thành viên 4 (AI Audit, CI/CD & Docs):** Nhóm hoàn thiện thẩm định AI (`AI_Audit_Report.md`, `AI_Generated_Draft.cs`), GitHub Actions CI (`.github/workflows/tests.yml`), đóng gói báo cáo & `README.md`.

---

## 2. Công nghệ & Kiến trúc
- **.NET 8 / C#**
- **NUnit 4** + `NUnit3TestAdapter` (`[TestCaseSource]`, `[Parallelizable(ParallelScope.Fixtures)]`)
- **Selenium WebDriver 4** + `WebDriverWait` (chờ tường minh — **0 lệnh `Thread.Sleep`**)
- **Page Object Model (POM):** Toàn bộ locator đặt `private` trong thư mục `Pages/`
- **GitHub Actions CI:** Tự động build & chạy test Chrome Headless trên `push` và `pull_request` vào `main`, tự động upload artifact `.trx` và ảnh lỗi `screenshots/`.

### Cấu trúc thư mục
```text
.
├── .github/workflows/tests.yml         # Pipeline GitHub Actions CI (Headless + Upload Artifact .trx)
├── Config/TestSettings.cs              # Đọc cấu hình từ appsettings.json & biến môi trường HEADLESS
├── Models/ResetStateCase.cs            # Model cho dữ liệu kiểm thử Data-Driven JSON
├── Pages/
│   ├── BasePage.cs                     # Lớp cơ sở chứa WebDriverWait (WaitVisible, WaitClickable, WaitInvisible...)
│   ├── LoginPage.cs                    # Page Object trang đăng nhập
│   ├── BurgerMenuPage.cs               # Page Object Burger Menu (Reset App State, Logout)
│   ├── InventoryPage.cs                # Page Object trang danh sách sản phẩm (/inventory.html)
│   └── CartPage.cs                     # Page Object trang giỏ hàng (/cart.html)
├── TestData/
│   ├── reset_state_cases.json          # 6 kịch bản Data-Driven (0, 1, 2, 3, 6 sản phẩm & Reset từ trang Cart)
│   └── ResetStateDataProvider.cs       # Nạp dữ liệu JSON cho [TestCaseSource]
├── Tests/
│   ├── AssemblyInfo.cs                 # Bật chạy song song theo class (ParallelScope.Fixtures)
│   ├── BaseTest.cs                     # Khởi tạo ChromeDriver, ghi log tiến trình, tự chụp ảnh khi FAIL
│   ├── LegacyResetStateTests.cs        # 4 kịch bản E2E Cart Persistence & Reset App State (đã bỏ Thread.Sleep)
│   ├── ResetStateDataDrivenTests.cs    # 6 test case chạy Data-Driven từ JSON
│   └── AI_Generated_Draft.cs           # Đã thẩm định bắt 3 lỗi AI và tái cấu trúc chuẩn POM
├── screenshots/                        # Ảnh minh chứng 3 lần chạy xanh, .trx, PR merged, CI xanh
├── AI_Audit_Report.md                  # Báo cáo thẩm định AI (Prompt, bảng GIỮ/BỎ/SỬA, bắt lỗi AI)
├── appsettings.json                    # Cấu hình BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize
└── SauceDemo.Exam.De09.csproj
```

---

## 3. Hướng dẫn chạy kiểm thử

### Chạy bình thường (có giao diện Chrome) & xuất báo cáo `.trx`
```bash
dotnet restore
dotnet build
dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

### Chạy chế độ Headless giống CI
**Trên Linux / macOS / Git Bash:**
```bash
HEADLESS=true dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

**Trên Windows PowerShell:**
```powershell
$env:HEADLESS="true"; dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults; Remove-Item Env:HEADLESS
```

---

## 4. Báo cáo thẩm định AI
Xem chi tiết Prompt, bảng chọn lọc **GIỮ / BỎ / SỬA** và biên bản bắt 3 lỗi trong `Tests/AI_Generated_Draft.cs` tại [AI_Audit_Report.md](./AI_Audit_Report.md).

---

## 5. Kết quả kiểm thử & Ảnh minh họa
Bộ kiểm thử gồm **11 test case** (4 luồng E2E trong `LegacyResetStateTests`, 6 kịch bản Data-Driven từ JSON trong `ResetStateDataDrivenTests`, và 1 test case tái cấu trúc từ `AI_Generated_Draft`) chạy song song theo class (`ParallelScope.Fixtures`) và ổn định **3 lần liên tiếp đều XANH** ở chế độ Chrome Headless:

- **Kết quả chạy xanh 3 lần liên tiếp & báo cáo `.trx`:**
  ![Run 3 Times Pass](screenshots/run-3-times-pass.png)
- **Pull Requests đã Merge & GitHub Actions CI XANH:**
  - *(Chụp bổ sung ảnh PR merged & tab Actions XANH trên GitHub sau khi push PR cuối lưu vào thư mục `screenshots/`)*
