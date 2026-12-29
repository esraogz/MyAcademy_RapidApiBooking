using BookingApp.DataAccessLayer.ExternalModels;
using BookingApp.DtoLayer.DTOs;
using BookingApp.DtoLayer.Exceptions;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;

namespace BookingApp.DataAccessLayer.Mappers
{
    internal static class BookingJsonMapper
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true //Apinin ve C# propertylerinin büyük küçük harfe duyarlılığını kaldırdık. 
        };

        public static LocationDto? MapToLocationDto(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) //Bu "" şeklinde boş stringleri de yakalıyor == null yaparsak bunları kaçırırz.
            {
                return null;
            }
            try
            {
                var response = JsonSerializer.Deserialize<RapidApiResponse<List<ExternalLocationModel>>>(json, JsonOptions);
                if (response?.Data is null || response.Data.Count == 0)
                {
                    return null;
                }

                var selected = response.Data.FirstOrDefault(x =>
                              string.Equals(x.DestType, "city", StringComparison.OrdinalIgnoreCase)) //ı-i kurallarını karıştırma sadece ingilizce karakter tablosuna bak demek
                              ?? response.Data.First();

                if (string.IsNullOrWhiteSpace(selected.DestId))
                {
                    return null;
                }
                else
                {
                    return new LocationDto
                    {
                        DestId = selected.DestId,
                        DestType = (selected.DestType ?? "CITY").ToUpperInvariant(),
                        CityName = !string.IsNullOrWhiteSpace(selected.CityName) ? selected.CityName : (selected.Name ?? string.Empty)

                    };
                }
            }
            catch (JsonException ex)
            {
                throw new ExternalServiceException("Lokasyon JSON verisi okunamadı", ex);
            }

        }

        public static List<HotelCardDto> MapToHotelCards(string json, string fallbackCurrency = "TRY")
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<HotelCardDto>();
            }

            try
            {
                var response = JsonSerializer.Deserialize<RapidApiResponse<ExternalHotelSearchData>>(json, JsonOptions);
                if (response?.Data?.Hotels is null || response?.Data?.Hotels.Count == 0)
                {
                    return new List<HotelCardDto>();
                }

                var hotelList = new List<HotelCardDto>();
                foreach (var item in response.Data.Hotels)
                {
                    var prop = item.Property;
                    var label = item.AccessibilityLabel ?? string.Empty;

                    if (prop is null) continue;

                    var reviewScore = prop.ReviewScore ?? 0;
                    var reviewCount = prop.ReviewCount ?? 0;
                    var star = (prop.PropertyClass ?? 0) > 0 ? prop.PropertyClass ?? 0 : (prop.AccuratePropertyClass ?? 0);

                    var hasFreeCancel = label.Contains("Free cancellation", StringComparison.OrdinalIgnoreCase);
                    var hasBreakfast = label.Contains("Breakfast included", StringComparison.OrdinalIgnoreCase);

                    var tags = new List<string>();

                    if (prop.PriceBreakdown?.BenefitBadges is not null)
                    {
                        foreach (var badge in prop.PriceBreakdown.BenefitBadges)
                        {
                            if (!string.IsNullOrWhiteSpace(badge.Text))
                            {
                                tags.Add(badge.Text);
                            }
                        }
                    }

                    if (hasFreeCancel)
                    {
                        tags.Add("Ücretsiz İptal");
                    }
                    if (hasBreakfast)
                    {
                        tags.Add("Kahvaltı dahil");
                    }

                    var card = new HotelCardDto
                    {
                        Star = star,
                        ReviewCount = reviewCount,
                        Score = reviewScore,
                        HasFreeCancellation = hasFreeCancel,
                        HasBreakfastIncluded = hasBreakfast,

                        HotelId = item.HotelId,
                        HotelName = prop.Name ?? "İsimsiz Otel",
                        ScoreText = !string.IsNullOrWhiteSpace(prop.ReviewScoreWord) ? prop.ReviewScoreWord : "Yeni Otel",
                        AddressSummary = prop.WishListName ?? string.Empty,
                        Description = (prop.RecommendedUnitLabel ?? string.Empty).Replace("<b>", "").Replace("</b>", ""),
                        PhotoUrl = prop.PhotoUrls?.ElementAtOrDefault(1) ?? prop.PhotoUrls?.FirstOrDefault() ?? "/images/default-hotel.jpg",

                        TotalPrice = prop.PriceBreakdown?.GrossPrice?.Value ?? 0,
                        ExcludedTaxAmount = prop.PriceBreakdown?.ExcludedPrice?.Value ?? 0,
                        Currency = prop.PriceBreakdown?.GrossPrice?.Currency ?? fallbackCurrency,

                        IsPopular = reviewScore >= 8.5 && reviewCount >= 1000,
                        DistanceFromCenter = label.Split('\n').FirstOrDefault(x => x.Contains("downtown", StringComparison.OrdinalIgnoreCase))?.Trim() ?? string.Empty,

                        FeatureTags = tags

                    };
                    hotelList.Add(card);
                }

                return hotelList;
            }
            catch (JsonException ex)
            {
                throw new ExternalServiceException("Otel Listesi Json Verisi Okunamadı", ex);
            }
        }


        public static HotelDetailDto? MapToHotelDetail(string json, HotelSearchDto searchDto)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                var response = JsonSerializer.Deserialize<RapidApiResponse<ExternalHotelDetailData>>(json, JsonOptions);
                var data = response?.Data;

                if (data is null)
                {
                    return null;
                }

                // 1. Otel imkanları (Facilities)
                var facilities = new List<string>();
                if (data.FacilitiesBlock?.Facilities is not null)
                {
                    foreach (var item in data.FacilitiesBlock.Facilities)
                    {
                        if (!string.IsNullOrWhiteSpace(item.Name) && !facilities.Contains(item.Name))
                        {
                            facilities.Add(item.Name);
                        }
                    }
                }

                // 2. Öne çıkan etiketler (Highlights)
                var highlights = new List<string>();
                if (data.PropertyHighlights is not null)
                {
                    foreach (var item in data.PropertyHighlights)
                    {
                        if (!string.IsNullOrWhiteSpace(item.Name) && !highlights.Contains(item.Name))
                        {
                            highlights.Add(item.Name);
                        }
                    }
                }

                // 3. Galeri fotoğrafları ve açıklama (Rooms sözlüğünden)
                var photoUrls = new List<string>();
                var description = string.Empty;

                if (data.Rooms is not null)
                {
                    foreach (var roomEntry in data.Rooms.Values)
                    {
                        if (string.IsNullOrWhiteSpace(description) && !string.IsNullOrWhiteSpace(roomEntry.Description))
                        {
                            description = roomEntry.Description;
                        }

                        if (roomEntry.Photos is not null)
                        {
                            foreach (var photo in roomEntry.Photos)
                            {
                                var url = photo.UrlMax1280 ?? photo.UrlOriginal;
                                if (!string.IsNullOrWhiteSpace(url) && !photoUrls.Contains(url))
                                {
                                    photoUrls.Add(url);
                                }
                            }
                        }
                    }
                }

                if (photoUrls.Count == 0)
                {
                    photoUrls.Add("/images/default-hotel.jpg");
                }

                // 4. Uygun Odalar listesi (Blocks dizisinden)
                var roomList = new List<HotelRoomDto>();
                if (data.Blocks is not null)
                {
                    foreach (var block in data.Blocks)
                    {
                        ExternalRoomDetail? roomDetail = null;
                        data.Rooms?.TryGetValue(block.RoomId.ToString(), out roomDetail);

                        var perks = new List<string>();
                        if (roomDetail?.Highlights is not null)
                        {
                            foreach (var h in roomDetail.Highlights)
                            {
                                if (!string.IsNullOrWhiteSpace(h.TranslatedName))
                                {
                                    perks.Add(h.TranslatedName);
                                }
                            }
                        }

                        if (block.BreakfastIncluded == 1)
                        {
                            perks.Add("Kahvaltı Dahil");
                        }

                        var roomDto = new HotelRoomDto
                        {
                            Id = block.RoomId,
                            Name = block.RoomName ?? "Standart Oda",
                            PhotoUrl = roomDetail?.Photos?.FirstOrDefault()?.UrlMax1280 ?? photoUrls.FirstOrDefault() ?? "/images/default-hotel.jpg",
                            BedTypes = roomDetail?.BedConfigurations?.FirstOrDefault()?.BedTypes?.FirstOrDefault()?.NameWithCount ?? "Çift Kişilik Yatak",
                            MaxGuests = block.MaxAdults ?? searchDto.AdultCount,
                            Perks = perks,
                            HasFreeCancellation = block.Refundable == 1,
                            CancellationPolicy = block.PaymentTerms?.Cancellation?.TypeTranslation ?? (block.Refundable == 1 ? "Ücretsiz İptal" : "İade Edilmez"),
                            Price = block.ProductPriceBreakdown?.GrossAmount?.Value ?? data.ProductPriceBreakdown?.GrossAmount?.Value ?? 0,
                            ExcludedTaxAmount = block.ProductPriceBreakdown?.ExcludedAmount?.Value ?? data.ProductPriceBreakdown?.ExcludedAmount?.Value ?? 0,
                            Currency = block.ProductPriceBreakdown?.GrossAmount?.Currency ?? data.ProductPriceBreakdown?.GrossAmount?.Currency ?? searchDto.Currency,
                            IsFeatured = roomList.Count == 0
                        };

                        roomList.Add(roomDto);
                    }
                }

                var hotelName = data.HotelName ?? data.RawData?.Name ?? "İsimsiz Otel";
                var city = data.City ?? string.Empty;
                var star = (data.StarRating ?? 0) > 0 ? (data.StarRating ?? 0) : (data.RawData?.PropertyClass ?? 0);

                return new HotelDetailDto
                {
                    HotelId = data.HotelId,
                    HotelName = hotelName,
                    Address = data.Address ?? string.Empty,
                    City = city,
                    Country = data.Country ?? string.Empty,
                    Description = !string.IsNullOrWhiteSpace(description) ? description : $"{hotelName}, {city} bölgesinde konforlu bir konaklama deneyimi sunmaktadır.",
                    Star = star,
                    Latitude = data.Latitude ?? 0,
                    Longitude = data.Longitude ?? 0,
                    Score = data.RawData?.ReviewScore ?? 0,
                    ScoreText = !string.IsNullOrWhiteSpace(data.RawData?.ReviewScoreWord) ? data.RawData.ReviewScoreWord : "Yeni Otel",
                    ReviewCount = data.ReviewCount ?? data.RawData?.ReviewCount ?? 0,
                    PhotoUrls = photoUrls,
                    Facilities = facilities,
                    Highlights = highlights,
                    TotalPrice = data.ProductPriceBreakdown?.GrossAmount?.Value ?? 0,
                    ExcludedTaxAmount = data.ProductPriceBreakdown?.ExcludedAmount?.Value ?? 0,
                    Search = searchDto,
                    Rooms = roomList
                };
           
            }
            catch (JsonException ex)
            {
                throw new ExternalServiceException("Otel detay JSON verisi okunamadı.", ex);
            }
        }

}
}
