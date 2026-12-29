using System.Text.Json.Serialization;

namespace BookingApp.DataAccessLayer.ExternalModels
{
    internal class ExternalHotelDetailData
    {
        [JsonPropertyName("hotel_id")]
        public int HotelId { get; set; }


        [JsonPropertyName("hotel_name")]
        public string? HotelName { get; set; }


        [JsonPropertyName("address")]
        public string? Address { get; set; }


        [JsonPropertyName("city")]
        public string? City { get; set; }


        [JsonPropertyName("country_trans")]
        public string? Country { get; set; }


        [JsonPropertyName("star_rating")]
        public int? StarRating { get; set; }


        [JsonPropertyName("latitude")]
        public double? Latitude { get; set; }


        [JsonPropertyName("longitude")]
        public double? Longitude { get; set; }


        [JsonPropertyName("review_nr")]
        public int? ReviewCount { get; set; }

        [JsonPropertyName("rawData")]
        public ExternalHotelProperty? RawData { get; set; }

        [JsonPropertyName("product_price_breakdown")]
        public ExternalDetailPriceBreakdown? ProductPriceBreakdown { get; set; } //Ürünlerin fiyat dağılımı


        [JsonPropertyName("property_highlight_strip")]
        public List<ExternalNamedItem>? PropertyHighlights { get; set; }


        [JsonPropertyName("facilities_block")]
        public ExternalFacilitiesBlock? FacilitiesBlock { get; set; }


        [JsonPropertyName("rooms")]
        public Dictionary<string, ExternalRoomDetail>? Rooms { get; set; }

        [JsonPropertyName("block")]
        public List<ExternalRoomBlock>? Blocks { get; set; }
    }

    internal class ExternalDetailPriceBreakdown
    {
        [JsonPropertyName("gross_amount")]
        public ExternalMoneyAmount? GrossAmount { get; set; }


        [JsonPropertyName("excluded_amount")]
        public ExternalMoneyAmount? ExcludedAmount { get; set; }
    }

    internal class ExternalFacilitiesBlock
    {
        [JsonPropertyName("facilities")]
        public List<ExternalNamedItem>? Facilities { get; set; }
    }

    internal class ExternalNamedItem
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("translated_name")]
        public string? TranslatedName { get; set; }
    }

    internal class ExternalRoomDetail
    {
        [JsonPropertyName("description")]
        public string? Description { get; set; }


        [JsonPropertyName("photos")]
        public List<ExternalRoomPhoto>? Photos { get; set; }


        [JsonPropertyName("highlights")]
        public List<ExternalNamedItem>? Highlights { get; set; }


        [JsonPropertyName("bed_configurations")]
        public List<ExternalBedConfiguration>? BedConfigurations { get; set; }
    }

    internal class ExternalRoomPhoto
    {
        [JsonPropertyName("url_max1280")]
        public string? UrlMax1280 { get; set; } //(HD fotoğraf)

        [JsonPropertyName("url_original")]
        public string? UrlOriginal { get; set; } //(Yedek fotoğraf)
    }

    internal class ExternalBedConfiguration
    {
        [JsonPropertyName("bed_types")] 
        public List<ExternalBedType>? BedTypes { get; set; }
    }

    internal class ExternalBedType
    {
        [JsonPropertyName("name_with_count")]
        public string? NameWithCount { get; set; }
    }

    internal class ExternalRoomBlock
    {
        [JsonPropertyName("room_id")]
        public int RoomId { get; set; }

        [JsonPropertyName("room_name")]
        public string? RoomName { get; set; }

        [JsonPropertyName("nr_adults")]
        public int? MaxAdults { get; set; }

        [JsonPropertyName("room_surface_in_m2")]
        public double? RoomSurfaceM2 { get; set; }

        [JsonPropertyName("refundable")]
        public int? Refundable { get; set; }

        [JsonPropertyName("breakfast_included")]
        public int? BreakfastIncluded { get; set; }

        [JsonPropertyName("product_price_breakdown")]
        public ExternalDetailPriceBreakdown? ProductPriceBreakdown { get; set; }

        [JsonPropertyName("paymentterms")]
        public ExternalPaymentTerms? PaymentTerms { get; set; }
    }

    internal class ExternalPaymentTerms
    {
        [JsonPropertyName("cancellation")]
        public ExternalCancellationInfo? Cancellation { get; set; }
    }

    internal class ExternalCancellationInfo
    {
        [JsonPropertyName("type_translation")]
        public string? TypeTranslation { get; set; }
    }


}
