using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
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
