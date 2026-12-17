using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.Exam.De09.Tests;

// [LEGACY CODE - CẦN TÁI CẤU TRÚC]
public class LegacyResetStateTests
{
    private IWebDriver _driver = null!;

    [SetUp]
    public void Setup()
    {
        _driver = new ChromeDriver();
    }

    [Test]
    public void ResetState_Legacy()
    {
        _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        _driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        _driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        _driver.FindElement(By.Id("login-button")).Click();
        Thread.Sleep(1500);

        _driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack")).Click();
        _driver.FindElement(By.Id("react-burger-menu-btn")).Click();
        Thread.Sleep(1000);
        _driver.FindElement(By.Id("reset_sidebar_link")).Click();
        Thread.Sleep(1000);

        Assert.That(_driver.FindElements(By.ClassName("shopping_cart_badge")).Count, Is.EqualTo(0));
    }

    [TearDown]
    public void TearDown()
    {
        _driver?.Quit();
        _driver?.Dispose();
    }
}
