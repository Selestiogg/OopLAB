using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class MedicalStaff : Person
    {
        protected string licenseNumber;
        protected string specialization;
        protected int yearsOfExperience;

        public MedicalStaff(string firstName, string lastName, DateTime dateOfBirth,
                            string licenseNumber, string specialization, int yearsOfExperience)
            : base(firstName, lastName, dateOfBirth)
        {
            if (yearsOfExperience < 0)
                throw new ArgumentException("yearsOfExperience < 0");

            this.licenseNumber = licenseNumber;
            this.specialization = specialization;
            this.yearsOfExperience = yearsOfExperience;
        }

        public virtual decimal CalculateSalary()
        {
            decimal salary = 40000m + yearsOfExperience * 1000m;
            Console.WriteLine("  [MedicalStaff] базовая ставка + опыт = " + salary);
            return salary;
        }

        public virtual List<string> GetAvailableSlots()
        {
            return new List<string> {
                "09:00",
                "10:00",
                "11:00"
            };
        }

        public virtual bool CanTreat(string condition)
        {
            return specialization == condition;
        }
    // Лабораторная работа № 2
    }
}
