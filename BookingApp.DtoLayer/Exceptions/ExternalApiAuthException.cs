namespace BookingApp.DtoLayer.Exceptions
{
    public class ExternalApiAuthException : Exception
    {
        public ExternalApiAuthException(string message) : base(message)
        {
        }
    }
}
