using System;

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
            // чем меньше уровень триажа, тем срочнее случай и выше надбавка
            return base.CalculateBill() + (6 - triageLevel) * 5000m;
        }

        public override string GetTreatmentPlan()
        {
            return base.GetTreatmentPlan() +
                   "\n  Экстренное лечение: триаж " + triageLevel +
                   ", жалоба: " + chiefComplaint +
                   ", поступил в " + arrivalTime.ToShortTimeString();
        }
    // Лабораторная работа № 2
    }
}
