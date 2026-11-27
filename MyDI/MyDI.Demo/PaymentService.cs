namespace MyDI.Demo
{
    public class PaymentService : IPaymentService
    {
        private readonly ILoggerService _logger;

        public PaymentService(ILoggerService logger)
        {
            _logger = logger;
        }

        public void Pay()
        {
            _logger.Log("Оплата прошла успешно");
        }

        
    }
}