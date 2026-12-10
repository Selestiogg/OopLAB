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

        public override int GetAccessLevel()
        {
            return 2;
        }

        public override List<string> PerformDailyTasks()
        {
            List<string> tasks = base.PerformDailyTasks();
            tasks.Add("Check patient assignments");
            tasks.Add("Review medical records");
            TraceStep("MedicalStaff", tasks);
            return tasks;
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                   " | License: " + licenseNumber +
                   " | Specialization: " + specialization;
        }

        public virtual bool ProcessPatient(Patient patient)
        {
            if (patient == null)
            {
                Console.WriteLine("  [MedicalStaff] Пациент не найден");
                return false;
            }

            Console.WriteLine("  [MedicalStaff] Обработка пациента " + patient.FullName +
                              " (" + patient.PersonId + ")");
            return true;
        }

        public virtual bool SubmitTimesheet()
        {
            Console.WriteLine("  [MedicalStaff] Табель: " + FullName + ", смена 8 ч");
            return true;
        }
    }
}
