using OpenQA.Selenium;

namespace Lab2_Selenium_Bank_Cloud_Tech.PageObjects
{
    public class BankManagerPage
    {
        private IWebDriver _driver;

       
        private readonly By customersBtn = By.XPath("//button[@ng-click='showCust()']");

        public BankManagerPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void ClickCustomers()
        {
            _driver.FindElement(customersBtn).Click();
        }
    }
}
