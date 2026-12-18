using Lab2_Selenium_Bank_Cloud_Tech.PageObjects;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Lab2_Selenium_Bank_Cloud_Tech.StepDefinitions
{
    [Binding]//рекнрол
    public class CustomerSortingStepDefinitions
    {
        private IWebDriver _driver = null!;

   
        private HomePage _homePage = null!;
        private BankManagerPage _bankManagerPage = null!;
        private CustomersPage _customersPage = null!;

        [BeforeScenario]
        public void Setup()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

            _homePage = new HomePage(_driver);
            _bankManagerPage = new BankManagerPage(_driver);
            _customersPage = new CustomersPage(_driver);
        }

        [AfterScenario]
        public void TearDown()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
            }
        }

        [Given(@"I navigate to the XYZ Bank homepage")]
        public void GivenINavigateToTheXYZBankHomepage()
        {
            _driver.Navigate().GoToUrl("https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login");
        }

        [When(@"I click on the Bank Manager Login button")]
        public void WhenIClickOnTheBankManagerLoginButton()
        {
            _homePage.ClickBankManagerLogin(); 
            Thread.Sleep(1000);
        }
       
        [When(@"I click on the Customers button")]
        public void WhenIClickOnTheCustomersButton()
        {
            _bankManagerPage.ClickCustomers(); 
            Thread.Sleep(1000);
        }

        [When(@"I click on the First Name column header")]
        public void WhenIClickOnTheFirstNameColumnHeader()
        {
            _customersPage.ClickFirstNameHeader(); 
            Thread.Sleep(1000);
        }

        [Then(@"the customer list should be sorted by First Name")]
        public void ThenTheCustomerListShouldBeSortedByFirstName()
        {
            List<string> actualNames = _customersPage.GetCustomerFirstNames();

           
            List<string> expectedNames = actualNames.OrderByDescending(n => n).ToList();

            Assert.That(actualNames, Is.EqualTo(expectedNames));
        }
    }
}