using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_3
{
    // ===== УРОВЕНЬ 5: КОНКРЕТНЫЙ КЛАСС ПАЦИЕНТА =====

    /// <summary>
    /// Класс Patient реализует PersonEntity + IBillable + IMonitorable
    /// Итого 8 интерфейсов: IIdentifiable, IAuditable, IValidatable, IPersistable, 
    /// ISchedulable, INotifiable, IBillable, IMonitorable
    /// </summary>
    public class Patient : PersonEntity, IBillable, IMonitorable
    {
        private string _firstName;
        private string _lastName;
        private string _email;
        private List<string> _procedures;
        private bool _isMonitored;
        private Dictionary<string, double> _monitoringReadings;

        public Patient(string firstName, string lastName, string email)
        {
            _firstName = firstName;
            _lastName = lastName;
            _email = email;
            _procedures = new List<string>();
            _isMonitored = false;
            _monitoringReadings = new Dictionary<string, double>();
        }

        // ===== Реализация от BaseEntity =====

        public override bool Validate()
        {
            _validationErrors.Clear();
            if (string.IsNullOrEmpty(_firstName)) _validationErrors.Add("Имя не заполнено");
            if (string.IsNullOrEmpty(_lastName)) _validationErrors.Add("Фамилия не заполнена");
            if (string.IsNullOrEmpty(_email)) _validationErrors.Add("Email не заполнен");
            return _validationErrors.Count == 0;
        }

        protected override void Initialize()
        {
            Console.WriteLine($"Инициализация пациента {_firstName} {_lastName}");
        }

        protected override string GenerateId()
        {
            return $"PAT-{Guid.NewGuid().ToString().Substring(0, 8)}";
        }

        protected override void OnBeforeSave()
        {
            Console.WriteLine($"  Подготовка пациента к сохранению: {GetFullName()}");
        }

        protected override void OnAfterSave()
        {
            Console.WriteLine($"  Пациент сохранён успешно в системе");
        }

        protected override bool SaveToStorage()
        {
            return true;
        }

        // ===== Реализация от ClinicalEntity =====

        public override bool Delete()
        {
            _status = "Deleted";
            Console.WriteLine($"Пациент {GetFullName()} удалён из системы");
            return true;
        }

        public override void Load(string id)
        {
            _id = id;
            Console.WriteLine($"Загружены данные пациента {id}");
        }

        public override string GetDepartment()
        {
            return "Амбулаторное отделение";
        }

        public override string GetClinicalCategory()
        {
            return "Пациент";
        }

        // ===== Реализация от PersonEntity (ISchedulable) =====

        public override bool Schedule(DateTime when, string locationId)
        {
            var timeSlot = new TimeSlot(when, when.AddHours(1), locationId);
            _timeSlots.Add(timeSlot);
            Console.WriteLine($"Приём {GetFullName()} назначен на {when:g} в {locationId}");
            return true;
        }

        public override TimeSlot GetTimeSlot()
        {
            return _timeSlots.Count > 0 ? _timeSlots[0] : null;
        }

        // ===== Реализация от PersonEntity (INotifiable) =====

        public override List<string> GetPreferredChannels()
        {
            return new List<string> { "Email", "SMS", "App" };
        }

        // ===== Реализация от PersonEntity =====

        public override string GetFullName()
        {
            return $"{_firstName} {_lastName}";
        }

        public override decimal CalculateBill()
        {
            return _procedures.Count * 500;
        }

        // ===== Реализация IBillable =====

        public decimal CalculateCost()
        {
            decimal total = 0;
            foreach (var proc in _procedures)
            {
                total += 500;
            }
            return total;
        }

        public string GenerateInvoice()
        {
            return $"Счёт для {GetFullName()}: {CalculateCost():C} за {_procedures.Count} процедур(ы)";
        }

        // ===== Реализация IMonitorable =====

        public void StartMonitoring(string patientId)
        {
            if (_id == patientId)
            {
                _isMonitored = true;
                Console.WriteLine($"Начат мониторинг пациента {GetFullName()}");
            }
        }

        public void StopMonitoring(string patientId)
        {
            if (_id == patientId)
            {
                _isMonitored = false;
                Console.WriteLine($"Мониторинг пациента {GetFullName()} остановлен");
            }
        }

        public Dictionary<string, double> GetCurrentReadings()
        {
            if (_isMonitored)
            {
                _monitoringReadings["HeartRate"] = 72;
                _monitoringReadings["BloodPressure"] = 120;
                _monitoringReadings["Temperature"] = 36.6;
            }
            return new Dictionary<string, double>(_monitoringReadings);
        }

        // ===== Вспомогательные методы =====

        public void AddProcedure(string procedureName)
        {
            _procedures.Add(procedureName);
            Console.WriteLine($"Пациенту {GetFullName()} назначена процедура: {procedureName}");
        }

        public List<string> GetProcedures() => new List<string>(_procedures);
    }
}
