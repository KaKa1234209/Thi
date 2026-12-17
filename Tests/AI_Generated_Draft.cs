using NUnit.Framework;
using OpenQA.Selenium;

namespace SauceDemo.Exam.De09.Tests;

// [AI GENERATED DRAFT - CẦN THẨM ĐỊNH & BẮT LỖI AI (Y7)]
public class AI_Generated_ResetStateDraft
{
    public void ResetApp_AIDraft(IWebDriver driver)
    {
        driver.FindElement(By.Id("react-burger-menu-btn")).Click();
        Thread.Sleep(1000); // AI lỗi 1: Thread.Sleep

        // AI lỗi 2: Bịa locator #reset-app-btn (thực tế: #reset_sidebar_link)
        driver.FindElement(By.Id("reset-app-btn")).Click();

        // AI lỗi 3: Assert sai nghiệp vụ (Reset App State KHÔNG đăng xuất về trang Login)
        Assert.That(driver.Url, Is.EqualTo("https://www.saucedemo.com/"));
    }
}
