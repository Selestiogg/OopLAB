using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalSystem.Activities
{
    public class ActivityManager
    {
        private List<HospitalActivity> activities = new List<HospitalActivity>();

        public void ProcessActivity(HospitalActivity activity)
        {
            ProcessActivity(activity, DateTime.Now.AddHours(1 + 2 * activities.Count));
        }

        public void ProcessActivity(HospitalActivity activity, DateTime when)
        {
            string location = activity is Surgery ? "OR-1" : "Room-" + (101 + activities.Count);
            ProcessActivity(activity, when, location);
        }

        public void ProcessActivity(HospitalActivity activity, DateTime when, string locationId)
        {
            if (activity == null)
                throw new ArgumentException("activity is null");

            if (!activities.Contains(activity))
                activities.Add(activity);

            bool scheduled = activity.Schedule(when, locationId);
            bool executed = activity.Execute();
            string report = activity.GenerateReport();

            Console.WriteLine(activity.GetType().Name + ": scheduled=" + scheduled + ", executed=" + executed);
            Console.WriteLine("  " + report);
            activity.LogActivity();
        }

        public void ProcessActivities(List<HospitalActivity> activities)
        {
            if (activities == null)
                throw new ArgumentException("activities is null");

            foreach (HospitalActivity activity in activities)
                ProcessActivity(activity);
        }

        public void ProcessActivities(HospitalActivity[] activities)
        {
            if (activities == null)
                throw new ArgumentException("activities is null");

            ProcessActivities(new List<HospitalActivity>(activities));
        }

        public string GenerateSchedule()
        {
            List<string> surgeries = new List<string>();
            List<string> consultations = new List<string>();
            List<string> emergencies = new List<string>();
            List<string> meetings = new List<string>();
            List<string> trainings = new List<string>();
            List<string> maintenances = new List<string>();
            List<string> others = new List<string>();

            foreach (HospitalActivity activity in activities)
            {
                string report = activity.GenerateReport();

                if (activity is Surgery)
                    surgeries.Add(report);
                else if (activity is Consultation)
                    consultations.Add(report);
                else if (activity is Emergency)
                    emergencies.Add(report);
                else if (activity is StaffMeeting)
                    meetings.Add(report);
                else if (activity is Training)
                    trainings.Add(report);
                else if (activity is MaintenanceActivity)
                    maintenances.Add(report);
                else
                    others.Add(report);
            }

            StringBuilder builder = new StringBuilder();
            builder.AppendLine("=== Hospital schedule ===");
            AppendGroup(builder, "Surgeries", surgeries);
            AppendGroup(builder, "Consultations", consultations);
            AppendGroup(builder, "Emergencies", emergencies);
            AppendGroup(builder, "Staff meetings", meetings);
            AppendGroup(builder, "Trainings", trainings);
            AppendGroup(builder, "Maintenance", maintenances);
            AppendGroup(builder, "Other", others);
            return builder.ToString();
        }

        private void AppendGroup(StringBuilder builder, string title, List<string> items)
        {
            if (items.Count == 0)
                return;

            builder.AppendLine(title + " (" + items.Count + "):");
            foreach (string item in items)
                builder.AppendLine("  " + item);
        }
    }
}
