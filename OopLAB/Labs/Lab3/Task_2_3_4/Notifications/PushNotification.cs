using System;

namespace HospitalSystem
{
    public class PushNotification : SMSNotification
    {
        private string deviceToken;
        private string pushTitle;

        public PushNotification(string phoneNumber, string deviceToken, string pushTitle)
            : base(phoneNumber)
        {
            this.deviceToken = deviceToken ?? "";
            this.pushTitle = pushTitle ?? "";
        }

        public PushNotification(string deviceToken, string pushTitle)
            : this("unknown", deviceToken, pushTitle)
        {
        }

        public override string FormatMessage(string message)
        {
            return "[" + pushTitle + "] " + base.FormatMessage(message);
        }

        public override bool Send(Person recipient)
        {
            bool ok = base.Send(recipient);

            if (ok)
                Console.WriteLine("  PUSH registered: device " + deviceToken + " <- " + recipient.FullName);

            return ok;
        }

        public override string GetChannelName()
        {
            return "Push";
        }
    }
}
