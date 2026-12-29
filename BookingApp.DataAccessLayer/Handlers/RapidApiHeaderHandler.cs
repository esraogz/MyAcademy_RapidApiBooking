using BookingApp.DtoLayer.OptionSettings;
using Microsoft.Extensions.Options;

namespace BookingApp.DataAccessLayer.Handlers
{
    public class RapidApiHeaderHandler : DelegatingHandler
    {
        private readonly RapidApiSettings _settings;
        public RapidApiHeaderHandler(IOptions<RapidApiSettings> _options)
        {
            _settings = _options.Value;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {

            request.Headers.Remove("x-rapidapi-key");
            request.Headers.Add("x-rapidapi-key", _settings.ApiKey);

            request.Headers.Remove("x-rapidapi-host");
            request.Headers.Add("x-rapidapi-host", _settings.Host);

            return base.SendAsync(request, cancellationToken);
        }
    }
}
