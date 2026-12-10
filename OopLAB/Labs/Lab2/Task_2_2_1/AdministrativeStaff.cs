using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class AdministrativeStaff : Person
    {
        protected string department;
        protected string position;

        public AdministrativeStaff(string firstName, string lastName, DateTime dateOfBirth,
                                   string department, string position)
            : base(firstName, lastName, dateOfBirth)
        {
            this.department = department ?? "";
            this.position = position ?? "";
        }

        public decimal CalculateSalary()
        {
            return position == "Director" ? 90000m : 35000m;
        }

        public string GetJobDescription()
        {
            return position + " отделения " + department +
                   ": документооборот, регистрация пациентов, координация персонала.";
        }

        public override string GetPersonInfo()
        {
            return base.GetPersonInfo() + " | " + position + ", " + department;
        }

        public override int GetAccessLevel()
        {
            return 2;
        }

        public override List<string> PerformDailyTasks()
        {
            List<string> tasks = base.PerformDailyTasks();
            tasks.Add("Process admissions");
            tasks.Add("Manage scheduling");
            tasks.Add("Handle billing");
            TraceStep("AdministrativeStaff", tasks);
            return tasks;
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                   " | Department: " + department +
                   " | Position: " + position;
        }
    }
}
