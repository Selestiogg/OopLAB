using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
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
}
