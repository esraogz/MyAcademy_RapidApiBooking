using BookingApp.DataAccessLayer.Abstract;
using BookingApp.DataAccessLayer.Concrete;
using BookingApp.DataAccessLayer.Handlers;
using BookingApp.DtoLayer.OptionSettings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace BookingApp.DataAccessLayer.Extensions
{
    public static class DataAccessExtensions
    {
        public static IServiceCollection AddDataAccessServices(this IServiceCollection services, RapidApiSettings settings)
        {
            if (settings.UseMockData)
            {
                services.AddScoped<IBookingDal, MockBookingApiDal>();
            }
            else
            {
                services.AddTransient<RapidApiHeaderHandler>();  //Gelen isteğe api key ve host eklediği için hafif bir iş bu yüzden transient olarak tanımlıyoruz.

                var baseUri = new Uri(settings.BaseUrl);  
                services.AddHttpClient<IBookingDal, RapidApiBookingDal>(client =>
                {
                    client.BaseAddress = baseUri;
                })
                .AddHttpMessageHandler<RapidApiHeaderHandler>() //her istekte delegationg handeler sınıfımız devreye girsin diye bu metodu ekliyoruz.
                .AddResilienceHandler("rapidapi-pipeline", pipeline =>
                {
                    pipeline.AddRetry(new HttpRetryStrategyOptions
                    {
                        MaxRetryAttempts = 1,
                        Delay = TimeSpan.FromMilliseconds(500),
                        ShouldHandle = args => ValueTask.FromResult(
                            args.Outcome.Exception is HttpRequestException || (args.Outcome.Result is not null && (int)args.Outcome.Result.StatusCode >= 500))
                    });

                    pipeline.AddTimeout(TimeSpan.FromSeconds(12));
                });
            }

            return services;
        } 
    }
}
