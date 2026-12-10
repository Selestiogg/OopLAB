using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
    /// <summary>
    /// Абстрактный класс для клинических записей
    /// </summary>
    public abstract class ClinicalRecord
    {
        // Защищённые поля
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

        /// <summary>
        /// Абстрактный метод обработки
        /// </summary>
        public abstract bool Process();

        /// <summary>
        /// Абстрактный метод рецензирования
        /// </summary>
        public abstract bool Review(string reviewerId);

        /// <summary>
        /// Защищённый абстрактный метод валидации
        /// </summary>
        protected abstract bool Validate();

        /// <summary>
        /// Виртуальный метод получения сводки
        /// </summary>
        public virtual string GetSummary()
        {
            return $"Запись #{_recordId} для пациента {_patientId}, создана {_createdAt:g}, статус: {_status}";
        }

        /// <summary>
        /// Невиртуальный метод Template Method
        /// </summary>
        public bool ExecuteWorkflow()
        {
            try
            {
                Console.WriteLine($"[Начало workflow для записи {_recordId}]");

                // Шаг 1: Валидация
                Console.WriteLine("Шаг 1: Валидация...");
                if (!Validate())
                {
                    Console.WriteLine("Ошибка: валидация не прошла");
                    return false;
                }
                Console.WriteLine("✓ Валидация успешна");

                // Шаг 2: Обработка
                Console.WriteLine("Шаг 2: Обработка...");
                if (!Process())
                {
                    Console.WriteLine("Ошибка: обработка не прошла");
                    return false;
                }
                Console.WriteLine("✓ Обработка успешна");

                // Шаг 3: Рецензирование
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
}
