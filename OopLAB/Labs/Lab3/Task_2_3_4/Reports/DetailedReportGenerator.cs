using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class DetailedReportGenerator : ReportGenerator
    {
        public override string Generate(Patient patient)
        {
            return base.Generate(patient) +
                   "\n  Detailed medical history -> " + patient.GetTreatmentPlan();
        }

        public override string Generate(Doctor doctor)
        {
            return base.Generate(doctor) +
                   "\n  Detailed statistics -> daily tasks: " + doctor.PerformDailyTasks().Count +
                   ", access level: " + doctor.GetAccessLevel();
        }

        public sealed override string Generate(string departmentName)
        {
            return base.Generate(departmentName) +
                   " | Financial indicators: revenue 1200000, expenses 900000, profit 300000";
        }

        public string Generate(Patient patient, bool includeBilling)
        {
            string report = Generate(patient);

            if (includeBilling)
                report = report + "\n  Billing -> " + patient.CalculateBill();

            return report;
        }

        public string Generate(Doctor doctor, string period)
        {
            if (string.IsNullOrWhiteSpace(period))
                throw new ArgumentException("period is empty");

            return Generate(doctor) + "\n  Period: " + period;
        }

        public override string GetReportTitle()
        {
            return "Detailed " + base.GetReportTitle();
        }
    }
}
