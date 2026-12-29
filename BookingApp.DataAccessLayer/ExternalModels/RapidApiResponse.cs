using System.Text.Json.Serialization;
namespace BookingApp.DataAccessLayer.ExternalModels
{
    internal class RapidApiResponse<T>
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("data")]
        public T? Data { get; set; }
    }
}
