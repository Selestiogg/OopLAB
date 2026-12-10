using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_3
{
    // ===== УРОВЕНЬ 2: БАЗОВЫЙ АБСТРАКТНЫЙ КЛАСС =====

    /// <summary>
    /// Базовый абстрактный класс, реализующий IMedicalEntity
    /// </summary>
    public abstract class BaseEntity : IMedicalEntity
    {
        // Защищённые поля для IIdentifiable
        protected string _id;

        // Защищённые поля для IAuditable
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

        // ===== Реализованные методы IIdentifiable и IAuditable =====

        public void RecordChange(string user, string action)
        {
            _modifiedAt = DateTime.Now;
            Console.WriteLine($"[AUDIT] {DateTime.Now:g} - Пользователь: {user}, Действие: {action}, Сущность: {_id}");
        }

        // ===== Абстрактные методы =====

        public abstract bool Validate();

        protected abstract void Initialize();

        protected abstract string GenerateId();

        protected abstract void OnBeforeSave();

        protected abstract void OnAfterSave();

        protected abstract bool SaveToStorage();

        // ===== Template Method =====

        public bool SaveEntity()
        {
            try
            {
                Console.WriteLine($"[SaveEntity] Начало сохранения сущности {_id}");

                // Шаг 1: Валидация
                Console.WriteLine("  Шаг 1: Валидация...");
                if (!Validate())
                {
                    Console.WriteLine("  ✗ Валидация не пройдена");
                    return false;
                }
                Console.WriteLine("  ✓ Валидация успешна");

                // Шаг 2: OnBeforeSave
                Console.WriteLine("  Шаг 2: Подготовка к сохранению...");
                OnBeforeSave();

                // Шаг 3: SaveToStorage
                Console.WriteLine("  Шаг 3: Сохранение в хранилище...");
                if (!SaveToStorage())
                {
                    Console.WriteLine("  ✗ Сохранение не прошло");
                    return false;
                }
                Console.WriteLine("  ✓ Сохранение успешно");

                // Шаг 4: OnAfterSave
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
}
