using System;

namespace HospitalSystem
{
    public class OutPatient : Patient
    {
        private DateTime nextAppointmentDate;
        private int visitCount;

        public OutPatient(string firstName, string lastName, DateTime dateOfBirth, string insuranceId,
                          DateTime nextAppointmentDate, int visitCount)
            : base(firstName, lastName, dateOfBirth, insuranceId)
        {
            if (visitCount < 0)
                throw new ArgumentException("visitCount < 0");

            this.nextAppointmentDate = nextAppointmentDate;
            this.visitCount = visitCount;
        }

        public override decimal CalculateBill()
        {
            return base.CalculateBill() + visitCount * 1500m;
        }

        public void ScheduleFollowUp(DateTime date)
        {
            if (date <= DateTime.Now)
                throw new ArgumentException("date must be in the future");

            nextAppointmentDate = date;
            visitCount++;
        }
    // Лабораторная работа № 2
    }
}
