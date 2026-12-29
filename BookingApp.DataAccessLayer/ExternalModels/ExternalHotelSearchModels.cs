using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BookingApp.DataAccessLayer.ExternalModels
{
        internal class ExternalHotelSearchData
        {
            [JsonPropertyName("hotels")]
            public List<ExternalHotelItem>? Hotels { get; set; }
        }

        internal class ExternalHotelItem  //Lisedeki her bir otel elemanı
        {
            [JsonPropertyName("hotel_id")]
            public int HotelId { get; set; }

            [JsonPropertyName("accessibilityLabel")]
            public string? AccessibilityLabel { get; set; } //çinde ücretsiz iptal, kahvaltı ve merkeze uzaklık metni geliyor!

            [JsonPropertyName("property")]
            public ExternalHotelProperty? Property { get; set; }
        }

        internal class ExternalHotelProperty
        {
            [JsonPropertyName("name")]
            public string? Name { get; set; }

            [JsonPropertyName("propertyClass")]
            public int? PropertyClass { get; set; } //Yıldız Sayısı

            [JsonPropertyName("accuratePropertyClass")]
            public int? AccuratePropertyClass { get; set; } //Yedek Yıldız Sayısı

            [JsonPropertyName("reviewScore")]
            public double? ReviewScore { get; set; }  //Yeni otellerde puan sıfır gelebilir o yüzden nullable

            [JsonPropertyName("reviewScoreWord")]
            public string? ReviewScoreWord { get; set; }

            [JsonPropertyName("reviewCount")]
            public int? ReviewCount { get; set; }

            [JsonPropertyName("wishlistName")]
            public string? WishListName { get; set; }

            [JsonPropertyName("recommendedUnitsConfigurationLabel")]
            public string? RecommendedUnitLabel { get; set; } //Kısa oda/yatak özeti

            [JsonPropertyName("photoUrls")]
            public List<string>? PhotoUrls { get; set; }

            [JsonPropertyName("priceBreakdown")]
            public ExternalPriceBreakdown?  PriceBreakdown { get; set; }
        }

        internal class ExternalPriceBreakdown //Fİyat ve Rozet Kutusu
        {
            [JsonPropertyName("grossPrice")]
            public ExternalMoneyAmount? GrossPrice { get; set; }  //Ana fiyat

            [JsonPropertyName("excludedPrice")]
            public ExternalMoneyAmount? ExcludedPrice { get; set; } //Hariç tutlan vergi

            [JsonPropertyName("benefitBadges")]
            public List<ExternalBenefitBadge>? BenefitBadges { get; set; } //Kampanya Etiketleri
        }

        internal class ExternalMoneyAmount
        {
            [JsonPropertyName("value")]
            public decimal? Value { get; set; }

            [JsonPropertyName("currency")] 
            public string? Currency { get; set; }
        }

        internal class ExternalBenefitBadge //Rozet Metni
        {
            [JsonPropertyName("text")] 
            public string? Text { get; set; }
        }
    
}
