using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_3
{
    // ===== УРОВЕНЬ 4: ПЕРСОНАЛЬНАЯ СУЩНОСТЬ =====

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

        // ===== Частичная реализация ISchedulable =====

        public abstract bool Schedule(DateTime when, string locationId);

        public virtual bool Cancel(string reason)
        {
            _status = "Cancelled";
            Console.WriteLine($"Статус изменён на 'Cancelled' по причине: {reason}");
            return true;
        }

        public abstract TimeSlot GetTimeSlot();

        // ===== Частичная реализация INotifiable =====

        public virtual void SendNotification(string message)
        {
            _notifications.Add(message);
            Console.WriteLine($"[NOTIFICATION] {message}");
        }

        public abstract List<string> GetPreferredChannels();

        // ===== Новые абстрактные методы =====

        public abstract string GetFullName();

        public abstract decimal CalculateBill();
    }
}
