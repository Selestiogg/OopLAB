using System;
using System.Collections.Generic;

namespace HospitalSystem.Activities
{
    public class StaffMeeting : AdministrativeActivity
    {
        private List<string> agenda = new List<string>();

        public StaffMeeting(string title, string departmentName, string organizer)
            : base(title, departmentName, organizer)
        {
        }

        public void AddAgendaItem(string item)
        {
            if (string.IsNullOrWhiteSpace(item))
                throw new ArgumentException("item is empty");

            agenda.Add(item);
        }

        public override bool Execute()
        {
            bool ok = base.Execute();

            if (ok)
            {
                Console.WriteLine("  [StaffMeeting] Повестка (" + agenda.Count + " пунктов):");
                foreach (string item in agenda)
                    Console.WriteLine("    - " + item);
            }

            return ok;
        }

        public override int GetParticipantCount()
        {
            return 10;
        }
    }
}
