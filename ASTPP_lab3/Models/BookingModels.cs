using Newtonsoft.Json;

namespace Lab3_ApiTesting_RestSharp.Models
{
    public class BookingDates
    {
        [JsonProperty("checkin")]
        public string Checkin { get; set; } = string.Empty;

        [JsonProperty("checkout")]
        public string Checkout { get; set; } = string.Empty;
    }

    public class Booking
    {
        [JsonProperty("firstname")]
        public string Firstname { get; set; } = string.Empty;

        [JsonProperty("lastname")]
        public string Lastname { get; set; } = string.Empty;

        [JsonProperty("totalprice")]
        public int Totalprice { get; set; }

        [JsonProperty("depositpaid")]
        public bool Depositpaid { get; set; }

        [JsonProperty("bookingdates")]
        public BookingDates Bookingdates { get; set; } = new();

        [JsonProperty("additionalneeds")]
        public string Additionalneeds { get; set; } = string.Empty;
    }

    public class CreateBookingResponse
    {
        [JsonProperty("bookingid")]
        public int BookingId { get; set; }

        [JsonProperty("booking")]
        public Booking Booking { get; set; } = new();
    }

    public class AuthResponse
    {
        [JsonProperty("token")]
        public string Token { get; set; } = string.Empty;
    }
}