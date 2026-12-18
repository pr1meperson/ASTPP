using OpenQA.Selenium;

namespace Lab2_Selenium_Bank_Cloud_Tech.PageObjects
{
    public class HomePage
    {
        private IWebDriver _driver;

        private readonly By managerLoginBtn = By.XPath("//button[@ng-click='manager()']");

        public HomePage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void ClickBankManagerLogin()
        {
            _driver.FindElement(managerLoginBtn).Click();
        }
    }
}
