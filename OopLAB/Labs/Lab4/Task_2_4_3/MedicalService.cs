using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_3
{
    // ===== ПАРАЛЛЕЛЬНАЯ ЦЕПОЧКА: МЕДИЦИНСКИЕ УСЛУГИ =====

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

        // ===== Абстрактные методы =====

        protected abstract bool OnBeforeExecute();

        public abstract T Execute();

        protected abstract void OnAfterExecute(T result);

        // ===== Template Method =====

        public bool RunService()
        {
            try
            {
                Console.WriteLine($"[RunService] Запуск сервиса {_serviceId}");

                // Шаг 1: OnBeforeExecute
                Console.WriteLine("  Шаг 1: Подготовка...");
                if (!OnBeforeExecute())
                {
                    Console.WriteLine("  ✗ Подготовка не пройдена");
                    return false;
                }
                Console.WriteLine("  ✓ Подготовка успешна");

                // Шаг 2: Execute
                Console.WriteLine("  Шаг 2: Выполнение...");
                T result = Execute();
                if (result == null)
                {
                    Console.WriteLine("  ✗ Выполнение не прошло");
                    return false;
                }
                Console.WriteLine("  ✓ Выполнение успешно");

                // Шаг 3: OnAfterExecute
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
}
