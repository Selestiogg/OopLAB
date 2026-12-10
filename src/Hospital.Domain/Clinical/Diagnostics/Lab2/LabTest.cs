using System;
using System.Collections.Generic;

namespace HospitalSystem.Procedures
{
    public class LabTest : Diagnostic
    {
        private Dictionary<string, double> testParameters = new Dictionary<string, double>();
        private string labTechnicianId;

        public LabTest(string procedureName, string patientId, decimal cost,
                       string diagnosticType, string labTechnicianId)
            : base(procedureName, patientId, cost, diagnosticType)
        {
            this.labTechnicianId = labTechnicianId ?? "";
        }

        public override bool Perform()
        {
            // LabTest -> Diagnostic -> MedicalProcedure
            Console.WriteLine("  [LabTest] Perform: вызываем base (Diagnostic)");
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [LabTest] Лабораторная обработка образцов, параметров: " +
                                  testParameters.Count);

            return ok;
        }

        public override decimal CalculateCost()
        {
            return base.CalculateCost() + testParameters.Count * 150m;
        }

        public void AddParameter(string name, double value)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("name is empty");

            testParameters[name] = value;
        }
    // Лабораторная работа № 2
    }
}
