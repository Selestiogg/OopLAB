using System;

namespace HospitalSystem
{
    public class Notification
    {
        private static int _counter = 1;

        protected string notificationId;
        protected DateTime createdAt;

        public Notification()
        {
            notificationId = "N" + _counter++;
            createdAt = DateTime.Now;
        }

        public string NotificationId
        {
            get { return notificationId; }
        }

        public DateTime CreatedAt
        {
            get { return createdAt; }
        }

        public virtual bool Send(Person recipient)
        {
            if (!ValidateRecipient(recipient))
                return false;

            Console.WriteLine("  [Notification " + notificationId + "] " +
                              FormatMessage("Notification for " + recipient.FullName));
            return true;
        }

        public bool Send(Person recipient, string message)
        {
            if (!ValidateRecipient(recipient))
                return false;

            Console.WriteLine("  [Notification " + notificationId + "] " + FormatMessage(message));
            return true;
        }

        public virtual string FormatMessage(string message)
        {
            return "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message;
        }

        public virtual bool ValidateRecipient(Person person)
        {
            return person != null;
        }

        public virtual string GetChannelName()
        {
            return "Generic";
        }

        public virtual int GetMaxLength()
        {
            return int.MaxValue;
        }
    }
}
