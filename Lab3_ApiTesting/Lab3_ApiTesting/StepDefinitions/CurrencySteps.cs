using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;

namespace Lab3_ApiTesting_RestSharp.StepDefinitions
{
    [Binding]
    public class CurrencySteps
    {
        private RestClient _client = null!;
        private RestResponse _response = null!;

        [Given(@"the Frankfurter Currency API is available")]
        public void GivenTheFrankfurterCurrencyApiIsAvailable()
        {
            _client = new RestClient("https://api.frankfurter.app");
        }

        [When(@"I request the latest exchange rate from ""(.*)"" to ""(.*)""")]
        public void WhenIRequestTheLatestExchangeRate(string baseCurrency, string targetCurrency)
        {
            var request = new RestRequest("/latest", Method.Get);
            request.AddQueryParameter("from", baseCurrency);
            request.AddQueryParameter("to", targetCurrency);

            _response = _client.Execute(request);
        }

        [Then(@"the currency response status code should be (\d+)")]
        public void ThenTheCurrencyResponseStatusCodeShouldBe(int expectedCode)
        {
            Assert.That((int)_response.StatusCode, Is.EqualTo(expectedCode));
        }

        [Then(@"the response should contain base currency ""(.*)"" and a positive rate for ""(.*)""")]
        public void ThenTheResponseShouldContainBaseCurrencyAndPositiveRate(string expectedBase, string targetCurrency)
        {
            var json = JObject.Parse(_response.Content!);
            string? actualBase = json["base"]?.ToString();
            decimal rate = json["rates"]?[targetCurrency]?.Value<decimal>() ?? 0m;

            Assert.That(actualBase, Is.EqualTo(expectedBase));
            Assert.That(rate, Is.GreaterThan(0m));
        }
    }
}