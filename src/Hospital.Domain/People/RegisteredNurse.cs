using System;

namespace HospitalSystem
{
    public class RegisteredNurse : Nurse
    {
        protected string registrationNumber;

        public RegisteredNurse(string firstName, string lastName, DateTime dateOfBirth,
                               string licenseNumber, string specialization, int yearsOfExperience,
                               string assignedWard, string shift, string registrationNumber)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization,
                   yearsOfExperience, assignedWard, shift)
        {
            this.registrationNumber = registrationNumber;
        }

        public override decimal CalculateSalary()
        {
            Console.WriteLine("  [RegisteredNurse] CalculateSalary: вызываем base (Nurse)");
            decimal baseSalary = base.CalculateSalary();

            Console.WriteLine("  [RegisteredNurse] надбавка зарегистрированной медсестры = 4000");
            return baseSalary + 4000m;
        }

        public string CreateCarePlan(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");

            return "План ухода для пациента " + patientId +
                   " (составила медсестра, рег. № " + registrationNumber + ")";
        }
    // Лабораторная работа № 2
    }
}
