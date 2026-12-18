using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;

namespace Lab2_Selenium_Bank_Cloud_Tech.PageObjects
{
    public class CustomersPage
    {
        private IWebDriver _driver;

        // ЛОКАТОРИ: Специфічні для таблиці клієнтів
        private readonly By firstNameHeader = By.XPath("//a[contains(text(), 'First Name')]");
        private readonly By customerNames = By.XPath("//table/tbody/tr/td[1]");

        public CustomersPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public void ClickFirstNameHeader()
        {
            _driver.FindElement(firstNameHeader).Click();
        }

        public List<string> GetCustomerFirstNames()
        {
            var elements = _driver.FindElements(customerNames);
            return elements.Select(e => e.Text).ToList();
        }
    }
}