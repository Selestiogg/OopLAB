using System;
using System.Collections.Generic;

namespace HospitalSystem.Procedures
{
    public class PhysicalTherapy : Therapy
    {
        private List<string> exercisePlan = new List<string>();

        public PhysicalTherapy(string procedureName, string patientId, decimal cost,
                               int sessionCount, int sessionDurationMinutes)
            : base(procedureName, patientId, cost, sessionCount, sessionDurationMinutes)
        {
        }

        public override bool Perform()
        {
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [PhysicalTherapy] Выполнено упражнений: " + exercisePlan.Count);

            return ok;
        }

        public void AddExercise(string exercise)
        {
            if (string.IsNullOrWhiteSpace(exercise))
                throw new ArgumentException("exercise is empty");

            exercisePlan.Add(exercise);
        }
    // Лабораторная работа № 2
    }
}
