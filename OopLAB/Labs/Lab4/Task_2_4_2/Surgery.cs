using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_2
{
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
}
