using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_2
{
    /// <summary>
    /// Класс экстренной процедуры с явной реализацией интерфейсов
    /// </summary>
    public class EmergencyProcedure : ISchedulable, IPrioritized
    {
        private string _procedureId;
        private string _patientId;
        private int _priorityLevel;
        private TimeSlot _timeSlot;
        private string _status;

        public EmergencyProcedure(string procedureId, string patientId)
        {
            _procedureId = procedureId;
            _patientId = patientId;
            _priorityLevel = 3; // Нормальный приоритет по умолчанию
            _status = "Pending";
        }

        // Явная реализация ISchedulable.Schedule - немедленное назначение
        bool ISchedulable.Schedule(DateTime when, string locationId)
        {
            // Игнорируем время и назначаем немедленно
            _timeSlot = new TimeSlot(DateTime.Now, DateTime.Now.AddMinutes(30), locationId);
            _status = "Immediate";
            Console.WriteLine($"ЭКСТРЕННАЯ ПРОЦЕДУРА: Немедленное назначение в локации {locationId}");
            return true;
        }

        // Явная реализация IPrioritized.Schedule - по приоритету
        bool IPrioritized.Schedule(int priorityLevel)
        {
            _priorityLevel = priorityLevel;
            if (priorityLevel >= 1 && priorityLevel <= 3)
            {
                _status = "ScheduledByPriority";
                Console.WriteLine($"Процедура заболевания запланирована с приоритетом {priorityLevel}");
                return true;
            }
            return false;
        }

        public bool Cancel(string reason)
        {
            _timeSlot = null;
            _status = "Cancelled";
            Console.WriteLine($"Экстренная процедура отменена: {reason}");
            return true;
        }

        public TimeSlot GetTimeSlot() => _timeSlot;

        public int GetPriority() => _priorityLevel;

        public string GetProcedureId() => _procedureId;
        public string GetPatientId() => _patientId;
        public string GetStatus() => _status;

        public void DemonstrateDualSchedule()
        {
            Console.WriteLine("\n--- Демонстрация явной реализации ---");

            // Вызов через интерфейс ISchedulable
            ISchedulable schedulableProc = this;
            schedulableProc.Schedule(DateTime.Now.AddHours(1), "OR-1");

            // Вызов через интерфейс IPrioritized
            IPrioritized prioritizedProc = this;
            prioritizedProc.Schedule(1);

            Console.WriteLine($"Финальный статус: {_status}, Приоритет: {_priorityLevel}\n");
        }
    }
}
