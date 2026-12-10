using System;

namespace HospitalSystem.Procedures
{
    public class Vaccination : Preventive
    {
        private string vaccineName;
        private string manufacturer;
        private int doseNumber;

        public Vaccination(string procedureName, string patientId, decimal cost,
                           string recommendedAge, string frequency,
                           string vaccineName, string manufacturer, int doseNumber)
            : base(procedureName, patientId, cost, recommendedAge, frequency)
        {
            if (doseNumber <= 0)
                throw new ArgumentException("doseNumber must be > 0");

            this.vaccineName = vaccineName ?? "";
            this.manufacturer = manufacturer ?? "";
            this.doseNumber = doseNumber;
        }

        public override bool Perform()
        {
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [Vaccination] Введена вакцина " + vaccineName + " (" +
                                  manufacturer + "), доза №" + doseNumber);

            return ok;
        }

        public override decimal CalculateCost()
        {
            return base.CalculateCost();
        }
    // Лабораторная работа № 2
    }
}
