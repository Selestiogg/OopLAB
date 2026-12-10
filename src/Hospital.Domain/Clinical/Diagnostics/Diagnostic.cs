using System;

namespace HospitalSystem.Procedures
{
    public class Diagnostic : MedicalProcedure
    {
        protected string diagnosticType;
        protected string results = "";
        protected string assignedStaffId = "";

        public Diagnostic(string procedureName, string patientId, decimal cost,
                          string diagnosticType)
            : base(procedureName, patientId, cost)
        {
            this.diagnosticType = diagnosticType ?? "";
        }

        public string Results
        {
            get { return results; }
        }

        public override bool Perform()
        {
            Console.WriteLine("  [Diagnostic] Perform: " + diagnosticType);

            if (!ValidatePrerequisites())
                return false;

            bool ok = base.Perform();

            if (ok && string.IsNullOrEmpty(results))
                RecordResults("Исследование '" + diagnosticType + "' завершено");

            return ok;
        }

        public void RecordResults(string results)
        {
            if (string.IsNullOrWhiteSpace(results))
                throw new ArgumentException("results is empty");

            this.results = results;
        }

        public void AssignStaff(string staffId)
        {
            if (string.IsNullOrWhiteSpace(staffId))
                throw new ArgumentException("staffId is empty");

            assignedStaffId = staffId;
        }

        public override bool RequiresApproval()
        {
            return false;
        }
    // Лабораторная работа № 2
    }
}
