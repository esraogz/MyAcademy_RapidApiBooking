using System.Text.Json.Serialization;
namespace BookingApp.DataAccessLayer.ExternalModels
{
    internal class ExternalLocationModel
    {
        [JsonPropertyName("dest_id")]
        public string? DestId { get; set; }

        [JsonPropertyName("dest_type")]
        public string? DestType { get; set; }

        [JsonPropertyName("city_name")]
        public string? CityName { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }
}
