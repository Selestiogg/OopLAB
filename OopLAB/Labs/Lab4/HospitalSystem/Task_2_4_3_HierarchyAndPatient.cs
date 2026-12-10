using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.HospitalSystem
{
    // ===== TASK 2.4.3: УРОВЕНЬ 2 - БАЗОВЫЙ АБСТРАКТНЫЙ КЛАСС =====

    /// <summary>
    /// Базовый абстрактный класс, реализующий IMedicalEntity
    /// </summary>
    public abstract class BaseEntity : IMedicalEntity
    {
        protected string _id;
        protected DateTime _createdAt;
        protected DateTime _modifiedAt;

        public string Id => _id;
        public DateTime CreatedAt => _createdAt;
        public DateTime ModifiedAt => _modifiedAt;

        public BaseEntity()
        {
            _createdAt = DateTime.Now;
            _modifiedAt = DateTime.Now;
            _id = GenerateId();
            Initialize();
        }

        public void RecordChange(string user, string action)
        {
            _modifiedAt = DateTime.Now;
            Console.WriteLine($"[AUDIT] {DateTime.Now:g} - Пользователь: {user}, Действие: {action}, Сущность: {_id}");
        }

        public abstract bool Validate();
        protected abstract void Initialize();
        protected abstract string GenerateId();
        protected abstract void OnBeforeSave();
        protected abstract void OnAfterSave();
        protected abstract bool SaveToStorage();

        public bool SaveEntity()
        {
            try
            {
                Console.WriteLine($"[SaveEntity] Начало сохранения сущности {_id}");

                Console.WriteLine("  Шаг 1: Валидация...");
                if (!Validate())
                {
                    Console.WriteLine("  ✗ Валидация не пройдена");
                    return false;
                }
                Console.WriteLine("  ✓ Валидация успешна");

                Console.WriteLine("  Шаг 2: Подготовка к сохранению...");
                OnBeforeSave();

                Console.WriteLine("  Шаг 3: Сохранение в хранилище...");
                if (!SaveToStorage())
                {
                    Console.WriteLine("  ✗ Сохранение не прошло");
                    return false;
                }
                Console.WriteLine("  ✓ Сохранение успешно");

                Console.WriteLine("  Шаг 4: Финализация...");
                OnAfterSave();

                Console.WriteLine($"[SaveEntity] Сохранение завершено\n");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ✗ Ошибка: {ex.Message}");
                return false;
            }
        }
    }

    // ===== TASK 2.4.3: УРОВЕНЬ 3 - КЛИНИЧЕСКИЙ КЛАСС =====

    /// <summary>
    /// Абстрактный класс ClinicalEntity реализует IMedicalEntity + IValidatable + IPersistable
    /// Итого 4 интерфейса: IIdentifiable, IAuditable, IValidatable, IPersistable
    /// </summary>
    public abstract class ClinicalEntity : BaseEntity, IValidatable, IPersistable
    {
        protected List<string> _validationErrors;

        public ClinicalEntity()
        {
            _validationErrors = new List<string>();
        }

        public override abstract bool Validate();

        public virtual List<string> GetValidationErrors()
        {
            _validationErrors.Clear();
            if (string.IsNullOrEmpty(_id))
                _validationErrors.Add("ID не может быть пустым");
            return new List<string>(_validationErrors);
        }

        public bool Save()
        {
            return SaveEntity();
        }

        public abstract bool Delete();
        public abstract void Load(string id);
        public abstract string GetDepartment();
        public abstract string GetClinicalCategory();
    }

    // ===== TASK 2.4.3: УРОВЕНЬ 4 - ПЕРСОНАЛЬНАЯ СУЩНОСТЬ =====

    /// <summary>
    /// Абстрактный класс PersonEntity реализует ClinicalEntity + ISchedulable + INotifiable
    /// Итого 6 интерфейсов: IIdentifiable, IAuditable, IValidatable, IPersistable, ISchedulable, INotifiable
    /// </summary>
    public abstract class PersonEntity : ClinicalEntity, ISchedulable, INotifiable
    {
        protected string _status;
        protected List<TimeSlot> _timeSlots;
        protected List<string> _notifications;

        public PersonEntity()
        {
            _status = "Active";
            _timeSlots = new List<TimeSlot>();
            _notifications = new List<string>();
        }

        public abstract bool Schedule(DateTime when, string locationId);

        public virtual bool Cancel(string reason)
        {
            _status = "Cancelled";
            Console.WriteLine($"Статус изменён на 'Cancelled' по причине: {reason}");
            return true;
        }

        public abstract TimeSlot GetTimeSlot();

        public virtual void SendNotification(string message)
        {
            _notifications.Add(message);
            Console.WriteLine($"[NOTIFICATION] {message}");
        }

        public abstract List<string> GetPreferredChannels();
        public abstract string GetFullName();
        public abstract decimal CalculateBill();
    }

    // ===== TASK 2.4.3: УРОВЕНЬ 5 - КОНКРЕТНЫЙ КЛАСС ПАЦИЕНТА =====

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

        public override List<string> GetPreferredChannels()
        {
            return new List<string> { "Email", "SMS", "App" };
        }

        public override string GetFullName()
        {
            return $"{_firstName} {_lastName}";
        }

        public override decimal CalculateBill()
        {
            return _procedures.Count * 500;
        }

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

        public void AddProcedure(string procedureName)
        {
            _procedures.Add(procedureName);
            Console.WriteLine($"Пациенту {GetFullName()} назначена процедура: {procedureName}");
        }

        public List<string> GetProcedures() => new List<string>(_procedures);
    }
}
