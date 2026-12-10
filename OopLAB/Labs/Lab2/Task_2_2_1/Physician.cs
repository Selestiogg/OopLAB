using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Physician : Doctor
    {
        private List<string> primaryCarePatients = new List<string>();
        private int referralCount;

        public Physician(string firstName, string lastName, DateTime dateOfBirth,
                         string licenseNumber, string specialization, int yearsOfExperience)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization, yearsOfExperience)
        {
        }

        public int ReferralCount
        {
            get { return referralCount; }
        }

        public override decimal CalculateSalary()
        {
            return base.CalculateSalary() + 3000m + primaryCarePatients.Count * 500m;
        }

        public override int GetAccessLevel()
        {
            return 3;
        }

        public override List<string> PerformDailyTasks()
        {
            List<string> tasks = base.PerformDailyTasks();
            tasks.Add("Manage primary care patients");
            tasks.Add("Process referrals");
            TraceStep("Physician", tasks);
            return tasks;
        }

        public override bool ProcessPatient(Patient patient)
        {
            if (!base.ProcessPatient(patient))
                return false;

            AddPrimaryCarePatient(patient.PersonId);
            Console.WriteLine("  [Physician] Первичный приём: " + ConductCheckup(patient.PersonId));
            return true;
        }

        public void AddPrimaryCarePatient(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");

            if (!primaryCarePatients.Contains(patientId))
                primaryCarePatients.Add(patientId);

            AddPatient(patientId);
        }

        public bool ReferPatient(string patientId, string specialistType)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");
            if (string.IsNullOrWhiteSpace(specialistType))
                throw new ArgumentException("specialistType is empty");

            if (!patients.Contains(patientId))
                return false;

            referralCount++;
            Console.WriteLine("Пациент " + patientId + " направлен к специалисту: " + specialistType);
            return true;
        }

        public string ConductCheckup(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");

            return "Осмотр пациента " + patientId +
                   ": давление, пульс и температура измерены, жалоб нет.";
        }
    }
}
