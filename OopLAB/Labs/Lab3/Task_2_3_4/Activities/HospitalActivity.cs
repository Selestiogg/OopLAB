using System;
using System.Collections.Generic;

namespace HospitalSystem.Activities
{
    public class HospitalActivity
    {
        private static int _counter = 1;

        protected string activityId;
        protected string title;
        protected DateTime scheduledTime;
        protected string status;
        protected string locationId = "";

        public HospitalActivity(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("title is empty");

            this.activityId = "ACT" + _counter++;
            this.title = title;
            this.status = "Created";
            this.scheduledTime = DateTime.MinValue;
        }

        public HospitalActivity(string title, DateTime preferredTime)
            : this(title)
        {
            this.scheduledTime = preferredTime;
        }

        public string ActivityId
        {
            get { return activityId; }
        }

        public string Title
        {
            get { return title; }
        }

        public string Status
        {
            get { return status; }
        }

        public DateTime ScheduledTime
        {
            get { return scheduledTime; }
        }

        public virtual bool Schedule(DateTime when, string locationId)
        {
            if (string.IsNullOrWhiteSpace(locationId))
                return false;
            if (status == "Cancelled" || status == "Completed")
                return false;

            this.scheduledTime = when;
            this.locationId = locationId;
            this.status = "Scheduled";
            return true;
        }

        public bool Schedule(DateTime when)
        {
            return Schedule(when, "Main-Hall");
        }

        public virtual bool Execute()
        {
            if (status != "Scheduled")
            {
                Console.WriteLine("  [HospitalActivity] Нельзя выполнить активность в статусе " + status);
                return false;
            }

            status = "Completed";
            return true;
        }

        public bool Execute(bool force)
        {
            if (force && status == "Created")
                Schedule(DateTime.Now, "Main-Hall");

            return Execute();
        }

        public virtual string GenerateReport()
        {
            return "Activity " + activityId + ": " + title +
                   " | Status: " + status +
                   " | Time: " + scheduledTime +
                   " | Location: " + locationId;
        }

        public virtual bool Cancel(string reason)
        {
            if (status == "Completed")
                return false;

            status = "Cancelled";
            Console.WriteLine("  [HospitalActivity] " + activityId + " отменена: " + reason);
            return true;
        }

        public bool Cancel()
        {
            return Cancel("Reason not specified");
        }

        public virtual int GetPriority()
        {
            return 1;
        }

        public virtual int GetEstimatedDurationMinutes()
        {
            return 30;
        }

        public void LogActivity()
        {
            Console.WriteLine("[LOG] " + activityId + " | " + title + " | " + status + " | " + DateTime.Now);
        }
    }
}
