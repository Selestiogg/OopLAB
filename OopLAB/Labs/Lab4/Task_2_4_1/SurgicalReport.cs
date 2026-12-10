using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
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
            // Первая подпись должна быть от хирурга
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
}
