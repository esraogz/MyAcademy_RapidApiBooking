using System.ComponentModel.Design;

namespace BookingApp.DtoLayer.DTOs
{
    public class HotelSearchDto
    {
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public string Currency { get; set; } = string.Empty;
        public int AdultCount { get; set; }
        public int ChildCount { get; set; }
        public int RoomCount { get; set; }
        public int NightCount => (CheckOut.Date-CheckIn.Date).Days;
        
        
    }
}
