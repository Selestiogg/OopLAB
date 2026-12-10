using System;

namespace HospitalSystem
{
    public class SMSNotification : Notification
    {
        private string phoneNumber;

        public SMSNotification(string phoneNumber)
            : base()
        {
            this.phoneNumber = phoneNumber ?? "";
        }

        public SMSNotification()
            : this("unknown")
        {
        }

        public override bool Send(Person recipient)
        {
            if (!ValidateRecipient(recipient))
                return false;

            string text = FormatMessage("SMS for " + recipient.FullName);
            Console.WriteLine("  SMS to " + phoneNumber + ": " + text);
            return true;
        }

        public new virtual string FormatMessage(string message)
        {
            if (message == null)
                return "";

            return message.Length > 160 ? message.Substring(0, 160) : message;
        }

        public override string GetChannelName()
        {
            return "SMS";
        }

        public override int GetMaxLength()
        {
            return 160;
        }
    }
}
