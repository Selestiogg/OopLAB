using System;
using System.Collections.Generic;

namespace HospitalSystem.Procedures
{
    public class OccupationalTherapy : Therapy
    {
        private List<string> rehabilitationGoals = new List<string>();

        public OccupationalTherapy(string procedureName, string patientId, decimal cost,
                                   int sessionCount, int sessionDurationMinutes)
            : base(procedureName, patientId, cost, sessionCount, sessionDurationMinutes)
        {
        }

        public override bool Perform()
        {
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [OccupationalTherapy] Реабилитационные активности, целей: " +
                                  rehabilitationGoals.Count);

            return ok;
        }

        public void AddGoal(string goal)
        {
            if (string.IsNullOrWhiteSpace(goal))
                throw new ArgumentException("goal is empty");

            rehabilitationGoals.Add(goal);
        }
    // Лабораторная работа № 2
    }
}
