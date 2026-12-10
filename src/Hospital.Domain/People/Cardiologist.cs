using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Cardiologist : Specialist
    {
        private List<string> cardiacProcedures = new List<string>();

        public Cardiologist(string firstName, string lastName, DateTime dateOfBirth,
                            string licenseNumber, string specialization, int yearsOfExperience)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization,
                   yearsOfExperience, "Cardiology")
        {
        }

        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + 5000m;
        }

        public string PerformECG(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");

            cardiacProcedures.Add("ECG: " + patientId);
            return "ЭКГ пациента " + patientId + ": синусовый ритм, патологий не выявлено.";
        }
    // Лабораторная работа № 2
    }
}
