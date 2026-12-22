namespace BookingApp.DtoLayer.DTOs
{
    public class HotelCardDto
    {
        public int HotelId { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;
        public int Star { get; set; }
        public double Score { get; set; } //Kullanıcının puanları 8.7 olan
        public string ScoreText { get; set; } = string.Empty;
        public string AddressSummary { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ReviewCount { get; set; }
        public decimal TotalPrice { get; set; }
        public string Currency { get; set; } = string.Empty;
        public List<string> FeatureTags { get; set; } = new(); //Kahvaltı dahil ücretsiz iptal gibi özet alanların listesi. Apiden bu yanıt özet liste şeklinde dönüyor.
        public bool HasFreeCancellation { get; set; }
        public bool HasBreakfastIncluded { get; set; }
        public decimal ExcludedTaxAmount { get; set; } //Vergi dışında tutulan tutar
        public string DistanceFromCenter { get; set; } = string.Empty;
        public bool IsPopular { get; set; }
    }
}
