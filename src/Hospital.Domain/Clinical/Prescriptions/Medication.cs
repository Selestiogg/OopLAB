using System;
using System.Collections.Generic;

namespace HospitalSystem.Procedures
{
    public class Medication : Treatment
    {
        private string medicationName;
        private string dosage;
        private string frequency;
        private int durationDays;

        public Medication(string procedureName, string patientId, decimal cost,
                          string medicationName, string dosage, string frequency, int durationDays)
            : base(procedureName, patientId, cost)
        {
            if (durationDays <= 0)
                throw new ArgumentException("durationDays must be > 0");

            this.medicationName = medicationName ?? "";
            this.dosage = dosage ?? "";
            this.frequency = frequency ?? "";
            this.durationDays = durationDays;
        }

        public override bool Perform()
        {
            Console.WriteLine("  [Medication] Perform: вызываем base (Treatment)");
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [Medication] Выдано " + medicationName + " " + dosage +
                                  ", " + frequency + ", " + durationDays + " дн.");

            return ok;
        }

        public override decimal CalculateCost()
        {
            return base.CalculateCost() + durationDays * 50m;
        }

        // true = обнаружено взаимодействие (препарат уже принимается)
        public bool CheckForInteractions(List<string> currentMedications)
        {
            if (currentMedications == null)
                return false;

            return currentMedications.Contains(medicationName);
        }
    // Лабораторная работа № 2
    }
}
