using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class EmergencyPatient : Patient
    {
        private int triageLevel;
        private DateTime arrivalTime;
        private string chiefComplaint;

        public EmergencyPatient(string firstName, string lastName, DateTime dateOfBirth, string insuranceId,
                                int triageLevel, DateTime arrivalTime, string chiefComplaint)
            : base(firstName, lastName, dateOfBirth, insuranceId)
        {
            if (triageLevel < 1 || triageLevel > 5)
                throw new ArgumentException("triageLevel 1..5");

            this.triageLevel = triageLevel;
            this.arrivalTime = arrivalTime;
            this.chiefComplaint = chiefComplaint ?? "";
        }

        public override decimal CalculateBill()
        {
            return base.CalculateBill() + (6 - triageLevel) * 5000m;
        }

        public override string GetTreatmentPlan()
        {
            return base.GetTreatmentPlan() +
                   "\n  Экстренное лечение: триаж " + triageLevel +
                   ", жалоба: " + chiefComplaint +
                   ", поступил в " + arrivalTime.ToShortTimeString();
        }

        public override int GetAccessLevel()
        {
            return 1;
        }

        public override List<string> PerformDailyTasks()
        {
            List<string> tasks = base.PerformDailyTasks();
            tasks.Add("Follow emergency treatment protocol");
            TraceStep("EmergencyPatient", tasks);
            return tasks;
        }

        public sealed override string GenerateReport()
        {
            return base.GenerateReport() +
                   " | Triage level: " + triageLevel +
                   " | Chief complaint: " + chiefComplaint;
        }
    }
}
