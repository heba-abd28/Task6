using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {

       
// Part 1: Abstract Class
// =======================

       abstract class Notification
        {
            protected string message;

            public Notification(string message)
            {
                this.message = message;
            }

            public abstract void Send();

            public void Preview()
            {
                Console.WriteLine("Preview message: " + message);
            }
        }

        class EmailNotification : Notification
        {
            private string emailAddress;

            public EmailNotification(string message, string emailAddress)
                : base(message)
            {
                this.emailAddress = emailAddress;
            }

            public override void Send()
            {
                Console.WriteLine("Sending Email to " + emailAddress + ": " + message);
            }
        }

        class SMSNotification : Notification
        {
            private string phoneNumber;

            public SMSNotification(string message, string phoneNumber)
                : base(message)
            {
                this.phoneNumber = phoneNumber;
            }

            public override void Send()
            {
                Console.WriteLine("Sending SMS to " + phoneNumber + ": " + message);
            }
        }

        class PushNotification : Notification
        {
            private string deviceId;

            public PushNotification(string message, string deviceId)
                : base(message)
            {
                this.deviceId = deviceId;
            }

            public override void Send()
            {
                Console.WriteLine("Sending Push Notification to device " + deviceId + ": " + message);
            }
        }


        // =======================
        // Part 2: Interface
        // =======================

        interface INotification
        {
            void Send();
        }

        class EmailNotificationInterface : INotification
        {
            private string message;
            private string emailAddress;

            public EmailNotificationInterface(string message, string emailAddress)
            {
                this.message = message;
                this.emailAddress = emailAddress;
            }

            public void Send()
            {
                Console.WriteLine("Sending Email to " + emailAddress + ": " + message);
            }
        }

        class SMSNotificationInterface : INotification
        {
            private string message;
            private string phoneNumber;

            public SMSNotificationInterface(string message, string phoneNumber)
            {
                this.message = message;
                this.phoneNumber = phoneNumber;
            }

            public void Send()
            {
                Console.WriteLine("Sending SMS to " + phoneNumber + ": " + message);
            }
        }

        class PushNotificationInterface : INotification
        {
            private string message;
            private string deviceId;

            public PushNotificationInterface(string message, string deviceId)
            {
                this.message = message;
                this.deviceId = deviceId;
            }

            public void Send()
            {
                Console.WriteLine("Sending Push Notification to device " + deviceId + ": " + message);
            }
        }
        static void Main(string[] args)
        {

            Console.WriteLine("=== Using Abstract Class ===");

            Notification n1 = new EmailNotification("Welcome to our system", "user@example.com");
            Notification n2 = new SMSNotification("Your code is 1234", "0791234567");
            Notification n3 = new PushNotification("You have a new alert", "DEVICE-001");

            n1.Preview();
            n1.Send();

            n2.Preview();
            n2.Send();

            n3.Preview();
            n3.Send();


            Console.WriteLine();
            Console.WriteLine("=== Using Interface ===");

            INotification i1 = new EmailNotificationInterface("Welcome to our system", "user@example.com");
            INotification i2 = new SMSNotificationInterface("Your code is 1234", "0791234567");
            INotification i3 = new PushNotificationInterface("You have a new alert", "DEVICE-001");

            i1.Send();
            i2.Send();
            i3.Send();

        }
    }
}
