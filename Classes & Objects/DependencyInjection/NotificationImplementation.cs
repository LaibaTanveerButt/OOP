using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.DependencyInjection
{
    internal class NotificationImplementation
    {
    }

    public interface INotificationService
    {
        public void sendNotification();
        
    }

    public class EmailService: INotificationService
    {
        public void sendNotification()
        {
            Console.WriteLine("Email notification!!!");
        }
    }

    public class SMSNotification: INotificationService
    {
        public void sendNotification()
        {
            Console.WriteLine("SMS notification!!!");
        }
    }

    public class NotificationManager
    {
        private readonly INotificationService _service;

        public NotificationManager(INotificationService service)
        {
            _service = service;
        }

    }

}
