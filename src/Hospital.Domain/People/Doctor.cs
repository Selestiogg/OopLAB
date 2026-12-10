using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Doctor : MedicalStaff
    {
        protected List<string> patients = new List<string>();
        protected List<Appointment> appointments = new List<Appointment>();

        public Doctor(string firstName, string lastName, DateTime dateOfBirth,
                      string licenseNumber, string specialization, int yearsOfExperience)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization, yearsOfExperience)
        {
        }

        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + patients.Count * 3000m;
        }

        public Prescription Prescribe(string patientId, string medication)
        {
            Prescription prescription =
                new Prescription(licenseNumber, DateTime.Now);

            prescription.AddMedication(medication, "1 раз в день");

            return prescription;
        }

        public string Diagnose(string patientId, string symptoms)
        {
            return "Patient: " + patientId +
                   ", symptoms: " + symptoms +
                   ", preliminary diagnosis created.";
        }

        public bool RequestTests(string patientId, List<string> testTypes)
        {
            return !string.IsNullOrEmpty(patientId)
                && testTypes != null
                && testTypes.Count > 0;
        }

        public void AddPatient(string patientId)
        {
            if (!patients.Contains(patientId))
                patients.Add(patientId);
        }
    // Лабораторная работа № 2
    }
}
