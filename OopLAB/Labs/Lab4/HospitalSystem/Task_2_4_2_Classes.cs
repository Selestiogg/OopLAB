using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.HospitalSystem
{
    // ===== TASK 2.4.2: КЛАССЫ С МНОЖЕСТВЕННОЙ РЕАЛИЗАЦИЕЙ ИНТЕРФЕЙСОВ =====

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

    /// <summary>
    /// Класс операции, реализующий множественные интерфейсы
    /// </summary>
    public class Surgery : ISchedulable, IBillable, IApprovable, ITreatable, IDocumentable
    {
        private string _surgeryId;
        private string _patientId;
        private string _surgeryType;
        private TimeSlot _timeSlot;
        private decimal _surgeryBaseCost;
        private decimal _anesthesiaCost;
        private string _approvalStatus;
        private List<string> _attachedDocuments;
        private string _treatmentPlan;
        private List<string> _surgicalTeam;

        public Surgery(string surgeryId, string patientId, string surgeryType)
        {
            _surgeryId = surgeryId;
            _patientId = patientId;
            _surgeryType = surgeryType;
            _surgeryBaseCost = 5000;
            _anesthesiaCost = 1500;
            _approvalStatus = "Pending";
            _attachedDocuments = new List<string>();
            _treatmentPlan = $"План хирургического вмешательства: {surgeryType}";
            _surgicalTeam = new List<string>();
        }

        public bool Schedule(DateTime when, string locationId)
        {
            _timeSlot = new TimeSlot(when, when.AddHours(2), locationId);
            Console.WriteLine($"Операция {_surgeryType} назначена на {when:g}");
            return true;
        }

        public bool Cancel(string reason)
        {
            _timeSlot = null;
            Console.WriteLine($"Операция отменена: {reason}");
            return true;
        }

        public TimeSlot GetTimeSlot() => _timeSlot;

        public decimal CalculateCost()
        {
            return _surgeryBaseCost + _anesthesiaCost;
        }

        public string GenerateInvoice()
        {
            return $"Счёт за операцию {_surgeryType}: {_surgeryBaseCost + _anesthesiaCost:C} " +
                   $"(операция: {_surgeryBaseCost:C}, анестезия: {_anesthesiaCost:C})";
        }

        public bool RequestApproval(string approverId)
        {
            _approvalStatus = "Requested";
            Console.WriteLine($"Запрос на одобрение операции отправлен {approverId}");
            return true;
        }

        public bool Approve(string approverId, string comments)
        {
            if (_surgicalTeam.Count > 0)
            {
                _approvalStatus = "Approved";
                Console.WriteLine($"Операция одобрена {approverId}. Комментарии: {comments}");
                return true;
            }
            else
            {
                Console.WriteLine("Ошибка: Хирургическая бригада не сформирована");
                return false;
            }
        }

        public bool Reject(string approverId, string reason)
        {
            _approvalStatus = "Rejected";
            Console.WriteLine($"Операция отклонена {approverId}. Причина: {reason}");
            return true;
        }

        public string GetApprovalStatus() => _approvalStatus;

        public bool Treat(string patientId)
        {
            Console.WriteLine($"Проведена операция {_surgeryType} для пациента {patientId}");
            return true;
        }

        public string GetTreatmentPlan() => _treatmentPlan;

        public bool AttachDocument(string documentId)
        {
            _attachedDocuments.Add(documentId);
            Console.WriteLine($"Хирургический отчёт {documentId} прикреплен к операции");
            return true;
        }

        public List<string> GetAttachedDocuments() => new List<string>(_attachedDocuments);

        public void AddTeamMember(string doctorId)
        {
            _surgicalTeam.Add(doctorId);
        }

        public string GetSurgeryId() => _surgeryId;
        public string GetPatientId() => _patientId;
        public string GetSurgeryType() => _surgeryType;
    }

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

    /// <summary>
    /// Класс ICU кровати, реализующий множественные интерфейсы
    /// </summary>
    public class ICUBed : ISchedulable, IBillable, IMonitorable, IApprovable, INotifiable
    {
        private int _bedNumber;
        private string _patientId;
        private Dictionary<string, double> _monitoringData;
        private bool _isMonitoring;
        private decimal _dailyCost;
        private string _approvalStatus;
        private List<string> _notifications;

        public ICUBed(int bedNumber)
        {
            _bedNumber = bedNumber;
            _patientId = null;
            _monitoringData = new Dictionary<string, double>();
            _isMonitoring = false;
            _dailyCost = 5000;
            _approvalStatus = "Available";
            _notifications = new List<string>();
        }

        public bool Schedule(DateTime when, string locationId)
        {
            _approvalStatus = "Scheduled";
            Console.WriteLine($"ICU кровать #{_bedNumber} зарезервирована на {when:g}");
            return true;
        }

        public bool Cancel(string reason)
        {
            _approvalStatus = "Available";
            _patientId = null;
            Console.WriteLine($"Бронирование ICU кровати отменено: {reason}");
            return true;
        }

        public TimeSlot GetTimeSlot() => null;

        public decimal CalculateCost()
        {
            return _dailyCost;
        }

        public string GenerateInvoice()
        {
            return $"Счёт за ICU кровать #{_bedNumber}: {_dailyCost:C} за день";
        }

        public void StartMonitoring(string patientId)
        {
            _patientId = patientId;
            _isMonitoring = true;
            _monitoringData["StartTime"] = DateTime.Now.ToOADate();
            Console.WriteLine($"Начат мониторинг пациента {patientId} на кровати #{_bedNumber}");
        }

        public void StopMonitoring(string patientId)
        {
            if (_patientId == patientId)
            {
                _isMonitoring = false;
                _monitoringData["EndTime"] = DateTime.Now.ToOADate();
                Console.WriteLine($"Мониторинг пациента {patientId} завершён");
            }
        }

        public Dictionary<string, double> GetCurrentReadings()
        {
            if (_isMonitoring)
            {
                _monitoringData["HeartRate"] = 72 + (new Random().NextDouble() * 10);
                _monitoringData["OxygenLevel"] = 95 + (new Random().NextDouble() * 5);
                _monitoringData["BloodPressure"] = 120 + (new Random().NextDouble() * 20);
                _monitoringData["Temperature"] = 37 + (new Random().NextDouble() * 1);
            }
            return new Dictionary<string, double>(_monitoringData);
        }

        public bool RequestApproval(string approverId)
        {
            _approvalStatus = "PendingApproval";
            Console.WriteLine($"Запрос на одобрение ICU кровати #{_bedNumber} отправлен {approverId}");
            return true;
        }

        public bool Approve(string approverId, string comments)
        {
            _approvalStatus = "Approved";
            Console.WriteLine($"ICU кровать #{_bedNumber} одобрена {approverId}. Комментарии: {comments}");
            return true;
        }

        public bool Reject(string approverId, string reason)
        {
            _approvalStatus = "Rejected";
            Console.WriteLine($"ICU кровать #{_bedNumber} отклонена {approverId}. Причина: {reason}");
            return true;
        }

        public string GetApprovalStatus() => _approvalStatus;

        public void SendNotification(string message)
        {
            _notifications.Add(message);
            Console.WriteLine($"Уведомление для ICU кровати #{_bedNumber}: {message}");
        }

        public List<string> GetPreferredChannels()
        {
            return new List<string> { "Alert", "Display" };
        }

        public int GetBedNumber() => _bedNumber;
        public string GetPatientId() => _patientId;
        public bool IsMonitoring() => _isMonitoring;
    }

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
            _priorityLevel = 3;
            _status = "Pending";
        }

        // Явная реализация ISchedulable.Schedule - немедленное назначение
        bool ISchedulable.Schedule(DateTime when, string locationId)
        {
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

            ISchedulable schedulableProc = this;
            schedulableProc.Schedule(DateTime.Now.AddHours(1), "OR-1");

            IPrioritized prioritizedProc = this;
            prioritizedProc.Schedule(1);

            Console.WriteLine($"Финальный статус: {_status}, Приоритет: {_priorityLevel}\n");
        }
    }
}
