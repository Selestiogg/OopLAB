using System;

namespace HospitalSystem.Procedures
{
    public class RadiationTherapy : Therapy
    {
        private double radiationDose;
        private string targetArea;

        public RadiationTherapy(string procedureName, string patientId, decimal cost,
                                int sessionCount, int sessionDurationMinutes,
                                double radiationDose, string targetArea)
            : base(procedureName, patientId, cost, sessionCount, sessionDurationMinutes)
        {
            if (radiationDose <= 0)
                throw new ArgumentException("radiationDose must be > 0");

            this.radiationDose = radiationDose;
            this.targetArea = targetArea ?? "";
        }

        public override bool Perform()
        {
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [RadiationTherapy] Протокол облучения: " + radiationDose +
                                  " Гр, область: " + targetArea);

            return ok;
        }

        public override decimal CalculateCost()
        {
            return base.CalculateCost() + 25000m;
        }
    // Лабораторная работа № 2
    }
}
