using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class ReportGenerator
    {
        public virtual string Generate(Patient patient)
        {
            if (patient == null)
                throw new ArgumentException("patient is null");

            return "Patient report -> " + patient.GenerateReport();
        }

        public virtual string Generate(Doctor doctor)
        {
            if (doctor == null)
                throw new ArgumentException("doctor is null");

            return "Doctor report -> " + doctor.GenerateReport();
        }

        public virtual string Generate(string departmentName)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("departmentName is empty");

            return "Department report: " + departmentName;
        }

        public List<string> Generate(List<Patient> patients)
        {
            if (patients == null)
                throw new ArgumentException("patients is null");

            List<string> reports = new List<string>();
            foreach (Patient patient in patients)
                reports.Add(Generate(patient));

            return reports;
        }

        public List<string> Generate(List<Doctor> doctors)
        {
            if (doctors == null)
                throw new ArgumentException("doctors is null");

            List<string> reports = new List<string>();
            foreach (Doctor doctor in doctors)
                reports.Add(Generate(doctor));

            return reports;
        }

        public virtual string GetReportTitle()
        {
            return "Hospital report";
        }

        public virtual string FormatFooter()
        {
            return "End of report";
        }
    }
}
