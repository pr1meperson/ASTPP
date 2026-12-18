using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections; 
using AnalaizerClassLibrary;
using System.Data;
namespace UnitTestCalcClass
{
    [TestClass]
    public class UnitTest1
    {
       
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DataSource(
    "System.Data.SqlClient",
    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=lab1CloudTech_CalculatorTests;Integrated Security=True",
    "TestCreateStack",
    DataAccessMethod.Sequential)]
        public void TestMethod1()
        {
     
            string expression = TestContext.DataRow["Expression"].ToString();
            string expectedString = TestContext.DataRow["ExpectedResult"].ToString();

            
            string[] expectedArray = expectedString.Split(',');

            AnalaizerClass.expression = expression;

  
            ArrayList actualList = AnalaizerClass.CreateStack();

 
            Assert.IsNotNull(actualList, "Метод повернув null.");
            Assert.AreEqual(expectedArray.Length, actualList.Count,
                $"Кількість елементів не співпадає для виразу: {expression}");

            for (int i = 0; i < expectedArray.Length; i++)
            {
                Assert.AreEqual(expectedArray[i], actualList[i].ToString(),
                    $"Помилка на позиції {i} для виразу: {expression}");
            }
        }
    }
}
