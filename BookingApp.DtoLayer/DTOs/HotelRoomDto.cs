namespace BookingApp.DtoLayer.DTOs
{
    public class HotelRoomDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;
        public string BedTypes { get; set; } = string.Empty;
        public int MaxGuests { get; set; }
        public List<string> Perks { get; set; } = new();
        public string CancellationPolicy { get; set; } = string.Empty;
        public bool HasFreeCancellation { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = string.Empty;
        public decimal ExcludedTaxAmount { get; set; } //Vergi dışında tutulan tutar
        public bool IsFeatured { get; set; }

    }
}
