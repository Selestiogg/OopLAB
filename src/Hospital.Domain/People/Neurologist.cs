using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Neurologist : Specialist
    {
        private List<string> neurologicalTests = new List<string>();

        public Neurologist(string firstName, string lastName, DateTime dateOfBirth,
                           string licenseNumber, string specialization, int yearsOfExperience)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization,
                   yearsOfExperience, "Neurology")
        {
        }

        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + 6000m;
        }

        public string PerformNeurologicalExam(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");

            neurologicalTests.Add("Exam: " + patientId);
            return "Неврологический осмотр пациента " + patientId + ": рефлексы в норме.";
        }
    // Лабораторная работа № 2
    }
}
