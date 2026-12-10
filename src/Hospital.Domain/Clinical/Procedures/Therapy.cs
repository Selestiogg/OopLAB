using System;
using System.Collections.Generic;

namespace HospitalSystem.Procedures
{
    public class Therapy : Treatment
    {
        protected string therapistId = "";
        protected int sessionCount;
        protected int sessionDurationMinutes;
        protected List<DateTime> scheduledSessions = new List<DateTime>();

        public Therapy(string procedureName, string patientId, decimal cost,
                       int sessionCount, int sessionDurationMinutes)
            : base(procedureName, patientId, cost)
        {
            if (sessionCount <= 0)
                throw new ArgumentException("sessionCount must be > 0");
            if (sessionDurationMinutes <= 0)
                throw new ArgumentException("sessionDurationMinutes must be > 0");

            this.sessionCount = sessionCount;
            this.sessionDurationMinutes = sessionDurationMinutes;
        }

        public override bool Perform()
        {
            Console.WriteLine("  [Therapy] Perform: вызываем base (Treatment)");
            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [Therapy] Терапевтический сеанс: " + sessionDurationMinutes +
                                  " мин, всего сеансов " + sessionCount);

            return ok;
        }

        public override decimal CalculateCost()
        {
            return base.CalculateCost() * sessionCount;
        }

        public bool ScheduleSession(DateTime dateTime)
        {
            if (dateTime <= DateTime.Now)
                return false;
            if (scheduledSessions.Count >= sessionCount)
                return false;

            scheduledSessions.Add(dateTime);
            return true;
        }

        public void AssignTherapist(string therapistId)
        {
            if (string.IsNullOrWhiteSpace(therapistId))
                throw new ArgumentException("therapistId is empty");

            this.therapistId = therapistId;
        }
    // Лабораторная работа № 2
    }
}
