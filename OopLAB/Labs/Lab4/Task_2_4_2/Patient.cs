using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_2
{
    /// <summary>
    /// Класс пациента для консультаций, реализующий множественные интерфейсы
    /// </summary>
    public class PatientConsultation : ISchedulable, IBillable, INotifiable
    {
        private string _patientId;
        private string _name;
        private List<TimeSlot> _appointments;
        private List<Procedure> _procedures;
        private List<string> _notifications;

        public PatientConsultation(string patientId, string name)
        {
            _patientId = patientId;
            _name = name;
            _appointments = new List<TimeSlot>();
            _procedures = new List<Procedure>();
            _notifications = new List<string>();
        }

        public bool Schedule(DateTime when, string locationId)
        {
            var timeSlot = new TimeSlot(when, when.AddHours(1), locationId);
            _appointments.Add(timeSlot);
            Console.WriteLine($"Приём пациента {_name} назначен на {when:g} в локации {locationId}");
            return true;
        }

        public bool Cancel(string reason)
        {
            if (_appointments.Count > 0)
            {
                _appointments.RemoveAt(0);
                Console.WriteLine($"Приём отменён: {reason}");
                return true;
            }
            return false;
        }

        public TimeSlot GetTimeSlot()
        {
            return _appointments.Count > 0 ? _appointments[0] : null;
        }

        public decimal CalculateCost()
        {
            decimal totalCost = 0;
            foreach (var proc in _procedures)
            {
                totalCost += proc.Cost;
            }
            return totalCost;
        }

        public string GenerateInvoice()
        {
            return $"Счёт для пациента {_name}: {CalculateCost():C} за {_procedures.Count} процедур(ы)";
        }

        public void SendNotification(string message)
        {
            _notifications.Add(message);
            Console.WriteLine($"Уведомление для {_name}: {message}");
        }

        public List<string> GetPreferredChannels()
        {
            return new List<string> { "Email", "SMS", "App" };
        }

        public void AddProcedure(string name, decimal cost)
        {
            _procedures.Add(new Procedure { Name = name, Cost = cost });
        }

        private class Procedure
        {
            public string Name { get; set; }
            public decimal Cost { get; set; }
        }

        public string GetPatientId() => _patientId;
        public string GetName() => _name;
    }
}
