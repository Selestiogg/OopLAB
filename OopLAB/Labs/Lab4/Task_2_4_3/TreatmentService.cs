using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_3
{
    /// <summary>
    /// Сервис лечения - реализует MedicalService<Treatment> и ISchedulable и IMedicalEntity
    /// </summary>
    public class TreatmentService : MedicalService<Treatment>, ISchedulable, IMedicalEntity
    {
        private string _patientId;
        private string _doctorId;
        private string _treatmentType;
        private TimeSlot _timeSlot;
        private string _id;
        private DateTime _createdAt;
        private DateTime _modifiedAt;

        public string Id => _id;
        public DateTime CreatedAt => _createdAt;
        public DateTime ModifiedAt => _modifiedAt;

        public TreatmentService(string patientId, string doctorId, string treatmentType)
        {
            _patientId = patientId;
            _doctorId = doctorId;
            _treatmentType = treatmentType;
            _id = $"SVC-{Guid.NewGuid().ToString().Substring(0, 8)}";
            _createdAt = DateTime.Now;
            _modifiedAt = DateTime.Now;
        }

        public void RecordChange(string user, string action)
        {
            _modifiedAt = DateTime.Now;
            Console.WriteLine($"[AUDIT] {DateTime.Now:g} - Пользователь: {user}, Действие: {action}, Лечение: {_id}");
        }

        // ===== Реализация MedicalService<Treatment> =====

        protected override bool OnBeforeExecute()
        {
            Console.WriteLine($"  Проверка назначенного врача: {_doctorId}");
            if (string.IsNullOrEmpty(_doctorId))
            {
                Console.WriteLine("  Ошибка: Врач не назначен");
                return false;
            }
            return true;
        }

        public override Treatment Execute()
        {
            var treatment = new Treatment(_patientId, _treatmentType);
            Console.WriteLine($"  Лечение создано: {treatment.TreatmentType} (ID: {treatment.TreatmentId})");
            return treatment;
        }

        protected override void OnAfterExecute(Treatment result)
        {
            if (result != null)
            {
                Console.WriteLine($"  Планирование следующего визита на {result.ScheduledDate:g}");
            }
        }

        // ===== Реализация ISchedulable =====

        public bool Schedule(DateTime when, string locationId)
        {
            _timeSlot = new TimeSlot(when, when.AddHours(1), locationId);
            Console.WriteLine($"  Лечение запланировано на {when:g} в {locationId}");
            return true;
        }

        public bool Cancel(string reason)
        {
            _timeSlot = null;
            Console.WriteLine($"  Лечение отменено: {reason}");
            return true;
        }

        public TimeSlot GetTimeSlot() => _timeSlot;

        public string GetPatientId() => _patientId;
        public string GetDoctorId() => _doctorId;
        public string GetTreatmentType() => _treatmentType;
    }
}
