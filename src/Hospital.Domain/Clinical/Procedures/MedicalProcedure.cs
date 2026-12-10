using System;

namespace HospitalSystem.Procedures
{
    public class MedicalProcedure
    {
        protected string procedureId;
        protected string procedureName;
        protected DateTime scheduledDate;
        protected string patientId;
        protected decimal cost;
        protected string status;

        protected static int _counter = 1;

        public MedicalProcedure(string procedureName, string patientId, decimal cost)
        {
            if (string.IsNullOrWhiteSpace(procedureName))
                throw new ArgumentException("procedureName is empty");
            if (cost < 0)
                throw new ArgumentException("cost < 0");

            this.procedureId = "PR" + _counter++;
            this.procedureName = procedureName;
            this.patientId = patientId ?? "";
            this.cost = cost;
            this.scheduledDate = DateTime.Now;
            this.status = "Scheduled";
        }

        public string ProcedureId
        {
            get { return procedureId; }
        }

        public string ProcedureName
        {
            get { return procedureName; }
        }

        public string PatientId
        {
            get { return patientId; }
        }

        public string Status
        {
            get { return status; }
        }

        public DateTime ScheduledDate
        {
            get { return scheduledDate; }
            set { scheduledDate = value; }
        }

        public virtual bool Perform()
        {
            Console.WriteLine("  [MedicalProcedure] Perform: " + procedureName);

            if (!ValidatePrerequisites())
            {
                Console.WriteLine("  [MedicalProcedure] Предусловия не выполнены (нет patientId)");
                return false;
            }

            Console.WriteLine("  [MedicalProcedure] Процедура выполняется...");
            status = "Completed";
            LogProcedure();
            return true;
        }

        public virtual decimal CalculateCost()
        {
            return cost;
        }

        public virtual bool RequiresApproval()
        {
            return false;
        }

        protected void LogProcedure()
        {
            Console.WriteLine("  [LOG] " + procedureId + " | " + procedureName +
                              " | " + scheduledDate + " | " + status);
        }

        protected virtual bool ValidatePrerequisites()
        {
            return !string.IsNullOrWhiteSpace(patientId);
        }
    // Лабораторная работа № 2
    }
}
