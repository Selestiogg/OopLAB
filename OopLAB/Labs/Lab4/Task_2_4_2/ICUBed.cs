using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_2
{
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

        public TimeSlot GetTimeSlot() => null; // ICU кровать используется непрерывно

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
}
