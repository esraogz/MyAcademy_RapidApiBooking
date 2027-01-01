using BookingApp.BusinessLayer.Base;
using BookingApp.DataAccessLayer.Abstract;
using BookingApp.DtoLayer.DTOs;
using FluentValidation;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Security;

namespace BookingApp.BusinessLayer.Abstract.Hotels
{
    public class HotelService(IBookingDal bookingDal,
                              IValidator<HotelSearchDto> validator,
                              IMemoryCache cache,
                              ILogger<HotelService> logger) : IHotelService
    {
        public async Task<BaseResult<HotelDetailDto>> HotelDetailAsync(int hotelId, HotelSearchDto searchDto)
        {
            if (hotelId <= 0)
            {
                return BaseResult<HotelDetailDto>.Fail("Geçersiz otel bilgisi");
            }

            if (searchDto.CheckOut.Date <= searchDto.CheckIn.Date)
            {
                return BaseResult<HotelDetailDto>.Fail("Çıkış tarihi giriş tarihinden küçük veya eşit olamaz");
            }

            var stopWatch = Stopwatch.StartNew();

            var detailCacheKey = $"detail:{hotelId}:{searchDto.CheckIn:yyyy-MM-dd}:{searchDto.CheckOut:yyyy-MM-dd}:{searchDto.AdultCount}:{searchDto.ChildCount}:{searchDto.RoomCount}:{searchDto.Currency.Trim().ToUpperInvariant()}";

            if (!cache.TryGetValue(detailCacheKey, out HotelDetailDto? detail))
            {
                detail = await bookingDal.GetHotelDetailAsync(hotelId, searchDto);
                if (detail is null)
                {
                    return BaseResult<HotelDetailDto>.Fail("Otel detayları bulunamadı");
                }

                cache.Set(detailCacheKey, detail, TimeSpan.FromMinutes(30));

                logger.LogInformation("Otel Detayları API'den çekildi. (Cache MISS). Otel Id: {HotelId}, Süre: {ElapsedMs} ms ", hotelId, stopWatch.ElapsedMilliseconds);
            }
            else
            {
                logger.LogInformation("Otel Detayları RAM'den çekildi. (Cache HIT). Otel Id: {HotelId}, Süre: {ElapsedMs} ms ", hotelId, stopWatch.ElapsedMilliseconds);
            }



            return BaseResult<HotelDetailDto>.Success(detail);
        }

        public async Task<BaseResult<List<HotelCardDto>>> SearchHotelAsync(HotelSearchDto searchDto)
        {
            var validationResult = validator.Validate(searchDto);
            if (!validationResult.IsValid)
            {
                return BaseResult<List<HotelCardDto>>.Fail(validationResult.Errors);
            }

            var stopWatch = Stopwatch.StartNew();

            var normalizedCity = searchDto.City.Trim().ToLowerInvariant();
            var locationCacheKey = $"loc:{normalizedCity}";

            if (!cache.TryGetValue(locationCacheKey, out LocationDto? location) || location is null)  //Ramda kayıtlı veri var mı yok mu onu kontrol ediyoruz. Eğer yoksa if bloğuna giriyor
            {
                location = await bookingDal.SearchLocationAsync(normalizedCity);

                if (location is null)
                {
                    return BaseResult<List<HotelCardDto>>.Fail("Aradığınız şehir/bölge bulunamadı");
                }

                cache.Set(locationCacheKey, location, TimeSpan.FromHours(24));

                //Log kayıtları

                logger.LogInformation("Lokasyon API'den çekildi (Cache MISS). Şehir : {City}, DestId: {DestId}", normalizedCity, location.DestId);
            }
            else
            {
                logger.LogInformation("Lokasyon RAM'den çekildi (Cache HIT). Şehir: {City}, DestId: {DestId}", normalizedCity, location.DestId);
            }
            var currency = searchDto.Currency.Trim().ToLowerInvariant();
            var hotelsCacheKey = $"hotels: {location.DestId}: {searchDto.CheckIn:yyyy-MM-dd}:{searchDto.CheckOut:yyyy-MM-dd} : {searchDto.AdultCount}: {searchDto.ChildCount}:{searchDto.RoomCount}:{currency}";

            if (!cache.TryGetValue(hotelsCacheKey, out List<HotelCardDto>? hotels))
            {

                hotels = await bookingDal.SearchHotelAsync(location, searchDto);
                cache.Set(hotelsCacheKey, hotels, TimeSpan.FromMinutes(15));

                logger.LogInformation("Otel bilgileri API'den çekildi (Cache MISS). Şehir: {City}, Adet: {Count}, Süre: {ElapsedMs} ms", normalizedCity, hotels.Count, stopWatch.ElapsedMilliseconds);
            }
            else
            {
                logger.LogInformation("Otel bilgileri RAM'den çekildi (Cache HIT). Şehir: {City}, Adet: {Count}, Süre: {ElapsedMs} ms", normalizedCity, hotels.Count, stopWatch.ElapsedMilliseconds);
            }



            return BaseResult<List<HotelCardDto>>.Success(hotels);
        }
    }
}
