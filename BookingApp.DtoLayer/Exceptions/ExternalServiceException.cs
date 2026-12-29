namespace BookingApp.DtoLayer.Exceptions
{
    public class ExternalServiceException : Exception
    {
        public ExternalServiceException(string message, Exception? innerException = null) : base(message,innerException)
        {
            //Inner Exception parametresi servis hatalarının detayını tutmak için var. Örneğin json verisini okurken virgülden bir hata meydana geldiğinde sadece json verisi hatası alacağız ama innerException ile json hatasının yanında o hatanın neyden kaynaklandığını da tutabiliyoruz.
        }
    }
}
