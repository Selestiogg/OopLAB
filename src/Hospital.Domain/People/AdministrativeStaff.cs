using System;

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
    // Лабораторная работа № 2
    }
}
