using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class Surgeon : Doctor
    {
        private List<string> certifiedProcedures = new List<string>();
        private List<string> surgicalTeam = new List<string>();
        private List<string> postOperativePatients = new List<string>();
        private int surgeryCount;
        private int surgeriesThisSession;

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
            return base.CalculateSalary() + surgeryCount * 500m;
        }

        public override int GetAccessLevel()
        {
            return 4;
        }

        public override List<string> PerformDailyTasks()
        {
            List<string> tasks = base.PerformDailyTasks();
            tasks.Add("Review surgery schedule");
            tasks.Add("Pre-operative assessments");
            TraceStep("Surgeon", tasks);
            return tasks;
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

        public void AddPostOperativePatient(string patientId)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");

            if (!postOperativePatients.Contains(patientId))
                postOperativePatients.Add(patientId);
        }

        public override bool ProcessPatient(Patient patient)
        {
            if (!base.ProcessPatient(patient))
                return false;

            Console.WriteLine("  [Surgeon] Хирургическая оценка пациента " + patient.FullName +
                              ": показания к операции оцениваются");
            return true;
        }

        public override List<string> ConductRounds()
        {
            List<string> observations = base.ConductRounds();

            foreach (string id in postOperativePatients)
                observations.Add("Post-operative check for patient " + id + ": wound clean, no complications");

            return observations;
        }

        public virtual bool PerformSurgery(string patientId, string procedureType)
        {
            if (string.IsNullOrWhiteSpace(patientId))
                throw new ArgumentException("patientId is empty");
            if (string.IsNullOrWhiteSpace(procedureType))
                throw new ArgumentException("procedureType is empty");

            if (surgicalTeam.Count == 0)
            {
                Console.WriteLine("  [Surgeon] Хирургическая бригада не собрана");
                return false;
            }

            if (!certifiedProcedures.Contains(procedureType))
            {
                Console.WriteLine("  [Surgeon] Нет сертификации на операцию " + procedureType);
                return false;
            }

            surgeryCount++;
            surgeriesThisSession++;
            AddPatient(patientId);
            AddPostOperativePatient(patientId);

            Console.WriteLine("  [Surgeon] Операция " + procedureType + " пациента " + patientId +
                              " выполнена, бригада: " + surgicalTeam.Count + " чел.");
            return true;
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                   " | Surgeries total: " + surgeryCount +
                   ", this session: " + surgeriesThisSession +
                   ", post-operative patients: " + postOperativePatients.Count;
        }

        public override string GetPersonInfo()
        {
            string procs = certifiedProcedures.Count == 0
                ? "нет"
                : string.Join(", ", certifiedProcedures);

            return base.GetPersonInfo() +
                   " | Хирург, сертифицированные процедуры: " + procs;
        }
    }
}
