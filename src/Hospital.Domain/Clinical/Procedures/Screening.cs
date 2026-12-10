using System;

namespace HospitalSystem.Procedures
{
    public class Screening : Preventive
    {
        private string screeningType;
        private string targetCondition;
        private string screeningResult = "";

        public Screening(string procedureName, string patientId, decimal cost,
                         string recommendedAge, string frequency,
                         string screeningType, string targetCondition)
            : base(procedureName, patientId, cost, recommendedAge, frequency)
        {
            this.screeningType = screeningType ?? "";
            this.targetCondition = targetCondition ?? "";
        }

        public override bool Perform()
        {
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [Screening] Скрининг (" + screeningType + ") на " + targetCondition);

            return ok;
        }

        public void RecordScreeningResult(string result)
        {
            if (string.IsNullOrWhiteSpace(result))
                throw new ArgumentException("result is empty");

            screeningResult = result;
        }
    // Лабораторная работа № 2
    }
}
