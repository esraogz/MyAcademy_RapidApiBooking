namespace BookingApp.DtoLayer.DTOs
{
    public class HotelDetailDto
    {
        public int HotelId { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Star { get; set; } 
        public double Latitude { get; set; } //Enlem
        public double Longitude { get; set; } //Boylam
        public double Score { get; set; }
        public string ScoreText { get; set; } = string.Empty;
        public int ReviewCount { get; set; }

        public List<string> PhotoUrls { get; set; } = new();
        public List<string> Facilities { get; set; } = new(); //Hizmetler
        public List<string> Highlights { get; set; } = new(); //"Otel Hakkında" yazısının altındaki "Şehir Merkezi, İş Seyahati İçin Uygun" mavi etiketleri için)

        //Kart özeti bilgileri için 
        public decimal TotalPrice { get; set; }
        public decimal ExcludedTaxAmount { get; set; } //Vergi dışında tutulan tutar
        public HotelSearchDto Search { get; set; } = new();


        //Uygun Odalar Listesi için
        public List<HotelRoomDto> Rooms { get; set; } = new();

    }
}
