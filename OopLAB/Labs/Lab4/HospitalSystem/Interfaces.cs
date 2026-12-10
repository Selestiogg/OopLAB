using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.HospitalSystem
{
    // ===== УРОВЕНЬ 1: БАЗОВЫЕ ИНТЕРФЕЙСЫ =====

    /// <summary>
    /// Интерфейс идентификации
    /// </summary>
    public interface IIdentifiable
    {
        string Id { get; }
    }

    /// <summary>
    /// Интерфейс аудита
    /// </summary>
    public interface IAuditable
    {
        DateTime CreatedAt { get; }
        DateTime ModifiedAt { get; }
        void RecordChange(string user, string action);
    }

    /// <summary>
    /// Интерфейс валидации
    /// </summary>
    public interface IValidatable
    {
        bool Validate();
        List<string> GetValidationErrors();
    }

    /// <summary>
    /// Интерфейс персистентности
    /// </summary>
    public interface IPersistable
    {
        bool Save();
        bool Delete();
        void Load(string id);
    }

    /// <summary>
    /// Объединённый интерфейс медицинской сущности
    /// </summary>
    public interface IMedicalEntity : IIdentifiable, IAuditable
    {
        // Наследует IIdentifiable и IAuditable
    }

    // ===== УРОВЕНЬ 2: ОПЕРАЦИОННЫЕ ИНТЕРФЕЙСЫ =====

    /// <summary>
    /// Интерфейс для расписания
    /// </summary>
    public interface ISchedulable
    {
        bool Schedule(DateTime when, string locationId);
        bool Cancel(string reason);
        TimeSlot GetTimeSlot();
    }

    /// <summary>
    /// Интерфейс для биллирования
    /// </summary>
    public interface IBillable
    {
        decimal CalculateCost();
        string GenerateInvoice();
    }

    /// <summary>
    /// Интерфейс для одобрения
    /// </summary>
    public interface IApprovable
    {
        bool RequestApproval(string approverId);
        bool Approve(string approverId, string comments);
        bool Reject(string approverId, string reason);
        string GetApprovalStatus();
    }

    /// <summary>
    /// Интерфейс для диагностики
    /// </summary>
    public interface IDiagnosable
    {
        string Diagnose(string patientId);
        Dictionary<string, string> GetResults();
    }

    /// <summary>
    /// Интерфейс для лечения
    /// </summary>
    public interface ITreatable
    {
        bool Treat(string patientId);
        string GetTreatmentPlan();
    }

    /// <summary>
    /// Интерфейс для назначений рецептов
    /// </summary>
    public interface IPrescribable
    {
        Prescription Prescribe(string patientId, string medication);
        bool ValidatePrescription(Prescription prescription);
    }

    /// <summary>
    /// Интерфейс для визуализации
    /// </summary>
    public interface IImagingCapable
    {
        bool CaptureImage(string patientId, string bodyPart);
        int GetImageCount();
        string GenerateImagingReport();
    }

    /// <summary>
    /// Интерфейс для экстренных случаев
    /// </summary>
    public interface IEmergency
    {
        void SetPriority(int level);
        int GetEmergencyLevel();
        bool ActivateEmergencyProtocol();
    }

    /// <summary>
    /// Интерфейс для приоритизации
    /// </summary>
    public interface IPrioritized
    {
        bool Schedule(int priorityLevel);
        int GetPriority();
    }

    /// <summary>
    /// Интерфейс для монитора
    /// </summary>
    public interface IMonitorable
    {
        void StartMonitoring(string patientId);
        void StopMonitoring(string patientId);
        Dictionary<string, double> GetCurrentReadings();
    }

    /// <summary>
    /// Интерфейс для документов
    /// </summary>
    public interface IDocumentable
    {
        bool AttachDocument(string documentId);
        List<string> GetAttachedDocuments();
    }

    /// <summary>
    /// Интерфейс для уведомлений
    /// </summary>
    public interface INotifiable
    {
        void SendNotification(string message);
        List<string> GetPreferredChannels();
    }
}
