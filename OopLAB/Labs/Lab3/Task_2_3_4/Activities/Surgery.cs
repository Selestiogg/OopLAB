using System;
using System.Collections.Generic;

namespace HospitalSystem.Activities
{
    public class Surgery : ClinicalActivity
    {
        private string surgeryType;
        private List<string> surgicalTeam = new List<string>();
        private int durationMinutes;

        public Surgery(string title, string patientId, string doctorId,
                       string surgeryType, int durationMinutes)
            : base(title, patientId, doctorId)
        {
            if (durationMinutes <= 0)
                throw new ArgumentException("durationMinutes must be > 0");

            this.surgeryType = surgeryType ?? "";
            this.durationMinutes = durationMinutes;
        }

        public Surgery(string title, string patientId, string doctorId, string surgeryType)
            : this(title, patientId, doctorId, surgeryType, 60)
        {
        }

        public void AddTeamMember(string staffId)
        {
            if (string.IsNullOrWhiteSpace(staffId))
                throw new ArgumentException("staffId is empty");

            if (!surgicalTeam.Contains(staffId))
                surgicalTeam.Add(staffId);
        }

        public sealed override bool Schedule(DateTime when, string locationId)
        {
            if (surgicalTeam.Count == 0)
            {
                Console.WriteLine("  [Surgery] Хирургическая бригада не назначена");
                return false;
            }

            if (string.IsNullOrWhiteSpace(locationId) || !locationId.StartsWith("OR"))
            {
                Console.WriteLine("  [Surgery] Нужна операционная (код OR-...), получено: " + locationId);
                return false;
            }

            return base.Schedule(when, locationId);
        }

        public override bool Execute()
        {
            bool ok = base.Execute();

            if (ok)
                Console.WriteLine("  [Surgery] Протоколы: стерилизация, анестезия, операция " + surgeryType +
                                  ", " + durationMinutes + " мин");

            return ok;
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                   " | Surgery: " + surgeryType +
                   ", duration: " + durationMinutes + " min" +
                   ", team: " + surgicalTeam.Count;
        }

        public override bool RequiresApproval()
        {
            return true;
        }

        public override int GetPriority()
        {
            return base.GetPriority() + 2;
        }

        public override int GetEstimatedDurationMinutes()
        {
            return durationMinutes;
        }
    }
}
