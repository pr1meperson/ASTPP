using Lab3_ApiTesting_RestSharp.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Reqnroll;
using RestSharp;
using System.Net;

namespace Lab3_ApiTesting_RestSharp.StepDefinitions
{
    [Binding]
    public class RestfulBookerSteps
    {
        private readonly RestClient _client;
        private RestResponse _response = null!;
        private int _bookingId;

        public RestfulBookerSteps()
        {
            _client = new RestClient("https://restful-booker.herokuapp.com");
        }

        private string GetAuthToken()
        {
            var request = new RestRequest("/auth", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(new { username = "admin", password = "password123" });

            var authResponse = _client.Execute(request);
            Assert.That(authResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var data = JsonConvert.DeserializeObject<AuthResponse>(authResponse.Content!);
            return data!.Token;
        }

        private RestResponse CreateBookingHelper(string firstName, string lastName, int price)
        {
            var request = new RestRequest("/booking", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");

            var newBooking = new Booking
            {
                Firstname = firstName,
                Lastname = lastName,
                Totalprice = price,
                Depositpaid = true,
                Bookingdates = new BookingDates { Checkin = "2026-11-24", Checkout = "2026-11-30" },
                Additionalneeds = "Breakfast"
            };

            request.AddJsonBody(newBooking);
            var response = _client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK && !string.IsNullOrEmpty(response.Content))
            {
                var created = JsonConvert.DeserializeObject<CreateBookingResponse>(response.Content);
                _bookingId = created!.BookingId;
            }

            return response;
        }

        [Given(@"a booking exists for ""(.*)"" ""(.*)"" with price (\d+)")]
        public void GivenABookingExistsForWithPrice(string firstName, string lastName, int price)
        {
            var res = CreateBookingHelper(firstName, lastName, price);
            Assert.That(res.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [When(@"I request all booking IDs")]
        public void WhenIRequestAllBookingIds()
        {
            var request = new RestRequest("/booking", Method.Get);
            request.AddHeader("Accept", "application/json");
            _response = _client.Execute(request);
        }

        [Then(@"the list of booking IDs should not be empty")]
        public void ThenTheListOfBookingIdsShouldNotBeEmpty()
        {
            var ids = JArray.Parse(_response.Content!);
            Assert.That(ids.Count, Is.GreaterThan(0));
        }

        [When(@"I create a new booking with firstname ""(.*)"" and lastname ""(.*)"" and price (\d+)")]
        public void WhenICreateANewBooking(string firstName, string lastName, int price)
        {
            _response = CreateBookingHelper(firstName, lastName, price);
        }

        [Then(@"the created booking should have firstname ""(.*)"" and price (\d+)")]
        public void ThenTheCreatedBookingShouldHaveFirstnameAndPrice(string expectedName, int expectedPrice)
        {
            var created = JsonConvert.DeserializeObject<CreateBookingResponse>(_response.Content!);
            Assert.That(created!.Booking.Firstname, Is.EqualTo(expectedName));
            Assert.That(created.Booking.Totalprice, Is.EqualTo(expectedPrice));
        }

        [When(@"I get the booking by its ID")]
        public void WhenIGetTheBookingByItsId()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");
            _response = _client.Execute(request);
        }

        [Then(@"the retrieved booking should have firstname ""(.*)"" and price (\d+)")]
        public void ThenTheRetrievedBookingShouldHaveFirstnameAndPrice(string expectedName, int expectedPrice)
        {
            var booking = JsonConvert.DeserializeObject<Booking>(_response.Content!);
            Assert.That(booking!.Firstname, Is.EqualTo(expectedName));
            Assert.That(booking.Totalprice, Is.EqualTo(expectedPrice));
        }

        [When(@"I update the booking to ""(.*)"" ""(.*)"" with price (\d+)")]
        public void WhenIUpdateTheBooking(string firstName, string lastName, int price)
        {
            string token = GetAuthToken();
            var request = new RestRequest($"/booking/{_bookingId}", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={token}");

            var updatedBooking = new Booking
            {
                Firstname = firstName,
                Lastname = lastName,
                Totalprice = price,
                Depositpaid = true,
                Bookingdates = new BookingDates { Checkin = "2026-11-24", Checkout = "2026-12-01" },
                Additionalneeds = "Dinner"
            };
            
            request.AddJsonBody(updatedBooking);
            _response = _client.Execute(request);
        }

        [When(@"I partially update the booking firstname to ""(.*)""")]
        public void WhenIPartiallyUpdateTheBookingFirstname(string newFirstName)
        {
            string token = GetAuthToken();
            var request = new RestRequest($"/booking/{_bookingId}", Method.Patch);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={token}");

            request.AddJsonBody(new { firstname = newFirstName });
            _response = _client.Execute(request);
        }

        [When(@"I delete the booking")]
        public void WhenIDeleteTheBooking()
        {
            string token = GetAuthToken();
            var request = new RestRequest($"/booking/{_bookingId}", Method.Delete);
            request.AddHeader("Cookie", $"token={token}");
            _response = _client.Execute(request);
        }

        [When(@"I try to update the booking without a token")]
        public void WhenITryToUpdateWithoutAToken()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Patch);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(new { firstname = "Hacker" });

            _response = _client.Execute(request);
        }

        [Then(@"the response status code should be (\d+)")]
        public void ThenTheResponseStatusCodeShouldBe(int expectedStatusCode)
        {
            Assert.That((int)_response.StatusCode, Is.EqualTo(expectedStatusCode));
        }
    }
}