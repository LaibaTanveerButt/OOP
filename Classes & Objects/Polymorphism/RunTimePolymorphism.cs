using System;
using System.Collections.Generic;
using System.Text;

namespace Classes___Objects.Polymorphism
{
    internal class RunTimePolymorphism
    {
    }

    public class Notification
    {
        public virtual void sendNotification()
        {
            Console.WriteLine("Send notification base class!!!");
        }
    }

    public class SMS : Notification
    {
        public override void sendNotification()
        {
            Console.WriteLine("Send notification through sms!!!");
        }
    }

    public class Email : Notification
    {
        public override void sendNotification()
        {
            Console.WriteLine("Send notification through email!!!");
        }
    }

    public class Push : Notification
    {
        public override void sendNotification()
        {
            Console.WriteLine("Send notification using push!!!");
        }
    }
}
