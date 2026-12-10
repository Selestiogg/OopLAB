using System;

namespace HospitalSystem
{
    public class Specialist : Doctor
    {
        protected string specialistArea;

        public Specialist(string firstName, string lastName, DateTime dateOfBirth,
                          string licenseNumber, string specialization, int yearsOfExperience,
                          string specialistArea)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization, yearsOfExperience)
        {
            if (string.IsNullOrWhiteSpace(specialistArea))
                throw new ArgumentException("specialistArea is empty");

            this.specialistArea = specialistArea;
        }

        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + 8000m;
        }

        public string ProvideConsultation(string patientId, string referralReason)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");
            if (string.IsNullOrWhiteSpace(referralReason))
                throw new ArgumentException("referralReason is empty");

            return "Консультация (" + specialistArea + ") для пациента " + patientId +
                   ", причина направления: " + referralReason;
        }
    // Лабораторная работа № 2
    }
}
