using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_2
{
    /// <summary>
    /// Класс консультации, реализующий множественные интерфейсы
    /// </summary>
    public class Consultation : ISchedulable, IBillable, IDiagnosable, IPrescribable, INotifiable
    {
        private string _consultationId;
        private string _doctorId;
        private string _patientId;
        private TimeSlot _timeSlot;
        private decimal _consultationCost;
        private string _diagnosis;
        private Dictionary<string, string> _diagnosticResults;
        private List<Prescription> _prescriptions;
        private List<string> _notifications;

        public Consultation(string consultationId, string doctorId, string patientId)
        {
            _consultationId = consultationId;
            _doctorId = doctorId;
            _patientId = patientId;
            _consultationCost = 1500;
            _diagnosticResults = new Dictionary<string, string>();
            _prescriptions = new List<Prescription>();
            _notifications = new List<string>();
        }

        public bool Schedule(DateTime when, string locationId)
        {
            _timeSlot = new TimeSlot(when, when.AddHours(1), locationId);
            Console.WriteLine($"Консультация доктора {_doctorId} назначена на {when:g}");
            return true;
        }

        public bool Cancel(string reason)
        {
            _timeSlot = null;
            Console.WriteLine($"Консультация отменена: {reason}");
            return true;
        }

        public TimeSlot GetTimeSlot() => _timeSlot;

        public decimal CalculateCost() => _consultationCost;

        public string GenerateInvoice()
        {
            return $"Счёт за консультацию: {_consultationCost:C}";
        }

        public string Diagnose(string patientId)
        {
            _diagnosis = $"Диагноз пациента {patientId}: предварительный осмотр показал нормальное состояние";
            _diagnosticResults["Статус"] = "Здоров";
            _diagnosticResults["Дата"] = DateTime.Now.ToShortDateString();
            Console.WriteLine($"Проведена диагностика пациента {patientId}");
            return _diagnosis;
        }

        public Dictionary<string, string> GetResults() => new Dictionary<string, string>(_diagnosticResults);

        public Prescription Prescribe(string patientId, string medication)
        {
            var prescription = new Prescription(patientId, medication);
            _prescriptions.Add(prescription);
            Console.WriteLine($"Выписан рецепт: {prescription}");
            return prescription;
        }

        public bool ValidatePrescription(Prescription prescription)
        {
            if (prescription == null) return false;
            if (!prescription.IsValid())
            {
                Console.WriteLine("Рецепт истёк");
                return false;
            }
            Console.WriteLine($"Рецепт {prescription.PrescriptionId} валиден");
            return true;
        }

        public void SendNotification(string message)
        {
            _notifications.Add(message);
            Console.WriteLine($"Уведомление пациенту {_patientId}: {message}");
        }

        public List<string> GetPreferredChannels()
        {
            return new List<string> { "Email", "SMS" };
        }

        public string GetConsultationId() => _consultationId;
        public string GetDoctorId() => _doctorId;
        public string GetPatientId() => _patientId;
        public List<Prescription> GetPrescriptions() => new List<Prescription>(_prescriptions);
    }
}
