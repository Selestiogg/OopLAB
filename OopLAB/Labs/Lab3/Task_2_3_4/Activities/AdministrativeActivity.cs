using System;

namespace HospitalSystem.Activities
{
    public class AdministrativeActivity : HospitalActivity
    {
        protected string departmentName;
        protected string organizer;

        public AdministrativeActivity(string title, string departmentName, string organizer)
            : base(title)
        {
            this.departmentName = departmentName ?? "";
            this.organizer = organizer ?? "";
        }

        public AdministrativeActivity(string title)
            : this(title, "General", "Administration")
        {
        }

        public override bool Execute()
        {
            bool ok = base.Execute();

            if (ok)
                Console.WriteLine("  [AdministrativeActivity] Административные процедуры: отдел " + departmentName);

            return ok;
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                   " | Department: " + departmentName +
                   " | Organizer: " + organizer;
        }

        public virtual int GetParticipantCount()
        {
            return 1;
        }
    }
}
