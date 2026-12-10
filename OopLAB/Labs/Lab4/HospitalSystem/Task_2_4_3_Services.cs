using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.HospitalSystem
{
    // ===== TASK 2.4.3: ПАРАЛЛЕЛЬНАЯ ЦЕПОЧКА - МЕДИЦИНСКИЕ УСЛУГИ =====

    /// <summary>
    /// Генерический абстрактный класс для медицинских услуг
    /// </summary>
    public abstract class MedicalService<T>
    {
        protected string _serviceId;
        protected string _status;

        public MedicalService()
        {
            _serviceId = $"SVC-{Guid.NewGuid().ToString().Substring(0, 8)}";
            _status = "Initialized";
        }

        protected abstract bool OnBeforeExecute();
        public abstract T Execute();
        protected abstract void OnAfterExecute(T result);

        public bool RunService()
        {
            try
            {
                Console.WriteLine($"[RunService] Запуск сервиса {_serviceId}");

                Console.WriteLine("  Шаг 1: Подготовка...");
                if (!OnBeforeExecute())
                {
                    Console.WriteLine("  ✗ Подготовка не пройдена");
                    return false;
                }
                Console.WriteLine("  ✓ Подготовка успешна");

                Console.WriteLine("  Шаг 2: Выполнение...");
                T result = Execute();
                if (result == null)
                {
                    Console.WriteLine("  ✗ Выполнение не прошло");
                    return false;
                }
                Console.WriteLine("  ✓ Выполнение успешно");

                Console.WriteLine("  Шаг 3: Финализация...");
                OnAfterExecute(result);

                Console.WriteLine($"[RunService] Сервис завершён\n");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ✗ Ошибка: {ex.Message}");
                return false;
            }
        }

        public string GetServiceId() => _serviceId;
        public string GetStatus() => _status;
    }

    /// <summary>
    /// Сервис пациентов - реализует MedicalService<Patient> и INotifiable и IMedicalEntity
    /// </summary>
    public class PatientService : MedicalService<Patient>, INotifiable, IMedicalEntity
    {
        private string _patientFirstName;
        private string _patientLastName;
        private string _patientEmail;
        private string _id;
        private DateTime _createdAt;
        private DateTime _modifiedAt;

        public string Id => _id;
        public DateTime CreatedAt => _createdAt;
        public DateTime ModifiedAt => _modifiedAt;

        public PatientService(string firstName, string lastName, string email)
        {
            _patientFirstName = firstName;
            _patientLastName = lastName;
            _patientEmail = email;
            _id = $"SVC-{Guid.NewGuid().ToString().Substring(0, 8)}";
            _createdAt = DateTime.Now;
            _modifiedAt = DateTime.Now;
        }

        public void RecordChange(string user, string action)
        {
            _modifiedAt = DateTime.Now;
            Console.WriteLine($"[AUDIT] {DateTime.Now:g} - Пользователь: {user}, Действие: {action}, Сервис: {_id}");
        }

        protected override bool OnBeforeExecute()
        {
            Console.WriteLine($"  Проверка данных пациента: {_patientFirstName} {_patientLastName}");
            if (string.IsNullOrEmpty(_patientFirstName) || string.IsNullOrEmpty(_patientLastName))
            {
                Console.WriteLine("  Ошибка: Недостаточно данных пациента");
                return false;
            }
            return true;
        }

        public override Patient Execute()
        {
            var patient = new Patient(_patientFirstName, _patientLastName, _patientEmail);
            Console.WriteLine($"  Пациент создан: {patient.GetFullName()}");
            return patient;
        }

        protected override void OnAfterExecute(Patient result)
        {
            if (result != null)
            {
                result.SendNotification("Вы зарегистрированы в системе. Сервис завершён.");
            }
        }

        public void SendNotification(string message)
        {
            Console.WriteLine($"[SERVICE NOTIFICATION] {message} для пациента {_patientFirstName}");
        }

        public List<string> GetPreferredChannels()
        {
            return new List<string> { "Email", "SMS" };
        }
    }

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
