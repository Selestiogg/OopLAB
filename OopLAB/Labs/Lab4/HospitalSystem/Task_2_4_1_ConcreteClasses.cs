using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.HospitalSystem
{
    // ===== TASK 2.4.1: КОНКРЕТНЫЕ КЛАССЫ =====

    /// <summary>
    /// Класс медицинского сертификата
    /// </summary>
    public class MedicalCertificate : ClinicalDocument
    {
        private string _certificateType;
        private string _issuingDoctorId;
        private DateTime _validUntil;
        private static int _certificateCounter = 1000;

        public MedicalCertificate(string certificateType, string issuingDoctorId)
        {
            _certificateType = certificateType;
            _issuingDoctorId = issuingDoctorId;
            _validUntil = DateTime.Now.AddYears(1);
        }

        public override string EntityType => "MedicalCertificate";

        public override bool Validate()
        {
            return !string.IsNullOrEmpty(_certificateType) && !string.IsNullOrEmpty(_issuingDoctorId);
        }

        public override bool Save()
        {
            Console.WriteLine($"Сохранение медицинского сертификата: {_certificateType}");
            return true;
        }

        protected override string GenerateId()
        {
            return $"MC-{++_certificateCounter}";
        }

        public override bool Sign(string doctorId)
        {
            _signatures.Add(doctorId);
            Console.WriteLine($"Сертификат подписан врачом: {doctorId}");
            return true;
        }

        public override List<string> GetSignatures()
        {
            return new List<string>(_signatures);
        }

        protected override DateTime CalculateValidity()
        {
            return DateTime.Now.AddYears(1);
        }

        public string GetCertificateType() => _certificateType;
        public string GetIssuingDoctorId() => _issuingDoctorId;
        public DateTime GetValidUntil() => _validUntil;
    }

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

    /// <summary>
    /// Класс хирургического отчёта
    /// </summary>
    public class SurgicalReport : ClinicalDocument
    {
        private string _surgeryType;
        private string _surgeonId;
        private List<string> _assistants;
        private int _durationMinutes;
        private string _complications;
        private static int _reportCounter = 3000;

        public SurgicalReport(string surgeryType, string surgeonId, int durationMinutes, string complications = "")
        {
            _surgeryType = surgeryType;
            _surgeonId = surgeonId;
            _durationMinutes = durationMinutes;
            _complications = complications;
            _assistants = new List<string>();
        }

        public override string EntityType => "SurgicalReport";

        public override bool Validate()
        {
            return !string.IsNullOrEmpty(_surgeryType) && !string.IsNullOrEmpty(_surgeonId) && _durationMinutes > 0;
        }

        public override bool Save()
        {
            Console.WriteLine($"Сохранение хирургического отчёта: {_surgeryType}");
            return true;
        }

        protected override string GenerateId()
        {
            return $"SR-{++_reportCounter}";
        }

        public override bool Sign(string doctorId)
        {
            if (_signatures.Count == 0 && doctorId != _surgeonId)
            {
                Console.WriteLine("Первая подпись должна быть от хирурга");
                return false;
            }

            if (_signatures.Count == 0 || (doctorId == _surgeonId && _signatures.Count == 0))
            {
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
            return DateTime.Now.AddYears(10);
        }

        public void AddAssistant(string assistantId)
        {
            _assistants.Add(assistantId);
        }

        public string GetSurgeryType() => _surgeryType;
        public string GetSurgeonId() => _surgeonId;
        public int GetDurationMinutes() => _durationMinutes;
        public string GetComplications() => _complications;
        public List<string> GetAssistants() => new List<string>(_assistants);
    }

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

    /// <summary>
    /// Класс записей сестринского обслуживания
    /// </summary>
    public class NursingNote : ClinicalObservation
    {
        private string _nurseId;
        private string _shift;

        public NursingNote(string patientId, string nurseId, string shift) : base(patientId)
        {
            _nurseId = nurseId;
            _shift = shift;
            _status = "Created";
        }

        protected override bool Validate()
        {
            if (string.IsNullOrEmpty(_nurseId))
            {
                Console.WriteLine("Ошибка: ID сестры не заполнен");
                return false;
            }
            return true;
        }

        public override bool Process()
        {
            _status = "Processed";
            Console.WriteLine($"Записи сестры {_nurseId} обработаны");
            return true;
        }

        public override bool Review(string reviewerId)
        {
            _status = "Reviewed";
            Console.WriteLine($"Записи рецензированы врачом {reviewerId}");
            return true;
        }

        public override bool RecordObservation(string observation)
        {
            string timestampedObservation = $"[{DateTime.Now:HH:mm:ss}] {observation}";
            _observations.Add(timestampedObservation);
            Console.WriteLine($"Наблюдение записано: {timestampedObservation}");
            return true;
        }

        public override List<string> GetObservations()
        {
            return new List<string>(_observations);
        }

        public string GetNurseId() => _nurseId;
        public string GetShift() => _shift;
    }
}
