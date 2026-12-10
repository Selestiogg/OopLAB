using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_1
{
    /// <summary>
    /// Абстрактный базовый класс для медицинских сущностей
    /// </summary>
    public abstract class MedicalEntity
    {
        // Защищённые поля
        protected string _id;
        protected DateTime _lastModified;

        public MedicalEntity()
        {
            _id = GenerateId();
            _lastModified = DateTime.Now;
        }

        /// <summary>
        /// Абстрактное свойство типа сущности
        /// </summary>
        public abstract string EntityType { get; }

        /// <summary>
        /// Абстрактный метод валидации
        /// </summary>
        public abstract bool Validate();

        /// <summary>
        /// Абстрактный метод сохранения
        /// </summary>
        public abstract bool Save();

        /// <summary>
        /// Защищённый абстрактный метод генерации ID
        /// </summary>
        protected abstract string GenerateId();

        /// <summary>
        /// Виртуальный метод получения метаданных
        /// </summary>
        public virtual Dictionary<string, string> GetMetadata()
        {
            return new Dictionary<string, string>
            {
                { "EntityType", EntityType },
                { "LastModified", _lastModified.ToString("yyyy-MM-dd HH:mm:ss") },
                { "Id", _id }
            };
        }

        /// <summary>
        /// Невиртуальный метод сохранения (Template Method pattern)
        /// </summary>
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
}
