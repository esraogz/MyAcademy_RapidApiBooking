using BookingApp.DtoLayer.DTOs;
using FluentValidation;

namespace BookingApp.BusinessLayer.Validators
{
    public class HotelSearchValidator : AbstractValidator<HotelSearchDto>
    {
        public HotelSearchValidator()
        {
            RuleFor(x => x.City).NotEmpty().WithMessage("Şehir alanı boş geçilemez")
                                .MinimumLength(3).WithMessage("Şehir adı en az 3 karakter olabilir")
                                .MaximumLength(30).WithMessage("Şehir adı en fazla 30 karakter olabilir");

            RuleFor(x => x.CheckIn).GreaterThanOrEqualTo(_ => DateTime.Today).WithMessage("Giriş tarihi bugünden küçük olamaz");

            RuleFor(x => x.CheckOut).GreaterThan(x => x.CheckIn.Date).WithMessage("Çıkış tarihi giriş tarihinden büyük olmalıdır");

            RuleFor(x => x.Currency).NotEmpty().WithMessage("Para birimi alanı boş geçilemez");

            RuleFor(x => x.AdultCount).GreaterThan(0).WithMessage("Yetişkin sayısı sıfırdan büyük olmalıdır");

            RuleFor(x => x.RoomCount).GreaterThan(0).WithMessage("Oda sayısı sıfırdan büyük olmalıdır");

            RuleFor(x => x.NightCount).LessThanOrEqualTo(30).WithMessage("Konaklama süresi en fazla 30 gündür");

        }
    }
}
