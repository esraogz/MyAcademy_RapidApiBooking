using BookingApp.BusinessLayer.Abstract.Hotels;
using BookingApp.BusinessLayer.Validators;
using BookingApp.DataAccessLayer.Extensions;
using BookingApp.DtoLayer.OptionSettings;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BookingApp.BusinessLayer.Extensions
{
    public static class BusinessExtensions
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services, RapidApiSettings settings)
        {
            services.AddMemoryCache();
            services.AddValidatorsFromAssemblyContaining<HotelSearchValidator>();
            services.AddScoped<IHotelService, HotelService>();
            services.AddDataAccessServices(settings); //Dal daki kaydı zincirleme çağırıyor böyle.

            return services;
        } 
    }
}
