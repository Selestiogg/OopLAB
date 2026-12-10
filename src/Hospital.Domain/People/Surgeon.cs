using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Surgeon : Doctor
    {
        private List<string> certifiedProcedures = new List<string>();
        private List<string> surgicalTeam = new List<string>();
        private int surgeryCount;

        public Surgeon(string firstName, string lastName, DateTime dateOfBirth,
                       string licenseNumber, string specialization, int yearsOfExperience,
                       int surgeryCount)
            : base(firstName, lastName, dateOfBirth, licenseNumber, specialization, yearsOfExperience)
        {
            if (surgeryCount < 0)
                throw new ArgumentException("surgeryCount < 0");

            this.surgeryCount = surgeryCount;
        }

        public int SurgeryCount
        {
            get { return surgeryCount; }
        }

        public override decimal CalculateSalary()
        {
            // Surgeon -> Doctor -> MedicalStaff
            return base.CalculateSalary() + surgeryCount * 500m;
        }

        public bool ScheduleSurgery(string patientId, string procedureType, DateTime dateTime)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");
            if (string.IsNullOrWhiteSpace(procedureType))
                throw new ArgumentException("procedureType is empty");

            if (!certifiedProcedures.Contains(procedureType))
                return false;
            if (dateTime <= DateTime.Now)
                return false;

            Appointment appointment = new Appointment(
                dateTime, dateTime.AddHours(2), personId,
                Appointment.AppointmentType.Procedure);

            appointments.Add(appointment);
            AddPatient(patientId);
            return true;
        }

        public bool AssembleSurgicalTeam(List<string> staffIds)
        {
            if (staffIds == null || staffIds.Count < 2)
                return false;

            foreach (string id in staffIds)
            {
                if (string.IsNullOrWhiteSpace(id))
                    return false;
            }

            surgicalTeam = new List<string>(staffIds);
            return true;
        }

        public void AddCertifiedProcedure(string procedure)
        {
            if (string.IsNullOrWhiteSpace(procedure))
                throw new ArgumentException("procedure is empty");

            if (!certifiedProcedures.Contains(procedure))
                certifiedProcedures.Add(procedure);
        }

        public override string GetPersonInfo()
        {
            string procs = certifiedProcedures.Count == 0
                ? "нет"
                : string.Join(", ", certifiedProcedures);

            return base.GetPersonInfo() +
                   " | Хирург, сертифицированные процедуры: " + procs;
        }
    // Лабораторная работа № 2
    }
}
