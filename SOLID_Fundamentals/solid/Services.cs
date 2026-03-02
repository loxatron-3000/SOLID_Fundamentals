namespace SOLID_Fundamentals
{
    using System;

    //DIP
    public interface IEmailService
    {
        void SendEmail(string to, string subject, string body);
    }

    public interface ISmsService
    {
        void SendSms(string phoneNumber, string message);
    }

  
    public class EmailService : IEmailService
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Sending email to {to}: {subject}");
        }
    }

    public class SmsService : ISmsService
    {
        public void SendSms(string phoneNumber, string message)
        {
            Console.WriteLine($"Sending SMS to {phoneNumber}: {message}");
        }
    }

    //SRP
    public class NotificationService
    {
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;

        public NotificationService(IEmailService emailService, ISmsService smsService)
        {
            _emailService = emailService;
            _smsService = smsService;
        }

        public void SendOrderConfirmation(string email, string phone)
        {
            _emailService.SendEmail(email, "Order Confirmation", "Your order has been placed");
            _smsService.SendSms(phone, "Your order has been placed");
        }

        public void SendPromotion(string email, string promotion)
        {
            _emailService.SendEmail(email, "Special Promotion", promotion);
        }
    }

    public class Order
    {
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
    }

    //SRP
    public class OrderService
    {
        private readonly NotificationService _notificationService;

        public OrderService(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public void PlaceOrder(Order order)
        {
            
            Console.WriteLine("Order placed successfully");

            _notificationService.SendOrderConfirmation(order.CustomerEmail, order.CustomerPhone);
        }
    }
}