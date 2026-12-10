using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Patient : Person
    {
        protected List<string> medicalHistory = new List<string>();
        protected List<string> allergies = new List<string>();
        protected string insuranceId;

        public Patient(string firstName, string lastName, DateTime dateOfBirth, string insuranceId)
            : base(firstName, lastName, dateOfBirth)
        {
            this.insuranceId = insuranceId ?? "";
        }

        public virtual decimal CalculateBill()
        {
            return medicalHistory.Count * 1000m;
        }

        public virtual string GetTreatmentPlan()
        {
            return "План лечения для " + FullName +
                   ": записей в истории - " + medicalHistory.Count +
                   ", аллергий - " + allergies.Count;
        }

        public void AddToMedicalHistory(string record)
        {
            if (string.IsNullOrWhiteSpace(record))
                throw new ArgumentException("record is empty");

            medicalHistory.Add(record);
        }

        public void AddAllergy(string allergy)
        {
            if (string.IsNullOrWhiteSpace(allergy))
                throw new ArgumentException("allergy is empty");

            if (!allergies.Contains(allergy))
                allergies.Add(allergy);
        }

        public override string GetPersonInfo()
        {
            return base.GetPersonInfo() + " | Страховка: " + insuranceId;
        }
    // Лабораторная работа № 2
    }
}
