namespace BookingApp.DtoLayer.OptionSettings
{
    public class RapidApiSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string Host {  get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public bool UseMockData { get; set; }
    }
}
