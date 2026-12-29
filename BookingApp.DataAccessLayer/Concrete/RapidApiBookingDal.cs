using BookingApp.DataAccessLayer.Abstract;
using BookingApp.DataAccessLayer.Mappers;
using BookingApp.DtoLayer.DTOs;
using BookingApp.DtoLayer.Exceptions;
using System.Net;

namespace BookingApp.DataAccessLayer.Concrete
{
    public class RapidApiBookingDal(HttpClient _httpClient) : IBookingDal
    {
        public async Task<HotelDetailDto?> GetHotelDetailAsync(int hotelId, HotelSearchDto searchDto)
        {
            var currency = string.IsNullOrWhiteSpace(searchDto.Currency) ? "TRY" : searchDto.Currency;

            var url = $"/api/v1/hotels/getHotelDetails?hotel_id={hotelId}" +
                      $"&arrival_date={searchDto.CheckIn:yyyy-MM-dd}" +
                      $"&departure_date={searchDto.CheckOut:yyyy-MM-dd}" +
                      $"&adults={Math.Max(1, searchDto.AdultCount)}" +
                      $"&room_qty={Math.Max(1, searchDto.RoomCount)}" +
                      $"&currency_code={Uri.EscapeDataString(currency)}";

            if (searchDto.ChildCount > 0)
            {
                var ages = string.Join(",", Enumerable.Repeat(7, searchDto.ChildCount)); // Örn: 2 çocuk -> "7,7"
                url += $"&children_age={Uri.EscapeDataString(ages)}";
            }

            var json = await SendGetRequestAsync(url);
            return BookingJsonMapper.MapToHotelDetail(json, searchDto);
        }

        public async Task<List<HotelCardDto>> SearchHotelAsync(LocationDto locationDto, HotelSearchDto searchDto)
        {
            var currency = string.IsNullOrWhiteSpace(searchDto.Currency) ? "TRY" : searchDto.Currency;

            var url = $"/api/v1/hotels/searchHotels?dest_id={Uri.EscapeDataString(locationDto.DestId)}" +
                      $"&search_type={Uri.EscapeDataString(locationDto.DestType)}" +
                      $"&arrival_date={searchDto.CheckIn:yyyy-MM-dd}" +
                      $"&departure_date={searchDto.CheckOut:yyyy-MM-dd}" +
                      $"&adults={Math.Max(1, searchDto.AdultCount)}" +
                      $"&room_qty={Math.Max(1, searchDto.RoomCount)}" +
                      $"&page_number=1" +
                      $"&currency_code={Uri.EscapeDataString(currency)}";

            if (searchDto.ChildCount > 0)
            {
                var ages = string.Join(",", Enumerable.Repeat(7, searchDto.ChildCount)); // Örn: 2 çocuk -> "7,7"
                url += $"&children_age={Uri.EscapeDataString(ages)}";
            }

            var json = await SendGetRequestAsync(url);
            return BookingJsonMapper.MapToHotelCards(json, currency);
        }

        public async Task<LocationDto?> SearchLocationAsync(string city)
        {
            var encodedCity = Uri.EscapeDataString(city.Trim());
            var json = await SendGetRequestAsync($"/api/v1/hotels/searchDestination?query={encodedCity}");
            return BookingJsonMapper.MapToLocationDto(json);
        }

        private async Task<string> SendGetRequestAsync(string relativeUrl)
        {
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync(relativeUrl);
            }
            catch (TaskCanceledException ex)
            {
                throw new ExternalServiceException("Otel servisi zaman aşımına uğradı", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new ExternalServiceException("Otel servisine bağlanırken ağ hatası oluştu", ex);
            }

            using (response)
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
                    throw new ExternalApiAuthException("Rapid Api anahtarı geçersiz veya yetkisiz erişim");

                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                    throw new ExternalApiQuotaException("RapidAPI aylık/saatlik istek kotası doldu.");

                if (!response.IsSuccessStatusCode)
                    throw new ExternalServiceException($"Rapid Api başarısız durum kodu döndü -> {(int)response.StatusCode} : {response.StatusCode}");

                return await response.Content.ReadAsStringAsync();
            }
        }
    }
}
