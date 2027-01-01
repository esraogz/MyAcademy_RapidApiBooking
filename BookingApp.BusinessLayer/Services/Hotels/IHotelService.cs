using BookingApp.BusinessLayer.Base;
using BookingApp.DtoLayer.DTOs;

namespace BookingApp.BusinessLayer.Abstract.Hotels
{
    public interface IHotelService
    {
        Task<BaseResult<List<HotelCardDto>>> SearchHotelAsync(HotelSearchDto searchDto);
        Task<BaseResult<HotelDetailDto>> HotelDetailAsync(int hotelId,  HotelSearchDto searchDto);
    }
}
