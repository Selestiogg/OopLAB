using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
    /// <summary>
    /// Класс выписного отчёта пациента
    /// </summary>
    public class DischargeReport : ClinicalDocument
    {
        private string _patientId;
        private DateTime _admissionDate;
        private DateTime _dischargeDate;
        private string _dischargeSummary;
        private static int _reportCounter = 2000;

        public DischargeReport(string patientId, DateTime admissionDate, DateTime dischargeDate, string dischargeSummary)
        {
            _patientId = patientId;
            _admissionDate = admissionDate;
            _dischargeDate = dischargeDate;
            _dischargeSummary = dischargeSummary;
        }

        public override string EntityType => "DischargeReport";

        public override bool Validate()
        {
            return !string.IsNullOrEmpty(_patientId) && _dischargeDate > _admissionDate;
        }

        public override bool Save()
        {
            Console.WriteLine($"Сохранение выписки для пациента: {_patientId}");
            return true;
        }

        protected override string GenerateId()
        {
            return $"DR-{++_reportCounter}";
        }

        public override bool Sign(string doctorId)
        {
            if (_signatures.Count >= 1)
            {
                Console.WriteLine("Требуется минимум 1 подпись перед добавлением второй");
                _signatures.Add(doctorId);
                return true;
            }
            _signatures.Add(doctorId);
            return true;
        }

        public override List<string> GetSignatures()
        {
            return new List<string>(_signatures);
        }

        protected override DateTime CalculateValidity()
        {
            return _dischargeDate.AddDays(30);
        }

        public override void Archive()
        {
            base.Archive();
            Console.WriteLine("Страховая компания уведомлена об архивировании выписки");
        }

        public string GetPatientId() => _patientId;
        public DateTime GetAdmissionDate() => _admissionDate;
        public DateTime GetDischargeDate() => _dischargeDate;
        public string GetDischargeSummary() => _dischargeSummary;
    }
}
