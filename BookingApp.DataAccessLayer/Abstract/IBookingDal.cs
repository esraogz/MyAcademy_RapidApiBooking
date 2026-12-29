using BookingApp.DtoLayer.DTOs;

namespace BookingApp.DataAccessLayer.Abstract
{
    public interface IBookingDal
    {
        public Task<LocationDto?> SearchLocationAsync(string city);
        public Task<List<HotelCardDto>> SearchHotelAsync(LocationDto locationDto, HotelSearchDto searchDto);
        public Task<HotelDetailDto?> GetHotelDetailAsync(int hotelId, HotelSearchDto searchDto);
    }
}