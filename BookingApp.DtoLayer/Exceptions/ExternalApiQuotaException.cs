namespace BookingApp.DtoLayer.Exceptions
{
    public class ExternalApiQuotaException : Exception
    {
        public ExternalApiQuotaException(string message) : base(message)
        {
            
        }
    }
}
