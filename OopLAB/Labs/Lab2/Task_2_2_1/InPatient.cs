using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class InPatient : Patient
    {
        private string roomNumber;
        private DateTime admissionDate;
        private DateTime expectedDischargeDate;

        public InPatient(string firstName, string lastName, DateTime dateOfBirth, string insuranceId,
                         string roomNumber, DateTime admissionDate, DateTime expectedDischargeDate)
            : base(firstName, lastName, dateOfBirth, insuranceId)
        {
            if (expectedDischargeDate < admissionDate)
                throw new ArgumentException("expectedDischargeDate < admissionDate");

            this.roomNumber = roomNumber;
            this.admissionDate = admissionDate;
            this.expectedDischargeDate = expectedDischargeDate;
        }

        public override decimal CalculateBill()
        {
            int days = (int)(expectedDischargeDate - admissionDate).TotalDays;
            if (days < 1) days = 1;

            return base.CalculateBill() + days * 3000m;
        }

        public override string GetTreatmentPlan()
        {
            return base.GetTreatmentPlan() +
                   "\n  Стационарное лечение: палата " + roomNumber +
                   ", выписка запланирована на " + expectedDischargeDate.ToShortDateString();
        }

        public void ExtendStay(int days)
        {
            if (days <= 0)
                throw new ArgumentException("days must be > 0");

            expectedDischargeDate = expectedDischargeDate.AddDays(days);
        }

        public override List<string> PerformDailyTasks()
        {
            List<string> tasks = base.PerformDailyTasks();
            tasks.Add("Attend daily ward rounds");
            tasks.Add("Follow inpatient treatment plan");
            TraceStep("InPatient", tasks);
            return tasks;
        }

        public override string GenerateReport()
        {
            return base.GenerateReport() +
                   " | Room: " + roomNumber +
                   " | Admitted: " + admissionDate.ToShortDateString() +
                   " | Expected discharge: " + expectedDischargeDate.ToShortDateString();
        }

        public sealed override bool RequestService(string serviceType)
        {
            if (!base.RequestService(serviceType))
                return false;

            Console.WriteLine("  [InPatient] Запрос '" + serviceType +
                              "' передан дежурной медсестре, палата " + roomNumber);
            return true;
        }
    }
}
