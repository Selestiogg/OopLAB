using System;
using System.Collections.Generic;

namespace HospitalSystem.Procedures
{
    public class Surgery : Treatment
    {
        private string surgeryType;
        private int durationMinutes;
        private string anesthesiaType;
        private List<string> surgicalTeam = new List<string>();

        public Surgery(string procedureName, string patientId, decimal cost,
                       string surgeryType, int durationMinutes, string anesthesiaType)
            : base(procedureName, patientId, cost)
        {
            if (durationMinutes <= 0)
                throw new ArgumentException("durationMinutes must be > 0");

            this.surgeryType = surgeryType ?? "";
            this.durationMinutes = durationMinutes;
            this.anesthesiaType = anesthesiaType ?? "";
        }

        public override bool Perform()
        {
            Console.WriteLine("  [Surgery] Perform: " + surgeryType);

            if (surgicalTeam.Count == 0)
            {
                Console.WriteLine("  [Surgery] Хирургическая бригада не назначена");
                return false;
            }

            bool ok = base.Perform();

            if (ok)
                Console.WriteLine("  [Surgery] Операция проведена, длительность " + durationMinutes +
                                  " мин, бригада: " + surgicalTeam.Count + " чел.");

            return ok;
        }

        public override decimal CalculateCost()
        {
            decimal anesthesiaCost = anesthesiaType == "general" ? 20000m : 5000m;
            decimal theaterCost = durationMinutes * 100m;

            return base.CalculateCost() + anesthesiaCost + theaterCost;
        }

        public void AssignTeam(List<string> staffIds)
        {
            if (staffIds == null || staffIds.Count == 0)
                throw new ArgumentException("staffIds is empty");

            surgicalTeam = new List<string>(staffIds);
        }

        public void AddTeamMember(string staffId)
        {
            if (string.IsNullOrWhiteSpace(staffId))
                throw new ArgumentException("staffId is empty");

            if (!surgicalTeam.Contains(staffId))
                surgicalTeam.Add(staffId);
        }

        public bool PreOperativeCheck()
        {
            if (!ValidatePrerequisites()) return false;
            if (!HasDoctor) return false;
            if (surgicalTeam.Count < 2) return false;
            if (durationMinutes <= 0) return false;
            if (string.IsNullOrWhiteSpace(anesthesiaType)) return false;

            return true;
        }
    // Лабораторная работа № 2
    }
}
