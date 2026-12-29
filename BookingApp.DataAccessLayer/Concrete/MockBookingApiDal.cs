using BookingApp.DataAccessLayer.Abstract;
using BookingApp.DataAccessLayer.Mappers;
using BookingApp.DtoLayer.DTOs;

namespace BookingApp.DataAccessLayer.Concrete
{
    public class MockBookingApiDal : IBookingDal
    {
        public async Task<HotelDetailDto?> GetHotelDetailAsync(int hotelId, HotelSearchDto searchDto)
        {
            var json = await ReadMockFileAsync("mock-hotel-detail.json");
            return BookingJsonMapper.MapToHotelDetail(json, searchDto);
        }

        public async Task<List<HotelCardDto>> SearchHotelAsync(LocationDto locationDto, HotelSearchDto searchDto)
        {
            var json = await ReadMockFileAsync("mock-hotels.json");
            return BookingJsonMapper.MapToHotelCards(json, searchDto.Currency);
        }

        public async Task<LocationDto?> SearchLocationAsync(string city)
        {
            if (city.Contains("xyz", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            var json = await ReadMockFileAsync("mock-locations.json");
            return BookingJsonMapper.MapToLocationDto(json);
        }

        private static async Task<string> ReadMockFileAsync(string fileName)
        {
            await Task.Delay(500);
            var filePath = Path.Combine(AppContext.BaseDirectory, "MockData", fileName);
            if(!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Mock veri dosyası bulunamadı", filePath);
            }
            return await File.ReadAllTextAsync(filePath);
        }
    }
}
