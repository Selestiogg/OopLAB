using System;

namespace HospitalSystem
{
    public class EmailNotification : Notification
    {
        private string senderEmail;
        private string subject;

        public EmailNotification(string senderEmail, string subject)
            : base()
        {
            this.senderEmail = senderEmail ?? "";
            this.subject = subject ?? "";
        }

        public EmailNotification(string senderEmail)
            : this(senderEmail, "No subject")
        {
        }

        public override bool Send(Person recipient)
        {
            if (!ValidateRecipient(recipient))
                return false;

            string body = FormatMessage("Dear " + recipient.FullName + ", you have a new message");
            Console.WriteLine("  EMAIL from " + senderEmail + " to " + recipient.FullName +
                              " (" + recipient.GetContactInfo() + ")");
            Console.WriteLine("  Subject: " + subject);
            Console.WriteLine("  Body: " + body);
            return true;
        }

        public sealed override string FormatMessage(string message)
        {
            return "<html><body><p>" + base.FormatMessage(message) + "</p></body></html>";
        }

        public override string GetChannelName()
        {
            return "Email";
        }
    }
}
