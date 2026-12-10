using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
    /// <summary>
    /// Класс лабораторного отчёта
    /// </summary>
    public class LabReport : ClinicalDocument
    {
        private Dictionary<string, string> _testResults;
        private string _labTechnicianId;
        private string _reviewingDoctorId;
        private static int _reportCounter = 4000;

        public LabReport(string labTechnicianId)
        {
            _labTechnicianId = labTechnicianId;
            _testResults = new Dictionary<string, string>();
        }

        public override string EntityType => "LabReport";

        public override bool Validate()
        {
            return _testResults.Count > 0 && !string.IsNullOrEmpty(_labTechnicianId);
        }

        public override bool Save()
        {
            Console.WriteLine($"Сохранение лабораторного отчёта");
            return true;
        }

        protected override string GenerateId()
        {
            return $"LR-{++_reportCounter}";
        }

        public override bool Sign(string doctorId)
        {
            if (_signatures.Count == 0)
            {
                // Первая подпись - техник
                if (doctorId == _labTechnicianId)
                {
                    _signatures.Add(doctorId);
                    _reviewingDoctorId = null;
                    return true;
                }
                else
                {
                    Console.WriteLine("Первая подпись должна быть от лаборанта");
                    return false;
                }
            }
            else
            {
                // Вторая подпись - врач
                _reviewingDoctorId = doctorId;
                _signatures.Add(doctorId);
                return true;
            }
        }

        public override List<string> GetSignatures()
        {
            return new List<string>(_signatures);
        }

        protected override DateTime CalculateValidity()
        {
            return DateTime.Now.AddMonths(6);
        }

        public void AddTestResult(string testName, string result)
        {
            _testResults[testName] = result;
        }

        public Dictionary<string, string> GetTestResults()
        {
            return new Dictionary<string, string>(_testResults);
        }

        public string GetLabTechnicianId() => _labTechnicianId;
        public string GetReviewingDoctorId() => _reviewingDoctorId;
    }
}
