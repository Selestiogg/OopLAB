using System;
using System.Collections.Generic;

namespace OopLAB.Labs.Lab4.Task_2_4_3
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

    // Дополнительные интерфейсы из Task_2_4_2
    public interface ISchedulable
    {
        bool Schedule(DateTime when, string locationId);
        bool Cancel(string reason);
        TimeSlot GetTimeSlot();
    }

    public interface INotifiable
    {
        void SendNotification(string message);
        List<string> GetPreferredChannels();
    }

    public interface IBillable
    {
        decimal CalculateCost();
        string GenerateInvoice();
    }

    public interface IMonitorable
    {
        void StartMonitoring(string patientId);
        void StopMonitoring(string patientId);
        Dictionary<string, double> GetCurrentReadings();
    }
}
