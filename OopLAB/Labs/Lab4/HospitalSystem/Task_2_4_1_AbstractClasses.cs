using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.HospitalSystem
{
    // ===== TASK 2.4.1: АБСТРАКТНЫЕ КЛАССЫ =====

    /// <summary>
    /// Абстрактный базовый класс для медицинских сущностей
    /// </summary>
    public abstract class MedicalEntity
    {
        protected string _id;
        protected DateTime _lastModified;

        public MedicalEntity()
        {
            _id = GenerateId();
            _lastModified = DateTime.Now;
        }

        public abstract string EntityType { get; }
        public abstract bool Validate();
        public abstract bool Save();
        protected abstract string GenerateId();

        public virtual Dictionary<string, string> GetMetadata()
        {
            return new Dictionary<string, string>
            {
                { "EntityType", EntityType },
                { "LastModified", _lastModified.ToString("yyyy-MM-dd HH:mm:ss") },
                { "Id", _id }
            };
        }

        public bool SaveEntity()
        {
            try
            {
                if (!Validate())
                {
                    Console.WriteLine($"Ошибка валидации для {EntityType}");
                    return false;
                }

                if (!Save())
                {
                    Console.WriteLine($"Ошибка сохранения {EntityType}");
                    return false;
                }

                _lastModified = DateTime.Now;
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Исключение при сохранении: {ex.Message}");
                return false;
            }
        }

        public string GetId() => _id;
    }

    /// <summary>
    /// Абстрактный класс для клинических документов
    /// </summary>
    public abstract class ClinicalDocument : MedicalEntity
    {
        protected string _status;
        protected List<string> _signatures;

        public ClinicalDocument()
        {
            _status = "Active";
            _signatures = new List<string>();
        }

        public abstract bool Sign(string doctorId);
        public abstract List<string> GetSignatures();
        protected abstract DateTime CalculateValidity();

        public virtual void Archive()
        {
            _status = "Archived";
            Console.WriteLine($"Документ {EntityType} архивирован");
        }

        public string GetStatus() => _status;
    }

    /// <summary>
    /// Абстрактный класс для клинических записей
    /// </summary>
    public abstract class ClinicalRecord
    {
        protected string _recordId;
        protected string _patientId;
        protected DateTime _createdAt;
        protected string _status;

        public ClinicalRecord(string patientId)
        {
            _patientId = patientId;
            _recordId = Guid.NewGuid().ToString().Substring(0, 8);
            _createdAt = DateTime.Now;
            _status = "Created";
        }

        public abstract bool Process();
        public abstract bool Review(string reviewerId);
        protected abstract bool Validate();

        public virtual string GetSummary()
        {
            return $"Запись #{_recordId} для пациента {_patientId}, создана {_createdAt:g}, статус: {_status}";
        }

        public bool ExecuteWorkflow()
        {
            try
            {
                Console.WriteLine($"[Начало workflow для записи {_recordId}]");

                Console.WriteLine("Шаг 1: Валидация...");
                if (!Validate())
                {
                    Console.WriteLine("Ошибка: валидация не прошла");
                    return false;
                }
                Console.WriteLine("✓ Валидация успешна");

                Console.WriteLine("Шаг 2: Обработка...");
                if (!Process())
                {
                    Console.WriteLine("Ошибка: обработка не прошла");
                    return false;
                }
                Console.WriteLine("✓ Обработка успешна");

                Console.WriteLine("Шаг 3: Рецензирование...");
                if (!Review("REVIEWER-DEFAULT"))
                {
                    Console.WriteLine("Ошибка: рецензирование не прошло");
                    return false;
                }
                Console.WriteLine("✓ Рецензирование успешно");

                Console.WriteLine($"[Workflow завершён успешно]\n");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Исключение в workflow: {ex.Message}");
                return false;
            }
        }

        public string GetRecordId() => _recordId;
        public string GetPatientId() => _patientId;
        public string GetStatus() => _status;
    }

    /// <summary>
    /// Абстрактный класс для клинических наблюдений
    /// </summary>
    public abstract class ClinicalObservation : ClinicalRecord
    {
        protected List<string> _observations;

        public ClinicalObservation(string patientId) : base(patientId)
        {
            _observations = new List<string>();
        }

        public abstract bool RecordObservation(string observation);
        public abstract List<string> GetObservations();

        public override string GetSummary()
        {
            string baseSummary = base.GetSummary();
            return $"{baseSummary}, наблюдений: {_observations.Count}";
        }
    }
}
