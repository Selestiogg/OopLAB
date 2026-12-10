using System;
using System.Collections.Generic;

namespace HospitalSystem
{
    public class DiagnosticReport
    {
        public enum ReportStatus
        {
            Draft,
            Submitted,
            Approved,
            Rejected
        }

        private List<LabTest> labTests = new List<LabTest>();
        private List<ImagingStudy> imagingStudies = new List<ImagingStudy>();
        private ReportStatus status;

        public DiagnosticReport()
        {
            status = ReportStatus.Draft;
        }

        public ReportStatus Status
        {
            get { return status; }
        }

        public bool HasCriticalFindings
        {
            get
            {
                foreach (var t in labTests)
                {
                    if (t.HasAbnormalResults)
                        return true;
                }
                return false;
            }
        }

        public void AddTest(LabTest test)
        {
            if (test == null)
                throw new ArgumentException("test is null");

            labTests.Add(test);
        }

        public void AddImagingStudy(ImagingStudy study)
        {
            if (study == null)
                throw new ArgumentException("study is null");

            imagingStudies.Add(study);
        }

        public void Submit()
        {
            if (status != ReportStatus.Draft)
                throw new ReportStatusException("only Draft can be submitted");

            status = ReportStatus.Submitted;
        }

        public void Approve(string approverId)
        {
            if (string.IsNullOrWhiteSpace(approverId))
                throw new ArgumentException("approverId is empty");
            if (status != ReportStatus.Submitted)
                throw new ReportStatusException("only Submitted can be approved");

            status = ReportStatus.Approved;
        }

        public string GenerateReport()
        {
            return GenerateReport(true, true);
        }

        public string GenerateReport(bool includeLabTests, bool includeImaging)
        {
            string result = "=== Report ===\n";

            if (includeLabTests)
            {
                result = result + "Lab tests:\n";
                foreach (var t in labTests)
                    result = result + "  " + t.ToString() + "\n";
            }

            if (includeImaging)
            {
                result = result + "Imaging:\n";
                foreach (var s in imagingStudies)
                    result = result + "  " + s.GenerateRadiologyReport() + "\n";
            }

            return result;
        }

        public string GenerateReport(string format)
        {
            if (format == "plain")
                return GenerateReport(true, true);
            if (format == "detailed")
                return GenerateReport(true, true);
            if (format == "summary")
                return GenerateReport(false, false);

            throw new ArgumentException("format: plain/detailed/summary");
        }

        public LabTest GetTestByName(string testName)
        {
            foreach (var t in labTests)
            {
                if (t.GetParameterByName(testName) != null)
                    return t;
            }
            return null;
        }

        public List<ImagingStudy> GetStudiesByModality(string modality)
        {
            List<ImagingStudy> result = new List<ImagingStudy>();

            foreach (var s in imagingStudies)
            {
                if (s.Modality.ToString() == modality)
                    result.Add(s);
            }

            return result;
        }
    // Лабораторная работа № 1
    }
}
